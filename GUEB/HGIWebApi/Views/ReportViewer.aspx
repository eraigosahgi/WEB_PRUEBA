<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportViewer.aspx.cs" Inherits="HGIWebApi.Views.ReportViewer" %>

<%@ Register Assembly="DevExpress.XtraReports.v18.2.Web.WebForms, Version=18.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraReports.Web" TagPrefix="dx" %>

<%@ Register TagPrefix="cc1" Namespace="DevExpress.XtraReports.Web.ClientControls" Assembly="DevExpress.XtraReports.v18.2.Web.WebForms, Version=18.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title>Happgi</title>

	<script src="../AppScripts/Pages/Administracion/ReportDesignerWeb.js"></script>
	<script src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>
</head>
<body>
	<form id="form1" runat="server">
		<div>

			<asp:HiddenField ID="HiddenFieldAuth" runat="server" />
			<asp:HiddenField ID="HiddenFieldIdSeguridad" runat="server" />
			<asp:HiddenField ID="HiddenFieldCodTransaccion" runat="server" />
			<asp:HiddenField ID="HiddenFieldNumeroDoc" runat="server" />

			<dx:ASPxWebDocumentViewer runat="server" ID="ASPxWebDocumentViewerWeb">
			</dx:ASPxWebDocumentViewer>
		</div>
	</form>
</body>
</html>
