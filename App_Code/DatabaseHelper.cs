using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for DatabaseHelper
/// </summary>
public class DatabaseHelper
{
    private string connectionString;

    public DatabaseHelper()
    {
        // Retrieve the connection string from the Web.config file
        connectionString = ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;

    }
    // Method to execute an insert SQL command
    public bool ExecuteInsertQuery(string query, SqlParameter[] parameters)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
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

                    // Execute the command
                    int result = command.ExecuteNonQuery();

                    // Return true if the insertion was successful
                    return result > 0;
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