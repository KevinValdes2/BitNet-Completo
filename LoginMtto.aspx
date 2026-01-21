<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoginMtto.aspx.cs" Inherits="LoginMtto" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
 
        <!-- Basic -->
    <meta charset="utf-8"/>
    <meta http-equiv="X-UA-Compatible" content="IE=edge"/>   
   
    <!-- Mobile Metas -->
    <meta name="viewport" content="width=device-width, minimum-scale=1.0, maximum-scale=1.0, user-scalable=no"/>
 
     <!-- Site Metas -->
    <title>FACILITIES</title>  
    <meta name="keywords" content=""/>
    <meta name="description" content=""/>
    <meta name="author" content=""/>

    <!-- Site Icons -->
    

    <!-- Bootstrap CSS -->
    <link rel="stylesheet" href="greatseo/css/bootstrap.min.css"/>
    <!-- Site CSS -->
    <link rel="stylesheet" href="greatseo/style.css"/>
    <!-- ALL VERSION CSS -->
    <link rel="stylesheet" href="greatseo/css/versions.css"/>
    <!-- Responsive CSS -->
    <link rel="stylesheet" href="greatseo/css/responsive.css"/>
    <!-- Custom CSS -->
    <link rel="stylesheet" href="greatseo/css/custom.css"/>

    <!--===============================================================================================-->	
	<link rel="icon" type="image/png" href="Login_v1/images/icons/favicon.ico"/>
<!--===============================================================================================-->
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="Login_v1/fonts/font-awesome-4.7.0/css/font-awesome.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="Login_v1/vendor/animate/animate.css"/>
<!--===============================================================================================-->	
	<link rel="stylesheet" type="text/css" href="Login_v1/vendor/css-hamburgers/hamburgers.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="Login_v1/vendor/select2/select2.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="Login_v1/css/util.css"/>
	<link rel="stylesheet" type="text/css" href="Login_v1/css/main.css"/>
<!--===============================================================================================-->

	<style>
	  /*MENU*/
        nav li ul {
            position: absolute;
            display: none;
            width: 160px;
            box-shadow: 0 2px 12px 0 rgba(0,0,0,.12);
            border: none;
            border-radius: 5px;
            margin: 0px;
            z-index:3;
            background-color:white;
        }
        nav li:hover ul {
            display:block;
            color:black;
        }
        nav li ul a{
            color:black;
        }
        nav li ul li:hover a {
            background-color: #EAE9E9;
        } 
	</style>

</head>
<body class="seo_version">

  <form id="form1" runat="server">
      <!-- Start header -->
      <%--<header class="top-navbar" style="z-index:-1">
		<nav class="navbar navbar-expand-lg navbar-light bg-light">
			<div class="container">
				<a class="navbar-brand" href="index.aspx">
					<img src="logo sesaco/Logo Sesaco 200x50 px.png" alt="" />
				</a>
			
				<div class="collapse navbar-collapse" id="navbars-seo">
					<ul class="navbar-nav ml-auto">
						<li class="nav-item active"><a class="nav-link" href="Home.aspx">Home</a></li>
						<li class="nav-item"><a class="nav-link" href="about.html">Nosotros</a></li>
						<li class="nav-item"><a class="nav-link" href="about.html">Servicios</a></li>
						<li class="nav-item"><a class="nav-link" href="about.html">Contacto</a></li>
                        <li class="nav-item dropdown"> 
                            <a class="nav-link dropdown-toggle" href="#"> Login </a>
                            <ul>
                                <li class="" ><a class="nav-link" style="color:black" href="Login.aspx?Tipo=Interno">System</a></li>
                                <li class="" ><a class="nav-link" style="color:black" href="Login.aspx?Tipo=Proveedor">Proveedores</a></li>
                            </ul>
                        </li>
						
						
					</ul>
				</div>
			</div>
		</nav>
	</header>--%>
	<!-- End header -->

       <div id="services" class="section lb">
        <div class="container-fluid" style="margin-top:-40px;margin-left:50px;">

            <%--PONER CODIGO AQUI BOB SPONJA--%>
		
		<div class="container">
			<div class="wrap-login100">
				<div class="login100-pic js-tilt" data-tilt style="margin-top:-30px;">
					<img src="Mantenimiento.png" alt ="IMG"/>
				</div>

				<div class="login100-form validate-form" style="margin-top:-30px;" runat="server">
					
						<span class="login100-form-title">
							<h2>
								Login / Facilities
							</h2>
						</span>
					
					<div class="wrap-input100 validate-input" data-validate = "Valid email is required: ex@abc.xyz">
                        <asp:TextBox class="input100" type="text" name="email" placeholder="Usuario"  id="txtusuario" runat="server"></asp:TextBox>
                        <%--<input class="input100" type="text" name="email" placeholder="Usuario"  id="txt_usuario" runat="server"/>--%>
						<span class="focus-input100"></span>
						<span class="symbol-input100">
							<i class="fa fa-user" aria-hidden="true"></i>
						
						</span>
					</div>

					<div class="wrap-input100 validate-input" data-validate = "Password is required">
                        <asp:TextBox class="input100" type="password" name="pass" placeholder="Contraseña"  id="txtpassword" runat="server"></asp:TextBox>
                        <%--<input class="input100" type="password" name="pass" placeholder="Contraseña"  id="txt_pass" runat="server"/>--%>
						<span class="focus-input100"></span>
						<span class="symbol-input100">
							<i class="fa fa-lock" aria-hidden="true"></i>
						</span>
					</div>
					
					<div class="container-login100-form-btn">
                        <asp:Label ID="lbl_error" runat="server" Font-Bold="True" Font-Names="Arial" Font-Size="10pt" ForeColor="#CC3300"></asp:Label>
                        <asp:Button ID="btn_login" class="login100-form-btn" runat="server" Text="Login" OnClick="btn_login_Click" />
                        <%--<button class="login100-form-btn" id="btn_login" runat="server">
							Login
						</button>--%>
					</div>

					<div class="text-center p-t-12">
						<span class="txt1">
							Olvidaste tu
						</span>
						<a class="txt2" href="#">
							Usuario / Contraseña?
						</a>
						<span class="txt1">
							 , Contacta a un Admin
						</span>
					</div>

					<!--<div class="text-center p-t-136">
						<a class="txt2" href="#">
							Create your Account
							<i class="fa fa-long-arrow-right m-l-5" aria-hidden="true"></i>
						</a>
					</div>-->
				</div>
			</div>
		</div>
	</div>
	


  
       </div>

          <div class="copyrights" style="margin-top:-40px;">
        <div class="container">
            <div class="footer-distributed">
                <div class="footer-left">
                    <p class="footer-company-name">All Rights Reserved. &copy;  <a href="#">Bit Net - 2024 </a>-<a>  Design By: IT-VAM </a></p>
                </div>
            </div>
        </div><!-- end container -->
    </div><!-- end copyrights -->
			

	 <!--===============================================================================================-->	
	<script src="Login_v1/vendor/jquery/jquery-3.2.1.min.js"></script>
<!--===============================================================================================-->
	<script src="Login_v1/vendor/bootstrap/js/popper.js"></script>
	<script src="Login_v1/vendor/bootstrap/js/bootstrap.min.js"></script>
<!--===============================================================================================-->
	<script src="Login_v1/vendor/select2/select2.min.js"></script>
<!--===============================================================================================-->
	<script src="Login_v1/vendor/tilt/tilt.jquery.min.js"></script>
	<script >
        $('.js-tilt').tilt({
            scale: 1.1
        })
    </script>
<!--===============================================================================================-->
	<script src="Login_v1/js/main.js"></script>


 
    <!-- ALL JS FILES -->
    <script src="greatseo/js/all.js"></script>
    <!-- ALL PLUGINS -->
	<script src="greatseo/js/tippy.all.min.js"></script>
    <script src="greatseo/js/custom.js"></script>
	
	<script src="greatseo/js/jquery.ba-cond.min.js"></script>
	<script src="greatseo/js/jquery.slitslider.js"></script>


	</form>
</body>
</html>
