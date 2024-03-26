
//DevExpress.localization.locale(navigator.language);

var TiposEvento = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTiposEventoGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_TiposEvento = "2710702";

TiposEvento_Storage = [];
AlmacenTiposEvento = new DevExpress.data.ArrayStore({
    key: "StrIdTipo",
    data: TiposEvento_Storage
});

app.controller('ConsultaTiposEventoController', function ConsultaTiposEventoController($scope, $rootScope, $location, SrvTiposEvento) {

    Maestro_TiposEvento_Obtener();

    function Maestro_TiposEvento_Obtener() {

        $("#gridTiposEvento").dxDataGrid({});
        TiposEvento_Storage = [];
        AlmacenTiposEvento= new DevExpress.data.ArrayStore({
            key: "StrIdTipo",
            data: TiposEvento_Storage,
            onPush: function (changes) {
                $("#gridTiposEvento").dxDataGrid("instance").refresh();
            },
        });
        SrvTiposEvento.Obtener().then(function (response) {
            $rootScope.consultarTiposEvento(response);
        });
    }

    $scope.CodigoTiposEvento;
    //Consultar TiposEvento
    $rootScope.consultarTiposEvento = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        TiposEvento = data;
        $rootScope.cargarTiposEvento(TiposEvento);
        $("#gridTiposEvento").dxDataGrid({
            dataSource: {
                store: AlmacenTiposEvento,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "TiposEvento",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdTipo"],
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 20
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [15, 20, 25],
                showInfo: true
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de columnas"
            },
            onContentReady: function (e) { },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_TiposEvento_Obtener();
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: Agregar,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            TiposEventoIrAGestion();
				            $rootScope.nuevaTiposEvento();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTiposEventoGlobal = e.row.key;
                } catch (e) {
                    $("#gridTiposEvento").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 51,
			        showInColumnChooser: false,
					allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div>")
						    .append(
							    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            TiposEventoIrAGestion();
							            $rootScope.editarTiposEvento(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdTipo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTiposEvento, options.data.StrIdTipo);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
caption:'StrIdTipo',
dataField:'StrIdTipo'
},
{
caption:'StrDescripcion',
dataField:'StrDescripcion'
},
{
caption:'IntTipo',
dataField:'IntTipo'
},
{
caption:'IntControl',
dataField:'IntControl'
},
{
caption:'IntValor',
dataField:'IntValor'
},
{
caption:'IntEstado',
dataField:'IntEstado'
},
{
caption:'IntVisibilidad',
dataField:'IntVisibilidad'
},

            ]
        });
    }

    //Eliminar TiposEvento
    $rootScope.EliminarTiposEvento = function (TiposEvento) {
        SrvTiposEvento.Eliminar(TiposEvento).then(function (data) {
            AlmacenTiposEvento.push([{
                type: "remove",
                key: TiposEvento
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarTiposEvento").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_TiposEvento_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTiposEvento = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TiposEvento_Storage = d;
                AlmacenTiposEvento.push([{ type: "insert", data: TiposEvento_Storage }]);
            });
        }
        //$("#gridTiposEvento").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la TiposEvento
app.controller('GestionTiposEventoController', function GestionTiposEventoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTiposEvento) {

    var Datos_TiposEvento_StrIdTipo,
Datos_TiposEvento_StrDescripcion,
Datos_TiposEvento_IntTipo,
Datos_TiposEvento_IntControl,
Datos_TiposEvento_IntValor,
Datos_TiposEvento_IntEstado,
Datos_TiposEvento_IntVisibilidad,


		Proceso = "Nuevo";

    var ValidarGestionTiposEvento = "ValidarGestionTiposEvento";
    $("#validacion_TiposEvento").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTiposEvento
	});

    // Código
	$('#txtTiposEvento_StrIdTipo').dxTextBox({
tabIndex: codpermiso_TiposEvento + '0',
accessKey:'TiposEvento_StrIdTipo',
onValueChanged: function (data){
// Obtener valor campo
Datos_TiposEvento_StrIdTipo = data.value;

// Validar campo vacío
if (Datos_TiposEvento_StrIdTipo == '' || Datos_TiposEvento_StrIdTipo == null){
$('#txtTiposEvento_StrIdTipo').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdTipo requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenTiposEvento, 'StrIdTipo', data.component._changedValue, 'TiposEvento');
}
}
}).dxValidator({validationGroup: ValidarGestionTiposEvento,
validationRules: [
{
type: 'required',
message: 'StrIdTipo requerido(a)'
},
]
});

$('#txtTiposEvento_StrDescripcion').dxTextBox({
tabIndex: codpermiso_TiposEvento + '1',
accessKey:'TiposEvento_StrDescripcion',
onValueChanged: function (data){
// Obtener valor campo
Datos_TiposEvento_StrDescripcion = data.value;

// Validar campo vacío
if (Datos_TiposEvento_StrDescripcion == '' || Datos_TiposEvento_StrDescripcion == null){
$('#txtTiposEvento_StrDescripcion').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrDescripcion requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenTiposEvento, 'StrDescripcion', data.component._changedValue, 'TiposEvento');
}
}
}).dxValidator({validationGroup: ValidarGestionTiposEvento,
validationRules: [
{
type: 'required',
message: 'StrDescripcion requerido(a)'
},
]
});

$('#txtTiposEvento_IntTipo').dxTextBox({
tabIndex: codpermiso_TiposEvento + '2',
accessKey:'TiposEvento_IntTipo',
onValueChanged: function (data){
// Obtener valor campo
Datos_TiposEvento_IntTipo = data.value;

// Validar campo vacío
if (Datos_TiposEvento_IntTipo == '' || Datos_TiposEvento_IntTipo == null){
$('#txtTiposEvento_IntTipo').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntTipo requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenTiposEvento, 'IntTipo', data.component._changedValue, 'TiposEvento');
}
}
}).dxValidator({validationGroup: ValidarGestionTiposEvento,
validationRules: [
{
type: 'required',
message: 'IntTipo requerido(a)'
},
]
});

$('#txtTiposEvento_IntControl').dxTextBox({
tabIndex: codpermiso_TiposEvento + '3',
accessKey:'TiposEvento_IntControl',
onValueChanged: function (data){
// Obtener valor campo
Datos_TiposEvento_IntControl = data.value;

// Validar campo vacío
if (Datos_TiposEvento_IntControl == '' || Datos_TiposEvento_IntControl == null){
$('#txtTiposEvento_IntControl').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntControl requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenTiposEvento, 'IntControl', data.component._changedValue, 'TiposEvento');
}
}
}).dxValidator({validationGroup: ValidarGestionTiposEvento,
validationRules: [
{
type: 'required',
message: 'IntControl requerido(a)'
},
]
});

$('#txtTiposEvento_IntValor').dxTextBox({
tabIndex: codpermiso_TiposEvento + '4',
accessKey:'TiposEvento_IntValor',
onValueChanged: function (data){
// Obtener valor campo
Datos_TiposEvento_IntValor = data.value;

// Validar campo vacío
if (Datos_TiposEvento_IntValor == '' || Datos_TiposEvento_IntValor == null){
$('#txtTiposEvento_IntValor').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntValor requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenTiposEvento, 'IntValor', data.component._changedValue, 'TiposEvento');
}
}
}).dxValidator({validationGroup: ValidarGestionTiposEvento,
validationRules: [
{
type: 'required',
message: 'IntValor requerido(a)'
},
]
});

$('#txtTiposEvento_IntEstado').dxTextBox({
tabIndex: codpermiso_TiposEvento + '5',
accessKey:'TiposEvento_IntEstado',
onValueChanged: function (data){
// Obtener valor campo
Datos_TiposEvento_IntEstado = data.value;

// Validar campo vacío
if (Datos_TiposEvento_IntEstado == '' || Datos_TiposEvento_IntEstado == null){
$('#txtTiposEvento_IntEstado').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntEstado requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenTiposEvento, 'IntEstado', data.component._changedValue, 'TiposEvento');
}
}
}).dxValidator({validationGroup: ValidarGestionTiposEvento,
validationRules: [
{
type: 'required',
message: 'IntEstado requerido(a)'
},
]
});

$('#txtTiposEvento_IntVisibilidad').dxTextBox({
tabIndex: codpermiso_TiposEvento + '6',
accessKey:'TiposEvento_IntVisibilidad',
onValueChanged: function (data){
// Obtener valor campo
Datos_TiposEvento_IntVisibilidad = data.value;

// Validar campo vacío
if (Datos_TiposEvento_IntVisibilidad == '' || Datos_TiposEvento_IntVisibilidad == null){
$('#txtTiposEvento_IntVisibilidad').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntVisibilidad requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenTiposEvento, 'IntVisibilidad', data.component._changedValue, 'TiposEvento');
}
}
}).dxValidator({validationGroup: ValidarGestionTiposEvento,
validationRules: [
{
type: 'required',
message: 'IntVisibilidad requerido(a)'
},
]
});



    // Botón Guardar
    $("#BtnGuardarTiposEvento").dxButton({
        tabIndex: codpermiso_TiposEvento+'7',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTiposEvento,
        onClick: function (e) {
			// Validar campo vacío
if (Datos_TiposEvento_StrIdTipo == '' || Datos_TiposEvento_StrIdTipo == null){
$('#txtTiposEvento_StrIdTipo').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdTipo requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_TiposEvento_StrDescripcion == '' || Datos_TiposEvento_StrDescripcion == null){
$('#txtTiposEvento_StrDescripcion').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrDescripcion requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_TiposEvento_IntTipo == '' || Datos_TiposEvento_IntTipo == null){
$('#txtTiposEvento_IntTipo').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntTipo requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_TiposEvento_IntControl == '' || Datos_TiposEvento_IntControl == null){
$('#txtTiposEvento_IntControl').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntControl requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_TiposEvento_IntValor == '' || Datos_TiposEvento_IntValor == null){
$('#txtTiposEvento_IntValor').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntValor requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_TiposEvento_IntEstado == '' || Datos_TiposEvento_IntEstado == null){
$('#txtTiposEvento_IntEstado').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntEstado requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_TiposEvento_IntVisibilidad == '' || Datos_TiposEvento_IntVisibilidad == null){
$('#txtTiposEvento_IntVisibilidad').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionTiposEvento,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntVisibilidad requerido(a)'
},
]
});
}


			
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTiposEvento();
            }
        }
    });

    // Guardar TiposEvento
    function GuardarTiposEvento() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjTiposEvento = ({
                StrIdTipo: Datos_TiposEvento_StrIdTipo,
StrDescripcion: Datos_TiposEvento_StrDescripcion,
IntTipo: Datos_TiposEvento_IntTipo,
IntControl: Datos_TiposEvento_IntControl,
IntValor: Datos_TiposEvento_IntValor,
IntEstado: Datos_TiposEvento_IntEstado,
IntVisibilidad: Datos_TiposEvento_IntVisibilidad,

            });

            SrvTiposEvento.Guardar(ObjTiposEvento).then(function (data) {
                data = data.Datos;
                var NuevaTiposEvento = [{
                    StrIdTipo: data.StrIdTipo,
StrDescripcion: data.StrDescripcion,
IntTipo: data.IntTipo,
IntControl: data.IntControl,
IntValor: data.IntValor,
IntEstado: data.IntEstado,
IntVisibilidad: data.IntVisibilidad,

                }];

                CodigoTiposEventoGlobal = data.StrIdTipo;
                $rootScope.cargarTiposEvento(NuevaTiposEvento);
                FocoRegistro(data.StrIdTipo);
                //$("#gridTiposEvento").dxDataGrid("instance").refresh();
                //$("#gridTiposEvento").dxDataGrid("instance").focus();

                TiposEventoIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
                $('#TiposEvento_StrIdTipo').focus();
            }
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTiposEvento = ({
                StrIdTipo: Datos_TiposEvento_StrIdTipo,
StrDescripcion: Datos_TiposEvento_StrDescripcion,
IntTipo: Datos_TiposEvento_IntTipo,
IntControl: Datos_TiposEvento_IntControl,
IntValor: Datos_TiposEvento_IntValor,
IntEstado: Datos_TiposEvento_IntEstado,
IntVisibilidad: Datos_TiposEvento_IntVisibilidad,

            });

            SrvTiposEvento.Editar(ObjTiposEvento, CodigoTiposEventoGlobal).then(function (data) {
                data = data.Datos;
                var TiposEventoActualizada = {
                    StrIdTipo: data.StrIdTipo,
StrDescripcion: data.StrDescripcion,
IntTipo: data.IntTipo,
IntControl: data.IntControl,
IntValor: data.IntValor,
IntEstado: data.IntEstado,
IntVisibilidad: data.IntVisibilidad,

                };

                //Si solo cambio datos de la TiposEvento, entonces solo hacemos update
                AlmacenTiposEvento.push([{
                    type: "update",
                    key: CodigoTiposEventoGlobal,
                    data: TiposEventoActualizada
                }]);

                CodigoTiposEventoGlobal = data.StrIdTipo;
                limpiarTiposEvento();
                FocoRegistro(data.StrIdTipo);
                //$("#gridTiposEvento").dxDataGrid("instance").refresh();
                //$("#gridTiposEvento").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                TiposEventoIrAConsulta();
            }, function (response) {
                $('#TiposEvento_StrIdTipo').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTiposEvento").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaTiposEvento = function () {
        // Limpiar formulario
        limpiarTiposEvento();

        Proceso = "Nuevo";
		
        $('input[accesskey="TiposEvento_StrIdTipo"]').attr('id', 'TiposEvento_StrIdTipo');
		$('#TiposEvento_StrIdTipo').focus();

    }

    //Editar
    $rootScope.editarTiposEvento = function (data) {
        CodigoTiposEventoGlobal = data.StrIdTipo;
		//MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_TiposEvento_StrIdTipo(data.StrIdTipo, true);
Set_TiposEvento_StrDescripcion(data.StrDescripcion, true);
Set_TiposEvento_IntTipo(data.IntTipo, true);
Set_TiposEvento_IntControl(data.IntControl, true);
Set_TiposEvento_IntValor(data.IntValor, true);
Set_TiposEvento_IntEstado(data.IntEstado, true);
Set_TiposEvento_IntVisibilidad(data.IntVisibilidad, true);


        Proceso = "Editar";
      
		//MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
		$('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
		$('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de TiposEvento
    limpiarTiposEvento = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
		Set_TiposEvento_StrIdTipo('', false);
Set_TiposEvento_StrDescripcion('', false);
Set_TiposEvento_IntTipo('', false);
Set_TiposEvento_IntControl('', false);
Set_TiposEvento_IntValor('', false);
Set_TiposEvento_IntEstado('', false);
Set_TiposEvento_IntVisibilidad('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarTiposEvento").dxButton({
        tabIndex: codpermiso_TiposEvento+'8',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
			TiposEventoIrAConsulta();
		}
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTiposEventoGlobal != undefined && CodigoTiposEventoGlobal != "") {
                AlmacenTiposEvento.byKey(CodigoTiposEventoGlobal).done(function (data) {
                    TiposEventoIrAGestion();
                    $rootScope.editarTiposEvento(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_TiposEvento_StrIdTipo(StrIdTipo_TiposEvento, deshabilitado){
$('#txtTiposEvento_StrIdTipo').dxTextBox({value: StrIdTipo_TiposEvento, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_TiposEvento_StrDescripcion(StrDescripcion_TiposEvento, deshabilitado){
$('#txtTiposEvento_StrDescripcion').dxTextBox({value: StrDescripcion_TiposEvento, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_TiposEvento_IntTipo(IntTipo_TiposEvento, deshabilitado){
$('#txtTiposEvento_IntTipo').dxTextBox({value: IntTipo_TiposEvento, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_TiposEvento_IntControl(IntControl_TiposEvento, deshabilitado){
$('#txtTiposEvento_IntControl').dxTextBox({value: IntControl_TiposEvento, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_TiposEvento_IntValor(IntValor_TiposEvento, deshabilitado){
$('#txtTiposEvento_IntValor').dxTextBox({value: IntValor_TiposEvento, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_TiposEvento_IntEstado(IntEstado_TiposEvento, deshabilitado){
$('#txtTiposEvento_IntEstado').dxTextBox({value: IntEstado_TiposEvento, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_TiposEvento_IntVisibilidad(IntVisibilidad_TiposEvento, deshabilitado){
$('#txtTiposEvento_IntVisibilidad').dxTextBox({value: IntVisibilidad_TiposEvento, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}



// Mostrar lista de TiposEvento
function TiposEventoIrAConsulta() {
    $("#PnlGridTiposEvento").show();
    $("#PnlGestionTiposEvento").hide();
}

// Mostrar formulario de gestión de TiposEvento
function TiposEventoIrAGestion() {
    $("#PnlGridTiposEvento").hide();
    $("#PnlGestionTiposEvento").show();
}
