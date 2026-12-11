using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Products : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
        {
            Response.Redirect("Login.aspx");
            return;
        }

        if (!IsPostBack)
            LoadProducts();
    }

    private void LoadProducts()
    {
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        string qu = "SELECT product_id, product_name, price, stock_quantity FROM Products WHERE stock_quantity > 0 ORDER BY product_name";
        SqlCommand cmd = new SqlCommand(qu, con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        con.Close();

        rptProducts.DataSource = dt;
        rptProducts.DataBind();
    }

    protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "AddToCart")
        {
            int productId = Convert.ToInt32(e.CommandArgument);
            int userId    = Convert.ToInt32(Session["UserID"]);

            SqlConnection con = DBHelper.GetConnection();
            con.Open();

            try
            {
                // Check if user already has a cart
                string cartQry = "SELECT cart_id FROM Cart WHERE user_id = @uid";
                SqlCommand cartCmd = new SqlCommand(cartQry, con);
                cartCmd.Parameters.AddWithValue("@uid", userId);
                object cartObj = cartCmd.ExecuteScalar();

                int cartId;

                if (cartObj == null)
                {
                    // Create a new cart
                    string createCart = "INSERT INTO Cart (user_id) VALUES (@uid); SELECT SCOPE_IDENTITY()";
                    SqlCommand createCmd = new SqlCommand(createCart, con);
                    createCmd.Parameters.AddWithValue("@uid", userId);
                    cartId = Convert.ToInt32(createCmd.ExecuteScalar());
                }
                else
                {
                    cartId = Convert.ToInt32(cartObj);
                }

                // Check if item already in cart
                string itemQry = "SELECT cart_item_id, quantity FROM Cart_Items WHERE cart_id = @cid AND product_id = @pid";
                SqlCommand itemCmd = new SqlCommand(itemQry, con);
                itemCmd.Parameters.AddWithValue("@cid", cartId);
                itemCmd.Parameters.AddWithValue("@pid", productId);
                SqlDataReader dr = itemCmd.ExecuteReader();

                if (dr.Read())
                {
                    // Already in cart — increment quantity
                    int cartItemId  = Convert.ToInt32(dr["cart_item_id"]);
                    int newQuantity = Convert.ToInt32(dr["quantity"]) + 1;
                    dr.Close();

                    string updateQry = "UPDATE Cart_Items SET quantity = @qty WHERE cart_item_id = @id";
                    SqlCommand updateCmd = new SqlCommand(updateQry, con);
                    updateCmd.Parameters.AddWithValue("@qty", newQuantity);
                    updateCmd.Parameters.AddWithValue("@id",  cartItemId);
                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    dr.Close();
                    // Add new item to cart
                    string addQry = "INSERT INTO Cart_Items (cart_id, product_id, quantity) VALUES (@cid, @pid, 1)";
                    SqlCommand addCmd = new SqlCommand(addQry, con);
                    addCmd.Parameters.AddWithValue("@cid", cartId);
                    addCmd.Parameters.AddWithValue("@pid", productId);
                    addCmd.ExecuteNonQuery();
                }

                lblMessage.Text    = "Product added to cart successfully!";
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

            LoadProducts();
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("Dashboard.aspx");
    }

    protected void btnViewCart_Click(object sender, EventArgs e)
    {
        Response.Redirect("Cart.aspx");
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("Login.aspx");
    }
}
