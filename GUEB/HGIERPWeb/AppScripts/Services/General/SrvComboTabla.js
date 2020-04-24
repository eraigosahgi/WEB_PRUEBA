//Documentación
//****************************************************************************************
//**Asignar un Valor:									Set_Nombre del campo(Valor)     **
//**Para bloquear el campo :								Bloquear_Nombre del campo   **
//**para Obtener el valor del campo:					txt_hgi_Nombre del campo        **
//**para Obtener el Id de Seguridad del campo:			txt_IdSeguridad_Nombre del campo**
//**Para borrar los datos del control y la variable:	Limpiar_Nombre del campo        **
//**Para Desbloquear el campo y permitir busqueda:      Desbloquear_Nombre del campo    **
//**Para indicar campo Valido							Campo_Valido_Nombre del campo   **
//**Para indicar campo Invalido							Campo_Invalido_Nombre del campo **
//****************************************************************************************

//Servicio de Filtro Generico HGI
var AppSrvComboTabla = angular.module('AppSrvComboTabla', ['dx'])
 //.config(function ($httpProvider) {
 //	$httpProvider.interceptors.push(myInterceptorToken);
 //})

.service('SrvComboTabla', function ($location, $q) {
	this.ObtenerFiltro = function (data) {
		var Titulo, Nombre, Icono, Tecla, urlapi, Campo_Codigo, Campo_Descripcion, Campo_Seguridad, ValidarVacio, index, LargoCodigo, LargoTexto, Nombre_Function, Ocultar_Lista, Grupo_Validacion;

		Titulo = (data.Titulo == undefined || data.Titulo == "") ? data.Nombre : data.Titulo;
		Nombre = data.Nombre;
		Icono = data.Icono;
		Tecla = (data.Tecla == undefined) ? 115 : data.Tecla;
		urlapi = (data.urlapi == undefined) ? "" : data.urlapi;
		Campo_Codigo = (data.Campo_Codigo == undefined) ? "Codigo" : data.Campo_Codigo;
		Campo_Seguridad = (data.Campo_Seguridad == undefined) ? "Codigo" : data.Campo_Seguridad;
		Campo_Descripcion = (data.Campo_Descripcion == undefined) ? "Descripcion" : data.Campo_Descripcion;
		ValidarVacio = (data.ValidarVacio == undefined) ? false : data.ValidarVacio;
		index = (data.index == undefined) ? 0 : data.index;
		LargoCodigo = (data.LargoCodigo == undefined) ? 2 : data.LargoCodigo;
		LargoTexto = (data.LargoTexto == undefined) ? 7 : data.LargoTexto;
		Nombre_Function = (data.Nombre_Function == undefined) ? "" : data.Nombre_Function;
		Ocultar_Lista = (data.Ocultar_Lista == undefined) ? false : data.Ocultar_Lista;
		Requerido = (data.Grupo_Validacion != undefined && data.Grupo_Validacion != "") ? ".dxValidator({ validationGroup: '" + data.Grupo_Validacion + "', validationRules: [{type: 'required',message: 'Debe seleccionar " + Titulo + "'}]})" : "";
		Mensaje_Validacion = (data.Mensaje_Validacion == undefined) ? "Debe indicar un valor real" : data.Mensaje_Validacion;



		//Html de vista modal        
		var Modal = '<!DOCTYPE html><html xmlns="http://www.w3.org/1999/xhtml"><head runat="server">    <title></title></head><body>   <form><div id="modal_Buscar_' + Nombre + '" class="modal fade show" style="display: none; z-index:999999;" ><div class="modal-dialog">    <div class="modal-content"><div id="EncabezadoModal" class="modal-header"><h5 style="margin-bottom: 10px;" class="modal-title text-left" >Búsqueda de ' + Titulo + '</h5><button type="button" class="close" ></button><button id="cerrar' + Nombre + '" name="cerrar' + Nombre + '"  onclick=cerrarModalComboTabla("modal_Buscar_' + Nombre + '"); style="border-style:none; margin-left:20px; background-color:transparent; color:#f05b41; font-weight: bold;    font-size: 16px !important;" >X</button></div><div ><div class="col-md-12 "> <div ><div class="col-md-12"><div class="panel panel-white"><div><br /><br /><div class="col-md-12">    <div class="col-md-10">    </div>   </div>    </div>    <br />    <div class="panel-body"><div class="demo-container" name="DivPrueba">    <div id="grid_' + Nombre + '" name="grid_' + Nombre + '"></div></div>    </div></div></div>    </div></div></div><div id="divsombra" class="modal-footer" style="margin-top: 22%"></div>    </div></div></div>    </form></body></html>';

		//Codigo de selección de la opcion dentro del grid		 Función Obtener dato maestro
		var codigo_busqueda = "var txt_Error_hgi_" + Nombre + ";      var Datos_hgi_" + Nombre + "; Codigo_Temp" + Nombre + " =''; var tecla_enter_hgi_" + Nombre + " =false;  var foco_campo_actual_" + Nombre + "='descripcion';     var txt_hgi_" + Nombre + " ='';  var txt_IdSeguridad_" + Nombre + " ='';    function Obtener_hgi_" + Nombre + '(Codigo) {  fLen = Datos_hgi_' + Nombre + ".length;   var valor_ubicado=false;    for (i = 0; i < fLen; i++) {     if (Datos_hgi_" + Nombre + "[i]." + Campo_Codigo + " == Codigo) {    txt_hgi_" + Nombre + " =Codigo.toString();        Codigo = Codigo ;    $('#txt_lista_" + Nombre + "').dxSelectBox({ value: txt_hgi_" + Nombre + "});      txt_IdSeguridad_" + Nombre + " = Datos_hgi_" + Nombre + "[i]." + Campo_Seguridad + ";  valor_ubicado=true;    if(tecla_enter_hgi_" + Nombre + "==false){     tecla_enter_hgi_" + Nombre + "=true;  " + Nombre_Function + " $('#txt_filtro_" + Nombre + "').focus();   }  setTimeout(function(){ tecla_enter_hgi_" + Nombre + "=false; valor_ubicado =false;},1000); valor_ubicado =true;     break;    }    }   if(!valor_ubicado){ Campo_Invalido_" + Nombre + "();   }else{  $('#txt_filtro_" + Nombre + "').val(Codigo);  Campo_Valido_" + Nombre + "();   }   }";
		//Jquery con webapi        		
		//Petición Rest y creación de modal
		var json = "<script>  " + codigo_busqueda + "  $.ajax({url: '" + sessionStorage.getItem("RutaServicios") + urlapi + "',headers: {'Authorization': 'Bearer  " + sessionStorage.getItem("Token") + "'}, success: function(result){ Datos_hgi_" + Nombre + "=result;    $('#txt_lista_" + Nombre + "').dxSelectBox({dataSource: result,tabIndex: " + index + ", valueExpr: '" + Campo_Codigo + "',  displayExpr: '" + Campo_Descripcion + "',	searchEnabled: true , onValueChanged: function(e) {  Obtener_hgi_" + Nombre + "(e.value);   }	})" + Requerido + ";       $('#grid_" + Nombre + "').dxDataGrid({ dataSource: result, keyExpr: '" + Campo_Codigo + "',onContentReady: function (e) {   $('#txt_filtro_" + Nombre + "').prop('disabled', false); 	if(foco_campo_actual_" + Nombre + " =='descripcion' ){$('#txtFiltroDescripcion_" + Nombre + "').focus();}else{$('#txtFiltroCodigo_" + Nombre + "').focus();}    },onRowDblClick:function(e) { Obtener_hgi_" + Nombre + "(e.key);  cerrarModalComboTabla('modal_Buscar_" + Nombre + "'); },  onFocusedRowChanged: function(e) {    try {    } catch (a) {$('#grid_" + Nombre + "').dxDataGrid('instance').refresh();}      const taskItem = getTaskDataItem(e.row);            const focusedRowKey = e.component.option('focusedRowKey');            $('#taskSubject').html(taskItem.subject);            $('#taskDetails').html(taskItem.description);            $('#taskStatus').html(taskItem.status);            $('#taskProgress').text(taskItem.progress);    Codigo_Temp" + Nombre + "=focusedRowKey;   },   onKeyDown: function(data) { if (data.event.originalEvent.key=='Enter'){  Obtener_hgi_" + Nombre + "(Codigo_Temp" + Nombre + ");  $('#cerrar" + Nombre + "').click();       }        }, rowAlternationEnabled: true,showRowLines: true,showColumnLines: true,showBorders: true,  paging: {  pageSize: 12     },  pager: {    showInfo: true}, columns: [{caption: 'Código',tabIndex:" + index + ", dataType:'string', dataField: '" + Campo_Codigo + "',calculateFilterExpression: function(value, selectedFilterOperations, target) { $('#grid_" + Nombre + " :input:first').focus(); return this.defaultCalculateFilterExpression.apply(this, arguments);  },cssClass: 'col-md-3',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p   title=\"Seleccionar " + Titulo + "\"  + >' + options.data." + Campo_Codigo + " + '</p>')).appendTo(container);}},{caption: 'Descripción',dataField: '" + Campo_Descripcion + "',cssClass: 'col-md-9',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p taget=_self  data-dismiss=\"modal\" title=\"Seleccionar " + Titulo + "\" onclick=Obtener_hgi_" + Nombre + "(' + options.data." + Campo_Codigo + " + ')>' + options.data." + Campo_Descripcion + " + '</p>')).appendTo(container);} }], focusedRowEnabled: true,  filterRow: {            visible: true,            applyFilter: 'auto'        }}); txt_Error_hgi_" + Nombre + " ='';  },error: function (resultadoerror) { txt_Error_hgi_" + Nombre + " = resultadoerror.responseText;}});    </script>";
		//Funcion que permite abrir modal
		var FnoLlamaFiltro = "<script>  function Click_Hgi_" + Nombre + "() {   $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1});  abrirModalComboTabla('modal_Buscar_" + Nombre + "');  setTimeout(function(){	$('#grid_" + Nombre + "   input:eq(1)').focus();     $('#grid_" + Nombre + "  :input:first').attr('id', 'txtFiltroCodigo_" + Nombre + "');    $('#grid_" + Nombre + "  :input:first').attr('tabindex', '1000000');   $('#grid_" + Nombre + "   input:eq(1)').attr('tabindex','1000001');  $('#grid_" + Nombre + "   input:eq(1)').attr('id', 'txtFiltroDescripcion_" + Nombre + "');                   $('#txtFiltroCodigo_" + Nombre + "').attr('title','Para buscar por la descripción presione la tecla enter o la tecla Tab');     $('#txtFiltroCodigo_" + Nombre + "').keydown(function(event){ if(event.keyCode==39){ $('#txtFiltroDescripcion_" + Nombre + "').focus();  } if(event.keyCode==40){  $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: 0}); $('#grid_" + Nombre + " tr:eq(2)').focus();}});       $('#txtFiltroDescripcion_" + Nombre + "').keydown(function(event){   if(event.keyCode==37){ $('#txtFiltroCodigo_" + Nombre + "').focus();  } if(event.keyCode==40){  $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: 0}); $('#grid_" + Nombre + " tr:eq(2)').focus();}});         $('#txtFiltroCodigo_" + Nombre + "').focus(function() { $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1}); foco_campo_actual_" + Nombre + " ='codigo';});   $('#txtFiltroDescripcion_" + Nombre + "').focus(function() { $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1});  foco_campo_actual_" + Nombre + " ='descripcion';});                   }, 1000); } </script>";

		//Crea función para bloquear campo
		var BloquearCampo = "<script> function Bloquear_" + Nombre + "() { $('#txt_filtro_" + Nombre + "').prop('disabled', true); $('#txt_lista_" + Nombre + "').dxSelectBox({ disabled:true}); 	$('#Div_" + Nombre + "').removeClass('dx-texteditor-buttons-container'); } </script>";

		//Crea función para Desbloquear campo
		var DesbloquearCampo = "<script> function Desbloquear_" + Nombre + "() { $('#txt_filtro_" + Nombre + "').prop('disabled', false);	$('#txt_lista_" + Nombre + "').dxSelectBox({ disabled:false});	$('#Div_" + Nombre + "').addClass('dx-button-content'); } </script>";

		//Crea función para Limpiar campo
		var LimpiarCampo = "<script> function Limpiar_" + Nombre + "() { txt_hgi_" + Nombre + "='';  $('#txt_filtro_" + Nombre + "').val('');  $('#txt_lista_" + Nombre + "').dxSelectBox({ value:''});    } </script>";

		//Asignar valor
		var AsignarValorCampo = "<script> function Set_" + Nombre + "(Valor) {  $('#txt_filtro_" + Nombre + "').val(Valor); txt_hgi_" + Nombre + "=Valor;    $('#txt_lista_" + Nombre + "').dxSelectBox({ value:Valor}); }  </script>";

		//Campo Valido e Invalido
		//var ValidarCampo = "<script> function Campo_Invalido_" + Nombre + " () {$('#" + Nombre + "').addClass('dx-invalid'); $('#txt_filtro_" + Nombre + "').attr('placeholder','Debe indicar un valor real');  setTimeout(function(){ Obtener_hgi_" + Nombre + "('0');	$('#txt_filtro_" + Nombre + "').focus();},1000);      }; function Campo_Valido_" + Nombre + " () {  $('#txt_lista_" + Nombre + "').dxSelectBox({ value: txt_hgi_" + Nombre + " });  $('#" + Nombre + "').removeClass('dx-invalid'); $('#txt_filtro_" + Nombre + "').attr('placeholder',''); };  </script>";
		var ValidarCampo = "<script> function Campo_Invalido_" + Nombre + " () {$('#" + Nombre + "').addClass('dx-invalid'); $('#txt_filtro_" + Nombre + "').attr('placeholder','" + Mensaje_Validacion + "');   Set_" + Nombre + "('');   setTimeout(function(){ $('#txt_filtro_" + Nombre + "').focus();},200);       }; function Campo_Valido_" + Nombre + " () {  $('#txt_lista_" + Nombre + "').dxSelectBox({ value: txt_hgi_" + Nombre + " });  $('#" + Nombre + "').removeClass('dx-invalid'); $('#txt_filtro_" + Nombre + "').attr('placeholder',''); };  </script>";

		//Busca el valor ingresado en la lista de busqueda
		var TeclaEnter = ' $("#txt_filtro_' + Nombre + '").keydown(function (event) { if (event.key == "Enter") {  Obtener_hgi_' + Nombre + '(txt_hgi_' + Nombre + ');  } });';

		//Función para actualizar los datos de un Combo Tabla en tiempo de ejecución
		var ActualizarMaestro = "    function Actualiza_Maestro_" + Nombre + "(data){  Datos_hgi_" + Nombre + "=data;   $('#txt_lista_" + Nombre + "').dxSelectBox({dataSource: data,tabIndex: " + index + ", valueExpr: '" + Campo_Codigo + "',  displayExpr: '" + Campo_Descripcion + "',	searchEnabled: true , onValueChanged: function(e) {   Obtener_hgi_" + Nombre + "(e.value);   }	})" + Requerido + ";       $('#grid_" + Nombre + "').dxDataGrid({ dataSource: data, keyExpr: '" + Campo_Codigo + "',onContentReady: function (e) {   $('#txt_filtro_" + Nombre + "').prop('disabled', false); 	console.log('content ready'); },onRowDblClick:function(e) { Obtener_hgi_" + Nombre + "(e.key);  cerrarModalComboTabla('modal_Buscar_" + Nombre + "'); },  onFocusedRowChanged: function(e) {    try {    } catch (a) {$('#grid_" + Nombre + "').dxDataGrid('instance').refresh();}      const taskItem = getTaskDataItem(e.row);            const focusedRowKey = e.component.option('focusedRowKey');            $('#taskSubject').html(taskItem.subject);            $('#taskDetails').html(taskItem.description);            $('#taskStatus').html(taskItem.status);            $('#taskProgress').text(taskItem.progress);    Codigo_Temp" + Nombre + "=focusedRowKey;   },   onKeyDown: function(data) { if (data.event.originalEvent.key=='Enter'){  Obtener_hgi_" + Nombre + "(Codigo_Temp" + Nombre + ");  $('#cerrar" + Nombre + "').click();       }        }, rowAlternationEnabled: true,showRowLines: true,showColumnLines: true,showBorders: true,  paging: {  pageSize: 12     },  pager: {    showInfo: true}, columns: [{caption: 'Código',tabIndex:" + index + ", dataType:'string', dataField: '" + Campo_Codigo + "',calculateFilterExpression: function(value, selectedFilterOperations, target) { $('#grid_" + Nombre + " :input:first').focus(); return this.defaultCalculateFilterExpression.apply(this, arguments);  },cssClass: 'col-md-3',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p   title=\"Seleccionar " + Titulo + "\"  + >' + options.data." + Campo_Codigo + " + '</p>')).appendTo(container);}},{caption: 'Descripción',dataField: '" + Campo_Descripcion + "',cssClass: 'col-md-9',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p taget=_self  data-dismiss=\"modal\" title=\"Seleccionar " + Titulo + "\" onclick=Obtener_hgi_" + Nombre + "(' + options.data." + Campo_Codigo + " + ')>' + options.data." + Campo_Descripcion + " + '</p>')).appendTo(container);} }], focusedRowEnabled: true,  filterRow: {            visible: true,            applyFilter: 'auto'        }}); }";

		//Valida si al perder el foco, esta vacio el codigo y la lista aun tiene datos
		var validar_pierde_foco = "$('#txt_filtro_" + Nombre + "').blur(function () {   if( txt_hgi_" + Nombre + "=='' || txt_hgi_" + Nombre + " ==undefined){ Set_" + Nombre + "('')}}    );";

		var BuscarFiltro = '<script>  ' + ActualizarMaestro + '  ' + TeclaEnter + '  ' + validar_pierde_foco + '          $("#txt_filtro_' + Nombre + '").change(function () {  txt_hgi_' + Nombre + ' = txt_hgi_' + Nombre + ';  if (txt_hgi_' + Nombre + '!=""){   Obtener_hgi_' + Nombre + '(txt_hgi_' + Nombre + ');       }});   </script>';






		//Impresión de campos
		return $.when().then(function () {
			var ParametroListaOculta = (Ocultar_Lista == true) ? 'style="visibility:hidden"' : "";
			return json + '<div class="row" ><div class="col-md-' + LargoCodigo + '"  id="' + Nombre + '" class="dx-textbox dx-texteditor "  ><div class="dx-dropdowneditor-input-wrapper"><input   type="hidden" ><div class="dx-texteditor-container"><input style="text-align: center;" autocomplete="off" disabled id="txt_filtro_' + Nombre + '" name="txt_filtro_' + Nombre + '" ng-model="hgi_filtro_' + Nombre + '" class="form-control dx-Next" aria-haspopup="true" aria-autocomplete="list" type="text" spellcheck="false" tabindex="' + index + '" aria-expanded="false" combotabla="" role="combobox"><div data-dx_placeholder="" class="dx-placeholder dx-state-invisible"></div><div  class="dx-texteditor-buttons-container"></div></div></div></div><div   ' + ParametroListaOculta + '  class="col-md-' + LargoTexto + '" id="txt_lista_' + Nombre + '" name="txt_lista_' + Nombre + '" style="margin-left:-8px; margin-right:8px;"></div></div>   <script> $(function () {      $("#txt_filtro_' + Nombre + '").keyup(function () {    txt_hgi_' + Nombre + ' = $("#txt_filtro_' + Nombre + '").val();      }); });   $("#txt_filtro_' + Nombre + '").keydown(function () {  if (event.keyCode == ' + Tecla + ') {   Click_Hgi_' + Nombre + '();   }        });     </script>   ' + Modal + FnoLlamaFiltro + BloquearCampo + LimpiarCampo + AsignarValorCampo + DesbloquearCampo + BuscarFiltro + ValidarCampo;
		});

	}

});


AppSrvComboTabla.directive('hgiCombo', function ($compile) {
	return {
		compile: function compile(tElement, tAttrs, transclude) {
			return {
				post: function preLink(scope, elem, iAttrs, controller) {
					var scopePropName = iAttrs['hgiCombo'];
					var linkingFunc = $compile(scope[scopePropName]);
					linkingFunc(scope, function (newElem) {
						elem.replaceWith(newElem);
					});
				}
			};
		}
	}
});

function getTaskDataItem(row) {
	const rowData = row && row.data;
	const taskItem = {
		subject: "",
		description: "",
		status: "",
		progress: ""
	};
	if (rowData) {
		taskItem.subject = rowData.Task_Subject;
		taskItem.description = rowData.Task_Description;
		taskItem.status = rowData.Task_Status;
		if (rowData.Task_Completion) {
			taskItem.progress = rowData.Task_Completion + "%";
		}
	}
	return taskItem;
}


//function Actualiza_Maestro_Documento_transaccion_ref2(data) {
//	$('#txt_lista_Documento_transaccion_ref').dxSelectBox({
//		dataSource: data, tabIndex: 9, valueExpr: 'Codigo', displayExpr: 'Descripcion', searchEnabled: true, onValueChanged: function (e) {
//			Obtener_hgi_Documento_transaccion_ref(e.value);
//		}
//	});

//	$('#grid_Documento_transaccion_ref').dxDataGrid({
//		dataSource: data, keyExpr: 'Codigo',
//		onContentReady: function (e) {
//			$('#txtFiltroCodigo_Documento_transaccion_ref').focus();
//		}, onRowDblClick: function (e) {
//			Obtener_hgi_Documento_transaccion_ref(e.key);
//			cerrarModalComboTabla('modal_Buscar_Documento_transaccion_ref');
//		}, onFocusedRowChanged: function (e) {
//			try {
//			} catch (a) {
//				$('#grid_Documento_transaccion_ref').dxDataGrid('instance').refresh();
//			}
//			const taskItem = getTaskDataItem(e.row);
//			const focusedRowKey = e.component.option('focusedRowKey');
//			$('#taskSubject').html(taskItem.subject);
//			$('#taskDetails').html(taskItem.description);
//			$('#taskStatus').html(taskItem.status);
//			$('#taskProgress').text(taskItem.progress);
//			Codigo_TempDocumento_transaccion_ref = focusedRowKey;
//		}, onKeyDown: function (data) {
//			if (data.event.originalEvent.key == 'Enter') {
//				Obtener_hgi_Documento_transaccion_ref(Codigo_TempDocumento_transaccion_ref);
//				$('#cerrarDocumento_transaccion_ref').click();
//			}
//		}, rowAlternationEnabled: true,
//		showRowLines: true,
//		showColumnLines: true,
//		showBorders: true,
//		paging: { pageSize: 12 },
//		pager: { showInfo: true },
//		columns: [{
//			caption: 'Código', tabIndex: 9, dataType: 'string',
//			dataField: 'Codigo',
//			calculateFilterExpression: function (value, selectedFilterOperations, target) {
//				$('#grid_Documento_transaccion_ref :input:first').focus();
//				return this.defaultCalculateFilterExpression.apply(this, arguments);
//			}, cssClass: 'col-md-3', cellTemplate: function (container, options) { $('<div style=\"text-align:left\">').append($('<p   title=\"Seleccionar " + Nombre + "\"  + >' + options.data.Codigo + '</p>')).appendTo(container); }
//		}, {
//			caption: 'Descripción', dataField: 'Descripcion', cssClass: 'col-md-9',
//			cellTemplate: function (container, options) { $('<div style=\"text-align:left\">').append($('<p taget=_self  data-dismiss=\"modal\" title=\"Seleccionar " + Nombre + "\" onclick=Obtener_hgi_" + Nombre + "(' + options.data.Codigo + ')>' + options.data.Descripcion + '</p>')).appendTo(container); }
//		}], focusedRowEnabled: true, filterRow: { visible: true, applyFilter: 'auto' }
//	});
//}



