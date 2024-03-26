
//DevExpress.localization.locale(navigator.language);

var Areas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoAreasGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Areas = "1";

Areas_Storage = [];
AlmacenAreas = new DevExpress.data.ArrayStore({
    key: "StrIdArea",
    data: Areas_Storage
});

app.controller('ConsultaAreasController', function ConsultaAreasController($scope, $rootScope, $location, SrvAreas) {

    Maestro_Areas_Obtener();

    function Maestro_Areas_Obtener() {

        $("#gridAreas").dxDataGrid({});
        Areas_Storage = [];
        AlmacenAreas= new DevExpress.data.ArrayStore({
            key: "StrIdArea",
            data: Areas_Storage,
            onPush: function (changes) {
                $("#gridAreas").dxDataGrid("instance").refresh();
            },
        });
        SrvAreas.Obtener().then(function (response) {
            $rootScope.consultarAreas(response);
        });
    }

    $scope.CodigoAreas;
    //Consultar Areas
    $rootScope.consultarAreas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Areas = data;
        $rootScope.cargarAreas(Areas);
        $("#gridAreas").dxDataGrid({
            dataSource: {
                store: AlmacenAreas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Areas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdArea"],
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
                            Maestro_Areas_Obtener();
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
				            AreasIrAGestion();
				            $rootScope.nuevaAreas();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoAreasGlobal = e.row.key;
                } catch (e) {
                    $("#gridAreas").dxDataGrid("instance").refresh();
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
							            AreasIrAGestion();
							            $rootScope.editarAreas(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdArea + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarAreas, options.data.StrIdArea);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
caption:'StrIdArea',
dataField:'StrIdArea'
},
{
caption:'StrDescripcion',
dataField:'StrDescripcion'
},
{
caption:'DatHoraInicio',
dataField:'DatHoraInicio'
},
{
caption:'DatHoraFinal',
dataField:'DatHoraFinal'
},
{
caption:'IntDiasLaborales',
dataField:'IntDiasLaborales'
},
{
caption:'BitRecordarCitas',
dataField:'BitRecordarCitas'
},
{
caption:'IntRecordarCitasAntes',
dataField:'IntRecordarCitasAntes'
},
{
caption:'BitMostrarFotosAgenda',
dataField:'BitMostrarFotosAgenda'
},
{
caption:'BitCargarFestivos',
dataField:'BitCargarFestivos'
},
{
caption:'FotoArea',
dataField:'FotoArea'
},

            ]
        });
    }

    //Eliminar Areas
    $rootScope.EliminarAreas = function (Areas) {
        SrvAreas.Eliminar(Areas).then(function (data) {
            AlmacenAreas.push([{
                type: "remove",
                key: Areas
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarAreas").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Areas_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarAreas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Areas_Storage = d;
                AlmacenAreas.push([{ type: "insert", data: Areas_Storage }]);
            });
        }
        //$("#gridAreas").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Areas
app.controller('GestionAreasController', function GestionAreasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvAreas) {

    var Datos_Areas_StrIdArea,
Datos_Areas_StrDescripcion,
Datos_Areas_DatHoraInicio,
Datos_Areas_DatHoraFinal,
Datos_Areas_IntDiasLaborales,
Datos_Areas_BitRecordarCitas,
Datos_Areas_IntRecordarCitasAntes,
Datos_Areas_BitMostrarFotosAgenda,
Datos_Areas_BitCargarFestivos,
Datos_Areas_FotoArea,


		Proceso = "Nuevo";

    var ValidarGestionAreas = "ValidarGestionAreas";
    $("#validacion_Areas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionAreas
	});

    // Código
	$('#txtAreas_StrIdArea').dxTextBox({
tabIndex: codpermiso_Areas + '0',
accessKey:'Areas_StrIdArea',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_StrIdArea = data.value;

// Validar campo vacío
if (Datos_Areas_StrIdArea == '' || Datos_Areas_StrIdArea == null){
$('#txtAreas_StrIdArea').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdArea requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenAreas, 'StrIdArea', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'StrIdArea requerido(a)'
},
]
});

$('#txtAreas_StrDescripcion').dxTextBox({
tabIndex: codpermiso_Areas + '1',
accessKey:'Areas_StrDescripcion',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_StrDescripcion = data.value;

// Validar campo vacío
if (Datos_Areas_StrDescripcion == '' || Datos_Areas_StrDescripcion == null){
$('#txtAreas_StrDescripcion').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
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
MaestroExiste_v2(AlmacenAreas, 'StrDescripcion', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'StrDescripcion requerido(a)'
},
]
});

$('#txtAreas_DatHoraInicio').dxTextBox({
tabIndex: codpermiso_Areas + '2',
accessKey:'Areas_DatHoraInicio',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_DatHoraInicio = data.value;

// Validar campo vacío
if (Datos_Areas_DatHoraInicio == '' || Datos_Areas_DatHoraInicio == null){
$('#txtAreas_DatHoraInicio').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'DatHoraInicio requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenAreas, 'DatHoraInicio', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'DatHoraInicio requerido(a)'
},
]
});

$('#txtAreas_DatHoraFinal').dxTextBox({
tabIndex: codpermiso_Areas + '3',
accessKey:'Areas_DatHoraFinal',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_DatHoraFinal = data.value;

// Validar campo vacío
if (Datos_Areas_DatHoraFinal == '' || Datos_Areas_DatHoraFinal == null){
$('#txtAreas_DatHoraFinal').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'DatHoraFinal requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenAreas, 'DatHoraFinal', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'DatHoraFinal requerido(a)'
},
]
});

$('#txtAreas_IntDiasLaborales').dxTextBox({
tabIndex: codpermiso_Areas + '4',
accessKey:'Areas_IntDiasLaborales',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_IntDiasLaborales = data.value;

// Validar campo vacío
if (Datos_Areas_IntDiasLaborales == '' || Datos_Areas_IntDiasLaborales == null){
$('#txtAreas_IntDiasLaborales').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntDiasLaborales requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenAreas, 'IntDiasLaborales', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'IntDiasLaborales requerido(a)'
},
]
});

$('#txtAreas_BitRecordarCitas').dxTextBox({
tabIndex: codpermiso_Areas + '5',
accessKey:'Areas_BitRecordarCitas',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_BitRecordarCitas = data.value;

// Validar campo vacío
if (Datos_Areas_BitRecordarCitas == '' || Datos_Areas_BitRecordarCitas == null){
$('#txtAreas_BitRecordarCitas').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'BitRecordarCitas requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenAreas, 'BitRecordarCitas', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'BitRecordarCitas requerido(a)'
},
]
});

$('#txtAreas_IntRecordarCitasAntes').dxTextBox({
tabIndex: codpermiso_Areas + '6',
accessKey:'Areas_IntRecordarCitasAntes',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_IntRecordarCitasAntes = data.value;

// Validar campo vacío
if (Datos_Areas_IntRecordarCitasAntes == '' || Datos_Areas_IntRecordarCitasAntes == null){
$('#txtAreas_IntRecordarCitasAntes').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntRecordarCitasAntes requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenAreas, 'IntRecordarCitasAntes', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'IntRecordarCitasAntes requerido(a)'
},
]
});

$('#txtAreas_BitMostrarFotosAgenda').dxTextBox({
tabIndex: codpermiso_Areas + '7',
accessKey:'Areas_BitMostrarFotosAgenda',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_BitMostrarFotosAgenda = data.value;

// Validar campo vacío
if (Datos_Areas_BitMostrarFotosAgenda == '' || Datos_Areas_BitMostrarFotosAgenda == null){
$('#txtAreas_BitMostrarFotosAgenda').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'BitMostrarFotosAgenda requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenAreas, 'BitMostrarFotosAgenda', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'BitMostrarFotosAgenda requerido(a)'
},
]
});

$('#txtAreas_BitCargarFestivos').dxTextBox({
tabIndex: codpermiso_Areas + '8',
accessKey:'Areas_BitCargarFestivos',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_BitCargarFestivos = data.value;

// Validar campo vacío
if (Datos_Areas_BitCargarFestivos == '' || Datos_Areas_BitCargarFestivos == null){
$('#txtAreas_BitCargarFestivos').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'BitCargarFestivos requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenAreas, 'BitCargarFestivos', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'BitCargarFestivos requerido(a)'
},
]
});

$('#txtAreas_FotoArea').dxTextBox({
tabIndex: codpermiso_Areas + '9',
accessKey:'Areas_FotoArea',
onValueChanged: function (data){
// Obtener valor campo
Datos_Areas_FotoArea = data.value;

// Validar campo vacío
if (Datos_Areas_FotoArea == '' || Datos_Areas_FotoArea == null){
$('#txtAreas_FotoArea').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'FotoArea requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenAreas, 'FotoArea', data.component._changedValue, 'Areas');
}
}
}).dxValidator({validationGroup: ValidarGestionAreas,
validationRules: [
{
type: 'required',
message: 'FotoArea requerido(a)'
},
]
});



    // Botón Guardar
    $("#BtnGuardarAreas").dxButton({
        tabIndex: codpermiso_Areas+'10',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionAreas,
        onClick: function (e) {
			// Validar campo vacío
if (Datos_Areas_StrIdArea == '' || Datos_Areas_StrIdArea == null){
$('#txtAreas_StrIdArea').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrIdArea requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Areas_StrDescripcion == '' || Datos_Areas_StrDescripcion == null){
$('#txtAreas_StrDescripcion').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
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
if (Datos_Areas_DatHoraInicio == '' || Datos_Areas_DatHoraInicio == null){
$('#txtAreas_DatHoraInicio').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'DatHoraInicio requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Areas_DatHoraFinal == '' || Datos_Areas_DatHoraFinal == null){
$('#txtAreas_DatHoraFinal').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'DatHoraFinal requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Areas_IntDiasLaborales == '' || Datos_Areas_IntDiasLaborales == null){
$('#txtAreas_IntDiasLaborales').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntDiasLaborales requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Areas_BitRecordarCitas == '' || Datos_Areas_BitRecordarCitas == null){
$('#txtAreas_BitRecordarCitas').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'BitRecordarCitas requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Areas_IntRecordarCitasAntes == '' || Datos_Areas_IntRecordarCitasAntes == null){
$('#txtAreas_IntRecordarCitasAntes').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IntRecordarCitasAntes requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Areas_BitMostrarFotosAgenda == '' || Datos_Areas_BitMostrarFotosAgenda == null){
$('#txtAreas_BitMostrarFotosAgenda').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'BitMostrarFotosAgenda requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Areas_BitCargarFestivos == '' || Datos_Areas_BitCargarFestivos == null){
$('#txtAreas_BitCargarFestivos').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'BitCargarFestivos requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Areas_FotoArea == '' || Datos_Areas_FotoArea == null){
$('#txtAreas_FotoArea').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionAreas,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'FotoArea requerido(a)'
},
]
});
}


			
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarAreas();
            }
        }
    });

    // Guardar Areas
    function GuardarAreas() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjAreas = ({
                StrIdArea: Datos_Areas_StrIdArea,
StrDescripcion: Datos_Areas_StrDescripcion,
DatHoraInicio: Datos_Areas_DatHoraInicio,
DatHoraFinal: Datos_Areas_DatHoraFinal,
IntDiasLaborales: Datos_Areas_IntDiasLaborales,
BitRecordarCitas: Datos_Areas_BitRecordarCitas,
IntRecordarCitasAntes: Datos_Areas_IntRecordarCitasAntes,
BitMostrarFotosAgenda: Datos_Areas_BitMostrarFotosAgenda,
BitCargarFestivos: Datos_Areas_BitCargarFestivos,
FotoArea: Datos_Areas_FotoArea,

            });

            SrvAreas.Guardar(ObjAreas).then(function (data) {
                data = data.Datos;
                var NuevaAreas = [{
                    StrIdArea: data.StrIdArea,
StrDescripcion: data.StrDescripcion,
DatHoraInicio: data.DatHoraInicio,
DatHoraFinal: data.DatHoraFinal,
IntDiasLaborales: data.IntDiasLaborales,
BitRecordarCitas: data.BitRecordarCitas,
IntRecordarCitasAntes: data.IntRecordarCitasAntes,
BitMostrarFotosAgenda: data.BitMostrarFotosAgenda,
BitCargarFestivos: data.BitCargarFestivos,
FotoArea: data.FotoArea,

                }];

                CodigoAreasGlobal = data.StrIdArea;
                $rootScope.cargarAreas(NuevaAreas);
                FocoRegistro(data.StrIdArea);
                //$("#gridAreas").dxDataGrid("instance").refresh();
                //$("#gridAreas").dxDataGrid("instance").focus();

                AreasIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
                $('#Areas_StrIdArea').focus();
            }
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjAreas = ({
                StrIdArea: Datos_Areas_StrIdArea,
StrDescripcion: Datos_Areas_StrDescripcion,
DatHoraInicio: Datos_Areas_DatHoraInicio,
DatHoraFinal: Datos_Areas_DatHoraFinal,
IntDiasLaborales: Datos_Areas_IntDiasLaborales,
BitRecordarCitas: Datos_Areas_BitRecordarCitas,
IntRecordarCitasAntes: Datos_Areas_IntRecordarCitasAntes,
BitMostrarFotosAgenda: Datos_Areas_BitMostrarFotosAgenda,
BitCargarFestivos: Datos_Areas_BitCargarFestivos,
FotoArea: Datos_Areas_FotoArea,

            });

            SrvAreas.Editar(ObjAreas, CodigoAreasGlobal).then(function (data) {
                data = data.Datos;
                var AreasActualizada = {
                    StrIdArea: data.StrIdArea,
StrDescripcion: data.StrDescripcion,
DatHoraInicio: data.DatHoraInicio,
DatHoraFinal: data.DatHoraFinal,
IntDiasLaborales: data.IntDiasLaborales,
BitRecordarCitas: data.BitRecordarCitas,
IntRecordarCitasAntes: data.IntRecordarCitasAntes,
BitMostrarFotosAgenda: data.BitMostrarFotosAgenda,
BitCargarFestivos: data.BitCargarFestivos,
FotoArea: data.FotoArea,

                };

                //Si solo cambio datos de la Areas, entonces solo hacemos update
                AlmacenAreas.push([{
                    type: "update",
                    key: CodigoAreasGlobal,
                    data: AreasActualizada
                }]);

                CodigoAreasGlobal = data.StrIdArea;
                limpiarAreas();
                FocoRegistro(data.StrIdArea);
                //$("#gridAreas").dxDataGrid("instance").refresh();
                //$("#gridAreas").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                AreasIrAConsulta();
            }, function (response) {
                $('#Areas_StrIdArea').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridAreas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaAreas = function () {
        // Limpiar formulario
        limpiarAreas();

        Proceso = "Nuevo";
		
        $('input[accesskey="Areas_StrIdArea"]').attr('id', 'Areas_StrIdArea');
		$('#Areas_StrIdArea').focus();

    }

    //Editar
    $rootScope.editarAreas = function (data) {
        CodigoAreasGlobal = data.StrIdArea;
		//MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Areas_StrIdArea(data.StrIdArea, true);
Set_Areas_StrDescripcion(data.StrDescripcion, true);
Set_Areas_DatHoraInicio(data.DatHoraInicio, true);
Set_Areas_DatHoraFinal(data.DatHoraFinal, true);
Set_Areas_IntDiasLaborales(data.IntDiasLaborales, true);
Set_Areas_BitRecordarCitas(data.BitRecordarCitas, true);
Set_Areas_IntRecordarCitasAntes(data.IntRecordarCitasAntes, true);
Set_Areas_BitMostrarFotosAgenda(data.BitMostrarFotosAgenda, true);
Set_Areas_BitCargarFestivos(data.BitCargarFestivos, true);
Set_Areas_FotoArea(data.FotoArea, true);


        Proceso = "Editar";
      
		//MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
		$('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
		$('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de Areas
    limpiarAreas = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
		Set_Areas_StrIdArea('', false);
Set_Areas_StrDescripcion('', false);
Set_Areas_DatHoraInicio('', false);
Set_Areas_DatHoraFinal('', false);
Set_Areas_IntDiasLaborales('', false);
Set_Areas_BitRecordarCitas('', false);
Set_Areas_IntRecordarCitasAntes('', false);
Set_Areas_BitMostrarFotosAgenda('', false);
Set_Areas_BitCargarFestivos('', false);
Set_Areas_FotoArea('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarAreas").dxButton({
        tabIndex: codpermiso_Areas+'11',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
			AreasIrAConsulta();
		}
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoAreasGlobal != undefined && CodigoAreasGlobal != "") {
                AlmacenAreas.byKey(CodigoAreasGlobal).done(function (data) {
                    AreasIrAGestion();
                    $rootScope.editarAreas(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Areas_StrIdArea(StrIdArea_Areas, deshabilitado){
$('#txtAreas_StrIdArea').dxTextBox({value: StrIdArea_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Areas_StrDescripcion(StrDescripcion_Areas, deshabilitado){
$('#txtAreas_StrDescripcion').dxTextBox({value: StrDescripcion_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Areas_DatHoraInicio(DatHoraInicio_Areas, deshabilitado){
$('#txtAreas_DatHoraInicio').dxTextBox({value: DatHoraInicio_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Areas_DatHoraFinal(DatHoraFinal_Areas, deshabilitado){
$('#txtAreas_DatHoraFinal').dxTextBox({value: DatHoraFinal_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Areas_IntDiasLaborales(IntDiasLaborales_Areas, deshabilitado){
$('#txtAreas_IntDiasLaborales').dxTextBox({value: IntDiasLaborales_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Areas_BitRecordarCitas(BitRecordarCitas_Areas, deshabilitado){
$('#txtAreas_BitRecordarCitas').dxTextBox({value: BitRecordarCitas_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Areas_IntRecordarCitasAntes(IntRecordarCitasAntes_Areas, deshabilitado){
$('#txtAreas_IntRecordarCitasAntes').dxTextBox({value: IntRecordarCitasAntes_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Areas_BitMostrarFotosAgenda(BitMostrarFotosAgenda_Areas, deshabilitado){
$('#txtAreas_BitMostrarFotosAgenda').dxTextBox({value: BitMostrarFotosAgenda_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Areas_BitCargarFestivos(BitCargarFestivos_Areas, deshabilitado){
$('#txtAreas_BitCargarFestivos').dxTextBox({value: BitCargarFestivos_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Areas_FotoArea(FotoArea_Areas, deshabilitado){
$('#txtAreas_FotoArea').dxTextBox({value: FotoArea_Areas, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}



// Mostrar lista de Areas
function AreasIrAConsulta() {
    $("#PnlGridAreas").show();
    $("#PnlGestionAreas").hide();
}

// Mostrar formulario de gestión de Areas
function AreasIrAGestion() {
    $("#PnlGridAreas").hide();
    $("#PnlGestionAreas").show();
}
