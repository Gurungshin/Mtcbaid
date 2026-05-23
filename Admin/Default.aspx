<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Admin/MasterPage.master" CodeFile="Default.aspx.cs" Inherits="Admin_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- Content Wrapper. Contains page content -->
    <div class="content-wrapper">
        <!-- Content Header (Page header) -->
        <section class="content-header">
            <div class="container-fluid">
                <div class="row mb-2">
                    <div class="col-sm-6">
                        <h1>Enquiry List</h1>
                    </div>
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Home</a></li>
                            <li class="breadcrumb-item active">Enquiry</li>
                        </ol>
                    </div>
                </div>
            </div>
            <!-- /.container-fluid -->
        </section>

        <!-- Main content -->
        <section class="content">

            <!-- Default box -->
            <div class="card">
                <div class="card-header">
                    <h3 class="card-title">Enquiry List</h3>

                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                            <i class="fas fa-minus"></i>
                        </button>
                        <button type="button" class="btn btn-tool" data-card-widget="remove" title="Remove">
                            <i class="fas fa-times"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <asp:Button Text="Show All" CssClass="btn btn-success" OnClick="Unnamed_Click" runat="server" />
                    <hr />
                    <table id="example1" class="table table-bordered table-striped">
    <thead>
        <tr>
            <th id="headerSNo">S.No</th>
            <th id="headerDate">Date</th>
            <th id="headerName">Name</th>
            <th id="headerPhone">Phone</th>
            <th id="headerEmail">Email</th>
            <th id="headerDet1">Subject</th>
            <th id="headerDet2">Service</th>
            <th id="headertravelDate">travelDate</th>
            <th id="headerMsg">Message</th>

       <%--     <th id="headercityFrom">Pickup</th>
            <th id="headercityTo">Drop</th>
            --%>

           <%-- 
            <th id="headerService">Service</th>
            <th id="headerPlaceToCover">Place To Cover</th>
            <th id="headerStartDate">Start Date</th>
            <th id="headerEndDate">End Date</th>
            <th id="headerCheckIn">Check-In</th>
            <th id="headerCheckOut">Check-Out</th>
            <th id="headerVehicle">Vehicle</th>
            <th id="headerTotalPerson">Total Person</th>
            <th id="headerTotalChildren">Total Children</th>
            <th id="headerChildrenAge">Children Age</th>
            <th id="headerHotel">Hotel</th>
            <th id="headerMeal">Meal</th>
           
            <th id="headerDet3">Det3</th>
            <th id="headerDet4">Det4</th>
            <th id="headerDet5">Det5</th>
            <th id="headerDet6">Det6</th>
            <th id="headerDet7">Det7</th>
            <th id="headerDet8">Det8</th>
            <th id="headerDet9">Det9</th>
            <th id="headerDet10">Det10</th>
            <th id="headerStatus">Status</th>
            <th id="headerEnquiryType">Enquiry Type</th>
            <th id="headerUploadFile">Upload File</th>--%>
           
        </tr>
    </thead>
    <tbody>
        <asp:Repeater ID="PList" runat="server">
            <ItemTemplate>
                <tr>
                    <td class="columnSNo"><a target="_blank" href="<%# Eval("pagelink") %>"><%# Container.ItemIndex + 1 %></a></td>
                    <td class="columnDate"><%# Convert.ToDateTime(Eval("Entrydate")).ToString("dd-MMM HH:mm") %></td>
                    <td class="columnName"><%# Eval("name") %></td>
                    <td class="columnPhone"><a href="tel:<%# Eval("phone") %>"><%# Eval("phone") %></a></td>
                    <td class="columnEmail"><a href="mailto:<%# Eval("email") %>"><%# Eval("email") %></a></td>
                    <td class="columnDet1"><%# Eval("det1") %></td>
<td class="columnDet2"><%# Eval("det2") %></td>
                     <th id="columntravelDate"><%# Eval("travelDate") %></th>
                    <td class="columnMsg"><%# Eval("message") %></td>
                   <%-- <th id="columncityFrom"><%# Eval("cityFrom") %></th>
                    <th id="columncityTo"><%# Eval("cityTo") %></th>
                   --%>

                    <%--
                    <td class="columnService"><%# Eval("det1") %></td>
                    <td class="columnPlaceToCover"><%# Eval("placetocover") %></td>
                    <td class="columnStartDate"><%# Eval("startDate") %></td>
                    <td class="columnEndDate"><%# Eval("enddate") %></td>
                    <td class="columnCheckIn"><%# Eval("checkin") %></td>
                    <td class="columnCheckOut"><%# Eval("checkout") %></td>
                    <td class="columnVehicle"><%# Eval("vehicle") %></td>
                    <td class="columnTotalPerson"><%# Eval("totalperson") %></td>
                    <td class="columnTotalChildren"><%# Eval("totalchildren") %></td>
                    <td class="columnChildrenAge"><%# Eval("childrenage") %></td>
                    <td class="columnHotel"><%# Eval("hotel") %></td>
                    <td class="columnMeal"><%# Eval("meal") %></td>
                    
                    <td class="columnDet3"><%# Eval("det3") %></td>
                    <td class="columnDet4"><%# Eval("det4") %></td>
                    <td class="columnDet5"><%# Eval("det5") %></td>
                    <td class="columnDet6"><%# Eval("det6") %></td>
                    <td class="columnDet7"><%# Eval("det7") %></td>
                    <td class="columnDet8"><%# Eval("det8") %></td>
                    <td class="columnDet9"><%# Eval("det9") %></td>
                    <td class="columnDet10"><%# Eval("det10") %></td>
                    <td class="columnStatus"><%# Eval("Status") %></td>
                    <td class="columnEnquiryType"><%# Eval("EnquiryType") %></td>
                    <td class="columnUploadFile"><%# Eval("uploadfile") %></td>--%>
                   
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
<%--<script type="text/javascript">
    window.onload = function () {
        // Add a small delay to ensure data is fully loaded
        setTimeout(function () {
            // Define all the column classes for each column
            let columnClasses = [
                'columnSNo', 'columnDate', 'columnName', 'columnPhone', 'columnEmail', 'columnMsg', 'columnService',
                'columnPlaceToCover', 'columnStartDate', 'columnEndDate', 'columnCheckIn', 'columnCheckOut',
                'columnVehicle', 'columnTotalPerson', 'columnTotalChildren', 'columnChildrenAge', 'columnHotel', 'columnMeal',
                'columnDet1', 'columnDet2', 'columnDet3', 'columnDet4', 'columnDet5', 'columnDet6', 'columnDet7',
                'columnDet8', 'columnDet9', 'columnDet10', 'columnStatus', 'columnEnquiryType', 'columnUploadFile'
            ];

            let table = document.getElementById("example1");
            let rows = table.getElementsByTagName("tr");

            // Loop through each column class and check if all rows in the column are empty
            columnClasses.forEach(function (columnClass) {
                let isColumnEmpty = true;
                // Loop through each row (excluding the header row)
                for (let i = 1; i < rows.length; i++) {
                    let cell = rows[i].querySelector(`.${columnClass}`);
                    if (cell && cell.textContent.trim() !== "") {
                        isColumnEmpty = false;
                        break;
                    }
                }

                // If all values in the column are blank, hide the column
                if (isColumnEmpty) {
                    // Hide the column header
                    let headerCell = document.getElementById(`header${columnClass.replace('column', '')}`);
                    if (headerCell) {
                        headerCell.style.display = 'none';
                    }

                    // Hide all cells in the column
                    for (let i = 0; i < rows.length; i++) {
                        let cell = rows[i].querySelector(`.${columnClass}`);
                        if (cell) {
                            cell.style.display = 'none';
                        }
                    }
                }
            });
        }, 500); // Adjust delay as needed
    }
</script>--%>


                </div>
               
            </div>
            <!-- /.card -->

        </section>
        <!-- /.content -->
    </div>
    <!-- /.content-wrapper -->
</asp:Content>
