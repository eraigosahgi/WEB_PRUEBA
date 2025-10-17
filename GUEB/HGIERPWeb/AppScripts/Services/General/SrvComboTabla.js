//Documentación
//*****************************************************************************************
//**Asignar un Valor:									Set_Nombre del campo(Valor)      **
//**Para bloquear el campo :							Bloquear_Nombre del campo		 **
//**para Obtener el valor del campo:					txt_hgi_Nombre del campo         **
//**para Obtener el Id de Seguridad del campo:			txt_IdSeguridad_Nombre del campo **
//**Para borrar los datos del control y la variable:	Limpiar_Nombre del campo         **
//**Para Desbloquear el campo y permitir busqueda:      Desbloquear_Nombre del campo     **
//**Para indicar campo Valido							Campo_Valido_Nombre del campo    **
//**Para indicar campo Invalido							Campo_Invalido_Nombre del campo  **
//**Para indicar que el campo es requerido				Campo_Requerido_Nombre del campo **
// Se debe enviar el grupo de validacion												 **
//**Para actualizar el tab index                        Actualiza_TabIndex_Nombre(index) **
//*****************************************************************************************

//Servicio de Filtro Generico HGI
var AppSrvComboTabla = angular.module('AppSrvComboTabla', ['dx'])

    .service('SrvComboTabla', function ($location, $q) {
        this.ObtenerFiltro = function (data) {
            var Titulo, Nombre, Icono, Tecla, urlapi, urlapi2, urlapi3, Campo_Codigo, Campo_Descripcion, Campo_Seguridad, ValidarVacio, index, LargoCodigo, LargoTexto, Nombre_Function, Ocultar_Lista, Grupo_Validacion, TextoLibre, Valor, Contenedor, Parametro, Accesskey;


            Titulo = (data.Titulo == undefined || data.Titulo == "") ? data.Nombre : data.Titulo;
            Nombre = data.Nombre;
            Icono = data.Icono;
            Tecla = (data.Tecla == undefined) ? 115 : data.Tecla;
            urlapi = (data.urlapi == undefined) ? "" : data.urlapi;
            urlapi2 = (data.urlapi2 == undefined) ? "" : data.urlapi2;
            urlapi3 = (data.urlapi3 == undefined) ? "" : data.urlapi3;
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
            Campo_es_Filtro = (data.EsFiltro == undefined) ? false : data.EsFiltro;
            Mensaje_Validacion = (Campo_es_Filtro) ? "TODOS" : (data.Mensaje_Validacion == undefined) ? "Debe indicar " + Titulo : data.Mensaje_Validacion;
            TextoLibre = (data.TextoLibre == undefined) ? false : data.TextoLibre;
            Valor_Campo = (data.Valor == undefined) ? "" : data.Valor;
            Nombre_Function = Nombre_Function.replace('();', '');
            Contenedor = (data.Contenedor == undefined) ? "r" : data.Contenedor;
            Parametro = (data.Parametro == undefined) ? "" : data.Parametro;
            Accesskey = (data.Accesskey == undefined) ? "" : data.Accesskey;
            var Datos_hgi_full = {
                Titulo: Titulo,
                Nombre: Nombre,
                Icono: Icono,
                Tecla: Tecla,
                urlapi: urlapi,
                urlapi2: urlapi2,
                urlapi3: urlapi3,
                Campo_Codigo: Campo_Codigo,
                Campo_Seguridad: Campo_Seguridad,
                Campo_Descripcion: Campo_Descripcion,
                ValidarVacio: ValidarVacio,
                index: index,
                LargoCodigo: LargoCodigo,
                LargoTexto: LargoTexto,
                Nombre_Function: Nombre_Function,
                Ocultar_Lista: Ocultar_Lista,
                Campo_es_Filtro: Campo_es_Filtro,
                Mensaje_Validacion: Mensaje_Validacion,
                TextoLibre: TextoLibre,
                Valor: Valor,
                Parametro: Parametro
            };

            var datos_full = JSON.stringify(Datos_hgi_full);

            var mensaje_corto = (Campo_es_Filtro) ? "*" : (data.Mensaje_Validacion == undefined) ? "Debe indicar " + Titulo : data.Mensaje_Validacion;

            //Se agrega alto de pantalla para que la ventana modal, no pueda ser mas grande que el alto de la pantalla del navegador.
            var alto_pantalla = $(window).height() - 200;

            //Html de vista modal        		
            var Modal = '<div id="modal_Buscar_' + Nombre + '" class="modal fade show" style="display: none; z-index:999999;" ><div class="modal-dialog">    <div class="modal-content"><div id="EncabezadoModal" class="modal-header"><h5 style="margin-bottom: 10px;" class="modal-title text-left" >Seleccionar ' + Titulo + '</h5><button type="button" class="close" ></button><input type="button" id="cerrar' + Nombre + '"   onclick=' + "cerrarModalComboTabla('" + 'modal_Buscar_' + Nombre + "')" + ' style="border-style:none; margin-left:20px; background-color:transparent; color:#f05b41; font-weight: bold;    font-size: 16px !important;" value="X" /></div><div ><div class="col-md-12 "> <div class="panel panel-white" style="padding-bottom: 10px;">    <div class="panel-body">    <div id="grid_' + Nombre + '" name="grid_' + Nombre + '" style="max-height:' + alto_pantalla + 'px"></div></div>    </div></div>   </div></div></div>    </div>';

            //Codigo de selección de la opcion dentro del grid		 Función Obtener dato maestro		
            var codigo_busqueda = " var urlapi_hgi_" + Nombre + ";    var Datos_hgi_full_" + Nombre + "=" + datos_full + ";      urlapi_hgi_" + Nombre + "2='" + urlapi2 + "';   var txt_Error_hgi_" + Nombre + ";      var Datos_hgi_" + Nombre + "=''; Codigo_Temp" + Nombre + " =''; var tecla_enter_hgi_" + Nombre + " =false;  var foco_campo_actual_" + Nombre + "='descripcion';     var txt_hgi_" + Nombre + " ='" + Valor_Campo + "';  var txt_IdSeguridad_" + Nombre + " ='';    function Obtener_hgi_" + Nombre + '(Codigo) {   Obtener_hgi(Codigo, Datos_hgi_' + Nombre + ', txt_hgi_' + Nombre + ', ' + Nombre + ', txt_IdSeguridad_' + Nombre + ', tecla_enter_hgi_' + Nombre + ',Datos_hgi_full_' + Nombre + ',' + Nombre_Function + '); txt_hgi_' + Nombre + '= Datos_hgi_full_' + Nombre + '.Valor;   }';
            //Jquery con webapi        		
            //Petición Rest y creación de modal
            var crear_grid = "";

            var carga_de_grid_desde_inicio = (urlapi != "") ? "  $.ajax({url: '" + sessionStorage.getItem("RutaServicios") + urlapi + "',headers: {'Authorization': 'Bearer  " + sessionStorage.getItem("Token") + "'}, success: function(result){    Actualiza_Maestro_" + Nombre + "(result);  },error: function (resultadoerror) { txt_Error_hgi_" + Nombre + " = resultadoerror.responseText;}})" : "";

            var json = "<script>  " + codigo_busqueda + carga_de_grid_desde_inicio + "     </script>";

            //Funcion que permite abrir modal
            var FnoLlamaFiltro = "<script>    function configurarModal_" + Nombre + "(){  $('#" + Contenedor + " tr').addClass('tr_temp'); $('.tr_temp').removeClass('dx-row');  setTimeout(function(){    $('#grid_" + Nombre + "').dxDataGrid('instance').beginCustomLoading();      $('#grid_" + Nombre + "').dxDataGrid('instance').refresh();	$('#grid_" + Nombre + "   input:eq(1)').focus();     $('#grid_" + Nombre + "  :input:first').attr('id', 'txtFiltroCodigo_" + Nombre + "');    $('#grid_" + Nombre + "  :input:first').attr('tabindex', '1000000');   $('#grid_" + Nombre + "   input:eq(1)').attr('tabindex','1000001');  $('#grid_" + Nombre + "   input:eq(1)').attr('id', 'txtFiltroDescripcion_" + Nombre + "');                   $('#txtFiltroCodigo_" + Nombre + "').attr('title','Para buscar por la descripción presione la tecla enter o la tecla Tab');     $('#txtFiltroCodigo_" + Nombre + "').keydown(function(event){ if(event.keyCode==39){ $('#txtFiltroDescripcion_" + Nombre + "').focus();  } if(event.keyCode==40){  $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: 0}); $('#grid_" + Nombre + " tr:eq(2)').focus();}});       $('#txtFiltroDescripcion_" + Nombre + "').keydown(function(event){   if(event.keyCode==37){  $('#txtFiltroCodigo_" + Nombre + "').focus();  } if(event.keyCode==40){   $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: 0}); $('#grid_" + Nombre + " tr:eq(2)').focus();}});         $('#txtFiltroCodigo_" + Nombre + "').focus(function() { $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1}); foco_campo_actual_" + Nombre + " ='codigo';});   $('#txtFiltroDescripcion_" + Nombre + "').focus(function() { $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1});  foco_campo_actual_" + Nombre + " ='descripcion';});                   }, 1000);}           function Click_Hgi_" + Nombre + "() {   $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1});  try{ validar_lista_llena(Datos_hgi_" + Nombre + ",urlapi_hgi_" + Nombre + "2,Actualiza_Maestro_" + Nombre + ",txt_Error_hgi_" + Nombre + "," + Nombre + ");} catch (err) {}  abrirModalComboTabla('modal_Buscar_" + Nombre + "'); configurarModal_" + Nombre + "();   } </script>";

            //Crea función para bloquear campo
            var BloquearCampo = "<script> function Bloquear_" + Nombre + "() { $('#txt_filtro_" + Nombre + "').prop('disabled', true); $('#txt_lista_" + Nombre + "').dxSelectBox({ disabled:true}); 	$('#Div_" + Nombre + "').removeClass('dx-texteditor-buttons-container'); } </script>";


            //Crea función para Desbloquear campo
            var DesbloquearCampo = "<script> function Desbloquear_" + Nombre + "() { $('#txt_filtro_" + Nombre + "').prop('disabled', false);   $('#txt_lista_" + Nombre + " > div > div > div.dx-texteditor-buttons-container > div').removeClass('dx-state-disabled'); 	$('#txt_lista_" + Nombre + "').dxSelectBox({ disabled:false});	$('#Div_" + Nombre + "').addClass('dx-button-content'); } </script>";

            //Crea función para Limpiar campo
            var LimpiarCampo = "<script> function Limpiar_" + Nombre + "() { txt_hgi_" + Nombre + "='';  $('#txt_filtro_" + Nombre + "').val('');  $('#txt_lista_" + Nombre + "').dxSelectBox({ value:''});    } </script>";

            //Asignar valor		
            var AsignarValorCampo = "<script> function Set_" + Nombre + "(Valor) { Set_hgi_datos(Valor,Datos_hgi_" + Nombre + ",txt_hgi_" + Nombre + ", " + Nombre + ", txt_IdSeguridad_" + Nombre + ", tecla_enter_hgi_" + Nombre + ",Datos_hgi_full_" + Nombre + "," + Nombre_Function + ");  txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;  }   if(Valor_Campo!=''){Set_" + Nombre + "(Valor_Campo);} </script>";

            //Campo Valido e Invalido				
            var ValidarCampo = "<script> function Campo_Invalido_" + Nombre + " () {	Campo_Invalido(Valor,Datos_hgi_" + Nombre + ",txt_hgi_" + Nombre + ", " + Nombre + ", txt_IdSeguridad_" + Nombre + ", tecla_enter_hgi_" + Nombre + ",Datos_hgi_full_" + Nombre + ");	 }; function Campo_Valido_" + Nombre + " () {  Campo_Valido(Datos_hgi_full_" + Nombre + ",txt_hgi_" + Nombre + "," + Nombre_Function + "); txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;  };  </script>";

            //Busca el valor ingresado en la lista de busqueda
            var TeclaEnter = ' $("#txt_filtro_' + Nombre + '").keydown(function (event) { if (event.key == "Enter") {  envia_foco_al_siguiente_campo_ComboTabla(Datos_hgi_full_' + Nombre + '.index);  } });';

            //var TeclaEnter = "";

            //Función para actualizar los datos de un Combo Tabla en tiempo de ejecución		
            var ActualizarMaestro2 = "<script> $('#txt_lista_" + Nombre + "').dxSelectBox({tabIndex: " + index + ",placeholder:'" + Mensaje_Validacion + "',showClearButton:true,  valueExpr: '" + Campo_Codigo + "',  displayExpr: '" + Campo_Descripcion + "',inputAttr: { id:'txt_Descripcion_" + Nombre + "'},	readOnly:true, buttons: [{name: 'BtnAbrirModal_" + Nombre + "' ,location: 'after',options: { disabled:false, icon: 'search',onClick: function () { try{ validar_lista_llena(Datos_hgi_" + Nombre + ",urlapi_hgi_" + Nombre + "2,Actualiza_Maestro_" + Nombre + ",txt_Error_hgi_" + Nombre + "," + Nombre + ");} catch (err) {}    abrirModalComboTabla('modal_Buscar_" + Nombre + "'); configurarModal_" + Nombre + "(); }}}]	})" + Requerido + ";       $('#grid_" + Nombre + "').dxDataGrid({  keyExpr: '" + Campo_Codigo + "',onContentReady: function (e) {  $('#grid_" + Nombre + "').dxDataGrid('instance').endCustomLoading();  $('#txt_filtro_" + Nombre + "').prop('disabled', false); 	if(foco_campo_actual_" + Nombre + " =='descripcion' ){$('#txtFiltroDescripcion_" + Nombre + "').focus();}else{$('#txtFiltroCodigo_" + Nombre + "').focus();}       $('#txt_lista_" + Nombre + " > div > div > div.dx-texteditor-buttons-container > div').removeClass('dx-state-disabled');   },onRowDblClick:function(e) { Obtener_hgi_" + Nombre + "(e.key.toString());  cerrarModalComboTabla('modal_Buscar_" + Nombre + "'); txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;  },  onFocusedRowChanged: function(e) {    try {    } catch (a) {$('#grid_" + Nombre + "').dxDataGrid('instance').refresh();}      const taskItem = getTaskDataItem(e.row);            const focusedRowKey = e.component.option('focusedRowKey');            $('#taskSubject').html(taskItem.subject);            $('#taskDetails').html(taskItem.description);            $('#taskStatus').html(taskItem.status);            $('#taskProgress').text(taskItem.progress);    Codigo_Temp" + Nombre + "=focusedRowKey;   },   onKeyDown: function(data) { if (data.event.originalEvent.key=='Enter'){  Obtener_hgi_" + Nombre + "(Codigo_Temp" + Nombre + ".toString());  $('#cerrar" + Nombre + "').click();  txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;       }        }, rowAlternationEnabled: true,showRowLines: true,showColumnLines: true,showBorders: true,  paging: {  pageSize: 12     },  pager: {    showInfo: true}, columns: [{caption: 'Código',tabIndex:" + index + ",width:'36%', dataType:'string', dataField: '" + Campo_Codigo + "',calculateFilterExpression: function(value, selectedFilterOperations, target) { $('#grid_" + Nombre + " :input:first').focus(); return this.defaultCalculateFilterExpression.apply(this, arguments);  },cssClass: 'col-md-3',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p   title=\"Seleccionar " + Titulo + "\"  + >' + options.data." + Campo_Codigo + " + '</p>')).appendTo(container);}},{caption: 'Descripción',dataField: '" + Campo_Descripcion + "',cssClass: 'col-md-9',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p taget=_self  data-dismiss=\"modal\" title=\"Seleccionar " + Titulo + "\" onclick=Obtener_hgi_" + Nombre + "(' + options.data." + Campo_Codigo + " + '.toString())>' + options.data." + Campo_Descripcion + " + '</p>')).appendTo(container);} }], focusedRowEnabled: true,  filterRow: {            visible: true,            applyFilter: 'auto'        }}); txt_Error_hgi_" + Nombre + " =''; </script>";

            var ActualizarMaestro = "    function Actualiza_Maestro_" + Nombre + "(data){  Datos_hgi_" + Nombre + "=data;     $('#txt_lista_" + Nombre + "').dxSelectBox({dataSource: data,tabIndex: " + index + ", valueExpr: '" + Campo_Codigo + "',  displayExpr: '" + Campo_Descripcion + "',	searchEnabled: true , onValueChanged: function(e) {     }	})" + Requerido + ";       $('#grid_" + Nombre + "').dxDataGrid({ dataSource: data, keyExpr: '" + Campo_Codigo + "',onContentReady: function (e) { $('#grid_" + Nombre + "').dxDataGrid('instance').endCustomLoading();  $('#txt_filtro_" + Nombre + "').prop('disabled', false);  $('#txt_lista_" + Nombre + " > div > div > div.dx-texteditor-buttons-container > div').removeClass('dx-state-disabled');  },onRowDblClick:function(e) { Obtener_hgi_" + Nombre + "(e.key.toString());  cerrarModalComboTabla('modal_Buscar_" + Nombre + "'); },  onFocusedRowChanged: function(e) {    try {    } catch (a) {$('#grid_" + Nombre + "').dxDataGrid('instance').refresh();}      const taskItem = getTaskDataItem(e.row);            const focusedRowKey = e.component.option('focusedRowKey');            $('#taskSubject').html(taskItem.subject);            $('#taskDetails').html(taskItem.description);            $('#taskStatus').html(taskItem.status);            $('#taskProgress').text(taskItem.progress);    Codigo_Temp" + Nombre + "=focusedRowKey;   },   onKeyDown: function(data) { if (data.event.originalEvent.key=='Enter'){  Obtener_hgi_" + Nombre + "(Codigo_Temp" + Nombre + ".toString());  $('#cerrar" + Nombre + "').click();       }        }, rowAlternationEnabled: true,showRowLines: true,showColumnLines: true,showBorders: true,  paging: {  pageSize: 12     },  pager: {    showInfo: true}, columns: [{caption: 'Código',tabIndex:" + index + ", dataType:'string', dataField: '" + Campo_Codigo + "',calculateFilterExpression: function(value, selectedFilterOperations, target) { $('#grid_" + Nombre + " :input:first').focus(); return this.defaultCalculateFilterExpression.apply(this, arguments);  },cssClass: 'col-md-3',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p   title=\"Seleccionar " + Titulo + "\"  + >' + options.data." + Campo_Codigo + " + '</p>')).appendTo(container);}},{caption: 'Descripción',dataField: '" + Campo_Descripcion + "',cssClass: 'col-md-9',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p taget=_self  data-dismiss=\"modal\" title=\"Seleccionar " + Titulo + "\" onclick=Obtener_hgi_" + Nombre + "(' + options.data." + Campo_Codigo + " + '.toString())>' + options.data." + Campo_Descripcion + " + '</p>')).appendTo(container);} }], focusedRowEnabled: true,  filterRow: {            visible: true,            applyFilter: 'auto'        }}); }";

            //Valida si al perder el foco, esta vacio el codigo y la lista aun tiene datos
            var validar_pierde_foco = "$('#txt_filtro_" + Nombre + "').blur(function () {   if( txt_hgi_" + Nombre + "=='' || txt_hgi_" + Nombre + " ==undefined){  Set_" + Nombre + "('')}}    );";

            var BuscarFiltro = '<script>  ' + ActualizarMaestro + '  ' + TeclaEnter + '  ' + validar_pierde_foco + '          $("#txt_filtro_' + Nombre + '").change(function () {  txt_hgi_' + Nombre + ' = txt_hgi_' + Nombre + ';  if (txt_hgi_' + Nombre + '!=""){   Obtener_hgi_' + Nombre + '(txt_hgi_' + Nombre + '.toString());       }});   </script>';

            //Campo Requerido		
            var CampoRequerido = "<script> function Campo_Requerido_" + Nombre + " (grupo_validacion) {	 $('#txt_lista_" + Nombre + "').dxValidator({validationGroup: grupo_validacion,validationRules: [{type: 'required',message: 'Debe Indicar el " + Titulo + "'}]});	};  </script>";

            //Actualizar tabindex
            var ActualizaTabIndex = "<script> function Actualiza_TabIndex_" + Nombre + " (index) { Datos_hgi_full_" + Nombre + ".index = index;  $('#txt_filtro_" + Nombre + "').attr('tabindex', index);	 $('#txt_Descripcion_" + Nombre + "').attr('tabindex', index);	};  </script>";

            //Impresión de campos
            return $.when().then(function () {
                var ParametroListaOculta = (Ocultar_Lista == true) ? 'style="visibility:hidden; height: 0px;"' : "";
                return crear_grid + json + '<div id="ComboTabla_' + Nombre + '"  class="row" ><div class="col-md-' + LargoCodigo + '"  id="' + Nombre + '" class="dx-textbox dx-texteditor "  ><div class="dx-dropdowneditor-input-wrapper"><input   type="hidden" ><div class="dx-texteditor-container"><input style="text-align: center;" placeholder="' + mensaje_corto + '" accesskey="' + Accesskey + '" autocomplete="off" disabled id="txt_filtro_' + Nombre + '" name="txt_filtro_' + Nombre + '" ng-model="hgi_filtro_' + Nombre + '" class="form-control dx-Next" aria-haspopup="true" aria-autocomplete="list" type="text" spellcheck="false" tabindex="' + index + '" aria-expanded="false" combotabla="" role="combobox"><div data-dx_placeholder="" class="dx-placeholder dx-state-invisible"></div><div  class="dx-texteditor-buttons-container"></div></div></div></div><div   ' + ParametroListaOculta + '  class="col-md-' + LargoTexto + '" id="txt_lista_' + Nombre + '" name="txt_lista_' + Nombre + '" style="margin-left:-8px; margin-right:8px;"></div></div>   <script> $(function () {      $("#txt_filtro_' + Nombre + '").keyup(function () {    txt_hgi_' + Nombre + ' = $("#txt_filtro_' + Nombre + '").val();      }); });   $("#txt_filtro_' + Nombre + '").keydown(function () {  if (event.keyCode == ' + Tecla + ') {   Click_Hgi_' + Nombre + '();   }        });         $("#txt_filtro_' + Nombre + '").dblclick(function () {   Click_Hgi_' + Nombre + '();           }   );       </script>   ' + Modal + FnoLlamaFiltro + BloquearCampo + LimpiarCampo + AsignarValorCampo + DesbloquearCampo + BuscarFiltro + ValidarCampo + CampoRequerido + ActualizaTabIndex + ActualizarMaestro2;
            });

        }

        this.ObtenerFiltro2 = function (data) {
            var Index_Foco, Titulo, Nombre, Icono, Tecla, urlapi, urlapi2, urlapi3, Campo_Codigo, Campo_Descripcion, Campo_Seguridad, ValidarVacio, index, LargoCodigo, LargoTexto, Nombre_Function, Ocultar_Lista, Grupo_Validacion, TextoLibre, Valor, Contenedor, Parametro, Accesskey;

            Index_Foco = data.Index_Foco;
            Titulo = (data.Titulo == undefined || data.Titulo == "") ? data.Nombre : data.Titulo;
            Nombre = data.Nombre;
            Icono = data.Icono;
            Tecla = (data.Tecla == undefined) ? 115 : data.Tecla;
            urlapi = (data.urlapi == undefined) ? "" : data.urlapi;
            urlapi2 = (data.urlapi2 == undefined) ? "" : data.urlapi2;
            urlapi3 = (data.urlapi3 == undefined) ? "" : data.urlapi3;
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
            Campo_es_Filtro = (data.EsFiltro == undefined) ? false : data.EsFiltro;
            Mensaje_Validacion = (Campo_es_Filtro) ? "TODOS" : (data.Mensaje_Validacion == undefined) ? "Debe indicar " + Titulo : data.Mensaje_Validacion;
            TextoLibre = (data.TextoLibre == undefined) ? false : data.TextoLibre;
            Valor_Campo = (data.Valor == undefined) ? "" : data.Valor;
            Nombre_Function = Nombre_Function.replace('();', '');
            Contenedor = (data.Contenedor == undefined) ? "r" : data.Contenedor;
            Parametro = (data.Parametro == undefined) ? "" : data.Parametro;
            Accesskey = (data.Accesskey == undefined) ? "" : data.Accesskey;
            var Datos_hgi_full = {
                Index_Foco: Index_Foco,
                Titulo: Titulo,
                Nombre: Nombre,
                Icono: Icono,
                Tecla: Tecla,
                urlapi: urlapi,
                urlapi2: urlapi2,
                urlapi3: urlapi3,
                Campo_Codigo: Campo_Codigo,
                Campo_Seguridad: Campo_Seguridad,
                Campo_Descripcion: Campo_Descripcion,
                ValidarVacio: ValidarVacio,
                index: index,
                LargoCodigo: LargoCodigo,
                LargoTexto: LargoTexto,
                Nombre_Function: Nombre_Function,
                Ocultar_Lista: Ocultar_Lista,
                Campo_es_Filtro: Campo_es_Filtro,
                Mensaje_Validacion: Mensaje_Validacion,
                TextoLibre: TextoLibre,
                Valor: Valor,
                Parametro: Parametro
            };

            var datos_full = JSON.stringify(Datos_hgi_full);

            var mensaje_corto = (Campo_es_Filtro) ? "*" : (data.Mensaje_Validacion == undefined) ? "Debe indicar " + Titulo : data.Mensaje_Validacion;

            //Se agrega alto de pantalla para que la ventana modal, no pueda ser mas grande que el alto de la pantalla del navegador.
            var alto_pantalla = $(window).height() - 200;


            //Html de vista modal        		
            var Modal = '<div id="modal_Buscar_' + Nombre + '" class="modal fade show" style="display: none; z-index:999999;" ><div class="modal-dialog">    <div class="modal-content"><div id="EncabezadoModal" class="modal-header"><h5 style="margin-bottom: 10px;" class="modal-title text-left" >Seleccionar ' + Titulo + '</h5><button type="button" class="close" ></button><input type="button" id="cerrar' + Nombre + '"   onclick=' + "cerrarModalComboTabla('" + 'modal_Buscar_' + Nombre + "')" + ' style="border-style:none; margin-left:20px; background-color:transparent; color:#f05b41; font-weight: bold;    font-size: 16px !important;" value="X" /></div><div ><div class="col-md-12 "> <div class="panel panel-white" style="padding-bottom: 10px;">    <div class="panel-body">    <div id="grid_' + Nombre + '" name="grid_' + Nombre + '" style="max-height:' + alto_pantalla + 'px"></div></div>    </div></div>   </div></div></div>    </div>';

            //Codigo de selección de la opcion dentro del grid		 Función Obtener dato maestro		
            var codigo_busqueda = " var urlapi_hgi_" + Nombre + ";    var Datos_hgi_full_" + Nombre + "=" + datos_full + ";      urlapi_hgi_" + Nombre + "2='" + urlapi2 + "';   var txt_Error_hgi_" + Nombre + ";      var Datos_hgi_" + Nombre + "=''; Codigo_Temp" + Nombre + " =''; var tecla_enter_hgi_" + Nombre + " =false;  var foco_campo_actual_" + Nombre + "='descripcion';     var txt_hgi_" + Nombre + " ='" + Valor_Campo + "';  var txt_IdSeguridad_" + Nombre + " ='';    function Obtener_hgi_" + Nombre + '(Codigo) {   Obtener_hgi(Codigo, Datos_hgi_' + Nombre + ', txt_hgi_' + Nombre + ', ' + Nombre + ', txt_IdSeguridad_' + Nombre + ', tecla_enter_hgi_' + Nombre + ',Datos_hgi_full_' + Nombre + ',' + Nombre_Function + '); txt_hgi_' + Nombre + '= Datos_hgi_full_' + Nombre + '.Valor;   }';
            //Jquery con webapi        		
            //Petición Rest y creación de modal
            var crear_grid = "";

            var carga_de_grid_desde_inicio = (urlapi != "") ? "  $.ajax({url: '" + sessionStorage.getItem("RutaServicios") + urlapi + "',headers: {'Authorization': 'Bearer  " + sessionStorage.getItem("Token") + "'}, success: function(result){    Actualiza_Maestro_" + Nombre + "(result);  },error: function (resultadoerror) { txt_Error_hgi_" + Nombre + " = resultadoerror.responseText;}})" : "";

            var json = "<script>  " + codigo_busqueda + carga_de_grid_desde_inicio + "     </script>";

            //Funcion que permite abrir modal
            var FnoLlamaFiltro = "<script>    function configurarModal_" + Nombre + "(){  $('#" + Contenedor + " tr').addClass('tr_temp'); $('.tr_temp').removeClass('dx-row');  setTimeout(function(){    $('#grid_" + Nombre + "').dxDataGrid('instance').beginCustomLoading();      $('#grid_" + Nombre + "').dxDataGrid('instance').refresh();	$('#grid_" + Nombre + "   input:eq(1)').focus();     $('#grid_" + Nombre + "  :input:first').attr('id', 'txtFiltroCodigo_" + Nombre + "');    $('#grid_" + Nombre + "  :input:first').attr('tabindex', '1000000');   $('#grid_" + Nombre + "   input:eq(1)').attr('tabindex','1000001');  $('#grid_" + Nombre + "   input:eq(1)').attr('id', 'txtFiltroDescripcion_" + Nombre + "');                   $('#txtFiltroCodigo_" + Nombre + "').attr('title','Para buscar por la descripción presione la tecla enter o la tecla Tab');     $('#txtFiltroCodigo_" + Nombre + "').keydown(function(event){ if(event.keyCode==39){ $('#txtFiltroDescripcion_" + Nombre + "').focus();  } if(event.keyCode==40){  $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: 0}); $('#grid_" + Nombre + " tr:eq(2)').focus();}});       $('#txtFiltroDescripcion_" + Nombre + "').keydown(function(event){   if(event.keyCode==37){  $('#txtFiltroCodigo_" + Nombre + "').focus();  } if(event.keyCode==40){   $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: 0}); $('#grid_" + Nombre + " tr:eq(2)').focus();}});         $('#txtFiltroCodigo_" + Nombre + "').focus(function() { $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1}); foco_campo_actual_" + Nombre + " ='codigo';});   $('#txtFiltroDescripcion_" + Nombre + "').focus(function() { $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1});  foco_campo_actual_" + Nombre + " ='descripcion';});                   }, 1000);}           function Click_Hgi_" + Nombre + "() {   $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1});  try{ validar_lista_llena(Datos_hgi_" + Nombre + ",urlapi_hgi_" + Nombre + "2,Actualiza_Maestro_" + Nombre + ",txt_Error_hgi_" + Nombre + "," + Nombre + ");} catch (err) {}  abrirModalComboTabla('modal_Buscar_" + Nombre + "'); configurarModal_" + Nombre + "();   } </script>";

            //Crea función para bloquear campo
            var BloquearCampo = "<script> function Bloquear_" + Nombre + "() { $('#txt_filtro_" + Nombre + "').prop('disabled', true); $('#txt_lista_" + Nombre + "').dxSelectBox({ disabled:true}); 	$('#Div_" + Nombre + "').removeClass('dx-texteditor-buttons-container'); } </script>";


            //Crea función para Desbloquear campo
            var DesbloquearCampo = "<script> function Desbloquear_" + Nombre + "() { $('#txt_filtro_" + Nombre + "').prop('disabled', false);   $('#txt_lista_" + Nombre + " > div > div > div.dx-texteditor-buttons-container > div').removeClass('dx-state-disabled'); 	$('#txt_lista_" + Nombre + "').dxSelectBox({ disabled:false});	$('#Div_" + Nombre + "').addClass('dx-button-content'); } </script>";

            //Crea función para Limpiar campo
            var LimpiarCampo = "<script> function Limpiar_" + Nombre + "() { txt_hgi_" + Nombre + "='';  $('#txt_filtro_" + Nombre + "').val('');  $('#txt_lista_" + Nombre + "').dxSelectBox({ value:''});    } </script>";

            //Asignar valor		
            var AsignarValorCampo = "<script> function Set_" + Nombre + "(Valor) { Set_hgi_datos(Valor,Datos_hgi_" + Nombre + ",txt_hgi_" + Nombre + ", " + Nombre + ", txt_IdSeguridad_" + Nombre + ", tecla_enter_hgi_" + Nombre + ",Datos_hgi_full_" + Nombre + ");  txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;  }   if(Valor_Campo!=''){Set_" + Nombre + "(Valor_Campo);} </script>";

            //Campo Valido e Invalido				
            var ValidarCampo = "<script> function Campo_Invalido_" + Nombre + " () {	Campo_Invalido(Valor,Datos_hgi_" + Nombre + ",txt_hgi_" + Nombre + ", " + Nombre + ", txt_IdSeguridad_" + Nombre + ", tecla_enter_hgi_" + Nombre + ",Datos_hgi_full_" + Nombre + ");	 }; function Campo_Valido_" + Nombre + " () {  Campo_Valido(Datos_hgi_full_" + Nombre + ",txt_hgi_" + Nombre + "," + Nombre_Function + "); txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;  };  </script>";

            //Busca el valor ingresado en la lista de busqueda
            var TeclaEnter = ' $("#txt_filtro_' + Nombre + '").keydown(function (event) { if (event.key == "Enter") {  envia_foco_al_siguiente_campo_ComboTabla(Datos_hgi_full_' + Nombre + '.index);  } });';

            //var TeclaEnter = "";

            //Función para actualizar los datos de un Combo Tabla en tiempo de ejecución		
            var ActualizarMaestro2 = "<script> $('#txt_lista_" + Nombre + "').dxSelectBox({tabIndex: " + index + ",placeholder:'" + Mensaje_Validacion + "',showClearButton:true,  valueExpr: '" + Campo_Codigo + "',  displayExpr: '" + Campo_Descripcion + "',inputAttr: { id:'txt_Descripcion_" + Nombre + "'},	readOnly:true, buttons: [{name: 'BtnAbrirModal_" + Nombre + "' ,location: 'after',options: { disabled:false, icon: 'search',onClick: function () { try{ validar_lista_llena(Datos_hgi_" + Nombre + ",urlapi_hgi_" + Nombre + "2,Actualiza_Maestro_" + Nombre + ",txt_Error_hgi_" + Nombre + "," + Nombre + ");} catch (err) {}    abrirModalComboTabla('modal_Buscar_" + Nombre + "'); configurarModal_" + Nombre + "(); }}}]	})" + Requerido + ";       $('#grid_" + Nombre + "').dxDataGrid({  keyExpr: '" + Campo_Codigo + "',onContentReady: function (e) {  $('#grid_" + Nombre + "').dxDataGrid('instance').endCustomLoading();  $('#txt_filtro_" + Nombre + "').prop('disabled', false); 	if(foco_campo_actual_" + Nombre + " =='descripcion' ){$('#txtFiltroDescripcion_" + Nombre + "').focus();}else{$('#txtFiltroCodigo_" + Nombre + "').focus();}       $('#txt_lista_" + Nombre + " > div > div > div.dx-texteditor-buttons-container > div').removeClass('dx-state-disabled');   },onRowDblClick:function(e) { Obtener_hgi_" + Nombre + "(e.key.toString());  cerrarModalComboTabla('modal_Buscar_" + Nombre + "'); txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;  },  onFocusedRowChanged: function(e) {    try {    } catch (a) {$('#grid_" + Nombre + "').dxDataGrid('instance').refresh();}      const taskItem = getTaskDataItem(e.row);            const focusedRowKey = e.component.option('focusedRowKey');            $('#taskSubject').html(taskItem.subject);            $('#taskDetails').html(taskItem.description);            $('#taskStatus').html(taskItem.status);            $('#taskProgress').text(taskItem.progress);    Codigo_Temp" + Nombre + "=focusedRowKey;   },   onKeyDown: function(data) { if (data.event.originalEvent.key=='Enter'){  Obtener_hgi_" + Nombre + "(Codigo_Temp" + Nombre + ".toString());  $('#cerrar" + Nombre + "').click();  txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;       }        }, rowAlternationEnabled: true,showRowLines: true,showColumnLines: true,showBorders: true,  paging: {  pageSize: 12     },  pager: {    showInfo: true}, columns: [{caption: 'Código',tabIndex:" + index + ",width:'36%', dataType:'string', dataField: '" + Campo_Codigo + "',calculateFilterExpression: function(value, selectedFilterOperations, target) { $('#grid_" + Nombre + " :input:first').focus(); return this.defaultCalculateFilterExpression.apply(this, arguments);  },cssClass: 'col-md-3',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p   title=\"Seleccionar " + Titulo + "\"  + >' + options.data." + Campo_Codigo + " + '</p>')).appendTo(container);}},{caption: 'Descripción',dataField: '" + Campo_Descripcion + "',cssClass: 'col-md-9',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p taget=_self  data-dismiss=\"modal\" title=\"Seleccionar " + Titulo + "\" onclick=Obtener_hgi_" + Nombre + "(' + options.data." + Campo_Codigo + " + '.toString())>' + options.data." + Campo_Descripcion + " + '</p>')).appendTo(container);} }], focusedRowEnabled: true,  filterRow: {            visible: true,            applyFilter: 'auto'        }}); txt_Error_hgi_" + Nombre + " =''; </script>";

            var ActualizarMaestro = "    function Actualiza_Maestro_" + Nombre + "(data){  Datos_hgi_" + Nombre + "=data;     $('#txt_lista_" + Nombre + "').dxSelectBox({dataSource: data,tabIndex: " + index + ", valueExpr: '" + Campo_Codigo + "',  displayExpr: '" + Campo_Descripcion + "',	searchEnabled: true , onValueChanged: function(e) {     }	})" + Requerido + ";       $('#grid_" + Nombre + "').dxDataGrid({ dataSource: data, keyExpr: '" + Campo_Codigo + "',onContentReady: function (e) { $('#grid_" + Nombre + "').dxDataGrid('instance').endCustomLoading();  $('#txt_filtro_" + Nombre + "').prop('disabled', false);  $('#txt_lista_" + Nombre + " > div > div > div.dx-texteditor-buttons-container > div').removeClass('dx-state-disabled');  },onRowDblClick:function(e) { Obtener_hgi_" + Nombre + "(e.key.toString());  cerrarModalComboTabla('modal_Buscar_" + Nombre + "'); },  onFocusedRowChanged: function(e) {    try {    } catch (a) {$('#grid_" + Nombre + "').dxDataGrid('instance').refresh();}      const taskItem = getTaskDataItem(e.row);            const focusedRowKey = e.component.option('focusedRowKey');            $('#taskSubject').html(taskItem.subject);            $('#taskDetails').html(taskItem.description);            $('#taskStatus').html(taskItem.status);            $('#taskProgress').text(taskItem.progress);    Codigo_Temp" + Nombre + "=focusedRowKey;   },   onKeyDown: function(data) { if (data.event.originalEvent.key=='Enter'){  Obtener_hgi_" + Nombre + "(Codigo_Temp" + Nombre + ".toString());  $('#cerrar" + Nombre + "').click();       }        }, rowAlternationEnabled: true,showRowLines: true,showColumnLines: true,showBorders: true,  paging: {  pageSize: 12     },  pager: {    showInfo: true}, columns: [{caption: 'Código',tabIndex:" + index + ", dataType:'string', dataField: '" + Campo_Codigo + "',calculateFilterExpression: function(value, selectedFilterOperations, target) { $('#grid_" + Nombre + " :input:first').focus(); return this.defaultCalculateFilterExpression.apply(this, arguments);  },cssClass: 'col-md-3',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p   title=\"Seleccionar " + Titulo + "\"  + >' + options.data." + Campo_Codigo + " + '</p>')).appendTo(container);}},{caption: 'Descripción',dataField: '" + Campo_Descripcion + "',cssClass: 'col-md-9',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p taget=_self  data-dismiss=\"modal\" title=\"Seleccionar " + Titulo + "\" onclick=Obtener_hgi_" + Nombre + "(' + options.data." + Campo_Codigo + " + '.toString())>' + options.data." + Campo_Descripcion + " + '</p>')).appendTo(container);} }], focusedRowEnabled: true,  filterRow: {            visible: true,            applyFilter: 'auto'        }}); }";

            //Valida si al perder el foco, esta vacio el codigo y la lista aun tiene datos
            var validar_pierde_foco = "$('#txt_filtro_" + Nombre + "').blur(function () {   if( txt_hgi_" + Nombre + "=='' || txt_hgi_" + Nombre + " ==undefined){  Set_" + Nombre + "('')}}    );";

            var BuscarFiltro = '<script>  ' + ActualizarMaestro + '  ' + TeclaEnter + '  ' + validar_pierde_foco + '          $("#txt_filtro_' + Nombre + '").change(function () {  txt_hgi_' + Nombre + ' = txt_hgi_' + Nombre + ';  if (txt_hgi_' + Nombre + '!=""){   Obtener_hgi_' + Nombre + '(txt_hgi_' + Nombre + '.toString());       }});   </script>';

            //Campo Requerido		
            var CampoRequerido = "<script> function Campo_Requerido_" + Nombre + " (grupo_validacion) {	 $('#txt_lista_" + Nombre + "').dxValidator({validationGroup: grupo_validacion,validationRules: [{type: 'required',message: 'Debe Indicar el " + Titulo + "'}]});	};  </script>";

            //Actualizar tabindex
            var ActualizaTabIndex = "<script> function Actualiza_TabIndex_" + Nombre + " (index) { Datos_hgi_full_" + Nombre + ".index = index;  $('#txt_filtro_" + Nombre + "').attr('tabindex', index);	 $('#txt_Descripcion_" + Nombre + "').attr('tabindex', index);	};  </script>";

            //Impresión de campos
            return $.when().then(function () {
                var ParametroListaOculta = (Ocultar_Lista == true) ? 'style="visibility:hidden; height: 0px;"' : "";
                if (Index_Foco) {
                    return crear_grid + json + '<div id="ComboTabla_' + Nombre + '"  class="row" style="display: flex; flex-wrap: nowrap; margin-bottom: 10px;" ><div style="position: relative" class="col-md-' + LargoCodigo + '"  id="' + Nombre + '" class="dx-textbox dx-texteditor "  ><div style="position: absolute; top: -9px; left: 15px; background-color: white; z-index: 10 !important; padding: 0px 3px 0px 3px;">' + Titulo + '</div><div class="dx-dropdowneditor-input-wrapper"><input   type="hidden" ><div class="dx-texteditor-container" style="width: 99% !important;"><input style="text-align: left; font-size: inherit; height: 26px;" placeholder="" accesskey="' + Accesskey + '" autocomplete="off" disabled id="txt_filtro_' + Nombre + '" name="txt_filtro_' + Nombre + '" ng-model="hgi_filtro_' + Nombre + '" class="form-control dx-Next" aria-haspopup="true" aria-autocomplete="list" type="text" spellcheck="false" tabindex="' + index + '" aria-expanded="false" combotabla="" role="combobox"><div data-dx_placeholder="" class="dx-placeholder dx-state-invisible"></div><div  class="dx-texteditor-buttons-container"></div></div></div></div><div   ' + ParametroListaOculta + '  class="col-md-' + LargoTexto + '" id="txt_lista_' + Nombre + '" name="txt_lista_' + Nombre + '" style="margin-left:-10px; margin-right:10px; padding-left: 0px; padding-right: 0px;"></div></div>   <script> $(function () {      $("#txt_filtro_' + Nombre + '").keyup(function () {    txt_hgi_' + Nombre + ' = $("#txt_filtro_' + Nombre + '").val();      }); }); $("#txt_filtro_' + Nombre + '").keydown(function () {  if (event.keyCode == 13) { ' + Nombre_Function + '();}        });  $("#txt_filtro_' + Nombre + '").keydown(function () {  if (event.keyCode == ' + Tecla + ') {   Click_Hgi_' + Nombre + '();   }        });         $("#txt_filtro_' + Nombre + '").dblclick(function () {   Click_Hgi_' + Nombre + '();           }   );       </script>   ' + Modal + FnoLlamaFiltro + BloquearCampo + LimpiarCampo + AsignarValorCampo + DesbloquearCampo + BuscarFiltro + ValidarCampo + CampoRequerido + ActualizaTabIndex + ActualizarMaestro2;
                } else {
                    return crear_grid + json + '<div id="ComboTabla_' + Nombre + '"  class="row" style="display: flex; flex-wrap: nowrap; margin-bottom: 10px;" ><div style="position: relative" class="col-md-' + LargoCodigo + '"  id="' + Nombre + '" class="dx-textbox dx-texteditor "  ><div style="position: absolute; top: -9px; left: 15px; background-color: white; z-index: 10 !important; padding: 0px 3px 0px 3px;">' + Titulo + '</div><div class="dx-dropdowneditor-input-wrapper"><input   type="hidden" ><div class="dx-texteditor-container" style="width: 99% !important;"><input style="text-align: left; font-size: inherit; height: 26px;" placeholder="" accesskey="' + Accesskey + '" autocomplete="off" disabled id="txt_filtro_' + Nombre + '" name="txt_filtro_' + Nombre + '" ng-model="hgi_filtro_' + Nombre + '" class="form-control dx-Next" aria-haspopup="true" aria-autocomplete="list" type="text" spellcheck="false" tabindex="' + index + '" aria-expanded="false" combotabla="" role="combobox"><div data-dx_placeholder="" class="dx-placeholder dx-state-invisible"></div><div  class="dx-texteditor-buttons-container"></div></div></div></div><div   ' + ParametroListaOculta + '  class="col-md-' + LargoTexto + '" id="txt_lista_' + Nombre + '" name="txt_lista_' + Nombre + '" style="margin-left:-10px; margin-right:10px; padding-left: 0px; padding-right: 0px;"></div></div>   <script> $(function () {      $("#txt_filtro_' + Nombre + '").keyup(function () {    txt_hgi_' + Nombre + ' = $("#txt_filtro_' + Nombre + '").val();      }); }); $("#txt_filtro_' + Nombre + '").keydown(function () {  if (event.keyCode == ' + Tecla + ') {   Click_Hgi_' + Nombre + '();   }        });         $("#txt_filtro_' + Nombre + '").dblclick(function () {   Click_Hgi_' + Nombre + '();           }   );       </script>   ' + Modal + FnoLlamaFiltro + BloquearCampo + LimpiarCampo + AsignarValorCampo + DesbloquearCampo + BuscarFiltro + ValidarCampo + CampoRequerido + ActualizaTabIndex + ActualizarMaestro2;
                }
            });

        }

        this.ObtenerFiltro3 = function (data) {
            var Titulo, Nombre, Icono, Tecla, urlapi, urlapi2, urlapi3, Campo_Codigo, Campo_Descripcion, Campo_Seguridad, ValidarVacio, index, LargoCodigo, LargoTexto, Nombre_Function, Ocultar_Lista, Grupo_Validacion, TextoLibre, Valor, Contenedor, Parametro, Accesskey;


            Titulo = (data.Titulo == undefined || data.Titulo == "") ? data.Nombre : data.Titulo;
            Nombre = data.Nombre;
            Icono = data.Icono;
            Tecla = (data.Tecla == undefined) ? 115 : data.Tecla;
            urlapi = (data.urlapi == undefined) ? "" : data.urlapi;
            urlapi2 = (data.urlapi2 == undefined) ? "" : data.urlapi2;
            urlapi3 = (data.urlapi3 == undefined) ? "" : data.urlapi3;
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
            Campo_es_Filtro = (data.EsFiltro == undefined) ? false : data.EsFiltro;
            Mensaje_Validacion = (Campo_es_Filtro) ? "TODOS" : (data.Mensaje_Validacion == undefined) ? "Debe indicar " + Titulo : data.Mensaje_Validacion;
            TextoLibre = (data.TextoLibre == undefined) ? false : data.TextoLibre;
            Valor_Campo = (data.Valor == undefined) ? "" : data.Valor;
            Nombre_Function = Nombre_Function.replace('();', '');
            Contenedor = (data.Contenedor == undefined) ? "r" : data.Contenedor;
            Parametro = (data.Parametro == undefined) ? "" : data.Parametro;
            Accesskey = (data.Accesskey == undefined) ? "" : data.Accesskey;
            var Datos_hgi_full = {
                Titulo: Titulo,
                Nombre: Nombre,
                Icono: Icono,
                Tecla: Tecla,
                urlapi: urlapi,
                urlapi2: urlapi2,
                urlapi3: urlapi3,
                Campo_Codigo: Campo_Codigo,
                Campo_Seguridad: Campo_Seguridad,
                Campo_Descripcion: Campo_Descripcion,
                ValidarVacio: ValidarVacio,
                index: index,
                LargoCodigo: LargoCodigo,
                LargoTexto: LargoTexto,
                Nombre_Function: Nombre_Function,
                Ocultar_Lista: Ocultar_Lista,
                Campo_es_Filtro: Campo_es_Filtro,
                Mensaje_Validacion: Mensaje_Validacion,
                TextoLibre: TextoLibre,
                Valor: Valor,
                Parametro: Parametro
            };

            var datos_full = JSON.stringify(Datos_hgi_full);

            var mensaje_corto = (Campo_es_Filtro) ? "*" : (data.Mensaje_Validacion == undefined) ? "Debe indicar " + Titulo : data.Mensaje_Validacion;

            //Se agrega alto de pantalla para que la ventana modal, no pueda ser mas grande que el alto de la pantalla del navegador.
            var alto_pantalla = $(window).height() - 200;

            //Html de vista modal        		
            var Modal = '<div id="modal_Buscar_' + Nombre + '" class="modal fade show" style="display: none; z-index:999999;" ><div class="modal-dialog">    <div class="modal-content"><div id="EncabezadoModal" class="modal-header"><h5 style="margin-bottom: 10px;" class="modal-title text-left" >Seleccionar ' + Titulo + '</h5><button type="button" class="close" ></button><input type="button" id="cerrar' + Nombre + '"   onclick=' + "cerrarModalComboTabla('" + 'modal_Buscar_' + Nombre + "')" + ' style="border-style:none; margin-left:20px; background-color:transparent; color:#f05b41; font-weight: bold;    font-size: 16px !important;" value="X" /></div><div ><div class="col-md-12 "> <div class="panel panel-white" style="padding-bottom: 10px;">    <div class="panel-body">    <div id="grid_' + Nombre + '" name="grid_' + Nombre + '" style="max-height:' + alto_pantalla + 'px"></div></div>    </div></div>   </div></div></div>    </div>';

            //Codigo de selección de la opcion dentro del grid		 Función Obtener dato maestro		
            var codigo_busqueda = " var urlapi_hgi_" + Nombre + ";    var Datos_hgi_full_" + Nombre + "=" + datos_full + ";      urlapi_hgi_" + Nombre + "2='" + urlapi2 + "';   var txt_Error_hgi_" + Nombre + ";      var Datos_hgi_" + Nombre + "=''; Codigo_Temp" + Nombre + " =''; var tecla_enter_hgi_" + Nombre + " =false;  var foco_campo_actual_" + Nombre + "='descripcion';     var txt_hgi_" + Nombre + " ='" + Valor_Campo + "';  var txt_IdSeguridad_" + Nombre + " ='';    function Obtener_hgi_" + Nombre + '(Codigo) {   Obtener_hgi_new(Codigo, Datos_hgi_' + Nombre + ', txt_hgi_' + Nombre + ', ' + Nombre + ', txt_IdSeguridad_' + Nombre + ', tecla_enter_hgi_' + Nombre + ',Datos_hgi_full_' + Nombre + ',' + Nombre_Function + '); txt_hgi_' + Nombre + '= Datos_hgi_full_' + Nombre + '.Valor;   }';
            //Jquery con webapi        		
            //Petición Rest y creación de modal
            var crear_grid = "";

            var carga_de_grid_desde_inicio = (urlapi != "") ? "  $.ajax({url: '" + sessionStorage.getItem("RutaServicios") + urlapi + "',headers: {'Authorization': 'Bearer  " + sessionStorage.getItem("Token") + "'}, success: function(result){    Actualiza_Maestro_" + Nombre + "(result);  },error: function (resultadoerror) { txt_Error_hgi_" + Nombre + " = resultadoerror.responseText;}})" : "";

            var json = "<script>  " + codigo_busqueda + carga_de_grid_desde_inicio + "     </script>";

            //Funcion que permite abrir modal
            var FnoLlamaFiltro = "<script>    function configurarModal_" + Nombre + "(){  $('#" + Contenedor + " tr').addClass('tr_temp'); $('.tr_temp').removeClass('dx-row');  setTimeout(function(){    $('#grid_" + Nombre + "').dxDataGrid('instance').beginCustomLoading();      $('#grid_" + Nombre + "').dxDataGrid('instance').refresh();	$('#grid_" + Nombre + "   input:eq(1)').focus();     $('#grid_" + Nombre + "  :input:first').attr('id', 'txtFiltroCodigo_" + Nombre + "');    $('#grid_" + Nombre + "  :input:first').attr('tabindex', '1000000');   $('#grid_" + Nombre + "   input:eq(1)').attr('tabindex','1000001');  $('#grid_" + Nombre + "   input:eq(1)').attr('id', 'txtFiltroDescripcion_" + Nombre + "');                   $('#txtFiltroCodigo_" + Nombre + "').attr('title','Para buscar por la descripción presione la tecla enter o la tecla Tab');     $('#txtFiltroCodigo_" + Nombre + "').keydown(function(event){ if(event.keyCode==39){ $('#txtFiltroDescripcion_" + Nombre + "').focus();  } if(event.keyCode==40){  $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: 0}); $('#grid_" + Nombre + " tr:eq(2)').focus();}});       $('#txtFiltroDescripcion_" + Nombre + "').keydown(function(event){   if(event.keyCode==37){  $('#txtFiltroCodigo_" + Nombre + "').focus();  } if(event.keyCode==40){   $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: 0}); $('#grid_" + Nombre + " tr:eq(2)').focus();}});         $('#txtFiltroCodigo_" + Nombre + "').focus(function() { $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1}); foco_campo_actual_" + Nombre + " ='codigo';});   $('#txtFiltroDescripcion_" + Nombre + "').focus(function() { $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1});  foco_campo_actual_" + Nombre + " ='descripcion';});                   }, 1000);}           function Click_Hgi_" + Nombre + "() {   $('#grid_" + Nombre + "').dxDataGrid({ focusedRowIndex: -1});  try{ validar_lista_llena(Datos_hgi_" + Nombre + ",urlapi_hgi_" + Nombre + "2,Actualiza_Maestro_" + Nombre + ",txt_Error_hgi_" + Nombre + "," + Nombre + ");} catch (err) {}  abrirModalComboTabla('modal_Buscar_" + Nombre + "'); configurarModal_" + Nombre + "();   } </script>";

            //Crea función para bloquear campo
            var BloquearCampo = "<script> function Bloquear_" + Nombre + "() { $('#txt_filtro_" + Nombre + "').prop('disabled', true); $('#txt_lista_" + Nombre + "').dxSelectBox({ disabled:true}); 	$('#Div_" + Nombre + "').removeClass('dx-texteditor-buttons-container'); } </script>";


            //Crea función para Desbloquear campo
            var DesbloquearCampo = "<script> function Desbloquear_" + Nombre + "() { $('#txt_filtro_" + Nombre + "').prop('disabled', false);   $('#txt_lista_" + Nombre + " > div > div > div.dx-texteditor-buttons-container > div').removeClass('dx-state-disabled'); 	$('#txt_lista_" + Nombre + "').dxSelectBox({ disabled:false});	$('#Div_" + Nombre + "').addClass('dx-button-content'); } </script>";

            //Crea función para Limpiar campo
            var LimpiarCampo = "<script> function Limpiar_" + Nombre + "() { txt_hgi_" + Nombre + "='';  $('#txt_filtro_" + Nombre + "').val('');  $('#txt_lista_" + Nombre + "').dxSelectBox({ value:''});    } </script>";

            //Asignar valor		
            var AsignarValorCampo = "<script> function Set_" + Nombre + "(Valor) { Set_hgi_datos(Valor,Datos_hgi_" + Nombre + ",txt_hgi_" + Nombre + ", " + Nombre + ", txt_IdSeguridad_" + Nombre + ", tecla_enter_hgi_" + Nombre + ",Datos_hgi_full_" + Nombre + "," + Nombre_Function + ");  txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;  }   if(Valor_Campo!=''){Set_" + Nombre + "(Valor_Campo);} </script>";

            //Campo Valido e Invalido				
            var ValidarCampo = "<script> function Campo_Invalido_" + Nombre + " () {	Campo_Invalido(Valor,Datos_hgi_" + Nombre + ",txt_hgi_" + Nombre + ", " + Nombre + ", txt_IdSeguridad_" + Nombre + ", tecla_enter_hgi_" + Nombre + ",Datos_hgi_full_" + Nombre + ");	 }; function Campo_Valido_" + Nombre + " () {  Campo_Valido(Datos_hgi_full_" + Nombre + ",txt_hgi_" + Nombre + "," + Nombre_Function + "); txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;  };  </script>";

            //Busca el valor ingresado en la lista de busqueda
            var TeclaEnter = ' $("#txt_filtro_' + Nombre + '").keydown(function (event) { if (event.key == "Enter") {  envia_foco_al_siguiente_campo_ComboTabla(Datos_hgi_full_' + Nombre + '.index);  } });';

            //var TeclaEnter = "";

            //Función para actualizar los datos de un Combo Tabla en tiempo de ejecución		
            var ActualizarMaestro2 = "<script> $('#txt_lista_" + Nombre + "').dxSelectBox({tabIndex: " + index + ",placeholder:'" + Mensaje_Validacion + "',showClearButton:true,  valueExpr: '" + Campo_Codigo + "',  displayExpr: '" + Campo_Descripcion + "',inputAttr: { id:'txt_Descripcion_" + Nombre + "'},	readOnly:true, buttons: [{name: 'BtnAbrirModal_" + Nombre + "' ,location: 'after',options: { disabled:false, icon: 'search',onClick: function () { try{ validar_lista_llena(Datos_hgi_" + Nombre + ",urlapi_hgi_" + Nombre + "2,Actualiza_Maestro_" + Nombre + ",txt_Error_hgi_" + Nombre + "," + Nombre + ");} catch (err) {}    abrirModalComboTabla('modal_Buscar_" + Nombre + "'); configurarModal_" + Nombre + "(); }}}]	})" + Requerido + ";       $('#grid_" + Nombre + "').dxDataGrid({  keyExpr: '" + Campo_Codigo + "',onContentReady: function (e) {  $('#grid_" + Nombre + "').dxDataGrid('instance').endCustomLoading();  $('#txt_filtro_" + Nombre + "').prop('disabled', false); 	if(foco_campo_actual_" + Nombre + " =='descripcion' ){$('#txtFiltroDescripcion_" + Nombre + "').focus();}else{$('#txtFiltroCodigo_" + Nombre + "').focus();}       $('#txt_lista_" + Nombre + " > div > div > div.dx-texteditor-buttons-container > div').removeClass('dx-state-disabled');   },onRowDblClick:function(e) { Obtener_hgi_" + Nombre + "(e.key.toString());  cerrarModalComboTabla('modal_Buscar_" + Nombre + "'); txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;  },  onFocusedRowChanged: function(e) {    try {    } catch (a) {$('#grid_" + Nombre + "').dxDataGrid('instance').refresh();}      const taskItem = getTaskDataItem(e.row);            const focusedRowKey = e.component.option('focusedRowKey');            $('#taskSubject').html(taskItem.subject);            $('#taskDetails').html(taskItem.description);            $('#taskStatus').html(taskItem.status);            $('#taskProgress').text(taskItem.progress);    Codigo_Temp" + Nombre + "=focusedRowKey;   },   onKeyDown: function(data) { if (data.event.originalEvent.key=='Enter'){  Obtener_hgi_" + Nombre + "(Codigo_Temp" + Nombre + ".toString());  $('#cerrar" + Nombre + "').click();  txt_hgi_" + Nombre + "= Datos_hgi_full_" + Nombre + ".Valor;       }        }, rowAlternationEnabled: true,showRowLines: true,showColumnLines: true,showBorders: true,  paging: {  pageSize: 12     },  pager: {    showInfo: true}, columns: [{caption: 'Código',tabIndex:" + index + ",width:'36%', dataType:'string', dataField: '" + Campo_Codigo + "',calculateFilterExpression: function(value, selectedFilterOperations, target) { $('#grid_" + Nombre + " :input:first').focus(); return this.defaultCalculateFilterExpression.apply(this, arguments);  },cssClass: 'col-md-3',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p   title=\"Seleccionar " + Titulo + "\"  + >' + options.data." + Campo_Codigo + " + '</p>')).appendTo(container);}},{caption: 'Descripción',dataField: '" + Campo_Descripcion + "',cssClass: 'col-md-9',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p taget=_self  data-dismiss=\"modal\" title=\"Seleccionar " + Titulo + "\" onclick=Obtener_hgi_" + Nombre + "(' + options.data." + Campo_Codigo + " + '.toString())>' + options.data." + Campo_Descripcion + " + '</p>')).appendTo(container);} }], focusedRowEnabled: true,  filterRow: {            visible: true,            applyFilter: 'auto'        }}); txt_Error_hgi_" + Nombre + " =''; </script>";

            var ActualizarMaestro = "    function Actualiza_Maestro_" + Nombre + "(data){  Datos_hgi_" + Nombre + "=data;     $('#txt_lista_" + Nombre + "').dxSelectBox({dataSource: data,tabIndex: " + index + ", valueExpr: '" + Campo_Codigo + "',  displayExpr: '" + Campo_Descripcion + "',	searchEnabled: true , onValueChanged: function(e) {     }	})" + Requerido + ";       $('#grid_" + Nombre + "').dxDataGrid({ dataSource: data, keyExpr: '" + Campo_Codigo + "',onContentReady: function (e) { $('#grid_" + Nombre + "').dxDataGrid('instance').endCustomLoading();  $('#txt_filtro_" + Nombre + "').prop('disabled', false);  $('#txt_lista_" + Nombre + " > div > div > div.dx-texteditor-buttons-container > div').removeClass('dx-state-disabled');  },onRowDblClick:function(e) { Obtener_hgi_" + Nombre + "(e.key.toString());  cerrarModalComboTabla('modal_Buscar_" + Nombre + "'); },  onFocusedRowChanged: function(e) {    try {    } catch (a) {$('#grid_" + Nombre + "').dxDataGrid('instance').refresh();}      const taskItem = getTaskDataItem(e.row);            const focusedRowKey = e.component.option('focusedRowKey');            $('#taskSubject').html(taskItem.subject);            $('#taskDetails').html(taskItem.description);            $('#taskStatus').html(taskItem.status);            $('#taskProgress').text(taskItem.progress);    Codigo_Temp" + Nombre + "=focusedRowKey;   },   onKeyDown: function(data) { if (data.event.originalEvent.key=='Enter'){  Obtener_hgi_" + Nombre + "(Codigo_Temp" + Nombre + ".toString());  $('#cerrar" + Nombre + "').click();       }        }, rowAlternationEnabled: true,showRowLines: true,showColumnLines: true,showBorders: true,  paging: {  pageSize: 12     },  pager: {    showInfo: true}, columns: [{caption: 'Código',tabIndex:" + index + ", dataType:'string', dataField: '" + Campo_Codigo + "',calculateFilterExpression: function(value, selectedFilterOperations, target) { $('#grid_" + Nombre + " :input:first').focus(); return this.defaultCalculateFilterExpression.apply(this, arguments);  },cssClass: 'col-md-3',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p   title=\"Seleccionar " + Titulo + "\"  + >' + options.data." + Campo_Codigo + " + '</p>')).appendTo(container);}},{caption: 'Descripción',dataField: '" + Campo_Descripcion + "',cssClass: 'col-md-9',cellTemplate: function (container, options) {$('<div style=\"text-align:left\">').append($('<p taget=_self  data-dismiss=\"modal\" title=\"Seleccionar " + Titulo + "\" onclick=Obtener_hgi_" + Nombre + "(' + options.data." + Campo_Codigo + " + '.toString())>' + options.data." + Campo_Descripcion + " + '</p>')).appendTo(container);} }], focusedRowEnabled: true,  filterRow: {            visible: true,            applyFilter: 'auto'        }}); }";

            //Valida si al perder el foco, esta vacio el codigo y la lista aun tiene datos
            var validar_pierde_foco = "$('#txt_filtro_" + Nombre + "').blur(function () {   if( txt_hgi_" + Nombre + "=='' || txt_hgi_" + Nombre + " ==undefined){  Set_" + Nombre + "('')}}    );";

            var BuscarFiltro = '<script>  ' + ActualizarMaestro + '  ' + TeclaEnter + '  ' + validar_pierde_foco + '          $("#txt_filtro_' + Nombre + '").change(function () {  txt_hgi_' + Nombre + ' = txt_hgi_' + Nombre + ';  if (txt_hgi_' + Nombre + '!=""){   Obtener_hgi_' + Nombre + '(txt_hgi_' + Nombre + '.toString());       }});   </script>';

            //Campo Requerido		
            var CampoRequerido = "<script> function Campo_Requerido_" + Nombre + " (grupo_validacion) {	 $('#txt_lista_" + Nombre + "').dxValidator({validationGroup: grupo_validacion,validationRules: [{type: 'required',message: 'Debe Indicar el " + Titulo + "'}]});	};  </script>";

            //Actualizar tabindex
            var ActualizaTabIndex = "<script> function Actualiza_TabIndex_" + Nombre + " (index) { Datos_hgi_full_" + Nombre + ".index = index;  $('#txt_filtro_" + Nombre + "').attr('tabindex', index);	 $('#txt_Descripcion_" + Nombre + "').attr('tabindex', index);	};  </script>";

            //Impresión de campos
            return $.when().then(function () {
                var ParametroListaOculta = (Ocultar_Lista == true) ? 'style="visibility:hidden; height: 0px;"' : "";
                return crear_grid + json + '<div id="ComboTabla_' + Nombre + '"  class="row" ><div class="col-md-' + LargoCodigo + '"  id="' + Nombre + '" class="dx-textbox dx-texteditor "  ><div class="dx-dropdowneditor-input-wrapper"><input   type="hidden" ><div class="dx-texteditor-container"><input style="text-align: center;" placeholder="' + mensaje_corto + '" accesskey="' + Accesskey + '" autocomplete="off" disabled id="txt_filtro_' + Nombre + '" name="txt_filtro_' + Nombre + '" ng-model="hgi_filtro_' + Nombre + '" class="form-control dx-Next" aria-haspopup="true" aria-autocomplete="list" type="text" spellcheck="false" tabindex="' + index + '" aria-expanded="false" combotabla="" role="combobox"><div data-dx_placeholder="" class="dx-placeholder dx-state-invisible"></div><div  class="dx-texteditor-buttons-container"></div></div></div></div><div   ' + ParametroListaOculta + '  class="col-md-' + LargoTexto + '" id="txt_lista_' + Nombre + '" name="txt_lista_' + Nombre + '" style="margin-left:-8px; margin-right:8px;"></div></div>   <script> $(function () {      $("#txt_filtro_' + Nombre + '").keyup(function () {    txt_hgi_' + Nombre + ' = $("#txt_filtro_' + Nombre + '").val();      }); });   $("#txt_filtro_' + Nombre + '").keydown(function () {  if (event.keyCode == ' + Tecla + ') {   Click_Hgi_' + Nombre + '();   }        });         $("#txt_filtro_' + Nombre + '").dblclick(function () {   Click_Hgi_' + Nombre + '();           }   );       </script>   ' + Modal + FnoLlamaFiltro + BloquearCampo + LimpiarCampo + AsignarValorCampo + DesbloquearCampo + BuscarFiltro + ValidarCampo + CampoRequerido + ActualizaTabIndex + ActualizarMaestro2;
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

function Set_hgi_datos(Valor, Datos_hgi, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos, nombre_funcion) {
    datos.Valor = Valor;
    if (datos.Valor !== "") {
        if (Obtener_hgi((Valor == "") ? txt_hgi : Valor, Datos_hgi, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos, nombre_funcion)) {


        } else {

            var ruta_url = sessionStorage.getItem("RutaServicios") + datos.urlapi3 + Valor + "&valida_permiso=false";

            if (datos.urlapi3 != "") {
                $.ajax({
                    url: ruta_url,
                    headers: {
                        'Authorization': "Bearer  " + sessionStorage.getItem("Token")
                    },
                    success: function (result) {

                        if (datos.urlapi3 != "") {

                            var data = [{
                                Codigo: result[datos.Campo_Codigo],
                                Descripcion: result[datos.Campo_Descripcion],
                            }]

                            $('#txt_lista_' + datos.Nombre).dxSelectBox({ dataSource: data });
                            datos.Valor = Valor;
                            Campo_Valido(datos, Valor, nombre_funcion);

                        }
                    },
                    error: function (resultadoerror) {
                        Campo_Invalido(Valor, '', '', '', '', '', datos);
                    }

                });
            }



        }
    } else {
        Campo_Invalido(Valor, Datos_hgi, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos);
    }
}

function validar_lista_llena(Datos_hgi, url, Actualiza_Maestro, txt_Error_hgi, Nombre) {
    //console.log("validar_lista_llena");
    if (Datos_hgi.length == 0) {
        //console.log("Se debe llenar el grid: ", Datos_hgi.length);

        Obtener_datos_grid(url, Datos_hgi, Actualiza_Maestro, txt_Error_hgi, Nombre);
    } else {
        //console.log("El grid esta lleno: ", Datos_hgi_ProveedorDatos_hgi.length);
        $('#grid_' + Nombre.id).dxDataGrid('instance').endCustomLoading();
    }
}

function Obtener_datos_grid(url, objeto_datos, Actualiza_Maestro, txt_Error_hgi, Nombre) {

    $.ajax({
        url: sessionStorage.getItem("RutaServicios") + url,
        headers: {
            'Authorization': "Bearer  " + sessionStorage.getItem("Token")
        }, success: function (result) {

            objeto_datos = result;
            Actualiza_Maestro(result);
            try {
                $('#grid_' + Nombre.id).dxDataGrid('instance').endCustomLoading();
            } catch (e) {

            }
        }, error: function (resultadoerror) {

            txt_Error_hgi = resultadoerror.responseText;
            $('#grid_' + Nombre.id).dxDataGrid('instance').endCustomLoading();
        }
    });

}

function Obtener_hgi(Codigo, Datos_hgi_grid, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos, nombre_funcion) {

    //Se altera el tabindex de todos los filtros de las grid para que 
    //no interfiera con el tabindex de los campos de los formularios
    $("[aria-label='Filter cell']").attr('tabindex', 200);

    //console.log("Obtener_hgi");
    try {
        datos.Valor = Codigo;

        if (Datos_hgi_grid !== "") {
            Datos_hgi = Datos_hgi_grid;
        } else {
            if ($('#txt_lista_' + datos.Nombre).dxSelectBox("instance").option().dataSource != null) {
                Datos_hgi = $('#txt_lista_' + datos.Nombre).dxSelectBox("instance").option().dataSource;
            } else {
                //Campo_Invalido(Codigo, Datos_hgi_grid, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos);
                //return false;
                return ObtenerUnicoRegistro(datos, Codigo, nombre_funcion);
            }
        }

        //Si es asterisco, lo envio a campo invalido para que valide si es campo filtro
        if (Codigo == "*") {
            Campo_Invalido(Codigo, Datos_hgi_grid, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos);
        }

        if (Codigo !== "") {
            fLen = Datos_hgi.length;
            var valor_ubicado = false;
            for (i = 0; i < fLen; i++) {

                if (Datos_hgi[i].Codigo.toString().toUpperCase() == Codigo.toString().toUpperCase()) {
                    Codigo = Datos_hgi[i].Codigo.toString();
                    txt_hgi = Codigo.toString();
                    datos.Valor = Codigo.toString();

                    try {
                        //$('#txt_lista_' + datos.Nombre).dxSelectBox({ value: txt_hgi });
                        var descripcion = datos.Campo_Descripcion;
                        $('#txt_Descripcion_' + datos.Nombre).val(Datos_hgi[i][descripcion]);
                        try {
                            $('#txt_lista_' + datos.Nombre).dxSelectBox({ placeholder: "" });
                        } catch (e) {

                        }
                    } catch (e) {

                    }
                    txt_IdSeguridad = Datos_hgi[i].Campo_Seguridad;
                    valor_ubicado = true;
                    if (tecla_enter_hgi == false) {
                        tecla_enter_hgi = true;

                        envia_foco_al_siguiente_campo_ComboTabla(datos.index);

                    }
                    setTimeout(function () {
                        tecla_enter_hgi = false;
                        valor_ubicado = false;
                    }, 1000);
                    valor_ubicado = true;
                    break;
                }

            }
            if (!valor_ubicado) {

                if (!datos.TextoLibre) {
                    if (Codigo !== "") {
                        return ObtenerUnicoRegistro(datos, Codigo, nombre_funcion);
                    }
                } else {
                    Campo_Invalido(Codigo, Datos_hgi_grid, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos);
                    return false;
                }

            } else {
                $('#txt_filtro_' + datos.Nombre).val(Codigo);
                Campo_Valido(datos, Codigo, nombre_funcion);
                return true;
            }
        }
    } catch (e) {

    }
}

function Obtener_hgi_new(Codigo, Datos_hgi_grid, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos, nombre_funcion) {

    //Se altera el tabindex de todos los filtros de las grid para que 
    //no interfiera con el tabindex de los campos de los formularios
    $("[aria-label='Filter cell']").attr('tabindex', 200);

    //console.log("Obtener_hgi");
    try {
        datos.Valor = Codigo;

        if (Datos_hgi_grid !== "") {
            Datos_hgi = Datos_hgi_grid;
        } else {
            if ($('#txt_lista_' + datos.Nombre).dxSelectBox("instance").option().dataSource != null) {
                Datos_hgi = $('#txt_lista_' + datos.Nombre).dxSelectBox("instance").option().dataSource;
            } else {
                //Campo_Invalido(Codigo, Datos_hgi_grid, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos);
                //return false;
                return ObtenerUnicoRegistro(datos, Codigo, nombre_funcion);
            }
        }

        //Si es asterisco, lo envio a campo invalido para que valide si es campo filtro
        if (Codigo == "*") {
            Campo_Invalido(Codigo, Datos_hgi_grid, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos);
        }

        if (Codigo !== "") {
            fLen = Datos_hgi.length;
            var valor_ubicado = false;
            for (i = 0; i < fLen; i++) {

                if (Datos_hgi[i].Codigo.toString().toUpperCase() == Codigo.toString().toUpperCase()) {
                    Codigo = Datos_hgi[i].Codigo.toString();
                    txt_hgi = Codigo.toString();
                    datos.Valor = Codigo.toString();

                    try {
                        //$('#txt_lista_' + datos.Nombre).dxSelectBox({ value: txt_hgi });
                        var descripcion = datos.Campo_Descripcion;
                        $('#txt_Descripcion_' + datos.Nombre).val(Datos_hgi[i][descripcion]);
                        try {
                            $('#txt_lista_' + datos.Nombre).dxSelectBox({ placeholder: "" });
                        } catch (e) {

                        }
                    } catch (e) {

                    }
                    txt_IdSeguridad = Datos_hgi[i].Campo_Seguridad;
                    valor_ubicado = true;
                    if (tecla_enter_hgi == false) {
                        tecla_enter_hgi = true;

                        envia_foco_al_siguiente_campo_ComboTabla(datos.index);

                    }
                    setTimeout(function () {
                        tecla_enter_hgi = false;
                        valor_ubicado = false;
                    }, 1000);
                    valor_ubicado = true;
                    break;
                }

            }
            if (!valor_ubicado) {

                if (!datos.TextoLibre) {
                    if (Codigo !== "") {
                        return ObtenerUnicoRegistro(datos, Codigo, nombre_funcion);
                    }
                } else {
                    Campo_Invalido(Codigo, Datos_hgi_grid, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos);
                    return false;
                }

            } else {
                $('#txt_filtro_' + datos.Nombre).val(Codigo).trigger("change");
                Campo_Valido(datos, Codigo, nombre_funcion);
                return true;
            }
        }
    } catch (e) {

    }
}

function Campo_Valido(datos, valor, nombre_funcion) {
    //console.log("Campo_Valido");
    try {
        $('#txt_lista_' + datos.Nombre).dxSelectBox({ value: valor.toString() });
        $('#' + datos.Nombre).removeClass('dx-invalid');
        $('#txt_filtro_' + datos.Nombre).attr('placeholder', '');
        $('#txt_filtro_' + datos.Nombre).val(valor);
        $('#txt_Descripcion_' + datos.Nombre).attr("title", $('#txt_Descripcion_' + datos.Nombre).val());
        $('#ComboTabla_' + datos.Nombre).attr("title", $('#txt_Descripcion_' + datos.Nombre).val());
        setTimeout(function () {
            try {
                if (datos.Nombre_Function != "" && datos.Nombre_Function != undefined) {
                    //if (nombre_funcion == 'Cambio') {

                    //} else {
                    nombre_funcion(datos.Parametro, valor);
                    //}
                }
                $('#txt_filtro_' + datos.Nombre).trigger("hgiComboTabla");
            } catch (e) {
                $('#txt_filtro_' + datos.Nombre).trigger("hgiComboTabla");
            }
            $('#txt_Descripcion_' + datos.Nombre).attr("title", $('#txt_Descripcion_' + datos.Nombre).val());
            $('#ComboTabla_' + datos.Nombre).attr("title", $('#txt_Descripcion_' + datos.Nombre).val());

            //$('#txt_filtro_' + datos.Nombre).trigger('change');

        }, 600);
    } catch (e) {
        //$('#txt_filtro_' + datos.Nombre).trigger("hgiComboTabla");
    }
}

function Campo_Invalido(Codigo, Datos_hgi_grid, txt_hgi, nombre_hgi, txt_IdSeguridad, tecla_enter_hgi, datos) {
    //console.log("Campo_Invalido");

    if (!datos.TextoLibre) {
        $('#' + datos.Nombre).addClass('dx-invalid');
        $('#txt_filtro_' + datos.Nombre).attr('placeholder', 'Debe indicar ' + datos.Titulo);
        $('#txt_lista_' + datos.Nombre).dxSelectBox({ placeholder: 'Debe indicar ' + datos.Titulo });
        $('#txt_lista_' + datos.Nombre).dxSelectBox({ value: '' });
        $('#txt_filtro_' + datos.Nombre).val("");
        $('#txt_Descripcion_' + datos.Nombre).attr("title", "");
        setTimeout(function () {
            if (!datos.Campo_es_Filtro) {

                if (Codigo !== "") {
                    $('#txt_filtro_' + datos.Nombre).focus();
                }
            } else {
                txt_hgi = '*';
                $('#txt_filtro_' + datos.Nombre).val("*");
                $('#txt_lista_' + datos.Nombre).dxSelectBox({ placeholder: 'TODOS' });
            }
        }, 200);
    } else {
        //Set_" + Nombre + "(txt_hgi_" + Nombre + ");    
        $('#txt_lista_' + datos.Nombre).dxSelectBox({ placeholder: '' });
        $('#txt_Descripcion_' + datos.Nombre).val(txt_hgi);
    }

};

function ObtenerUnicoRegistro(datos, Valor, nombre_funcion) {
    //console.log("ObtenerUnicoRegistro");
    try {
        var ruta_url = sessionStorage.getItem("RutaServicios") + datos.urlapi3 + Valor + "&valida_permiso=false";

        if (datos.urlapi3 != "") {
            $.ajax({
                url: ruta_url,
                headers: {
                    'Authorization': "Bearer  " + sessionStorage.getItem("Token")
                },
                success: function (result) {

                    if (datos.urlapi3 != "") {

                        var data = [{
                            Codigo: result[datos.Campo_Codigo],
                            Descripcion: result[datos.Campo_Descripcion],
                        }]

                        $('#txt_lista_' + datos.Nombre).dxSelectBox({ dataSource: data });

                        //$('#txt_lista_' + datos.Nombre).dxSelectBox({ value: result[datos.Campo_Codigo] });
                        var valor_campo = result[datos.Campo_Codigo];

                        if (valor_campo == undefined) {
                            valor_campo = Valor;
                        }


                        Campo_Valido(datos, valor_campo, nombre_funcion);
                        //Campo_Valido(datos, datos.Campo_Codigo);

                        return true;
                    }
                },
                error: function (resultadoerror) {
                    Campo_Invalido(Valor, '', '', '', '', '', datos);
                }
            });
        } else {
            Campo_Invalido(Valor, '', '', '', '', '', datos);
        }
    } catch (e) {
        return false;
    }
    return false;
}

function envia_foco_al_siguiente_campo_ComboTabla(index) {

    try {
        index = index + 1;
        var next = $('div[tabindex=' + index + ']');

        try {
            setTimeout(function () {
                try {
                    next[0].focus();
                } catch (e) {
                    try {
                        var next = $('[tabindex=' + index + ']');
                        next[0].focus();

                    } catch (e) {

                    }
                }
            }, 200);
        } catch (e) {



        }



    } catch (e) {

    }

}

function CargarListaLookup(url, Nombre, titulo, codigo, descripcion, index) {

    // Asignar valor title label campo
    //$('#.dx-field-label').attr('title', 'value');
    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    var ver_dato1 = Valores_Defecto.BitTerceroConsultaDato1;
    var dato1 = "StrDato1";

    if (!url) {
        var listaLookup = $('#' + Nombre).dxLookup({
            tabIndex: index,
            closeOnOutsideClick: true,
            //*****************************************************************		
            searchMode: "contains",
            searchExpr: (ver_dato1 && codigo == "StrIdTercero") ? [codigo, descripcion, dato1] : [codigo, descripcion],
            //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccione  " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            onFocusOut: function (e) {

            },
            onOpened: function (e) {

                //e.component.getDataSource().reload();

                var abriendo = true;

                // Obtener el campo de búsqueda dentro del dxLookup
                var searchInput = $(e.component.content().find(".dx-texteditor-input"));

                // Establecer el enfoque en el campo de búsqueda
                searchInput.focus();
                setTimeout(function () { searchInput.focus() }, 200);
                setTimeout(function () { searchInput.focus() }, 400);
                setTimeout(function () { searchInput.focus() }, 600);
                setTimeout(function () { searchInput.focus() }, 800);
                setTimeout(function () { searchInput.focus() }, 1000);

                if (e.component._customClass == undefined) {

                    //console.log("Va a crear evento");
                    $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
                        //console.log("e.component._customClass: ", e.component._customClass);
                        if (event.char == undefined) {
                            event.char = false;
                        } else {
                            event.char = abriendo;
                        }

                        if (e.component._customClass != undefined) {

                            if (!event.char) {

                                if (event.key == "Enter") {
                                    var indexTransaccion = $('#' + Nombre).dxLookup("instance").option().tabIndex;
                                    $('#' + Nombre).dxLookup("instance").close();
                                    event.char = false;
                                }
                            }
                        } else {
                            e.component._customClass = "";

                        }
                    });

                } else {
                    e.component._customClass = undefined;
                }
            },
            onClosed: function (e) {
                // Obtener valor seleccionado en la lista
                let itemSeleccionado = e.component._options._optionManager._options.value;

                // Validar si seleccionaron un item de la lista
                if (itemSeleccionado) {
                    // Enfocar el siguiente campo
                    envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

                    return;
                }

                // Enfocar campo actual
                envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex - 1);
            },
            fieldTemplate: function (datos) {
                try {
                    return datos[descripcion]; //datos[codigo] + ' - ' +
                } catch (e) { }
            },
            dropDownOptions: {
                title: titulo,
                hideOnOutsideClick: true,
                minWidth: 400,
                maxWidth: 600,

            },
            itemTemplate: function (datos) {
                //try {
                //    return datos[codigo] + ' - ' + datos[descripcion];
                //} catch (e) { }
                if (ver_dato1 && codigo == "StrIdTercero") {
                    try {
                        if (datos[dato1] == null || datos[dato1] == "") {
                            return datos[codigo] + ' - ' + datos[descripcion];
                        } else {
                            return datos[codigo] + ' - ' + datos[descripcion] + ' - ' + datos[dato1];
                        }
                    } catch (e) { }
                } else {
                    try {
                        return datos[codigo] + ' - ' + datos[descripcion];
                    } catch (e) { }
                }
            },
        });
    } else {
        // 'IntIdentificacion';
        //'StrNombre';

        var listaLookup = $('#' + Nombre).dxLookup({
            tabIndex: index,
            //*****************************************************************
            dataSource: DevExpress.data.AspNet.createStore({
                //key: 'IdSeguridad',
                key: codigo,
                loadUrl: sessionStorage.getItem("RutaServicios") + url,
                loadParams: (ver_dato1 && codigo == "StrIdTercero") ? { select: "[ '" + codigo + "','" + descripcion + "','" + dato1 + "']" } : { select: "[ '" + codigo + "','" + descripcion + "']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":' + "'" + descripcion + "'" + ',"desc":false}]'
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            onFocusOut: function (e) {

            },
            onOpened: function (e) {

                //e.component.getDataSource().reload();

                var abriendo = true;

                // Obtener el campo de búsqueda dentro del dxLookup
                var searchInput = $(e.component.content().find(".dx-texteditor-input"));

                // Establecer el enfoque en el campo de búsqueda
                searchInput.focus();
                setTimeout(function () { searchInput.focus() }, 200);
                setTimeout(function () { searchInput.focus() }, 400);
                setTimeout(function () { searchInput.focus() }, 600);
                setTimeout(function () { searchInput.focus() }, 800);
                setTimeout(function () { searchInput.focus() }, 1000);

                if (e.component._customClass == undefined) {
                    //console.log("Va a crear evento");
                    $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
                        //console.log("e.component._customClass: ", e.component._customClass);
                        if (event.char == undefined) {
                            event.char = false;
                        } else {
                            event.char = abriendo;
                        }

                        if (e.component._customClass != undefined) {

                            if (!event.char) {

                                if (event.key == "Enter") {
                                    var indexTransaccion = $('#' + Nombre).dxLookup("instance").option().tabIndex;
                                    $('#' + Nombre).dxLookup("instance").close();
                                    event.char = false;
                                }
                            }
                        } else {
                            e.component._customClass = "";

                        }
                    });

                } else {
                    e.component._customClass = undefined;
                }

            },
            //inputAttr: {
            //    style: "text-align:right;",
            //},
            // Add propiedad ID/class solo si la validación dell focus en Config no funcionó
            closeOnOutsideClick: true,
            //*****************************************************************		
            searchMode: "contains",
            searchExpr: (ver_dato1 && codigo == "StrIdTercero") ? [codigo, descripcion, dato1] : [codigo, descripcion],
            //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccione  " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            onClosed: function (e) {
                // Obtener valor seleccionado en la lista
                let itemSeleccionado = e.component._options._optionManager._options.value;

                // Validar si seleccionaron un item de la lista
                if (itemSeleccionado) {
                    // Enfocar el siguiente campo
                    envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

                    return;
                }

                // Enfocar campo actual
                envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex - 1);
            },
            fieldTemplate: function (datos) {
                try {
                    return datos[descripcion]; //datos[codigo] + ' - ' +
                } catch (e) { }
            },
            dropDownOptions: {
                title: titulo,
                hideOnOutsideClick: true,
                minWidth: 400,
                maxWidth: 600,

            },
            itemTemplate: function (datos) {
                //try {
                //    return datos[codigo] + ' - ' + datos[descripcion];
                //} catch (e) { }
                if (ver_dato1 && codigo == "StrIdTercero") {
                    try {
                        if (datos[dato1] == null || datos[dato1] == "") {
                            return datos[codigo] + ' - ' + datos[descripcion];
                        } else {
                            return datos[codigo] + ' - ' + datos[descripcion] + ' - ' + datos[dato1];
                        }
                    } catch (e) { }
                } else {
                    try {
                        return datos[codigo] + ' - ' + datos[descripcion];
                    } catch (e) { }
                }
            },
        });
    }

    // Retornar instancia lista
    return listaLookup;
}

function CargarListaLookupC(url, Nombre, titulo, codigo, descripcion, index) {

    // Asignar valor title label campo
    //$('#.dx-field-label').attr('title', 'value');
    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    var ver_dato1 = Valores_Defecto.BitTerceroConsultaDato1;
    var dato1 = "StrDato1";

    if (!url) {
        var listaLookup = $('#' + Nombre).dxLookup({
            tabIndex: index,
            closeOnOutsideClick: true,
            //*****************************************************************		
            searchMode: "contains",
            searchExpr: (ver_dato1 && codigo == "StrIdTercero") ? [codigo, descripcion, dato1] : [codigo, descripcion],
            //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccione  " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            onOpened: function (e) {

                //e.component.getDataSource().reload();

                var abriendo = true;

                // Obtener el campo de búsqueda dentro del dxLookup
                var searchInput = $(e.component.content().find(".dx-texteditor-input"));

                // Establecer el enfoque en el campo de búsqueda
                searchInput.focus();
                setTimeout(function () { searchInput.focus() }, 200);
                setTimeout(function () { searchInput.focus() }, 400);
                setTimeout(function () { searchInput.focus() }, 600);
                setTimeout(function () { searchInput.focus() }, 800);
                setTimeout(function () { searchInput.focus() }, 1000);

                if (e.component._customClass == undefined) {
                    //console.log("Va a crear evento");
                    $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
                        //console.log("e.component._customClass: ", e.component._customClass);
                        if (event.char == undefined) {
                            event.char = false;
                        } else {
                            event.char = abriendo;
                        }

                        if (e.component._customClass != undefined) {

                            if (!event.char) {

                                if (event.key == "Enter") {
                                    var indexTransaccion = $('#' + Nombre).dxLookup("instance").option().tabIndex;
                                    $('#' + Nombre).dxLookup("instance").close();
                                    event.char = false;
                                }
                            }
                        } else {
                            e.component._customClass = "";

                        }
                    });

                } else {
                    e.component._customClass = undefined;
                }

            },
            onClosed: function (e) {

                // Obtener valor seleccionado en la lista
                let itemSeleccionado = e.component._options._optionManager._options.value;

                // Validar si seleccionaron un item de la lista
                if (itemSeleccionado) {
                    // Enfocar el siguiente campo
                    envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

                    return;
                }

                // Enfocar campo actual
                envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex - 1);
            },
            fieldTemplate: function (datos) {
                try {
                    return datos[descripcion]; //datos[codigo] + ' - ' +
                } catch (e) { }
            },
            dropDownOptions: {
                title: titulo,
                hideOnOutsideClick: true,
                minWidth: 400,
                maxWidth: 600,
            },
            itemTemplate: function (datos) {
                //try {
                //    return datos[codigo] + ' - ' + datos[descripcion];
                //} catch (e) { }

                if (ver_dato1 && codigo == "StrIdTercero") {
                    try {
                        if (datos[dato1] == null || datos[dato1] == "") {
                            return datos[codigo] + ' - ' + datos[descripcion];
                        } else {
                            return datos[codigo] + ' - ' + datos[descripcion] + ' - ' + datos[dato1];
                        }
                    } catch (e) { }
                } else {
                    try {
                        return datos[codigo] + ' - ' + datos[descripcion];
                    } catch (e) { }
                }
            },
        });
    } else {
        // 'IntIdentificacion';
        //'StrNombre';

        var listaLookup = $('#' + Nombre).dxLookup({
            tabIndex: index,
            //*****************************************************************
            dataSource: DevExpress.data.AspNet.createStore({
                //key: 'IdSeguridad',
                key: codigo,
                loadUrl: sessionStorage.getItem("RutaServicios") + url,
                loadParams: (ver_dato1 && codigo == "StrIdTercero") ? { select: "[ '" + codigo + "','" + descripcion + "','" + dato1 + "']" } : { select: "[ '" + codigo + "','" + descripcion + "']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":' + "'" + codigo + "'" + ',"desc":false}]'
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            onOpened: function (e) {

                //e.component.getDataSource().reload();

                var abriendo = true;

                // Obtener el campo de búsqueda dentro del dxLookup
                var searchInput = $(e.component.content().find(".dx-texteditor-input"));

                // Establecer el enfoque en el campo de búsqueda
                searchInput.focus();
                setTimeout(function () { searchInput.focus() }, 200);
                setTimeout(function () { searchInput.focus() }, 400);
                setTimeout(function () { searchInput.focus() }, 600);
                setTimeout(function () { searchInput.focus() }, 800);
                setTimeout(function () { searchInput.focus() }, 1000);

                if (e.component._customClass == undefined) {
                    //console.log("Va a crear evento");
                    $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
                        //console.log("e.component._customClass: ", e.component._customClass);
                        if (event.char == undefined) {
                            event.char = false;
                        } else {
                            event.char = abriendo;
                        }

                        if (e.component._customClass != undefined) {

                            if (!event.char) {

                                if (event.key == "Enter") {
                                    var indexTransaccion = $('#' + Nombre).dxLookup("instance").option().tabIndex;
                                    $('#' + Nombre).dxLookup("instance").close();
                                    event.char = false;
                                }
                            }
                        } else {
                            e.component._customClass = "";

                        }
                    });

                } else {
                    e.component._customClass = undefined;
                }

            },
            //inputAttr: {
            //    style: "text-align:right;",
            //},
            // Add propiedad ID/class solo si la validación dell focus en Config no funcionó
            closeOnOutsideClick: true,
            //*****************************************************************		
            searchMode: "contains",
            searchExpr: (ver_dato1 && codigo == "StrIdTercero") ? [codigo, descripcion, dato1] : [codigo, descripcion],
            //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccione  " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            onClosed: function (e) {
                //var dataSource = e.component.getDataSource();
                //if (dataSource) {
                //    dataSource.pageIndex(0);
                //    dataSource.load();
                //}

                // Obtener valor seleccionado en la lista
                let itemSeleccionado = e.component._options._optionManager._options.value;

                // Validar si seleccionaron un item de la lista
                if (itemSeleccionado) {
                    // Enfocar el siguiente campo
                    envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

                    return;
                }

                // Enfocar campo actual
                envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex - 1);
            },
            fieldTemplate: function (datos) {
                try {
                    return datos[descripcion]; //datos[codigo] + ' - ' +
                } catch (e) { }
            },

            dropDownOptions: {
                title: titulo,
                hideOnOutsideClick: true,
                minWidth: 400,
                maxWidth: 600,
            },
            itemTemplate: function (datos) {
                //try {
                //    return datos[codigo] + ' - ' + datos[descripcion];
                //} catch (e) { }

                if (ver_dato1 && codigo == "StrIdTercero") {
                    try {
                        if (datos[dato1] == null || datos[dato1] == "") {
                            return datos[codigo] + ' - ' + datos[descripcion];
                        } else {
                            return datos[codigo] + ' - ' + datos[descripcion] + ' - ' + datos[dato1];
                        }
                    } catch (e) { }
                } else {
                    try {
                        return datos[codigo] + ' - ' + datos[descripcion];
                    } catch (e) { }
                }
            },
        });
    }

    // Retornar instancia lista
    return listaLookup;
}

function CargarListaLookupCD(url, Nombre, titulo, codigo, descripcion, index) {

    // Asignar valor title label campo
    //$('#.dx-field-label').attr('title', 'value');
    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    var ver_dato1 = Valores_Defecto.BitTerceroConsultaDato1;
    var dato1 = "StrDato1";

    if (!url) {
        var listaLookup = $('#' + Nombre).dxLookup({
            tabIndex: index,
            closeOnOutsideClick: true,
            //*****************************************************************		
            searchMode: "contains",
            searchExpr: (ver_dato1 && codigo == "StrIdTercero") ? [codigo, descripcion, dato1] : [codigo, descripcion],
            //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccione  " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            onFocusOut: function (e) {

            },
            onOpened: function (e) {

                //e.component.getDataSource().reload();

                var abriendo = true;

                // Obtener el campo de búsqueda dentro del dxLookup
                var searchInput = $(e.component.content().find(".dx-texteditor-input"));

                // Establecer el enfoque en el campo de búsqueda
                searchInput.focus();
                setTimeout(function () { searchInput.focus() }, 200);
                setTimeout(function () { searchInput.focus() }, 400);
                setTimeout(function () { searchInput.focus() }, 600);
                setTimeout(function () { searchInput.focus() }, 800);
                setTimeout(function () { searchInput.focus() }, 1000);

                if (e.component._customClass == undefined) {

                    //console.log("Va a crear evento");
                    $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
                        //console.log("e.component._customClass: ", e.component._customClass);
                        if (event.char == undefined) {
                            event.char = false;
                        } else {
                            event.char = abriendo;
                        }

                        if (e.component._customClass != undefined) {

                            if (!event.char) {

                                if (event.key == "Enter") {
                                    var indexTransaccion = $('#' + Nombre).dxLookup("instance").option().tabIndex;
                                    $('#' + Nombre).dxLookup("instance").close();
                                    event.char = false;
                                }
                            }
                        } else {
                            e.component._customClass = "";

                        }
                    });

                } else {
                    e.component._customClass = undefined;
                }
            },
            onClosed: function (e) {
                // Obtener valor seleccionado en la lista
                let itemSeleccionado = e.component._options._optionManager._options.value;

                // Validar si seleccionaron un item de la lista
                if (itemSeleccionado) {
                    // Enfocar el siguiente campo
                    envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

                    return;
                }

                // Enfocar campo actual
                envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex - 1);
            },
            fieldTemplate: function (datos) {
                if (!datos || datos.shouldSkipCallback) {
                    return '';
                }

                try {
                    return datos[codigo] + ' - ' + datos[descripcion];
                } catch (e) { }
            },
            dropDownOptions: {
                title: titulo,
                hideOnOutsideClick: true,
                minWidth: 400,
                maxWidth: 600,

            },
            itemTemplate: function (datos) {
                //try {
                //    return datos[codigo] + ' - ' + datos[descripcion];
                //} catch (e) { }
                if (ver_dato1 && codigo == "StrIdTercero") {
                    try {
                        if (datos[dato1] == null || datos[dato1] == "") {
                            return datos[codigo] + ' - ' + datos[descripcion];
                        } else {
                            return datos[codigo] + ' - ' + datos[descripcion] + ' - ' + datos[dato1];
                        }
                    } catch (e) { }
                } else {
                    try {
                        return datos[codigo] + ' - ' + datos[descripcion];
                    } catch (e) { }
                }
            },
        });
    } else {
        // 'IntIdentificacion';
        //'StrNombre';

        var listaLookup = $('#' + Nombre).dxLookup({
            tabIndex: index,
            //*****************************************************************
            dataSource: DevExpress.data.AspNet.createStore({
                //key: 'IdSeguridad',
                key: codigo,
                loadUrl: sessionStorage.getItem("RutaServicios") + url,
                loadParams: (ver_dato1 && codigo == "StrIdTercero") ? { select: "[ '" + codigo + "','" + descripcion + "','" + dato1 + "']" } : { select: "[ '" + codigo + "','" + descripcion + "']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":' + "'" + descripcion + "'" + ',"desc":false}]'
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            onFocusOut: function (e) {

            },
            onOpened: function (e) {

                //e.component.getDataSource().reload();

                var abriendo = true;

                // Obtener el campo de búsqueda dentro del dxLookup
                var searchInput = $(e.component.content().find(".dx-texteditor-input"));

                // Establecer el enfoque en el campo de búsqueda
                searchInput.focus();
                setTimeout(function () { searchInput.focus() }, 200);
                setTimeout(function () { searchInput.focus() }, 400);
                setTimeout(function () { searchInput.focus() }, 600);
                setTimeout(function () { searchInput.focus() }, 800);
                setTimeout(function () { searchInput.focus() }, 1000);

                if (e.component._customClass == undefined) {
                    //console.log("Va a crear evento");
                    $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
                        //console.log("e.component._customClass: ", e.component._customClass);
                        if (event.char == undefined) {
                            event.char = false;
                        } else {
                            event.char = abriendo;
                        }

                        if (e.component._customClass != undefined) {

                            if (!event.char) {

                                if (event.key == "Enter") {
                                    var indexTransaccion = $('#' + Nombre).dxLookup("instance").option().tabIndex;
                                    $('#' + Nombre).dxLookup("instance").close();
                                    event.char = false;
                                }
                            }
                        } else {
                            e.component._customClass = "";

                        }
                    });

                } else {
                    e.component._customClass = undefined;
                }

            },
            //inputAttr: {
            //    style: "text-align:right;",
            //},
            // Add propiedad ID/class solo si la validación dell focus en Config no funcionó
            closeOnOutsideClick: true,
            //*****************************************************************		
            searchMode: "contains",
            searchExpr: (ver_dato1 && codigo == "StrIdTercero") ? [codigo, descripcion, dato1] : [codigo, descripcion],
            //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccione  " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            onClosed: function (e) {
                // Obtener valor seleccionado en la lista
                let itemSeleccionado = e.component._options._optionManager._options.value;

                // Validar si seleccionaron un item de la lista
                if (itemSeleccionado) {
                    // Enfocar el siguiente campo
                    envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

                    return;
                }

                // Enfocar campo actual
                envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex - 1);
            },
            fieldTemplate: function (datos) {
                if (!datos || datos.shouldSkipCallback) {
                    return '';
                }

                try {
                    return datos[codigo] + ' - ' + datos[descripcion];
                } catch (e) { }
            },
            dropDownOptions: {
                title: titulo,
                hideOnOutsideClick: true,
                minWidth: 400,
                maxWidth: 600,

            },
            itemTemplate: function (datos) {
                //try {
                //    return datos[codigo] + ' - ' + datos[descripcion];
                //} catch (e) { }
                if (ver_dato1 && codigo == "StrIdTercero") {
                    try {
                        if (datos[dato1] == null || datos[dato1] == "") {
                            return datos[codigo] + ' - ' + datos[descripcion];
                        } else {
                            return datos[codigo] + ' - ' + datos[descripcion] + ' - ' + datos[dato1];
                        }
                    } catch (e) { }
                } else {
                    try {
                        return datos[codigo] + ' - ' + datos[descripcion];
                    } catch (e) { }
                }
            },
        });
    }

    // Retornar instancia lista
    return listaLookup;
}