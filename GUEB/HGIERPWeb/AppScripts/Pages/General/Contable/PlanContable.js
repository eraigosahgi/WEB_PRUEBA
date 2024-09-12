var opcion_permiso = 10153;
var PlanContable = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var ObjPlanContable = [];
var modo_contable = 0;

var CodigoPlanContableGlobal;
var GrupoValidarPlanContableGestion = "GrupoValidarPlanContableGestion";

PlanContable_Storage = [];
AlmacenPlanContable = new DevExpress.data.ArrayStore({
    key: "IdCuenta",
    data: PlanContable_Storage
});

//var
//	Datos_IdCuenta = "",
//	Datos_Descripcion = "",
//	Datos_Tercero = 0,
//	Datos_SaldoTercero = 0,
//	Datos_Referencia = 0,
//	Datos_SaldoRef = 0,
//	Datos_Base = 0,
//	Datos_Porcentaje = 0,
//	Datos_Activa = 0

app.controller('PlanContableConsultaController', function PlanContableConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvPlanContable) {

    $rootScope.obtenerPlanContable = function () {
        PlanContable_Storage = [];
        AlmacenPlanContable = new DevExpress.data.ArrayStore({
            key: "IdCuenta",
            data: PlanContable_Storage
        });
        SrvPlanContable.Obtener().then(function (response) {
            $rootScope.consultarPlanContable(response);
        });
    }

    $rootScope.obtenerPlanContable();

    $scope.CodigoPlanContable;

    //Consultar PlanContable
    $rootScope.consultarPlanContable = function (data) {
        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        PlanContable = data.Datos;

        //Obtengo el Modo contable para nombrar la pagina
        if (PlanContable[0].Modo == 0) {
            $('#lbltituloPagina').text("Plan Contable PCGA");
        } else {
            $('#lbltituloPagina').text("Plan Contable NIIF");
            modo_contable = 1;
        }

        $rootScope.cargarPlanContable(PlanContable);
        //console.log(PlanContable);
        $("#gridPlanContable").dxDataGrid({
            dataSource: {
                store: AlmacenPlanContable,
                reshapeOnPush: true
            },
            "export": {
                enabled: true,
                fileName: "PlanContable",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IdCuenta",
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
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            $rootScope.obtenerPlanContable();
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
				            PlanContableIrAGestion();
				            $rootScope.NuevaCuenta();
				        }
				    }
				});
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoPlanContableGlobal = e.row.key;
                } catch (e) {
                    $("#gridPlanContable").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			{
			    caption: "Gestión",
			    width: 100,
			    showInColumnChooser: false,
			    cellTemplate: function (container, options) {

			        //Agregar = options.data.Permiso.Ingresar;

			        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			        $("<div style='text-align: center;'>")
                        .append(
                            $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Ver" },
                                onClick: function () {
                                    PlanContableIrAGestion();
                                    $rootScope.editarCuenta(options.data, true);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        )
						.append(
							$("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    onClick: function () {
							        PlanContableIrAGestion();
							        $rootScope.editarCuenta(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        onClick: function () {
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdCuenta + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCuenta, options.data.IdCuenta);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					//.append(
					//		$("<a style='display: inline-block; text-decoration: none; margin-right:10px; visibility:true;' class='dx-link dx-link-delete dx-icon-copy'></a>&nbsp;&nbsp;").dxButton({
					//			onClick: function () {

					//				swal.fire({
					//					title: 'Nueva Cuenta',
					//					text: 'Por favor ingrese el código para el nuevo registro.',
					//					input: 'text',
					//					showCancelButton: true,
					//					inputClass: 'form-control',
					//					confirmButtonClass: 'btn btn-warning',
					//					confirmButtonText: 'Aceptar',
					//					cancelButtonClass: 'btn btn-light',
					//					cancelButtonText: 'Cerrar',
					//					inputValidator: function (value) {
					//						return !value && 'El código es requerido.'
					//					}
					//				}).then(function (result) {
					//					if (result.value) {
					//						CopiarPlanContable(options.data, result.value);
					//					} else {
					//						swal.close
					//					}
					//				});
					//			}
					//		}).removeClass("dx-button dx-button-normal dx-widget")
					//)

						.append($(""))
						.appendTo(container);
			    }
			},
			{
			    dataField: "IdCuenta",
			    caption: "Código",
			    dataType: "string",
			    width: "10%"
			}, {
			    caption: "Descripción",
			    dataField: "Descripcion",
			    dataType: "string"
			}, {
			    caption: "Equivalente",
			    dataField: "CuentaEQ",
			    dataType: "string"
			},
			 {
			     caption: "Tercero",
			     dataField: "Tercero",
			     width: "10%",
			     alignment: "center",
			     cellTemplate: function (container, options) {
			         Documento_Indice++;
			         $('<div ></div>').dxCheckBox({
			             value: options.data.Tercero,
			             readOnly: true,
			         }).appendTo(container);
			     }
			 },
				{
				    caption: "Saldo Tercero",
				    dataField: "SaldoTercero",
				    visible: false,
				    width: "10%",
				    alignment: "center",
				    cellTemplate: function (container, options) {
				        Documento_Indice++;
				        $('<div ></div>').dxCheckBox({
				            value: options.data.SaldoTercero,
				            readOnly: true,
				        }).appendTo(container);
				    }
				},
				{
				    caption: "Referencia",
				    dataField: "Referencia",
				    width: "10%",
				    alignment: "center",
				    cellTemplate: function (container, options) {
				        Documento_Indice++;
				        $('<div ></div>').dxCheckBox({
				            value: options.data.Referencia,
				            readOnly: true,
				        }).appendTo(container);
				    }
				},
				{
				    caption: "Saldo Referencia",
				    dataField: "SaldoRef",
				    visible: false,
				    width: "10%",
				    alignment: "center",
				    cellTemplate: function (container, options) {
				        Documento_Indice++;
				        $('<div ></div>').dxCheckBox({
				            value: options.data.SaldoRef,
				            readOnly: true,
				        }).appendTo(container);
				    }
				},
				{
				    caption: "Base",
				    dataField: "Base",
				    width: "10%",
				    alignment: "center",
				    cellTemplate: function (container, options) {
				        Documento_Indice++;
				        $('<div ></div>').dxCheckBox({
				            value: options.data.Base,
				            readOnly: true,
				        }).appendTo(container);
				    }
				},
				{
				    caption: "Porcentaje Base",
				    dataField: "Porcentaje",
				    format: {
				        type: "percent",
				        precision: ptro_gen_porcentaje_decimales,
				    },
				},
				{
				    caption: "Cuenta Activa",
				    dataField: "Estado",
				    width: "10%",
				    alignment: "center",
				    cellTemplate: function (container, options) {
				        Documento_Indice++;
				        $('<div ></div>').dxCheckBox({
				            value: options.data.Estado,
				            readOnly: true,
				        }).appendTo(container);
				    }
				},

            ]
        });
        $("#gridPlanContable").dxDataGrid("instance").refresh();

    }

    //Eliminar Cuenta
    $rootScope.EliminarCuenta = function (PlanContable) {
        SrvPlanContable.Eliminar(PlanContable, modo_contable).then(function (data) {
            AlmacenPlanContable.push([{
                type: "remove",
                key: PlanContable
            }]);

            DevExpress.ui.notify("Registro Eliminado con exito", 'success', 3000);
        });
    }

    //Carga los Datos al array
    $rootScope.cargarPlanContable = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                PlanContable_Storage = d;
                AlmacenPlanContable.push([{ type: "insert", data: PlanContable_Storage }]);
            });
        }
    }

});

app.controller('PlanContableGestionController', function PlanContableGestionController($scope, $rootScope, $routeParams, $location, SrvComboTabla, SrvListaGenerica, SrvPlanContable) {

    var Datos_IdCuenta,
		Datos_Descripcion,
		Datos_Tercero,
		Datos_Docref,
		Datos_Base,
		Datos_PorcentajeBase,
		Datos_SaldoTercero,
		Datos_SaldoRef,
		Datos_CuentaEqui,
		Datos_CuentaActiva,
		Datos_Modo,
		Proceso = "Nuevo";

    var ValidarGestionPlanContable = "ValidarGestionPlanContable";
    $("#summary_PlanContable").dxValidationSummary({
        validationGroup: ValidarGestionPlanContable
    });

    $("#summary_PlanContable").dxValidationSummary({ validationGroup: GrupoValidarPlanContableGestion });

    // Código
    $("#TxtPlanContable_Codigo").dxTextBox({
        label: "Código",
        tabIndex: opcion_permiso + 999,
        name: "controlTxtPlanContable_Codigo",
        accessKey: "IdCuenta",
        inputAttr: {
            id: "TxtPlanContable_Codigo_Cursor",
        },
        onValueChanged: function (data) {
            Datos_IdCuenta = data.value;

            // Validar campo vacío
            if (Datos_IdCuenta == '' || Datos_IdCuenta == null || Datos_IdCuenta.length > 50) {
                $('#TxtPlanContable_Codigo').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarPlanContableGestion,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        },
        onFocusOut: function (data) {
            if (Proceso == "Nuevo" && Datos_IdCuenta != undefined) {
                var longitud = Datos_IdCuenta.length;
                if (longitud > 2) {
                    var cuenta_padre = Datos_IdCuenta.substring(0, (longitud - 2));
                    var existe_padre = 0;
                    PlanContable.forEach(function (d) {
                        if (d.IdCuenta == cuenta_padre) {
                            existe_padre = 1;
                        }
                    });
                    if (existe_padre == 0) {
                        Datos_IdCuenta = "";
                        $("#TxtPlanContable_Codigo_Cursor").focus();
                        LoadSwalBasic('error', 'Notificación', "Cuenta nivel superior no existe.", 'btn btn-danger', 'Aceptar');
                    }
                }

                //MaestroExiste(AlmacenPlanContable, "IdCuenta", "Descripcion", data.component._changedValue);
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarPlanContableGestion,
        validationRules: [
			{
			    type: "required",
			    message: "Código requerido."
			}, {
			    type: "stringLength",
			    max: 50,
			    min: 1,
			    message: "Código permite máximo 50 caracteres."
			}
        ]
    });

    // Descripción
    $("#TxtPlanContable_Descripcion").dxTextBox({
        label: "Descripción",
        tabIndex: opcion_permiso + 1000,
        name: "controlTxtPlanContable_Descripcion",
        onValueChanged: function (data) {
            Datos_Descripcion = data.value;

            // Validar campo vacío
            if (Datos_Descripcion == '' || Datos_Descripcion == null || Datos_Descripcion.length > 100) {
                $('#TxtPlanContable_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarPlanContableGestion,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida'
                    },
                    {
                        type: "stringLength",
                        max: 100,
                        min: 1,
                        message: "La descripción permite máximo 100 caracteres."
                    }
                    ]
                });
            }
        },
        onKeyDown: function (data) {
            if (data.event.keyCode == "13") {
                CambiarTab("General");
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarPlanContableGestion,
        validationRules: [
			{
			    type: "required",
			    message: "Descripción requerida."
			}, {
			    type: "stringLength",
			    max: 100,
			    min: 1,
			    message: "La descripción permite máximo 100 caracteres."
			}
        ]
    });

    /*PESTAÑA GENERAL*/
    // Tercero
    $("#TxtPlancontable_Tercero").dxCheckBox({
        tabIndex: opcion_permiso + 1001,
        text: 'Tercero',
        onValueChanged: function (data) {
            Datos_Tercero = (data.value == true || data.value == "1") ? 1 : 0;
        }
    });

    $("#TxtPlancontable_DocRef").dxCheckBox({
        tabIndex: opcion_permiso + 1002,
        text: 'Doc Ref',
        onValueChanged: function (data) {
            Datos_Docref = (data.value == true || data.value == "1") ? 1 : 0;
        }
    });

    $("#TxtPlancontable_Base").dxCheckBox({
        tabIndex: opcion_permiso + 1003,
        text: 'Base',
        onValueChanged: function (data) {
            Datos_Base = (data.value == true || data.value == "1") ? 1 : 0;
        }
    });

    $("#TxtPlancontable_PorcentajeBase").dxNumberBox({
        label: "Porcentaje base",
        tabIndex: opcion_permiso + 1008,
        value: 0,
        max: 100,
        min: 0,
        inputAttr: {
            style: "text-align: right;",
        },
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            Datos_PorcentajeBase = data.value;
        }
    });

    $("#TxtPlancontable_SaldoTercero").dxCheckBox({
        tabIndex: opcion_permiso + 1004,
        text: 'SaldoTercero',
        onValueChanged: function (data) {
            Datos_SaldoTercero = (data.value == true || data.value == "1") ? 1 : 0;
        }
    });

    $("#TxtPlancontable_SaldoRef").dxCheckBox({
        tabIndex: opcion_permiso + 1005,
        text: 'SaldoRef',
        onValueChanged: function (data) {
            Datos_SaldoRef = (data.value == true || data.value == "1") ? 1 : 0;
        }
    });

    // Estado
    $("#TxtPlancontable_Estado").dxCheckBox({
        tabIndex: opcion_permiso + 1006,
        text: 'Cuenta activa',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_CuentaActiva = data.value;
        }
    });

    // Cuenta equivalente
    CargarListaLookup("api/PlanContable/ConsultarCuentaEquivalenteNew?cuenta_movimiento=false&valida_permiso=false", "TxtPlancontable_CuentaEQ", "", "IdCuenta", "Descripcion", opcion_permiso + 1008);
    $("#TxtPlancontable_CuentaEQ").dxLookup({
        label: "Cuenta equivalente",
        tabIndex: opcion_permiso + 1007,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_CuentaEqui = e.value;
        },
        onClosed: function (data) {
            var index = $("#TxtPlancontable_CuentaEQ").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    });


    //Botón guardar
    $("#BtnGuardarPlanContable").dxButton({
        tabIndex: opcion_permiso + 1009,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarPlanContableGestion,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_IdCuenta == '' || Datos_IdCuenta == null) {
                $('#TxtPlanContable_Codigo').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarPlanContableGestion,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Descripcion == '' || Datos_Descripcion == null) {
                $('#TxtPlanContable_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarPlanContableGestion,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida'
                    },
                    {
                        type: "stringLength",
                        max: 100,
                        min: 1,
                        message: "La descripción permite máximo 100 caracteres."
                    }
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarPlanContable();
            }
        }

    });

    //Guardar PlanContable
    function GuardarPlanContable() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjPlanContable = ({
                IdCuenta: Datos_IdCuenta,
                Descripcion: Datos_Descripcion,
                Tercero: Datos_Tercero,
                Referencia: Datos_Docref,
                Base: Datos_Base,
                Porcentaje: Datos_PorcentajeBase,
                SaldoTercero: Datos_SaldoTercero,
                SaldoRef: Datos_SaldoRef,
                CuentaEQ: Datos_CuentaEqui,
                Estado: Datos_CuentaActiva,
                Modo: modo_contable
            });

            var existe_plancontable = MaestroExiste(AlmacenPlanContable, "IdCuenta", "Descripcion", Datos_IdCuenta.toString());

            if (!existe_plancontable) {
                SrvPlanContable.Guardar(ObjPlanContable).then(function (data) {
                    data = data.Datos;
                    var NuevaCuenta = [{
                        IdCuenta: data.IdCuenta,
                        Descripcion: data.Descripcion,
                        Tercero: data.Tercero,
                        Referencia: data.DocRef,
                        Base: data.Base,
                        Porcentaje: data.Porcentaje,
                        SaldoTercero: data.SaldoTercero,
                        SaldoRef: data.SaldoDocRef,
                        CuentaEQ: data.CuentaEQ,
                        Estado: Datos_CuentaActiva,
                        Modo: modo_contable
                    }];
                    //CodigoCuentaGlobal = data.IdCuenta;
                    //$rootScope.cargarCuenta(NuevaCuenta);

                    $rootScope.obtenerPlanContable();
                    FocoRegistro(data.IdCuenta);

                    $("#gridPlanContable").dxDataGrid("instance").refresh();
                    $("#gridPlanContable").dxDataGrid("instance").focus();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);


                    PlanContableIrAConsulta();
                    limpiarCuenta();
                }, function (response) {
                    $('#TxtPlanContable_Codigo_Cursor').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjPlanContable = ({
                IdCuenta: Datos_IdCuenta,
                Descripcion: Datos_Descripcion,
                Tercero: Datos_Tercero,
                Referencia: Datos_Docref,
                Base: Datos_Base,
                Porcentaje: Datos_PorcentajeBase,
                SaldoTercero: Datos_SaldoTercero,
                SaldoRef: Datos_SaldoRef,
                CuentaEQ: Datos_CuentaEqui,
                Estado: Datos_CuentaActiva,
                Modo: modo_contable
            });

            SrvPlanContable.Editar(ObjPlanContable, CodigoCuentaGlobal).then(function (data) {
                data = data.Datos;
                var CuentaActualizada = {
                    IdCuenta: data.IdCuenta,
                    Descripcion: data.Descripcion,
                    Tercero: data.Tercero,
                    Referencia: data.Datos_Referencia,
                    Base: data.Base,
                    Porcentaje: data.Porcentaje,
                    SaldoTercero: data.SaldoTercero,
                    SaldoRef: data.SaldoDocRef,
                    CuentaEQ: data.CuentaEQ,
                    Estado: Datos_CuentaActiva,
                    Modo: modo_contable
                };

                /*
				//Validamos si cambio la clave primaria del Maestro
				if (data.IdCuenta != CodigoCuentaGlobal) {

					//Eliminamos la TarifaIva
					AlmacenPlanContable.push([{
						type: "remove",
						key: CodigoCuentaGlobal
					}]);
					//Se carga nuevamente la TarifaIva					
					$rootScope.cargarPlancontable([CuentaActualizada]);
				} else {
					//Si solo cambio datos del maestro, entonces solo hacemos update
					AlmacenPlanContable.push([{
						type: "update",
						key: CodigoCuentaGlobal,
						data: CuentaActualizada
					}]);
				}
				CuentaActualizada = data.IdCuenta;
				*/
                $rootScope.obtenerPlanContable();
                FocoRegistro(data.IdCuenta);

                $("#gridPlanContable").dxDataGrid("instance").refresh();
                $("#gridPlanContable").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);


                PlanContableIrAConsulta();
                limpiarCuenta();
            }, function (response) {
                $('#TxtPlanContable_Codigo').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridPlanContable").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.NuevaCuenta = function () {
        limpiarCuenta();

        Proceso = "Nuevo";
        //$('input[accesskey="Codigo"]').attr('id', 'TxtPlanContable_Codigo');
        setTimeout(function () {
            $('#TxtPlanContable_Codigo_Cursor').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarCuenta = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoCuentaGlobal = data.IdCuenta;

        Proceso = "Editar";
        $("#TxtPlanContable_Codigo").dxTextBox({ value: data.IdCuenta, disabled: true });
        $("#TxtPlanContable_Descripcion").dxTextBox({ value: data.Descripcion, disabled: solo_ver });
        $("#TxtPlancontable_Tercero").dxCheckBox({ value: data.Tercero, disabled: solo_ver });
        $("#TxtPlancontable_DocRef").dxCheckBox({ value: data.Referencia, disabled: solo_ver });
        $("#TxtPlancontable_Base").dxCheckBox({ value: data.Base, disabled: solo_ver });
        $("#TxtPlancontable_SaldoTercero").dxCheckBox({ value: data.SaldoTercero, disabled: solo_ver });
        $("#TxtPlancontable_SaldoRef").dxCheckBox({ value: data.SaldoRef, disabled: solo_ver });
        $("#TxtPlancontable_PorcentajeBase").dxNumberBox({ value: data.Porcentaje, disabled: solo_ver });
        $("#TxtPlancontable_Estado").dxCheckBox({ value: data.Estado, disabled: solo_ver });
        $("#TxtPlancontable_CuentaEQ").dxLookup({ value: data.CuentaEQ, disabled: solo_ver });

        Proceso = "Editar";
        //$('input[accesskey="Codigo"]').attr('id', 'TxtPlanContable_Codigo');
        setTimeout(function () {
            //$('#TxtPlanContable_Codigo_Cursor').focus();
            //Enviamos el foco a la descripción del registro
            $('input[name="controlTxtPlanContable_Descripcion"]').focus();
        }, 500);

        $("#BtnGuardarPlanContable").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    limpiarCuenta = function () {
        $("#TxtPlanContable_Codigo").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#TxtPlanContable_Descripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#TxtPlancontable_Tercero").dxCheckBox({ value: 0, disabled: false });
        $("#TxtPlancontable_DocRef").dxCheckBox({ value: 0, disabled: false });
        $("#TxtPlancontable_Base").dxCheckBox({ value: 0, disabled: false });
        $("#TxtPlancontable_SaldoTercero").dxCheckBox({ value: 0, disabled: false });
        $("#TxtPlancontable_SaldoRef").dxCheckBox({ value: 0, disabled: false });
        $("#TxtPlancontable_PorcentajeBase").dxNumberBox({ value: "0", disabled: false });
        $("#TxtPlancontable_Estado").dxCheckBox({ value: 1, disabled: false });
        $("#TxtPlancontable_CuentaEQ").dxLookup({ value: "0", disabled: false });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarPlanContable").dxButton({
            visible: true
        });
    }

    $("#BtnCancelarPlanContable").dxButton({
        tabIndex: 5,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            Proceso = "Nuevo";
            PlanContableIrAConsulta();
        }
    });

})

function ConstruirObjeto(data) {

    var CuentaActualizada = {

        //General
        Codigo: data.Codigo,
        Descripcion: data.Descripcion,
        Tercero: data.Tercero,
        Referencia: data.DocRef,
        Base: data.Base,
        Porcentaje: data.Porcentaje,
        SaldoTercero: data.SaldoTercero,
        SaldoRef: data.SaldoDocRef,
        CuentaEQ: data.CuentaEQ,
        Estado: data.Estado,
        Permiso: {
            Agregar: Agregar,
            Editar: Editar,
            Eliminar: Eliminar
        }
    }

    return CuentaActualizada;
}

function PlanContableIrAConsulta() {
    $("#PnlGridPlanContable").show();
    $("#PnlGestionPlanContable").hide();
}

function PlanContableIrAGestion() {
    $("#PnlGridPlanContable").hide();
    $("#PnlGestionPlanContable").show();
}
