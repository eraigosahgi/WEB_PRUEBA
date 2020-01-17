//Elimina la información contenida en la sessión stogare
function LimpiarSessionStorage() {
	sessionStorage.clear();
}


function ObtenerParametroGet(nombre_parametro) {
	nombre_parametro = nombre_parametro.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
	var regex = new RegExp("[\\?&]" + nombre_parametro + "=([^&#]*)"),
results = regex.exec(location.search);
	return results === null ? "" : decodeURIComponent(results[1].replace(/\+/g, " "));
}


//Abre ventanas modal
function abrirModal(ventana) {
	$('#' + ventana + '').removeAttr('style');
	$('#' + ventana + '').attr("style", "display:block; padding-right: 17px;");
	$('#' + ventana + '').addClass("modal fade in show");
	$('#panelfondo').addClass("modal-backdrop fade in");
}

//Cierra ventanas modal
function cerrarModal(ventana) {
	$('#' + ventana + '').removeAttr('style');
	$('#panelfondo').removeClass("modal-backdrop fade in");
}