<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy — Sign In</title>
    <meta name="description" content="Sign in to your QuickBuy account and start shopping." />
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

  <div class="auth-wrapper">
    <div class="auth-card">

      <div class="auth-header">
        <h1 class="brand">&#128722; QuickBuy</h1>
        <span class="brand-sub">Online Store</span>
        <h2>Welcome Back</h2>
        <p>Sign in to continue shopping</p>
      </div>

      <div class="form-group">
        <label for="txtEmail">Email Address</label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"
                     placeholder="you@example.com" TextMode="Email" />
      </div>

      <div class="form-group">
        <label for="txtPassword">Password</label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"
                     placeholder="Enter your password" TextMode="Password" />
      </div>

      <asp:Label ID="lblMessage" runat="server" CssClass="msg-error" Visible="false" />

      <div class="form-group" style="margin-top:8px;">
        <asp:Button ID="btnLogin" runat="server" Text="Sign In &#8594;"
                    CssClass="btn-primary" OnClick="btnLogin_Click" />
      </div>

      <div class="auth-footer">
        <p>Don&#39;t have an account? <a href="Register.aspx">Create one free</a></p>
        <p style="margin-top:10px;">
          <a href="Admin/AdminLogin.aspx" style="color:var(--muted);font-size:0.82rem;">
            &#9881; Admin Panel Login
          </a>
        </p>
        <p class="developer-credit"><span>Crafted by <strong>BakarCipher</strong></span> <a href="https://www.linkedin.com/in/bakarcipher/" target="_blank" rel="noopener noreferrer"><span class="developer-credit-icon" aria-hidden="true">in</span> LinkedIn<span class="developer-credit-sr"> (opens in a new tab)</span></a></p>
      </div>

    </div>
  </div>

</form>
</body>
</html>
