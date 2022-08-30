<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Account.aspx.cs" Inherits="HGIWebApi.Views.HGIStore.Account" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title></title>

	<style>
		article {
			background: linear-gradient( to right, hsl(98 100% 40%), hsl(204 100% 59%) );
			-webkit-background-clip: text;
			-webkit-text-fill-color: transparent;
			text-align: center;
		}

		.txtTitulo {
			font-size: 10vmin;
			line-height: 1.1;
			font-weight: bold;
		}

		body {
			min-block-size: 100%;
			min-inline-size: 100%;
			box-sizing: border-box;
			display: grid;
			place-content: center;
			font-family: system-ui;
			font-size: min(200%, 5vmin);
		}

		.txtTitulo, .txtContenido, body {
			margin: 0;
		}

		.txtContenido {
			font-family: "Dank Mono", ui-monospace, monospace;
		}

		html {
			block-size: 100%;
			inline-size: 100%;
		}
	</style>

</head>
<body>
	<article>
		<asp:Label class="txtTitulo" id="LblTitulo" runat="server">¡Bienvenido!</asp:Label>
		<br />
		<asp:Label class="txtContenido" id="LblContenido" runat="server">Has validado exitosamente tu cuenta</asp:Label>
	</article>
</body>
</html>
