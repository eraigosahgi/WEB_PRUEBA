
//DevExpress.localization.locale(navigator.language);

var LocalesApertura = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoLocalesAperturaGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_LocalesApertura = "1";

LocalesApertura_Storage = [];
AlmacenLocalesApertura = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: LocalesApertura_Storage
});

app.controller('ConsultaLocalesAperturaController', function ConsultaLocalesAperturaController($scope, $rootScope, $location, SrvLocalesApertura) {

    Maestro_LocalesApertura_Obtener();

    function Maestro_LocalesApertura_Obtener() {

        $("#gridLocalesApertura").dxDataGrid({});
        LocalesApertura_Storage = [];
        AlmacenLocalesApertura = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: LocalesApertura_Storage,
            onPush: function (changes) {
                $("#gridLocalesApertura").dxDataGrid("instance").refresh();
            },
        });
        SrvLocalesApertura.Obtener().then(function (response) {
            $rootScope.consultarLocalesApertura(response);
        });
    }

    $scope.CodigoLocalesApertura;
    //Consultar LocalesApertura
    $rootScope.consultarLocalesApertura = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        LocalesApertura = data;
        $rootScope.cargarLocalesApertura(LocalesApertura);
        $("#gridLocalesApertura").dxDataGrid({
            dataSource: {
                store: AlmacenLocalesApertura,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "LocalesApertura",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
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
                            Maestro_LocalesApertura_Obtener();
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
				            LocalesAperturaIrAGestion();
				            $rootScope.nuevaLocalesApertura();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoLocalesAperturaGlobal = e.row.key;
                } catch (e) {
                    $("#gridLocalesApertura").dxDataGrid("instance").refresh();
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
							            LocalesAperturaIrAGestion();
							            $rootScope.editarLocalesApertura(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdSeguridad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarLocalesApertura, options.data.IdSeguridad);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Local',
				    dataField: 'Local'
				},
                {
                    caption: 'Fecha',
                    dataField: 'Fecha'
                },
                {
                    caption: 'NoAbrio',
                    dataField: 'NoAbrio'
                },
                {
                    caption: 'NoCApertura',
                    dataField: 'NoCApertura'
                },
                {
                    caption: 'NoCCierre',
                    dataField: 'NoCCierre'
                },
                {
                    caption: 'HoraAp',
                    dataField: 'HoraAp'
                },
                {
                    caption: 'Funcionario',
                    dataField: 'Funcionario'
                },
                {
                    caption: 'Observaciones',
                    dataField: 'Observaciones'
                },

            ]
        });
    }

    //Eliminar LocalesApertura
    $rootScope.EliminarLocalesApertura = function (LocalesApertura) {
        SrvLocalesApertura.Eliminar(LocalesApertura).then(function (data) {
            AlmacenLocalesApertura.push([{
                type: "remove",
                key: LocalesApertura
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarLocalesApertura").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_LocalesApertura_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarLocalesApertura = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                LocalesApertura_Storage = d;
                AlmacenLocalesApertura.push([{ type: "insert", data: LocalesApertura_Storage }]);
            });
        }
        //$("#gridLocalesApertura").dxDataGrid("instance").refresh();
    }
});

// Funciones para asignar valores a los campos
function Set_LocalesApertura_Local(Local_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_Local').dxTextBox({ value: Local_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_Fecha(Fecha_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_Fecha').dxTextBox({ value: Fecha_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_NoAbrio(NoAbrio_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_NoAbrio').dxTextBox({ value: NoAbrio_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_NoCApertura(NoCApertura_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_NoCApertura').dxTextBox({ value: NoCApertura_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_NoCCierre(NoCCierre_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_NoCCierre').dxTextBox({ value: NoCCierre_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_HoraAp(HoraAp_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_HoraAp').dxTextBox({ value: HoraAp_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_Funcionario(Funcionario_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_Funcionario').dxTextBox({ value: Funcionario_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_Observaciones(Observaciones_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_Observaciones').dxTextBox({ value: Observaciones_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de LocalesApertura
function LocalesAperturaIrAConsulta() {
    $("#PnlGridLocalesApertura").show();
    $("#PnlGestionLocalesApertura").hide();
}

// Mostrar formulario de gestión de LocalesApertura
function LocalesAperturaIrAGestion() {
    $("#PnlGridLocalesApertura").hide();
    $("#PnlGestionLocalesApertura").show();
}
