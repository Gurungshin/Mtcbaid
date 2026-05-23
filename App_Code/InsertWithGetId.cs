using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for InsertWithGetId
/// </summary>
public class InsertWithGetId
{
    private string connectionString;

    public InsertWithGetId()
    {
        // Retrieve the connection string from the Web.config file
        connectionString = ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;

    }
    // Method to execute an insert SQL command and return the primary key of the inserted record
    public int ExecuteInsertQuery(string query, SqlParameter[] parameters)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query + "; SELECT SCOPE_IDENTITY();", connection))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // Add the parameters to the command
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    // Execute the command and get the inserted primary key
                    object result = command.ExecuteScalar();

                    // Return the primary key if insertion was successful, otherwise -1
                    return result != null ? Convert.ToInt32(result) : -1;
                }
                catch (Exception ex)
                {
                    // Handle exceptions (log the exception, rethrow it, etc.)
                    throw new ApplicationException("Error executing insert query: " + ex.Message);
                }
            }
        }
    }
}