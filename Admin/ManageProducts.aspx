<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageProducts.aspx.cs" Inherits="Admin_ManageProducts" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy Admin — Manage Products</title>
    <meta name="description" content="Add, edit, and delete QuickBuy store products." />
    <link href="../Styles/Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

  <!-- ADMIN NAVBAR -->
  <div class="navbar navbar-admin">
    <span class="brand" style="background:linear-gradient(90deg,#7986cb,#ce93d8);-webkit-background-clip:text;-webkit-text-fill-color:transparent;background-clip:text;">&#9881; QuickBuy Admin</span>
    <div class="nav-links">
      <asp:Button ID="btnDashboard" runat="server" Text="&#127968; Dashboard" CssClass="btn-nav" OnClick="btnDashboard_Click" />
      <asp:Button ID="btnOrders"    runat="server" Text="&#128230; Orders"     CssClass="btn-nav" OnClick="btnOrders_Click" />
      <asp:Button ID="btnUsers"     runat="server" Text="&#128100; Users"      CssClass="btn-nav" OnClick="btnUsers_Click" />
      <asp:Button ID="btnLogout"    runat="server" Text="&#128682; Logout"     CssClass="btn-nav btn-danger-nav" OnClick="btnLogout_Click" />
    </div>
  </div>

  <div class="page-title-bar">
    <h2>&#128250; Manage Products</h2>
    <p>Add, update, or remove products from the store catalogue</p>
  </div>

  <div class="container">

    <asp:Label ID="lblMessage" runat="server" CssClass="msg-success" Visible="false" />
    <asp:Label ID="lblError"   runat="server" CssClass="msg-error"   Visible="false" />

    <!-- ADD / EDIT FORM -->
    <div class="admin-form-card">
      <h3 id="formTitle" runat="server">&#43; Add New Product</h3>

      <asp:HiddenField ID="hdnProductId" runat="server" Value="0" />

      <div class="form-row">
        <div class="form-group">
          <label>Product Name</label>
          <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" placeholder="e.g. Wireless Earbuds" />
        </div>
        <div class="form-group">
          <label>Price (PKR)</label>
          <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" placeholder="e.g. 2500" TextMode="Number" />
        </div>
        <div class="form-group">
          <label>Stock Quantity</label>
          <asp:TextBox ID="txtStock" runat="server" CssClass="form-control" placeholder="e.g. 50" TextMode="Number" />
        </div>
      </div>

      <div class="form-actions">
        <asp:Button ID="btnSaveProduct" runat="server" Text="&#128190; Save Product"
                    CssClass="btn-admin" OnClick="btnSaveProduct_Click" />
        <asp:Button ID="btnClearForm"   runat="server" Text="&#10006; Clear"
                    CssClass="btn-secondary" OnClick="btnClearForm_Click" CausesValidation="false" />
      </div>
    </div>

    <!-- PRODUCTS TABLE -->
    <div class="table-wrapper">
      <asp:GridView ID="gvProducts" runat="server"
                    CssClass="data-table"
                    AutoGenerateColumns="false"
                    OnRowCommand="gvProducts_RowCommand">
        <Columns>
          <asp:BoundField DataField="product_id"     HeaderText="ID" />
          <asp:BoundField DataField="product_name"   HeaderText="Product Name" />
          <asp:BoundField DataField="price"          HeaderText="Price (PKR)" DataFormatString="{0:N0}" />
          <asp:BoundField DataField="stock_quantity" HeaderText="Stock" />
          <asp:BoundField DataField="created_at"     HeaderText="Added On" DataFormatString="{0:dd MMM yyyy}" />

          <asp:TemplateField HeaderText="Edit">
            <ItemTemplate>
              <asp:Button ID="btnEdit" runat="server" Text="&#9998; Edit"
                          CssClass="btn-edit" CommandName="EditProduct"
                          CommandArgument='<%# Eval("product_id") %>' />
            </ItemTemplate>
          </asp:TemplateField>

          <asp:TemplateField HeaderText="Delete">
            <ItemTemplate>
              <asp:Button ID="btnDelete" runat="server" Text="&#128465; Delete"
                          CssClass="btn-delete" CommandName="DeleteProduct"
                          CommandArgument='<%# Eval("product_id") %>'
                          OnClientClick="return confirm('Delete this product permanently?');" />
            </ItemTemplate>
          </asp:TemplateField>
        </Columns>
      </asp:GridView>
    </div>

  </div>

  <div class="page-footer">
    <p>&copy; 2024 QuickBuy Admin Panel</p>
    <p class="developer-credit"><span>Crafted by <strong>BakarCipher</strong></span> <a href="https://www.linkedin.com/in/bakarcipher/" target="_blank" rel="noopener noreferrer"><span class="developer-credit-icon" aria-hidden="true">in</span> LinkedIn<span class="developer-credit-sr"> (opens in a new tab)</span></a></p>
  </div>

</form>
</body>
</html>
