<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Cart.aspx.cs" Inherits="Cart" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy — My Cart</title>
    <meta name="description" content="Review your QuickBuy shopping cart and place your order." />
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

  <!-- NAVBAR -->
  <div class="navbar">
    <span class="brand">&#128722; QuickBuy</span>
    <div class="nav-links">
      <asp:Button ID="btnBack"   runat="server" Text="&#8592; Products" CssClass="btn-nav" OnClick="btnBack_Click" />
      <asp:Button ID="btnLogout" runat="server" Text="&#128682; Logout"  CssClass="btn-nav btn-danger-nav" OnClick="btnLogout_Click" />
    </div>
  </div>

  <!-- PAGE TITLE -->
  <div class="page-title-bar">
    <h2>&#128722; My Shopping Cart</h2>
    <p>Review your items and place your order</p>
  </div>

  <div class="container">

    <asp:Label ID="lblMessage" runat="server" CssClass="msg-success" Visible="false" />
    <asp:Label ID="lblError"   runat="server" CssClass="msg-error"   Visible="false" />

    <!-- CART TABLE -->
    <asp:Panel ID="pnlCart" runat="server" Visible="false">
      <div class="table-wrapper">
        <asp:GridView ID="gvCart" runat="server"
                      CssClass="data-table"
                      AutoGenerateColumns="false"
                      OnRowCommand="gvCart_RowCommand"
                      ShowFooter="false">
          <Columns>
            <asp:BoundField DataField="product_name" HeaderText="Product" />
            <asp:BoundField DataField="price"        HeaderText="Price (PKR)" DataFormatString="{0:N0}" />
            <asp:BoundField DataField="quantity"     HeaderText="Qty" />
            <asp:BoundField DataField="subtotal"     HeaderText="Subtotal (PKR)" DataFormatString="{0:N0}" />

            <asp:TemplateField HeaderText="&#8722;">
              <ItemTemplate>
                <asp:Button ID="btnDecrease" runat="server" Text="&#8722;" CssClass="btn-qty"
                            CommandName="Decrease" CommandArgument='<%# Eval("cart_item_id") %>' />
              </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="&#43;">
              <ItemTemplate>
                <asp:Button ID="btnIncrease" runat="server" Text="&#43;" CssClass="btn-qty btn-qty-add"
                            CommandName="Increase" CommandArgument='<%# Eval("cart_item_id") %>' />
              </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Remove">
              <ItemTemplate>
                <asp:Button ID="btnRemove" runat="server" Text="&#128465;" CssClass="btn-qty btn-qty-remove"
                            CommandName="Remove" CommandArgument='<%# Eval("cart_item_id") %>'
                            OnClientClick="return confirm('Remove this item?');" />
              </ItemTemplate>
            </asp:TemplateField>

          </Columns>
        </asp:GridView>
      </div>

      <div class="cart-total-row">
        <span class="cart-total-label">Total Amount:</span>
        <asp:Label ID="lblTotal" runat="server" CssClass="cart-total-amount" Text="PKR 0" />
      </div>

      <div class="cart-actions">
        <asp:Button ID="btnPlaceOrder" runat="server" Text="&#128230; Place Order"
                    CssClass="btn-success" OnClick="btnPlaceOrder_Click"
                    OnClientClick="return confirm('Confirm and place this order?');" />
      </div>
    </asp:Panel>

    <!-- EMPTY CART -->
    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
      <div class="empty-state">
        <span class="empty-icon">&#128722;</span>
        <h3>Your cart is empty</h3>
        <p>Browse our products and add items to your cart.</p>
        <asp:Button ID="btnShop" runat="server" Text="&#128250; Browse Products"
                    CssClass="btn-primary" OnClick="btnBack_Click" />
      </div>
    </asp:Panel>

  </div>

  <div class="page-footer">
    <p>&copy; 2024 QuickBuy Online Store</p>
    <p class="developer-credit"><span>Crafted by <strong>BakarCipher</strong></span> <a href="https://www.linkedin.com/in/bakarcipher/" target="_blank" rel="noopener noreferrer"><span class="developer-credit-icon" aria-hidden="true">in</span> LinkedIn<span class="developer-credit-sr"> (opens in a new tab)</span></a></p>
  </div>

</form>
</body>
</html>
