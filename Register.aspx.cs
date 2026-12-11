using System;
using System.Data.SqlClient;

public partial class Register : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserID"] != null)
            Response.Redirect("Dashboard.aspx");
    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        string name     = txtName.Text.Trim();
        string email    = txtEmail.Text.Trim();
        string password = txtPassword.Text.Trim();
        string confirm  = txtConfirm.Text.Trim();

        // ---- Validation ----
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
        {
            ShowError("All fields are required.");
            return;
        }

        if (password != confirm)
        {
            ShowError("Passwords do not match. Please re-enter.");
            return;
        }

        string pwdError = DBHelper.ValidatePassword(password);
        if (pwdError != "")
        {
            ShowError(pwdError);
            return;
        }

        SqlConnection con = DBHelper.GetConnection();
        try
        {
            con.Open();
            // Check if email already exists
            string checkQry = "SELECT COUNT(*) FROM Users WHERE email = @email";
            SqlCommand checkCmd = new SqlCommand(checkQry, con);
            checkCmd.Parameters.AddWithValue("@email", email);
            int exists = (int)checkCmd.ExecuteScalar();

            if (exists > 0)
            {
                ShowError("This email is already registered. Please login.");
                return;
            }

            // Insert new user
            string insertQry = @"INSERT INTO Users (name, email, password)
                                 VALUES (@name, @email, @pwd)";
            SqlCommand insertCmd = new SqlCommand(insertQry, con);
            insertCmd.Parameters.AddWithValue("@name",  name);
            insertCmd.Parameters.AddWithValue("@email", email);
            insertCmd.Parameters.Add("@pwd", System.Data.SqlDbType.NVarChar, 256).Value = PasswordStorage.Hash(password);
            insertCmd.ExecuteNonQuery();

            // Clear fields and show success
            txtName.Text     = "";
            txtEmail.Text    = "";
            txtPassword.Text = "";
            txtConfirm.Text  = "";

            lblSuccess.Text    = "Registration successful! You can now login.";
            lblSuccess.Visible = true;
            lblMessage.Visible = false;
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
        lblSuccess.Visible = false;
    }
}
