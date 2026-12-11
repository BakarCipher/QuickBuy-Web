<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Register" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>QuickBuy — Create Account</title>
    <meta name="description" content="Join QuickBuy and start shopping amazing products at great prices." />
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

  <div class="auth-wrapper">
    <div class="auth-card">

      <div class="auth-header">
        <h1 class="brand">&#128722; QuickBuy</h1>
        <span class="brand-sub">Online Store</span>
        <h2>Create Account</h2>
        <p>Join us and start shopping today</p>
      </div>

      <div class="form-group">
        <label for="txtName">Full Name</label>
        <asp:TextBox ID="txtName" runat="server" CssClass="form-control"
                     placeholder="Your full name" />
      </div>

      <div class="form-group">
        <label for="txtEmail">Email Address</label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"
                     placeholder="you@example.com" TextMode="Email" />
      </div>

      <div class="form-group">
        <label for="txtPassword">Password</label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"
                     placeholder="Min 8 chars, upper, lower, number, special" TextMode="Password" />
      </div>

      <div class="form-group">
        <label for="txtConfirm">Confirm Password</label>
        <asp:TextBox ID="txtConfirm" runat="server" CssClass="form-control"
                     placeholder="Re-enter your password" TextMode="Password" />
      </div>

      <asp:Label ID="lblMessage" runat="server" CssClass="msg-error"   Visible="false" />
      <asp:Label ID="lblSuccess" runat="server" CssClass="msg-success" Visible="false" />

      <div class="form-group" style="margin-top:8px;">
        <asp:Button ID="btnRegister" runat="server" Text="Create Account &#8594;"
                    CssClass="btn-primary" OnClick="btnRegister_Click" />
      </div>

      <div class="auth-footer">
        <p>Already have an account? <a href="Login.aspx">Sign in here</a></p>
        <p class="developer-credit"><span>Crafted by <strong>BakarCipher</strong></span> <a href="https://www.linkedin.com/in/bakarcipher/" target="_blank" rel="noopener noreferrer"><span class="developer-credit-icon" aria-hidden="true">in</span> LinkedIn<span class="developer-credit-sr"> (opens in a new tab)</span></a></p>
      </div>

    </div>
  </div>

</form>
</body>
</html>
