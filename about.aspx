<%@ Page Language="C#" AutoEventWireup="true" CodeFile="about.aspx.cs" Inherits="about" %>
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
    <title>MTC || About Us</title>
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
	<link href="css/animate.css" rel="stylesheet">
	<!-- Magnific Popup Core Css File -->
	<link rel="stylesheet" href="/css/magnific-popup.css">
	<!-- Mouse Cursor Css File -->
	<link rel="stylesheet" href="/css/mousecursor.css">
	<!-- Main Custom Css -->
		<link href="/css/custom.css?ref=10" rel="stylesheet" media="screen">

    <style>
        .img-about{
            height:500px !important;
            width:auto;
        }
    </style>

</head>
<body>

    <form runat="server" id="form1">
  <hd:head ID="header" runat="server" />

    <!-- Page Header Start -->
	<div class="page-header">
		<div class="container">
			<div class="row align-items-center">
				<div class="col-lg-12">
					<!-- Page Header Box Start -->
					<div class="page-header-box">
						<h1 class="text-anime-style-2" data-cursor="-opaque"><span>About</span> Us</h1>
						<nav class="wow fadeInUp">
							<ol class="breadcrumb">
								<li class="breadcrumb-item"><a href="/">Home</a> > </li>
								<li class="breadcrumb-item active" aria-current="page">about us</li>
							</ol>
						</nav>
					</div>
					<!-- Page Header Box End -->
				</div>
			</div>
		</div>
	</div>
	<!-- Page Header End -->


    

    <!-- Page About Us Start -->
    <div class="about-us page-about-us">
        <div class="container">
            <div class="row align-items-center">
                <div class="col-lg-6">
                    <!-- About Image Start -->
                    <div class="about-image">
                        <div class="about-img-1">
                            <figure class="image-anime reveal">
                                <img src="images/Photos/gases_s.jpg" alt="" class="img-about">
                            </figure>
                        </div>

                     <%--   <div class="about-img-2">
                            <figure class="image-anime reveal">
                                <img src="images/Photos/About/NItrogen_gases.webp" alt="">
                            </figure>
                        </div>--%>

                    </div>
                    <!-- About Image End -->
                </div>

                <div class="col-lg-6">
                    <!-- About Content Start -->
                    <div class="about-content">
                        <!-- Section Title Start -->
                        <div class="section-title">
                            <h3 class="wow fadeInUp">about us</h3>
                        
                            <h2 class="text-anime-style-2" data-cursor="-opaque"><span> Your Journey to Smarter, </span> Solutions Begins Here</h2>
                            <p class="wow fadeInUp" data-wow-delay="0.25s">
                                With a legacy spanning over 30 years, MTC Group stands as the trusted name across North Bengal in industrial and medical gas
                                manufacturing, green energy, and strategic financial market. Our diversified presence reflects a commitment to excellence and
                                sustainability. We promise to provide you with long-term value creation.</p>
                            <p class="wow fadeInUp" data-wow-delay="0.5s">Based in Siliguri, we began our journey with the production and supply of high-purity
                                gases, which we catered to government agencies, infrastructure giants, and global corporations. Today, we proudly operate modern
                                manufacturing facilities along with our in-house cylinder testing unit, meeting the highest safety and quality standards.</p>
                        </div>
                        <!-- Section Title End -->

                        <!-- About Us Body Start -->
                        <div class="about-us-body wow fadeInUp" data-wow-delay="0.5s">
                            <ul>
                                    <li>30 years of experience</li>
                                    <li>Advanced facilities & labs</li>
                                    <li>Cleaner fuel alternatives</li>
                                    <li>Skilled team</li>
                                </ul>
                        </div>
                        <!-- About Us Body End -->
                    </div>
                    <!-- About Content End -->
                </div>
            </div>
        </div>
    </div>
    <!-- Page About Us End -->

  
     <!-- Our Serviceds Section Start -->
     <div class="our-services boxex">
        <!-- Expertise Experience Section Start -->
        <div class="expertise-experience">
            <div class="container">
                <div class="row align-items-center">
                    <div class="col-lg-6">
                        <!-- Expertise Experience Content Start -->
                        <div class="expertise-experience-content">
                            <!-- Section Title Start -->
                            <div class="section-title">   
                                <h2 class="text-anime-style-2 " data-cursor="-opaque"><span>Delivering </span>  Eco-Friendly Fuel Alternatives</h2>
                                <p class="wow fadeInUp" data-wow-delay="0.25s">
                                    As the world is moving towards sustainability, this global shift made us introduce Siliguri’s first biomass briquette and pellet plant under our
                                    green energy vertical, <b><i>Genisys Biofuel.</i></b>  Backed by a dedicated R&D team, our biofuel solutions are known for their high calorific value, offering industries a cleaner, more efficient fuel alternative. </p>

                          
                            </div>
                            <!-- Section Title End -->

                            <!-- Expertise Experience Body Start -->
                            <div class="expertise-experience-body wow fadeInUp" data-wow-delay="0.5s">
                                <ul>
                                    <li>4200 - 4500</li>
                                    <li>Moisture > 5%</li>
                                    <li>Ash Content > 2%</li>
                                    <li>Sustainable Biofuel</li>
                                    <li>Ash Collection and proper disposal</li>
                                
                                </ul>
                            </div>
                            <!-- Expertise Experience Body Body End -->
                        </div>
                        <!-- Expertise Experience Content End -->
                    </div>

                    <div class="col-lg-6">
                        <!-- Expertise Experience Image Start -->
                        <div class="expertise-experience-img">
                            <figure class="image-anime reveal">
                                <img src="images/Photos/bio_12.jpg" alt="Bio-Fuel MTC">
                            </figure>
                        </div>
                        <!-- Expertise Experience Image End -->
                    </div>

                </div>

             <div class="row align-items-center about-x">

                     <div class="col-lg-5">
                        <!-- Expertise Experience Image Start -->
                        <div class="expertise-experience-img">
                            <figure class="image-anime reveal fig">
                                <img src="images/Photos/Division/Trading.webp" class="about_xx" alt="Trading MTC">
                            </figure>
                        </div>
                        <!-- Expertise Experience Image End -->
                    </div>


                    <div class="col-lg-7">
                        <!-- Expertise Experience Content Start -->
                        <div class="expertise-experience-content">
                            <!-- Section Title Start -->
                            <div class="section-title">   
                                <h2 class="text-anime-style-2 " data-cursor="-opaque"><span>Building a</span> Financial Future</h2>
                                <p class="wow fadeInUp" data-wow-delay="0.25s">Expanding beyond manufacturing, MTC Mercantile marked our entry into the world of financial services.
                                    We manage a diverse investment portfolio through thorough market research and strategies built for future readiness. </p>               
                            </div>

                        </div>
                        <!-- Expertise Experience Content End -->
                    </div>

                   

                </div>
            </div>
        </div>
        <!-- Expertise Experience Section End -->

        

        <!-- Intro Clinic Video Section Start -->
        <div class="intro-clinic-video">
            <div class="container-fluid">
                <div class="row">
                    <div class="col-lg-12">
                        <!-- Visit Clinic Start -->
                        <div class="visit-clinic parallaxie">
                            <!-- Visit Clinic Content Start -->
                            <div class="visit-clinic-content">
                                <!-- Section Title Start -->
                                <div class="section-title">
                                    <h3 class="wow fadeInUp">Visit Our Facility</h3>
                                    <h2 class="text-anime-style-2" data-cursor="-opaque">Complete Gas & Energy Solutions for All Industries</h2>
                                </div>
                                <!-- Section Title End -->
    
                               
                            </div>
                            <!-- Visit Clinic Content End -->                      
                        </div>
                        <!-- Visit Clinic End -->
                    </div>
                </div>
            </div>
        </div>
        <!-- Intro Clinic Video Section End -->

        



        <!-- Our Counter Section Start -->
        <div class="our-counter">
            <div class="container">
                <div class="row">
                    <div class="col-lg-3 col-md-6">
                        <!-- Counter Item Start -->
                        <div class="counter-item">
                            <!-- Counter Title Start -->
                            <div class="counter-title">
                                <h2><span class="counter">300</span>+</h2>
                                <h3>companies served</h3>
                            </div>
                            <!-- Counter Title End -->                     

                           
                        </div>
                        <!-- Counter Item End -->
                    </div>

                    <div class="col-lg-3 col-md-6 ">
                        <!-- Counter Item Start -->
                        <div class="counter-item">
                            <!-- Counter Title Start -->
                            <div class="counter-title">
                                <h2><span class="counter">600</span>+</h2>
                                <h3>Projects  Delivered</h3>
                            </div>
                            <!-- Counter Title End -->                     

                          
                        </div>
                        <!-- Counter Item End -->
                    </div>

                    <div class="col-lg-3 col-md-6">
                        <!-- Counter Item Start -->
                        <div class="counter-item">
                            <!-- Counter Title Start -->
                            <div class="counter-title">
                                <h2><span class="counter">1500</span>+</h2>
                                <h3>happy customers</h3>
                            </div>
                            <!-- Counter Title End -->                     

                        </div>
                        <!-- Counter Item End -->
                    </div>

                    <div class="col-lg-3 col-md-6">
                        <!-- Counter Item Start -->
                        <div class="counter-item">
                            <!-- Counter Title Start -->
                            <div class="counter-title">
                                <h2><span class="counter">150</span>+</h2>
                                <h3>Employee staff</h3>
                            </div>
                            <!-- Counter Title End -->                     

                           
                        </div>
                        <!-- Counter Item End -->
                    </div>
                </div>
            </div>
        </div>
        <!-- Our Counter Section End -->

       

        <!-- Icon Start Image Start -->
        <div class="icon-star-image">
            <img src="images/icon-star.png" alt="">
        </div>
        <!-- Icon Start Image End -->
    </div>

    
    <!-- Our Serviceds Section End -->

        <ft:footer ID="head1" runat="server" />
</form>


  
    <!-- Jquery Library File -->
    <script src="/js/jquery-3.7.1.min.js"></script>
    <!-- Bootstrap js file -->
    <script src="/js/bootstrap.min.js"></script>
    <!-- Validator js file -->
    <script src="/js/validator.min.js"></script>
    <!-- SlickNav js file -->
    <script src="/js/jquery.slicknav.js"></script>
    <!-- Swiper js file -->
    <script src="/js/swiper-bundle.min.js"></script>
    <!-- Counter js file -->
    <script src="/js/jquery.waypoints.min.js"></script>
    <script src="/js/jquery.counterup.min.js"></script>
    <!-- Magnific js file -->
    <script src="/js/jquery.magnific-popup.min.js"></script>
    <!-- SmoothScroll -->
    <script src="/js/SmoothScroll.js"></script>
    <!-- Parallax js -->
    <script src="/js/parallaxie.js"></script>
    <!-- MagicCursor js file -->
    <script src="/js/gsap.min.js"></script>
    <script src="/js/magiccursor.js"></script>
    <!-- Text Effect js file -->
    <script src="/js/SplitText.js"></script>
    <script src="/js/ScrollTrigger.min.js"></script>
    <!-- YTPlayer js File -->
    <script src="/js/jquery.mb.YTPlayer.min.js"></script>
    <!-- Wow js file -->
    <script src="/js/wow.js"></script>
    <!-- Main Custom js file -->
    <script src="/js/function.js"></script>
    
	<script src="/demo.awaikenthemes.com/assets/js/theme-panel.js"></script>
</body>
</html>
