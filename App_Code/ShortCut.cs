using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.IO;

/// <summary>
/// Summary description for ShortCut
/// </summary>
public class ShortCut
{
    public static bool IsValidInteger(string input, out int result)
    {
        return int.TryParse(input, out result);
    }
    public static string GetCategoryName(int catid)
    {
        // Load the required cities once to avoid repeated access (if needed).
        DataTable cityTable = GlobalLocationCache.LoadCategory();
        DataRow[] rows = cityTable.Select("CategoryId = " + catid);
        if (rows.Length > 0)
        {
            return rows[0]["CategoryName"].ToString();
        }
        return string.Empty;
    }
    public static List<string> GetSelectedItems(ListBox listBox)
    {
        List<string> selectedItems = new List<string>();

        foreach (ListItem item in listBox.Items)
        {
            if (item.Selected)
            {
                selectedItems.Add(item.Value); // or item.Text based on what you need
            }
        }

        return selectedItems;
    }
    public static string comma_separated(List<string> lists)
    {
        return string.Join(",", lists);
    }
    public static string comma_separatedint(List<int> lists)
    {
        return string.Join(",", lists);
    }
    public static List<string> ConvertToStringList(string commaSeparatedValues)
    {
        if (string.IsNullOrEmpty(commaSeparatedValues))
        {
            return new List<string>(); // Return empty list if input is null or empty
        }

        // Split the string by commas and convert to List<string>
        return commaSeparatedValues.Split(',')
                                   .Select(value => value.Trim()) // Trim to remove any extra spaces
                                   .ToList();
    }
    public static List<int> ConvertToIntList(string commaSeparatedValues)
    {
        if (string.IsNullOrEmpty(commaSeparatedValues))
        {
            return new List<int>(); // Return empty list if input is null or empty
        }

        // Split the string by commas, convert to List<int>
        return commaSeparatedValues.Split(',')
                                   .Select(value => int.Parse(value.Trim())) // Convert each value to int
                                   .ToList();
    }


    public static DataTable InsertDataByTabledata(string query, Dictionary<string, object> parameters)
    {
        string cs = ConfigurationManager.ConnectionStrings["tourmaster"].ConnectionString;
        using (SqlConnection con = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                // Add parameters to the command
                foreach (var param in parameters)
                {
                    cmd.Parameters.AddWithValue(param.Key, param.Value);
                }


                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
    // Example helper method to get city name from the cache table
   
    public static string CheckImagePath(string relativeImagePath, string websites)
    {

        if (!string.IsNullOrWhiteSpace(relativeImagePath) && relativeImagePath.StartsWith("http"))
        {
            return relativeImagePath;
        }
        // Convert relative paths to full paths
        string fullImagePath = HttpContext.Current.Server.MapPath(relativeImagePath);
        // string fullDefaultImagePath = HttpContext.Current.Server.MapPath(relativeDefaultImagePath);

        // Check if the image file exists
        if (File.Exists(fullImagePath))
        {
            return websites + relativeImagePath; // Return the relative image path if it exists
        }

        return "/ServerImage/noimage.jpeg"; // Return the relative default image path if not
    }
    public static string CheckImagePaths(string relativeImagePath)
    {

      
        // Convert relative paths to full paths
        string fullImagePath = HttpContext.Current.Server.MapPath("~/ServerImage/"+relativeImagePath);
        // string fullDefaultImagePath = HttpContext.Current.Server.MapPath(relativeDefaultImagePath);

        // Check if the image file exists
        if (File.Exists(fullImagePath))
        {
            return "/ServerImage/" + relativeImagePath; // Return the relative image path if it exists
        }

        return "/ServerImage/noimage.jpeg"; // Return the relative default image path if not
    }
    public static string Stars(int j)
    {

        string s = string.Empty;
        for (int i = 0; i < j; i++)
        {
            s += "<i class=\"fa fa-star\"></i>";
        }

        return s; // Return the relative default image path if not
    }
    public static string GetTimeDifference(DateTime targetTime)
    {
        DateTime timeUtc = DateTime.UtcNow;
        TimeZoneInfo cstZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        DateTime currentTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, cstZone);
        // Calculate time span difference
        TimeSpan timeDifference = currentTime - targetTime;

        if (timeDifference.TotalDays >= 365)
        {
            int years = currentTime.Year - targetTime.Year;
            return years == 1 ? "1 year" : string.Format("{0} years", years);
        }
        else if (timeDifference.TotalDays >= 30)
        {
            int months = (currentTime.Year - targetTime.Year) * 12 + currentTime.Month - targetTime.Month;
            return months == 1 ? "1 month" : string.Format("{0} months", months);
        }
        else if (timeDifference.TotalDays >= 1)
        {
            int days = (int)timeDifference.TotalDays;
            return days == 1 ? "1 day" : string.Format("{0} days", days);
        }
        else if (timeDifference.TotalHours >= 1)
        {
            int hours = (int)timeDifference.TotalHours;
            return hours == 1 ? "1 hour" : string.Format("{0} hours", hours);
        }
        else if (timeDifference.TotalMinutes >= 1)
        {
            int minutes = (int)timeDifference.TotalMinutes;
            return minutes == 1 ? "1 minute" : string.Format("{0} minutes", minutes);
        }
        else
        {
            int seconds = (int)timeDifference.TotalSeconds;
            return seconds == 1 ? "1 second" : string.Format("{0} seconds", seconds);
        }
    }


    public static string DisplayAlertMessage(string message)
    {
        return "<div class='col-md-12'>" +
               "<div class='alert alert-warning alert-dismissable'>" +
               "<button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>" +
               "<h4><i class='icon fa fa-warning'></i> Warning!</h4>" +
               message +
               "</div>" +
               "</div>";
    }

    public static string DisplaySuccessMessage(string message)
    {
        return " <div class='col-md-12'>" +
                           " <div class='alert alert-success alert-dismissable'>" +
                           " <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>" +
                           " <h4>	<i class='icon fa fa-check'></i> Success!</h4>" +
                          message+
                           " </div>" +
                           "</div>"; ;
    }


}