using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

/// <summary>
/// Summary description for ConString
/// </summary>
public class ConString
{
	public ConString()
	{
		//
		// TODO: Add constructor logic here
		// 

        string connectionString = ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
        SqlVariable.con = new System.Data.SqlClient.SqlConnection();
        SqlVariable.con.ConnectionString = connectionString;

	}
}