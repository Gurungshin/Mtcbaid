using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie signinCookie = Request.Cookies["Login"];
        if (signinCookie != null)
        {
            //Set the Expiry date to past date.
            signinCookie.Expires = DateTime.Now.AddDays(-1);
            //Update the Cookie in Browser.
            Response.Cookies.Add(signinCookie);

        }
        Response.Redirect("/AdminLogin.aspx");

    }
}