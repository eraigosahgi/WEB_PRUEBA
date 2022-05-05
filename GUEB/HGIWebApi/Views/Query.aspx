<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Query.aspx.cs" Inherits="HGIWebApi.Views.Query" %>

<%@ Register assembly="DevExpress.XtraReports.v18.2.Web.WebForms, Version=18.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.XtraReports.Web" tagprefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
	<asp:HiddenField ID="HiddenFieldAuth" runat="server" />
			<asp:HiddenField ID="HiddenFieldFormato" runat="server" />
			<asp:HiddenField ID="HiddenFieldUrl" runat="server" />

    	<dx:ASPxQueryBuilder ID="ASPxQueryBuilder1" runat="server" OnSaveQuery="ASPxQueryBuilder1_SaveQuery">
		</dx:ASPxQueryBuilder>
    </form>
</body>
</html>
