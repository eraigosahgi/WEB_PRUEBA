<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportDesignerWeb.aspx.cs" Inherits="HGIWebApi.Views.ReportDesignerWeb" %>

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
			<asp:HiddenField ID="HiddenFieldFormato" runat="server" />
			<asp:HiddenField ID="HiddenFieldUrl" runat="server" />

			<dx:ASPxReportDesigner ID="ASPxReportDesignerWeb"
				runat="server"
				ColorScheme="Light"
				ClientSideEvents-OnServerError="reportDesigner_OnServerError"
				ClientSideEvents-ExitDesigner="ExitDesignerfunction"
				ClientSideEvents-CustomizeMenuActions="reportDesigner_CustomizeMenuActions"
				DisableHttpHandlerValidation="False"
				ClientSideEvents-SaveCommandExecute="reportDesigner_SaveCommandExecute"
				ShouldDisposeDataSources="true"
				OnSaveReportLayout="ASPxReportDesignerWeb_SaveReportLayout"
				ClientSideEvents-EndCallback="reportDesigner_EndCallback">
			</dx:ASPxReportDesigner>
		</div>
	</form>
</body>
</html>
