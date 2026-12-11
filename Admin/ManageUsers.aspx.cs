using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Admin_ManageUsers : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AdminID"] == null)
        {
            Response.Redirect("AdminLogin.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadUsers();
            LoadLoginAttempts();
        }
    }

    private void LoadUsers()
    {
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        string qu = @"
            SELECT u.user_id,
                   u.name,
                   u.email,
                   u.status,
                   u.created_at,
                   COUNT(DISTINCT o.order_id) AS orders,
                   MAX(la.attempt_time)        AS last_login
            FROM Users u
            LEFT JOIN Orders o        ON u.user_id = o.user_id
            LEFT JOIN Login_Attempts la ON u.email = la.email AND la.status = 'Success'
            GROUP BY u.user_id, u.name, u.email, u.status, u.created_at
            ORDER BY u.created_at DESC";

        SqlCommand     cmd = new SqlCommand(qu, con);
        SqlDataAdapter da  = new SqlDataAdapter(cmd);
        DataTable      dt  = new DataTable();
        da.Fill(dt);
        con.Close();

        gvUsers.DataSource = dt;
        gvUsers.DataBind();
    }

    private void LoadLoginAttempts()
    {
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        string qu = @"SELECT TOP 50 attempt_id, email, attempt_time, status, ip_address
                      FROM Login_Attempts
                      ORDER BY attempt_time DESC";

        SqlCommand     cmd = new SqlCommand(qu, con);
        SqlDataAdapter da  = new SqlDataAdapter(cmd);
        DataTable      dt  = new DataTable();
        da.Fill(dt);
        con.Close();

        gvAttempts.DataSource = dt;
        gvAttempts.DataBind();
    }

    protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ToggleStatus")
        {
            int userId = Convert.ToInt32(e.CommandArgument);

            SqlConnection con = DBHelper.GetConnection();
            con.Open();

            try
            {
                // Get current status
                string getQu = "SELECT status FROM Users WHERE user_id = @id";
                SqlCommand getCmd = new SqlCommand(getQu, con);
                getCmd.Parameters.AddWithValue("@id", userId);
                string currentStatus = getCmd.ExecuteScalar().ToString();

                string newStatus = (currentStatus == "Active") ? "Locked" : "Active";

                string setQu = "UPDATE Users SET status = @status WHERE user_id = @id";
                SqlCommand setCmd = new SqlCommand(setQu, con);
                setCmd.Parameters.AddWithValue("@status", newStatus);
                setCmd.Parameters.AddWithValue("@id",     userId);
                setCmd.ExecuteNonQuery();

                lblMessage.Text    = "User #" + userId + " status changed to " + newStatus + ".";
                lblMessage.Visible = true;
                lblError.Visible   = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("QuickBuy operation failed ({0}).", ex.GetType().Name);
                lblError.Text    = "Unable to complete the request. Please try again.";
                lblError.Visible = true;
            }
            finally
            {
                con.Close();
            }

            LoadUsers();
            LoadLoginAttempts();
        }
    }

    protected void btnDashboard_Click(object sender, EventArgs e) { Response.Redirect("AdminDashboard.aspx"); }
    protected void btnProducts_Click(object sender, EventArgs e)  { Response.Redirect("ManageProducts.aspx"); }
    protected void btnOrders_Click(object sender, EventArgs e)    { Response.Redirect("ManageOrders.aspx"); }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("AdminLogin.aspx");
    }
}
