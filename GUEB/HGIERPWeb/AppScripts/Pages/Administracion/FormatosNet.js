//DevExpress.localization.locale(navigator.language);

var Formato = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoFormatoGlobal;

Formatos_Storage = [];
AlmacenFormato = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Formatos_Storage
});

var Datos_IntIdFormato,
    Datos_StrNombre,
    Datos_TipoFormato,
    Datos_ByteFormatoWeb,
    Datos_DatoPrueba,
    Datos_DocumentoPrueba,
    Datos_ImprimeAnexo = false,
    Datos_TipoAnexo;

app.controller('ConsultaFormatosController', function ConsultaFormatosController($scope, $rootScope, $location, SrvFormatosNet) {


    //$("#BtnVerFormato").dxButton({
    //	text: "Ver Doc.Contable",
    //	type: "normal",
    //	onClick: function () {
    //		$.ajax({
    //			url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
    //			headers:
    //			{
    //				'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
    //			},
    //			success: function (datos) {
    //				OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
    //					auth: JSON.stringify(datos),
    //					id_seguridad: '2fef1794-0ef8-40c3-a42d-611887d5ffbe',
    //					tipo_documento: 1,
    //					codigo_transaccion: '03',
    //					numero_documento: 990008274
    //				});
    //			}
    //		});
    //	}
    //});
    var Permisos_Usuario;

    SrvFormatosNet.ObtenerPermisos().then(function (permisos) {
        Permisos_Usuario = permisos[0];

        if (Permisos_Usuario.Activado) {
            Maestro_Formatos_Obtener(Permisos_Usuario);
        }
    })

    function Maestro_Formatos_Obtener(Permisos_Usuario) {
        $("#gridFormatos").dxDataGrid({});
        Formatos_Storage = [];
        AlmacenFormatos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Formatos_Storage,
            onPush: function (changes) {
                $("#gridFormatos").dxDataGrid("instance").refresh();
            },
        });

        $rootScope.consultarFormatos(Permisos_Usuario);
    }

    $scope.CodigoFormato;

    //Consultar Formatos
    $rootScope.consultarFormatos = function (Permisos_Usuario) {

        Agregar = Permisos_Usuario.Ingresar;
        Editar = Permisos_Usuario.Editar;
        Eliminar = Permisos_Usuario.Eliminar;

        $("#gridFormatos").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/ConsultarTodoNew',
                onBeforeSend: function (method, ajaxOptions) {
					ajaxOptions.headers = {
						'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
					};
				}
            }),
            "export": {
                enabled: true,
                fileName: "Formatos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            remoteOperations: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IdSeguridad",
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
                            $("#gridFormatos").dxDataGrid("instance").refresh();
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
				            $("#PnlGridFormatos").hide();
				            $("#PnlGestionFormatos").show();
				            $rootScope.nuevoFormato();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoFormatoGlobal = e.row.key;
                } catch (e) {
                    $("#gridFormatos").dxDataGrid("instance").refresh();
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
                                $("#PnlGridFormatos").hide();
                                $("#PnlGestionFormatos").show();
                                $rootScope.editarFormato(options.data, true);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                    .append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-file' ></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Editar Diseño" },
							onClick: function () {
							    $rootScope.OpenReportDesigner(options.data.IdSeguridad);
							}
						}).removeClass("dx-button dx-button-normal dx-widget")
					)
				    .append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Editar" },
						    onClick: function () {
							    $("#PnlGridFormatos").hide();
							    $("#PnlGestionFormatos").show();
							    $rootScope.editarFormato(options.data);
						    }
					    }).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
                        $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                            elementAttr: { title: "Eliminar" },
							onClick: function () {
							    //Eliminar
							    LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdFormato + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarFormato, options.data.IdSeguridad);
							}
						}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
			    }
			},
			{
			    caption: "Código",
			    dataField: "IntIdFormato",
			    dataType: "string"
			}, {
			    caption: "Descripción",
			    dataField: "StrNombre",
			    dataType: "string"
			}]
        });
        $("#gridFormatos").dxDataGrid("instance").refresh();

    }

    //Eliminar Formato
    $rootScope.EliminarFormato = function (IdSeguridad) {
        SrvFormatosNet.Eliminar(IdSeguridad).then(function (data) {
            AlmacenFormatos.push([{
                type: "remove",
                key: IdSeguridad
            }]);

            $("#gridFormatos").dxDataGrid("instance").refresh();
        });
    }

    //Boton actualizar
    $("#BtnActualizarFormato").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Formatos_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarFormatos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Formatos_Storage = d;
                AlmacenFormatos.push([{ type: "insert", data: Formatos_Storage }]);
            });
        }
    }


});

app.controller('GestionFormatosController', function GestionFormatosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvFormatosNet, SrvTransacciones, SrvComprobantes, SrvEmpleados) {

    var ValidarGestionFormatos = "ValidarGestionFormatos";
    $("#summary_Formatos").dxValidationSummary({ validationGroup: ValidarGestionFormatos });

    // Código
    $("#txtFormato_Id").dxNumberBox({
        label: "Código",
        min: 0,
        max: 2147483647,
        tabIndex: 1,
        accessKey: "IntIdFormato",
        onValueChanged: function (data) {
            Datos_IntIdFormato = data.value;

            if (Datos_IntIdFormato == '' || Datos_IntIdFormato == null) {
                $('#txtFormato_Id').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionFormatos,
                    validationRules: [{
                        type: "required",
                        message: "Código es requerido."
                    }]
                });
            }
        }
        //, onFocusOut: function (data) {

        //    if (Proceso == "Nuevo") {
        //        MaestroExiste(AlmacenFormato, "StrIdUnidad", "StrNombre", data.component._changedValue);
        //    }
        //}

    }).dxValidator({
        validationGroup: ValidarGestionFormatos,
        validationRules: [{
            type: "required",
            message: "Ingrese el campo código"
        }]
    });

    // Tipo de formato
    CargarListaLookup("/api/DatosFijos/TipoFormatoNew/", "txtFormato_TipoFormato", "", "Codigo", "Descripcion", 2);
    $("#txtFormato_TipoFormato").dxLookup({
        label: "Tipo de formato",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_TipoFormato = data.value;
            CargarCamposPrueba();

            if (Datos_TipoFormato == '' || Datos_TipoFormato == null) {
                $('#txtFormato_TipoFormato').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionFormatos,
                    validationRules: [{
                        type: "required",
                        message: "Tipo de forma es requerido."
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(2);
        },
    });

    // Descripción
    $("#txtFormato_Descripcion").dxTextBox({
        label: "Descripción",
        tabIndex: 3,
        onValueChanged: function (data) {
            Datos_StrNombre = data.value;

            if (Datos_StrNombre == '' || Datos_StrNombre == null) {
                $('#txtFormato_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFormatos,
                    validationRules: [{
                        type: "required",
                        message: "Descripción es requerido."
                    }, {
                        type: "stringLength",
                        max: 50,
                        min: 0,
                        message: "El campo descripción no permite más 50 caracteres"
                    }]
                });
            }
        },
        onEnterKey: function (data) {
            if (data.event.key == "Enter" || data.event.keyCode == 13) {

                if (Datos_TipoFormato == 1) {
                    envia_foco_al_siguiente_campo(3);
                } else if (Datos_TipoFormato == 12) {
                    envia_foco_al_siguiente_campo(7);
                } else {
                    envia_foco_al_siguiente_campo(5);
                }
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFormatos,
        validationRules: [{
            type: "required",
            message: "Ingrese el campo descripción"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El campo descripción no permite más 50 caracteres"
        }]
    });

    // Imprime anexo
    $("#txtFormatosNet_ImprimeAnexo").dxCheckBox({
        tabIndex: 4,
        text: 'Imprime anexo',
        value: false,
        visible: false,
        onValueChanged: function (data) {
            if (data.value == true) {
                $("#txtFormato_TipoAnexo").dxLookup({ value: "2", tabIndex: 5 });
                $("#DivTipoAnexoFormato").show();
            }
            else {
                $("#txtFormato_TipoAnexo").dxLookup({ value: null, tabIndex: -1 });
                $("#DivTipoAnexoFormato").hide();
            }

            Datos_ImprimeAnexo = data.value;
        },
    });

    $("#txtFormatosNet_ImprimeAnexo").on("keydown", function (e) {
        if (e.key === "Enter") {
            if (Datos_ImprimeAnexo == true) {
                envia_foco_al_siguiente_campo(4);
            } else {
                envia_foco_al_siguiente_campo(5);
            }
        }
    });

    // Tipo de anexo
    CargarListaLookup("/api/DatosFijos/TipoAnexoFormatoNew/", "txtFormato_TipoAnexo", "", "Codigo", "Descripcion", 5);
    $("#txtFormato_TipoAnexo").dxLookup({
        label: "Tipo de anexo",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_TipoAnexo = data.value;
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(5);
        },
    });



    //
    CargarListaLookup("", "txtFormato_TransaccionPrueba", "", "Codigo", "Descripcion", 6);
    $("#txtFormato_TransaccionPrueba").dxLookup({
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_DatoPrueba = data.value;
        },
        onClosed: function (data) {
            if (Datos_TipoFormato == 5) {
                envia_foco_al_siguiente_campo(7);
            } else {
                envia_foco_al_siguiente_campo(6);
            }
        },
    });


    $("#txtFormato_DocumentoPrueba").dxTextBox({
        tabIndex: 7,
        onValueChanged: function (data) {
            Datos_DocumentoPrueba = data.value;
        }
    });

    $("#PnlFormato_divider").hide();
    $("#PnlFormato_TransaccionPrueba").hide();
    $("#PnlFormato_DocumentoPrueba").hide();
    $("#BtnEliminarFormatoImportado").hide();

    //Botoón guardar
    $("#BtnGuardarFormato").dxButton({
        tabIndex: 8,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionFormatos,
        onClick: function (e) {

            // Código
            $('#txtFormato_Id').dxNumberBox({}).dxValidator({
                validationGroup: ValidarGestionFormatos,
                validationRules: [{
                    type: "required",
                    message: "Código es requerido."
                }]
            });


            // Tipo de formato
            $('#txtFormato_TipoFormato').dxLookup({}).dxValidator({
                validationGroup: ValidarGestionFormatos,
                validationRules: [{
                    type: "required",
                    message: "Tipo de forma es requerido."
                }]
            });


            // Descripción
            $('#txtFormato_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionFormatos,
                validationRules: [{
                    type: "required",
                    message: "Descripción es requerido."
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El campo descripción no permite más 50 caracteres"
                }]
            });



            var result = e.validationGroup.validate();
            if (result.isValid) {

                var input = document.getElementById("InputImportarFormato");
                var fReader = new FileReader();

                if (input.files[0] != undefined) {

                    fReader.readAsDataURL(input.files[0]);

                    var contenido_archivo;
                    fReader.onloadend = function (event) {
                        contenido_archivo = event.target.result;
                        contenido_archivo = contenido_archivo.replace('data:text/xml;base64,', '')
                        Datos_ByteFormatoWeb = contenido_archivo;
                        GuardarFormato();
                    }
                } else
                    GuardarFormato();

            }
        }
    });

    $("#BtnCancelarFormato").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridFormatos").show();
            $("#PnlGestionFormatos").hide();
        }
    });

    $("#BtnImportarFormato").dxButton({
        icon: "arrowup",
        text: "Importar",
        type: "normal",
        onClick: function (e) {
            $('#InputImportarFormato').trigger('click');
        }
    });

    $("#BtnExportarFormato").dxButton({
        icon: "arrowdown",
        text: "Exportar",
        type: "normal",
        onClick: function (e) {
            DownloadXmlFormato();
        }
    });

    $("#BtnEditarFormato").dxButton({
        icon: "edit",
        text: "Diseñar",
        type: "normal",
        validationGroup: ValidarGestionFormatos,
        onClick: function (e) {

            swal.fire({
                type: 'info',
                title: 'Notificación',
                text: 'Debe almacenar la información para continuar con el diseño del formato.',
                buttonsStyling: false,
                confirmButtonClass: 'btn btn-info',
                confirmButtonText: 'Guardar',
                cancelButtonClass: 'btn btn-light',
                cancelButtonText: 'Continuar sin Guardar',
                showCancelButton: true,
            }).then(function (result) {
                if (result.value) {
                    var result = e.validationGroup.validate();
                    if (result.isValid) {
                        GuardarFormato(true);
                    }
                } else {
                    $rootScope.OpenReportDesigner(CodigoFormatoGlobal);
                }
            });


        }
    });

    //Guardar Formato
    function GuardarFormato(cargar_report_designer) {

        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjFormatos = ({
                IntIdFormato: Datos_IntIdFormato,
                StrNombre: Datos_StrNombre,
                IntTipo: Datos_TipoFormato,
                StrMarcaAgua: Datos_ByteFormatoWeb,
                BitImprimeCartera: Datos_ImprimeAnexo,
                IntTipoCartera: Datos_TipoAnexo
            });

            SrvFormatosNet.Guardar(ObjFormatos).then(function (data) {
                data = data.Datos;
                var nuevoFormato = [{
                    IntIdFormato: data.IntIdFormato,
                    StrNombre: data.StrNombre,
                    IntTipo: data.IntTipo,
                    IdSeguridad: data.IdSeguridad
                }];

                CodigoFormatoGlobal = data.IdSeguridad;
                $rootScope.cargarFormatos(nuevoFormato);
                FocoRegistro(data.IdSeguridad);

                //$("#gridFormatos").dxDataGrid("instance").refresh();
                $("#gridFormatos").dxDataGrid("instance").focus();

                $("#PnlGridFormatos").show();
                $("#PnlGestionFormatos").hide();


                LoadSwalConfirm('success', 'Proceso',
                'Registro almacenado correctamente. ¿Desea editar el diseño del formato?',
                'btn btn-success',
                'Aceptar',
                'btn btn-light',
                'Cancelar',
                $rootScope.OpenReportDesigner, CodigoFormatoGlobal);


            }, function (response) {
                $('#txtStrIdFormato').focus();
            });

        }
        //Editar
        if (Proceso == "Editar") {

            var ObjFormatos = ({
                IntIdFormato: Datos_IntIdFormato,
                StrNombre: Datos_StrNombre,
                IntTipo: Datos_TipoFormato,
                IdSeguridad: CodigoFormatoGlobal,
                StrMarcaAgua: Datos_ByteFormatoWeb,
                BitImprimeCartera: Datos_ImprimeAnexo,
                IntTipoCartera: Datos_TipoAnexo
            });

            SrvFormatosNet.Editar(ObjFormatos).then(function (data) {
                data = data.Datos;
                var FormatoActualizada = {
                    IntIdFormato: data.IntIdFormato,
                    StrNombre: data.StrNombre,
                    IntTipo: data.IntTipo,
                    IdSeguridad: data.IdSeguridad,
                    BitImprimeCartera: data.BitImprimeCartera,
                    IntTipoCartera: data.IntTipoCartera
                };

                AlmacenFormatos.push([{
                    type: "update",
                    key: CodigoFormatoGlobal,
                    data: FormatoActualizada
                }]);

                CodigoFormatoGlobal = data.IdSeguridad;

                if (cargar_report_designer == true) {
                    $rootScope.OpenReportDesigner(CodigoFormatoGlobal);
                } else {
                    limpiarFormato();
                    FocoRegistro(data.IntIdFormato);

                    $("#PnlGridFormatos").show();
                    $("#PnlGestionFormatos").hide();

                    LoadSwalConfirm('success', 'Proceso',
					'Registro almacenado correctamente. ¿Desea editar el diseño del formato?',
					'btn btn-success',
					'Aceptar',
					'btn btn-light',
					'Cancelar',
					$rootScope.OpenReportDesigner, CodigoFormatoGlobal);
                }

            }, function (response) {
                $('#txtStrIdFormato').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridFormatos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoFormato = function () {
        limpiarFormato();
        Proceso = "Nuevo";
        $('input[accesskey="IntIdFormato"]').attr('id', 'txtIntIdFormato');
        setTimeout(function () {
            $('#txtIntIdFormato').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarFormato = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoFormatoGlobal = data.IdSeguridad;
        //Datos_ByteFormatoWeb = data.ByteFormatoWeb;

        $("#txtFormato_Id").dxNumberBox({ value: data.IntIdFormato, disabled: true });
        $("#txtFormato_Descripcion").dxTextBox({ value: data.StrNombre, disabled: solo_ver });
        $("#txtFormato_TipoFormato").dxLookup({ value: (data.IntTipo != null) ? data.IntTipo.toString() : null, disabled: solo_ver });
        $("#txtFormatosNet_ImprimeAnexo").dxCheckBox({ value: data.BitImprimeCartera, disabled: solo_ver });

        if (data.BitImprimeCartera == true) {
            $("#txtFormato_TipoAnexo").dxLookup({ value: data.IntTipoCartera.toString(), disabled: solo_ver });
            $("#DivTipoAnexoFormato").show();
        }
        else {
            $("#txtFormato_TipoAnexo").dxLookup({ value: null, disabled: solo_ver });
            $("#DivTipoAnexoFormato").hide();
        }

        $("#txtFormato_TransaccionPrueba").dxLookup({ disabled: solo_ver });
        $("#txtFormato_DocumentoPrueba").dxTextBox({ disabled: solo_ver });

        Proceso = "Editar";
        envia_foco_al_siguiente_campo(1);


        $("#BtnGuardarFormato").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        $("#BtnImportarFormato").dxButton({ disabled: solo_ver });
        $("#BtnExportarFormato").dxButton({ disabled: solo_ver });
        $("#BtnEditarFormato").dxButton({ disabled: solo_ver });

    }

    limpiarFormato = function () {

        $("#txtFormato_Id").dxNumberBox({ value: null, disabled: false }).dxValidator({ validationRules: [] });
        $("#txtFormato_Descripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtFormato_TipoFormato").dxLookup({ value: null, disabled: false }).dxValidator({ validationRules: [] });
        $("#txtFormatosNet_ImprimeAnexo").dxCheckBox({ value: false, disabled: false });
        $("#txtFormato_TipoAnexo").dxLookup({ value: null, disabled: false });
        $("#DivTipoAnexoFormato").hide();

        $("#txtFormato_TransaccionPrueba").dxLookup({ value: null, disabled: false });
        $("#txtFormato_DocumentoPrueba").dxTextBox({ value: null, disabled: false });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarFormato").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        $("#BtnImportarFormato").dxButton({ disabled: false });
        $("#BtnExportarFormato").dxButton({ disabled: false });
        $("#BtnEditarFormato").dxButton({ disabled: false });

    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoFormatoGlobal != undefined && CodigoFormatoGlobal != "") {
                AlmacenFormatos.byKey(CodigoFormatoGlobal)
					.done(function (data) {
					    $("#PnlGridFormatos").hide();
					    $("#PnlGestionFormatos").show();
					    $rootScope.editarFormato(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }
    });

    $scope.TeclaEnterTipoFormato = function (Codigo) {

        $("#PnlFormato_TransaccionPrueba").hide();
        $("#PnlFormato_DocumentoPrueba").hide();
        $("#PnlFormato_divider").hide();


        if (Codigo == 1) {
            $("#txtFormatosNet_ImprimeAnexo").dxCheckBox({ visible: true, tabIndex: 4 });
        } else {
            $("#txtFormatosNet_ImprimeAnexo").dxCheckBox({ visible: false, value: false, tabIndex: -1 });
        }

        if (Codigo == 1 || Codigo == 2 || Codigo == 3 || Codigo == 18) {
            $("#PnlFormato_TransaccionPrueba").show();
            $("#PnlFormato_DocumentoPrueba").show();
            $("#PnlFormato_divider").show();

            $("#txtFormato_TransaccionPrueba").dxLookup({ label: "Transacción" }),
			$("#txtFormato_DocumentoPrueba").dxTextBox({ label: "Documento" }),

			SrvTransacciones.ObtenerSinPermiso().then(function (data) {
			    $('#txtFormato_TransaccionPrueba').dxLookup({ dataSource: data });
			});
        }

        else if (Codigo == 4) {
            $("#PnlFormato_TransaccionPrueba").show();
            $("#PnlFormato_DocumentoPrueba").show();
            $("#PnlFormato_divider").show();


            $("#txtFormato_TransaccionPrueba").dxLookup({ label: "Comprobante" }),
		    $("#txtFormato_DocumentoPrueba").dxTextBox({ label: "Documento" }),

			SrvComprobantes.ObtenerSinPermiso().then(function (data) {
			    $('#txtFormato_TransaccionPrueba').dxLookup({ dataSource: data });
			});
        }

        else if (Codigo == 5 || Codigo == 10 || Codigo == 11 || Codigo == 13 || Codigo == 14 || Codigo == 16 || Codigo == 17) {
            $("#PnlFormato_TransaccionPrueba").show();
            $("#PnlFormato_divider").show();
            $("#txtFormato_TransaccionPrueba").dxLookup({ label: "Empleado" }),

			SrvEmpleados.ObtenerSinPermiso().then(function (data) {
			    $('#txtFormato_TransaccionPrueba').dxLookup({ dataSource: data });
			});
        }

    }

    $rootScope.OpenReportDesigner = function (IdSeguridad) {
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
            headers:
			{
			    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
			},
            success: function (datos) {
                OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportDesignerWeb.aspx", {
                    auth: JSON.stringify(datos),
                    datos_formato: IdSeguridad,
                    url_retorno: window.location,
                    trx_prueba: Datos_DatoPrueba,
                    doc_prueba: Datos_DocumentoPrueba,
                });
            }
        });

    }

    function DownloadXmlFormato() {


        if (CodigoFormatoGlobal == undefined) {
            LoadSwalBasic('warning', 'Notificación', 'No se encontró un formato para exportar.', 'btn btn-warning', 'Aceptar');
        } else {
            SrvFormatosNet.ConsultarFormatoXml(CodigoFormatoGlobal).then(function (data) {

                var nombre_archivo = "Prueba " + CodigoFormatoGlobal + ".xml";

                var pom = document.createElement('a');
                pom.setAttribute('href', 'data:text/plain;charset=utf-8,' + encodeURIComponent(data));
                pom.setAttribute('download', nombre_archivo);

                if (document.createEvent) {
                    var event = document.createEvent('MouseEvents');
                    event.initEvent('click', true, true);
                    pom.dispatchEvent(event);
                }
                else {
                    pom.click();
                }
            }, function errorCallback(response) {
                $('#wait').hide();
                LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
            });
        }



    }

});

function CargarCamposPrueba() {
    angular.element('#GestionFormatosController').scope().TeclaEnterTipoFormato(Datos_TipoFormato);
}