<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HGIWebApi.Views.HGIServiciosWeb.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
	<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
	<title>HGI Servicios web</title>
	<%--<link rel="icon" href="ruta_al_favicon.ico" type="image/x-icon">--%>
	<style>
		body {
			/*background: url(../../bg.png) no-repeat center center fixed;*/
			font-size: 12px;
			-webkit-background-size: cover;
			-moz-background-size: cover;
			-o-background-size: cover;
			background-size: cover;
		}

		.container {
			width: 100%;
			margin-right: auto;
			margin-left: auto;
		}

		.copyright-login {
			text-align: center;
		}

		.img {
			padding-top: 30px;
			padding-bottom: 30px;
			text-align: center;
			font-size: 18px;
			font-weight: bold;
			color: #fff;
		}
	</style>
</head>

<body style="font-family: Roboto,-apple-system,BlinkMacSystemFont,Segoe UI,Roboto,Helvetica Neue,Arial,sans-serif,Apple Color Emoji,Segoe UI Emoji,Segoe UI Symbol,Noto Color Emoji;">
	<div class="container">

		<div class="copyright-login">
			<img src="../../AppScripts/HGIServiciosWeb/img/LogoHGIServiciosWeb-Azul.png" style="width: 6%" />
			<br />
			<strong>HGI Servicios Web</strong>
			<br />
			<asp:Label runat="server" ID="LblVersionAplicativo"></asp:Label>
			<br />
			<a href="http://www.hgi.com.co/" target="_blank">www.hgi.com.co</a>
			<br />
			2015 © Copyright HGI S.A.S.&nbsp;&nbsp;-&nbsp;&nbsp;Todos los derechos reservados
		</div>

	</div>
</body>
</html>

