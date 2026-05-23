<%@ Page Language="C#" AutoEventWireup="true" CodeFile="thankyou.aspx.cs" Inherits="thankyou" %>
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
    <title>MTC || Thank you</title>
	<!-- Favicon Icon -->
	<link rel="shortcut icon" type="image/x-icon" href="/images/mtc.png">
	<!-- Google Fonts Css-->
	<link rel="preconnect" href="https://fonts.googleapis.com/">
    <link rel="preconnect" href="https://fonts.gstatic.com/" crossorigin>

    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@100;200;300;400;500;600;700;800&amp;display=swap" rel="stylesheet">
	<!-- Bootstrap Css -->
	<link href="/css/bootstrap.min.css" rel="stylesheet" media="screen">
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
						<h1 class="text-anime-style-2" data-cursor="-opaque">Thank <span> you</span></h1>
						<nav class="wow fadeInUp">
							<ol class="breadcrumb">
								<li class="breadcrumb-item"><a href="/">Home > </a></li>
								<li class="breadcrumb-item active" aria-current="page">Thank you</li>
							</ol>
						</nav>
					</div>
				</div>
			</div>
		</div>
	</div>

   <%--  <div class="page-contact">
        <div class="container">
            <div class="row align-items-center">
                <div class="col-lg-12">
                    <div class="contact-us-content">
                        <div class="section-title">
                            <h3 class="wow fadeInUp">contact info</h3>
                            <h2 class="text-anime-style-2" data-cursor="-opaque"><span>Connecting</span> Near & Far </h2>
                            <p class="wow fadeInUp" data-wow-delay="0.25s">For urgent gas requirements or to discuss a project, contact our team or visit our office.</p>
                        </div>
            
                        
                    </div>
                </div>
                
            </div>
        </div>
     </div>--%>
		 <div class="page-contact">
   <div class="container">
      <div class="row align-items-center">
         <div class="col-lg-12">
            <div class="contact-us-content">
               <div class="section-title">
                  <h3 class="wow fadeInUp">Thank You!</h3>
                 
                  <p class="wow fadeInUp" data-wow-delay="0.25s">We appreciate you taking the time to reach out to us. Our team will get back to you shortly.</p>
               </div>

              

            </div>
         </div>
      </div>
   </div>
</div>

	

            <ft:footer ID="head1" runat="server" />
</form>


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
