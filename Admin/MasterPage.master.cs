using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie signinCookie1 = Request.Cookies["Login"];
        if (signinCookie1 == null)
        {
            Response.Redirect("/AdminLogin");
        }
       // string admin = signinCookie1.Values["UserRole"].ToString();
        if (signinCookie1.Values["UserRole"].ToString() != "admin")
        {
            Response.Redirect("/AdminLogin");
        }
    }
}
