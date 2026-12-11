using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // If already logged in, redirect to dashboard
        if (Session["UserID"] != null)
            Response.Redirect("Dashboard.aspx");
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string email    = txtEmail.Text.Trim();
        string password = txtPassword.Text.Trim();
        string ip       = Request.UserHostAddress;

        // --- Basic empty-field check ---
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ShowError("Please enter both email and password.");
            return;
        }

        SqlConnection con = DBHelper.GetConnection();
        try
        {
            con.Open();
            // ---- STEP 1: Check if account is locked ----
            string lockQry = @"SELECT COUNT(*) FROM Login_Attempts
                               WHERE email = @email
                                 AND status = 'Failed'
                                 AND attempt_time >= DATEADD(MINUTE, -30, GETDATE())";
            SqlCommand lockCmd = new SqlCommand(lockQry, con);
            lockCmd.Parameters.AddWithValue("@email", email);
            int failCount = (int)lockCmd.ExecuteScalar();

            if (failCount >= 3)
            {
                ShowError("Account is temporarily locked due to too many failed attempts. Please try again after 30 minutes.");
                LogAttempt(con, email, "Failed", ip);
                return;
            }

            // ---- STEP 2: Validate credentials ----
            string loginQry  = @"SELECT user_id, name, status, password FROM Users
                                 WHERE email = @email";
            SqlCommand loginCmd = new SqlCommand(loginQry, con);
            loginCmd.Parameters.AddWithValue("@email", email);

            SqlDataReader dr = loginCmd.ExecuteReader();

            bool legacy;
            if (dr.Read() && PasswordStorage.Verify(password, (string)dr["password"], out legacy))
            {
                string userStatus = dr["status"].ToString();
                if (userStatus == "Locked")
                {
                    dr.Close();
                    ShowError("Your account has been locked. Please contact support.");
                    LogAttempt(con, email, "Failed", ip);
                    return;
                }

                int    userId   = Convert.ToInt32(dr["user_id"]);
                string userName = dr["name"].ToString();
                string stored = (string)dr["password"];
                dr.Close();

                if (legacy && !PasswordStorage.Upgrade(con, false, userId, stored, password))
                {
                    ShowError("Could not sign in. Please try again.");
                    return;
                }

                // ---- STEP 3: Successful login ----
                LogAttempt(con, email, "Success", ip);
                Session["UserID"]   = userId;
                Session["UserName"] = userName;
                Response.Redirect("Dashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                dr.Close();
                LogAttempt(con, email, "Failed", ip);

                // Recount for user-friendly message
                int newFail = (int)lockCmd.ExecuteScalar();
                int remaining = 3 - newFail;
                if (remaining > 0)
                    ShowError("Invalid email or password. " + remaining + " attempt(s) remaining.");
                else
                    ShowError("Account locked for 30 minutes due to too many failed attempts.");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("QuickBuy operation failed ({0}).", ex.GetType().Name);
            ShowError("Unable to complete the request. Please try again.");
        }
        finally
        {
            con.Close();
        }
    }

    // --- Helper: log every login attempt ---
    private void LogAttempt(SqlConnection con, string email, string status, string ip)
    {
        string logQry = @"INSERT INTO Login_Attempts (email, status, ip_address)
                          VALUES (@email, @status, @ip)";
        SqlCommand logCmd = new SqlCommand(logQry, con);
        logCmd.Parameters.AddWithValue("@email",  email);
        logCmd.Parameters.AddWithValue("@status", status);
        logCmd.Parameters.AddWithValue("@ip",     ip);
        logCmd.ExecuteNonQuery();
    }

    private void ShowError(string msg)
    {
        lblMessage.Text    = msg;
        lblMessage.Visible = true;
    }
}
