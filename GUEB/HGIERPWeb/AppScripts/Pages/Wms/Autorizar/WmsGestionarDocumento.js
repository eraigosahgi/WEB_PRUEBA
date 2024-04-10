
app.controller('ConsultaWmsGestionarDocumentoController', function ConsultaWmsGestionarDocumentoController($scope, $rootScope, $location) {

    let index = 100;
    let url = "/api/Transacciones/ConsultarPagosNew?valida_permiso=false";
    let codigo = "IntIdTransaccion";
    let descripcion = "StrDescripcion";
    let titulo = "Transacción";
    $('#WmsGestionarDocumento_Transaccion').dxLookup({
        tabIndex: index,
        //*****************************************************************
        dataSource: DevExpress.data.AspNet.createStore({
            key: codigo,
            loadUrl: sessionStorage.getItem("RutaServicios") + url,
            loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
            onBeforeSend: function (method, ajaxOptions) {
                //ajaxOptions.data.sort = '[{"selector":' + "'" + descripcion + "'" + ',"desc":false}]'
                ajaxOptions.headers = {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                };
            }
        }),
        //*****************************************************************		
        searchExpr: [codigo, descripcion],
        valueExpr: codigo,
        displayExpr: descripcion,
        showPopupTitle: false,
        placeholder: "Seleccionar " + titulo,
        //value: "Seleccionar",
        useNativeScrolling: true,
        cancelButtonText: "Cancelar",
        showClearButton: true,
        //clearButtonText: (opcionTodos != undefined) ? opcionTodos : 'Limpiar',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        //onOpened: function (e) {
        //    var abriendo = true;

        //    if (e.component._customClass == undefined) {
        //        //console.log("Va a crear evento");
        //        $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
        //            //console.log("e.component._customClass: ", e.component._customClass);
        //            if (event.char == undefined) {
        //                event.char = false;
        //            } else {
        //                event.char = abriendo;
        //            }

        //            if (e.component._customClass != undefined) {

        //                if (!event.char) {

        //                    if (event.key == "Enter") {
        //                        var indexTransaccion = $('#txt_lista_' + Nombre).dxLookup("instance").option().tabIndex;
        //                        //envia_foco_al_siguiente_campo(indexTransaccion);
        //                        $('#txt_lista_' + Nombre).dxLookup("instance").close();
        //                        event.char = false;
        //                    }
        //                }
        //            } else {
        //                e.component._customClass = "";

        //            }
        //        });

        //    } else {
        //        e.component._customClass = undefined;
        //    }

        //},
        //onClosed: function (e) {
        //    //e.component._customClass = undefined;
        //    if (Nombre_Function != "" && Nombre_Function != undefined) {
        //        Nombre_Function();
        //    }

        //    envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);
        //},
        onValueChanged: function (e) {
            //window["txt_hgi_" + Nombre] = e.value;

            //if (Nombre_Function != "" && Nombre_Function != undefined) {
            //    Nombre_Function();
            //}

            //// Validar si se debe color texto TODOS a la lista
            //if (opcionTodos == 'TODOS' && e.value == null) {
            //    $('#txt_lista_' + Nombre + ' > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('TODOS');
            //    window["txt_hgi_" + Nombre] = '*';
            //}
        },
        fieldTemplate: function (datos) {

            try {
                return datos[descripcion];
            } catch (e) {

            }

        },
        itemTemplate: function (datos) {

            return datos[codigo] + ' - ' + datos[descripcion];

        },

    });



    $("#WmsGestionarDocumento_Marcar_Todos").dxCheckBox({
        value: false,
        tabIndex: 101,
        //accessKey: "txtDocumento_Cartera",
        text: 'Marcar Todos',
        iconSize: 20,
        //onKeyDown: function (data) {
        //    if (data.key == "Enter") {
        //        TeclaEnterDocumento("txtDocumento_Cartera");
        //    }
        //},
        //onValueChanged: function (e) {
        //    ConfigurarIndexDocumento();
        //    $("#txtDocumento_Fecha_Vence").dxDateBox({ visible: e.value })
        //}
    });

    $("#WmsGestionarDocumento_Aprobar").dxButton({
        //icon: "save",
        text: "Aprobar",
        type: "success",
        onClick: function (e) {
            ObtenerPedidosPendientes();
        }
    });

    function ObtenerPedidosPendientes() {
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/WMS/ObtenerPedidosPendientes?codigo_transaccion=' + $('#WmsGestionarDocumento_Transaccion').dxLookup("instance").option().value, type: 'GET',
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {

                $('#gridWmsGestionarDocumento').dxDataGrid({                    
                    dataSource: datos
                });
            }
        });
    }

});