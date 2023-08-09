var Agregar = false;
var Editar = false;
var Eliminar = false;

TomaFisica_Storage = [];
AlmacenTomaFisica = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: TomaFisica_Storage
});

var
Datos_TomaFisica_Cantidad,
Datos_TomaFisica_Fisico,
Datos_TomaFisica_Producto,
Datos_TomaFisica_Importar,
Datos_TomaFisica_Precio1;

var detalle_toma_fisica_en_blanco = {

    //habilitar_documento: true,

    detalles: [{
        "StrProducto": "",
        "IntFisico": "",
        "StrObservaciones": "",
        "IntImprimir": 0,
        "IdSeguridad": "",

    }]
};

app.controller('TomaFisicaController', function TomaFisicaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTomaFisica, SrvBodegas, SrvProductos) {

    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    var ValidarGestionTomaFisica = "ValidarGestionTomaFisica";
    $("#summary_Toma_Fisica").dxValidationSummary({
	    validationGroup: ValidarGestionTomaFisica
	});

    // Bodega
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Bodega",
        Nombre: 'TomaFisica_Bodega',
        urlapi: '/api/Bodegas/ObtenerLista?valida_permiso=false',
        Nombre_Function: "TeclaEnterTomaFisico_Bodegas();",
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "IntIdBodega",
        Campo_Descripcion: "StrBodega",
        Grupo_Validacion: ValidarGestionTomaFisica
    }).then(function (Datos) {
        $scope.TxtTomaFisica_Bodega = Datos;
        setTimeout(function () {
            $("#txt_lista_TomaFisica_Bodega").focus();
        }, 500);
    });

    // Cantidad por defecto
    $("#TomaFisica_Cantidad").dxNumberBox({
        tabIndex: 1,
        Nombre: "TomaFisica_Cantidad",
        format: "#,##0.00",
        onValueChanged: function (data) {
            Datos_TomaFisica_Cantidad = data.value;
        }
    });

    // Botón Cargar
    $("#BtnCargar").dxButton({
        //tabIndex: 2,
        icon: 'search',
        text: "Cargar",
        type: "danger",
        validationGroup: ValidarGestionTomaFisica,
        onClick: function (e) {

            //Trae información 
            if (txt_hgi_TomaFisica_Bodega == "") {

                LoadSwalBasic('error', 'Notificación', 'El campo bodega es obligatorio para obtener la información.', 'btn btn-danger', 'Aceptar');

            } else {

                if (Datos_TomaFisica_Cantidad == undefined) {

                    Datos_TomaFisica_Cantidad = 0

                } else {

                    $("#TomaFisica_Cantidad").dxNumberBox({ value: Datos_TomaFisica_Cantidad });
                }


                SrvProductos.ConsultarProductoKardex(txt_hgi_TomaFisica_Bodega, Datos_TomaFisica_Cantidad).then(function (response) {
                    ObtenerBodega(response.Datos);
                });

                var filtros = {

                    bodega: (txt_hgi_TomaFisica_Bodega == undefined || txt_hgi_TomaFisica_Bodega == "") ? "" : txt_hgi_TomaFisica_Bodega
                };

            }

        }

    });

    //$("#BtnImportar").dxButton({
    //    selectButtonText: "Importar",
    //    tabIndex: 3,
    //    uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },
    //    allowedFileExtensions: [".xls", ".xlsx"],
    //    onClick: function (data) {
    //        $('#InputImportarTomaFisica').trigger('click');

    //        console.log(e);
    //        var files = e.value;
    //        var reader = new FileReader();
    //        reader.onloadend = function () {
    //            Datos_TomaFisica_Importar = reader.result;
    //            ImportarArchivo();
    //        }

    //        if (files) {
    //            reader.readAsDataURL(files[0]);
    //        }
    //    },
    //});

    // Botón Importar
    $('#BtnImportar').dxFileUploader({
        //multiple: true,
        allowedFileExtensions: [".xlsx"],
        uploadMode: "form",
        //disabled: cellInfo.item.disabled,
        selectButtonText: "Importar",
        onValueChanged: function (e) {
            var files = e.value;
            if (files.length>0) {
                console.log(e);
                var reader = new FileReader();
                reader.onloadend = function () {
                    Datos_TomaFisica_Importar = reader.result;
                    ImportarArchivo();
                }

                if (files) {
                    reader.readAsDataURL(files[0]);
                }
            }
        }

    });

    // Función para importar archivo
    function ImportarArchivo() {
        //Nuevo
        if (Proceso == "Importar") {

            SrvTomaFisica.ImportarArchivos("TblFisico", txt_hgi_TomaFisica_Bodega, 0, txt_hgi_TomaFisica_Bodega, Datos_TomaFisica_Importar).then(function (datos) {

                //Respuesta de la importación del archivo
                $('#BtnImportar').dxFileUploader({ value: [] });

                LoadSwalBasic('success', 'Resultado de la importación', datos, 'btn btn-success', 'Aceptar');

                SrvTomaFisica.ObtenerBodega(txt_hgi_TomaFisica_Bodega, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {
                    ObtenerBodega(response.Datos);
                });
            });
        }
    }

    Proceso = "Importar";

    // 
    $("#TomaFisica_Producto").dxTextBox({
        //tabIndex: 2,
        readOnly: true,
        name: "controlTomaFisica_Producto",
        onValueChanged: function (data) {
            Datos_TomaFisica_Producto = data.value;
        }
    });


    $("#TomaFisica_Precio1").dxNumberBox({
        //tabIndex: 3,
        format: "#,##0.00",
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

                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar toda la información ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTomaFisicaInfo, txt_hgi_TomaFisica_Bodega);
            }

        }

    });


    ////Eliminar información completa

    $rootScope.EliminarTomaFisicaInfo = function (TomaFisica) {
        SrvTomaFisica.EliminarInfo(TomaFisica, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (datos) {
            AlmacenTomaFisica.push([{
                type: "remove",
                key: TomaFisica
            }]);

            ObtenerBodega(false);
            $("#TomaFisica_Producto").dxTextBox({ value: "" });
            $("#TomaFisica_Precio1").dxNumberBox({ value: 0 });

            //Focus columna producto
            setTimeout(function () {
                $("#txtDocumento_Detalle_Producto_cursor_1").focus();
            }, 1000);

        });
    }

    //Eliminación Individual
    function EliminarTomaFisica(IdSeguridad) {
        SrvTomaFisica.Eliminar(IdSeguridad).then(function (data) {
            AlmacenTomaFisica.push([{
                type: "remove",
                key: data.Datos.IdSeguridad,
                //data: data
            }]);

            $("#gridTomaFisica").dxDataGrid("instance").refresh();
            $('#TomaFisica_Producto').dxTextBox({ value: "" });
            $("#TomaFisica_Precio1").dxNumberBox({ value: 0 });

            //Focus columna producto
            setTimeout(function () {
                $("#txtDocumento_Detalle_Producto_cursor_1").focus();
            }, 1000);
        });
    }

    //Actualización 
    function ActualizarDocumentoDetalle(data) {
        //Se actualizan los datos del grid
        var ObjTomaFisica = ({
            IntBodega: txt_hgi_TomaFisica_Bodega,
            IntCantidad: data.IntCantidad,
            StrProducto: data.StrProducto,
            IntFisico: data.IntFisico,
            StrObservaciones: data.StrObservaciones,
            IntImprimir: data.IntImprimir,
            IdSeguridad: data.IdSeguridad
        });

        SrvTomaFisica.Editar(ObjTomaFisica).then(function (data) {
            SrvTomaFisica.ObtenerBodega(txt_hgi_TomaFisica_Bodega, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {
                ObtenerBodega(response.Datos);
            });
        });
    }

    // Guarda lista productos toma física
    GuardarTomaFisica = function (data, index) {

        //Insertar
        var ObjTomaFisica = ({
            IntBodega: txt_hgi_TomaFisica_Bodega,
            IntCantidad: Datos_TomaFisica_Cantidad,
            StrProducto: data.StrProducto,
            IntFisico: data.IntFisico,
            IntImprimir: data.IntImprimir,
            StrObservaciones: data.StrObservaciones,
        });

        SrvTomaFisica.Guardar(ObjTomaFisica).then(function (data) {

            var nuevaTomaFisica = [
                {
                    IntBodega: data.IntBodega,
                    StrProducto: data.StrProducto,
                    IntCantidad: data.IntCantidad,
                    IntFisico: data.IntFisico,
                    StrObservaciones: data.StrObservaciones,
                    IntImprimir: data.IntImprimir,
                    IdSeguridad: data.IdSeguridad
                }];

            LoadSwalBasic('success', 'Notificación', 'Registro ingresado', 'btn btn-success', 'Aceptar');

            //Detalle_actualizado_Toma_Fisica(index);
            //CrearNuevoDetalle(detalle_toma_fisica_en_blanco.detalles);

            SrvTomaFisica.ObtenerBodega(txt_hgi_TomaFisica_Bodega, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {
                ObtenerBodega(response.Datos);

            });
        });
    }

    ObtenerBodega(false);

    // Cargar lista de productos por bodega
    function ObtenerBodega(data) {

        //Focus columna producto
        setTimeout(function () {
            $("#txtDocumento_Detalle_Producto_cursor_1").focus();
        }, 50);

        TomaFisica_Storage = [];

        if (data == "" || data == "") {
            documento_productos = detalle_toma_fisica_en_blanco.detalle;
        } else {
            documento_productos = data;
        }

        AlmacenTomaFisica = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: documento_productos
        });
        consecutivoProducto = 0;

        // Grid Lista de productos toma física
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
            //scrolling: {
            //    mode: "virtual"
            //},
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
                    alignment: "center",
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
                //{
                //    caption: "",
                //    dataField: "IdSeguridad",
                //    width: "0.1%",
                //    visible: true,
                //    cellTemplate: function (container, options) {
                //        $('<hidden>')
                //            .append($('<hidden  id="txtIdSeguridad_' + consecutivoProducto + '">' + options.data.IdSeguridad + '</hidden>'))
                //            .appendTo(container);
                //    },
                //},
                //Producto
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
                            inputAttr: {
                                name: "txtDocumento_Detalle_Producto_" + consecutivoProducto,
                                //disabled: !data.habilitar_documento,
                                id: "txtDocumento_Detalle_Producto_cursor_" + consecutivoProducto
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "codigo_producto",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrProducto = data.value;
                                Detalle_Pendiente_Por_Actualizar_Toma_Fisica(options.row.rowIndex + 1);
                                ValidarCodigoTomaFisica(indice);
                                if ($('#txtDocumento_Detalle_Descripcion_' + indice).text() != "") {
                                    ActualizarDocumentoDetalle(detalle);
                                }
                            },
                            onFocusIn: function (data) {
                                if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                    ValidarCodigoTomaFisica(options.row.rowIndex + 1);
                                }
                            },
                            onFocusOut: function (data) {
                                if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                    ValidarCodigoTomaFisica(options.row.rowIndex + 1);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo = options.data;
                                    AbrirModalDocumentoDetalleProductosTomaFisica(options.row.rowIndex + 1, "");
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Producto_" + consecutivoProducto,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalDocumentoDetalleProductosTomaFisica(options.row.rowIndex + 1, "Boton");
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                {
                                    type: "required",
                                    min: configuracion_transaccion_documento.det_Fisico_minima,
                                    message: "El producto es " + configuracion_transaccion_documento.det_Fisico_minima
                                },
                                {
                                     type: "stringLength",
                                     max: 50,
                                     message: "Producto inválido."
                                }
                            ]
                        }).appendTo(container);
                    }
                },
                //Fisico
                {
                    caption: "Físico",
                    dataField: "IntFisico",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    //disabled: !data.habilitar_documento,
                    cellTemplate: function (container, options) {
                        Documento_Indice++;
                        $('<div id="txtDocumento_Detalle_Fisico_' + consecutivoProducto + '"></div>').dxNumberBox({
                            value: options.data.IntFisico,
                            format: "#,##0.00",
                            name: "txtDocumento_Detalle_Fisico_" + consecutivoProducto,
                            //disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Fisico_cursor_" + consecutivoProducto,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice,
                            onValueChanged: function (data) {
                                if (options.value != data.value) {
                                    detalle = options.data;
                                    detalle.IntFisico = data.value;
                                    options.value = data.value;
                                    Detalle_Pendiente_Por_Actualizar_Toma_Fisica(options.row.rowIndex + 1);
                                    value: options.data.IntFisico
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    //% descuento
                                    //if (!configuracion_transaccion_documento.det_capturar_valordesc && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                        detalle = options.data;
                                        detalle.IntFisico = $("#txtDocumento_Detalle_Fisico_" + consecutivoProducto).dxNumberBox("instance").option('value');
                                    } else {
                                        var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                        if (datos[0].accessKey == "si") {
                                            detalle = options.data;
                                            detalle.IntFisico = $("#txtDocumento_Detalle_Fisico_" + consecutivoProducto).dxNumberBox("instance").option('value');
                                        }
                                    }
                                }
                            },
                            //Clic para obtener la información del campo Producto y Precio 1
                            onFocusIn: function (data) {
                                if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                    ValidarCodigoTomaFisica(options.row.rowIndex + 1);
                                }
                            },
                            onFocusOut: function (data) {
                                if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                    ValidarCodigoTomaFisica(options.row.rowIndex + 1);
                                }
                            },
                        })
                        .dxValidator({
                            validationGroup: ValidarGestionTomaFisica,
                            validationRules: [{
                                type: "numeric",
                                message: "El campo debe ser numérico"
                            }]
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
                            onValueChanged: function (data) {
                                if (options.value != data.value) {
                                    detalle = options.data;
                                    detalle.StrObservaciones = data.value;
                                    options.value = data.value;
                                    Detalle_Pendiente_Por_Actualizar_Toma_Fisica(options.row.rowIndex + 1);
                                    value: options.data.StrObservaciones
                                }
                            },
                            //Clic para obtener la información del campo Producto y Precio 1
                            onFocusIn: function (data) {
                                if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                    ValidarCodigoTomaFisica(options.row.rowIndex + 1);
                                }
                            },
                            onFocusOut: function (data) {
                                if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                    ValidarCodigoTomaFisica(options.row.rowIndex + 1);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    //% descuento
                                    //if (!configuracion_transaccion_documento.det_capturar_valordesc && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                        detalle = options.data;
                                        detalle.StrObservaciones = $("#txtDocumento_Detalle_Observaciones_" + consecutivoProducto).dxTextBox("instance").option('value');
                                    } else {
                                        var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                        if (datos[0].accessKey == "si") {
                                            detalle = options.data;
                                            detalle.StrObservaciones = $("#txtDocumento_Detalle_Observaciones_" + consecutivoProducto).dxTextBox("instance").option('value');
                                        }
                                    }
                                }
                            }
                            //****************************************************
                        })
                        .appendTo(container);
                    },
                },
                //Imprimir
                {
                    caption: "Imprimir",
                    dataField: "IntImprimir",
                    width: "7%",
                    alignment: "center",
                    visible: configuracion_transaccion_documento.det_mostrar_producto_Imprimir,
                    allowFiltering: false,
                    allowSorting: false,
                    //disabled: !data.habilitar_documento,
                    cellTemplate: function (container, options) {
                        Documento_Indice++;
                        $('<div style=" margin-top: 10%; " id="txtDocumento_Detalle_Producto_Imprimir_' + consecutivoProducto + '"></div>').dxCheckBox({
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
                            },
                            //Clic para obtener la información del campo Producto y Precio 1
                            onFocusIn: function (data) {
                                if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                    ValidarCodigoTomaFisica(options.row.rowIndex + 1);
                                }
                            },
                            onFocusOut: function (data) {
                                if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                    ValidarCodigoTomaFisica(options.row.rowIndex + 1);
                                }
                            },
                            onContentReady: function (data) {
                                var indice = options.row.rowIndex + 1;
                                setTimeout(function () {
                                    $("input[name='txtDocumento_Detalle_Producto_Imprimir_cursor_" + indice + "']").parent().keydown(function () {
                                        setTimeout(function () { $("#txtDocumento_Detalle_Boton_" + indice).focus() }, 200);
                                    });
                                }, 1000);
                            }
                        }).appendTo(container);
                    }
                },
                //Boton Guardar
                {
                    width: "3%",
                    alignment: "center",
                    cellTemplate: function (container, options) {
                        Documento_Indice++;
                        $("<div id='txtDocumento_Detalle_Boton_" + consecutivoProducto + "' style='display:none;'></div>").dxButton({
                            icon: "check",
                            type: "success",
                            name: "txtDocumento_Detalle_Boton" + consecutivoProducto,
                            id: "txtDocumento_Detalle_Boton" + consecutivoProducto,
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Boton" + consecutivoProducto,
                                style: "width: 100%; text-align:center;",
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "No",
                            onClick: function (e) {
                                var result = e.validationGroup.validate();
                                if (result.isValid) {
                                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                        GuardarTomaFisica(detalle, options.row.rowIndex + 1);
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
                    }
                },
                //Botón Eliminar
                {
                    caption: "",
                    width: "auto",
                    cellTemplate: function (container, options) {
                        Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "") ? "visibility" : "hidden";
                        $("<div>").append(
                            $('<a style="display: inline-block; visibility:' + Eliminar + '; margin-top: 6px;" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
                                onClick: function () {
                                    LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarTomaFisica, options.data.IdSeguridad);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($("")).appendTo(container);
                    }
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
                "IntFisico:": "",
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

    //Tecla Enter Toma Física
    $scope.TeclaEnterTomaFisico_BodegasCtrl = function (data) {
        //TeclaEnterToma_Fisico("txt_hgi_TomaFisica_Bodega");

        if (Datos_TomaFisica_Cantidad == undefined) {
            Datos_TomaFisica_Cantidad = 0
        } else {
            $("#TomaFisica_Cantidad").dxNumberBox({ value: Datos_TomaFisica_Cantidad });
        }

        // Validar si seleccionaron una bodega
        if (txt_hgi_TomaFisica_Bodega == "" || txt_hgi_TomaFisica_Bodega == null) {
  
            // Limpiar dataGrid y campos
            limpiarTomaFisica();

        } else {
            // Limpiar dataGrid y campos
            limpiarTomaFisica();

            // Obtener lista productos
            SrvTomaFisica.ObtenerBodega(txt_hgi_TomaFisica_Bodega, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {
                ObtenerBodega(response.Datos);
            });
        }
    }

    // Limpiar grid y campos Toma física
    function limpiarTomaFisica() {
        // Limpiar dataGrid
        var gridTomaFisica = $('#gridTomaFisica').dxDataGrid('instance');
        gridTomaFisica.option('dataSource', null);
        gridTomaFisica.refresh();

        // Limpiar campos
        $("#TomaFisica_Producto").dxTextBox({ value: "" });
        $("#TomaFisica_Precio1").dxNumberBox({ value: 0 });
    }
});

app.controller('F4TomaFisicaController', function F4TomaFisicaController($scope, $rootScope, $location, SrvUnidades, SrvProductos, SrvConceptosNotasDIAN) {

    $rootScope.ConsultarProductosTomaFisica = function () {
        SrvProductos.ObtenerSinPermiso().then(function (data) {
            Datos_F4_Producto = data;
            $("#gridF4ProductosTomaFisica").dxDataGrid({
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
                        Obtener_F4_ProdcutoTomaFisica(CodigoProductoGlobal);
                        cerrarModal('modal_F4_Productos_TomaFisica');
                        $("#txtDocumento_Detalle_Fisico_" + consecutivoProducto).dxNumberBox({ value: Datos_TomaFisica_Cantidad });
                        setTimeout(function () { $('#txtDocumento_Detalle_Fisico_cursor_' + documento_idControlProducto).focus(); }, 200);
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4ProductosTomaFisica").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_ProdcutoTomaFisica(e.key);
                    cerrarModal('modal_F4_Productos_TomaFisica');
                    $("#txtDocumento_Detalle_Fisico_" + consecutivoProducto).dxNumberBox({ value: Datos_TomaFisica_Cantidad });
                    setTimeout(function () { $('#txtDocumento_Detalle_Fisico_cursor_' + documento_idControlProducto).focus(); }, 200);
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "Codigo"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    },
                    {
                        caption: "Precio",
                        dataField: "Precio",
                        dataType: "int",
                    }
                ]
            });
        });
    }

    //Se debe Validar si se va a colocar dentro del tecla enter del tercero
    $rootScope.ConsultarProductosTomaFisica();

    //Proceso que gestiona el producto seleccionado
    Obtener_F4_ProdcutoTomaFisica = function (Codigo) {
        return seleccionarProductoTomaFisica(Codigo);
    };

    function seleccionarProductoTomaFisica(Codigo) {
        fLen = Datos_F4_Producto.length;
        var ProductoExiste = false;
        for (i = 0; i < fLen; i++) {

            if (Datos_F4_Producto[i].Codigo == Codigo) {

                $("#txtDocumento_Detalle_Producto_" + documento_idControlProducto).dxTextBox({ value: Datos_F4_Producto[i].Codigo });
                $('#TomaFisica_Producto').dxTextBox({ value: Datos_F4_Producto[i].Descripcion.toString() });
                $("#TomaFisica_Precio1").dxNumberBox({ value: Datos_F4_Producto[i].Precio });

                documento_detalle_activo.StrProducto = Codigo;

                ProductoExiste = true;
                break;
            }
        }

        if (ProductoExiste == false) {
            $('#txtDocumento_Detalle_Descripcion_' + documento_idControlProducto).text("");

            $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).focus();

            $('#TomaFisica_Producto').dxTextBox({ value: "" });
            $("#TomaFisica_Precio1").dxNumberBox({ value: 0 });
            $("#txtDocumento_Detalle_Fisico_" + consecutivoProducto).dxNumberBox({ value: 0 });

            DevExpress.ui.notify("Producto No Existe", 'error', 3000);
            return false;
        }
        return true;
    }
});

// Función para abrir modal con lista de productos
function AbrirModalDocumentoDetalleProductosTomaFisica(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        //Obtener_F4_Prodcuto(0);
        // Abrir modal con lista de productos
        abrirModal("modal_F4_Productos_TomaFisica");

        // Agregar ID al campo Código del grid con la lista de productos
        $('#txtFiltroCodigo_F4Producto').val("");
        var txtconId = $('#txtFiltroCodigo_F4Producto');
        if (txtconId.length == 0) {
            $('#gridF4ProductosTomaFisica :input:first').attr('id', 'txtFiltroCodigo_F4Producto');
        }

        //$('#txtFiltroCodigo_F4Producto').keydown(function (event) {
        //	if (event.keyCode == 40) {
        //		$('#gridF4ProductosTomaFisica tr:eq(2)').focus();
        //	}
        //});

        //$('#gridF4ProductosTomaFisica').dxDataGrid({ focusedRowIndex: 0 });

        //try {
        //	$('#txtFiltroCodigo_F4Producto').focus();
        //} catch (e) {

        //}

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        //Envio el foco al filtro de busqueda
        $('#gridF4ProductosTomaFisica :input:eq(1)').focus();
        $('#gridF4ProductosTomaFisica :input:first').attr('id', 'txtFiltroCodigo_');
        $('#gridF4ProductosTomaFisica :input:first').attr('tabindex', '1000000');
        $('#gridF4ProductosTomaFisica :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4ProductosTomaFisica :input:eq(1)').attr('id', 'txtFiltroDescripcion_');
        $('#txtFiltroCodigo_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');
        $('#txtFiltroCodigo_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescripcion_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4ProductosTomaFisica').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4ProductosTomaFisica tr:eq(2)').focus();
            }
        });

        $('#txtFiltroDescripcion_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigo_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4ProductosTomaFisica').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4ProductosTomaFisica tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigo_').focus(function () {
            $('#gridF4ProductosTomaFisica').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });

        $('#txtFiltroDescripcion_').focus(function () {
            $('#gridF4ProductosTomaFisica').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4ProductosTomaFisica').dxDataGrid("instance").clearFilter();
    }
}

// Tecla Enter Toma Física = Carga lista de productos al seleccionar Bodega
function ValidarCodigoTomaFisica(indice) {
    documento_idControlProducto = indice;
    var Producto = $('#txtDocumento_Detalle_Producto_cursor_' + indice).val();
    $('#txtDocumento_Detalle_Descripcion_' + indice).text("");
    if (Producto != undefined && Producto != "") {
        Obtener_F4_ProdcutoTomaFisica(Producto);
    }
}

// Tecla Enter Toma Física = Carga lista de productos al seleccionar Bodega
function TeclaEnterTomaFisico_Bodegas() {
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
