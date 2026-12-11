using System;
using System.Data.SqlClient;

public partial class Admin_AdminDashboard : System.Web.UI.Page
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
            lblWelcome.Text = "Welcome, " + Server.HtmlEncode(Session["AdminName"].ToString()) + " &#128075;";
            LoadStats();
        }
    }

    private void LoadStats()
    {
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        try
        {
            // Products
            SqlCommand pCmd = new SqlCommand("SELECT COUNT(*) FROM Products", con);
            lblProductCount.Text = pCmd.ExecuteScalar().ToString();

            // Orders
            SqlCommand oCmd = new SqlCommand("SELECT COUNT(*) FROM Orders", con);
            lblOrderCount.Text = oCmd.ExecuteScalar().ToString();

            // Users
            SqlCommand uCmd = new SqlCommand("SELECT COUNT(*) FROM Users", con);
            lblUserCount.Text = uCmd.ExecuteScalar().ToString();

            // Revenue
            SqlCommand rCmd = new SqlCommand("SELECT ISNULL(SUM(total_amount), 0) FROM Orders WHERE status != 'Cancelled'", con);
            decimal revenue = Convert.ToDecimal(rCmd.ExecuteScalar());
            lblRevenue.Text = revenue.ToString("N0");
        }
        catch { }
        finally
        {
            con.Close();
        }
    }

    protected void btnProducts_Click(object sender, EventArgs e)
    {
        Response.Redirect("ManageProducts.aspx");
    }

    protected void btnOrders_Click(object sender, EventArgs e)
    {
        Response.Redirect("ManageOrders.aspx");
    }

    protected void btnUsers_Click(object sender, EventArgs e)
    {
        Response.Redirect("ManageUsers.aspx");
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("AdminLogin.aspx");
    }
}
