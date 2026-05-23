using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;

/// <summary>
/// Summary description for Class1
/// </summary>
public class SqlVariable
{
    public SqlVariable()
	{
        //
        // TODO: Add constructor logic here
        //
    }
    public static SqlCommand com = null;
    public static SqlDataReader dr = null;
    public static SqlDataAdapter da = null;
    public static DataSet ds = null;
    // Extra dataset
    public static DataSet ds1 = null;
    public static DataTable dt = null;
    public static DataRow drow = null;
    public static SqlConnection con = null;
    public static SqlTransaction tran = null;
    public static SqlCommandBuilder cb = null;
    public static DataView dv = null;
    public static List<SqlParameter> prm = null;
    //
    public static string TableName = string.Empty;
    public static string SqlQuery = string.Empty;
    
}


	
