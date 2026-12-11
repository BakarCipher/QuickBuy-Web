<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Orders.aspx.cs" Inherits="Orders" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy — My Orders</title>
    <meta name="description" content="View your QuickBuy order history and track their status." />
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

  <!-- NAVBAR -->
  <div class="navbar">
    <span class="brand">&#128722; QuickBuy</span>
    <div class="nav-links">
      <asp:Button ID="btnDashboard"   runat="server" Text="&#127968; Dashboard" CssClass="btn-nav" OnClick="btnDashboard_Click" />
      <asp:Button ID="btnProducts"    runat="server" Text="&#128250; Products"  CssClass="btn-nav" OnClick="btnProducts_Click" />
      <asp:Button ID="btnCart"        runat="server" Text="&#128722; My Cart"   CssClass="btn-nav" OnClick="btnCart_Click" />
      <asp:Button ID="btnLogout"      runat="server" Text="&#128682; Logout"    CssClass="btn-nav btn-danger-nav" OnClick="btnLogout_Click" />
    </div>
  </div>

  <!-- PAGE TITLE -->
  <div class="page-title-bar">
    <h2>&#128230; My Orders</h2>
    <p>Track all your past orders and their current status</p>
  </div>

  <div class="container">

    <asp:Label ID="lblMessage" runat="server" CssClass="msg-error" Visible="false" />

    <!-- ORDERS TABLE -->
    <asp:Panel ID="pnlOrders" runat="server" Visible="false">
      <div class="table-wrapper">
        <asp:GridView ID="gvOrders" runat="server"
                      CssClass="data-table"
                      AutoGenerateColumns="false">
          <Columns>
            <asp:BoundField DataField="order_id"     HeaderText="Order #" />
            <asp:BoundField DataField="order_date"   HeaderText="Date" DataFormatString="{0:dd MMM yyyy HH:mm}" />
            <asp:BoundField DataField="total_amount" HeaderText="Total (PKR)" DataFormatString="{0:N0}" />
            <asp:BoundField DataField="status"       HeaderText="Status" />
            <asp:BoundField DataField="items"        HeaderText="Items Ordered" />
          </Columns>
        </asp:GridView>
      </div>
    </asp:Panel>

    <!-- EMPTY STATE -->
    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
      <div class="empty-state">
        <span class="empty-icon">&#128230;</span>
        <h3>No orders yet</h3>
        <p>You haven't placed any orders. Browse our products and start shopping!</p>
        <asp:Button ID="btnShopNow" runat="server" Text="&#128250; Browse Products"
                    CssClass="btn-primary" OnClick="btnProducts_Click" />
      </div>
    </asp:Panel>

  </div>

  <div class="page-footer">
    <p>&copy; 2024 QuickBuy Online Store. All rights reserved.</p>
    <p class="developer-credit"><span>Crafted by <strong>BakarCipher</strong></span> <a href="https://www.linkedin.com/in/bakarcipher/" target="_blank" rel="noopener noreferrer"><span class="developer-credit-icon" aria-hidden="true">in</span> LinkedIn<span class="developer-credit-sr"> (opens in a new tab)</span></a></p>
  </div>

</form>
</body>
</html>
