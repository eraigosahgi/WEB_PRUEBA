
var dataGrid_IDocumentos;

var seleccion;
var indexSeleccionado = 0;
var IdSeleccionado;

app.controller('InformesDocumentosController', function InformesDocumentosController($scope, $rootScope, $location, SrvListaGenerica, SrvComboTabla, SrvInformes, SrvPlantillas) {

    var txt_hgi_Fecha_Desde_Informe_Documentos = new Date().toDateString();
    var txt_hgi_Fecha_Hasta_Informe_Documentos = new Date().toDateString();
    var txt_hgi_Informe_Documentos;
    var txt_hgi_Plantilla_Filtros_IDocumentos, txt_hgi_Plantilla_Guid_IDocumentos;
    var txt_hgi_Titulo_Informe_IDocumentos;
    var Ingresar, Editar, Eliminar, titulo_informe_defecto_IDocumentos;
    var txt_hgi_Tipo_Fecha_Informe_Documentos = "Periodo";
    var txt_hgi_Expresado_En_IDocumentos = "Pesos";
    var combotablaGenerico;

    $('#Lista_Informes_IDocumentos').dxSelectBox({
        placeholder: "",
    });

    $('#Lista_Plantillas_IDocumentos').dxSelectBox({
        placeholder: "Seleccione una Plantilla",
    });

    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'Usuario_IDocumentos',
        Titulo: 'Usuario',
        urlapi: '/api/Usuarios/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdUsuario",
        Campo_Descripcion: "StrNombre",
    }).then(function (Datos) {
        $scope.txtPlantillaFiltros_Usuario_IDocumentos = Datos;
    });

    $("#BtnCancelarCopiaPlantillaFiltros_IDocumentos").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('modal_CopiaPlantillaFiltros_IDocumentos');
        }
    });

    $("#BtnGuardarCopiaPlantillaFiltros_IDocumentos").dxButton({
        icon: "copy",
        text: "Copiar",
        type: "default",
        onClick: function (e) {
            cerrarModal('modal_CopiaPlantillaFiltros_IDocumentos');
            SrvPlantillas.CopiarPlantilla(txt_hgi_Informe_Documentos, txt_hgi_Plantilla_Guid_IDocumentos, txt_hgi_Usuario_IDocumentos).then(function (result) {
                LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + result.Usuario, 'btn btn-success', 'Aceptar');
            });
        }
    });

    $("#txtInformeTitulo_IDocumentos").dxTextBox({
        value: "",
        showClearButton: true,
        placeholder: "Título del Informe",
        onValueChanged: function (data) {
            txt_hgi_Titulo_Informe_IDocumentos = data.value;
        }
    });

    //Consultar lista de informes a los que tiene permiso	
    SrvInformes.ObtenerInformes("2310411").then(function (result) {

        $('#Lista_Informes_IDocumentos').dxSelectBox({
            placeholder: "Seleccione el Informe",
            dataSource: new DevExpress.data.ArrayStore({
                data: result,
                key: "Opcion"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Opcion",
            onValueChanged: function (data) {
                txt_hgi_Informe_Documentos = data.value;

                if (txt_hgi_Informe_Documentos == 23104111) {
                    document.getElementById('Panel_IDocumentos_Campos_Adicionales').style.display = 'block';
                } else {
                    document.getElementById('Panel_IDocumentos_Campos_Adicionales').style.display = 'none';
                    $("#TxtCombo7_IDocumentos").dxSelectBox({ value: null });
                    $("#TxtCombo8_IDocumentos").dxSelectBox({ value: null });
                }
                var datos_item = data.component.option('selectedItem');
                Ingresar = datos_item.Ingresar;
                Editar = datos_item.Editar;
                Eliminar = datos_item.Eliminar;

                titulo_informe_defecto_IDocumentos = datos_item.Descripcion;

                $("#txtInformeTitulo_IDocumentos").dxTextBox({
                    value: titulo_informe_defecto_IDocumentos,
                });

                //*******************
                Evento_Lista_Informes();
                //*******************
            }
        })

        CargarFiltros();
        dataGrid_IDocumentos.option({ disabled: true });

        $("#BtnGuardarPlantillaInforme_IDocumentos").dxButton({
            icon: "save",
            hint: "Guardar Plantilla",
            onClick: function (e) {
                if (!txt_hgi_Informe_Documentos)
                    LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
                else if (!txt_hgi_Plantilla_Filtros_IDocumentos)
                    LoadSwalBasic('error', 'Notificación', "Debe seleccionar o digitar el nombre de plantilla para continuar.", 'btn btn-danger', 'Aceptar');
                else {
                    var filtros = ConstruirFiltros();
                    SrvPlantillas.Guardar(filtros).then(function (result) {
                        CargarPlantillasInforme();
                    });
                }
            }
        });

        $("#BtnEliminarPlantillaInforme_IDocumentos").dxButton({
            icon: "clear",
            hint: "Eliminar Plantilla",
            onClick: function (e) {
                if (!txt_hgi_Informe_Documentos)
                    LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
                else if (!txt_hgi_Plantilla_Filtros_IDocumentos)
                    LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
                else {
                    SrvPlantillas.Eliminar(txt_hgi_Informe_Documentos, txt_hgi_Plantilla_Filtros_IDocumentos).then(function (result) {
                        Evento_Lista_Informes();
                    });
                }
            }
        });

        $("#BtnCopiarPlantillaInforme_IDocumentos").dxButton({
            icon: "copy",
            hint: "Copiar Plantilla",
            onClick: function (e) {

                if (!txt_hgi_Informe_Documentos)
                    LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
                else if (!txt_hgi_Plantilla_Filtros_IDocumentos)
                    LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
                else {
                    abrirModal("modal_CopiaPlantillaFiltros_IDocumentos");
                }

            }
        });

        $("#BtnCargarPlantillaDefectoInforme_IDocumentos").dxButton({
            icon: "refresh",
            hint: "Cargar Plantilla Defecto",
            onClick: function (e) {

                if (!txt_hgi_Informe_Documentos)
                    LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
                else {
                    Evento_Lista_Informes();
                }

            }
        });

        $("#BtnGenerar_IDocumentos").dxButton({
            stylingMode: "contained",
            text: "Generar",
            type: "success",
            width: 120,
            onClick: function (e) {

                $.ajax({
                    url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                    headers:
					{
					    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
					},
                    success: function (datos) {

                        var reporte = ConstruirFiltros();
                        if ($("#TxtCombo7_IDocumentos").dxSelectBox("instance").option().value != undefined && $("#TxtCombo7_IDocumentos").dxSelectBox("instance").option().value != "") {
                            reporte.Combo7 = $("#TxtCombo7_IDocumentos").dxSelectBox("instance").option().value;
                        }

                        if ($("#TxtCombo8_IDocumentos").dxSelectBox("instance").option().value != undefined && $("#TxtCombo8_IDocumentos").dxSelectBox("instance").option().value != "") {
                            reporte.Combo8 = $("#TxtCombo8_IDocumentos").dxSelectBox("instance").option().value;
                        }

                        openWindowWithPost(sessionStorage.getItem("RutaServicios") + "/Views/Informes.aspx", {
                            auth: JSON.stringify(datos),
                            grupo_reporte: JSON.stringify(reporte)
                        });

                    }
                });
            }
        });

        function openWindowWithPost(url, data) {
            var form = document.createElement("form");
            form.target = "_blank";
            form.method = "POST";
            form.action = url;
            form.style.display = "none";

            for (var key in data) {
                var input = document.createElement("input");
                input.type = "hidden";
                input.name = key;
                input.value = data[key];
                form.appendChild(input);
            }

            document.body.appendChild(form);
            form.submit();
            document.body.removeChild(form);
        }

        var data_fechas = ["Periodo", "Rango", "Fecha"];

        $("#RBFechas_IDocumentos").dxRadioGroup({
            items: data_fechas,
            value: data_fechas[0],
            layout: "horizontal",
            onValueChanged: function (data) {
                txt_hgi_Tipo_Fecha_Informe_Documentos = data.value;
                if (data.value == "Periodo") {
                    $("#FechaDesde_IDocumentos").dxDateBox({ visible: false });
                    $("#FechaHasta_IDocumentos").dxDateBox({ visible: false });
                }

                if (data.value == "Rango") {
                    $("#FechaDesde_IDocumentos").dxDateBox({ visible: true });
                    $("#FechaHasta_IDocumentos").dxDateBox({ visible: true });
                }

                if (data.value == "Fecha") {
                    $("#FechaDesde_IDocumentos").dxDateBox({ visible: true });
                    $("#FechaHasta_IDocumentos").dxDateBox({ visible: false });
                }
            }
        });

        $("#FechaDesde_IDocumentos").dxDateBox({
            type: "date",
            visible: false,
            value: new Date().toDateString(),
            displayFormat: "yyyy-MM-dd",
            onValueChanged: function (data) {
                if (data.value == "" || data.value == null) {
                    txt_hgi_Fecha_Desde_Informe_Documentos = null;
                } else {
                    txt_hgi_Fecha_Desde_Informe_Documentos = new Date(data.value).toDateString();
                }
            }, onKeyDown: function (data) { }
        });

        $("#FechaHasta_IDocumentos").dxDateBox({
            type: "date",
            visible: false,
            value: new Date().toDateString(),
            displayFormat: "yyyy-MM-dd",
            onValueChanged: function (data) {
                if (data.value == "" || data.value == null) {
                    txt_hgi_Fecha_Hasta_Informe_Documentos = null;
                } else {
                    txt_hgi_Fecha_Hasta_Informe_Documentos = new Date(data.value).toDateString();
                }
            }, onKeyDown: function (data) { }
        });

        $("#TxtExpresadoEn_IDocumentos").dxSelectBox({
            items: data_expresado_en,
            value: data_expresado_en[0],
            onValueChanged: function (data) {
                txt_hgi_Expresado_En_IDocumentos = data.value;
            }
        });

        $("#TxtCombo7_IDocumentos").dxSelectBox({
            items: Idocumento_combo7,
            showClearButton: true,
        });

        $("#TxtCombo8_IDocumentos").dxSelectBox({
            items: Idocumento_combo8,
            showClearButton: true,
        });

        function Evento_Lista_Informes() {
            if (txt_hgi_Informe_Documentos) {

                SrvInformes.ObtenerCampos(txt_hgi_Informe_Documentos).then(function (result) {
                    $("#txtInformeTitulo_IDocumentos").dxTextBox({
                        value: titulo_informe_defecto_IDocumentos,
                    });

                    CargarFiltros(result);
                    dataGrid_IDocumentos.option({ disabled: false });

                    $('#Lista_Plantillas_IDocumentos').dxSelectBox({ value: null });
                    CargarPlantillasInforme();
                });
            }
        }

        function CargarPlantillasInforme() {
            SrvPlantillas.ObtenerPlantillasInforme(txt_hgi_Informe_Documentos).then(function (result) {

                $("#BtnGuardarPlantillaInforme_IDocumentos").dxButton({ disabled: (Editar) ? false : true });
                $("#BtnEliminarPlantillaInforme_IDocumentos").dxButton({ disabled: (Eliminar) ? false : true });
                $("#BtnCopiarPlantillaInforme_IDocumentos").dxButton({ disabled: (Editar) ? false : true });

                $('#Lista_Plantillas_IDocumentos').dxSelectBox({
                    placeholder: "Seleccione una Plantilla",
                    dataSource: new DevExpress.data.ArrayStore({
                        data: result,
                        key: "IdSeguridad"
                    }),
                    displayExpr: "Plantilla",
                    valueExpr: "IdSeguridad",
                    acceptCustomValue: true,
                    searchEnabled: true,
                    inputAttr: {
                        id: "SlbListaPlantillas_IDocumentos",
                    },
                    onFocusOut: function (data) {
                        $('#Lista_Plantillas_IDocumentos').dxSelectBox({ placeholder: "" });
                        $('#SlbListaPlantillas_IDocumentos').val(txt_hgi_Plantilla_Filtros_IDocumentos);
                    },
                    onKeyUp: function (data) {
                        txt_hgi_Plantilla_Filtros_IDocumentos = $('#SlbListaPlantillas_IDocumentos').val();
                    },
                    onValueChanged: function (data) {

                        if (data.value != undefined) {
                            var datos_item = data.component.option('selectedItem');
                            txt_hgi_Plantilla_Filtros_IDocumentos = datos_item.Plantilla;
                            txt_hgi_Plantilla_Guid_IDocumentos = datos_item.IdSeguridad;

                            CargarPlantillaFiltros(datos_item, 'IDocumentos');
                        } else
                            txt_hgi_Plantilla_Filtros_IDocumentos = data.component.option('selectedItem');
                    }
                });
            });
        }

        function ConstruirFiltros() {

            if (dataGrid_IDocumentos.getDataSource()._items[0].TieneMaestro) {
                dataGrid_IDocumentos.getDataSource()._items[0].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IDocumentos_1]').val();
            }

            if (dataGrid_IDocumentos.getDataSource()._items[1].TieneMaestro) {
                dataGrid_IDocumentos.getDataSource()._items[1].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IDocumentos_2]').val();
            }

            if (dataGrid_IDocumentos.getDataSource()._items[2].TieneMaestro) {
                dataGrid_IDocumentos.getDataSource()._items[2].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IDocumentos_3]').val();
            }

            if (dataGrid_IDocumentos.getDataSource()._items[3].TieneMaestro) {
                dataGrid_IDocumentos.getDataSource()._items[3].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IDocumentos_4]').val();
            }

            if (dataGrid_IDocumentos.getDataSource()._items[4].TieneMaestro) {
                dataGrid_IDocumentos.getDataSource()._items[4].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IDocumentos_5]').val();
            }

            if (dataGrid_IDocumentos.getDataSource()._items[5].TieneMaestro) {
                dataGrid_IDocumentos.getDataSource()._items[5].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IDocumentos_6]').val();
            }

            if (dataGrid_IDocumentos.getDataSource()._items[6].TieneMaestro) {
                dataGrid_IDocumentos.getDataSource()._items[6].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IDocumentos_7]').val();
            }

            if (txt_hgi_Tipo_Fecha_Informe_Documentos == "Fecha")
                txt_hgi_Fecha_Hasta_Informe_Documentos = txt_hgi_Fecha_Desde_Informe_Documentos;

            var reporte = {
                InformePadre: "2310411",
                Informe: txt_hgi_Informe_Documentos,
                ExpresadoEn: txt_hgi_Expresado_En_IDocumentos,
                OptIntervalo: txt_hgi_Tipo_Fecha_Informe_Documentos,
                Fecha_Desde: txt_hgi_Fecha_Desde_Informe_Documentos,
                Fecha_Hasta: txt_hgi_Fecha_Hasta_Informe_Documentos,
                AGrupoRep: dataGrid_IDocumentos.getDataSource()._items,
                TblPlantilla_Plantilla: txt_hgi_Plantilla_Filtros_IDocumentos,
                Titulo_Informe: txt_hgi_Titulo_Informe_IDocumentos,
            }

            return reporte;
        }

        function CargarFiltros(Lista_Datos) {

            var Lista_Campos = [], Lista_Campos_Defecto = [];

            if (Lista_Datos != undefined) {
                Lista_Campos = Lista_Datos.ListaFiltros;
                Lista_Campos_Defecto = Lista_Datos.ListaCamposDefecto;
            }

            MostrarFiltros();

            dataGrid_IDocumentos = $("#Informes_IDocumentos").dxDataGrid({
                height: 310,
                dataSource: ProcesarCamposDefecto(Lista_Campos_Defecto),
                keyExpr: "ID",
                //focusedRowEnabled: true,
                showBorders: true,
                onContentReady: function (e) {
                    $('#Informes_IDocumentos .dx-row.dx-data-row.dx-column-lines').removeClass("dx-row dx-data-row dx-column-lines")
                },
                columns: [{
                    dataField: "ID",
                    width: 0,
                    visible: false
                },
				{
				    dataField: "Muestra",
				    caption: "Muestra",
				    width: "5%",
				    cellTemplate: function (container, options) {
				        $('<div id="Muestra_IDocumentos_' + options.data.ID + '" style="margin-top: 20%;"></div>').dxCheckBox({
				            value: options.data.Muestra,
				            onValueChanged: function (data) {
				                options.data.Muestra = data.value;
				            },
				        }).appendTo(container);
				    }
				},
				{
				    dataField: "Campo",
				    width: "15%",
				    cellTemplate: function (container, options) {
				        $('<div id="tCampo_IDocumentos_' + options.data.ID + '"></div>').dxSelectBox({
				            placeholder: "Seleccione el Campo",
				            dataSource: new DevExpress.data.ArrayStore({
				                data: Lista_Campos,
				                key: "Campo"
				            }),
				            inputAttr: {
				                id: "txtCampo_IDocumentos_" + options.data.ID,
				            },
				            searchEnabled: true,
				            displayExpr: "Campo",
				            valueExpr: "Campo",
				            value: SeleccionCampoDefecto(Lista_Campos, options.data.Campo).Campo,
				            onValueChanged: function (data) {

				                options.data.Campo = data.value;

				                if (data.value == null) {
				                    LimpiarFiltro(options.data.ID);
				                } else {
				                    cargarComboTabla(options.data.Campo, options.data.ID, Lista_Campos);
				                }

				            }, onSelectionChanged: function () {
				                if (options.data.CargaDefecto) {
				                    setTimeout(function (e) {
				                        cargarComboTabla(options.data.Campo, options.data.ID, Lista_Campos);
				                    }, 2000);
				                }
				            },
				            onKeyDown: function (data) {
				                if (data.event.key == "Enter") {
				                    $("#txt_filtro_Lista_Filtro_IDocumentos_" + options.data.ID).focus();
				                    $("#tCampo_" + options.data.ID).dxSelectBox("instance").close();
				                }
				            }
				        }).appendTo(container);
				    }
				},
				{
				    dataField: "Texto",
				    caption: "Texto",
				    width: "30%",
				    cellTemplate: function (container, options) {

				        $('<div id="Texto_Filtro_IDocumentos_' + options.data.ID + '"></div>').dxTextBox({
				            value: (options.data.Texto == "") ? "*" : options.data.Texto,
				            placeholder: "*",
				            inputAttr: {
				                style: "margin-left: 60px;"
				            },
				            visible: false,
				            onValueChanged: function (data) {
				                options.data.Texto = (data.value == "") ? "*" : data.value;
				            }
				        }).appendTo(container);

				        SrvComboTabla.ObtenerFiltro({
				            Titulo: "Datos",
				            Nombre: "Lista_Filtro_IDocumentos_" + options.data.ID,
				            ValidarVacio: true,
				            LargoCodigo: 3,
				            LargoTexto: 9,
				            EsFiltro: true,
				            index: 99999999,
				            Nombre_Function: "TeclaEnterInformeDocumentos_" + options.data.ID + "();",
				        }).then(function (Datos) {
				            $(Datos).appendTo(container);
				            setTimeout(function (e) {
				                asignarValorComboTabla(options.data.ID, options.value);
				            }, 4000);

				        });
				    }
				},
				{
				    dataField: "Sp",
				    caption: "Salto de Página",
				    width: 50,
				    cellTemplate: function (container, options) {
				        $('<div id="ChkSp_IDocumentos_' + options.data.ID + '"></div>').dxCheckBox({
				            value: options.data.Sp,
				            onValueChanged: function (data) {
				                options.data.Sp = data.value;

				            },
				        }).appendTo(container);
				    }
				},
				{
				    dataField: "Repite",
				    caption: "Repetición por Página",
				    width: "5%",
				    cellTemplate: function (container, options) {
				        $('<div id="ChkRepeticion_IDocumentos_' + options.data.ID + '"></div>').dxCheckBox({
				            value: options.data.Repite,
				            onValueChanged: function (data) {
				                options.data.Repite = data.value;

				            },
				        }).appendTo(container);
				    }
				},
				{
				    dataField: "Alto",
				    caption: "Alto de Pagina",
				    width: "5%",
				    cellTemplate: function (container, options) {
				        $('<div id="Alto_Pagina_IDocumentos_' + options.data.ID + '"></div>').dxNumberBox({
				            value: options.data.Alto,
				            onValueChanged: function (data) {
				                options.data.Alto = data.value;
				            }
				        }).appendTo(container);
				    }
				},
				{
				    dataField: "Borde",
				    caption: "Borde",
				    width: "10%",
				    cellTemplate: function (container, options) {
				        $('<div id="Borde_IDocumentos_' + options.data.ID + '"></div>').dxSelectBox({
				            dataSource: new DevExpress.data.ArrayStore({
				                data: data_bordes,
				                key: "ID"
				            }),
				            displayExpr: "Descripcion",
				            valueExpr: "ID",
				            value: options.data.Borde,
				            onValueChanged: function (data) {
				                options.data.Borde = data.value;
				            }
				        }).appendTo(container);
				    }
				},
				{
				    dataField: "OrdenC",
				    caption: "Campo Orden",
				    width: "10%",
				    cellTemplate: function (container, options) {
				        $('<div id="OrdenC_IDocumentos_' + options.data.ID + '"></div>').dxSelectBox({
				            dataSource: new DevExpress.data.ArrayStore({
				                data: Lista_Campo_Orden,
				                key: "ID"
				            }),
				            displayExpr: "Campo",
				            valueExpr: "ID",
				            value: options.data.OrdenC,
				            onValueChanged: function (data) {
				                options.data.OrdenC = data.value;
				            }
				        }).appendTo(container);
				    }
				},
				{
				    dataField: "OrdenAsc",
				    caption: "Orden",
				    width: "10%",
				    cellTemplate: function (container, options) {
				        $('<div id="OrdenAZ_IDocumentos_' + options.data.ID + '"></div>').dxSelectBox({
				            dataSource: new DevExpress.data.ArrayStore({
				                data: Lista_Orden_AZ,
				                key: "ID"
				            }),
				            displayExpr: "Descripcion",
				            valueExpr: "ID",
				            value: options.data.OrdenAsc,
				            onValueChanged: function (data) {
				                options.data.OrdenAsc = data.value;
				            }
				        }).appendTo(container);
				    }
				},
                ],
            }).dxDataGrid("instance");
        }

        function ProcesarCamposDefecto(Lista_Campos_Defecto) {
            var campos_defecto = [];

            if (Lista_Campos_Defecto != undefined) {
                var contador = 1, data = {};;
                for (var i = 0; i < Lista_Campos_Defecto.length; i++) {

                    data = {
                        TieneMaestro: false,
                        Muestra: Lista_Campos_Defecto[i].Muestra,
                        Campo: Lista_Campos_Defecto[i].Campo,
                        Texto: "",
                        ID: contador,
                        Sp: false,
                        Repite: false,
                        Alto: Lista_Campos_Defecto[i].Alto,
                        Borde: 0,
                        OrdenC: "Codigo",
                        OrdenAsc: true,
                        CargaDefecto: true,
                    };
                    contador++;
                    campos_defecto.push(data);
                }

                if (contador == 1)
                    return data_campos;

                for (var i = contador; i < 8; i++) {
                    data = {
                        TieneMaestro: false,
                        Muestra: false,
                        Campo: "",
                        Texto: "",
                        ID: contador,
                        Sp: false,
                        Repite: false,
                        Alto: "15",
                        Borde: 0,
                        OrdenC: "Codigo",
                        OrdenAsc: true,
                        CargaDefecto: false
                    };
                    contador++;
                    campos_defecto.push(data);
                }

            } else
                return data_campos;

            return campos_defecto;
        }

        function SeleccionCampoDefecto(Lista_Campos, OpcionItem) {

            if (Lista_Campos != undefined) {
                for (var i = 0; i < Lista_Campos.length; i++) {
                    if (Lista_Campos[i].Campo == OpcionItem)
                        return Lista_Campos[i];
                }
            }

            return "";
        }

        function MostrarFiltros() {
            if (txt_hgi_Informe_Documentos == "23104117") {
                $("#RBFechas_IDocumentos").dxRadioGroup({
                    value: data_fechas[1],
                });
            }
        }

        function LimpiarFiltro(id) {

            $('#ComboTabla_Lista_Filtro_IDocumentos_' + id).show();
            $('#Texto_Filtro_IDocumentos_' + id).dxTextBox({ visible: false });
            dataGrid_IDocumentos.options.dataSource[id - 1].Texto = "";
            switch (id) {
                case 1:
                    Bloquear_Lista_Filtro_IDocumentos_1();
                    Set_Lista_Filtro_IDocumentos_1("");
                    $('#ComboTabla_Lista_Filtro_IDocumentos_1').focus();
                    break;
                case 2:
                    Bloquear_Lista_Filtro_IDocumentos_2();
                    Set_Lista_Filtro_IDocumentos_2("");
                    $('#ComboTabla_Lista_Filtro_IDocumentos_2').focus();
                    break;
                case 3:
                    Bloquear_Lista_Filtro_IDocumentos_3();
                    Set_Lista_Filtro_IDocumentos_3("");
                    $('#ComboTabla_Lista_Filtro_IDocumentos_3').focus();
                    break;
                case 4:
                    Bloquear_Lista_Filtro_IDocumentos_4();
                    Set_Lista_Filtro_IDocumentos_4("");
                    $('#ComboTabla_Lista_Filtro_IDocumentos_4').focus();
                    break;
                case 5:
                    Bloquear_Lista_Filtro_IDocumentos_5();
                    Set_Lista_Filtro_IDocumentos_5("");
                    $('#ComboTabla_Lista_Filtro_IDocumentos_5').focus();
                    break;
                case 6:
                    Bloquear_Lista_Filtro_IDocumentos_6();
                    Set_Lista_Filtro_IDocumentos_6("");
                    $('#ComboTabla_Lista_Filtro_IDocumentos_6').focus();
                    break;
                case 7:
                    Bloquear_Lista_Filtro_IDocumentos_7();
                    Set_Lista_Filtro_IDocumentos_7("");
                    $('#ComboTabla_Lista_Filtro_IDocumentos_7').focus();
                    break;
            }

        }

        function cargarComboTabla(campo, id, lista_campos) {

            lista_campos.forEach(function (d) {
                var datos_servicio;
                if (campo == d.Campo) {

                    dataGrid_IDocumentos.getDataSource()._items[id - 1].Texto = "*";
                    if (d.ruta_servicio != "") {
                        dataGrid_IDocumentos.getDataSource()._items[id - 1].TieneMaestro = true;
                        //*******************
                        $.ajax({
                            url: sessionStorage.getItem("RutaServicios") + d.ruta_servicio + "?valida_permiso=false", type: 'GET',
                            headers:
							{
							    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
							},
                            success: function (result) {
                                datos_servicio = result;
                                switch (id) {
                                    case 1:
                                        Actualiza_Maestro_Lista_Filtro_IDocumentos_1(datos_servicio);
                                        Desbloquear_Lista_Filtro_IDocumentos_1();
                                        Set_Lista_Filtro_IDocumentos_1("");
                                        $('#ComboTabla_Lista_Filtro_IDocumentos_1').focus();
                                        break;
                                    case 2:
                                        Actualiza_Maestro_Lista_Filtro_IDocumentos_2(datos_servicio);
                                        Desbloquear_Lista_Filtro_IDocumentos_2();
                                        Set_Lista_Filtro_IDocumentos_2("");
                                        $('#ComboTabla_Lista_Filtro_IDocumentos_2').focus();
                                        break;
                                    case 3:
                                        Actualiza_Maestro_Lista_Filtro_IDocumentos_3(datos_servicio);
                                        Desbloquear_Lista_Filtro_IDocumentos_3();
                                        Set_Lista_Filtro_IDocumentos_3("");
                                        $('#ComboTabla_Lista_Filtro_IDocumentos_3').focus();
                                        break;
                                    case 4:
                                        Actualiza_Maestro_Lista_Filtro_IDocumentos_4(datos_servicio);
                                        Desbloquear_Lista_Filtro_IDocumentos_4();
                                        Set_Lista_Filtro_IDocumentos_4("");
                                        $('#ComboTabla_Lista_Filtro_IDocumentos_4').focus();
                                        break;
                                    case 5:
                                        Actualiza_Maestro_Lista_Filtro_IDocumentos_5(datos_servicio);
                                        Desbloquear_Lista_Filtro_IDocumentos_5();
                                        Set_Lista_Filtro_IDocumentos_5("");
                                        $('#ComboTabla_Lista_Filtro_IDocumentos_5').focus();
                                        break;
                                    case 6:
                                        Actualiza_Maestro_Lista_Filtro_IDocumentos_6(datos_servicio);
                                        Desbloquear_Lista_Filtro_IDocumentos_6();
                                        Set_Lista_Filtro_IDocumentos_6("");
                                        $('#ComboTabla_Lista_Filtro_IDocumentos_6').focus();
                                        break;
                                    case 7:
                                        Actualiza_Maestro_Lista_Filtro_IDocumentos_7(datos_servicio);
                                        Desbloquear_Lista_Filtro_IDocumentos_7();
                                        Set_Lista_Filtro_IDocumentos_7("");
                                        $('#ComboTabla_Lista_Filtro_IDocumentos_7').focus();
                                        break;
                                }
                            }
                        });

                        $('#ComboTabla_Lista_Filtro_IDocumentos_' + id).show();
                        $('#Texto_Filtro_IDocumentos_' + id).dxTextBox({ visible: false });
                    } else {
                        dataGrid_IDocumentos.getDataSource()._items[id - 1].TieneMaestro = false;
                        $('#ComboTabla_Lista_Filtro_IDocumentos_' + id).hide();
                        $('#Texto_Filtro_IDocumentos_' + id).dxTextBox({ visible: true });
                    }
                }
            });

        }

        $scope.TeclaEnterInformeDocumentos_1Ctrl = function (valor) {
            dataGrid_IDocumentos.getDataSource()._items[0].Texto = valor;
            setTimeout(function (e) {
                $('#txtCampo_IDocumentos_2').focus();
            }, 1000);
        }

        $scope.TeclaEnterInformeDocumentos_2Ctrl = function (valor) {
            dataGrid_IDocumentos.getDataSource()._items[1].Texto = valor;
            setTimeout(function (e) {
                $('#txtCampo_IDocumentos_3').focus();
            }, 1000);
        }

        $scope.TeclaEnterInformeDocumentos_3Ctrl = function (valor) {
            dataGrid_IDocumentos.getDataSource()._items[2].Texto = valor;
            setTimeout(function (e) {
                $('#txtCampo_IDocumentos_4').focus();
            }, 1000);
        }

        $scope.TeclaEnterInformeDocumentos_4Ctrl = function (valor) {
            dataGrid_IDocumentos.getDataSource()._items[3].Texto = valor;
            setTimeout(function (e) {
                $('#txtCampo_IDocumentos_5').focus();
            }, 1000);
        }

        $scope.TeclaEnterInformeDocumentos_5Ctrl = function (valor) {
            dataGrid_IDocumentos.getDataSource()._items[4].Texto = valor;
            setTimeout(function (e) {
                $('#txtCampo_IDocumentos_6').focus();
            }, 1000);
        }

        $scope.TeclaEnterInformeDocumentos_6Ctrl = function (valor) {
            dataGrid_IDocumentos.getDataSource()._items[5].Texto = valor;
            setTimeout(function (e) {
                $('#txtCampo_IDocumentos_7').focus();
            }, 1000);
        }

        $scope.TeclaEnterInformeDocumentos_7Ctrl = function (valor) {
            dataGrid_IDocumentos.getDataSource()._items[6].Texto = valor;
        }

        function asignarValorComboTabla(ID, Valor) {

            switch (ID) {
                case 1:
                    Set_Lista_Filtro_IDocumentos_1(Valor);
                    break;
                case 2:
                    Set_Lista_Filtro_IDocumentos_2(Valor);
                    break;
                case 3:
                    Set_Lista_Filtro_IDocumentos_3(Valor);
                    break;
                case 4:
                    Set_Lista_Filtro_IDocumentos_4(Valor);
                    break;
                case 5:
                    Set_Lista_Filtro_IDocumentos_5(Valor);
                    break;
                case 6:
                    Set_Lista_Filtro_IDocumentos_6(Valor);
                    break;
                case 7:
                    Set_Lista_Filtro_IDocumentos_7(Valor);
                    break;
            }
        }

    });

    data_campos = [
	{
	    TieneMaestro: false,
	    Muestra: false,
	    Campo: "",
	    Texto: "",
	    ID: 1,
	    Sp: false,
	    Repite: false,
	    Alto: "30",
	    Borde: 0,
	    OrdenC: "Codigo",
	    OrdenAsc: true,
	    CargaDefecto: false
	},
	{
	    TieneMaestro: false,
	    Muestra: false,
	    Campo: "",
	    Texto: "",
	    ID: 2,
	    Sp: false,
	    Repite: false,
	    Alto: "15",
	    Borde: 0,
	    OrdenC: "Codigo",
	    OrdenAsc: true,
	    CargaDefecto: false
	}, {
	    TieneMaestro: false,
	    Muestra: false,
	    Campo: "",
	    Texto: "",
	    ID: 3,
	    Sp: false,
	    Repite: false,
	    Alto: "15",
	    Borde: 0,
	    OrdenC: "Codigo",
	    OrdenAsc: true,
	    CargaDefecto: false
	}, {
	    TieneMaestro: false,
	    Muestra: false,
	    Campo: "",
	    Texto: "",
	    ID: 4,
	    Sp: false,
	    Repite: false,
	    Alto: "15",
	    Borde: 0,
	    OrdenC: "Codigo",
	    OrdenAsc: true,
	    CargaDefecto: false
	}, {
	    TieneMaestro: false,
	    Muestra: false,
	    Campo: "",
	    Texto: "",
	    ID: 5,
	    Sp: false,
	    Repite: false,
	    Alto: "15",
	    Borde: 0,
	    OrdenC: "Codigo",
	    OrdenAsc: true,
	    CargaDefecto: false
	}, {
	    TieneMaestro: false,
	    Muestra: false,
	    Campo: "",
	    Texto: "",
	    ID: 6,
	    Sp: false,
	    Repite: false,
	    Alto: "15",
	    Borde: 0,
	    OrdenC: "Codigo",
	    OrdenAsc: true,
	    CargaDefecto: false
	}, {
	    TieneMaestro: false,
	    Muestra: false,
	    Campo: "",
	    Texto: "",
	    ID: 7,
	    Sp: false,
	    Repite: false,
	    Alto: "15",
	    Borde: 0,
	    OrdenC: "Codigo",
	    OrdenAsc: true,
	    CargaDefecto: false
	}
    ];

    var data_expresado_en = ["Pesos", "Miles", "Millones"];

    var Idocumento_combo7 = ["Impuesto1", "Impuesto2"];

    var Idocumento_combo8 = ["Impuesto1", "Impuesto2"];

    //0 Ninguno, 1 Izquierda, 2 Arriba, 4 Derecha, 8 Abajo, 15 todo, 14 Izquieda-Derecha, 28 Arriba-Abajo, 29 Izquieda-Derecha-Arriba</param>
    var data_bordes = [
	{ ID: 0, Descripcion: "Ninguno", icon: "" },
	{
	    ID: 2, Descripcion: "Arriba", icon: ""
	},
	{
	    ID: 8, Descripcion: "Abajo", icon: ""
	},
	{
	    ID: 28, Descripcion: "Arriba-Abajo", icon: ""
	},
	{
	    ID: 15, Descripcion: "Todo", icon: ""
	},
	{
	    ID: 1, Descripcion: "Izquierda", icon: ""
	},
	{
	    ID: 4, Descripcion: "Derecha", icon: ""
	},
	{
	    ID: 14, Descripcion: "Izquierda-Derecha", icon: ""
	},
	{
	    ID: 29, Descripcion: "Izquieda-Derecha-Arriba", icon: ""
	},
    ];

    var Lista_Orden_AZ = [{ ID: true, Descripcion: "A-Z" }, { ID: false, Descripcion: "Z-A" }];

    Lista_Campo_Orden = [{ Campo: "Código", ID: "Codigo", }, { Campo: "Descripción", ID: "Descripcion", }];

});



function TeclaEnterInformeDocumentos_1() {

    angular.element('#InformesDocumentosController').scope().TeclaEnterInformeDocumentos_1Ctrl(txt_hgi_Lista_Filtro_IDocumentos_1);
}

function TeclaEnterInformeDocumentos_2() {

    angular.element('#InformesDocumentosController').scope().TeclaEnterInformeDocumentos_2Ctrl(txt_hgi_Lista_Filtro_IDocumentos_2);
}
function TeclaEnterInformeDocumentos_3() {

    angular.element('#InformesDocumentosController').scope().TeclaEnterInformeDocumentos_3Ctrl(txt_hgi_Lista_Filtro_IDocumentos_3);
}
function TeclaEnterInformeDocumentos_4() {

    angular.element('#InformesDocumentosController').scope().TeclaEnterInformeDocumentos_4Ctrl(txt_hgi_Lista_Filtro_IDocumentos_4);
}
function TeclaEnterInformeDocumentos_5() {

    angular.element('#InformesDocumentosController').scope().TeclaEnterInformeDocumentos_5Ctrl(txt_hgi_Lista_Filtro_IDocumentos_5);
}
function TeclaEnterInformeDocumentos_6() {

    angular.element('#InformesDocumentosController').scope().TeclaEnterInformeDocumentos_6Ctrl(txt_hgi_Lista_Filtro_IDocumentos_6);
}
function TeclaEnterInformeDocumentos_7() {

    angular.element('#InformesDocumentosController').scope().TeclaEnterInformeDocumentos_7Ctrl(txt_hgi_Lista_Filtro_IDocumentos_7);
}
