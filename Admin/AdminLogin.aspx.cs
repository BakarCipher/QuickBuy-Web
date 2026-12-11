using System;
using System.Data.SqlClient;

public partial class Admin_AdminLogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AdminID"] != null)
            Response.Redirect("AdminDashboard.aspx");
    }

    protected void btnAdminLogin_Click(object sender, EventArgs e)
    {
        string email    = txtEmail.Text.Trim();
        string password = txtPassword.Text.Trim();

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ShowError("Please enter both email and password.");
            return;
        }

        SqlConnection con = DBHelper.GetConnection();
        try
        {
            con.Open();
            string qu = "SELECT admin_id, name, password FROM Admins WHERE email = @email";
            SqlCommand cmd = new SqlCommand(qu, con);
            cmd.Parameters.AddWithValue("@email", email);

            SqlDataReader dr = cmd.ExecuteReader();

            bool legacy;
            if (dr.Read() && PasswordStorage.Verify(password, (string)dr["password"], out legacy))
            {
                int    adminId   = Convert.ToInt32(dr["admin_id"]);
                string adminName = dr["name"].ToString();
                string stored = (string)dr["password"];
                dr.Close();

                if (legacy && !PasswordStorage.Upgrade(con, true, adminId, stored, password))
                {
                    ShowError("Could not sign in. Please try again.");
                    return;
                }

                Session["AdminID"]   = adminId;
                Session["AdminName"] = adminName;
                Response.Redirect("AdminDashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                dr.Close();
                ShowError("Invalid admin email or password.");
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

    private void ShowError(string msg)
    {
        lblMessage.Text    = msg;
        lblMessage.Visible = true;
    }
}
