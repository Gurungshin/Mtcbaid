using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for GetCookingName
/// </summary>
public static class GetCookingName
{
    public static UserInfo CookingName()
    {
        // Check if the "Techno" cookie exists
        if (HttpContext.Current.Request.Cookies["Login"] != null)
        {
            // Retrieve user information from the cookie
            HttpCookie cookie = HttpContext.Current.Request.Cookies["Login"];
            if (cookie != null)
            {
                string encryptedUserID = cookie["UserID"];
                string userID = EncryptionUtility.DecryptString(encryptedUserID);
                string username = cookie["Name"];
                return new UserInfo
                {
                    UserID = userID,
                    Username = username
                };
            }
        }

        // Redirect to login page if the cookie does not exist or is invalid
        HttpContext.Current.Response.Redirect("AdminLogin.aspx");
        return null; // Return null in case of redirection
    }
    public class UserInfo
    {
        public string UserID { get; set; }
        public string Username { get; set; }
    }
}