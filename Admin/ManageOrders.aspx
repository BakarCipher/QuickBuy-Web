<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageOrders.aspx.cs" Inherits="Admin_ManageOrders" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy Admin — Manage Orders</title>
    <meta name="description" content="View and update all customer orders on QuickBuy." />
    <link href="../Styles/Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

  <!-- ADMIN NAVBAR -->
  <div class="navbar navbar-admin">
    <span class="brand" style="background:linear-gradient(90deg,#7986cb,#ce93d8);-webkit-background-clip:text;-webkit-text-fill-color:transparent;background-clip:text;">&#9881; QuickBuy Admin</span>
    <div class="nav-links">
      <asp:Button ID="btnDashboard" runat="server" Text="&#127968; Dashboard" CssClass="btn-nav" OnClick="btnDashboard_Click" />
      <asp:Button ID="btnProducts"  runat="server" Text="&#128250; Products"  CssClass="btn-nav" OnClick="btnProducts_Click" />
      <asp:Button ID="btnUsers"     runat="server" Text="&#128100; Users"     CssClass="btn-nav" OnClick="btnUsers_Click" />
      <asp:Button ID="btnLogout"    runat="server" Text="&#128682; Logout"    CssClass="btn-nav btn-danger-nav" OnClick="btnLogout_Click" />
    </div>
  </div>

  <div class="page-title-bar">
    <h2>&#128230; Manage Orders</h2>
    <p>View all customer orders and update their status</p>
  </div>

  <div class="container">

    <asp:Label ID="lblMessage" runat="server" CssClass="msg-success" Visible="false" />
    <asp:Label ID="lblError"   runat="server" CssClass="msg-error"   Visible="false" />

    <div class="table-wrapper">
      <asp:GridView ID="gvOrders" runat="server"
                    CssClass="data-table"
                    AutoGenerateColumns="false"
                    OnRowCommand="gvOrders_RowCommand">
        <Columns>
          <asp:BoundField DataField="order_id"     HeaderText="Order #" />
          <asp:BoundField DataField="customer"     HeaderText="Customer" />
          <asp:BoundField DataField="email"        HeaderText="Email" />
          <asp:BoundField DataField="order_date"   HeaderText="Date" DataFormatString="{0:dd MMM yyyy HH:mm}" />
          <asp:BoundField DataField="total_amount" HeaderText="Total (PKR)" DataFormatString="{0:N0}" />
          <asp:BoundField DataField="status"       HeaderText="Status" />

          <asp:TemplateField HeaderText="Update Status">
            <ItemTemplate>
              <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control-sm">
                <asp:ListItem Text="Pending"    Value="Pending"    />
                <asp:ListItem Text="Processing" Value="Processing" />
                <asp:ListItem Text="Shipped"    Value="Shipped"    />
                <asp:ListItem Text="Delivered"  Value="Delivered"  />
                <asp:ListItem Text="Cancelled"  Value="Cancelled"  />
              </asp:DropDownList>
              <asp:Button ID="btnUpdateStatus" runat="server"
                          Text="&#10003; Update" CssClass="btn-edit"
                          CommandName="UpdateStatus"
                          CommandArgument='<%# Eval("order_id") %>' />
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
