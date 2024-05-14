
//DevExpress.localization.locale(navigator.language);

var Oportunidades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoOportunidadesGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Oportunidades = "2710221";

Oportunidades_Storage = [];
AlmacenOportunidades = new DevExpress.data.ArrayStore({
    key: "IdOportunidad",
    data: Oportunidades_Storage
});

app.controller('ConsultaOportunidadesController', function ConsultaOportunidadesController($scope, $rootScope, $location, SrvOportunidades) {

    Maestro_Oportunidades_Obtener();

    function Maestro_Oportunidades_Obtener() {

        $("#gridOportunidades").dxDataGrid({});
        Oportunidades_Storage = [];
        AlmacenOportunidades= new DevExpress.data.ArrayStore({
            key: "IdOportunidad",
            data: Oportunidades_Storage,
            onPush: function (changes) {
                $("#gridOportunidades").dxDataGrid("instance").refresh();
            },
        });
        SrvOportunidades.Obtener().then(function (response) {
            $rootScope.consultarOportunidades(response);
        });
    }

    $scope.CodigoOportunidades;
    //Consultar Oportunidades
    $rootScope.consultarOportunidades = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Oportunidades = data;
        $rootScope.cargarOportunidades(Oportunidades);
        $("#gridOportunidades").dxDataGrid({
            dataSource: {
                store: AlmacenOportunidades,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Oportunidades",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdOportunidad"],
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
                            Maestro_Oportunidades_Obtener();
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
				            OportunidadesIrAGestion();
				            $rootScope.nuevaOportunidades();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoOportunidadesGlobal = e.row.key;
                } catch (e) {
                    $("#gridOportunidades").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: "auto",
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
							            OportunidadesIrAGestion();
							            $rootScope.editarOportunidades(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdOportunidad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarOportunidades, options.data.IdOportunidad);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
caption:'IdOportunidad',
dataField:'IdOportunidad'
},
{
caption:'Empresa',
dataField:'Empresa'
},
{
caption:'Nombre',
dataField:'Nombre'
},
{
caption:'Direccion',
dataField:'Direccion'
},
{
caption:'Telefono',
dataField:'Telefono'
},
{
caption:'StrCelular',
dataField:'StrCelular'
},
{
caption:'Email',
dataField:'Email'
},
{
caption:'Contacto',
dataField:'Contacto'
},
{
caption:'Cargo',
dataField:'Cargo'
},
{
caption:'Emailcontacto',
dataField:'Emailcontacto'
},
{
caption:'StrTercero',
dataField:'StrTercero'
},
{
caption:'Usuario',
dataField:'Usuario'
},
{
caption:'Interes',
dataField:'Interes'
},
{
caption:'Fecha',
dataField:'Fecha'
},
{
caption:'CierreEst',
dataField:'CierreEst'
},
{
caption:'PrActual',
dataField:'PrActual'
},
{
caption:'Satisfaccion',
dataField:'Satisfaccion'
},
{
caption:'Fuente',
dataField:'Fuente'
},
{
caption:'Vendedor',
dataField:'Vendedor'
},
{
caption:'Parametro1',
dataField:'Parametro1'
},
{
caption:'Parametro2',
dataField:'Parametro2'
},
{
caption:'PrCompetidor',
dataField:'PrCompetidor'
},
{
caption:'Presupuesto',
dataField:'Presupuesto'
},
{
caption:'Estado',
dataField:'Estado'
},
{
caption:'FechaCierre',
dataField:'FechaCierre'
},
{
caption:'Resultado',
dataField:'Resultado'
},
{
caption:'Causa',
dataField:'Causa'
},
{
caption:'Observaciones',
dataField:'Observaciones'
},
{
caption:'Contacto2',
dataField:'Contacto2'
},
{
caption:'TelContacto2',
dataField:'TelContacto2'
},
{
caption:'StrCrmParametro1',
dataField:'StrCrmParametro1'
},
{
caption:'StrCrmParametro2',
dataField:'StrCrmParametro2'
},

            ]
        });
    }

    //Eliminar Oportunidades
    $rootScope.EliminarOportunidades = function (Oportunidades) {
        SrvOportunidades.Eliminar(Oportunidades).then(function (data) {
            AlmacenOportunidades.push([{
                type: "remove",
                key: Oportunidades
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarOportunidades").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Oportunidades_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarOportunidades = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Oportunidades_Storage = d;
                AlmacenOportunidades.push([{ type: "insert", data: Oportunidades_Storage }]);
            });
        }
        //$("#gridOportunidades").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Oportunidades
app.controller('GestionOportunidadesController', function GestionOportunidadesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvOportunidades) {

    var Datos_Oportunidades_IdOportunidad,
Datos_Oportunidades_Empresa,
Datos_Oportunidades_Nombre,
Datos_Oportunidades_Direccion,
Datos_Oportunidades_Telefono,
Datos_Oportunidades_StrCelular,
Datos_Oportunidades_Email,
Datos_Oportunidades_Contacto,
Datos_Oportunidades_Cargo,
Datos_Oportunidades_Emailcontacto,
Datos_Oportunidades_StrTercero,
Datos_Oportunidades_Usuario,
Datos_Oportunidades_Interes,
Datos_Oportunidades_Fecha,
Datos_Oportunidades_CierreEst,
Datos_Oportunidades_PrActual,
Datos_Oportunidades_Satisfaccion,
Datos_Oportunidades_Fuente,
Datos_Oportunidades_Vendedor,
Datos_Oportunidades_Parametro1,
Datos_Oportunidades_Parametro2,
Datos_Oportunidades_PrCompetidor,
Datos_Oportunidades_Presupuesto,
Datos_Oportunidades_Estado,
Datos_Oportunidades_FechaCierre,
Datos_Oportunidades_Resultado,
Datos_Oportunidades_Causa,
Datos_Oportunidades_Observaciones,
Datos_Oportunidades_Contacto2,
Datos_Oportunidades_TelContacto2,
Datos_Oportunidades_StrCrmParametro1,
Datos_Oportunidades_StrCrmParametro2,


		Proceso = "Nuevo";

    var ValidarGestionOportunidades = "ValidarGestionOportunidades";
    $("#validacion_Oportunidades").dxValidationSummary(
	{
	    validationGroup: ValidarGestionOportunidades
	});

    // Código
	$('#txtOportunidades_IdOportunidad').dxTextBox({
tabIndex: codpermiso_Oportunidades + '0',
accessKey:'Oportunidades_IdOportunidad',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_IdOportunidad = data.value;

// Validar campo vacío
if (Datos_Oportunidades_IdOportunidad == '' || Datos_Oportunidades_IdOportunidad == null){
$('#txtOportunidades_IdOportunidad').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IdOportunidad requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'IdOportunidad', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'IdOportunidad requerido(a)'
},
]
});

$('#txtOportunidades_Empresa').dxTextBox({
tabIndex: codpermiso_Oportunidades + '1',
accessKey:'Oportunidades_Empresa',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Empresa = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Empresa == '' || Datos_Oportunidades_Empresa == null){
$('#txtOportunidades_Empresa').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Empresa requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Empresa', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Empresa requerido(a)'
},
]
});

$('#txtOportunidades_Nombre').dxTextBox({
tabIndex: codpermiso_Oportunidades + '2',
accessKey:'Oportunidades_Nombre',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Nombre = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Nombre == '' || Datos_Oportunidades_Nombre == null){
$('#txtOportunidades_Nombre').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Nombre requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Nombre', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Nombre requerido(a)'
},
]
});

$('#txtOportunidades_Direccion').dxTextBox({
tabIndex: codpermiso_Oportunidades + '3',
accessKey:'Oportunidades_Direccion',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Direccion = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Direccion == '' || Datos_Oportunidades_Direccion == null){
$('#txtOportunidades_Direccion').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Direccion requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Direccion', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Direccion requerido(a)'
},
]
});

$('#txtOportunidades_Telefono').dxTextBox({
tabIndex: codpermiso_Oportunidades + '4',
accessKey:'Oportunidades_Telefono',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Telefono = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Telefono == '' || Datos_Oportunidades_Telefono == null){
$('#txtOportunidades_Telefono').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Telefono requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Telefono', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Telefono requerido(a)'
},
]
});

$('#txtOportunidades_StrCelular').dxTextBox({
tabIndex: codpermiso_Oportunidades + '5',
accessKey:'Oportunidades_StrCelular',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_StrCelular = data.value;

// Validar campo vacío
if (Datos_Oportunidades_StrCelular == '' || Datos_Oportunidades_StrCelular == null){
$('#txtOportunidades_StrCelular').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrCelular requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'StrCelular', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'StrCelular requerido(a)'
},
]
});

$('#txtOportunidades_Email').dxTextBox({
tabIndex: codpermiso_Oportunidades + '6',
accessKey:'Oportunidades_Email',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Email = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Email == '' || Datos_Oportunidades_Email == null){
$('#txtOportunidades_Email').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Email requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Email', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Email requerido(a)'
},
]
});

$('#txtOportunidades_Contacto').dxTextBox({
tabIndex: codpermiso_Oportunidades + '7',
accessKey:'Oportunidades_Contacto',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Contacto = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Contacto == '' || Datos_Oportunidades_Contacto == null){
$('#txtOportunidades_Contacto').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Contacto requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Contacto', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Contacto requerido(a)'
},
]
});

$('#txtOportunidades_Cargo').dxTextBox({
tabIndex: codpermiso_Oportunidades + '8',
accessKey:'Oportunidades_Cargo',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Cargo = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Cargo == '' || Datos_Oportunidades_Cargo == null){
$('#txtOportunidades_Cargo').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Cargo requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Cargo', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Cargo requerido(a)'
},
]
});

$('#txtOportunidades_Emailcontacto').dxTextBox({
tabIndex: codpermiso_Oportunidades + '9',
accessKey:'Oportunidades_Emailcontacto',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Emailcontacto = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Emailcontacto == '' || Datos_Oportunidades_Emailcontacto == null){
$('#txtOportunidades_Emailcontacto').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Emailcontacto requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Emailcontacto', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Emailcontacto requerido(a)'
},
]
});

$('#txtOportunidades_StrTercero').dxTextBox({
tabIndex: codpermiso_Oportunidades + '10',
accessKey:'Oportunidades_StrTercero',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_StrTercero = data.value;

// Validar campo vacío
if (Datos_Oportunidades_StrTercero == '' || Datos_Oportunidades_StrTercero == null){
$('#txtOportunidades_StrTercero').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrTercero requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'StrTercero', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'StrTercero requerido(a)'
},
]
});

$('#txtOportunidades_Usuario').dxTextBox({
tabIndex: codpermiso_Oportunidades + '11',
accessKey:'Oportunidades_Usuario',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Usuario = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Usuario == '' || Datos_Oportunidades_Usuario == null){
$('#txtOportunidades_Usuario').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Usuario requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Usuario', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Usuario requerido(a)'
},
]
});

$('#txtOportunidades_Interes').dxTextBox({
tabIndex: codpermiso_Oportunidades + '12',
accessKey:'Oportunidades_Interes',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Interes = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Interes == '' || Datos_Oportunidades_Interes == null){
$('#txtOportunidades_Interes').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Interes requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Interes', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Interes requerido(a)'
},
]
});

$('#txtOportunidades_Fecha').dxTextBox({
tabIndex: codpermiso_Oportunidades + '13',
accessKey:'Oportunidades_Fecha',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Fecha = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Fecha == '' || Datos_Oportunidades_Fecha == null){
$('#txtOportunidades_Fecha').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Fecha requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Fecha', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Fecha requerido(a)'
},
]
});

$('#txtOportunidades_CierreEst').dxTextBox({
tabIndex: codpermiso_Oportunidades + '14',
accessKey:'Oportunidades_CierreEst',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_CierreEst = data.value;

// Validar campo vacío
if (Datos_Oportunidades_CierreEst == '' || Datos_Oportunidades_CierreEst == null){
$('#txtOportunidades_CierreEst').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'CierreEst requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'CierreEst', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'CierreEst requerido(a)'
},
]
});

$('#txtOportunidades_PrActual').dxTextBox({
tabIndex: codpermiso_Oportunidades + '15',
accessKey:'Oportunidades_PrActual',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_PrActual = data.value;

// Validar campo vacío
if (Datos_Oportunidades_PrActual == '' || Datos_Oportunidades_PrActual == null){
$('#txtOportunidades_PrActual').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'PrActual requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'PrActual', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'PrActual requerido(a)'
},
]
});

$('#txtOportunidades_Satisfaccion').dxTextBox({
tabIndex: codpermiso_Oportunidades + '16',
accessKey:'Oportunidades_Satisfaccion',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Satisfaccion = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Satisfaccion == '' || Datos_Oportunidades_Satisfaccion == null){
$('#txtOportunidades_Satisfaccion').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Satisfaccion requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Satisfaccion', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Satisfaccion requerido(a)'
},
]
});

$('#txtOportunidades_Fuente').dxTextBox({
tabIndex: codpermiso_Oportunidades + '17',
accessKey:'Oportunidades_Fuente',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Fuente = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Fuente == '' || Datos_Oportunidades_Fuente == null){
$('#txtOportunidades_Fuente').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Fuente requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Fuente', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Fuente requerido(a)'
},
]
});

$('#txtOportunidades_Vendedor').dxTextBox({
tabIndex: codpermiso_Oportunidades + '18',
accessKey:'Oportunidades_Vendedor',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Vendedor = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Vendedor == '' || Datos_Oportunidades_Vendedor == null){
$('#txtOportunidades_Vendedor').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Vendedor requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Vendedor', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Vendedor requerido(a)'
},
]
});

$('#txtOportunidades_Parametro1').dxTextBox({
tabIndex: codpermiso_Oportunidades + '19',
accessKey:'Oportunidades_Parametro1',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Parametro1 = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Parametro1 == '' || Datos_Oportunidades_Parametro1 == null){
$('#txtOportunidades_Parametro1').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Parametro1 requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Parametro1', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Parametro1 requerido(a)'
},
]
});

$('#txtOportunidades_Parametro2').dxTextBox({
tabIndex: codpermiso_Oportunidades + '20',
accessKey:'Oportunidades_Parametro2',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Parametro2 = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Parametro2 == '' || Datos_Oportunidades_Parametro2 == null){
$('#txtOportunidades_Parametro2').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Parametro2 requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Parametro2', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Parametro2 requerido(a)'
},
]
});

$('#txtOportunidades_PrCompetidor').dxTextBox({
tabIndex: codpermiso_Oportunidades + '21',
accessKey:'Oportunidades_PrCompetidor',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_PrCompetidor = data.value;

// Validar campo vacío
if (Datos_Oportunidades_PrCompetidor == '' || Datos_Oportunidades_PrCompetidor == null){
$('#txtOportunidades_PrCompetidor').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'PrCompetidor requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'PrCompetidor', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'PrCompetidor requerido(a)'
},
]
});

$('#txtOportunidades_Presupuesto').dxTextBox({
tabIndex: codpermiso_Oportunidades + '22',
accessKey:'Oportunidades_Presupuesto',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Presupuesto = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Presupuesto == '' || Datos_Oportunidades_Presupuesto == null){
$('#txtOportunidades_Presupuesto').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Presupuesto requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Presupuesto', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Presupuesto requerido(a)'
},
]
});

$('#txtOportunidades_Estado').dxTextBox({
tabIndex: codpermiso_Oportunidades + '23',
accessKey:'Oportunidades_Estado',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Estado = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Estado == '' || Datos_Oportunidades_Estado == null){
$('#txtOportunidades_Estado').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Estado requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Estado', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Estado requerido(a)'
},
]
});

$('#txtOportunidades_FechaCierre').dxTextBox({
tabIndex: codpermiso_Oportunidades + '24',
accessKey:'Oportunidades_FechaCierre',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_FechaCierre = data.value;

// Validar campo vacío
if (Datos_Oportunidades_FechaCierre == '' || Datos_Oportunidades_FechaCierre == null){
$('#txtOportunidades_FechaCierre').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'FechaCierre requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'FechaCierre', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'FechaCierre requerido(a)'
},
]
});

$('#txtOportunidades_Resultado').dxTextBox({
tabIndex: codpermiso_Oportunidades + '25',
accessKey:'Oportunidades_Resultado',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Resultado = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Resultado == '' || Datos_Oportunidades_Resultado == null){
$('#txtOportunidades_Resultado').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Resultado requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Resultado', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Resultado requerido(a)'
},
]
});

$('#txtOportunidades_Causa').dxTextBox({
tabIndex: codpermiso_Oportunidades + '26',
accessKey:'Oportunidades_Causa',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Causa = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Causa == '' || Datos_Oportunidades_Causa == null){
$('#txtOportunidades_Causa').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Causa requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Causa', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Causa requerido(a)'
},
]
});

$('#txtOportunidades_Observaciones').dxTextBox({
tabIndex: codpermiso_Oportunidades + '27',
accessKey:'Oportunidades_Observaciones',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Observaciones = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Observaciones == '' || Datos_Oportunidades_Observaciones == null){
$('#txtOportunidades_Observaciones').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Observaciones requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Observaciones', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Observaciones requerido(a)'
},
]
});

$('#txtOportunidades_Contacto2').dxTextBox({
tabIndex: codpermiso_Oportunidades + '28',
accessKey:'Oportunidades_Contacto2',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_Contacto2 = data.value;

// Validar campo vacío
if (Datos_Oportunidades_Contacto2 == '' || Datos_Oportunidades_Contacto2 == null){
$('#txtOportunidades_Contacto2').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Contacto2 requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'Contacto2', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'Contacto2 requerido(a)'
},
]
});

$('#txtOportunidades_TelContacto2').dxTextBox({
tabIndex: codpermiso_Oportunidades + '29',
accessKey:'Oportunidades_TelContacto2',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_TelContacto2 = data.value;

// Validar campo vacío
if (Datos_Oportunidades_TelContacto2 == '' || Datos_Oportunidades_TelContacto2 == null){
$('#txtOportunidades_TelContacto2').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'TelContacto2 requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'TelContacto2', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'TelContacto2 requerido(a)'
},
]
});

$('#txtOportunidades_StrCrmParametro1').dxTextBox({
tabIndex: codpermiso_Oportunidades + '30',
accessKey:'Oportunidades_StrCrmParametro1',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_StrCrmParametro1 = data.value;

// Validar campo vacío
if (Datos_Oportunidades_StrCrmParametro1 == '' || Datos_Oportunidades_StrCrmParametro1 == null){
$('#txtOportunidades_StrCrmParametro1').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrCrmParametro1 requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'StrCrmParametro1', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'StrCrmParametro1 requerido(a)'
},
]
});

$('#txtOportunidades_StrCrmParametro2').dxTextBox({
tabIndex: codpermiso_Oportunidades + '31',
accessKey:'Oportunidades_StrCrmParametro2',
onValueChanged: function (data){
// Obtener valor campo
Datos_Oportunidades_StrCrmParametro2 = data.value;

// Validar campo vacío
if (Datos_Oportunidades_StrCrmParametro2 == '' || Datos_Oportunidades_StrCrmParametro2 == null){
$('#txtOportunidades_StrCrmParametro2').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrCrmParametro2 requerido(a)'
},
]
});
}
},
//ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
onFocusOut: function (data){
if (Proceso == 'Nuevo'){
MaestroExiste_v2(AlmacenOportunidades, 'StrCrmParametro2', data.component._changedValue, 'Oportunidades');
}
}
}).dxValidator({validationGroup: ValidarGestionOportunidades,
validationRules: [
{
type: 'required',
message: 'StrCrmParametro2 requerido(a)'
},
]
});



    // Botón Guardar
    $("#BtnGuardarOportunidades").dxButton({
        tabIndex: codpermiso_Oportunidades+'32',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionOportunidades,
        onClick: function (e) {
			// Validar campo vacío
if (Datos_Oportunidades_IdOportunidad == '' || Datos_Oportunidades_IdOportunidad == null){
$('#txtOportunidades_IdOportunidad').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'IdOportunidad requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Empresa == '' || Datos_Oportunidades_Empresa == null){
$('#txtOportunidades_Empresa').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Empresa requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Nombre == '' || Datos_Oportunidades_Nombre == null){
$('#txtOportunidades_Nombre').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Nombre requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Direccion == '' || Datos_Oportunidades_Direccion == null){
$('#txtOportunidades_Direccion').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Direccion requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Telefono == '' || Datos_Oportunidades_Telefono == null){
$('#txtOportunidades_Telefono').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Telefono requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_StrCelular == '' || Datos_Oportunidades_StrCelular == null){
$('#txtOportunidades_StrCelular').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrCelular requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Email == '' || Datos_Oportunidades_Email == null){
$('#txtOportunidades_Email').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Email requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Contacto == '' || Datos_Oportunidades_Contacto == null){
$('#txtOportunidades_Contacto').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Contacto requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Cargo == '' || Datos_Oportunidades_Cargo == null){
$('#txtOportunidades_Cargo').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Cargo requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Emailcontacto == '' || Datos_Oportunidades_Emailcontacto == null){
$('#txtOportunidades_Emailcontacto').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Emailcontacto requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_StrTercero == '' || Datos_Oportunidades_StrTercero == null){
$('#txtOportunidades_StrTercero').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrTercero requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Usuario == '' || Datos_Oportunidades_Usuario == null){
$('#txtOportunidades_Usuario').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Usuario requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Interes == '' || Datos_Oportunidades_Interes == null){
$('#txtOportunidades_Interes').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Interes requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Fecha == '' || Datos_Oportunidades_Fecha == null){
$('#txtOportunidades_Fecha').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Fecha requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_CierreEst == '' || Datos_Oportunidades_CierreEst == null){
$('#txtOportunidades_CierreEst').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'CierreEst requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_PrActual == '' || Datos_Oportunidades_PrActual == null){
$('#txtOportunidades_PrActual').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'PrActual requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Satisfaccion == '' || Datos_Oportunidades_Satisfaccion == null){
$('#txtOportunidades_Satisfaccion').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Satisfaccion requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Fuente == '' || Datos_Oportunidades_Fuente == null){
$('#txtOportunidades_Fuente').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Fuente requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Vendedor == '' || Datos_Oportunidades_Vendedor == null){
$('#txtOportunidades_Vendedor').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Vendedor requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Parametro1 == '' || Datos_Oportunidades_Parametro1 == null){
$('#txtOportunidades_Parametro1').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Parametro1 requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Parametro2 == '' || Datos_Oportunidades_Parametro2 == null){
$('#txtOportunidades_Parametro2').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Parametro2 requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_PrCompetidor == '' || Datos_Oportunidades_PrCompetidor == null){
$('#txtOportunidades_PrCompetidor').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'PrCompetidor requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Presupuesto == '' || Datos_Oportunidades_Presupuesto == null){
$('#txtOportunidades_Presupuesto').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Presupuesto requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Estado == '' || Datos_Oportunidades_Estado == null){
$('#txtOportunidades_Estado').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Estado requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_FechaCierre == '' || Datos_Oportunidades_FechaCierre == null){
$('#txtOportunidades_FechaCierre').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'FechaCierre requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Resultado == '' || Datos_Oportunidades_Resultado == null){
$('#txtOportunidades_Resultado').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Resultado requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Causa == '' || Datos_Oportunidades_Causa == null){
$('#txtOportunidades_Causa').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Causa requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Observaciones == '' || Datos_Oportunidades_Observaciones == null){
$('#txtOportunidades_Observaciones').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Observaciones requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_Contacto2 == '' || Datos_Oportunidades_Contacto2 == null){
$('#txtOportunidades_Contacto2').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'Contacto2 requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_TelContacto2 == '' || Datos_Oportunidades_TelContacto2 == null){
$('#txtOportunidades_TelContacto2').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'TelContacto2 requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_StrCrmParametro1 == '' || Datos_Oportunidades_StrCrmParametro1 == null){
$('#txtOportunidades_StrCrmParametro1').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrCrmParametro1 requerido(a)'
},
]
});
}

// Validar campo vacío
if (Datos_Oportunidades_StrCrmParametro2 == '' || Datos_Oportunidades_StrCrmParametro2 == null){
$('#txtOportunidades_StrCrmParametro2').dxTextBox({}).dxValidator({
validationGroup: ValidarGestionOportunidades,
//VERIFICAR LAS VALIDACIONES DEL CAMPO
validationRules: [
{
 type: 'required',
message: 'StrCrmParametro2 requerido(a)'
},
]
});
}


			
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarOportunidades();
            }
        }
    });

    // Guardar Oportunidades
    function GuardarOportunidades() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjOportunidades = ({
                IdOportunidad: Datos_Oportunidades_IdOportunidad,
Empresa: Datos_Oportunidades_Empresa,
Nombre: Datos_Oportunidades_Nombre,
Direccion: Datos_Oportunidades_Direccion,
Telefono: Datos_Oportunidades_Telefono,
StrCelular: Datos_Oportunidades_StrCelular,
Email: Datos_Oportunidades_Email,
Contacto: Datos_Oportunidades_Contacto,
Cargo: Datos_Oportunidades_Cargo,
Emailcontacto: Datos_Oportunidades_Emailcontacto,
StrTercero: Datos_Oportunidades_StrTercero,
Usuario: Datos_Oportunidades_Usuario,
Interes: Datos_Oportunidades_Interes,
Fecha: Datos_Oportunidades_Fecha,
CierreEst: Datos_Oportunidades_CierreEst,
PrActual: Datos_Oportunidades_PrActual,
Satisfaccion: Datos_Oportunidades_Satisfaccion,
Fuente: Datos_Oportunidades_Fuente,
Vendedor: Datos_Oportunidades_Vendedor,
Parametro1: Datos_Oportunidades_Parametro1,
Parametro2: Datos_Oportunidades_Parametro2,
PrCompetidor: Datos_Oportunidades_PrCompetidor,
Presupuesto: Datos_Oportunidades_Presupuesto,
Estado: Datos_Oportunidades_Estado,
FechaCierre: Datos_Oportunidades_FechaCierre,
Resultado: Datos_Oportunidades_Resultado,
Causa: Datos_Oportunidades_Causa,
Observaciones: Datos_Oportunidades_Observaciones,
Contacto2: Datos_Oportunidades_Contacto2,
TelContacto2: Datos_Oportunidades_TelContacto2,
StrCrmParametro1: Datos_Oportunidades_StrCrmParametro1,
StrCrmParametro2: Datos_Oportunidades_StrCrmParametro2,

            });

            SrvOportunidades.Guardar(ObjOportunidades).then(function (data) {
                data = data.Datos;
                var NuevaOportunidades = [{
                    IdOportunidad: data.IdOportunidad,
Empresa: data.Empresa,
Nombre: data.Nombre,
Direccion: data.Direccion,
Telefono: data.Telefono,
StrCelular: data.StrCelular,
Email: data.Email,
Contacto: data.Contacto,
Cargo: data.Cargo,
Emailcontacto: data.Emailcontacto,
StrTercero: data.StrTercero,
Usuario: data.Usuario,
Interes: data.Interes,
Fecha: data.Fecha,
CierreEst: data.CierreEst,
PrActual: data.PrActual,
Satisfaccion: data.Satisfaccion,
Fuente: data.Fuente,
Vendedor: data.Vendedor,
Parametro1: data.Parametro1,
Parametro2: data.Parametro2,
PrCompetidor: data.PrCompetidor,
Presupuesto: data.Presupuesto,
Estado: data.Estado,
FechaCierre: data.FechaCierre,
Resultado: data.Resultado,
Causa: data.Causa,
Observaciones: data.Observaciones,
Contacto2: data.Contacto2,
TelContacto2: data.TelContacto2,
StrCrmParametro1: data.StrCrmParametro1,
StrCrmParametro2: data.StrCrmParametro2,

                }];

                CodigoOportunidadesGlobal = data.IdOportunidad;
                $rootScope.cargarOportunidades(NuevaOportunidades);
                FocoRegistro(data.IdOportunidad);
                //$("#gridOportunidades").dxDataGrid("instance").refresh();
                //$("#gridOportunidades").dxDataGrid("instance").focus();

                OportunidadesIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
                $('#Oportunidades_IdOportunidad').focus();
            }
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjOportunidades = ({
                IdOportunidad: Datos_Oportunidades_IdOportunidad,
Empresa: Datos_Oportunidades_Empresa,
Nombre: Datos_Oportunidades_Nombre,
Direccion: Datos_Oportunidades_Direccion,
Telefono: Datos_Oportunidades_Telefono,
StrCelular: Datos_Oportunidades_StrCelular,
Email: Datos_Oportunidades_Email,
Contacto: Datos_Oportunidades_Contacto,
Cargo: Datos_Oportunidades_Cargo,
Emailcontacto: Datos_Oportunidades_Emailcontacto,
StrTercero: Datos_Oportunidades_StrTercero,
Usuario: Datos_Oportunidades_Usuario,
Interes: Datos_Oportunidades_Interes,
Fecha: Datos_Oportunidades_Fecha,
CierreEst: Datos_Oportunidades_CierreEst,
PrActual: Datos_Oportunidades_PrActual,
Satisfaccion: Datos_Oportunidades_Satisfaccion,
Fuente: Datos_Oportunidades_Fuente,
Vendedor: Datos_Oportunidades_Vendedor,
Parametro1: Datos_Oportunidades_Parametro1,
Parametro2: Datos_Oportunidades_Parametro2,
PrCompetidor: Datos_Oportunidades_PrCompetidor,
Presupuesto: Datos_Oportunidades_Presupuesto,
Estado: Datos_Oportunidades_Estado,
FechaCierre: Datos_Oportunidades_FechaCierre,
Resultado: Datos_Oportunidades_Resultado,
Causa: Datos_Oportunidades_Causa,
Observaciones: Datos_Oportunidades_Observaciones,
Contacto2: Datos_Oportunidades_Contacto2,
TelContacto2: Datos_Oportunidades_TelContacto2,
StrCrmParametro1: Datos_Oportunidades_StrCrmParametro1,
StrCrmParametro2: Datos_Oportunidades_StrCrmParametro2,

            });

            SrvOportunidades.Editar(ObjOportunidades, CodigoOportunidadesGlobal).then(function (data) {
                data = data.Datos;
                var OportunidadesActualizada = {
                    IdOportunidad: data.IdOportunidad,
Empresa: data.Empresa,
Nombre: data.Nombre,
Direccion: data.Direccion,
Telefono: data.Telefono,
StrCelular: data.StrCelular,
Email: data.Email,
Contacto: data.Contacto,
Cargo: data.Cargo,
Emailcontacto: data.Emailcontacto,
StrTercero: data.StrTercero,
Usuario: data.Usuario,
Interes: data.Interes,
Fecha: data.Fecha,
CierreEst: data.CierreEst,
PrActual: data.PrActual,
Satisfaccion: data.Satisfaccion,
Fuente: data.Fuente,
Vendedor: data.Vendedor,
Parametro1: data.Parametro1,
Parametro2: data.Parametro2,
PrCompetidor: data.PrCompetidor,
Presupuesto: data.Presupuesto,
Estado: data.Estado,
FechaCierre: data.FechaCierre,
Resultado: data.Resultado,
Causa: data.Causa,
Observaciones: data.Observaciones,
Contacto2: data.Contacto2,
TelContacto2: data.TelContacto2,
StrCrmParametro1: data.StrCrmParametro1,
StrCrmParametro2: data.StrCrmParametro2,

                };

                //Si solo cambio datos de la Oportunidades, entonces solo hacemos update
                AlmacenOportunidades.push([{
                    type: "update",
                    key: CodigoOportunidadesGlobal,
                    data: OportunidadesActualizada
                }]);

                CodigoOportunidadesGlobal = data.IdOportunidad;
                limpiarOportunidades();
                FocoRegistro(data.IdOportunidad);
                //$("#gridOportunidades").dxDataGrid("instance").refresh();
                //$("#gridOportunidades").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                OportunidadesIrAConsulta();
            }, function (response) {
                $('#Oportunidades_IdOportunidad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridOportunidades").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaOportunidades = function () {
        // Limpiar formulario
        limpiarOportunidades();

        Proceso = "Nuevo";
		
        $('input[accesskey="Oportunidades_IdOportunidad"]').attr('id', 'Oportunidades_IdOportunidad');
		$('#Oportunidades_IdOportunidad').focus();

    }

    //Editar
    $rootScope.editarOportunidades = function (data) {
        CodigoOportunidadesGlobal = data.IdOportunidad;
		//MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Oportunidades_IdOportunidad(data.IdOportunidad, true);
Set_Oportunidades_Empresa(data.Empresa, true);
Set_Oportunidades_Nombre(data.Nombre, true);
Set_Oportunidades_Direccion(data.Direccion, true);
Set_Oportunidades_Telefono(data.Telefono, true);
Set_Oportunidades_StrCelular(data.StrCelular, true);
Set_Oportunidades_Email(data.Email, true);
Set_Oportunidades_Contacto(data.Contacto, true);
Set_Oportunidades_Cargo(data.Cargo, true);
Set_Oportunidades_Emailcontacto(data.Emailcontacto, true);
Set_Oportunidades_StrTercero(data.StrTercero, true);
Set_Oportunidades_Usuario(data.Usuario, true);
Set_Oportunidades_Interes(data.Interes, true);
Set_Oportunidades_Fecha(data.Fecha, true);
Set_Oportunidades_CierreEst(data.CierreEst, true);
Set_Oportunidades_PrActual(data.PrActual, true);
Set_Oportunidades_Satisfaccion(data.Satisfaccion, true);
Set_Oportunidades_Fuente(data.Fuente, true);
Set_Oportunidades_Vendedor(data.Vendedor, true);
Set_Oportunidades_Parametro1(data.Parametro1, true);
Set_Oportunidades_Parametro2(data.Parametro2, true);
Set_Oportunidades_PrCompetidor(data.PrCompetidor, true);
Set_Oportunidades_Presupuesto(data.Presupuesto, true);
Set_Oportunidades_Estado(data.Estado, true);
Set_Oportunidades_FechaCierre(data.FechaCierre, true);
Set_Oportunidades_Resultado(data.Resultado, true);
Set_Oportunidades_Causa(data.Causa, true);
Set_Oportunidades_Observaciones(data.Observaciones, true);
Set_Oportunidades_Contacto2(data.Contacto2, true);
Set_Oportunidades_TelContacto2(data.TelContacto2, true);
Set_Oportunidades_StrCrmParametro1(data.StrCrmParametro1, true);
Set_Oportunidades_StrCrmParametro2(data.StrCrmParametro2, true);


        Proceso = "Editar";
      
		//MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
		$('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
		$('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de Oportunidades
    limpiarOportunidades = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
		Set_Oportunidades_IdOportunidad('', false);
Set_Oportunidades_Empresa('', false);
Set_Oportunidades_Nombre('', false);
Set_Oportunidades_Direccion('', false);
Set_Oportunidades_Telefono('', false);
Set_Oportunidades_StrCelular('', false);
Set_Oportunidades_Email('', false);
Set_Oportunidades_Contacto('', false);
Set_Oportunidades_Cargo('', false);
Set_Oportunidades_Emailcontacto('', false);
Set_Oportunidades_StrTercero('', false);
Set_Oportunidades_Usuario('', false);
Set_Oportunidades_Interes('', false);
Set_Oportunidades_Fecha('', false);
Set_Oportunidades_CierreEst('', false);
Set_Oportunidades_PrActual('', false);
Set_Oportunidades_Satisfaccion('', false);
Set_Oportunidades_Fuente('', false);
Set_Oportunidades_Vendedor('', false);
Set_Oportunidades_Parametro1('', false);
Set_Oportunidades_Parametro2('', false);
Set_Oportunidades_PrCompetidor('', false);
Set_Oportunidades_Presupuesto('', false);
Set_Oportunidades_Estado('', false);
Set_Oportunidades_FechaCierre('', false);
Set_Oportunidades_Resultado('', false);
Set_Oportunidades_Causa('', false);
Set_Oportunidades_Observaciones('', false);
Set_Oportunidades_Contacto2('', false);
Set_Oportunidades_TelContacto2('', false);
Set_Oportunidades_StrCrmParametro1('', false);
Set_Oportunidades_StrCrmParametro2('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarOportunidades").dxButton({
        tabIndex: codpermiso_Oportunidades+'33',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
			OportunidadesIrAConsulta();
		}
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoOportunidadesGlobal != undefined && CodigoOportunidadesGlobal != "") {
                AlmacenOportunidades.byKey(CodigoOportunidadesGlobal).done(function (data) {
                    OportunidadesIrAGestion();
                    $rootScope.editarOportunidades(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Oportunidades_IdOportunidad(IdOportunidad_Oportunidades, deshabilitado){
$('#txtOportunidades_IdOportunidad').dxTextBox({value: IdOportunidad_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Empresa(Empresa_Oportunidades, deshabilitado){
$('#txtOportunidades_Empresa').dxTextBox({value: Empresa_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Nombre(Nombre_Oportunidades, deshabilitado){
$('#txtOportunidades_Nombre').dxTextBox({value: Nombre_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Direccion(Direccion_Oportunidades, deshabilitado){
$('#txtOportunidades_Direccion').dxTextBox({value: Direccion_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Telefono(Telefono_Oportunidades, deshabilitado){
$('#txtOportunidades_Telefono').dxTextBox({value: Telefono_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_StrCelular(StrCelular_Oportunidades, deshabilitado){
$('#txtOportunidades_StrCelular').dxTextBox({value: StrCelular_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Email(Email_Oportunidades, deshabilitado){
$('#txtOportunidades_Email').dxTextBox({value: Email_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Contacto(Contacto_Oportunidades, deshabilitado){
$('#txtOportunidades_Contacto').dxTextBox({value: Contacto_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Cargo(Cargo_Oportunidades, deshabilitado){
$('#txtOportunidades_Cargo').dxTextBox({value: Cargo_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Emailcontacto(Emailcontacto_Oportunidades, deshabilitado){
$('#txtOportunidades_Emailcontacto').dxTextBox({value: Emailcontacto_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_StrTercero(StrTercero_Oportunidades, deshabilitado){
$('#txtOportunidades_StrTercero').dxTextBox({value: StrTercero_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Usuario(Usuario_Oportunidades, deshabilitado){
$('#txtOportunidades_Usuario').dxTextBox({value: Usuario_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Interes(Interes_Oportunidades, deshabilitado){
$('#txtOportunidades_Interes').dxTextBox({value: Interes_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Fecha(Fecha_Oportunidades, deshabilitado){
$('#txtOportunidades_Fecha').dxTextBox({value: Fecha_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_CierreEst(CierreEst_Oportunidades, deshabilitado){
$('#txtOportunidades_CierreEst').dxTextBox({value: CierreEst_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_PrActual(PrActual_Oportunidades, deshabilitado){
$('#txtOportunidades_PrActual').dxTextBox({value: PrActual_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Satisfaccion(Satisfaccion_Oportunidades, deshabilitado){
$('#txtOportunidades_Satisfaccion').dxTextBox({value: Satisfaccion_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Fuente(Fuente_Oportunidades, deshabilitado){
$('#txtOportunidades_Fuente').dxTextBox({value: Fuente_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Vendedor(Vendedor_Oportunidades, deshabilitado){
$('#txtOportunidades_Vendedor').dxTextBox({value: Vendedor_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Parametro1(Parametro1_Oportunidades, deshabilitado){
$('#txtOportunidades_Parametro1').dxTextBox({value: Parametro1_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Parametro2(Parametro2_Oportunidades, deshabilitado){
$('#txtOportunidades_Parametro2').dxTextBox({value: Parametro2_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_PrCompetidor(PrCompetidor_Oportunidades, deshabilitado){
$('#txtOportunidades_PrCompetidor').dxTextBox({value: PrCompetidor_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Presupuesto(Presupuesto_Oportunidades, deshabilitado){
$('#txtOportunidades_Presupuesto').dxTextBox({value: Presupuesto_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Estado(Estado_Oportunidades, deshabilitado){
$('#txtOportunidades_Estado').dxTextBox({value: Estado_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_FechaCierre(FechaCierre_Oportunidades, deshabilitado){
$('#txtOportunidades_FechaCierre').dxTextBox({value: FechaCierre_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Resultado(Resultado_Oportunidades, deshabilitado){
$('#txtOportunidades_Resultado').dxTextBox({value: Resultado_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Causa(Causa_Oportunidades, deshabilitado){
$('#txtOportunidades_Causa').dxTextBox({value: Causa_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Observaciones(Observaciones_Oportunidades, deshabilitado){
$('#txtOportunidades_Observaciones').dxTextBox({value: Observaciones_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Contacto2(Contacto2_Oportunidades, deshabilitado){
$('#txtOportunidades_Contacto2').dxTextBox({value: Contacto2_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_TelContacto2(TelContacto2_Oportunidades, deshabilitado){
$('#txtOportunidades_TelContacto2').dxTextBox({value: TelContacto2_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_StrCrmParametro1(StrCrmParametro1_Oportunidades, deshabilitado){
$('#txtOportunidades_StrCrmParametro1').dxTextBox({value: StrCrmParametro1_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_StrCrmParametro2(StrCrmParametro2_Oportunidades, deshabilitado){
$('#txtOportunidades_StrCrmParametro2').dxTextBox({value: StrCrmParametro2_Oportunidades, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}



// Mostrar lista de Oportunidades
function OportunidadesIrAConsulta() {
    $("#PnlGridOportunidades").show();
    $("#PnlGestionOportunidades").hide();
}

// Mostrar formulario de gestión de Oportunidades
function OportunidadesIrAGestion() {
    $("#PnlGridOportunidades").hide();
    $("#PnlGestionOportunidades").show();
}
