using System;
using System.Data;
using System.Data.SqlClient;

public partial class Orders : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Redirect to login if not authenticated
        if (Session["UserID"] == null)
        {
            Response.Redirect("Login.aspx");
            return;
        }

        if (!IsPostBack)
            LoadOrders();
    }

    private void LoadOrders()
    {
        int userId = Convert.ToInt32(Session["UserID"]);

        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        try
        {
            // Fetch all orders with a summary of items ordered
            string query = @"
                SELECT o.order_id,
                       o.order_date,
                       o.total_amount,
                       o.status,
                       STUFF(
                           (SELECT ', ' + p.product_name + ' x' + CAST(oi.quantity AS NVARCHAR)
                            FROM Order_Items oi
                            JOIN Products p ON oi.product_id = p.product_id
                            WHERE oi.order_id = o.order_id
                            FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'),
                           1, 2, ''
                       ) AS items
                FROM Orders o
                WHERE o.user_id = @uid
                ORDER BY o.order_date DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@uid", userId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count == 0)
            {
                pnlOrders.Visible = false;
                pnlEmpty.Visible  = true;
            }
            else
            {
                gvOrders.DataSource = dt;
                gvOrders.DataBind();
                pnlOrders.Visible = true;
                pnlEmpty.Visible  = false;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("QuickBuy operation failed ({0}).", ex.GetType().Name);
            lblMessage.Text    = "Unable to complete the request. Please try again.";
            lblMessage.Visible = true;
        }
        finally
        {
            con.Close();
        }
    }

    protected void btnDashboard_Click(object sender, EventArgs e)  { Response.Redirect("Dashboard.aspx"); }
    protected void btnProducts_Click(object sender, EventArgs e)   { Response.Redirect("Products.aspx"); }
    protected void btnCart_Click(object sender, EventArgs e)       { Response.Redirect("Cart.aspx"); }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("Login.aspx");
    }
}
