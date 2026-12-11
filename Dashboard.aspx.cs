using System;
using System.Data.SqlClient;

public partial class Dashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Security: redirect if not logged in
        if (Session["UserID"] == null)
        {
            Response.Redirect("Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            string userName = Session["UserName"].ToString();
            lblWelcome.Text = "Welcome back, " + Server.HtmlEncode(userName) + "! &#128075;";
            LoadStats();
        }
    }

    private void LoadStats()
    {
        int userId = Convert.ToInt32(Session["UserID"]);
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        try
        {
            // Total products
            string pQry = "SELECT COUNT(*) FROM Products WHERE stock_quantity > 0";
            SqlCommand pCmd = new SqlCommand(pQry, con);
            lblProductCount.Text = pCmd.ExecuteScalar().ToString();

            // Cart items count
            string cQry = @"SELECT ISNULL(SUM(ci.quantity), 0)
                            FROM Cart c
                            JOIN Cart_Items ci ON c.cart_id = ci.cart_id
                            WHERE c.user_id = @uid";
            SqlCommand cCmd = new SqlCommand(cQry, con);
            cCmd.Parameters.AddWithValue("@uid", userId);
            lblCartCount.Text = cCmd.ExecuteScalar().ToString();

            // Orders count
            string oQry = "SELECT COUNT(*) FROM Orders WHERE user_id = @uid";
            SqlCommand oCmd = new SqlCommand(oQry, con);
            oCmd.Parameters.AddWithValue("@uid", userId);
            lblOrderCount.Text = oCmd.ExecuteScalar().ToString();
        }
        catch { }
        finally
        {
            con.Close();
        }
    }

    protected void btnHome_Click(object sender, EventArgs e)
    {
        Response.Redirect("Dashboard.aspx");
    }

    protected void btnViewProducts_Click(object sender, EventArgs e)
    {
        Response.Redirect("Products.aspx");
    }

    protected void btnViewCart_Click(object sender, EventArgs e)
    {
        Response.Redirect("Cart.aspx");
    }

    protected void btnViewOrders_Click(object sender, EventArgs e)
    {
        Response.Redirect("Orders.aspx");
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("Login.aspx");
    }
}
