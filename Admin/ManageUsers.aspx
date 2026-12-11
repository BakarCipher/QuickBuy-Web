<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageUsers.aspx.cs" Inherits="Admin_ManageUsers" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy Admin — Manage Users</title>
    <meta name="description" content="View registered users, lock or unlock accounts, and monitor login attempts." />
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
      <asp:Button ID="btnOrders"    runat="server" Text="&#128230; Orders"    CssClass="btn-nav" OnClick="btnOrders_Click" />
      <asp:Button ID="btnLogout"    runat="server" Text="&#128682; Logout"    CssClass="btn-nav btn-danger-nav" OnClick="btnLogout_Click" />
    </div>
  </div>

  <div class="page-title-bar">
    <h2>&#128100; Manage Users</h2>
    <p>View registered users, monitor activity, and manage account status</p>
  </div>

  <div class="container">

    <asp:Label ID="lblMessage" runat="server" CssClass="msg-success" Visible="false" />
    <asp:Label ID="lblError"   runat="server" CssClass="msg-error"   Visible="false" />

    <!-- USERS TABLE -->
    <div class="table-wrapper">
      <asp:GridView ID="gvUsers" runat="server"
                    CssClass="data-table"
                    AutoGenerateColumns="false"
                    OnRowCommand="gvUsers_RowCommand">
        <Columns>
          <asp:BoundField DataField="user_id"    HeaderText="ID" />
          <asp:BoundField DataField="name"       HeaderText="Name" />
          <asp:BoundField DataField="email"      HeaderText="Email" />
          <asp:BoundField DataField="status"     HeaderText="Status" />
          <asp:BoundField DataField="created_at" HeaderText="Registered" DataFormatString="{0:dd MMM yyyy}" />
          <asp:BoundField DataField="orders"     HeaderText="Orders" />
          <asp:BoundField DataField="last_login" HeaderText="Last Login" />

          <asp:TemplateField HeaderText="Action">
            <ItemTemplate>
              <asp:Button ID="btnToggle" runat="server"
                          Text='<%# Eval("status").ToString() == "Active" ? "&#128274; Lock" : "&#128275; Unlock" %>'
                          CssClass='<%# Eval("status").ToString() == "Active" ? "btn-delete" : "btn-edit" %>'
                          CommandName="ToggleStatus"
                          CommandArgument='<%# Eval("user_id") %>' />
            </ItemTemplate>
          </asp:TemplateField>
        </Columns>
      </asp:GridView>
    </div>

    <!-- LOGIN ATTEMPTS LOG -->
    <h3 style="color:var(--muted);font-size:0.8rem;text-transform:uppercase;letter-spacing:1px;margin:36px 0 16px;">
      &#128196; Recent Login Attempts
    </h3>
    <div class="table-wrapper">
      <asp:GridView ID="gvAttempts" runat="server"
                    CssClass="data-table"
                    AutoGenerateColumns="false">
        <Columns>
          <asp:BoundField DataField="attempt_id"   HeaderText="#" />
          <asp:BoundField DataField="email"        HeaderText="Email" />
          <asp:BoundField DataField="attempt_time" HeaderText="Time" DataFormatString="{0:dd MMM yyyy HH:mm:ss}" />
          <asp:BoundField DataField="status"       HeaderText="Result" />
          <asp:BoundField DataField="ip_address"   HeaderText="IP Address" />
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
