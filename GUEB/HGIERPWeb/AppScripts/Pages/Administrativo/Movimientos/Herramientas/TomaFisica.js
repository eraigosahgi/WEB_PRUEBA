var Agregar = false;
var Editar = false;
var Eliminar = false;



TomaFisica_Storage = [];
AlmacenTomaFisica = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: TomaFisica_Storage
});

var
Datos_TomaFisica_Bodega,
Datos_TomaFisica_Fisico,
Datos_TomaFisica_Producto,
Datos_TomaFisica_Precio1


var detalle_toma_fisica_en_blanco = {
    habilitar_documento: true,
    detalles: [{
        "StrProducto": "",
        "IntFisico": 0,
        "StrObservaciones": "",
        "IntImprimir": 0,
        "IdSeguridad": ""
    }]
};

app.controller('TomaFisicaController', function TomaFisicaController($scope, $rootScope, $location, SrvComboTabla, SrvTomaFisica, SrvBodegas) {

    $('#lbltituloPagina').text("Toma Fisica");
    $('#lblRutaPagina').text("TomaFisica");


    var ValidarGestionTomaFisica = "ValidarGestionTomaFisica";
    $("#summary_Toma_Fisica").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTomaFisica
	});


    //Campos
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Bodega",
        Nombre: 'TomaFisica_Bodega',
        urlapi2: '/api/Bodegas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Seguridad: "IdSeguridad",
        Nombre_Function: "TeclaEnterTomaFisico_Bodegas();",
        Nombre_Function: "CrearNuevoDetalle();",
        Grupo_Validacion: "ValidarGestionTomaFisica"
    }
).then(function (Datos) {
    $scope.TxtTomaFisica_Bodega = Datos;
    setTimeout(function () {
        $("#txt_filtro_TomaFisica_Bodega").focus();
    }, 1000)
});



    $("#TomaFisica_Cantidad").dxNumberBox({
        tabIndex: 1,
        name: "Cantidad",
        onValueChanged: function (data) {
            Datos_TomaFisica_Cantidad = data.value;
            //Concatenar();
        }
    });


    $("#BtnCargar").dxButton({
        tabIndex: 4,
        icon: 'search',
        text: "Cargar",
        type: "danger",
        validationGroup: ValidarGestionTomaFisica,
        onClick: function (e) {
            SrvTomaFisica.ObtenerBodega(txt_hgi_TomaFisica_Bodega).then(function (response) {
                ObtenerBodega(response.Datos);
            });

            var filtros = {

                bodega: (txt_hgi_TomaFisica_Bodega == undefined || txt_hgi_TomaFisica_Bodega == "") ? "" : txt_hgi_TomaFisica_Bodega
            };
        }

    });


    $("#BtnImportar").dxButton({
        //tabIndex: 3,
        icon: 'arrowdown',
        text: "Importar",
        type: "normal",
        onClick: function (e) {
            $('#InputImportarTomaFisica').trigger('click');
        }

    });




    $("#TomaFisica_Producto").dxTextBox({
        tabIndex: 2,
        readOnly: true,
        name: "controlTomaFisica_Producto",
        onValueChanged: function (data) {
            Datos_TomaFisica_Producto = data.value;
        }
    });


    $("#TomaFisica_Precio1").dxNumberBox({
        tabIndex: 3,
        //format: "#,##0.00",
        readOnly: true,
        name: "controlTomaFisica_Precio1",
        onValueChanged: function (data) {
            Datos_TomaFisica_Precio1 = data.value;
        }
    });


    $("#BtnEliminar").dxButton({
        text: "Eliminar",
        icon: "close",
        type: "default",
        validationGroup: ValidarGestionTomaFisica,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {

                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTomaFisica, txt_hgi_TomaFisica_Bodega);
            }

        }

    });


    ////Eliminar Toma Fisica
    $rootScope.EliminarTomaFisica = function (TomaFisica) {
        SrvTomaFisica.Eliminar(TomaFisica).then(function (datos) {
            AlmacenTomaFisica.push([{
                type: "remove",
                key: TomaFisica
            }]);

            ObtenerBodega(false);

            $('#TomaFisica_Producto').dxTextBox({ value: "" });
            $("#TomaFisica_Precio1").dxNumberBox({ value: 0 });

        });
    }


    GuardarTomaFisica = function (data, index) {

        console.log("Datos de la toma Fisica: ", data);
        var ObjTomaFisica = ({

            IntBodega: txt_hgi_TomaFisica_Bodega,
            StrProducto: data.StrProducto,
            IntFisico: data.IntFisico,
            StrObservaciones: data.StrObservaciones,
            IntImprimir: data.IntImprimir,

        });

        SrvTomaFisica.Guardar(ObjTomaFisica).then(function (data) {

            var nuevaTomaFisica = [
                {

                    IntBodega: data.IntBodega,
                    StrProducto: data.StrProducto,
                    IntFisico: data.IntFisico,
                    StrObservaciones: data.StrObservaciones,
                    IntImprimir: data.IntImprimir,


                }];

            LoadSwalBasic('success', 'Notificación', 'Registro ingresado', 'btn btn-success', 'Aceptar');

            Detalle_actualizado_Toma_Fisica(index);
            //CrearNuevoDetalle(detalle_toma_fisica_en_blanco.detalles);

            SrvTomaFisica.ObtenerBodega(txt_hgi_TomaFisica_Bodega).then(function (response) {
                ObtenerBodega(response.Datos);

            });
        });




    }

    ObtenerBodega("");

    function ObtenerBodega(data) {

        TomaFisica_Storage = [];



        if (data == undefined || data == "") {
            documento_productos = detalle_toma_fisica_en_blanco.detalles;
        } else {
            documento_productos = data;
        }

        AlmacenTomaFisica = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: documento_productos
        });
        consecutivoProducto = 0;

        $("#gridTomaFisica").dxDataGrid({
            dataSource: {
                store: AlmacenTomaFisica,
                reshapeOnPush: true
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            paging: {
                pageSize: 1000
            },
            scrolling: {
                mode: "virtual"
            },
            onFocusedCellChanging: function (e) {
                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;
                if (registro_anterior != registro_actual) {
                    if (registro_anterior > 0) {

                        try {
                            var datos = $("#txtDocumento_Detalle_Boton_" + registro_anterior);
                            if (datos[0].accessKey == "si") {
                                ActualizarDocumentoDetalle(e.rows[e.prevRowIndex].data, registro_anterior);
                            }
                        } catch (e) {
                        }
                    }
                }
            },
            onContentReady: function (e) {

                $("input[type=text]").focus(function () {
                    this.select();
                });
                //Texto seleccionado al tener Foco
                $("input[type=number]").focus(function () {
                    this.select();
                });
                $('#gridTomaFisica tr td').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        var dato = data.target;
                        var control = dato.querySelector('.dx-texteditor-input');
                        if (control != null) {
                            setTimeout(function () {
                                $('#' + control.id).focus();
                            }, 100);
                        } else {
                            control = dato.querySelector('input');
                            if (control != null) {
                                setTimeout(function () {
                                    $("input[name=" + control.name + "]").parent().focus()
                                }, 100);
                            }
                        }
                    }
                });
            },
            allowColumnResizing: true,
            columns: [
            //Consecutivo
            {

                width: "3%",
                visible: true,
                allowFiltering: false,
                allowSorting: false,

                cellTemplate: function (container, options) {
                    consecutivoProducto = (options.row.rowIndex + 1);
                    $('<div style=\"width: "100%"\">')
                        .append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%;" >' + (options.row.rowIndex + 1) + '</label>'))
                        .appendTo(container);
                },
            },
            ////Botón Eliminar
            //{
            //    caption: "",
            //    width: "3%",
            //    cellTemplate: function (container, options) {

            //        Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";

            //        $("<div>")
            //        .append(
            //                $('<a style="display: inline-block; visibility:' + Eliminar + '; margin-top:10px;" title="Eliminar Producto" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
            //                    onClick: function () {
            //                        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetalle, options.data.IdSeguridad);
            //                    }
            //                }).removeClass("dx-button dx-button-normal dx-widget")
            //        )
            //            .append($(""))
            //            .appendTo(container);
            //    }
            //},
            {
                caption: "",
                dataField: "IdSeguridad",
                width: "0.1%",
                visible: true,
                cellTemplate: function (container, options) {
                    $('<hidden>')
                        .append($('<hidden  id="txtIdSeguridad_' + consecutivoProducto + '">' + options.data.IdSeguridad + '</hidden>'))
                        .appendTo(container);
                },
            },
            {
                caption: "Producto",
                dataField: "StrProducto",
                width: "15%",
                allowFiltering: false,
                allowSorting: false,
                //disabled: !data.habilitar_documento,
                cellTemplate: function (container, options) {
                    Documento_Indice++;
                    $('<div id="txtDocumento_Detalle_Producto_' + consecutivoProducto + '"></div>').dxTextBox({

                        value: options.data.StrProducto,
                        name: "txtDocumento_Detalle_Producto_" + consecutivoProducto,
                        //disabled: !data.habilitar_documento,
                        inputAttr: {
                            id: "txtDocumento_Detalle_Producto_cursor_" + consecutivoProducto,
                        },
                        tabIndex: Documento_Indice,
                        accessKey: "codigo_producto",

                        onValueChanged: function (data) {
                            indice = options.row.rowIndex + 1;
                            detalle = options.data;
                            detalle.StrProducto = data.value;
                            ValidarCodigo(indice);
                            if ($('#txtDocumento_Detalle_Descripcion_' + indice).text() != "") {
                                //ActualizarDocumentoDetalle(detalle);
                                Detalle_Pendiente_Por_Actualizar_Toma_Fisica(options.row.rowIndex + 1);
                            }
                        },
                        onFocusOut: function (data) {
                            if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                ValidarCodigo(options.row.rowIndex + 1);
                            }

                        },
                        onKeyDown: function (data) {
                            if (data.event.key == "F4") {
                                documento_detalle_activo = options.data;
                                AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "");
                            }
                        },
                        buttons: [{
                            name: "BtnDocumento_Detalle_Producto_" + consecutivoProducto,
                            location: "after",
                            options: {
                                icon: "search",
                                onClick: function () {
                                    AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "Boton");
                                }
                            }
                        }]


                    }).dxValidator({
                        validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                        validationRules: [
                        {
                            type: "required",
                            min: configuracion_transaccion_documento.det_Fisico_minima,
                            message: "La Fisico minima es " + configuracion_transaccion_documento.det_Fisico_minima
                        },
                         {
                             type: "stringLength",
                             max: 50,
                             message: "Producto invalido"
                         }]
                    }).appendTo(container);
                }
            },
            //Fisico
            {
                caption: "Fisico",
                dataField: "IntFisico",
                width: "9%",
                format: "#,##0.00",
                allowFiltering: false,
                allowSorting: false,
                //disabled: !data.habilitar_documento,
                cellTemplate: function (container, options) {
                    Documento_Indice++;
                    $('<div id="txtDocumento_Detalle_Fisico_' + consecutivoProducto + '"></div>').dxNumberBox({
                        value: options.data.IntFisico,
                        name: "txtDocumento_Detalle_Fisico_" + consecutivoProducto,
                        //disabled: !data.habilitar_documento,
                        inputAttr: {
                            id: "txtDocumento_Detalle_Fisico_cursor_" + consecutivoProducto,
                            style: "width: 100%; text-align:right;",
                        },

                        tabIndex: Documento_Indice,

                        onFocusOut: function (data) {
                            if (options.value != data.component._changedValue) {
                                detalle = options.data;
                                detalle.IntFisico = data.component._changedValue;
                                options.value = data.component._changedValue;
                                Detalle_Pendiente_Por_Actualizar_Toma_Fisica(options.row.rowIndex + 1);
                            }
                        },
                        onKeyDown: function (data) {
                            if (data.event.key == "Enter") {

                            }
                        }


                    })
                    .dxValidator({
                        validationGroup: ValidarGestionTomaFisica,
                    	validationRules: [{
                    		type: "numeric",
                    		message: "El campo debe ser numérico"
                    	}, {

                    	    type: "required",
                    	    min: configuracion_transaccion_documento.det_Fisico_minima,
                    	    message: "La Fisico minima es " +configuracion_transaccion_documento.det_Fisico_minima
                    	}
                        //, {
                    	//	type: "range",
                    	//	min: configuracion_transaccion_documento.det_Fisico_minima,
                    	//	message: "La Fisico minima es " + configuracion_transaccion_documento.det_Fisico_minima
                        //}
                    	]
                    })
                    .appendTo(container);
                },


            },
            //Observaciones
            {
                caption: "Observaciones",
                dataField: "StrObservaciones",
                //width: "11%",
                allowFiltering: false,
                allowSorting: false,
                //disabled: !data.habilitar_documento,
                cellTemplate: function (container, options) {
                    //if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                    Documento_Indice++;
                    //}
                    $('<div id="txtDocumento_Detalle_Observaciones_' + consecutivoProducto + '"></div>').dxTextBox({
                        value: options.data.StrObservaciones,
                        name: "txtDocumento_Detalle_Observaciones_" + consecutivoProducto,
                        //disabled: !data.habilitar_documento,

                        tabIndex: Documento_Indice,

                        onFocusOut: function (data) {
                            if (options.value != data.component._changedValue) {
                                detalle = options.data;
                                detalle.StrObservaciones = data.component._changedValue;
                                options.value = data.component._changedValue;
                                Detalle_Pendiente_Por_Actualizar_Toma_Fisica(options.row.rowIndex + 1);
                            }
                        },
                        onKeyDown: function (data) {
                            if (data.event.key == "Enter") {
                                //% descuento
                                //if (!configuracion_transaccion_documento.det_capturar_valordesc && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                    detalle = options.data;
                                    detalle.StrObservaciones = data.component._changedValue;
                                    //GuardarTomaFisica(detalle, options.row.rowIndex + 1);
                                    $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                } else {
                                    var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                    if (datos[0].accessKey == "si") {
                                        detalle = options.data;
                                        detalle.StrObservaciones = data.component._changedValue;
                                    }
                                }
                            }
                        }

                        //****************************************************
                    })
                    //.dxValidator({
                    //	validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                    //	validationRules: [{
                    //		type: "numeric",
                    //		message: "El campo debe ser numerico"
                    //	}, {
                    //		type: "range",
                    //		min: configuracion_transaccion_documento.det_Fisico_minima,
                    //		message: "El valor minimo debe ser cero "
                    //	}]
                    //})
                    .appendTo(container);
                },


            },

            //Imprimir
            {
                caption: "Imprimir",
                dataField: "IntImprimir",
                width: "auto",
                visible: configuracion_transaccion_documento.det_mostrar_producto_Imprimir,
                allowFiltering: false,
                allowSorting: false,
                //disabled: !data.habilitar_documento,
                cellTemplate: function (container, options) {
                    Documento_Indice++;
                    $('<div style=" margin-top: 20%; " id="txtDocumento_Detalle_Producto_Imprimir_' + consecutivoProducto + '"></div>').dxCheckBox({
                        value: options.data.IntImprimir,
                        name: "txtDocumento_Detalle_Producto_Imprimir_cursor_" + consecutivoProducto,
                        //disabled: !data.habilitar_documento,
                        inputAttr: {
                            style: "text-align:center;",
                            accessKey: "txtDocumento_Detalle_Producto_Imprimir_" + consecutivoProducto,
                            id: "txtDocumento_Detalle_Producto_Imprimir_" + consecutivoProducto,
                        },
                        tabIndex: Documento_Indice,
                        onValueChanged: function (data) {
                            detalle = options.data;
                            detalle.IntImprimir = data.value;
                            options.value = data.component._changedValue;
                            Detalle_Pendiente_Por_Actualizar_Toma_Fisica(options.row.rowIndex + 1);
                            GuardarTomaFisica(detalle, options.row.rowIndex + 1);
                        },
                        onContentReady: function (data) {
                            var indice = options.row.rowIndex + 1;
                            setTimeout(function () {
                                $("input[name='txtDocumento_Detalle_Producto_Imprimir_cursor_" + indice + "']").parent().keydown(function () {
                                    setTimeout(function () { $("#txtDocumento_Detalle_Cantidad_cursor_" + indice).focus() }, 200);
                                });

                            }, 1000);
                        }
                    }).appendTo(container);
                }
            },

            //

            //Boton Guardar
            {
                width: "5%",
                //disabled: !data.habilitar_documento,
                cellTemplate: function (container, options) {
                    //Documento_Indice++;
                    $("<div id='txtDocumento_Detalle_Boton_" + consecutivoProducto + "' style='display:none;'></div>").dxButton({
                        icon: "check",
                        type: "success",
                        name: "txtDocumento_Detalle_Boton" + consecutivoProducto,
                        id: "txtDocumento_Detalle_Boton" + consecutivoProducto,
                        //disabled: !data.habilitar_documento,
                        validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                        inputAttr: {
                            id: "txtDocumento_Detalle_Boton" + consecutivoProducto,
                            style: "width: 100%; text-align:center;",
                        },
                        accessKey: "No",
                        onClick: function (e) {
                            var result = e.validationGroup.validate();
                            if (result.isValid) {
                                if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                    GuardarTomaFisica(detalle, options.row.rowIndex + 1);
                                    $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                } else {
                                    ActualizarDocumentoDetalle(options.data, (options.row.rowIndex + 1));
                                }
                            } else {
                                DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                            }

                        },
                        onContentReady: function (e) {

                            setTimeout(function () {
                                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                            }
                            , 200);

                        }
                    }).appendTo(container);
                },

            }
            ]
        });

        //Crear Nueva linea en blanco
        CrearNuevoDetalle(detalle_toma_fisica_en_blanco.detalles);


    }



    //Carga nuevo Producto
    function CrearNuevoDetalle(data) {

        var detalle_toma_fisica_en_blanco2 = {
            habilitar_documento: true,
            detalles: [{
                "StrProducto": "",
                "IntFisico": 0,
                "StrObservaciones": "",
                "IntImprimir": 0,
                "IdSeguridad": ""
            }]
        };

        consecutivoProducto = 0;
        if (detalle_toma_fisica_en_blanco2 != "") {
            detalle_toma_fisica_en_blanco2.detalles.forEach(function (d) {
                Documentos = d;
                AlmacenTomaFisica.push([{ type: "insert", data: Documentos }]);
            });
        }
    }



    //Tecla Enter Terceros
    $scope.TeclaEnterTomaFisico_BodegasCtrl = function (data) {
        TeclaEnterToma_Fisico("txt_filtro_TomaFisica_Bodega");
    }



});

app.controller('F4TomaFisicaController', function F4TomaFisicaController($scope, $rootScope, $location, SrvUnidades, SrvProductos, SrvConceptosNotasDIAN) {

    $rootScope.ConsultarProductosTomaFisica = function () {
        SrvProductos.ObtenerSinPermiso().then(function (data) {
            Datos_F4_Producto = data;
            $("#gridF4Productos").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onContentReady: function (e) {
                    //Se coloca el foco en el filtro ya que se pierde cuando se hace una busqueda
                    if (foco_campo_actual_ == 'descripcion') {
                        $('#txtFiltroDescripcion_').focus();
                    } else {
                        $('#txtFiltroCodigo_').focus();
                    }
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Prodcuto(CodigoProductoGlobal);
                        cerrarModal('modal_F4_Productos');

                        setTimeout(function () { $('#txtDocumento_Detalle_Fisico_cursor_' + documento_idControlProducto).focus(); }, 200);

                    }
                }
                , onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Productos").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Prodcuto(e.key);
                    cerrarModal('modal_F4_Productos');

                    setTimeout(function () { $('#txtDocumento_Detalle_Fisico_cursor_' + documento_idControlProducto).focus(); }, 200);

                },
                columns: [
                {
                    caption: "Codigo",
                    dataField: "Codigo"
                }, {
                    caption: "Descripcion",
                    dataField: "Descripcion"
                }
                //, {
                //	caption: "Precio",
                //	dataField: "Precio"
                //}
                ]
            });


        });
    }


    //Se debe Validar si se va a colocar dentro del tecla enter del tercero
    $rootScope.ConsultarProductosTomaFisica();

    //Proceso que gestiona el producto seleccionado
    Obtener_F4_Prodcuto = function (Codigo) {
        return seleccionarProducto(Codigo);
    };

    function seleccionarProducto(Codigo) {
        fLen = Datos_F4_Producto.length;
        var ProductoExiste = false;
        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Producto[i].Codigo == Codigo) {
                $("#txtDocumento_Detalle_Producto_" + documento_idControlProducto).dxTextBox({ value: Datos_F4_Producto[i].Codigo });
                //$('#txtDocumento_Detalle_Descripcion_' + documento_idControlProducto).text(Datos_F4_Producto[i].Descripcion.toString());
                //$("#txtDocumento_Detalle_Cantidad_" + documento_idControlProducto).dxNumberBox({ value: 1 });
                //$("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: Datos_F4_Producto[i].Precio });

                $('#TomaFisica_Producto').dxTextBox({ value: Datos_F4_Producto[i].Descripcion.toString() });
                $("#TomaFisica_Precio1").dxNumberBox({ value: Datos_F4_Producto[i].Precio });
                documento_detalle_activo.StrProducto = Codigo;

                ProductoExiste = true;
                break;
            }
        }

        if (ProductoExiste == false) {
            //$('#txtDocumento_Detalle_Descripcion_' + documento_idControlProducto).text("");
            $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).focus();

            $('#TomaFisica_Producto').dxTextBox({ value: "" });
            $("#TomaFisica_Precio1").dxNumberBox({ value: 0 });

            DevExpress.ui.notify("Producto No Existe", 'error', 3000);
            return false;
        }
        return true;
    }

});





//Tecla Enter Transacciones
function TeclaEnterTomaFisico_Bodegas() {
    console.log("Prueba Tecla Enter Bodega");
    angular.element('#TomaFisicaController').scope().TeclaEnterTomaFisico_BodegasCtrl(txt_hgi_TomaFisica_Bodega);
}


function Detalle_Pendiente_Por_Actualizar_Toma_Fisica(index) {
    $("#txtDocumento_Detalle_Boton_" + index).show();
    $("#txtDocumento_Detalle_Boton_" + index).dxButton({ accessKey: "si" });
}

function Detalle_actualizado_Toma_Fisica(index) {
    $("#txtDocumento_Detalle_Boton_" + index).hide();
    $("#txtDocumento_Detalle_Boton_" + index).dxButton({ accessKey: "no" });
}
