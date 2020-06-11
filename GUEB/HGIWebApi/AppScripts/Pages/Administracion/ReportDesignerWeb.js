
function reportDesigner_CustomizeMenuActions(s, e) {

	//Elimina la opción del diseñador mediante el asistente
	var Wizard = e.Actions.filter(function (x) { return x.imageClassName === 'dxrd-image-run-wizard' })[0];
	if (Wizard) {
		Wizard.visible = false;
	}
}

//Evento para la captura de excepciones ocurridas durante la construcción del formato
function reportDesigner_OnServerError(s, e) {
	var errorMessage = e.Error.data.error;
	DevExpress.ui.notify("Ha Ocurrido un Error Durante el Proceso: " + errorMessage, 'error', 20000);
}

/*
setInterval(function () {
	try {
		if (reportDesigner.reportUrl) {
			reportDesigner.SaveReport();
		}
	}
	catch (ex) {
	}

}, 30000);
*/

//FUNCIÓN PARA EJECUTAR ALERTA DEL LADO DEL CLIENTE DESPUÉS DE UNA EJECUCIÓN SAVE.
var isReportSavingCallback = false;

function reportDesigner_SaveCommandExecute(s, e) {
	isReportSavingCallback = true;
}

function CargarAlerta(mensaje) {
	swal({
		text: mensaje,
	});
}

function reportDesigner_EndCallback(s, e) {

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
