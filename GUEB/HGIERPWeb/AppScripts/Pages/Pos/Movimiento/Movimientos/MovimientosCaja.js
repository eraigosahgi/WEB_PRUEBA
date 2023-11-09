
//DevExpress.localization.locale(navigator.language);

var MovimientosCaja = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoMovimientosCajaGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_MovimientosCaja = "2640212";

MovimientosCaja_Storage = [];
AlmacenMovimientosCaja = new DevExpress.data.ArrayStore({
    key: "IntIdRegistroCaja",
    data: MovimientosCaja_Storage
});

app.controller('ConsultaMovimientosCajaController', function ConsultaMovimientosCajaController($scope, $rootScope, $location, SrvMovimientosCaja) {

    Maestro_MovimientosCaja_Obtener();

    function Maestro_MovimientosCaja_Obtener() {

        $("#gridMovimientosCaja").dxDataGrid({});
        MovimientosCaja_Storage = [];
        AlmacenMovimientosCaja= new DevExpress.data.ArrayStore({
            key: "IntIdRegistroCaja",
            data: MovimientosCaja_Storage,
            onPush: function (changes) {
                $("#gridMovimientosCaja").dxDataGrid("instance").refresh();
            },
        });
        SrvMovimientosCaja.Obtener().then(function (response) {
            $rootScope.consultarMovimientosCaja(response);
        });
    }

    $scope.CodigoMovimientosCaja;
    //Consultar MovimientosCaja
    $rootScope.consultarMovimientosCaja = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        MovimientosCaja = data;
        $rootScope.cargarMovimientosCaja(MovimientosCaja);
        $("#gridMovimientosCaja").dxDataGrid({
            dataSource: {
                store: AlmacenMovimientosCaja,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "MovimientosCaja",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntIdRegistroCaja"],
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
                            Maestro_MovimientosCaja_Obtener();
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
				            MovimientosCajaIrAGestion();
				            $rootScope.nuevaMovimientosCaja();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoMovimientosCajaGlobal = e.row.key;
                } catch (e) {
                    $("#gridMovimientosCaja").dxDataGrid("instance").refresh();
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
							            MovimientosCajaIrAGestion();
							            $rootScope.editarMovimientosCaja(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdRegistroCaja + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarMovimientosCaja, options.data.IntIdRegistroCaja);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
caption:'IntIdRegistroCaja',
dataField:'IntIdRegistroCaja'
},
{
caption:'StrIdCaja',
dataField:'StrIdCaja'
},
{
caption:'DatFechaA',
dataField:'DatFechaA'
},
{
caption:'StrIdUsuarioA',
dataField:'StrIdUsuarioA'
},
{
caption:'DatFechaC',
dataField:'DatFechaC'
},
{
caption:'StrIdUsuarioC',
dataField:'StrIdUsuarioC'
},
{
caption:'IntBase',
dataField:'IntBase'
},
{
caption:'IntVentas',
dataField:'IntVentas'
},
{
caption:'IntRecaudos',
dataField:'IntRecaudos'
},
{
caption:'IntRetiros',
dataField:'IntRetiros'
},
{
caption:'IntSaldo',
dataField:'IntSaldo'
},
{
caption:'IntEstado',
dataField:'IntEstado'
},

            ]
        });
    }

    //Eliminar MovimientosCaja
    $rootScope.EliminarMovimientosCaja = function (MovimientosCaja) {
        SrvMovimientosCaja.Eliminar(MovimientosCaja).then(function (data) {
            AlmacenMovimientosCaja.push([{
                type: "remove",
                key: MovimientosCaja
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarMovimientosCaja").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_MovimientosCaja_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarMovimientosCaja = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                MovimientosCaja_Storage = d;
                AlmacenMovimientosCaja.push([{ type: "insert", data: MovimientosCaja_Storage }]);
            });
        }
        //$("#gridMovimientosCaja").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la MovimientosCaja
app.controller('GestionMovimientosCajaController', function GestionMovimientosCajaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvMovimientosCaja) {

    var Datos_MovimientosCaja_IntIdRegistroCaja,
Datos_MovimientosCaja_StrIdCaja,
Datos_MovimientosCaja_DatFechaA,
Datos_MovimientosCaja_StrIdUsuarioA,
Datos_MovimientosCaja_DatFechaC,
Datos_MovimientosCaja_StrIdUsuarioC,
Datos_MovimientosCaja_IntBase,
Datos_MovimientosCaja_IntVentas,
Datos_MovimientosCaja_IntRecaudos,
Datos_MovimientosCaja_IntRetiros,
Datos_MovimientosCaja_IntSaldo,
Datos_MovimientosCaja_IntEstado,


		Proceso = "Nuevo";

    var ValidarGestionMovimientosCaja = "ValidarGestionMovimientosCaja";
    $("#validacion_MovimientosCaja").dxValidationSummary(
	{
	    validationGroup: ValidarGestionMovimientosCaja
	});

    // Código
	$('#txtMovimientosCaja_IntIdRegistroCaja').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '0',
accessKey:'MovimientosCaja_IntIdRegistroCaja',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_IntIdRegistroCaja = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_IntIdRegistroCaja == '' || Datos_MovimientosCaja_IntIdRegistroCaja == null){
$('#txtMovimientosCaja_IntIdRegistroCaja').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntIdRegistroCaja requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'IntIdRegistroCaja', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'IntIdRegistroCaja requerido(a)'
},
]
});

$('#txtMovimientosCaja_StrIdCaja').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '1',
accessKey:'MovimientosCaja_StrIdCaja',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_StrIdCaja = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_StrIdCaja == '' || Datos_MovimientosCaja_StrIdCaja == null){
$('#txtMovimientosCaja_StrIdCaja').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdCaja requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'StrIdCaja', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'StrIdCaja requerido(a)'
},
]
});

$('#txtMovimientosCaja_DatFechaA').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '2',
accessKey:'MovimientosCaja_DatFechaA',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_DatFechaA = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_DatFechaA == '' || Datos_MovimientosCaja_DatFechaA == null){
$('#txtMovimientosCaja_DatFechaA').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'DatFechaA requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'DatFechaA', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'DatFechaA requerido(a)'
},
]
});

$('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '3',
accessKey:'MovimientosCaja_StrIdUsuarioA',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_StrIdUsuarioA = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_StrIdUsuarioA == '' || Datos_MovimientosCaja_StrIdUsuarioA == null){
$('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdUsuarioA requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'StrIdUsuarioA', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'StrIdUsuarioA requerido(a)'
},
]
});

$('#txtMovimientosCaja_DatFechaC').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '4',
accessKey:'MovimientosCaja_DatFechaC',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_DatFechaC = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_DatFechaC == '' || Datos_MovimientosCaja_DatFechaC == null){
$('#txtMovimientosCaja_DatFechaC').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'DatFechaC requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'DatFechaC', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'DatFechaC requerido(a)'
},
]
});

$('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '5',
accessKey:'MovimientosCaja_StrIdUsuarioC',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_StrIdUsuarioC = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_StrIdUsuarioC == '' || Datos_MovimientosCaja_StrIdUsuarioC == null){
$('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdUsuarioC requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'StrIdUsuarioC', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'StrIdUsuarioC requerido(a)'
},
]
});

$('#txtMovimientosCaja_IntBase').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '6',
accessKey:'MovimientosCaja_IntBase',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_IntBase = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_IntBase == '' || Datos_MovimientosCaja_IntBase == null){
$('#txtMovimientosCaja_IntBase').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntBase requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'IntBase', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'IntBase requerido(a)'
},
]
});

$('#txtMovimientosCaja_IntVentas').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '7',
accessKey:'MovimientosCaja_IntVentas',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_IntVentas = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_IntVentas == '' || Datos_MovimientosCaja_IntVentas == null){
$('#txtMovimientosCaja_IntVentas').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntVentas requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'IntVentas', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'IntVentas requerido(a)'
},
]
});

$('#txtMovimientosCaja_IntRecaudos').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '8',
accessKey:'MovimientosCaja_IntRecaudos',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_IntRecaudos = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_IntRecaudos == '' || Datos_MovimientosCaja_IntRecaudos == null){
$('#txtMovimientosCaja_IntRecaudos').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntRecaudos requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'IntRecaudos', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'IntRecaudos requerido(a)'
},
]
});

$('#txtMovimientosCaja_IntRetiros').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '9',
accessKey:'MovimientosCaja_IntRetiros',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_IntRetiros = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_IntRetiros == '' || Datos_MovimientosCaja_IntRetiros == null){
$('#txtMovimientosCaja_IntRetiros').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntRetiros requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'IntRetiros', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'IntRetiros requerido(a)'
},
]
});

$('#txtMovimientosCaja_IntSaldo').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '10',
accessKey:'MovimientosCaja_IntSaldo',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_IntSaldo = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_IntSaldo == '' || Datos_MovimientosCaja_IntSaldo == null){
$('#txtMovimientosCaja_IntSaldo').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntSaldo requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenMovimientosCaja, 'IntSaldo', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'IntSaldo requerido(a)'
},
]
});

$('#txtMovimientosCaja_IntEstado').dxTextBox({
tabIndex: codpermiso_MovimientosCaja + '11',
accessKey:'MovimientosCaja_IntEstado',
onValueChanged: function (data){
// Obtener valor campo
Datos_MovimientosCaja_IntEstado = data.value;

// Validar campo vacío
if (Datos_MovimientosCaja_IntEstado == '' || Datos_MovimientosCaja_IntEstado == null){
$('#txtMovimientosCaja_IntEstado').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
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
MaestroExiste_v2(AlmacenMovimientosCaja, 'IntEstado', data.component._changedValue, 'MovimientosCaja');
}
}
}).dxValidator({validationGroup: ValidarGestionMovimientosCaja,
validationRules: [
{
type: 'required',
message: 'IntEstado requerido(a)'
},
]
});



    // Botón Guardar
    $("#BtnGuardarMovimientosCaja").dxButton({
        tabIndex: codpermiso_MovimientosCaja+'12',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionMovimientosCaja,
        onClick: function (e) {
			// Validar campo vacío
if (Datos_MovimientosCaja_IntIdRegistroCaja == '' || Datos_MovimientosCaja_IntIdRegistroCaja == null){
$('#txtMovimientosCaja_IntIdRegistroCaja').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntIdRegistroCaja requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_StrIdCaja == '' || Datos_MovimientosCaja_StrIdCaja == null){
$('#txtMovimientosCaja_StrIdCaja').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdCaja requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_DatFechaA == '' || Datos_MovimientosCaja_DatFechaA == null){
$('#txtMovimientosCaja_DatFechaA').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'DatFechaA requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_StrIdUsuarioA == '' || Datos_MovimientosCaja_StrIdUsuarioA == null){
$('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdUsuarioA requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_DatFechaC == '' || Datos_MovimientosCaja_DatFechaC == null){
$('#txtMovimientosCaja_DatFechaC').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'DatFechaC requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_StrIdUsuarioC == '' || Datos_MovimientosCaja_StrIdUsuarioC == null){
$('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdUsuarioC requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_IntBase == '' || Datos_MovimientosCaja_IntBase == null){
$('#txtMovimientosCaja_IntBase').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntBase requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_IntVentas == '' || Datos_MovimientosCaja_IntVentas == null){
$('#txtMovimientosCaja_IntVentas').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntVentas requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_IntRecaudos == '' || Datos_MovimientosCaja_IntRecaudos == null){
$('#txtMovimientosCaja_IntRecaudos').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntRecaudos requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_IntRetiros == '' || Datos_MovimientosCaja_IntRetiros == null){
$('#txtMovimientosCaja_IntRetiros').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntRetiros requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_IntSaldo == '' || Datos_MovimientosCaja_IntSaldo == null){
$('#txtMovimientosCaja_IntSaldo').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntSaldo requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_MovimientosCaja_IntEstado == '' || Datos_MovimientosCaja_IntEstado == null){
$('#txtMovimientosCaja_IntEstado').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionMovimientosCaja,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntEstado requerido(a)'
},
]
});
}


			
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarMovimientosCaja();
            }
        }
    });

    // Guardar MovimientosCaja
    function GuardarMovimientosCaja() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjMovimientosCaja = ({
                IntIdRegistroCaja: Datos_MovimientosCaja_IntIdRegistroCaja,
StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
DatFechaA: Datos_MovimientosCaja_DatFechaA,
StrIdUsuarioA: Datos_MovimientosCaja_StrIdUsuarioA,
DatFechaC: Datos_MovimientosCaja_DatFechaC,
StrIdUsuarioC: Datos_MovimientosCaja_StrIdUsuarioC,
IntBase: Datos_MovimientosCaja_IntBase,
IntVentas: Datos_MovimientosCaja_IntVentas,
IntRecaudos: Datos_MovimientosCaja_IntRecaudos,
IntRetiros: Datos_MovimientosCaja_IntRetiros,
IntSaldo: Datos_MovimientosCaja_IntSaldo,
IntEstado: Datos_MovimientosCaja_IntEstado,

            });

            SrvMovimientosCaja.Guardar(ObjMovimientosCaja).then(function (data) {
                data = data.Datos;
                var NuevaMovimientosCaja = [{
                    IntIdRegistroCaja: data.IntIdRegistroCaja,
StrIdCaja: data.StrIdCaja,
DatFechaA: data.DatFechaA,
StrIdUsuarioA: data.StrIdUsuarioA,
DatFechaC: data.DatFechaC,
StrIdUsuarioC: data.StrIdUsuarioC,
IntBase: data.IntBase,
IntVentas: data.IntVentas,
IntRecaudos: data.IntRecaudos,
IntRetiros: data.IntRetiros,
IntSaldo: data.IntSaldo,
IntEstado: data.IntEstado,

                }];

                CodigoMovimientosCajaGlobal = data.IntIdRegistroCaja;
                $rootScope.cargarMovimientosCaja(NuevaMovimientosCaja);
                FocoRegistro(data.IntIdRegistroCaja);
                //$("#gridMovimientosCaja").dxDataGrid("instance").refresh();
                //$("#gridMovimientosCaja").dxDataGrid("instance").focus();

                MovimientosCajaIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
                $('#MovimientosCaja_IntIdRegistroCaja').focus();
            }
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjMovimientosCaja = ({
                IntIdRegistroCaja: Datos_MovimientosCaja_IntIdRegistroCaja,
StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
DatFechaA: Datos_MovimientosCaja_DatFechaA,
StrIdUsuarioA: Datos_MovimientosCaja_StrIdUsuarioA,
DatFechaC: Datos_MovimientosCaja_DatFechaC,
StrIdUsuarioC: Datos_MovimientosCaja_StrIdUsuarioC,
IntBase: Datos_MovimientosCaja_IntBase,
IntVentas: Datos_MovimientosCaja_IntVentas,
IntRecaudos: Datos_MovimientosCaja_IntRecaudos,
IntRetiros: Datos_MovimientosCaja_IntRetiros,
IntSaldo: Datos_MovimientosCaja_IntSaldo,
IntEstado: Datos_MovimientosCaja_IntEstado,

            });

            SrvMovimientosCaja.Editar(ObjMovimientosCaja, CodigoMovimientosCajaGlobal).then(function (data) {
                data = data.Datos;
                var MovimientosCajaActualizada = {
                    IntIdRegistroCaja: data.IntIdRegistroCaja,
StrIdCaja: data.StrIdCaja,
DatFechaA: data.DatFechaA,
StrIdUsuarioA: data.StrIdUsuarioA,
DatFechaC: data.DatFechaC,
StrIdUsuarioC: data.StrIdUsuarioC,
IntBase: data.IntBase,
IntVentas: data.IntVentas,
IntRecaudos: data.IntRecaudos,
IntRetiros: data.IntRetiros,
IntSaldo: data.IntSaldo,
IntEstado: data.IntEstado,

                };

                //Si solo cambio datos de la MovimientosCaja, entonces solo hacemos update
                AlmacenMovimientosCaja.push([{
                    type: "update",
                    key: CodigoMovimientosCajaGlobal,
                    data: MovimientosCajaActualizada
                }]);

                CodigoMovimientosCajaGlobal = data.IntIdRegistroCaja;
                limpiarMovimientosCaja();
                FocoRegistro(data.IntIdRegistroCaja);
                //$("#gridMovimientosCaja").dxDataGrid("instance").refresh();
                //$("#gridMovimientosCaja").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                MovimientosCajaIrAConsulta();
            }, function (response) {
                $('#MovimientosCaja_IntIdRegistroCaja').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridMovimientosCaja").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaMovimientosCaja = function () {
        // Limpiar formulario
        limpiarMovimientosCaja();

        Proceso = "Nuevo";
		
        $('input[accesskey="MovimientosCaja_IntIdRegistroCaja"]').attr('id', 'MovimientosCaja_IntIdRegistroCaja');
		$('#MovimientosCaja_IntIdRegistroCaja').focus();

    }

    //Editar
    $rootScope.editarMovimientosCaja = function (data) {
        CodigoMovimientosCajaGlobal = data.IntIdRegistroCaja;
		//MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_MovimientosCaja_IntIdRegistroCaja(data.IntIdRegistroCaja, true);
Set_MovimientosCaja_StrIdCaja(data.StrIdCaja, true);
Set_MovimientosCaja_DatFechaA(data.DatFechaA, true);
Set_MovimientosCaja_StrIdUsuarioA(data.StrIdUsuarioA, true);
Set_MovimientosCaja_DatFechaC(data.DatFechaC, true);
Set_MovimientosCaja_StrIdUsuarioC(data.StrIdUsuarioC, true);
Set_MovimientosCaja_IntBase(data.IntBase, true);
Set_MovimientosCaja_IntVentas(data.IntVentas, true);
Set_MovimientosCaja_IntRecaudos(data.IntRecaudos, true);
Set_MovimientosCaja_IntRetiros(data.IntRetiros, true);
Set_MovimientosCaja_IntSaldo(data.IntSaldo, true);
Set_MovimientosCaja_IntEstado(data.IntEstado, true);


        Proceso = "Editar";
      
		//MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
		$('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
		$('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de MovimientosCaja
    limpiarMovimientosCaja = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
		Set_MovimientosCaja_IntIdRegistroCaja('', false);
Set_MovimientosCaja_StrIdCaja('', false);
Set_MovimientosCaja_DatFechaA('', false);
Set_MovimientosCaja_StrIdUsuarioA('', false);
Set_MovimientosCaja_DatFechaC('', false);
Set_MovimientosCaja_StrIdUsuarioC('', false);
Set_MovimientosCaja_IntBase('', false);
Set_MovimientosCaja_IntVentas('', false);
Set_MovimientosCaja_IntRecaudos('', false);
Set_MovimientosCaja_IntRetiros('', false);
Set_MovimientosCaja_IntSaldo('', false);
Set_MovimientosCaja_IntEstado('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarMovimientosCaja").dxButton({
        tabIndex: codpermiso_MovimientosCaja+'13',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
			MovimientosCajaIrAConsulta();
		}
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoMovimientosCajaGlobal != undefined && CodigoMovimientosCajaGlobal != "") {
                AlmacenMovimientosCaja.byKey(CodigoMovimientosCajaGlobal).done(function (data) {
                    MovimientosCajaIrAGestion();
                    $rootScope.editarMovimientosCaja(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_MovimientosCaja_IntIdRegistroCaja(IntIdRegistroCaja_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_IntIdRegistroCaja').dxTextBox({value: IntIdRegistroCaja_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_StrIdCaja(StrIdCaja_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_StrIdCaja').dxTextBox({value: StrIdCaja_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_DatFechaA(DatFechaA_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_DatFechaA').dxTextBox({value: DatFechaA_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_StrIdUsuarioA(StrIdUsuarioA_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({value: StrIdUsuarioA_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_DatFechaC(DatFechaC_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_DatFechaC').dxTextBox({value: DatFechaC_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_StrIdUsuarioC(StrIdUsuarioC_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({value: StrIdUsuarioC_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_IntBase(IntBase_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_IntBase').dxTextBox({value: IntBase_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_IntVentas(IntVentas_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_IntVentas').dxTextBox({value: IntVentas_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_IntRecaudos(IntRecaudos_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_IntRecaudos').dxTextBox({value: IntRecaudos_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_IntRetiros(IntRetiros_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_IntRetiros').dxTextBox({value: IntRetiros_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_IntSaldo(IntSaldo_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_IntSaldo').dxTextBox({value: IntSaldo_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_IntEstado(IntEstado_MovimientosCaja, deshabilitado){
$('#txtMovimientosCaja_IntEstado').dxTextBox({value: IntEstado_MovimientosCaja, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}



// Mostrar lista de MovimientosCaja
function MovimientosCajaIrAConsulta() {
    $("#PnlGridMovimientosCaja").show();
    $("#PnlGestionMovimientosCaja").hide();
}

// Mostrar formulario de gestión de MovimientosCaja
function MovimientosCajaIrAGestion() {
    $("#PnlGridMovimientosCaja").hide();
    $("#PnlGestionMovimientosCaja").show();
}
