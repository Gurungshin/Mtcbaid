<%@ Control Language="C#" AutoEventWireup="true" CodeFile="header.ascx.cs" Inherits="header" %>

<style>
   
    .header-top {
    position: fixed;   /* stick on scroll */
    top: 0;             /* at the very top */
    left: 0;
    width: 100%;
    z-index: 10;      /* higher than navbar */
    padding: 5px 0;
    font-size: 14px;
}

/* Navbar should stick below header-top */
.navbar {
    position: sticky;
    top: 40px;   /* height of header-top (adjust if needed) */
    z-index: 9;
}


/* Stick entire header (top bar + navbar) */
.main-header {
    position: fixed !important;
    top: 40px;
    left: 0;
    width: 100%;
    z-index: 8;
    background: #fff;
    box-shadow: 0 2px 6px rgba(0,0,0,0.1);
}

/* Add space below header so content is not hidden */
body {
    padding-top: 110px; /* adjust height (header-top + navbar combined) */
}

@media screen and (max-width: 600px) {
  .main-header {
    position: fixed !important;
    top: 20px;
    left: 0;
}

    .header-top {
    position: fixed;   /* stick on scroll */
    top: 0;             /* at the very top */
    left: 0;
    width: 100%;
    z-index: 500;      /* higher than navbar */
    
}
  
}

/* Styling for top bar */



</style>

<div class="header-top">
    <div class="container">
        <div class="row">
            <div class="col-md-6 col-6">
                <p class="info">
                    <img src="/images/Photos/call.png" class="icon-pic" alt="Phone" style="margin-top: -3px;">
                    <a class="call" href="tel:+91 96798 31105">Call us :- +91 96798 31105 </a></p>

            </div>
            <div class="col-md-6 col-6">
                <p class="info ems">
                    <img src="/images/Photos/Email.png" class="icon-pic" alt="Phone" style="margin-top: 5px;"><a style="margin-left: 5px;" href="mailto:info@mtcbaid.com">Mail: info@mtcbaid.com</a>
                    <a style="margin-left: 5px;" class="box-mail" href="mailto:sales@mtcbaid.com">&nbsp; sales@mtcbaid.com</a>
                </p>
            </div>


        </div>
    </div>
</div>

<header class="main-header ">
    <div class="header-sticky  sticky-top ">
        <nav class="navbar navbar-expand-lg">
            <div class="container">
                <!-- Logo Start -->
                <a class="navbar-brand" href="/">
                    <img src="/images/mtc.png" alt="Logo" width="70" height="auto">
                </a>
                <!-- Logo End -->

                <!-- Main Menu Start -->
                <div class="collapse navbar-collapse main-menu">
                    <div class="nav-menu-wrapper">
                        <ul class="navbar-nav mr-auto" id="menu">
                            <li class="nav-item"><a class="nav-link" href="/">Home</a></li>
                            <li class="nav-item"><a class="nav-link" href="/about">About Us</a></li>

                            <li class="nav-item submenu"><a class="nav-link" href="#">Our Division</a>
                                <ul>
                                    <li class="nav-item"><a class="nav-link" href="/service">MTC India Gases</a></li>
                                    <li class="nav-item"><a class="nav-link" href="/MTC_Air_Liquid">MTC Air Liquid</a></li>
                                    <li class="nav-item"><a class="nav-link" href="/MTC_Genisys_Biofuel">Genisys Biofuel</a></li>
                                    <li class="nav-item"><a class="nav-link" href="/MTC_Energies">MTC Energies</a></li>
                                    <li class="nav-item"><a class="nav-link" href="/MTC_Mercantile">MTC Mercantile</a></li>

                                </ul>
                            </li>

                            <li class="nav-item"><a class="nav-link" href="/gallery">Gallery </a></li>
                            <li class="nav-item"><a class="nav-link" href="/contact">Contact Us</a></li>


                        </ul>
                    </div>

                    <div class="header-btn d-inline-flex">
                        <a href="#" class="btn-default glow-1" id="openModal">Get Quotes</a>
                    </div>

                </div>
                <!-- Main Menu End -->
                <div class="navbar-toggle"></div>
            </div>
        </nav>
        <div class="responsive-menu"></div>
    </div>
</header>
<!-- Header End -->

<div id="myModal" class="modal">
    <div class="modal-content">
        <span class="close">&times;</span>
        <div class="appointment-form">
            <div class="hero-appointment-form-title">
                <h2 class="text-anime-style-2"><span>Get</span> Started</h2>
                <p class="wow fadeInUp">Easily schedule your appointment by a Filling out our simple form</p>
            </div>
            <!-- Form Start -->
            <!-- Honeypot field (hidden from users) -->
            <asp:TextBox ID="txtHiddenTrap1" runat="server" Style="display: none;" />
            <div class="row">
                <div class="form-group col-md-12 mb-4">
                    <input type="text" runat="server" class="form-control" id="hname" placeholder="Enter Name">
                    <div class="help-block with-errors"></div>
                </div>

                <div class="form-group col-md-12 mb-4">
                    <input type="text" runat="server" class="form-control" id="hemail" placeholder="Enter Email">
                    <div class="help-block with-errors"></div>
                </div>

                <div class="form-group col-md-12 mb-4">
                    <input type="text" runat="server" class="form-control" id="hphone" placeholder="Phone Number">
                    <div class="help-block with-errors"></div>
                </div>

                <div class="form-group col-md-12 mb-4">
                    <select name="services" runat="server" class="form-control form-select" id="hservices">
                        <option value="" disabled selected>select service</option>
                        <option value="MTC India Gases">MTC India Gases</option>
                        <option value="MTC Air Liquid">MTC Air Liquid</option>
                        <option value="Genisys Biofuel">Genisys Biofuel</option>
                        <option value="MTC Energies">MTC Energies</option>
                        <option value="MTC Mercantile">MTC Mercantile</option>
                    </select>
                    <div class="help-block with-errors"></div>
                </div>

                <div class="form-group col-md-12 mb-5">
                    <input type="date" runat="server" class="form-control" id="date">
                    <div class="help-block with-errors"></div>
                </div>

                <div class="col-md-12 form-group">
                                       <asp:Button runat="server" OnClick="Unnamed_Click" OnClientClick="return validatepak124();" CssClass="btn-default" Text="Get Started" />
                    <div id="msgSubmit" class="h3 hidden"></div>
                </div>
            </div>

            <!-- Form End -->
        </div>
    </div>
</div>
<script type="text/javascript">
    function validatepak124() {
        var name = document.getElementById("<%= hname.ClientID %>");
        var phone = document.getElementById("<%= hphone.ClientID %>");
        var email = document.getElementById("<%= hemail.ClientID %>");
        var hservices = document.getElementById("<%= hservices.ClientID %>");
        var date = document.getElementById("<%= date.ClientID %>");

        // Validate Name
        if (name.value.trim() === "") {
            alert("Please enter the Name");
            name.focus();
            return false;
        }

        // Validate Phone Number
        var phonePattern = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
        if (phone.value.trim() === "") {
            alert("Please enter the Contact No.");
            phone.focus();
            return false;
        } else if (!phonePattern.test(phone.value)) {
            alert("Please enter a valid Contact No.");
            phone.focus();
            return false;
        }

        // Validate Email
        var emailPattern = /\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*/;
        if (email.value.trim() === "") {
            alert("Please enter the Email ID");
            email.focus();
            return false;
        } else if (!emailPattern.test(email.value)) {
            alert("Please enter a valid Email ID");
            email.focus();
            return false;
        }

        // Validate Name
        if (hservices.value.trim() === "") {
            alert("Please select the Serice");
            hservices.focus();
            return false;
        }
        if (date.value.trim() === "") {
            alert("Please select the date");
            date.focus();
            return false;
        }
        return true;
    }
</script>
