<%@ Control Language="C#" AutoEventWireup="true" CodeFile="footer.ascx.cs" Inherits="footer" %>
 <div class="icon-bar">
        <a href="tel:+91 96798 31105" class="facebook heartbeat"><i class="fa fa-phone"></i></a> 
        <a href="https://api.whatsapp.com/send?phone=919679831105&text=Hello%20I%20want%20to%20know%20more" class="twitter heartbeat"><i class="fab fa-whatsapp"></i></a> 
 </div>


  <div class="container-fluid sec ">
       <img src="images/Photos/Untitled-112.png" alt="">
  </div>

  <!-- Footer Start -->
  <footer class="main-footer">
      <div class="container">
          <div class="row">
              <div class="col-lg-4">
                  <!-- About Footer Start -->
                  <div class="about-footer">
                      <!-- Footer Logo Start -->
                      <div class="footer-logo">
                          <img src="/images/mtc.png" alt="">
                      </div>
                      <!-- Footer Logo End -->

                      <!-- About Footer Content Start -->
                      <div class="about-footer-content">
                          <p>Whether you are looking for reliable gas supply, cleaner energy solutions, or a trusted business partner, we’re here to help you move forward. Reach
                              out to us for product inquiries, partnerships, or custom requirements.</p>
                       </div>
                       <!-- About Footer Content End -->
                   </div>
                  <!-- About Footer End -->
              </div>
              <div class="col-lg-3 col-md-4">
                  <!-- Footer Quick Links Start -->
                  <div class="footer-links footer-quick-links">
                      <h3>quick links</h3>
                      <ul>                            
                          <li><a href="/">Home</a></li>
                          <li><a href="/about">About us</a></li>
                          <li><a href="/gallery">Gallery</a></li>
                          <li><a href="/contact">Contact Us</a></li>
                      </ul>
                  </div>
                  <!-- Footer Quick Links End -->
              </div>

              <div class="col-lg-3 col-md-4">
                  <!-- Footer Social Links Start -->
                  <div class="footer-links footer-social-links">
                      <h3>social media</h3>
                      <ul>                            
                          <li><a href="#">Facebook</a></li>
                          <li><a href="#">Instagram</a></li>
                          <li><a href="#">Youtube</a></li>
                          <li><a href="#">Twitter</a></li>
                      </ul>
                  </div>
                  <!-- Footer Social Links End -->
              </div>

              <div class="col-lg-2 col-md-4">
                  <!-- Footer Contact Links Start -->
                  <div class="footer-links footer-contact-links">
                      <h3>contact us</h3>
                      <ul>   
                          <li> <a href="#">1st Floor, MTC Building, 228 Sevoke Road, Siliguri, West Bengal, 734001</a></li>                    
                          <li><a href="mailto:info@mtcbaid.com">info@mtcbaid.com</a></li>
                          <li><a href="mailto:sales@mtcbaid.com">sales@mtcbaid.com</a></li>
                          <li><a href="tel: +91 96798 31105">+91 96798 31105</a></li>
                      </ul>
                  </div>
                  <!-- Footer Contact Links End -->
              </div>                
          </div>

          <!-- Footer Copyright Section Start -->
          <div class="footer-copyright">
              <div class="row">
                  <div class="col-lg-12">
                      <!-- Footer Copyright Start -->
                      <div class="footer-copyright-text">
                          <p>Copyright © 2025 All Rights Reserved. Design by <a href="http://www.technoimagine.in/" style="color: #fff;">Techno Imagine</a></p>
                      </div>
                      <!-- Footer Copyright End -->
                  </div>
              </div>
          </div>
          <!-- Footer Copyright Section End -->
      </div>
  </footer>
  <!-- Footer End -->

   <script>
       const modal = document.getElementById("myModal");
       const openBtn = document.getElementById("openModal");
       const closeBtn = document.querySelector(".close");

       openBtn.onclick = () => {
           modal.style.display = "block";
       };

       closeBtn.onclick = () => {
           modal.style.display = "none";
       };

       window.onclick = event => {
           if (event.target === modal) {
               modal.style.display = "none";
           }
       };
   </script>