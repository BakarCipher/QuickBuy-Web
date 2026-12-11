<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminDashboard.aspx.cs" Inherits="Admin_AdminDashboard" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy — Admin Dashboard</title>
    <meta name="description" content="QuickBuy admin panel — manage products, orders, and users." />
    <link href="../Styles/Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

  <!-- ADMIN NAVBAR -->
  <div class="navbar navbar-admin">
    <span class="brand" style="background:linear-gradient(90deg,#7986cb,#ce93d8);-webkit-background-clip:text;-webkit-text-fill-color:transparent;background-clip:text;">&#9881; QuickBuy Admin</span>
    <div class="nav-links">
      <asp:Button ID="btnProducts" runat="server" Text="&#128250; Products" CssClass="btn-nav" OnClick="btnProducts_Click" />
      <asp:Button ID="btnOrders"   runat="server" Text="&#128230; Orders"   CssClass="btn-nav" OnClick="btnOrders_Click" />
      <asp:Button ID="btnUsers"    runat="server" Text="&#128100; Users"    CssClass="btn-nav" OnClick="btnUsers_Click" />
      <asp:Button ID="btnLogout"   runat="server" Text="&#128682; Logout"   CssClass="btn-nav btn-danger-nav" OnClick="btnLogout_Click" />
    </div>
  </div>

  <!-- HERO -->
  <div class="dashboard-hero hero-admin">
    <div class="hero-content">
      <asp:Label ID="lblWelcome" runat="server" CssClass="welcome-msg" />
      <p class="hero-sub">Manage products, orders, and users from this central control panel.</p>
    </div>
    <div class="hero-icon">&#9881;</div>
  </div>

  <!-- STATS -->
  <div class="stats-row">
    <div class="stat-card stat-admin" style="cursor:pointer;" onclick="window.location='ManageProducts.aspx'">
      <span class="stat-icon">&#128250;</span>
      <asp:Label ID="lblProductCount" runat="server" CssClass="stat-number" Text="0" />
      <span class="stat-label">Total Products</span>
    </div>
    <div class="stat-card stat-admin" style="cursor:pointer;" onclick="window.location='ManageOrders.aspx'">
      <span class="stat-icon">&#128230;</span>
      <asp:Label ID="lblOrderCount" runat="server" CssClass="stat-number" Text="0" />
      <span class="stat-label">Total Orders</span>
    </div>
    <div class="stat-card stat-admin" style="cursor:pointer;" onclick="window.location='ManageUsers.aspx'">
      <span class="stat-icon">&#128100;</span>
      <asp:Label ID="lblUserCount" runat="server" CssClass="stat-number" Text="0" />
      <span class="stat-label">Registered Users</span>
    </div>
    <div class="stat-card stat-admin">
      <span class="stat-icon">&#128176;</span>
      <asp:Label ID="lblRevenue" runat="server" CssClass="stat-number" Text="0" />
      <span class="stat-label">Revenue (PKR)</span>
    </div>
  </div>

  <!-- QUICK ACTIONS -->
  <div class="container">
    <h3 style="color:var(--muted);font-size:0.8rem;text-transform:uppercase;letter-spacing:1px;margin-bottom:20px;">Quick Actions</h3>
    <div class="quick-links">
      <asp:Button ID="btnGoProducts" runat="server" Text="&#128250; Manage Products" CssClass="btn-admin-tile" OnClick="btnProducts_Click" />
      <asp:Button ID="btnGoOrders"   runat="server" Text="&#128230; Manage Orders"   CssClass="btn-admin-tile" OnClick="btnOrders_Click" />
      <asp:Button ID="btnGoUsers"    runat="server" Text="&#128100; Manage Users"    CssClass="btn-admin-tile" OnClick="btnUsers_Click" />
    </div>
  </div>

  <div class="page-footer">
    <p>&copy; 2024 QuickBuy Admin Panel</p>
    <p class="developer-credit"><span>Crafted by <strong>BakarCipher</strong></span> <a href="https://www.linkedin.com/in/bakarcipher/" target="_blank" rel="noopener noreferrer"><span class="developer-credit-icon" aria-hidden="true">in</span> LinkedIn<span class="developer-credit-sr"> (opens in a new tab)</span></a></p>
  </div>

</form>
</body>
</html>
