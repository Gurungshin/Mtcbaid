using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

/// <summary>
/// Summary description for SpamValid
/// </summary>
public class SpamValid
{
    // Spam detection logic
    public static bool IsSpamSubmission(string message)
    {
        

        // Optional: block links
        if (System.Text.RegularExpressions.Regex.IsMatch(message, @"http[s]?://", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            return true;

        return false;
    }
   public static bool IsValidPhoneNumber(string phoneNumber)
    {
        // Regex pattern to validate exactly 10 digits starting with 6, 7, 8, or 9
        string pattern = @"^[6-9]\d{9}$";
        return Regex.IsMatch(phoneNumber, pattern);
    }


    public static void ShowAlert(Page page, string message)
    {
        ScriptManager.RegisterStartupScript(
            page,
            page.GetType(),
            "alert",
            "alert('"+ message.Replace("'", "\\'") + "');",
            true
        );
    }

}