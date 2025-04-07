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

    SrvCiudades.ObtenerDepartamentos().then(function (Datos) {
        lista_departamentos = Datos;
        Maestro_Ciudades_Obtener();
    });

    function Maestro_Ciudades_Obtener() {

        $("#gridCiudades").dxDataGrid({});
        Ciudades_Storage = [];
        AlmacenCiudades = new DevExpress.data.ArrayStore({
            key: "StrIdCiudad",
            data: Ciudades_Storage,
            onPush: function (changes) {
                $("#gridCiudades").dxDataGrid("instance").refresh();
            },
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
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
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
            key: ["StrIdCiudad"],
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
			    width: 100,
			    showInColumnChooser: false,
			    cellTemplate: function (container, options) {

			        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
			        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                    .append(
                            $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Ver" },
                                onClick: function () {
                                    CiudadesIrAGestion();
                                    $rootScope.editarCiudad(options.data, true);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                    .append(
                            $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Editar" },
                                onClick: function () {
                                    CiudadesIrAGestion();
                                    $rootScope.editarCiudad(options.data);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                    .append(
                            $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                elementAttr: { title: "Eliminar" },
                                onClick: function () {
                                    //Eliminar
                                    LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCiudad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCiudad, options.data.StrIdCiudad);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                    ).append($("")).appendTo(container);
			    }
			},
			{
			    caption: "Ciudad",
			    dataField: "StrIdCiudad",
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
    }

    //Eliminar Ciudad
    $rootScope.EliminarCiudad = function (Ciudad) {
        SrvCiudades.Eliminar(Ciudad).then(function (data) {
            AlmacenCiudades.push([{
                type: "remove",
                key: Ciudad
            }]);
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
app.controller('GestionCiudadesController', function GestionCiudadesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCiudades) {

    var Datos_Ciudad_StrIdCiudad = "",
		Datos_Ciudad_StrDescripcion = "",
		Datos_Ciudad_StrCodigoPaisIso = "",
		Datos_Ciudad_StrDepartamento = "",
		Datos_Ciudad_StrDivipola = "",
		Datos_Ciudad_StrMunicipio = "",
		Datos_Ciudad_StrPais = "",
		Datos_Ciudad_StrZona = "",
        Datos_Ciudad_CiudadDane = "";


    var ValidarGestionCiudades = "ValidarGestionCiudades";
    $("#summary_Ciudades").dxValidationSummary({ validationGroup: ValidarGestionCiudades });

    // ID Ciudad
    $("#txtCiudad_Id").dxTextBox({
        label: "Ciudad",
        tabIndex: 23101330,
        accessKey: "StrIdCiudad",
        onValueChanged: function (data) {
            Datos_Ciudad_StrIdCiudad = data.value;

            // Validar campo vacío
            $('#txtCiudad_Id').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionCiudades,
                validationRules: [
                {
                    type: 'required',
                    message: 'Ingrese el campo código'
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 1,
                    message: "El código de la Ciudad no puede ser mayor a 50 caracteres"
                }]
            });
        },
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

    // Descripción
    $("#txtCiudad_Descripcion").dxTextBox({
        label: "Descripción",
        tabIndex: 23101331,
        name: "controltxtCiudad_Descripcion",
        onValueChanged: function (data) {
            Datos_Ciudad_StrDescripcion = data.value;

            $('#txtCiudad_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionCiudades,
                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                validationRules: [
                {
                    type: 'required',
                    message: 'Debe indicar la descripción.'
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "La descripción no puede ser mayor a 50 caracteres."
                }]
            });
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
            message: "La descripción no puede ser mayor a 50 caracteres."
        }]
    });

    // Zonas
    CargarListaLookup("/api/Zonas/ConsultarNew?valida_permiso=false", "txtCiudad_Zonas", "", "StrIdZona", "StrDescripcion");
    $("#txtCiudad_Zonas").dxLookup({
        tabIndex: 23101332,
        label: "Zonas",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Ciudad_StrZona = data.value;

            $('#txtCiudad_Zonas').dxLookup({}).dxValidator({
                validationGroup: ValidarGestionCiudades,
                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                validationRules: [
                {
                    type: 'required',
                    message: 'Debe indicar la zona.'
                }]
            });
        },
        onClosed: function (data) {
            var index = $("#txtCiudad_Zonas").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionCiudades,
        validationRules: [{
            type: "required",
            message: "Debe indicar la zona."
        }]
    });



    // Ciudad
    CargarListaLookup("/api/Ciudades/ConsultarDivisionesPoliticasNew/", "txtCiudad_Dane_Ciudad", "", "StrIdCodigo", "StrDescripcion");
    $("#txtCiudad_Dane_Ciudad").dxLookup({
        tabIndex: 23101333,
        label: "Ciudad",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Ciudad_CiudadDane = data.value;

            $('#txtCiudad_Dane_Ciudad').dxLookup({}).dxValidator({
                validationGroup: ValidarGestionCiudades,
                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                validationRules: [
                {
                    type: 'required',
                    message: 'Debe indicar la ciudad Dane.'
                }]
            });

            CargarInfoDane(data.value)
        },
        onClosed: function (data) {
            var index = $("#txtCiudad_Dane_Ciudad").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionCiudades,
        validationRules: [{
            type: "required",
            message: "Debe indicar la ciudad Dane."
        }]
    });

    // Código Dane
    $("#txtCiudad_Dane_Codigo").dxTextBox({
        label: "Código Dane",
        tabIndex: -1,
        onValueChanged: function (data) {
            Datos_Ciudad_StrMunicipio = data.value;
        }
    });

    // Departamento
    CargarListaLookup("api/Ciudades/ConsultarDepartamentosNew", "txtCiudad_Dane_Departamento", "", "StrIdCodigo", "StrDescripcion");
    $("#txtCiudad_Dane_Departamento").dxLookup({
        tabIndex: -1,
        label: "Departamento",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Ciudad_StrDepartamento = data.value;
        },
        onClosed: function (data) {
            var index = $("#txtCiudad_Dane_Departamento").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    });

    // País
    $("#txtCiudad_Dane_Pais").dxTextBox({
        label: "País",
        tabIndex: 23101334,
        onValueChanged: function (data) {
            Datos_Ciudad_StrPais = data.value;
        }
    });

    // País Dane
    CargarListaLookup("/api/FEListasApi/ConsultarListaNew?codigo_lista=3", "txtCiudad_Dane_PaisIso", "", "CodigoItem", "DescripcionItem");
    $("#txtCiudad_Dane_PaisIso").dxLookup({
        tabIndex: 23101335,
        label: "Pais ISO",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Ciudad_StrCodigoPaisIso = data.value;
        },
        onClosed: function (data) {
            var index = $("#txtCiudad_Dane_PaisIso").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    });

    //Botón guardar
    $("#BtnGuardarCiudad").dxButton({
        tabIndex: 23101336,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCiudades,
        onClick: function (e) {

            // Validar campo vacío
            $('#txtCiudad_Id').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionCiudades,
                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                validationRules: [
                {
                    type: 'required',
                    message: 'Ingrese el campo código'
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El código no puede ser mayor a 50 caracteres."
                }]
            });

            // Validar campo vacío
            $('#txtCiudad_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionCiudades,
                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                validationRules: [
                {
                    type: 'required',
                    message: 'Debe indicar la descripción.'
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "La descripción no puede ser mayor a 50 caracteres."
                }]
            });

            $('#txtCiudad_Zonas').dxLookup({}).dxValidator({
                validationGroup: ValidarGestionCiudades,
                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                validationRules: [
                {
                    type: 'required',
                    message: 'Debe indicar la zona.'
                }]
            });

            $('#txtCiudad_Dane_Ciudad').dxLookup({}).dxValidator({
                validationGroup: ValidarGestionCiudades,
                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                validationRules: [
                {
                    type: 'required',
                    message: 'Debe indicar la ciudad Dane.'
                }]
            });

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
                StrDivipola: Datos_Ciudad_CiudadDane,
                StrCodigoPaisIso: Datos_Ciudad_StrCodigoPaisIso,
                StrDepartamento: Datos_Ciudad_StrDepartamento,
                StrMunicipio: Datos_Ciudad_StrMunicipio,
                StrPais: Datos_Ciudad_StrPais,
                StrZona: Datos_Ciudad_StrZona,
            });

            var existe_ciudad = MaestroExiste(AlmacenCiudades, "StrIdCiudad", "StrDescripcion", Datos_Ciudad_StrIdCiudad);

            if (!existe_ciudad) {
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

                    CiudadesIrAConsulta();
                    $("#PnlGestionCiudades").hide();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtCiudad_Id').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjCiudades = ({
                StrIdCiudad: Datos_Ciudad_StrIdCiudad,
                StrDescripcion: Datos_Ciudad_StrDescripcion,
                StrDivipola: Datos_Ciudad_CiudadDane,
                StrCodigoPaisIso: Datos_Ciudad_StrCodigoPaisIso,
                StrDepartamento: Datos_Ciudad_StrDepartamento,
                StrMunicipio: Datos_Ciudad_StrMunicipio,
                StrPais: Datos_Ciudad_StrPais,
                StrZona: Datos_Ciudad_StrZona,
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
                //limpiarCiudad();
                FocoRegistro(data.StrIdCiudad);

                CiudadesIrAConsulta();
                $("#PnlGestionCiudades").hide();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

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
    $rootScope.editarCiudad = function (data, solo_ver) {

        //try {
        //	if (txt_Error_hgi_PaisIsoDane != "") {
        //		$("#lbl_PaisIsoDane_Error_Serial_Factura").text(txt_Error_hgi_PaisIsoDane);
        //	}
        //} catch (e) {
        //	$("#lbl_PaisIsoDane_Error_Serial_Factura").text(txt_Error_hgi_PaisIsoDane);
        //}
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoCiudadGlobal = data.StrIdCiudad;
        $("#txtCiudad_Id").dxTextBox({ value: data.StrIdCiudad, disabled: true });
        $("#txtCiudad_Descripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver });
        $("#txtCiudad_Zonas").dxLookup({ value: data.StrZona, disabled: solo_ver });


        $("#txtCiudad_Dane_Ciudad").dxLookup({ value: data.StrDivipola, disabled: solo_ver });
        CargarInfoDane(data.StrDivipola)

        $("#txtCiudad_Dane_Pais").dxTextBox({ value: data.StrPais, disabled: solo_ver });
        $("#txtCiudad_Dane_PaisIso").dxLookup({ value: data.StrCodigoPaisIso, disabled: solo_ver });

        Proceso = "Editar";

        $("#BtnGuardarCiudad").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        setTimeout(function () {
            $('input[name="controltxtCiudad_Descripcion"]').focus();
        }, 100);

    }

    limpiarCiudad = function () {
        $("#txtCiudad_Id").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtCiudad_Descripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtCiudad_Zonas").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });

        $("#txtCiudad_Dane_Ciudad").dxLookup({ value: null, disabled: false }).dxValidator({ validationRules: [] });
        $("#txtCiudad_Dane_Codigo").dxTextBox({ value: "", disabled: true });
        $("#txtCiudad_Dane_Departamento").dxLookup({ value: null, disabled: true });

        $("#txtCiudad_Dane_Pais").dxTextBox({ value: "", disabled: false });
        $("#txtCiudad_Dane_PaisIso").dxLookup({ value: null, disabled: false });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarCiudad").dxButton({
            visible: true
        });
    }

    $("#BtnCancelarCiudad").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CiudadesIrAConsulta();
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
					}).fail(function (error) { console.log(error); });
            }
        }
    });

    $scope.TeclaEnterCiudadDaneCtrl = function (Codigo) {

        // Validar si existe código ciudad a consultar
        if (Codigo != null) {
            SrvCiudades.ConsultarDivipolaPorCodigo(Codigo).then(function (response) {
                if (response != null) {
                    //Cargar código Dane.
                    $("#txtCiudad_Dane_Codigo").dxTextBox({ value: response.StrCiudad, disabled: true });
                    //Cargar Departamento
                    $("#txtCiudad_Dane_Departamento").dxLookup({ value: response.StrDepartamento, disabled: true });
                }
            });
        }
    };
});

function CargarInfoDane(Codigo) {
    angular.element('#GestionCiudadesController').scope().TeclaEnterCiudadDaneCtrl(Codigo);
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