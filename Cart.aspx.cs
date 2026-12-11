using System;
using System.Data;
using System.Data.SqlClient;

public partial class Cart : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
        {
            Response.Redirect("Login.aspx");
            return;
        }

        if (!IsPostBack)
            LoadCart();
    }

    private void LoadCart()
    {
        int userId = Convert.ToInt32(Session["UserID"]);
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        try
        {
            // Get user's cart
            string cartQry = "SELECT cart_id FROM Cart WHERE user_id = @uid";
            SqlCommand cartCmd = new SqlCommand(cartQry, con);
            cartCmd.Parameters.AddWithValue("@uid", userId);
            object cartObj = cartCmd.ExecuteScalar();

            if (cartObj == null)
            {
                pnlCart.Visible  = false;
                pnlEmpty.Visible = true;
                return;
            }

            int cartId = Convert.ToInt32(cartObj);

            // Load cart items with product info
            string itemsQry = @"
                SELECT ci.cart_item_id,
                       p.product_name,
                       p.price,
                       ci.quantity,
                       (p.price * ci.quantity) AS subtotal
                FROM Cart_Items ci
                JOIN Products p ON ci.product_id = p.product_id
                WHERE ci.cart_id = @cid
                ORDER BY p.product_name";

            SqlCommand itemsCmd = new SqlCommand(itemsQry, con);
            itemsCmd.Parameters.AddWithValue("@cid", cartId);

            SqlDataAdapter da = new SqlDataAdapter(itemsCmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count == 0)
            {
                pnlCart.Visible  = false;
                pnlEmpty.Visible = true;
                return;
            }

            gvCart.DataSource = dt;
            gvCart.DataBind();

            // Calculate total
            decimal total = 0;
            foreach (DataRow row in dt.Rows)
                total += Convert.ToDecimal(row["subtotal"]);

            lblTotal.Text    = "PKR " + total.ToString("N0");
            pnlCart.Visible  = true;
            pnlEmpty.Visible = false;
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
    }

    protected void gvCart_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        int cartItemId = Convert.ToInt32(e.CommandArgument);
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        try
        {
            if (e.CommandName == "Increase")
            {
                string qu = "UPDATE Cart_Items SET quantity = quantity + 1 WHERE cart_item_id = @id";
                SqlCommand cmd = new SqlCommand(qu, con);
                cmd.Parameters.AddWithValue("@id", cartItemId);
                cmd.ExecuteNonQuery();
            }
            else if (e.CommandName == "Decrease")
            {
                // Check current quantity first
                string checkQu = "SELECT quantity FROM Cart_Items WHERE cart_item_id = @id";
                SqlCommand checkCmd = new SqlCommand(checkQu, con);
                checkCmd.Parameters.AddWithValue("@id", cartItemId);
                int qty = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (qty <= 1)
                {
                    // Remove item if quantity would become 0
                    string delQu = "DELETE FROM Cart_Items WHERE cart_item_id = @id";
                    SqlCommand delCmd = new SqlCommand(delQu, con);
                    delCmd.Parameters.AddWithValue("@id", cartItemId);
                    delCmd.ExecuteNonQuery();
                }
                else
                {
                    string qu = "UPDATE Cart_Items SET quantity = quantity - 1 WHERE cart_item_id = @id";
                    SqlCommand cmd = new SqlCommand(qu, con);
                    cmd.Parameters.AddWithValue("@id", cartItemId);
                    cmd.ExecuteNonQuery();
                }
            }
            else if (e.CommandName == "Remove")
            {
                string qu = "DELETE FROM Cart_Items WHERE cart_item_id = @id";
                SqlCommand cmd = new SqlCommand(qu, con);
                cmd.Parameters.AddWithValue("@id", cartItemId);
                cmd.ExecuteNonQuery();

                lblMessage.Text    = "Item removed from cart.";
                lblMessage.Visible = true;
            }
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

        LoadCart();
    }

    protected void btnPlaceOrder_Click(object sender, EventArgs e)
    {
        int userId = Convert.ToInt32(Session["UserID"]);
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        try
        {
            // Get cart id
            string cartQry = "SELECT cart_id FROM Cart WHERE user_id = @uid";
            SqlCommand cartCmd = new SqlCommand(cartQry, con);
            cartCmd.Parameters.AddWithValue("@uid", userId);
            object cartObj = cartCmd.ExecuteScalar();

            if (cartObj == null)
            {
                lblError.Text    = "Your cart is empty.";
                lblError.Visible = true;
                return;
            }

            int cartId = Convert.ToInt32(cartObj);

            // Get all cart items
            string itemsQry = @"
                SELECT ci.product_id, ci.quantity, p.price, p.stock_quantity
                FROM Cart_Items ci
                JOIN Products p ON ci.product_id = p.product_id
                WHERE ci.cart_id = @cid";
            SqlCommand itemsCmd = new SqlCommand(itemsQry, con);
            itemsCmd.Parameters.AddWithValue("@cid", cartId);

            SqlDataAdapter da = new SqlDataAdapter(itemsCmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count == 0)
            {
                lblError.Text    = "Your cart is empty.";
                lblError.Visible = true;
                return;
            }

            // Calculate total
            decimal totalAmount = 0;
            foreach (DataRow row in dt.Rows)
                totalAmount += Convert.ToDecimal(row["price"]) * Convert.ToInt32(row["quantity"]);

            // Create order
            string orderQry = @"INSERT INTO Orders (user_id, total_amount, status)
                                VALUES (@uid, @total, 'Pending');
                                SELECT SCOPE_IDENTITY()";
            SqlCommand orderCmd = new SqlCommand(orderQry, con);
            orderCmd.Parameters.AddWithValue("@uid",   userId);
            orderCmd.Parameters.AddWithValue("@total", totalAmount);
            int orderId = Convert.ToInt32(orderCmd.ExecuteScalar());

            // Insert order items and reduce stock
            foreach (DataRow row in dt.Rows)
            {
                int     productId = Convert.ToInt32(row["product_id"]);
                int     qty       = Convert.ToInt32(row["quantity"]);
                decimal price     = Convert.ToDecimal(row["price"]);
                int     stock     = Convert.ToInt32(row["stock_quantity"]);

                // Check stock
                if (qty > stock)
                {
                    lblError.Text    = "Insufficient stock for one or more items.";
                    lblError.Visible = true;
                    return;
                }

                // Insert order item
                string oiQry = @"INSERT INTO Order_Items (order_id, product_id, quantity, price)
                                 VALUES (@oid, @pid, @qty, @price)";
                SqlCommand oiCmd = new SqlCommand(oiQry, con);
                oiCmd.Parameters.AddWithValue("@oid",   orderId);
                oiCmd.Parameters.AddWithValue("@pid",   productId);
                oiCmd.Parameters.AddWithValue("@qty",   qty);
                oiCmd.Parameters.AddWithValue("@price", price);
                oiCmd.ExecuteNonQuery();

                // Reduce stock
                string stockQry = "UPDATE Products SET stock_quantity = stock_quantity - @qty WHERE product_id = @pid";
                SqlCommand stockCmd = new SqlCommand(stockQry, con);
                stockCmd.Parameters.AddWithValue("@qty", qty);
                stockCmd.Parameters.AddWithValue("@pid", productId);
                stockCmd.ExecuteNonQuery();
            }

            // Clear the cart
            string clearItems = "DELETE FROM Cart_Items WHERE cart_id = @cid";
            SqlCommand clearItemsCmd = new SqlCommand(clearItems, con);
            clearItemsCmd.Parameters.AddWithValue("@cid", cartId);
            clearItemsCmd.ExecuteNonQuery();

            string clearCart = "DELETE FROM Cart WHERE cart_id = @cid";
            SqlCommand clearCartCmd = new SqlCommand(clearCart, con);
            clearCartCmd.Parameters.AddWithValue("@cid", cartId);
            clearCartCmd.ExecuteNonQuery();

            lblMessage.Text    = "Order placed successfully! Order ID: #" + orderId + ". Total: PKR " + totalAmount.ToString("N0");
            lblMessage.Visible = true;
            lblError.Visible   = false;
            pnlCart.Visible    = false;
            pnlEmpty.Visible   = false;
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
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("Products.aspx");
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("Login.aspx");
    }
}
