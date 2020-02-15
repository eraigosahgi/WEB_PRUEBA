//Parametros Generales
//Formatos
var parametro_g_valor=2;
var parametro_g_valor_d=2;
var parametro_g_precio=2;
var parametro_g_cantidad=2;
var parametro_g_porcentaje=2;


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

function abrirModalComboTabla(ventana) {
	$('#' + ventana + '').removeAttr('style');
	$('#' + ventana + '').attr("style", "display:block; padding-right: 17px;");
	$('#' + ventana + '').addClass("modal fade in show");
	$('#panelfondoComboTabla').addClass("modal-backdrop fade in");
}

//Cierra ventanas modal
function cerrarModal(ventana) {
	$('#' + ventana + '').removeAttr('style');
	$('#panelfondo').removeClass("modal-backdrop fade in");
}

//Cierra ventanas modal
function cerrarModalComboTabla(ventana) {
	$('#' + ventana + '').removeAttr('style');
	$('#panelfondoComboTabla').removeClass("modal-backdrop fade in");
}



//Almacena la información del token en la sessionStorage
function SessionStorageToken(response) {

	if (response != undefined || response != null) {
		sessionStorage.setItem("Token", response.JwtToken);
		sessionStorage.setItem("Menu", response.Menu);
		sessionStorage.setItem("DatosUsuario", response.DatosUsuario);
		sessionStorage.setItem("ListadoEmpresas", response.ListadoEmpresas);
	}
}


//Fucnión para la Tecla Enter
document.addEventListener('keypress', function (evt) {
	// Si el evento NO es una tecla Enter
	if (evt.key !== 'Enter') {
		return;
	}
	let element = evt.target;
	// Si el evento NO fue lanzado por un elemento con class "focusNext"
	if (!element.classList.contains('dx-Next')) {
		if (!element.classList.contains('dx-texteditor-input')) {
			if (!element.classList.contains('dx-Grid-Next')) {
				if (!element.classList.contains('dx-checkbox')) {
					return;
				}
			}
		}
	}
	// AQUI logica para encontrar el siguiente
	let tabIndex = element.tabIndex + 1;
	var next = document.querySelector('[tabindex="' + tabIndex + '"]');

	// Si encontramos un elemento
	if (next) {
		try {
			next.focus();
		} catch (e) { }

		event.preventDefault();
	} else {
		if (!element.classList.contains('dx-button-content')) {
			next = element.classList.contains('dx-button-content');
			try {
				next.focus();
			} catch (e) { }
			event.preventDefault();
		}
	}

});


//Formatos de Montos HGI
//var FormatoHgi = {
//	sepMil: ",", // separador para los miles
//	sepDec: '.', // separador para los decimales
//	//simbol: "$" || '', //Simbolo de modena
//	simbol: "",
//	formatear: function (num) {
//		num += '';
//		var splitStr = num.split('.');
//		var splitLeft = splitStr[0];
//		var splitRight = splitStr.length > 1 ? this.sepDec + splitStr[1] : '';
//		var regx = /(\d+)(\d{3})/;
//		while (regx.test(splitLeft)) {
//			splitLeft = splitLeft.replace(regx, '$1' + this.sepMil + '$2');
//		}
//		return this.simbol + splitLeft + splitRight;
//	},
//	monto: function (num) {

//		return this.formatear(parseFloat(Math.round(num * 100) / 100).toFixed(2));
//	}
//}


var FormatoHgi = {
	sepMil: ",", // separador para los miles
	sepDec: '.', // separador para los decimales
	//simbol: "$" || '', //Simbolo de modena
	simbol: "",
	formatear: function (num) {
		num += '';
		var splitStr = num.split('.');
		var splitLeft = splitStr[0];
		var splitRight = splitStr.length > 1 ? this.sepDec + splitStr[1] : '';
		var regx = /(\d+)(\d{3})/;
		while (regx.test(splitLeft)) {
			splitLeft = splitLeft.replace(regx, '$1' + this.sepMil + '$2');
		}
		return this.simbol + splitLeft + splitRight;
	},
	monto: function (num,decimales) {

		return this.formatear(parseFloat(Math.round(num * 100) / 100).toFixed(decimales));
	}
}




//Texto seleccionado al tener Foco
$("input[type=text]").focus(function () {
	this.select();
});
//Texto seleccionado al tener Foco
$("input[type=number]").focus(function () {
	this.select();
});


function LoadSwalBasic(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton, texto_boton) {
	$('#wait').hide();

	swal.fire({
		type: tipo_alerta,
		title: titulo_alerta,
		text: mensaje_alerta,
		buttonsStyling: false,
		confirmButtonClass: clase_boton,
		confirmButtonText: texto_boton,
	});
}


function LoadSwalRedirect(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton, texto_boton, url_redireccion) {
	$('#wait').hide();

	swal.fire({
		type: tipo_alerta,
		title: titulo_alerta,
		text: mensaje_alerta,
		buttonsStyling: false,
		confirmButtonClass: clase_boton,
		confirmButtonText: texto_boton,
	}).then(function (result) {
		if (result.value) {
			window.location.assign(url_redireccion);
		}
	});
}


function sesionexpiro() {

	LoadSwalRedirect('warning', 'Alerta', 'No se encontraron los datos de autenticación en la sesión; ingrese nuevamente.','','Aceptar','/Index.html');

}


//Diferencia de dias entre fechas
function dateDiff(fecha_1,fecha_2) {
	fecha_1 = new Date(fecha_1);
	fecha_2 = new Date(fecha_2);	
	var result = Math.floor((fecha_1 - fecha_2) / (24 * 60 * 60 * 1000));
	return result;
}

//Function para permitir solo numeros
function soloNumeros(e) {
	var key = window.Event ? e.which : e.keyCode
	return ((key >= 48 && key <= 57) || (key == 8) || (key == 46))
}