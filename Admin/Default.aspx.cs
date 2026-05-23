using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Add Sql Connection
        ConString c = new ConString();
        if (!IsPostBack)
        {
            Om();
        }
    }
    public void Om()
    {
        HttpCookie signinCookie1 = Request.Cookies["Login"];
        if (signinCookie1 == null)
        {
            Response.Redirect("/AdminLogin");
        }
        string UserId = EncryptionUtility.DecryptString(signinCookie1.Values["UserID"].ToString());
        try
        {
            SqlVariable.con.Open();
            SqlVariable.com = new SqlCommand("select * from enquiry where Convert(date,EntryDate)>'" + DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd") + "' and WebId="+SaveEnquiry.WebID+" and WebId="+UserId+"  order by ID Desc", SqlVariable.con);

            SqlVariable.da = new SqlDataAdapter(SqlVariable.com);
            SqlVariable.dt = new DataTable();
            SqlVariable.da.Fill(SqlVariable.dt);
            PList.DataSource = SqlVariable.dt;
            PList.DataBind();
            SqlVariable.dt.Dispose();
            SqlVariable.con.Close();

        }
        catch (Exception ex)
        {

        }
        finally
        {
            SqlVariable.con.Close();
        }
    }
    protected void Unnamed_Click(object sender, EventArgs e)
    {
        HttpCookie signinCookie1 = Request.Cookies["Login"];
        if (signinCookie1 == null)
        {
            Response.Redirect("/AdminLogin");
        }
        string UserId = EncryptionUtility.DecryptString(signinCookie1.Values["UserID"].ToString());
        try
        {
            SqlVariable.con.Open();
            SqlVariable.com = new SqlCommand("select * from enquiry where WebId="+SaveEnquiry.WebID+" and  WebId=" + UserId+" order by ID Desc", SqlVariable.con);

            SqlVariable.da = new SqlDataAdapter(SqlVariable.com);
            SqlVariable.dt = new DataTable();
            SqlVariable.da.Fill(SqlVariable.dt);
            PList.DataSource = SqlVariable.dt;
            PList.DataBind();
            SqlVariable.dt.Dispose();
            SqlVariable.con.Close();

        }
        catch (Exception ex)
        {

        }
        finally
        {
            SqlVariable.con.Close();
        }
    }
}