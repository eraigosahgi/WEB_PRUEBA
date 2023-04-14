var dataGrid_IPedidos;

app.controller('InformesPedidosController', function InfoFiltrosrmesPedidosController($scope, $rootScope, $location, SrvListaGenerica, SrvComboTabla, SrvInformes, SrvEmpresas, SrvPlantillas) {

	var txt_hgi_Fecha_Desde_Informe_Pedidos = new Date().toDateString();
	var txt_hgi_Fecha_Hasta_Informe_Pedidos = new Date().toDateString();
	var txt_hgi_Informe_Pedidos;
	var txt_hgi_Plantilla_Filtros_IPedidos, txt_hgi_Plantilla_Guid_IPedidos;
	var txt_hgi_Titulo_Informe_IPedidos;
	var Ingresar, Editar, Eliminar, titulo_informe_defecto_IPedidos;
	var txt_hgi_Tipo_Fecha_Informe_Pedidos = "Periodo";
	var txt_hgi_Expresado_En_IPedidos = "Pesos";
	var txt_hgi_post_fechado_IPedidos = "Incluye";
	var txt_hgi_tipo_Pedidos_IPedidos = "CxC";
	var txt_hgi_Filtro1_IPedidos = false, txt_hgi_Filtro2_IPedidos = false, txt_hgi_Filtro3_IPedidos = false, txt_hgi_Filtro4_IPedidos = false;
	var txt_hgi_Columna1_IPedidos = "";
	var txt_hgi_Texto1_IPedidos = 0;
	var txt_hgi_RgTipo1_IPedidos;
	var txt_hgi_diasI_IPedidos = 0;
	var txt_hgi_diasF_IPedidos = 0;
	var combotablaGenerico;

	$('#Lista_Informes_IPedidos').dxSelectBox({
		placeholder: "",
	});

	$('#Lista_Plantillas_IPedidos').dxSelectBox({
		placeholder: "Seleccione una Plantilla",
	});

	SrvListaGenerica.ObtenerFiltro({
		Nombre: 'Usuario_IPedidos',
		Titulo: 'Usuario',
		urlapi: '/api/Usuarios/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		index: 1,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "StrIdUsuario",
		Campo_Descripcion: "StrNombre",
	}).then(function (Datos) {
		$scope.txtPlantillaFiltros_Usuario_IPedidos = Datos;
	});

	$("#BtnCancelarCopiaPlantillaFiltros_IPedidos").dxButton({
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros_IPedidos');
		}
	});

	$("#BtnGuardarCopiaPlantillaFiltros_IPedidos").dxButton({
		icon: "copy",
		text: "Copiar",
		type: "default",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros_IPedidos');
			SrvPlantillas.CopiarPlantilla(txt_hgi_Informe_Pedidos, txt_hgi_Plantilla_Guid_IPedidos, txt_hgi_Usuario_IPedidos).then(function (result) {
				LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + result.Usuario, 'btn btn-success', 'Aceptar');
			});
		}
	});

	$("#txtInformeTitulo_IPedidos").dxTextBox({
		value: "",
		showClearButton: true,
		placeholder: "Título del Informe",
		onValueChanged: function (data) {
			txt_hgi_Titulo_Informe_IPedidos = data.value;
		}
	});

	//Consultar lista de informes a los que tiene permiso	
	SrvInformes.ObtenerInformes("2310414").then(function (result) {

		$('#Lista_Informes_IPedidos').dxSelectBox({
			placeholder: "Seleccione el Informe",
			dataSource: new DevExpress.data.ArrayStore({
				data: result,
				key: "Opcion"
			}),
			displayExpr: "Descripcion",
			valueExpr: "Opcion",

			onValueChanged: function (data) {
				txt_hgi_Informe_Pedidos = data.value;

				var datos_item = data.component.option('selectedItem');
				Ingresar = datos_item.Ingresar;
				Editar = datos_item.Editar;
				Eliminar = datos_item.Eliminar;

				titulo_informe_defecto_IPedidos = datos_item.Descripcion;

				$("#txtInformeTitulo_IPedidos").dxTextBox({
					value: titulo_informe_defecto_IPedidos,
				});

				//*******************
				Evento_Lista_Informes();
				//*******************
			}
		})

		CargarFiltros();
		dataGrid_IPedidos.option({ disabled: true });

		$("#BtnGuardarPlantillaInforme_IPedidos").dxButton({
			icon: "save",
			hint: "Guardar Plantilla",
			onClick: function (e) {
				if (!txt_hgi_Informe_Pedidos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_IPedidos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar o digitar el nombre de plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					var filtros = ConstruirFiltros();
					SrvPlantillas.Guardar(filtros).then(function (result) {
						CargarPlantillasInforme();
					});
				}
			}
		});

		$("#BtnEliminarPlantillaInforme_IPedidos").dxButton({
			icon: "clear",
			hint: "Eliminar Plantilla",
			onClick: function (e) {
				if (!txt_hgi_Informe_Pedidos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_IPedidos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					SrvPlantillas.Eliminar(txt_hgi_Informe_Pedidos, txt_hgi_Plantilla_Filtros_IPedidos).then(function (result) {
						Evento_Lista_Informes();
					});
				}
			}
		});

		$("#BtnCopiarPlantillaInforme_IPedidos").dxButton({
			icon: "copy",
			hint: "Copiar Plantilla",
			onClick: function (e) {

				if (!txt_hgi_Informe_Pedidos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_IPedidos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					abrirModal("modal_CopiaPlantillaFiltros_IPedidos");
				}

			}
		});

		$("#BtnCargarPlantillaDefectoInforme_IPedidos").dxButton({
			icon: "refresh",
			hint: "Cargar Plantilla Defecto",
			onClick: function (e) {

				if (!txt_hgi_Informe_Pedidos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
				else {
					Evento_Lista_Informes();
					CargarFiltros();
				}

			}
		});

		$("#BtnGenerar_IPedidos").dxButton({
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

						OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/Informes.aspx", {
							auth: JSON.stringify(datos),
							grupo_reporte: JSON.stringify(reporte)
						});

					}
				});
			}
		});

		$("#RBFechas_IPedidos").dxRadioGroup({
			items: data_fechas,
			value: data_fechas[0],
			layout: "horizontal",
			onValueChanged: function (data) {
				txt_hgi_Tipo_Fecha_Informe_Pedidos = data.value;

				var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
				var anyo = datos_usuario[0].IntAnoAd;
				var periodo = datos_usuario[0].IntPeriodoAd;

				var fecha_base = new Date();

				if (data.value == "Periodo") {

					txt_hgi_Fecha_Desde_Informe_Pedidos = new Date(anyo, periodo, 1).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Pedidos = new Date(anyo, periodo + 1, 1).toDateString();

					$("#FechaDesde_IPedidos").dxDateBox({ visible: false, value: txt_hgi_Fecha_Desde_Informe_Pedidos });
					$("#FechaHasta_IPedidos").dxDateBox({ visible: false, value: txt_hgi_Fecha_Hasta_Informe_Pedidos });
				}

				if (data.value == "Rango") {
					txt_hgi_Fecha_Desde_Informe_Pedidos = new Date(anyo, periodo - 1, 1).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Pedidos = new Date(anyo, periodo - 1, fecha_base.getDate()).toDateString();

					$("#FechaDesde_IPedidos").dxDateBox({ visible: true, value: txt_hgi_Fecha_Desde_Informe_Pedidos });
					$("#FechaHasta_IPedidos").dxDateBox({ visible: true, value: txt_hgi_Fecha_Hasta_Informe_Pedidos });
				}

				if (data.value == "Fecha") {
					txt_hgi_Fecha_Desde_Informe_Pedidos = new Date(fecha_base).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Pedidos = new Date(fecha_base).toDateString();

					$("#FechaDesde_IPedidos").dxDateBox({ visible: true, value: txt_hgi_Fecha_Desde_Informe_Pedidos });
					$("#FechaHasta_IPedidos").dxDateBox({ visible: false, value: txt_hgi_Fecha_Hasta_Informe_Pedidos });
				}

			}
		});

		$("#FechaDesde_IPedidos").dxDateBox({
			type: "date",
			visible: false,
			value: new Date().toDateString(),
			displayFormat: "yyyy-MM-dd",
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					txt_hgi_Fecha_Desde_Informe_Pedidos = null;
				} else {
					txt_hgi_Fecha_Desde_Informe_Pedidos = new Date(data.value).toDateString();
				}
			}
			, onKeyDown: function (data) {

			}

		});

		$("#FechaHasta_IPedidos").dxDateBox({
			type: "date",
			visible: false,
			value: new Date().toDateString(),
			displayFormat: "yyyy-MM-dd",
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					txt_hgi_Fecha_Hasta_Informe_Pedidos = null;
				} else {
					txt_hgi_Fecha_Hasta_Informe_Pedidos = new Date(data.value).toDateString();
				}
			}
			, onKeyDown: function (data) {

			}

		});

		$("#TxtExpresadoEn_IPedidos").dxSelectBox({
			items: data_expresado_en,
			value: data_expresado_en[0],
			onValueChanged: function (data) {
				txt_hgi_Expresado_En_IPedidos = data.value;
			}
		});

		$("#ChkFiltro1_IPedidos").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro1_IPedidos = data.value;
			}
		});

		$("#ChkFiltro2_IPedidos").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro2_IPedidos = data.value;
			}
		});

		$("#ChkFiltro3_IPedidos").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro3_IPedidos = data.value;
			}
		});

		$("#ChkFiltro4_IPedidos").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro4_IPedidos = data.value;
			}
		});

		//$("#CboColumna1").dxSelectBox({
		//	width: '60%',
		//	placeholder: "",
		//	onValueChanged: function (data) {
		//		txt_hgi_Columna1_IPedidos = data.value;
		//	}
		//});

		function Evento_Lista_Informes() {
			if (txt_hgi_Informe_Pedidos) {

				SrvInformes.ObtenerCamposPedidos(txt_hgi_Informe_Pedidos).then(function (result) {
					$("#txtInformeTitulo_IPedidos").dxTextBox({
						value: titulo_informe_defecto_IPedidos,
					});

					CargarFiltros(result);
					dataGrid_IPedidos.option({ disabled: false });

					$('#Lista_Plantillas_IPedidos').dxSelectBox({ value: null });
					CargarPlantillasInforme();
				});
			}
		}

		function CargarPlantillasInforme() {
			SrvPlantillas.ObtenerPlantillasInforme(txt_hgi_Informe_Pedidos).then(function (result) {

				$("#BtnGuardarPlantillaInforme_IPedidos").dxButton({ disabled: (Editar) ? false : true });
				$("#BtnEliminarPlantillaInforme_IPedidos").dxButton({ disabled: (Eliminar) ? false : true });
				$("#BtnCopiarPlantillaInforme_IPedidos").dxButton({ disabled: (Editar) ? false : true });

				$('#Lista_Plantillas_IPedidos').dxSelectBox({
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
						id: "SlbListaPlantillas_IPedidos",
					},
					onFocusOut: function (data) {
						$('#Lista_Plantillas_IPedidos').dxSelectBox({ placeholder: "" });
						$('#SlbListaPlantillas_IPedidos').val(txt_hgi_Plantilla_Filtros_IPedidos);
					},
					onKeyUp: function (data) {
						txt_hgi_Plantilla_Filtros_IPedidos = $('#SlbListaPlantillas_IPedidos').val();
					},
					onValueChanged: function (data) {

						if (data.value != undefined) {
							var datos_item = data.component.option('selectedItem');
							txt_hgi_Plantilla_Filtros_IPedidos = datos_item.Plantilla;
							txt_hgi_Plantilla_Guid_IPedidos = datos_item.IdSeguridad;

							CargarPlantillaFiltros(datos_item, 'IPedidos');
							CargarFiltrosPorInforme(datos_item);
						} else
							txt_hgi_Plantilla_Filtros_IPedidos = data.component.option('selectedItem');
					}
				});
			});
		}

		function CargarFiltrosPorInforme(datos_item) {
			if (txt_hgi_Informe_Pedidos == "23104141") {

				$("#ChkFiltro2_IPedidos").dxCheckBox({
					value: datos_item.IntChk2,
				});

				$("#ChkFiltro3_IPedidos").dxCheckBox({
					value: datos_item.IntChk3,
				});

				$("#ChkFiltro4_IPedidos").dxCheckBox({
					value: datos_item.IntChk4,
				});
			}
		}

		function ConstruirFiltros() {

			if (dataGrid_IPedidos.getDataSource()._items[0].TieneMaestro) {
				dataGrid_IPedidos.getDataSource()._items[0].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IPedidos_1]').val();
			}

			if (dataGrid_IPedidos.getDataSource()._items[1].TieneMaestro) {
				dataGrid_IPedidos.getDataSource()._items[1].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IPedidos_2]').val();
			}

			if (dataGrid_IPedidos.getDataSource()._items[2].TieneMaestro) {
				dataGrid_IPedidos.getDataSource()._items[2].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IPedidos_3]').val();
			}

			if (dataGrid_IPedidos.getDataSource()._items[3].TieneMaestro) {
				dataGrid_IPedidos.getDataSource()._items[3].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IPedidos_4]').val();
			}

			if (dataGrid_IPedidos.getDataSource()._items[4].TieneMaestro) {
				dataGrid_IPedidos.getDataSource()._items[4].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IPedidos_5]').val();
			}

			if (dataGrid_IPedidos.getDataSource()._items[5].TieneMaestro) {
				dataGrid_IPedidos.getDataSource()._items[5].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IPedidos_6]').val();
			}

			if (dataGrid_IPedidos.getDataSource()._items[6].TieneMaestro) {
				dataGrid_IPedidos.getDataSource()._items[6].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IPedidos_7]').val();
			}

			if (txt_hgi_Tipo_Fecha_Informe_Pedidos == "Fecha")
				txt_hgi_Fecha_Hasta_Informe_Pedidos = txt_hgi_Fecha_Desde_Informe_Pedidos;

			var reporte = {
				InformePadre: "2310414",
				Informe: txt_hgi_Informe_Pedidos,
				ExpresadoEn: txt_hgi_Expresado_En_IPedidos,
				PostFechado: txt_hgi_post_fechado_IPedidos,
				RgTipoPedidos: txt_hgi_tipo_Pedidos_IPedidos,
				OptIntervalo: txt_hgi_Tipo_Fecha_Informe_Pedidos,
				Filtro1: txt_hgi_Filtro1_IPedidos,
				Filtro2: txt_hgi_Filtro2_IPedidos,
				Filtro3: txt_hgi_Filtro3_IPedidos,
				Filtro4: txt_hgi_Filtro4_IPedidos,
				Combo1: txt_hgi_Columna1_IPedidos,
				DiasI: txt_hgi_diasI_IPedidos,
				DiasF: txt_hgi_diasF_IPedidos,
				Fecha_Desde: txt_hgi_Fecha_Desde_Informe_Pedidos,
				Fecha_Hasta: txt_hgi_Fecha_Hasta_Informe_Pedidos,
				AGrupoRep: dataGrid_IPedidos.getDataSource()._items,
				TblPlantilla_Plantilla: txt_hgi_Plantilla_Filtros_IPedidos,
				Titulo_Informe: txt_hgi_Titulo_Informe_IPedidos,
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

			dataGrid_IPedidos = $("#Informes").dxDataGrid({
				height: 310,
				dataSource: ProcesarCamposDefecto(Lista_Campos_Defecto),
				keyExpr: "ID",
				//focusedRowEnabled: true,
				showBorders: true,
				onContentReady: function (e) {
					$('#Informes .dx-row.dx-data-row.dx-column-lines').removeClass("dx-row dx-data-row dx-column-lines")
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
						$('<div id="Muestra_IPedidos_' + options.data.ID + '" style="margin-top: 20%;"></div>').dxCheckBox({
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
						$('<div id="tCampo_IPedidos_' + options.data.ID + '"></div>').dxSelectBox({
							placeholder: "Seleccione el Campo",
							dataSource: new DevExpress.data.ArrayStore({
								data: Lista_Campos,
								key: "Campo"
							}),
							inputAttr: {
								id: "txtCampo_IPedidos_IPedidos_" + options.data.ID,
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
									$("#txt_filtro_Lista_Filtro_IPedidos_" + options.data.ID).focus();
									$("#tCampo_IPedidos_" + options.data.ID).dxSelectBox("instance").close();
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

						$('<div id="Texto_Filtro_IPedidos_' + options.data.ID + '"></div>').dxTextBox({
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
							Nombre: "Lista_Filtro_IPedidos_" + options.data.ID,
							ValidarVacio: true,
							LargoCodigo: 3,
							LargoTexto: 9,
							EsFiltro: true,
							index: 99999999,
							Nombre_Function: "TeclaEnterInformePedidos_" + options.data.ID + "();",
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
						$('<div id="ChkSp_IPedidos_' + options.data.ID + '"></div>').dxCheckBox({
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
						$('<div id="ChkRepeticion_IPedidos_' + options.data.ID + '"></div>').dxCheckBox({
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
						$('<div id="Alto_Pagina_IPedidos_' + options.data.ID + '"></div>').dxNumberBox({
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
						$('<div id="Borde_IPedidos_' + options.data.ID + '"></div>').dxSelectBox({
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
						$('<div id="OrdenC_IPedidos_' + options.data.ID + '"></div>').dxSelectBox({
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
						$('<div id="OrdenAZ_IPedidos_' + options.data.ID + '"></div>').dxSelectBox({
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
						Texto: Lista_Campos_Defecto[i].Texto,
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
						CargaDefecto: false,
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
			$("#ChkFiltro1_IPedidos").dxCheckBox({ visible: false, text: '' });
			$("#ChkFiltro2_IPedidos").dxCheckBox({ visible: true, text: 'Detalle' });
			$("#ChkFiltro3_IPedidos").dxCheckBox({ visible: true, text: 'Observaciones' });
			$("#ChkFiltro4_IPedidos").dxCheckBox({ visible: true, text: 'Mostrar Cantidad Doc.' });

			//Pendientes
			if (txt_hgi_Informe_Pedidos == "23104141") {
				$("#RBFechas_IPedidos").dxRadioGroup({ disabled: false, value: data_fechas[2] });
				$("#ChkFiltro2_IPedidos").dxCheckBox({ visible: true, text: 'Detalle', value: false });
				$("#ChkFiltro3_IPedidos").dxCheckBox({ visible: true, text: 'Observaciones', value: false });
				$("#ChkFiltro4_IPedidos").dxCheckBox({ visible: true, text: 'Mostrar Cantidad Doc.', value: false });
			}
		}

		function LimpiarFiltro(id) {

			$('#ComboTabla_Lista_Filtro_IPedidos_' + id).show();
			$('#Texto_Filtro_IPedidos_' + id).dxTextBox({ visible: false });
			dataGrid_IPedidos.getDataSource()._items[id - 1].Texto = "";
			switch (id) {
				case 1:
					Bloquear_Lista_Filtro_IPedidos_1();
					Set_Lista_Filtro_IPedidos_1("");
					$('#ComboTabla_Lista_Filtro_IPedidos_1').focus();
					break;
				case 2:
					Bloquear_Lista_Filtro_IPedidos_2();
					Set_Lista_Filtro_IPedidos_2("");
					$('#ComboTabla_Lista_Filtro_IPedidos_2').focus();
					break;
				case 3:
					Bloquear_Lista_Filtro_IPedidos_3();
					Set_Lista_Filtro_IPedidos_3("");
					$('#ComboTabla_Lista_Filtro_IPedidos_3').focus();
					break;
				case 4:
					Bloquear_Lista_Filtro_IPedidos_4();
					Set_Lista_Filtro_IPedidos_4("");
					$('#ComboTabla_Lista_Filtro_IPedidos_4').focus();
					break;
				case 5:
					Bloquear_Lista_Filtro_IPedidos_5();
					Set_Lista_Filtro_IPedidos_5("");
					$('#ComboTabla_Lista_Filtro_IPedidos_5').focus();
					break;
				case 6:
					Bloquear_Lista_Filtro_IPedidos_6();
					Set_Lista_Filtro_IPedidos_6("");
					$('#ComboTabla_Lista_Filtro_IPedidos_6').focus();
					break;
				case 7:
					Bloquear_Lista_Filtro_IPedidos_7();
					Set_Lista_Filtro_IPedidos_7("");
					$('#ComboTabla_Lista_Filtro_IPedidos_7').focus();
					break;
			}

		}

		function cargarComboTabla(campo, id, lista_campos) {

			lista_campos.forEach(function (d) {
				var datos_servicio;
				if (campo == d.Campo) {
					dataGrid_IPedidos.getDataSource()._items[id - 1].Texto = "*";
					if (d.ruta_servicio != "") {
						dataGrid_IPedidos.getDataSource()._items[id - 1].TieneMaestro = true;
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
										Actualiza_Maestro_Lista_Filtro_IPedidos_1(datos_servicio);
										Desbloquear_Lista_Filtro_IPedidos_1();
										Set_Lista_Filtro_IPedidos_1("");
										$('#ComboTabla_Lista_Filtro_IPedidos_1').focus();
										break;
									case 2:
										Actualiza_Maestro_Lista_Filtro_IPedidos_2(datos_servicio);
										Desbloquear_Lista_Filtro_IPedidos_2();
										Set_Lista_Filtro_IPedidos_2("");
										$('#ComboTabla_Lista_Filtro_IPedidos_2').focus();
										break;
									case 3:
										Actualiza_Maestro_Lista_Filtro_IPedidos_3(datos_servicio);
										Desbloquear_Lista_Filtro_IPedidos_3();
										Set_Lista_Filtro_IPedidos_3("");
										$('#ComboTabla_Lista_Filtro_IPedidos_3').focus();
										break;
									case 4:
										Actualiza_Maestro_Lista_Filtro_IPedidos_4(datos_servicio);
										Desbloquear_Lista_Filtro_IPedidos_4();
										Set_Lista_Filtro_IPedidos_4("");
										$('#ComboTabla_Lista_Filtro_IPedidos_4').focus();
										break;
									case 5:
										Actualiza_Maestro_Lista_Filtro_IPedidos_5(datos_servicio);
										Desbloquear_Lista_Filtro_IPedidos_5();
										Set_Lista_Filtro_IPedidos_5("");
										$('#ComboTabla_Lista_Filtro_IPedidos_5').focus();
										break;
									case 6:
										Actualiza_Maestro_Lista_Filtro_IPedidos_6(datos_servicio);
										Desbloquear_Lista_Filtro_IPedidos_6();
										Set_Lista_Filtro_IPedidos_6("");
										$('#ComboTabla_Lista_Filtro_IPedidos_6').focus();
										break;
									case 7:
										Actualiza_Maestro_Lista_Filtro_IPedidos_7(datos_servicio);
										Desbloquear_Lista_Filtro_IPedidos_7();
										Set_Lista_Filtro_IPedidos_7("");
										$('#ComboTabla_Lista_Filtro_IPedidos_7').focus();
										break;
								}
							}
						});

						$('#ComboTabla_Lista_Filtro_IPedidos_' + id).show();
						$('#Texto_Filtro_IPedidos_' + id).dxTextBox({ visible: false });
					} else {
						dataGrid_IPedidos.getDataSource()._items[id - 1].TieneMaestro = false;
						$('#ComboTabla_Lista_Filtro_IPedidos_' + id).hide();
						$('#Texto_Filtro_IPedidos_' + id).dxTextBox({ visible: true });
					}
				}
			});

		}

		$scope.TeclaEnterInformePedidos_1Ctrl = function (valor) {
			dataGrid_IPedidos.getDataSource()._items[0].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IPedidos_2').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformePedidos_2Ctrl = function (valor) {
			dataGrid_IPedidos.getDataSource()._items[1].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IPedidos_3').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformePedidos_3Ctrl = function (valor) {
			dataGrid_IPedidos.getDataSource()._items[2].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IPedidos_4').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformePedidos_4Ctrl = function (valor) {
			dataGrid_IPedidos.getDataSource()._items[3].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IPedidos_5').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformePedidos_5Ctrl = function (valor) {
			dataGrid_IPedidos.getDataSource()._items[4].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IPedidos_6').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformePedidos_6Ctrl = function (valor) {
			dataGrid_IPedidos.getDataSource()._items[5].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IPedidos_7').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformePedidos_7Ctrl = function (valor) {
			dataGrid_IPedidos.getDataSource()._items[6].Texto = valor;
		}

		function asignarValorComboTabla(ID, Valor) {

			switch (ID) {
				case 1:
					Set_Lista_Filtro_IPedidos_1(Valor);
					break;
				case 2:
					Set_Lista_Filtro_IPedidos_2(Valor);
					break;
				case 3:
					Set_Lista_Filtro_IPedidos_3(Valor);
					break;
				case 4:
					Set_Lista_Filtro_IPedidos_4(Valor);
					break;
				case 5:
					Set_Lista_Filtro_IPedidos_5(Valor);
					break;
				case 6:
					Set_Lista_Filtro_IPedidos_6(Valor);
					break;
				case 7:
					Set_Lista_Filtro_IPedidos_7(Valor);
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

	var data_fechas = ["Periodo", "Rango", "Fecha"];

	var data_expresado_en = ["Pesos", "Miles", "Millones"];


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

	var Lista_Orden_AZ = [
	{ ID: true, Descripcion: "A-Z" },
	{
		ID: false, Descripcion: "Z-A"
	}
	];

	Lista_Campo_Orden = [
	{
		Campo: "Código",
		ID: "Codigo",
	}, {
		Campo: "Descripción",
		ID: "Descripcion",
	}]

});

function TeclaEnterInformePedidos_1() { angular.element('#InformesPedidosController').scope().TeclaEnterInformePedidos_1Ctrl(txt_hgi_Lista_Filtro_IPedidos_1); }
function TeclaEnterInformePedidos_2() { angular.element('#InformesPedidosController').scope().TeclaEnterInformePedidos_2Ctrl(txt_hgi_Lista_Filtro_IPedidos_2); }
function TeclaEnterInformePedidos_3() { angular.element('#InformesPedidosController').scope().TeclaEnterInformePedidos_3Ctrl(txt_hgi_Lista_Filtro_IPedidos_3); }
function TeclaEnterInformePedidos_4() { angular.element('#InformesPedidosController').scope().TeclaEnterInformePedidos_4Ctrl(txt_hgi_Lista_Filtro_IPedidos_4); }
function TeclaEnterInformePedidos_5() { angular.element('#InformesPedidosController').scope().TeclaEnterInformePedidos_5Ctrl(txt_hgi_Lista_Filtro_IPedidos_5); }
function TeclaEnterInformePedidos_6() { angular.element('#InformesPedidosController').scope().TeclaEnterInformePedidos_6Ctrl(txt_hgi_Lista_Filtro_IPedidos_6); }
function TeclaEnterInformePedidos_7() { angular.element('#InformesPedidosController').scope().TeclaEnterInformePedidos_7Ctrl(txt_hgi_Lista_Filtro_IPedidos_7); }