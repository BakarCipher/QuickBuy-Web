using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Admin_ManageProducts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AdminID"] == null)
        {
            Response.Redirect("AdminLogin.aspx");
            return;
        }

        if (!IsPostBack)
            LoadProducts();
    }

    private void LoadProducts()
    {
        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        string qu = "SELECT product_id, product_name, price, stock_quantity, created_at FROM Products ORDER BY created_at DESC";
        SqlCommand cmd = new SqlCommand(qu, con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        con.Close();

        gvProducts.DataSource = dt;
        gvProducts.DataBind();
    }

    protected void btnSaveProduct_Click(object sender, EventArgs e)
    {
        string name  = txtProductName.Text.Trim();
        string price = txtPrice.Text.Trim();
        string stock = txtStock.Text.Trim();

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(price) || string.IsNullOrEmpty(stock))
        {
            ShowError("All fields are required.");
            return;
        }

        decimal priceVal;
        int     stockVal;

        if (!decimal.TryParse(price, out priceVal) || priceVal < 0)
        {
            ShowError("Please enter a valid price.");
            return;
        }

        if (!int.TryParse(stock, out stockVal) || stockVal < 0)
        {
            ShowError("Please enter a valid stock quantity.");
            return;
        }

        int productId = Convert.ToInt32(hdnProductId.Value);

        SqlConnection con = DBHelper.GetConnection();
        con.Open();

        try
        {
            if (productId == 0)
            {
                // ADD NEW PRODUCT
                string qu = "INSERT INTO Products (product_name, price, stock_quantity) VALUES (@name, @price, @stock)";
                SqlCommand cmd = new SqlCommand(qu, con);
                cmd.Parameters.AddWithValue("@name",  name);
                cmd.Parameters.AddWithValue("@price", priceVal);
                cmd.Parameters.AddWithValue("@stock", stockVal);
                cmd.ExecuteNonQuery();

                ShowSuccess("Product added successfully!");
            }
            else
            {
                // UPDATE EXISTING PRODUCT
                string qu = "UPDATE Products SET product_name = @name, price = @price, stock_quantity = @stock WHERE product_id = @id";
                SqlCommand cmd = new SqlCommand(qu, con);
                cmd.Parameters.AddWithValue("@name",  name);
                cmd.Parameters.AddWithValue("@price", priceVal);
                cmd.Parameters.AddWithValue("@stock", stockVal);
                cmd.Parameters.AddWithValue("@id",    productId);
                cmd.ExecuteNonQuery();

                ShowSuccess("Product updated successfully!");
            }

            ClearForm();
            LoadProducts();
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

    protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int productId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "EditProduct")
        {
            // Load product into form for editing
            SqlConnection con = DBHelper.GetConnection();
            con.Open();

            string qu = "SELECT product_name, price, stock_quantity FROM Products WHERE product_id = @id";
            SqlCommand cmd = new SqlCommand(qu, con);
            cmd.Parameters.AddWithValue("@id", productId);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtProductName.Text  = dr["product_name"].ToString();
                txtPrice.Text        = dr["price"].ToString();
                txtStock.Text        = dr["stock_quantity"].ToString();
                hdnProductId.Value   = productId.ToString();
                formTitle.InnerText  = "✎ Edit Product (ID: " + productId + ")";
            }

            dr.Close();
            con.Close();
        }
        else if (e.CommandName == "DeleteProduct")
        {
            SqlConnection con = DBHelper.GetConnection();
            con.Open();

            try
            {
                string qu = "DELETE FROM Products WHERE product_id = @id";
                SqlCommand cmd = new SqlCommand(qu, con);
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();

                ShowSuccess("Product deleted successfully.");
                LoadProducts();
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
    }

    protected void btnClearForm_Click(object sender, EventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        txtProductName.Text = "";
        txtPrice.Text       = "";
        txtStock.Text       = "";
        hdnProductId.Value  = "0";
        formTitle.InnerText = "+ Add New Product";
    }

    private void ShowSuccess(string msg)
    {
        lblMessage.Text    = msg;
        lblMessage.Visible = true;
        lblError.Visible   = false;
    }

    private void ShowError(string msg)
    {
        lblError.Text      = msg;
        lblError.Visible   = true;
        lblMessage.Visible = false;
    }

    protected void btnDashboard_Click(object sender, EventArgs e) { Response.Redirect("AdminDashboard.aspx"); }
    protected void btnOrders_Click(object sender, EventArgs e)    { Response.Redirect("ManageOrders.aspx"); }
    protected void btnUsers_Click(object sender, EventArgs e)     { Response.Redirect("ManageUsers.aspx"); }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("AdminLogin.aspx");
    }
}
