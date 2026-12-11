using System;

public partial class Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Redirect to login if not authenticated, else to dashboard
        if (Session["UserID"] != null)
            Response.Redirect("Dashboard.aspx");
        else
            Response.Redirect("Login.aspx");
    }
}
