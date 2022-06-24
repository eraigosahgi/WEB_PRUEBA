//DevExpress.localization.locale(navigator.language);

var Ciudades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCiudadGlobal;

Ciudades_Storage = [];
AlmacenCiudades = new DevExpress.data.ArrayStore({
    key: "StrIdCiudad",
    data: Ciudades_Storage
});

var lista_departamentos;
app.controller('ConsultaCiudadesController', function ConsultaCiudadesController($scope, $rootScope, $location, SrvCiudades) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Ciudades");
    $('#lblRutaPagina').text("Ciudades");

    


    SrvCiudades.ObtenerDepartamentos().then(function (Datos) {
        lista_departamentos = Datos;
        Maestro_Ciudades_Obtener();

    });


    function Maestro_Ciudades_Obtener() {
        Ciudades_Storage = [];
       
        AlmacenCiudades = new DevExpress.data.ArrayStore({
            key: "StrIdCiudad",
            data: Ciudades_Storage
        });
        SrvCiudades.Obtener().then(function (response) {
            $rootScope.consultarCiudades(response);
            
            

        });
    }
    $scope.CodigoCiudad;
    //Consultar Ciudades
    $rootScope.consultarCiudades = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Ciudades = data;
        $rootScope.cargarCiudades(Ciudades);
        $("#gridCiudades").dxDataGrid({
            dataSource: {
                store: AlmacenCiudades,
                reshapeOnPush: true
            },
            "export": {
                enabled: true,
                fileName: "Ciudades",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "StrIdCiudad",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 10
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de Columnas"
            },
            onContentReady: function (e) {

            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_Ciudades_Obtener();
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
				            CiudadesIrAGestion();
				            $rootScope.nuevaCiudad();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCiudadGlobal = e.row.key;
                } catch (e) {
                    $("#gridCiudades").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			{
			    caption: "Gestión",
			    width: "auto",
			    cellTemplate: function (container, options) {

			        //Agregar = options.data.Permiso.Ingresar;

			        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			        $("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    elementAttr: { title: "Editar" },
							    onClick: function () {
							        CiudadesIrAGestion();
							        $rootScope.editarCiudad(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							    elementAttr: { title: "Eliminar" },
							    onClick: function () {
							        //Eliminar
							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCiudad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCiudad, options.data.StrIdCiudad);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
			    }
			},

			{
			    dataField: "StrIdCiudad",
			    caption: "Ciudad",
			    dataType: "string",

			}, {

			    caption: "Descripción",
			    dataField: "StrDescripcion",
			    dataType: "string",

			}, {

			    caption: "Departamento",
			    dataField: "StrDepartamento",
			    dataType: "string",
			    lookup: {
			        dataSource: lista_departamentos,
			        displayExpr: "Descripcion",
			        valueExpr: "Codigo"
			    }


			}]
        });
        $("#gridCiudades").dxDataGrid("instance").refresh();

    }
    //Eliminar Ciudad
    $rootScope.EliminarCiudad = function (Ciudad) {
        SrvCiudades.Eliminar(Ciudad).then(function (data) {
            AlmacenCiudades.push([{
                type: "remove",
                key: Ciudad
            }]);

            $("#gridCiudades").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarCiudad").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Ciudades_Obtener();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarCiudades = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Ciudades_Storage = d;
                AlmacenCiudades.push([{ type: "insert", data: Ciudades_Storage }]);
            });
        }
    }

});


//Controlador de gestión de la Ciudad
app.controller('GestionCiudadesController', function GestionCiudadesController($scope, $rootScope, $location, SrvComboTabla, SrvCiudades) {

    var Datos_Ciudad_StrIdCiudad = "",
		Datos_Ciudad_StrDescripcion = "",
		Datos_Ciudad_StrCodigoPaisIso = "",
		Datos_Ciudad_StrDepartamento = "",
		Datos_Ciudad_StrDivipola = "",
		Datos_Ciudad_StrMunicipio = "",
		Datos_Ciudad_StrPais = "",
		Datos_Ciudad_StrZona = "";
		

    var ValidarGestionCiudades = "ValidarGestionCiudades";
    $("#summary_Ciudades").dxValidationSummary({ validationGroup: ValidarGestionCiudades });

    $("#txtCiudad_Id").dxTextBox({
        tabIndex: 23101330,
        accessKey: "StrIdCiudad",
        onValueChanged: function (data) {
            Datos_Ciudad_StrIdCiudad = data.value;
        }
		, onFocusOut: function (data) {

		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenCiudades, "StrIdCiudad", "StrDescripcion", data.component._changedValue);
		    }
		}
    }).dxValidator({
        validationGroup: ValidarGestionCiudades,
        validationRules: [{
            type: "required",
            message: "Ingrese el campo código"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código de la Ciudad no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtCiudad_Descripcion").dxTextBox({
        tabIndex: 23101331,
        name: "controltxtCiudad_Descripcion",
        onValueChanged: function (data) {
            Datos_Ciudad_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCiudades,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción."
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El código no puede ser mayor a 50 caracteres."
        }]
    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'Zonas',
        Titulo: 'Zonas',
        urlapi: '/api/Zonas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 23101332,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtCiudad_Zonas = Datos;
    });


    SrvComboTabla.ObtenerFiltro({
        Nombre: 'CiudadDane',
        Titulo: 'Ciudad Dane',
        urlapi: '/api/Ciudades/ConsultarDivisionesPoliticas/',
        ValidarVacio: true,
        index: 23101333,
        LargoCodigo: 3,
        LargoTexto: 9,
        Nombre_Function: "CargarInfoDane();",
    }).then(function (Datos) {
        $scope.txtCiudad_Dane_Ciudad = Datos;
    });

    $("#txtCiudad_Dane_Codigo").dxTextBox({
        tabIndex: 23101334,
        onValueChanged: function (data) {
            Datos_Ciudad_StrMunicipio = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'DepartamentoDane',
        Titulo: 'Departamento',
        urlapi: 'api/Ciudades/ConsultarDepartamentos',
        ValidarVacio: true,
        index: opcion_permiso + 1007,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtCiudad_Dane_Departamento = Datos;
    });

    $("#txtCiudad_Dane_Pais").dxTextBox({
        tabIndex: 23101335,
        onValueChanged: function (data) {
            Datos_Ciudad_StrPais = data.value;
        }
    });


    SrvComboTabla.ObtenerFiltro({
        Nombre: 'PaisIsoDane',
        Titulo: 'País Dane',
        urlapi: '/api/FEListasApi/Consultar?codigo_lista=3',
        ValidarVacio: true,
        index: 23101336,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtCiudad_Dane_PaisIso = Datos;
    });


    //Botón guardar
    $("#BtnGuardarCiudad").dxButton({
        tabIndex: 23101337,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCiudades,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCiudad();
            }
        }

    });

    //Guardar Ciudad
    function GuardarCiudad() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjCiudades = ({
                StrIdCiudad: Datos_Ciudad_StrIdCiudad,
                StrDescripcion: Datos_Ciudad_StrDescripcion,
                StrDivipola: txt_hgi_CiudadDane,
                StrCodigoPaisIso: txt_hgi_PaisIsoDane,
                StrDepartamento: txt_hgi_DepartamentoDane,
                StrMunicipio: Datos_Ciudad_StrMunicipio,
                StrPais: Datos_Ciudad_StrPais,
                StrZona: txt_hgi_Zonas,
            });

            SrvCiudades.Guardar(ObjCiudades).then(function (data) {
                data = data.Datos;
                var NuevaCiudad = [{
                    StrIdCiudad: data.StrIdCiudad,
                    StrDescripcion: data.StrDescripcion,
                    StrDivipola: data.StrDivipola,
                    StrCodigoPaisIso: data.StrCodigoPaisIso,
                    StrDepartamento: data.StrDepartamento,
                    StrMunicipio: data.StrMunicipio,
                    StrPais: data.StrPais,
                    StrZona: data.StrZona,
                }];
                CodigoCiudadGlobal = data.StrIdCiudad;
                $rootScope.cargarCiudades(NuevaCiudad);
                FocoRegistro(data.StrIdCiudad);
                $("#gridCiudades").dxDataGrid("instance").refresh();
                $("#gridCiudades").dxDataGrid("instance").focus();
                $("#PnlGridCiudades").show();
                $("#PnlGestionCiudades").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtCiudad_Id').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjCiudades = ({
                StrIdCiudad: Datos_Ciudad_StrIdCiudad,
                StrDescripcion: Datos_Ciudad_StrDescripcion,
                StrDivipola: txt_hgi_CiudadDane,
                StrCodigoPaisIso: txt_hgi_PaisIsoDane,
                StrDepartamento: txt_hgi_DepartamentoDane,
                StrMunicipio: Datos_Ciudad_StrMunicipio,
                StrPais: Datos_Ciudad_StrPais,
                StrZona: txt_hgi_Zonas,
            });

            SrvCiudades.Editar(ObjCiudades, CodigoCiudadGlobal).then(function (data) {
                data = data.Datos;
                var CiudadActualizada = {
                    StrIdCiudad: data.StrIdCiudad,
                    StrDescripcion: data.StrDescripcion,
                    StrDivipola: data.StrDivipola,
                    StrCodigoPaisIso: data.StrCodigoPaisIso,
                    StrDepartamento: data.StrDepartamento,
                    StrMunicipio: data.StrMunicipio,
                    StrPais: data.StrPais,
                    StrZona: data.StrZona,
                };

                //Si solo cambio datos de la Ciudad, entonces solo hacemos update
                AlmacenCiudades.push([{
                    type: "update",
                    key: CodigoCiudadGlobal,
                    data: CiudadActualizada
                }]);

                CodigoCiudadGlobal = data.StrIdCiudad;
                limpiarCiudad();
                FocoRegistro(data.StrIdCiudad);
                $("#gridCiudades").dxDataGrid("instance").refresh();
                $("#gridCiudades").dxDataGrid("instance").focus();
                $("#PnlGridCiudades").show();
                $("#PnlGestionCiudades").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtCiudad_Descripcion').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCiudades").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCiudad = function () {
        limpiarCiudad();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdCiudad"]').attr('id', 'txtCiudad_Idfocus');
        setTimeout(function () {
            $('#txtCiudad_Idfocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarCiudad = function (data) {

        try {
            if (txt_Error_hgi_PaisIsoDane != "") {
                $("#lbl_PaisIsoDane_Error_Serial_Factura").text(txt_Error_hgi_PaisIsoDane);
            }
        } catch (e) {
            $("#lbl_PaisIsoDane_Error_Serial_Factura").text(txt_Error_hgi_PaisIsoDane);
        }

        CodigoCiudadGlobal = data.StrIdCiudad;
        $("#txtCiudad_Id").dxTextBox({ value: data.StrIdCiudad, disabled: true });
        $("#txtCiudad_Descripcion").dxTextBox({ value: data.StrDescripcion });

        Set_CiudadDane(data.StrDivipola);
        $("#txtCiudad_Dane_Codigo").dxTextBox({ value: "", disabled: true });

        Set_DepartamentoDane(data.StrDepartamento);
        Bloquear_DepartamentoDane();

        Set_Zonas(data.StrZona);
        $("#txtCiudad_Dane_Pais").dxTextBox({ value: data.StrPais });
        Set_PaisIsoDane(data.StrCodigoPaisIso);

        Proceso = "Editar";
        setTimeout(function () {
            $('input[name="controltxtCiudad_Descripcion"]').focus();
        }, 100);

    }

    limpiarCiudad = function () {
        $("#txtCiudad_Id").dxTextBox({ value: "", disabled: false });
        $("#txtCiudad_Descripcion").dxTextBox({ value: "" });

        Set_CiudadDane(null);
        $("#txtCiudad_Dane_Codigo").dxTextBox({ value: "", disabled: true });

        Set_DepartamentoDane(null);
        Bloquear_DepartamentoDane();

        Set_Zonas("");
       

        $("#txtCiudad_Dane_Pais").dxTextBox({ value: "" });

        Set_PaisIsoDane(null);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarCiudad").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridCiudades").show();
            $("#PnlGestionCiudades").hide();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCiudadGlobal != undefined && CodigoCiudadGlobal != "") {
                AlmacenCiudades.byKey(CodigoCiudadGlobal)
					.done(function (data) {
					    CiudadesIrAGestion();
					    $rootScope.editarCiudad(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }
    });

    $scope.TeclaEnterCiudadDaneCtrl = function (Codigo) {

        SrvCiudades.ConsultarDivipolaPorCodigo(Codigo).then(function (response) {

            if (response != null) {
                //Cargar código Dane.
                $("#txtCiudad_Dane_Codigo").dxTextBox({ value: response.StrCiudad, disabled: true });

                //Cargar Departamento
                Set_DepartamentoDane(response.StrDepartamento);
                Bloquear_DepartamentoDane();
            }

        });
    };


});

function CargarInfoDane() {
    angular.element('#GestionCiudadesController').scope().TeclaEnterCiudadDaneCtrl(txt_hgi_CiudadDane);
}


//Gestionar consulta y edición
function CiudadesIrAConsulta() {
    $("#PnlGridCiudades").show();
    $("#PnlGestionCiudades").hide();
}

function CiudadesIrAGestion() {
    $("#PnlGridCiudades").hide();
    $("#PnlGestionCiudades").show();
}