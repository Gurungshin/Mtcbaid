using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Mail;
using System.Web.Mail;

 public class eMail
{
    public static void ma(string Body)
    {
        dynamic MailTo = null;
        dynamic MailFrom = null;

        MailTo = "info@sikkimrealtors.com";
        MailFrom = "noreply@relay-hosting.secureserver.net";

        System.Web.Mail.MailMessage objMail = new System.Web.Mail.MailMessage();
        objMail.From = MailFrom;
        objMail.To = MailTo;
        objMail.Subject = "Enquiry From MTC";
        objMail.BodyFormat = MailFormat.Html;
        //MailFormat.Text to send plain text email
        // objMail.Priority = MailPriority.High;
        objMail.Body = Body;
        System.Web.Mail.SmtpMail.SmtpServer = "relay-hosting.secureserver.net";
        System.Web.Mail.SmtpMail.Send(objMail);
        objMail = null;

        //response.write("mail sent");

           
    }
}
