<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy — Dashboard</title>
    <meta name="description" content="Your QuickBuy dashboard — browse products, manage cart, view orders." />
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

  <!-- NAVBAR -->
  <div class="navbar">
    <span class="brand">&#128722; QuickBuy</span>
    <div class="nav-links">
      <asp:Button ID="btnHome"         runat="server" Text="&#127968; Home"      CssClass="btn-nav" OnClick="btnHome_Click" />
      <asp:Button ID="btnViewProducts" runat="server" Text="&#128250; Products"   CssClass="btn-nav" OnClick="btnViewProducts_Click" />
      <asp:Button ID="btnViewCart"     runat="server" Text="&#128722; My Cart"    CssClass="btn-nav" OnClick="btnViewCart_Click" />
      <asp:Button ID="btnViewOrders"   runat="server" Text="&#128230; My Orders"  CssClass="btn-nav" OnClick="btnViewOrders_Click" />
      <asp:Button ID="btnLogout"       runat="server" Text="&#128682; Logout"     CssClass="btn-nav btn-danger-nav" OnClick="btnLogout_Click" />
    </div>
  </div>

  <!-- HERO -->
  <div class="dashboard-hero">
    <div class="hero-content">
      <asp:Label ID="lblWelcome" runat="server" CssClass="welcome-msg" />
      <p class="hero-sub">Discover amazing products at the best prices. Fast delivery across Pakistan.</p>
      <asp:Button ID="btnShopNow" runat="server" Text="Shop Now &#8594;"
                  CssClass="btn-primary" style="width:auto;padding:13px 36px;"
                  OnClick="btnViewProducts_Click" />
    </div>
    <div class="hero-icon">&#128722;</div>
  </div>

  <!-- STATS -->
  <div class="stats-row">
    <div class="stat-card">
      <span class="stat-icon">&#128250;</span>
      <asp:Label ID="lblProductCount" runat="server" CssClass="stat-number" Text="0" />
      <span class="stat-label">Products Available</span>
    </div>
    <div class="stat-card">
      <span class="stat-icon">&#128722;</span>
      <asp:Label ID="lblCartCount" runat="server" CssClass="stat-number" Text="0" />
      <span class="stat-label">Items in My Cart</span>
    </div>
    <div class="stat-card">
      <span class="stat-icon">&#128230;</span>
      <asp:Label ID="lblOrderCount" runat="server" CssClass="stat-number" Text="0" />
      <span class="stat-label">My Orders</span>
    </div>
  </div>

  <!-- QUICK ACTIONS -->
  <div class="container">
    <h3 style="color:var(--muted);font-size:0.8rem;text-transform:uppercase;letter-spacing:1px;margin-bottom:20px;">Quick Actions</h3>
    <div class="quick-links">
      <asp:Button ID="btnGoProducts" runat="server" Text="&#128250; Browse Products"
                  CssClass="btn-admin-tile" OnClick="btnViewProducts_Click" />
      <asp:Button ID="btnGoCart"     runat="server" Text="&#128722; View My Cart"
                  CssClass="btn-admin-tile" OnClick="btnViewCart_Click" />
      <asp:Button ID="btnGoOrders"   runat="server" Text="&#128230; My Orders"
                  CssClass="btn-admin-tile" OnClick="btnViewOrders_Click" />
    </div>
  </div>

  <div class="page-footer">
    <p>&copy; 2024 QuickBuy Online Store. All rights reserved.</p>
    <p class="developer-credit"><span>Crafted by <strong>BakarCipher</strong></span> <a href="https://www.linkedin.com/in/bakarcipher/" target="_blank" rel="noopener noreferrer"><span class="developer-credit-icon" aria-hidden="true">in</span> LinkedIn<span class="developer-credit-sr"> (opens in a new tab)</span></a></p>
  </div>

</form>
</body>
</html>
