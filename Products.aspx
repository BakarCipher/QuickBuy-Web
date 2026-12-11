<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Products.aspx.cs" Inherits="Products" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy — Products</title>
    <meta name="description" content="Browse all available products on QuickBuy. Best prices in Pakistan." />
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

  <!-- NAVBAR -->
  <div class="navbar">
    <span class="brand">&#128722; QuickBuy</span>
    <div class="nav-links">
      <asp:Button ID="btnBack"     runat="server" Text="&#8592; Dashboard" CssClass="btn-nav" OnClick="btnBack_Click" />
      <asp:Button ID="btnViewCart" runat="server" Text="&#128722; My Cart"  CssClass="btn-nav" OnClick="btnViewCart_Click" />
      <asp:Button ID="btnLogout"   runat="server" Text="&#128682; Logout"   CssClass="btn-nav btn-danger-nav" OnClick="btnLogout_Click" />
    </div>
  </div>

  <!-- PAGE TITLE -->
  <div class="page-title-bar">
    <h2>&#128250; All Products</h2>
    <p>Fresh deals every day — prices in PKR</p>
  </div>

  <!-- MESSAGES -->
  <div class="container">
    <asp:Label ID="lblMessage" runat="server" CssClass="msg-success" Visible="false" />
    <asp:Label ID="lblError"   runat="server" CssClass="msg-error"   Visible="false" />

    <!-- PRODUCT GRID -->
    <asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">
      <HeaderTemplate>
        <div class="product-grid">
      </HeaderTemplate>

      <ItemTemplate>
        <div class="product-card">
          <span class="product-icon">&#128250;</span>
          <h3 class="product-name"><%#: Eval("product_name") %></h3>
          <p class="product-price">PKR <%# String.Format("{0:N0}", Eval("price")) %></p>
          <p class="product-stock">&#9989; In Stock: <%# Eval("stock_quantity") %></p>
          <asp:Button ID="btnAddToCart" runat="server"
                      Text="Add to Cart &#128722;"
                      CssClass="btn-primary btn-small"
                      CommandName="AddToCart"
                      CommandArgument='<%# Eval("product_id") %>' />
        </div>
      </ItemTemplate>

      <FooterTemplate>
        </div>
      </FooterTemplate>
    </asp:Repeater>
  </div>

  <div class="page-footer">
    <p>&copy; 2024 QuickBuy Online Store</p>
    <p class="developer-credit"><span>Crafted by <strong>BakarCipher</strong></span> <a href="https://www.linkedin.com/in/bakarcipher/" target="_blank" rel="noopener noreferrer"><span class="developer-credit-icon" aria-hidden="true">in</span> LinkedIn<span class="developer-credit-sr"> (opens in a new tab)</span></a></p>
  </div>

</form>
</body>
</html>
