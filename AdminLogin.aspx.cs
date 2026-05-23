using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdminLogin : System.Web.UI.Page
{
    

    protected void Page_Load(object sender, EventArgs e)
    {
       
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if ((uname.Text.Trim() == "") && (pwd.Text.Trim() == ""))
            {
                ErrorMsg.Text = "Invalid Input";
            }
            else
            {
              DataTable dt = tableData.GetData("select * from adminlogin where Username='"+uname.Text+ "' and Passwords='"+ pwd.Text + "' and WebId="+ SaveEnquiry.WebID);
               
                if (dt.Rows.Count>0)
                {
                    DataRow dr = dt.Rows[0];
                    if ((dr["Username"].ToString() == uname.Text.Trim()) && (dr["Passwords"].ToString() == pwd.Text))
                    {
                      
                        HttpCookie loginCookie = new HttpCookie("Login");
                        loginCookie.Values["UserRole"] = dr["userrole"].ToString();
                        loginCookie.Values["UserID"] = EncryptionUtility.EncryptString(dr["WebId"].ToString());
                        loginCookie.Values["Name"] = dr["Username"].ToString();
                        loginCookie.Path = Request.ApplicationPath;
                        //Set the Expiry date.
                        loginCookie.Expires = DateTime.Now.AddHours(3);
                        Response.Cookies.Add(loginCookie);
                        Response.Redirect("/Admin/Default.aspx");
                        // Response.Redirect("CheckUser.aspx");
                        // FormsAuthentication.RedirectFromLoginPage(user_txt.Text, false);
                    }
                    else
                    {
                        ErrorMsg.Text = "Wrong User Name Or Password";
                    }

                }
                else
                {
                    ErrorMsg.Text = "Wrong User Name Or Password";
                }
            }
        }
        catch (Exception EX)
        {
            ErrorMsg.Text = EX.Message;
        }
        finally
        {
           
        }
    }
}