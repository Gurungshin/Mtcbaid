using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

public partial class header : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
        }
    }

    protected void Unnamed_Click(object sender, EventArgs e)
    {
        string honeypot = txtHiddenTrap1.Text.Trim();

        // If bot filled hidden field
        if (!string.IsNullOrEmpty(honeypot))
        {
            SpamValid.ShowAlert(this.Page, "Spam detected. Submission blocked.");
            return;
        }
        // Check if email or message are spammy
        if (SpamValid.IsSpamSubmission(hname.Value))
        {
            SpamValid.ShowAlert(this.Page, "Your message appears to be spam and was blocked.");
            return;
        }
        if (!SpamValid.IsValidPhoneNumber(hphone.Value))
        {
            // Console.WriteLine("The phone number is invalid.");
            SpamValid.ShowAlert(this.Page, "Please enter a valid 10-digit mobile number starting with 6, 7, 8, or 9.");
            hphone.Focus();
            return;
        }

        string names = hname.Value;
        string phones = hphone.Value;
        string emails = hemail.Value;
        string cityFroms = string.Empty;
        string cityTos = string.Empty;
        string placeToCovers = string.Empty;
        string travelDates = date.Value;
        string startDates = string.Empty;
        string endDates = string.Empty;
        string checkIns = string.Empty;
        string checkOuts = string.Empty;
        string vehicles = string.Empty;
        string totalPersons = string.Empty;
        string totalChildrens = string.Empty;
        string childrenAges = string.Empty;
        string hotels = string.Empty;
        string meals = string.Empty;
        string messages = string.Empty;
        string det1s = string.Empty;  // Replace with actual value
        string det2s = hservices.Value;  // Replace with actual value
        string det3s = "";  // Replace with actual value
        string det4s = "";  // Replace with actual value
        string det5s = "";  // Replace with actual value
        string det6s = "";  // Replace with actual value
        string det7s = "";  // Replace with actual value
        string det8s = "";  // Replace with actual value
        string det9s = "";  // Replace with actual value
        string det10s = ""; // Replace with actual value
        string pageLinks = HttpContext.Current.Request.Url.AbsoluteUri.ToString();  // You can set the page link dynamically

        string statuss = string.Empty;
        string enquiryTypes = string.Empty;
        string uploadFiles = string.Empty;  // Get uploaded file name


        // Call the SaveEnquiryDetails method to save the data
        SaveEnquiry.SaveEnquiryDetails(
            names, phones, emails, cityFroms, cityTos, placeToCovers, travelDates, startDates, endDates, checkIns, checkOuts, vehicles,
            totalPersons, totalChildrens, childrenAges, hotels, meals, messages, det1s, det2s, det3s, det4s, det5s, det6s, det7s, det8s, det9s,
            det10s, pageLinks, statuss, enquiryTypes, uploadFiles
        );
        Response.Redirect("/thankyou");


    }
}