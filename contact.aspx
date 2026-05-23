<%@ Page Language="C#" AutoEventWireup="true" CodeFile="contact.aspx.cs" Inherits="contact" %>

<%@ Register Src="footer.ascx" TagPrefix="ft" TagName="footer" %>
<%@ Register Src="header.ascx" TagPrefix="hd" TagName="head" %>
<!DOCTYPE html>
<html lang="zxx">

<head>
    <!-- Meta -->
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <meta name="description" content="">
    <meta name="keywords" content="">
    <meta name="author" content="Awaiken">
    <!-- Page Title -->
    <title>MTC || Contact</title>
    <!-- Favicon Icon -->
    <link rel="shortcut icon" type="image/x-icon" href="/images/mtc.png">
    <!-- Google Fonts Css-->
    <link rel="preconnect" href="https://fonts.googleapis.com/">
    <link rel="preconnect" href="https://fonts.gstatic.com/" crossorigin>

    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@100;200;300;400;500;600;700;800&amp;display=swap" rel="stylesheet">
    <!-- Bootstrap Css -->
    <link href="/css/bootstrap.min.css" rel="stylesheet" media="screen"/>
    <!-- SlickNav Css -->
    <link href="/css/slicknav.min.css" rel="stylesheet">
    <!-- Swiper Css -->
    <link rel="stylesheet" href="/css/swiper-bundle.min.css">
    <!-- Font Awesome Icon Css-->
    <link href="/css/all.css" rel="stylesheet" media="screen">
    <!-- Animated Css -->
    <link href="/css/animate.css" rel="stylesheet">
    <!-- Magnific Popup Core Css File -->
    <link rel="stylesheet" href="/css/magnific-popup.css">
    <!-- Mouse Cursor Css File -->
    <link rel="stylesheet" href="/css/mousecursor.css">
    <!-- Main Custom Css -->
    	<link href="/css/custom.css?ref=10" rel="stylesheet" media="screen">
</head>
<body>

    <form runat="server" id="form1">
        <hd:head ID="header" runat="server" />


        <div class="page-header">
            <div class="container">
                <div class="row">
                    <div class="col-lg-12">

                        <div class="page-header-box">
                            <h1 class="text-anime-style-2" data-cursor="-opaque">Contact<span> Us</span></h1>
                            <nav class="wow fadeInUp">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="/">Home > </a></li>
                                    <li class="breadcrumb-item active" aria-current="page">contact us</li>
                                </ol>
                            </nav>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="page-contact">
            <div class="container">
                <div class="row align-items-center">
                    <div class="col-lg-6">
                        <div class="contact-us-content">
                            <div class="section-title">
                                <h3 class="wow fadeInUp">contact info</h3>
                                <h2 class="text-anime-style-2" data-cursor="-opaque"><span>Connecting</span> Near & Far </h2>
                                <p class="wow fadeInUp" data-wow-delay="0.25s">For urgent gas requirements or to discuss a project, contact our team or visit our office.</p>
                            </div>

                            <div class="contact-us-info">
                                <div class="row">
                                    <div class="col-md-6">

                                        <div class="contact-us-item wow fadeInUp">
                                            <div class="icon-box">
                                                <img src="images/icon-location.svg" alt="">
                                            </div>

                                            <div class="contact-info-content">
                                                <h3>visit us on</h3>
                                                <p>
                                                    1st floor, MTC Building, 228 Sevoke Road,
                                             Siliguri, West Bengal, 734001
                                                </p>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-6">
                                        <div class="contact-us-item wow fadeInUp" data-wow-delay="0.25s">
                                            <div class="icon-box">
                                                <img src="images/icon-phone.svg" alt="">
                                            </div>

                                            <div class="contact-info-content">
                                                <h3>contact us</h3>
                                                <p>+91 96798 31105</p>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-6">
                                        <div class="contact-us-item wow fadeInUp" data-wow-delay="0.5s">
                                            <div class="icon-box">
                                                <img src="images/icon-clock.svg" alt="">
                                            </div>

                                            <div class="contact-info-content">
                                                <h3>working hours</h3>
                                                <p>Mon to Fri : 10:00am To 7:00pm</p>
                                                <p>Sat : 10:00am To 6:00pm</p>
                                                <p>Sunday : Closed </p>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-6">
                                        <div class="contact-us-item wow fadeInUp" data-wow-delay="0.75s">
                                            <div class="icon-box">
                                                <img src="images/icon-mail.svg" alt="">
                                            </div>

                                            <div class="contact-info-content">
                                                <h3>email us</h3>
                                                <p>info@mtcbaid.com </p>
                                                <p>sales@mtcbaid.com</p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-6">
                        <div class="google-map">
                            <div class="google-map-iframe">
                                <iframe src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3565.729811295344!2d88.47048099999999!3d26.657131999999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x39e4430058b56f57%3A0x1521c6308b18a0f0!2sMTC%20India%20Gases!5e0!3m2!1sen!2sin!4v1753442967755!5m2!1sen!2sin" width="600" height="450" style="border: 0;" allowfullscreen="" loading="lazy" referrerpolicy="no-referrer-when-downgrade"></iframe>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="contact-us-form">
            <div class="container">
                <div class="row align-items-center">
                    <div class="col-lg-6">

                        <div class="contact-us-img">
                            <figure class="reveal image-anime">
                                <img src="images/contact-us-img.jpg" alt="">
                            </figure>
                        </div>

                    </div>
                    <div class="col-lg-6">
                        <div class="contact-form">
                            <div class="section-title">
                                <h3 class="wow fadeInUp">contact us</h3>
                                <h2 class="text-anime-style-2" data-cursor="-opaque"><span>Get</span> In Touch With Us</h2>
                            </div>


                            <div class="wow fadeInUp" data-wow-delay="0.25s">
                                <div class="row">
                                    <div class="form-group col-md-6 mb-4">
                                        <!-- Honeypot field (hidden from users) -->
                                        <asp:TextBox ID="txtHiddenTrap" runat="server" Style="display: none;" />

                                        <input type="text"  class="form-control" id="name" placeholder="Enter Name" runat="server">
                                        <div class="help-block with-errors"></div>
                                    </div>

                                    <div class="form-group col-md-6 mb-4">
                                        <input type="text" class="form-control" id="email" placeholder="Enter Email" runat="server">
                                        <div class="help-block with-errors"></div>
                                    </div>

                                    <div class="form-group col-md-6 mb-4">
                                        <input type="text"  class="form-control" id="phone" placeholder="Phone Number" runat="server">
                                        <div class="help-block with-errors"></div>
                                    </div>

                                    <div class="form-group col-md-6 mb-4">
                                        <input type="text"  class="form-control" id="subject" placeholder="Subject" runat="server">
                                        <div class="help-block with-errors"></div>
                                    </div>

                                    <div class="form-group col-md-12 mb-5">
                                        <textarea class="form-control" id="msg" rows="5" placeholder="Your Message" runat="server"></textarea>
                                        <div class="help-block with-errors"></div>
                                    </div>

                                    <div class="col-md-12 contact-btn">
                                        <%--<button type="submit" class="btn-default">send message</button>--%>
                                        <asp:Button runat="server" OnClick="Unnamed_Click" OnClientClick="return validatepak123();" CssClass="btn-default" Text="send message" />
                                        <div id="msgSubmit" class="h3 hidden"></div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <ft:footer ID="head1" runat="server" />
    </form>
    <script type="text/javascript">
        function validatepak123() {
            var name = document.getElementById("<%= name.ClientID %>");
            var phone = document.getElementById("<%= phone.ClientID %>");
            var email = document.getElementById("<%= email.ClientID %>");
           
    
        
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

            return true;
        }
    </script>


    <!-- Jquery Library File -->
    <script src="/js/jquery-3.7.1.min.js"></script>
    <!-- Bootstrap js file -->
    <script src="/js/bootstrap.min.js"></script>
    <!-- SlickNav js file -->
    <script src="/js/jquery.slicknav.js"></script>
    <!-- Swiper js file -->
    <script src="/js/swiper-bundle.min.js"></script>
    <!-- Counter js file -->
    <script src="/js/jquery.waypoints.min.js"></script>


    <!-- Magnific js file -->
    <script src="/js/jquery.magnific-popup.min.js"></script>
    <!-- Parallax js -->
    <script src="/js/parallaxie.js"></script>
    <!-- MagicCursor js file -->
    <script src="/js/gsap.min.js"></script>
    <script src="/js/magiccursor.js"></script>

    <script src="/js/SplitText.js"></script>
    <script src="/js/ScrollTrigger.min.js"></script>

    <script src="/js/function.js"></script>
</body>


</html>
