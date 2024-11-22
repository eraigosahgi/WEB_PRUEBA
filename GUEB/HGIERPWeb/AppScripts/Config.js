var GoogleAnalytics = 'G-8Q9FGDP5NN';

function MotrarUrl(url) {
    window.open(url, "_blank");
}

//function MostrarAyuda(Icono, Titulo, Descripcion, TextoLink, Link) {
function MostrarAyuda(Icono, IdMenu, edicionApp) {
    $("#lblTextoAyuda").attr("src", '');
   
    // Obtener iten menú por medio del ID
    $.ajax({
        url: sessionStorage.getItem("RutaServicios") + 'Api/DocumentacionApi/ConsultarXId?IdMenu=' + IdMenu + '&edicionApp=' + edicionApp,
        type: 'GET',
        headers:
        {
            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
        },
        success: function (resp) {

            MotrarUrl(resp);

            //if (resp) {
            //    //$('#lblLinkAyuda').hide();

            //    ////Icono
            //    //$('#lblIconoAyuda').removeClass();
            //    //$('#lblIconoAyuda').addClass(Icono);

            //    ////Titulo
            //    //$('#lblTituloAyuda').text(resp.Descripcion);

            //    ////Descripcion
            //    ////$('#lblTextoAyuda').dxHtmlEditor({
            //    ////	value: resp.StrAyuda,
            //    ////	readOnly: true,
            //    ////});

            //    //$("#lblTextoAyuda").attr("src", resp.StrAyuda);
            //    ////abrirModal('modal_ayuda_aplicacion');
            //    //window.open("https://www.w3schools.com");
            //    //var window = window.open(resp.StrAyuda, "_blank");
            //    //window.focus();            
            //}          
        }
    });
}

Actualizar_Periodo_Master_Page = function (periodo, anyo, cerrado, modo) {
    var Estado = (cerrado == 0) ? "Abierto" : "Cerrado";
    $("#lbl_titulo_periodo").text("Periodo: " + periodo + " de " + anyo + "  (" + Estado + ")");

    if (sessionStorage.getItem("AplicacionCodigo") == 25) {
        $("#tooltip_titulo_periodo").dxTooltip({
            target: "#lbl_titulo_periodo",
            showEvent: "mouseenter",
            hideEvent: "mouseleave",
            closeOnOutsideClick: false,
            contentTemplate: function (data) {
                var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
                data.html("<label class='font-weight-semibold' style='font-size:13px;'>" + datos_usuario[0].DescripcionPeriodoNomia + "</label>");
            }
        });
    }

    var ModoCo = (modo == 0) ? "PCGA" : "NIIF";
    $("#lbl_titulo_modoc").text("Modo: " + ModoCo);

    $("#icono_estado_calendario_master_page").removeClass("icon-unlocked");
    $("#icono_estado_calendario_master_page").removeClass("icon-lock2");

    $("#icono_estado_calendario_master_page").addClass((cerrado == 0) ? "icon-unlocked" : "icon-lock2");
}

//Validacion para los codigos de maestros existentes ********************************************
function MaestroExiste(Almacen, campo_clave, campo_descripcion, nuevo_codigo) {
    var registro = false;
    Almacen.load().done(function (result) {
        var dataSource = new DevExpress.data.DataSource({
            store: {
                type: "array",
                key: campo_clave,
                data: result
            },
            pageSize: 10000000,
        });

        if (nuevo_codigo != null && nuevo_codigo != undefined) {
            nuevo_codigo = nuevo_codigo.toString().trim();
            dataSource.filter(campo_clave, "=", nuevo_codigo);
        }

        dataSource.load().done(function (result) {

            result.forEach(function callback(item) {
                //LoadSwalBasic('error', 'Notificación', "El código '" + nuevo_codigo + "' con descripción '" + item[campo_descripcion] + "' ya existe.", 'btn btn-danger', 'Aceptar');
                //LoadSwalBasic('error', 'Notificación', "Ya existe un registro con código '" + nuevo_codigo + "' con la descripción '" + item[campo_descripcion] + "'.", 'btn btn-danger', 'Aceptar');
                registro = true;
                LoadSwalBasicExist('warning', 'Notificación', "Ya existe un registro con código '" + ((nuevo_codigo != null && nuevo_codigo != undefined) ? nuevo_codigo.toString().trim() : "") + "'.", 'btn btn-warning', 'Aceptar', campo_clave);

            });
        });

    });
    return registro;
}

function MaestroExiste_v2(Almacen, campo_clave, nuevo_codigo, maestro) {
    var registro = false;
    Almacen.load().done(function (result) {
        var dataSource = new DevExpress.data.DataSource({
            store: {
                type: "array",
                key: campo_clave,
                data: result
            },
            pageSize: 10000000,
        });

        if (nuevo_codigo != null && nuevo_codigo != undefined) {
            nuevo_codigo = nuevo_codigo.toString().trim();
            dataSource.filter(campo_clave, "=", nuevo_codigo);
        }
        
        dataSource.load().done(function (result) {

            result.forEach(function callback(item) {
                //LoadSwalBasic('error', 'Notificación', "El código '" + nuevo_codigo + "' con descripción '" + item[campo_descripcion] + "' ya existe.", 'btn btn-danger', 'Aceptar');
                //LoadSwalBasic('error', 'Notificación', "Ya existe un registro con código '" + nuevo_codigo + "' con la descripción '" + item[campo_descripcion] + "'.", 'btn btn-danger', 'Aceptar');
                registro = true;
                LoadSwalBasicExist_v2('warning', 'Notificación', "Ya existe un registro con código '" + ((nuevo_codigo != null && nuevo_codigo != undefined) ? nuevo_codigo.toString().trim() : "") + "'.", 'btn btn-warning', 'Aceptar', campo_clave, maestro);

            });
        });

    });
    return registro;
}
//Validacion para los codigos de maestros existentes ********************************************

//Buscamos la descripcion del codigo
function ObtenerAyuda(Etiqueta) {
    var descripcion = "";
    dataSourceAyuda.filter("Etiqueta", "=", Etiqueta);
    dataSourceAyuda.load().done(function (result) {
        result.forEach(function callback(item) {
            descripcion = item.Descripcion;
        });
    });
    return descripcion;
}

//Creamos el tooltip de ayuda
function CrearAyuda(Etiqueta) {
    $("#tooltips_" + Etiqueta).dxPopover({
        target: "#lbl_" + Etiqueta,
        showEvent: {
            name: "mouseenter",
            delay: 500
        },
        hideEvent: "mouseleave",
        position: "bottom",
        width: 300,
        showTitle: false,
        contentTemplate: function (data) {
            data.html(ObtenerAyuda(Etiqueta));
            //MostrarAyuda('', Etiqueta, ObtenerAyuda(Etiqueta), '', '');
        }
    });
}

//Parametros Generales
//Formatos
var ptro_gen_valor_decimales = 2;
var ptro_gen_valor_decimales_d = 2;
var ptro_gen_precio_decimales = 2;
var ptro_gen_cantidad_decimales = 2;
var ptro_gen_porcentaje_decimales = 2;
var ptro_gen_IntInvTalla = 0;
var ptro_gen_IntInventarioLote = 0;
var ptro_gen_IntInvColor = 0;
var ptro_gen_IntDecimalesNom = 2;
var ptro_gen_StrNombreLote = "Lote";
var ptro_gen_StrInvDesTalla = "Talla";
var ptro_gen_StrInvDesColor = "Color";
var ptro_gen_StrDescSerie = 'Serie';
var ptro_gen_StrDescSerie1 = 'Serie1';
var ptro_gen_StrDescSerie2 = 'Serie2';
var ptro_gen_StrDescSerie3 = 'Serie3';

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
    $('#' + ventana + '').attr("style", "display:block; padding-right: 17px; z-index: 99 !important");
    $('#' + ventana + '').addClass("modal fade in show");
    //$('#panelfondo').addClass("modal-backdrop fade in");
}

//Abre ventanas modal new
function abrirModalNew(ventana) {
    $('#' + ventana + '').removeAttr('style');
    $('#' + ventana + '').attr("style", "display:block; padding-right: 17px; z-index: 9999 !important");
    $('#' + ventana + '').addClass("modal fade in show");
    //$('#panelfondo').addClass("modal-backdrop fade in");
}

function abrirModalComboTabla(ventana) {
    document.body.style.zoom = "100%";
    $('#' + ventana + '').removeAttr('style');
    $('#' + ventana + '').attr("style", "display:block; padding-right: 17px;");
    $('#' + ventana + '').addClass("modal fade in show");
    //$('#panelfondoComboTabla').addClass("modal-backdrop fade in");
}

//Cierra ventanas modal
function cerrarModal(ventana) {
    $('#' + ventana + '').removeAttr('style');
    $('#panelfondo').removeClass("modal-backdrop fade in");
}

//Cierra ventanas modal
function cerrarModalComboTabla(ventana) {
    $('.tr_temp').addClass("dx-row");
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
        sessionStorage.setItem("ListadoModulos", response.ListadoModulos);
    }
}

document.addEventListener('keyup', function (evt) {

    // Si el evento NO es una tecla Enter
    if (evt.key !== 'ArrowRight') {
        return;
    }
    let element = evt.target;
    // Si el evento NO fue lanzado por un elemento con class "focusNext"
    //if (!element.classList.contains('dx-Next')) {
    if (!element.classList.contains('dx-texteditor-input')) {
        if (!element.classList.contains('dx-Grid-Next')) {
            if (!element.classList.contains('dx-checkbox')) {
                if (!element.classList.contains('dx-radiobutton')) {
                    if (!element.classList.contains('dx-Next')) {
                        if (!element.classList.contains('dx-lookup-field')) {
                            return;
                        }
                    }
                }
            }
        }
    }
    //}

    if (element.tabIndex == 0) {
        return;
    }

    // AQUI logica para encontrar el siguiente
    let tabIndex = element.tabIndex + 1;
    var next = "";// = document.querySelectorAll('[tabindex="' + tabIndex + '"]');

    document.querySelectorAll('[tabindex="' + tabIndex + '"]').forEach(el => {

        if (el.style.display != 'none') {
            if (next == "") {
                next = el;
            }
        }
    });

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

//Fucnión para la Tecla Enter
document.addEventListener('keypress', function (evt) {

    // Si el evento NO es una tecla Enter
    if (evt.key !== 'Enter') {
        return;
    }
    let element = evt.target;
    // Si el evento NO fue lanzado por un elemento con class "focusNext"
    //if (!element.classList.contains('dx-Next')) {
    if (!element.classList.contains('dx-texteditor-input')) {
        if (!element.classList.contains('dx-Grid-Next')) {
            if (!element.classList.contains('dx-checkbox')) {
                if (!element.classList.contains('dx-radiobutton')) {
                    if (!element.classList.contains('dx-Next')) {
                        return;
                    }
                }
            }
        }
    }
    //}

    if (element.tabIndex == 0) {
        return;
    }

    // AQUI logica para encontrar el siguiente
    let tabIndex = element.tabIndex + 1;
    var next = "";// = document.querySelectorAll('[tabindex="' + tabIndex + '"]');

    document.querySelectorAll('[tabindex="' + tabIndex + '"]').forEach(el => {

        if (el.style.display != 'none') {
            if (next == "") {
                next = el;
            }
        }
    });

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
    sepMil: ".", // separador para los miles
    sepDec: ',', // separador para los decimales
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
    monto: function (num, decimales) {
        return this.formatear(parseFloat(Math.round(num * 100) / 100).toFixed(decimales));
        //return this.formatear((Math.round(num * Math.pow(10, decimales)) / Math.pow(10, decimales)).toFixed(decimales));
        //return this.formatear(num.toFixed(decimales));
    }
}

////Texto seleccionado al tener Foco
//$("input[type=text]").focus(function () {
//	this.select();
//});
////Texto seleccionado al tener Foco
//$("input[type=number]").focus(function () {
//	this.select();
//});

function LoadSwalBasic(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton, texto_boton) {
    $('#wait').hide();

    swal.fire({
        type: tipo_alerta,
        title: titulo_alerta,
        html: mensaje_alerta,
        buttonsStyling: false,
        confirmButtonClass: clase_boton,
        confirmButtonText: texto_boton,
    });
}

function LoadSwalBasicExist(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton, texto_boton, campo_clave) {
    $('#wait').hide();

    swal.fire({
        type: tipo_alerta,
        title: titulo_alerta,
        html: mensaje_alerta,
        buttonsStyling: false,
        confirmButtonClass: clase_boton,
        confirmButtonText: texto_boton,
    }).then(function (result) {
        if (result.value) {
            $("#txt"+ campo_clave).focus();
        }
    });
}

function LoadSwalBasicExist_v2(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton, texto_boton, campo_clave, maestro) {
    $('#wait').hide();

    swal.fire({
        type: tipo_alerta,
        title: titulo_alerta,
        html: mensaje_alerta,
        buttonsStyling: false,
        confirmButtonClass: clase_boton,
        confirmButtonText: texto_boton,
    }).then(function (result) {
        if (result.value) {
            $("#"+ maestro + "_" + campo_clave).focus();
        }
    });
}

function LoadSwalRedirect(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton, texto_boton, url_redireccion) {
    $('#wait').hide();

    swal.fire({
        type: tipo_alerta,
        title: titulo_alerta,
        html: mensaje_alerta,
        buttonsStyling: false,
        confirmButtonClass: clase_boton,
        confirmButtonText: texto_boton,
    }).then(function (result) {
        if (result.value) {
            window.location.assign(url_redireccion);
        }
    });
}

function LoadSwalConfirm(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton_confirm, texto_boton_confirm, clase_boton_cancel, texto_boton_cancel, function_confirm, prm_function_confirm, function_cancel, prm_function_cancel) {

    tipo_alerta = (tipo_alerta == undefined || tipo_alerta == "") ? 'info' : tipo_alerta;
    titulo_alerta = (titulo_alerta == undefined || titulo_alerta == "") ? 'Notificación' : titulo_alerta;
    mensaje_alerta = (titulo_alerta == undefined || titulo_alerta == "") ? '' : mensaje_alerta;
    clase_boton_confirm = (clase_boton_confirm == undefined || clase_boton_confirm == "") ? 'btn btn-primary' : clase_boton_confirm;
    texto_boton_confirm = (texto_boton_confirm == undefined || texto_boton_confirm == "") ? 'Aceptar' : texto_boton_confirm;
    clase_boton_cancel = (clase_boton_cancel == undefined || clase_boton_cancel == "") ? 'btn btn-light' : clase_boton_cancel;
    texto_boton_cancel = (texto_boton_cancel == undefined || texto_boton_cancel == "") ? 'Cancelar' : texto_boton_cancel;


    swal.fire({
        type: tipo_alerta,
        title: titulo_alerta,
        html: mensaje_alerta,
        buttonsStyling: false,
        confirmButtonClass: clase_boton_confirm,
        confirmButtonText: texto_boton_confirm,
        cancelButtonClass: clase_boton_cancel,
        cancelButtonText: texto_boton_cancel,
        showCancelButton: true,
    }).then(function (result) {
        if (result.value) {

            if (function_confirm == undefined)
                LoadSwalBasic('success', 'Notificación', 'Proceso realizado con éxito.', 'btn btn-success', 'Aceptar');
            else {
                if (prm_function_confirm == undefined)
                    function_confirm();
                else
                    function_confirm(prm_function_confirm);
            }
        }
        else if (result.dismiss === swal.DismissReason.cancel) {

            if (function_cancel == undefined) {
                //LoadSwalBasic('error', 'Notificación', 'Proceso cancelado.', 'btn btn-danger', 'Aceptar');
            } else {
                if (prm_function_cancel == undefined)
                    function_cancel();
                else
                    function_cancel(prm_function_cancel);
            }
        }
    });
}


function LoadSwalConfirm2(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton_confirm, texto_boton_confirm, function_confirm) {

    tipo_alerta = (tipo_alerta == undefined || tipo_alerta == "") ? 'info' : tipo_alerta;
    titulo_alerta = (titulo_alerta == undefined || titulo_alerta == "") ? 'Notificación' : titulo_alerta;
    mensaje_alerta = (titulo_alerta == undefined || titulo_alerta == "") ? '' : mensaje_alerta;
    clase_boton_confirm = (clase_boton_confirm == undefined || clase_boton_confirm == "") ? 'btn btn-primary' : clase_boton_confirm;
    texto_boton_confirm = (texto_boton_confirm == undefined || texto_boton_confirm == "") ? 'Aceptar' : texto_boton_confirm;

    swal.fire({
        type: tipo_alerta,
        title: titulo_alerta,
        html: mensaje_alerta,
        buttonsStyling: false,
        confirmButtonClass: clase_boton_confirm,
        confirmButtonText: texto_boton_confirm,
    }).then(function (result) {
        if (result.value) {
            if (function_confirm == undefined)
                LoadSwalBasic('success', 'Notificación', 'Proceso realizado con éxito.', 'btn btn-success', 'Aceptar');
            else {
                function_confirm();
            }
        }
    });
}

function LoadSwalConfirm3(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton_confirm, texto_boton_confirm, function_confirm, prm1_function_confirm, prm2_function_confirm) {

    tipo_alerta = (tipo_alerta == undefined || tipo_alerta == "") ? 'info' : tipo_alerta;
    titulo_alerta = (titulo_alerta == undefined || titulo_alerta == "") ? 'Notificación' : titulo_alerta;
    mensaje_alerta = (titulo_alerta == undefined || titulo_alerta == "") ? '' : mensaje_alerta;
    clase_boton_confirm = (clase_boton_confirm == undefined || clase_boton_confirm == "") ? 'btn btn-primary' : clase_boton_confirm;
    texto_boton_confirm = (texto_boton_confirm == undefined || texto_boton_confirm == "") ? 'Aceptar' : texto_boton_confirm;

    swal.fire({
        type: tipo_alerta,
        title: titulo_alerta,
        html: mensaje_alerta,
        buttonsStyling: false,
        confirmButtonClass: clase_boton_confirm,
        confirmButtonText: texto_boton_confirm,
    }).then(function (result) {
        if (result.value) {
            if (function_confirm == undefined)
                LoadSwalBasic('success', 'Notificación', 'Proceso realizado con éxito.', 'btn btn-success', 'Aceptar');
            else {
                function_confirm(prm1_function_confirm, prm2_function_confirm);
            }
        }
    });
}

var lista_validaciones_inventario = [];
var index_validaciones_inventario = 0;

function LoadSwalConfirmLista(tipo_alerta, titulo_alerta, mensaje_alerta, clase_boton_confirm, texto_boton_confirm, clase_boton_cancel, texto_boton_cancel, function_confirm, prm_function_confirm, function_cancel, prm_function_cancel) {

    tipo_alerta = (tipo_alerta == undefined || tipo_alerta == "") ? 'info' : tipo_alerta;
    titulo_alerta = (titulo_alerta == undefined || titulo_alerta == "") ? 'Notificación' : titulo_alerta;
    mensaje_alerta = (titulo_alerta == undefined || titulo_alerta == "") ? '' : mensaje_alerta;
    clase_boton_confirm = (clase_boton_confirm == undefined || clase_boton_confirm == "") ? 'btn btn-primary' : clase_boton_confirm;
    texto_boton_confirm = (texto_boton_confirm == undefined || texto_boton_confirm == "") ? 'Aceptar' : texto_boton_confirm;
    clase_boton_cancel = (clase_boton_cancel == undefined || clase_boton_cancel == "") ? 'btn btn-light' : clase_boton_cancel;
    texto_boton_cancel = (texto_boton_cancel == undefined || texto_boton_cancel == "") ? 'Cancelar' : texto_boton_cancel;



    swal.fire({
        type: tipo_alerta,
        title: titulo_alerta,
        html: mensaje_alerta,
        buttonsStyling: false,
        confirmButtonClass: clase_boton_confirm,
        confirmButtonText: texto_boton_confirm,
        cancelButtonClass: clase_boton_cancel,
        cancelButtonText: texto_boton_cancel,
        showCancelButton: false,
    }).then(function (result) {
        if (result.value) {
            index_validaciones_inventario += 1;
            try {
                LoadSwalConfirmLista('warning', 'Notificación', lista_validaciones_inventario[index_validaciones_inventario]["Mensaje"], 'btn btn-warning', 'Aceptar');
            } catch (e) {
                cerrarModal('modal_CambioPeriodo');
                LoadSwalRedirect('success', 'Notificación', 'Proceso realizado con éxito.', 'btn btn-success', 'Aceptar', 'Master.html');
            }


        }
    });
}

function LoadSwalMensajeValidaciones(mensaje_alerta) {
    document.getElementById("lblValidacion").innerHTML = mensaje_alerta;
    $('#ModalValidaciones').modal();
}

function CerrarMensajeValidaciones() {
    index_validaciones_inventario += 1;
    try {
        LoadSwalMensajeValidaciones(lista_validaciones_inventario[index_validaciones_inventario]["Mensaje"]);
    } catch (e) {
        $('#ModalValidaciones').modal('hide');
        //cerrarModal('modal_CambioPeriodo');
        window.location.assign('Master.html');
    }
}

function LoadNoty(tipo_alerta, mensaje_alerta) {
    $('#wait').hide();

    Noty.overrideDefaults({
        theme: 'limitless',
        layout: 'topLeft',
        type: 'alert',
        timeout: 1500
    });

    new Noty({
        theme: ' alert' + ' alert-' + tipo_alerta + ' alert-styled-left p-0 bg-white',
        text: mensaje_alerta,
        progressBar: true,
        closeWith: ['button']
    }).show();
}

function sesionexpiro(mensaje) {
    LoadSwalRedirect('warning', 'Alerta', mensaje, '', 'Aceptar', '../../Views/Pages/Login/Autenticacion.html');

    setTimeout(function () {
        LimpiarSessionStorage();
        window.location.assign("../../Views/Pages/Login/Autenticacion.html");
    }, 6000);

}

//Diferencia de dias entre fechas
function dateDiff(fecha_1, fecha_2) {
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

function ColocarEstado(Estado, Descripcion) {
    return "<span " + ((Estado == '400') ? " class='badge badge-FallidoDIAN'  title='" + Descripcion + "'" : (Estado == '300') ? " class='badge badge-ValidadoDIAN'  title='" + Descripcion + "'" : (Estado == '200') ? " class='badge badge-envioDian'   title='" + Descripcion + "'" : " class='badge badge-RecibidoPlataforma'  title='" + Descripcion + "'") + " style='border-radius: 0px !important;'  >" + Descripcion + "</span>"
}

function ColocarEstadoAcuse(Estado, Descripcion) {
    return "<span " + ((Estado == '0') ? " class='badge badge-Entregado'  title='" + Descripcion + "'" : (Estado == '1') ? " class='badge badge-Aprobado'  title='" + Descripcion + "'" : (Estado == '2') ? " class='badge badge-Rechazado'  title='" + Descripcion + "'" : (Estado == '3') ? " class='badge badge-Aprobado'  title='" + Descripcion + "'" : (Estado == '4') ? " class='badge badge-Entregado'   title='" + Descripcion + "'" : (Estado == '5') ? " class='badge badge-Leído'   title='" + Descripcion + "'" : (Estado == '6') ? " class='badge badge-Bloqueado'   title='" + Descripcion + "'" : " class='badge badge-Entregado'  title='" + Descripcion + "'") + " style='border-radius: 0px !important;'  >" + Descripcion + "</span>"
}


function ColocarEstadoEmail(Estado, Descripcion, DescEstado, IdSeguridad) {
    return "<span " + ((Estado == '0') ? " class='badge badge-Entregado'  title='" + Descripcion + "'" : (Estado == '1') ? " class='badge badge-Entregado'  title='" + Descripcion + "'" : (Estado == '2') ? " class='badge badge-Aprobado'  title='" + Descripcion + "'" : (Estado == '3') ? " class='badge badge-Rechazado'  title='" + Descripcion + "'" : (Estado == '4') ? " class='badge badge-Leído'   title='" + Descripcion + "'" : (Estado == '5') ? " class='badge badge-Bloqueado'  title='" + Descripcion + "'" : " class='badge badge-Entregado'  title='" + Descripcion + "'") + " style='border-radius: 0px !important;' target='_blank' data-toggle='modal' data-target='#modal_audit_documento' onClick=AuditoriaMail('" + IdSeguridad + "')>" + DescEstado + "</span>"
}


function ErrorGeneral(response) {
    try {
        LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
    } catch (e) {
        if (response.InnerException != undefined && response.InnerException != '') {
            var mensaje = response.InnerException.ExceptionMessage;
            LoadSwalBasic('warning', 'Notificación', mensaje, 'btn btn-warning', 'Aceptar');
        } else {
            if (response.MessageDetail != undefined && response.MessageDetail != '') {
                var mensaje = response.MessageDetail;
                LoadSwalBasic('warning', 'Notificación', mensaje, 'btn btn-warning', 'Aceptar');
            } else {
                LoadSwalBasic('warning', 'Notificación', 'Error no controlado', 'btn btn-warning', 'Aceptar');
            }
        }
    }
}

function OpenNewWindowPost(url, data) {
    var form = document.createElement("form");
    form.target = "_blank";
    form.method = "POST";
    form.action = url;
    form.style.display = "none";

    for (var key in data) {
        var input = document.createElement("input");
        input.type = "hidden";
        input.name = key;
        input.value = data[key];
        form.appendChild(input);
    }

    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);
}

function ObtenerParametroGet(nombre_parametro) {
    nombre_parametro = nombre_parametro.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
    var regex = new RegExp("[\\?&]" + nombre_parametro + "=([^&#]*)"),
results = regex.exec(location.search);
    return results === null ? "" : decodeURIComponent(results[1].replace(/\+/g, " "));
}

//Enumerables
var _captura_productos = [
		{ ID: 0, Descripcion: "Cantidad" },
		{ ID: 1, Descripcion: "Peso" },
];

function CargarPlantillaFiltros(datos_plantilla, tipo_informe) {

    $("#txtInformeTitulo_" + tipo_informe).dxTextBox({
        value: datos_plantilla.Titulo,
    });

    var listas_plantilla = [
	{
	    ID: 1,
	    TieneMaestro: false,
	    Muestra: datos_plantilla.Muestra1,
	    Campo: datos_plantilla.StrCampo1,
	    Texto: datos_plantilla.StrTexto1,
	    Sp: datos_plantilla.IntSp1,
	    Repite: datos_plantilla.IntRepite1,
	    Alto: datos_plantilla.IntAlto1,
	    Borde: datos_plantilla.IntBorde1,
	    OrdenC: (datos_plantilla.StrOrden1 != "") ? datos_plantilla.StrOrden1 : Lista_Campo_Orden[0].ID,
	    OrdenAsc: (datos_plantilla.IntOrden1 == 0) ? false : true,
	    CargaDefecto: (datos_plantilla.ApiRest1 == "") ? false : true,
	},
	{
	    ID: 2,
	    TieneMaestro: false,
	    Muestra: datos_plantilla.Muestra2,
	    Campo: datos_plantilla.StrCampo2,
	    Texto: datos_plantilla.StrTexto2,
	    Sp: datos_plantilla.IntSp2,
	    Repite: datos_plantilla.IntRepite2,
	    Alto: datos_plantilla.IntAlto2,
	    Borde: datos_plantilla.IntBorde2,
	    OrdenC: (datos_plantilla.StrOrden2 != "") ? datos_plantilla.StrOrden2 : Lista_Campo_Orden[0].ID,
	    OrdenAsc: (datos_plantilla.IntOrden2 == 0) ? false : true,
	    CargaDefecto: (datos_plantilla.ApiRest2 == "") ? false : true,
	},
	{
	    ID: 3,
	    TieneMaestro: false,
	    Muestra: datos_plantilla.Muestra3,
	    Campo: datos_plantilla.StrCampo3,
	    Texto: datos_plantilla.StrTexto3,
	    Sp: datos_plantilla.IntSp3,
	    Repite: datos_plantilla.IntRepite3,
	    Alto: datos_plantilla.IntAlto3,
	    Borde: datos_plantilla.IntBorde3,
	    OrdenC: (datos_plantilla.StrOrden3 != "") ? datos_plantilla.StrOrden3 : Lista_Campo_Orden[0].ID,
	    OrdenAsc: (datos_plantilla.IntOrden3 == 0) ? false : true,
	    CargaDefecto: (datos_plantilla.ApiRest3 == "") ? false : true,
	},
	{
	    ID: 4,
	    TieneMaestro: false,
	    Muestra: datos_plantilla.Muestra4,
	    Campo: datos_plantilla.StrCampo4,
	    Texto: datos_plantilla.StrTexto4,
	    Sp: datos_plantilla.IntSp4,
	    Repite: datos_plantilla.IntRepite4,
	    Alto: datos_plantilla.IntAlto4,
	    Borde: datos_plantilla.IntBorde4,
	    OrdenC: (datos_plantilla.StrOrden4 != "") ? datos_plantilla.StrOrden4 : Lista_Campo_Orden[0].ID,
	    OrdenAsc: (datos_plantilla.IntOrden4 == 0) ? false : true,
	    CargaDefecto: (datos_plantilla.ApiRest4 == "") ? false : true,
	},
	{
	    ID: 5,
	    TieneMaestro: false,
	    Muestra: datos_plantilla.Muestra5,
	    Campo: datos_plantilla.StrCampo5,
	    Texto: datos_plantilla.StrTexto5,
	    Sp: datos_plantilla.IntSp5,
	    Repite: datos_plantilla.IntRepite5,
	    Alto: datos_plantilla.IntAlto5,
	    Borde: datos_plantilla.IntBorde5,
	    OrdenC: (datos_plantilla.StrOrden5 != "") ? datos_plantilla.StrOrden5 : Lista_Campo_Orden[0].ID,
	    OrdenAsc: (datos_plantilla.IntOrden5 == 0) ? false : true,
	    CargaDefecto: (datos_plantilla.ApiRest5 == "") ? false : true,
	},
	{
	    ID: 6,
	    TieneMaestro: false,
	    Muestra: datos_plantilla.Muestra6,
	    Campo: datos_plantilla.StrCampo6,
	    Texto: datos_plantilla.StrTexto6,
	    Sp: datos_plantilla.IntSp6,
	    Repite: datos_plantilla.IntRepite6,
	    Alto: datos_plantilla.IntAlto6,
	    Borde: datos_plantilla.IntBorde6,
	    OrdenC: (datos_plantilla.StrOrden6 != "") ? datos_plantilla.StrOrden6 : Lista_Campo_Orden[0].ID,
	    OrdenAsc: (datos_plantilla.IntOrden6 == 0) ? false : true,
	    CargaDefecto: (datos_plantilla.ApiRest6 == "") ? false : true,
	},
	{
	    ID: 7,
	    TieneMaestro: false,
	    Muestra: datos_plantilla.Muestra7,
	    Campo: datos_plantilla.StrCampo7,
	    Texto: datos_plantilla.StrTexto7,
	    Sp: datos_plantilla.IntSp7,
	    Repite: datos_plantilla.IntRepite7,
	    Alto: datos_plantilla.IntAlto7,
	    Borde: datos_plantilla.IntBorde7,
	    OrdenC: (datos_plantilla.StrOrden7 != "") ? datos_plantilla.StrOrden7 : Lista_Campo_Orden[0].ID,
	    OrdenAsc: (datos_plantilla.IntOrden7 == 0) ? false : true,
	    CargaDefecto: (datos_plantilla.ApiRest7 == "") ? false : true,
	},
    ];

    dataGrid = $("#Informes_" + tipo_informe).dxDataGrid({
        height: 310,
        dataSource: listas_plantilla,
        keyExpr: "ID",
    }).dxDataGrid("instance");

}

//Para validar caracteres espeaciales
function EsCaracterEspecial(key) {
    if (key != undefined) {
        if (key.includes('#') || key.includes('&') || key.includes('%') || key.includes('^') || key.includes('$') || key.includes('@') || key.includes(',') || key.includes('.') || key.includes(')') || key.includes('(') || key.includes('!') || key.includes('~') || key.includes('/') || key.includes('?') || key.includes(':') || key.includes(';') || key.includes('<') || key.includes('>') || key.includes('[') || key.includes(']') || key.includes('{') || key.includes('}') || key.includes('=') || key.includes('+') || key.includes('-') || key.includes('*') || key.includes('_')) {
            return true;
        }
    }

    return false;
}

