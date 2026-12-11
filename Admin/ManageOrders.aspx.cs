using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Admin_ManageOrders : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AdminID"] == null)
        {
            Response.Redirect("AdminLogin.aspx");
            return;
        }

        if (!IsPostBack)
            LoadOrders();
    }

    private void LoadOrders()
    {
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        string qu = @"
            SELECT o.order_id,
                   u.name       AS customer,
                   u.email,
                   o.order_date,
                   o.total_amount,
                   o.status
            FROM Orders o
            JOIN Users u ON o.user_id = u.user_id
            ORDER BY o.order_date DESC";

        SqlCommand     cmd = new SqlCommand(qu, con);
        SqlDataAdapter da  = new SqlDataAdapter(cmd);
        DataTable      dt  = new DataTable();
        da.Fill(dt);
        con.Close();

        gvOrders.DataSource = dt;
        gvOrders.DataBind();
    }

    protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "UpdateStatus")
        {
            int orderId = Convert.ToInt32(e.CommandArgument);

            // Find the row and get the DropDownList value
            GridViewRow row    = (GridViewRow)((Button)e.CommandSource).NamingContainer;
            DropDownList ddl   = (DropDownList)row.FindControl("ddlStatus");
            string newStatus   = ddl.SelectedValue;

            SqlConnection con = DBHelper.GetConnection();
            con.Open();

            try
            {
                string qu = "UPDATE Orders SET status = @status WHERE order_id = @id";
                SqlCommand cmd = new SqlCommand(qu, con);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@id",     orderId);
                cmd.ExecuteNonQuery();

                lblMessage.Text    = "Order #" + orderId + " status updated to " + newStatus + ".";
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

            LoadOrders();
        }
    }

    protected void btnDashboard_Click(object sender, EventArgs e) { Response.Redirect("AdminDashboard.aspx"); }
    protected void btnProducts_Click(object sender, EventArgs e)  { Response.Redirect("ManageProducts.aspx"); }
    protected void btnUsers_Click(object sender, EventArgs e)     { Response.Redirect("ManageUsers.aspx"); }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("AdminLogin.aspx");
    }
}
