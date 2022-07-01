<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Query.aspx.cs" Inherits="HGIWebApi.Views.Query" %>

<%@ Register Assembly="DevExpress.XtraReports.v18.2.Web.WebForms, Version=18.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraReports.Web" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title>Happgi</title>
	<script src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>
</head>
<body>
	<script>

		function Query_CustomizeMenuActions(s, e) {

			//Elimina la opción del diseñador mediante el asistente
			var Wizard = e.Actions.filter(function (x) { return x.imageClassName === 'dxrd-image-run-wizard' })[0];
			if (Wizard) {
				Wizard.visible = false;
			}
		}

		//Evento para la captura de excepciones ocurridas durante la construcción del formato
		function Query_OnServerError(s, e) {
			var errorMessage = e.Error.data.error;
			DevExpress.ui.notify("Ha Ocurrido un Error Durante el Proceso: " + errorMessage, 'error', 20000);
		}

		/*
		setInterval(function () {
			try {
				if (Query.reportUrl) {
					Query.SaveReport();
				}
			}
			catch (ex) {
			}
		
		}, 30000);
		*/

		//FUNCIÓN PARA EJECUTAR ALERTA DEL LADO DEL CLIENTE DESPUÉS DE UNA EJECUCIÓN SAVE.
		var isReportSavingCallback = false;

		function Query_SaveCommandExecute(s, e) {
			console.log("Query_SaveCommandExecute");
			isReportSavingCallback = true;
		}

		function CargarAlerta(mensaje) {
			swal({
				text: mensaje,
			});
		}

		function Query_EndCallback(s, e) {

			console.log("Si Paso por aqui");
			if (isReportSavingCallback) {
				isReportSavingCallback = false;

				var ruta_regreso = s.cpRutaRegreso;

				var myDialog = DevExpress.ui.dialog.custom({
					title: s.cpTituloNotificacion,
					message: s.cpMensajeNotificacion,
					buttons: [{
						text: s.cpTextoBtnNotificacion,
						onClick: function (e) {
							window.location.href = s.cpRutaRegreso;
						}
					}, {
						text: 'Continuar Edición',
						onClick: function (e) {
							myDialog.hide();
						}
					}
					]
				});
				myDialog.show().done(function (dialogResult) {
				});

			}
		}

		//Función del botón salir del diseñador
		function ExitDesignerfunction(s, e) {
			window.location.href = s.cpRutaRegreso;
		}

	</script>

	<form id="form1" runat="server">
		<div>
		</div>
		<asp:HiddenField ID="HiddenFieldAuth" runat="server" />
		<asp:HiddenField ID="HiddenFieldFormato" runat="server" />
		<asp:HiddenField ID="HiddenFieldUrl" runat="server" />
		<asp:HiddenField ID="HiddenFieldIdSeguridad" runat="server" />


		<dx:ASPxQueryBuilder ID="ASPxQueryBuilder1" runat="server"
			OnSaveQuery="ASPxQueryBuilder1_SaveQuery"
			ClientSideEvents-EndCallback="Query_EndCallback"
			ClientSideEvents-OnServerError="Query_OnServerError"
			ClientSideEvents-ExitDesigner="ExitDesignerfunction"
			ClientSideEvents-CustomizeMenuActions="Query_CustomizeMenuActions"
			DisableHttpHandlerValidation="False"
			ClientSideEvents-SaveCommandExecute="Query_SaveCommandExecute"
			ShouldDisposeDataSources="true"
			OnSaveReportLayout="ASPxQueryWeb_SaveReportLayout">
		</dx:ASPxQueryBuilder>
	</form>


</body>
</html>
