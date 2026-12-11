<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminLogin.aspx.cs" Inherits="Admin_AdminLogin" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy — Admin Login</title>
    <meta name="description" content="QuickBuy administrator panel login." />
    <link href="../Styles/Site.css" rel="stylesheet" />
    <style>
      .auth-wrapper {
        background-image:
          radial-gradient(ellipse 80% 60% at 20% 20%, rgba(57,73,171,0.22) 0%, transparent 60%),
          radial-gradient(ellipse 60% 50% at 80% 80%, rgba(83,52,131,0.14) 0%, transparent 60%);
      }
    </style>
</head>
<body>
<form id="form1" runat="server">

  <div class="auth-wrapper">
    <div class="auth-card auth-card-admin">

      <div class="auth-header">
        <h1 class="brand" style="background:linear-gradient(90deg,#7986cb,#9c27b0);-webkit-background-clip:text;-webkit-text-fill-color:transparent;background-clip:text;">
          &#9881; QuickBuy Admin
        </h1>
        <span class="brand-sub">Restricted Area — Authorised Personnel Only</span>
        <h2>Admin Sign In</h2>
        <p>Enter your administrator credentials</p>
      </div>

      <div class="form-group">
        <label for="txtEmail">Admin Email</label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"
                     placeholder="admin@quickbuy.com" TextMode="Email" />
      </div>

      <div class="form-group">
        <label for="txtPassword">Password</label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"
                     placeholder="Enter admin password" TextMode="Password" />
      </div>

      <asp:Label ID="lblMessage" runat="server" CssClass="msg-error" Visible="false" />

      <div class="form-group" style="margin-top:8px;">
        <asp:Button ID="btnAdminLogin" runat="server" Text="Access Admin Panel &#8594;"
                    CssClass="btn-admin" OnClick="btnAdminLogin_Click" />
      </div>

      <div class="auth-footer">
        <p><a href="../Login.aspx" style="color:var(--muted);font-size:0.82rem;">&#8592; Back to User Login</a></p>
        <p class="developer-credit"><span>Crafted by <strong>BakarCipher</strong></span> <a href="https://www.linkedin.com/in/bakarcipher/" target="_blank" rel="noopener noreferrer"><span class="developer-credit-icon" aria-hidden="true">in</span> LinkedIn<span class="developer-credit-sr"> (opens in a new tab)</span></a></p>
      </div>

    </div>
  </div>

</form>
</body>
</html>
