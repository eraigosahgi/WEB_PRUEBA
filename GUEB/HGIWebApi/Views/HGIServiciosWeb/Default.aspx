<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HGIWebApi.Views.HGIServiciosWeb.Default" %>

<!DOCTYPE html>
<style>
	.contenidoPrincipal {
		/*IMPORTANTE*/
		display: flex;
		justify-content: center;
		align-items: center;
	}

	.contenidoPagina {
		width: 50%;
		margin-left: 10%;
		margin-right: 10%;
		margin-top: 6%;
		padding: 2%;
		background: linear-gradient(to right, rgb(0,22,137), rgb(153,161,207));
		color: white;
		border-radius: 1%;
		-webkit-box-shadow: 10px 10px 42px 0px rgba(107,107,107,1);
		-moz-box-shadow: 10px 10px 42px 0px rgba(107,107,107,1);
		box-shadow: 10px 10px 42px 0px rgba(107,107,107,1);
	}
</style>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title>HGI Servicios Web</title>
</head>

<body style="font-family: Roboto,-apple-system,BlinkMacSystemFont,Segoe UI,Roboto,Helvetica Neue,Arial,sans-serif,Apple Color Emoji,Segoe UI Emoji,Segoe UI Symbol,Noto Color Emoji; text-align: center; background: linear-gradient(to right, rgb(255,255,255), rgb(229,229,229));">
	<form id="form1" runat="server">
		<div class="contenidoPrincipal">
			<div class="contenidoPagina">
				<img src="../../AppScripts/HGIServiciosWeb/img/LogoHGIServiciosWeb-Blanco.png" style="width: 50%" />

				<div style="margin-top: 2%">
					<b>
						<asp:Label runat="server" ID="LblVersionAplicativo"></asp:Label></b>
					<br />
					<asp:Label runat="server" ID="LblVersionCompatibleERP"></asp:Label>
					<br />
					<asp:Label runat="server" ID="LblCompaniaConexion"></asp:Label>
					<br />
					<asp:Label runat="server" ID="LblEdicionApp"></asp:Label>
					<div style="color: yellow; margin-top: 3%">
						<b>
							<asp:Label runat="server" ID="LblMensajeValidacion"></asp:Label></b>
					</div>
					<br />
					<br />
				</div>

			</div>
		</div>
	</form>
	<footer style="position: absolute; bottom: 0; width: 90%; text-align: center">
		<img src="../../AppScripts/HGIServiciosWeb/img/Logo-HGI.png" /><br />
		<a href="http://www.hgi.com.co/" target="_blank">www.hgi.com.co</a>
		<br />
		2015 © Copyright HGI S.A.S.&nbsp;&nbsp;-&nbsp;&nbsp;Todos los derechos reservados
	</footer>
</body>
</html>

