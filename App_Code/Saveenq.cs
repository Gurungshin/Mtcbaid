using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Saveenq
/// </summary>

    public class SaveEnquiry
    {
    public static int WebID = 4;
        public static void SaveEnquiryDetails(string name, string phone, string email, string cityfrom, string cityto, string placetocover, string travelDate, string startDate, string endDate, string checkin, string checkout, string vehicle, string totalperson, string totalchildren, string childrenage, string hotel, string meal, string message,
            string det1, string det2, string det3, string det4, string det5, string det6, string det7, string det8, string det9, string det10, string pagelink,  string status, string enquiryType, string uploadfile)
        {
            DateTime timeUtc = System.DateTime.UtcNow;
            TimeZoneInfo cstZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            DateTime cstTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, cstZone);

            string sqlquery = "INSERT INTO enquiry(WebId, name, phone, email, cityfrom, cityto, placetocover, traveldate, startDate, enddate, checkin, checkout, vehicle, totalperson, totalchildren, childrenage, hotel, meal, [message], det1, det2, det3, det4, det5, det6, det7, det8, det9, det10, Entrydate, Modifydate, pagelink, Status, EnquiryType, uploadfile) " +
                              "VALUES (@webId, @name, @phone, @email, @cityfrom, @cityto, @placetocover, @travelDate, @startDate, @endDate, @checkin, @checkout, @vehicle, @totalperson, @totalchildren, @childrenage, @hotel, @meal, @message, @det1, @det2, @det3, @det4, @det5, @det6, @det7, @det8, @det9, @det10, @Entrydate, @Modifydate, @pagelink, @Status, @EnquiryType, @uploadfile)";

            string cs = ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(sqlquery, con))
                {
                    // Add parameters
                    cmd.Parameters.AddWithValue("@webId", WebID);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@cityfrom", cityfrom);
                    cmd.Parameters.AddWithValue("@cityto", cityto);
                    cmd.Parameters.AddWithValue("@placetocover", placetocover);
                    cmd.Parameters.AddWithValue("@travelDate", travelDate);
                    cmd.Parameters.AddWithValue("@startDate", startDate);
                    cmd.Parameters.AddWithValue("@endDate", endDate);
                    cmd.Parameters.AddWithValue("@checkin", checkin);
                    cmd.Parameters.AddWithValue("@checkout", checkout);
                    cmd.Parameters.AddWithValue("@vehicle", vehicle);
                    cmd.Parameters.AddWithValue("@totalperson", totalperson);
                    cmd.Parameters.AddWithValue("@totalchildren", totalchildren);
                    cmd.Parameters.AddWithValue("@childrenage", childrenage);
                    cmd.Parameters.AddWithValue("@hotel", hotel);
                    cmd.Parameters.AddWithValue("@meal", meal);
                    cmd.Parameters.AddWithValue("@message", message);
                    cmd.Parameters.AddWithValue("@det1", det1);
                    cmd.Parameters.AddWithValue("@det2", det2);
                    cmd.Parameters.AddWithValue("@det3", det3);
                    cmd.Parameters.AddWithValue("@det4", det4);
                    cmd.Parameters.AddWithValue("@det5", det5);
                    cmd.Parameters.AddWithValue("@det6", det6);
                    cmd.Parameters.AddWithValue("@det7", det7);
                    cmd.Parameters.AddWithValue("@det8", det8);
                    cmd.Parameters.AddWithValue("@det9", det9);
                    cmd.Parameters.AddWithValue("@det10", det10);
                    cmd.Parameters.AddWithValue("@Entrydate", cstTime.ToString("dd-MMM-yyyy HH:mm:ss tt"));
                    cmd.Parameters.AddWithValue("@Modifydate", cstTime.ToString("dd-MMM-yyyy HH:mm:ss tt"));
                    cmd.Parameters.AddWithValue("@pagelink", pagelink);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@EnquiryType", enquiryType);
                    cmd.Parameters.AddWithValue("@uploadfile", uploadfile);

                    //// Execute the insert query
                    //con.Open();
                    //cmd.ExecuteNonQuery();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                        }
                    }
                }
            }
        }

        public static int SaveEnquiryDetailsAndReturnId(string name, string phone, string email, string cityfrom, string cityto, string placetocover, string travelDate, string startDate, string endDate, string checkin, string checkout, string vehicle, string totalperson, string totalchildren, string childrenage, string hotel, string meal, string message,
            string det1, string det2, string det3, string det4, string det5, string det6, string det7, string det8, string det9, string det10, string pagelink,  string status, string enquiryType, string uploadfile)
        {
            int insertId = 0;
            DateTime timeUtc = System.DateTime.UtcNow;
            TimeZoneInfo cstZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            DateTime cstTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, cstZone);

            string sqlquery = "INSERT INTO enquiry(WebId, name, phone, email, cityfrom, cityto, placetocover, traveldate, startDate, enddate, checkin, checkout, vehicle, totalperson, totalchildren, childrenage, hotel, meal, [message], det1, det2, det3, det4, det5, det6, det7, det8, det9, det10, Entrydate, Modifydate, pagelink, Status, EnquiryType, uploadfile) " +
                              "VALUES (@webId, @name, @phone, @email, @cityfrom, @cityto, @placetocover, @travelDate, @startDate, @endDate, @checkin, @checkout, @vehicle, @totalperson, @totalchildren, @childrenage, @hotel, @meal, @message, @det1, @det2, @det3, @det4, @det5, @det6, @det7, @det8, @det9, @det10, @Entrydate, @Modifydate, @pagelink, @Status, @EnquiryType, @uploadfile);" +
                              "SELECT SCOPE_IDENTITY();"; // Get the insert ID

            string cs = ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(sqlquery, con))
                {
                    con.Open();
                    // Add parameters
                    cmd.Parameters.AddWithValue("@webId", WebID);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@cityfrom", cityfrom);
                    cmd.Parameters.AddWithValue("@cityto", cityto);
                    cmd.Parameters.AddWithValue("@placetocover", placetocover);
                    cmd.Parameters.AddWithValue("@travelDate", travelDate);
                    cmd.Parameters.AddWithValue("@startDate", startDate);
                    cmd.Parameters.AddWithValue("@endDate", endDate);
                    cmd.Parameters.AddWithValue("@checkin", checkin);
                    cmd.Parameters.AddWithValue("@checkout", checkout);
                    cmd.Parameters.AddWithValue("@vehicle", vehicle);
                    cmd.Parameters.AddWithValue("@totalperson", totalperson);
                    cmd.Parameters.AddWithValue("@totalchildren", totalchildren);
                    cmd.Parameters.AddWithValue("@childrenage", childrenage);
                    cmd.Parameters.AddWithValue("@hotel", hotel);
                    cmd.Parameters.AddWithValue("@meal", meal);
                    cmd.Parameters.AddWithValue("@message", message);
                    cmd.Parameters.AddWithValue("@det1", det1);
                    cmd.Parameters.AddWithValue("@det2", det2);
                    cmd.Parameters.AddWithValue("@det3", det3);
                    cmd.Parameters.AddWithValue("@det4", det4);
                    cmd.Parameters.AddWithValue("@det5", det5);
                    cmd.Parameters.AddWithValue("@det6", det6);
                    cmd.Parameters.AddWithValue("@det7", det7);
                    cmd.Parameters.AddWithValue("@det8", det8);
                    cmd.Parameters.AddWithValue("@det9", det9);
                    cmd.Parameters.AddWithValue("@det10", det10);
                    cmd.Parameters.AddWithValue("@Entrydate", cstTime.ToString("dd-MMM-yyyy HH:mm:ss tt"));
                    cmd.Parameters.AddWithValue("@Modifydate", cstTime.ToString("dd-MMM-yyyy HH:mm:ss tt"));
                    cmd.Parameters.AddWithValue("@pagelink", pagelink);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@EnquiryType", enquiryType);
                    cmd.Parameters.AddWithValue("@uploadfile", uploadfile);

                    // Execute the insert query and get the insert ID
                    insertId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return insertId;
        }
    }

