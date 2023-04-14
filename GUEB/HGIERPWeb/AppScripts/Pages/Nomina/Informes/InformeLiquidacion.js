
var dataGrid_ILiquidacion;

app.controller('InformesNomLiquidacionController', function InformesNomLiquidacionController($scope, $rootScope, $location, SrvListaGenerica, SrvComboTabla, SrvInformes, SrvPlantillas) {

	var txt_hgi_Fecha_Desde_Informe_Liquidacion = new Date().toDateString();
	var txt_hgi_Fecha_Hasta_Informe_Liquidacion = new Date().toDateString();
	var txt_hgi_Informe_Liquidacion;
	var txt_hgi_Plantilla_Filtros_ILiquidacion, txt_hgi_Plantilla_Guid_ILiquidacion;
	var txt_hgi_Titulo_Informe_ILiquidacion;
	var Ingresar, Editar, Eliminar, titulo_informe_defecto_ILiquidacion;
	var txt_hgi_Tipo_Fecha_Informe_Liquidacion = "Periodo";
	var txt_hgi_Expresado_En_ILiquidacion = "Pesos";
	var txt_hgi_Filtro1_ILiquidacion = false;
	var txt_hgi_Filtro3_ILiquidacion = false;
	var txt_hgi_Observaciones_ILiquidacion = false;
	var combotablaGenerico;

	$('#Lista_Informes_ILiquidacion').dxSelectBox({
		placeholder: "",
	});

	$('#Lista_Plantillas_ILiquidacion').dxSelectBox({
		placeholder: "Seleccione una Plantilla",
	});

	SrvListaGenerica.ObtenerFiltro({
		Nombre: 'Usuario_ILiquidacion',
		Titulo: 'Usuario',
		urlapi: '/api/Usuarios/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		index: 1,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "StrIdUsuario",
		Campo_Descripcion: "StrNombre",
	}).then(function (Datos) {
		$scope.txtPlantillaFiltros_Usuario_ILiquidacion = Datos;
	});

	$("#BtnCancelarCopiaPlantillaFiltros_ILiquidacion").dxButton({
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros_ILiquidacion');
		}
	});

	$("#BtnGuardarCopiaPlantillaFiltros_ILiquidacion").dxButton({
		icon: "copy",
		text: "Copiar",
		type: "default",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros_ILiquidacion');
			SrvPlantillas.CopiarPlantilla(txt_hgi_Informe_Liquidacion, txt_hgi_Plantilla_Guid_ILiquidacion, txt_hgi_Usuario_ILiquidacion).then(function (result) {
				LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + result.Usuario, 'btn btn-success', 'Aceptar');
			});
		}
	});

	$("#txtInformeTitulo_ILiquidacion").dxTextBox({
		value: "",
		showClearButton: true,
		placeholder: "Título del Informe",
		onValueChanged: function (data) {
			txt_hgi_Titulo_Informe_ILiquidacion = data.value;
		}
	});

	//Consultar lista de informes a los que tiene permiso	
	SrvInformes.ObtenerInformesNomina("2530421").then(function (result) {

		$('#Lista_Informes_ILiquidacion').dxSelectBox({
			placeholder: "Seleccione el Informe",
			dataSource: new DevExpress.data.ArrayStore({
				data: result,
				key: "Opcion"
			}),
			displayExpr: "Descripcion",
			valueExpr: "Opcion",

			onValueChanged: function (data) {
				txt_hgi_Informe_Liquidacion = data.value;
				var datos_item = data.component.option('selectedItem');
				Ingresar = datos_item.Ingresar;
				Editar = datos_item.Editar;
				Eliminar = datos_item.Eliminar;

				titulo_informe_defecto_ILiquidacion = datos_item.Descripcion;

				$("#txtInformeTitulo_ILiquidacion").dxTextBox({
					value: titulo_informe_defecto_ILiquidacion,
				});

				//*******************
				Evento_Lista_Informes();
				//*******************
			}
		})

		CargarFiltros();
		dataGrid_ILiquidacion.option({ disabled: true });

		$("#BtnGuardarPlantillaInforme_ILiquidacion").dxButton({
			icon: "save",
			hint: "Guardar Plantilla",
			onClick: function (e) {
				if (!txt_hgi_Informe_Liquidacion)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_ILiquidacion)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar o digitar el nombre de plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					var filtros = ConstruirFiltros();
					SrvPlantillas.Guardar(filtros).then(function (result) {
						CargarPlantillasInforme();
					});
				}
			}
		});

		$("#BtnEliminarPlantillaInforme_ILiquidacion").dxButton({
			icon: "clear",
			hint: "Eliminar Plantilla",
			onClick: function (e) {
				if (!txt_hgi_Informe_Liquidacion)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_ILiquidacion)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					SrvPlantillas.Eliminar(txt_hgi_Informe_Liquidacion, txt_hgi_Plantilla_Filtros_ILiquidacion).then(function (result) {
						Evento_Lista_Informes();
					});
				}
			}
		});

		$("#BtnCopiarPlantillaInforme_ILiquidacion").dxButton({
			icon: "copy",
			hint: "Copiar Plantilla",
			onClick: function (e) {

				if (!txt_hgi_Informe_Liquidacion)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_ILiquidacion)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					abrirModal("modal_CopiaPlantillaFiltros_ILiquidacion");
				}

			}
		});

		$("#BtnCargarPlantillaDefectoInforme_ILiquidacion").dxButton({
			icon: "refresh",
			hint: "Cargar Plantilla Defecto",
			onClick: function (e) {

				if (!txt_hgi_Informe_Liquidacion)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
				else {
					Evento_Lista_Informes();
					CargarFiltros();
				}

			}
		});

		$("#BtnGenerar_ILiquidacion").dxButton({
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

		$("#RBFechas_ILiquidacion").dxRadioGroup({
			items: data_fechas,
			value: data_fechas[0],
			layout: "horizontal",
			onValueChanged: function (data) {
				txt_hgi_Tipo_Fecha_Informe_Liquidacion = data.value;

				var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
				var anyo = datos_usuario[0].IntAnoAd;
				var periodo = datos_usuario[0].IntPeriodoAd;

				var fecha_base = new Date();

				var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

				if (data.value == "Periodo") {

					txt_hgi_Fecha_Desde_Informe_Liquidacion = new Date(datos_usuario[0].FechaIPeriodo).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Liquidacion = new Date(datos_usuario[0].FechaFPeriodo).toDateString();

					$("#FechaDesde_ILiquidacion").dxDateBox({ visible: false });
					$("#FechaHasta_ILiquidacion").dxDateBox({ visible: false });
				}

				if (data.value == "Rango") {
					txt_hgi_Fecha_Desde_Informe_Liquidacion = new Date(datos_usuario[0].FechaIPeriodo).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Liquidacion = new Date(datos_usuario[0].FechaFPeriodo).toDateString();

					$("#FechaDesde_ILiquidacion").dxDateBox({ visible: true, value: txt_hgi_Fecha_Desde_Informe_Liquidacion });
					$("#FechaHasta_ILiquidacion").dxDateBox({ visible: true, value: txt_hgi_Fecha_Hasta_Informe_Liquidacion });
				}

				if (data.value == "Fecha") {
					txt_hgi_Fecha_Desde_Informe_Liquidacion = new Date(fecha_base).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Liquidacion = new Date(fecha_base).toDateString();

					$("#FechaDesde_ILiquidacion").dxDateBox({ visible: true, value: txt_hgi_Fecha_Desde_Informe_Liquidacion });
					$("#FechaHasta_ILiquidacion").dxDateBox({ visible: false, value: txt_hgi_Fecha_Hasta_Informe_Liquidacion });
				}

			}
		});

		$("#FechaDesde_ILiquidacion").dxDateBox({
			type: "date",
			visible: false,
			value: new Date().toDateString(),
			displayFormat: "yyyy-MM-dd",
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					txt_hgi_Fecha_Desde_Informe_Liquidacion = null;
				} else {
					txt_hgi_Fecha_Desde_Informe_Liquidacion = new Date(data.value).toDateString();
				}
			}, onKeyDown: function (data) {
			}
		});

		$("#FechaHasta_ILiquidacion").dxDateBox({
			type: "date",
			visible: false,
			value: new Date().toDateString(),
			displayFormat: "yyyy-MM-dd",
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					txt_hgi_Fecha_Hasta_Informe_Liquidacion = null;
				} else {
					txt_hgi_Fecha_Hasta_Informe_Liquidacion = new Date(data.value).toDateString();
				}
			}, onKeyDown: function (data) {
			}
		});

		$("#TxtExpresadoEn_ILiquidacion").dxSelectBox({
			items: data_expresado_en,
			value: data_expresado_en[0],
			onValueChanged: function (data) {
				txt_hgi_Expresado_En_ILiquidacion = data.value;
			}
		});

		$("#ChkFiltro1_ILiquidacion").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro1_ILiquidacion = data.value;
			}
		});

		$("#ChkFiltro3_ILiquidacion").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro3_ILiquidacion = data.value;
			}
		});

		$("#ChkObservaciones_ILiquidacion").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Observaciones_ILiquidacion = data.value;
			}
		});

		function Evento_Lista_Informes() {
			if (txt_hgi_Informe_Liquidacion) {

				SrvInformes.ObtenerCamposNominaLiquidacion(txt_hgi_Informe_Liquidacion).then(function (result) {
					$("#txtInformeTitulo_ILiquidacion").dxTextBox({
						value: titulo_informe_defecto_ILiquidacion,
					});

					CargarFiltros(result);
					dataGrid_ILiquidacion.option({ disabled: false });

					$('#Lista_Plantillas_ILiquidacion').dxSelectBox({ value: null });
					CargarPlantillasInforme();
				});
			}
		}

		function CargarPlantillasInforme() {
			SrvPlantillas.ObtenerPlantillasInforme(txt_hgi_Informe_Liquidacion).then(function (result) {

				$("#BtnGuardarPlantillaInforme_ILiquidacion").dxButton({ disabled: (Editar) ? false : true });
				$("#BtnEliminarPlantillaInforme_ILiquidacion").dxButton({ disabled: (Eliminar) ? false : true });
				$("#BtnCopiarPlantillaInforme_ILiquidacion").dxButton({ disabled: (Editar) ? false : true });

				$('#Lista_Plantillas_ILiquidacion').dxSelectBox({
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
						id: "SlbListaPlantillas_ILiquidacion",
					},
					onFocusOut: function (data) {
						$('#Lista_Plantillas_ILiquidacion').dxSelectBox({ placeholder: "" });
						$('#SlbListaPlantillas_ILiquidacion').val(txt_hgi_Plantilla_Filtros_ILiquidacion);
					},
					onKeyUp: function (data) {
						txt_hgi_Plantilla_Filtros_ILiquidacion = $('#SlbListaPlantillas_ILiquidacion').val();
					},
					onValueChanged: function (data) {

						if (data.value != undefined) {
							var datos_item = data.component.option('selectedItem');
							txt_hgi_Plantilla_Filtros_ILiquidacion = datos_item.Plantilla;
							txt_hgi_Plantilla_Guid_ILiquidacion = datos_item.IdSeguridad;

							CargarPlantillaFiltros(datos_item , 'ILiquidacion');
							CargarFiltrosPorInforme(datos_item);
						} else
							txt_hgi_Plantilla_Filtros_ILiquidacion = data.component.option('selectedItem');
					}
				});
			});
		}

		function CargarFiltrosPorInforme(datos_item) {

			if (txt_hgi_Informe_Liquidacion == "25304213") {

				$("#ChkFiltro1_ILiquidacion").dxCheckBox({
					value: datos_item.IntChk1,
				});

				$("#ChkFiltro3_ILiquidacion").dxCheckBox({
					value: datos_item.IntChk3,
				});
			}

		}

		function ConstruirFiltros() {

			if (dataGrid_ILiquidacion.getDataSource()._items[0].TieneMaestro) {
				dataGrid_ILiquidacion.getDataSource()._items[0].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ILiquidacion_1]').val();
			}

			if (dataGrid_ILiquidacion.getDataSource()._items[1].TieneMaestro) {
				dataGrid_ILiquidacion.getDataSource()._items[1].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ILiquidacion_2]').val();
			}

			if (dataGrid_ILiquidacion.getDataSource()._items[2].TieneMaestro) {
				dataGrid_ILiquidacion.getDataSource()._items[2].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ILiquidacion_3]').val();
			}

			if (dataGrid_ILiquidacion.getDataSource()._items[3].TieneMaestro) {
				dataGrid_ILiquidacion.getDataSource()._items[3].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ILiquidacion_4]').val();
			}

			if (dataGrid_ILiquidacion.getDataSource()._items[4].TieneMaestro) {
				dataGrid_ILiquidacion.getDataSource()._items[4].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ILiquidacion_5]').val();
			}

			if (dataGrid_ILiquidacion.getDataSource()._items[5].TieneMaestro) {
				dataGrid_ILiquidacion.getDataSource()._items[5].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ILiquidacion_6]').val();
			}

			if (dataGrid_ILiquidacion.getDataSource()._items[6].TieneMaestro) {
				dataGrid_ILiquidacion.getDataSource()._items[6].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ILiquidacion_7]').val();
			}

			if (txt_hgi_Tipo_Fecha_Informe_Liquidacion == "Fecha")
				txt_hgi_Fecha_Hasta_Informe_Liquidacion = txt_hgi_Fecha_Desde_Informe_Liquidacion;

			var reporte = {
				InformePadre: "2530421",
				Informe: txt_hgi_Informe_Liquidacion,
				ExpresadoEn: txt_hgi_Expresado_En_ILiquidacion,
				OptIntervalo: txt_hgi_Tipo_Fecha_Informe_Liquidacion,
				Filtro1: txt_hgi_Filtro1_ILiquidacion,
				Filtro3: txt_hgi_Filtro3_ILiquidacion,
				Observaciones: txt_hgi_Observaciones_ILiquidacion,
				Fecha_Desde: txt_hgi_Fecha_Desde_Informe_Liquidacion,
				Fecha_Hasta: txt_hgi_Fecha_Hasta_Informe_Liquidacion,
				AGrupoRep: dataGrid_ILiquidacion.getDataSource()._items,
				TblPlantilla_Plantilla: txt_hgi_Plantilla_Filtros_ILiquidacion,
				Titulo_Informe: txt_hgi_Titulo_Informe_ILiquidacion,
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

			dataGrid_ILiquidacion = $("#Informes_ILiquidacion").dxDataGrid({
				height: 310,
				dataSource: ProcesarCamposDefecto(Lista_Campos_Defecto),
				keyExpr: "ID",
				//focusedRowEnabled: true,
				showBorders: true,
				onContentReady: function (e) {
					$('#Informes_ILiquidacion .dx-row.dx-data-row.dx-column-lines').removeClass("dx-row dx-data-row dx-column-lines")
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
						$('<div id="Muestra_ILiquidacion_' + options.data.ID + '" style="margin-top: 20%;"></div>').dxCheckBox({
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
						$('<div id="tCampo_ILiquidacion_' + options.data.ID + '"></div>').dxSelectBox({
							placeholder: "Seleccione el Campo",
							dataSource: new DevExpress.data.ArrayStore({
								data: Lista_Campos,
								key: "Campo"
							}),
							inputAttr: {
								id: "txtCampo_ILiquidacion_" + options.data.ID,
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
									$("#txt_filtro_Lista_Filtro_ILiquidacion_" + options.data.ID).focus();
									$("#tCampo_ILiquidacion_" + options.data.ID).dxSelectBox("instance").close();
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

						$('<div id="Texto_Filtro_ILiquidacion_' + options.data.ID + '"></div>').dxTextBox({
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
							Nombre: "Lista_Filtro_ILiquidacion_" + options.data.ID,
							ValidarVacio: true,
							LargoCodigo: 3,
							LargoTexto: 9,
							EsFiltro: true,
							index: 99999999,
							Nombre_Function: "TeclaEnterInformeLiquidacion_" + options.data.ID + "();",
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
						$('<div id="ChkSp_ILiquidacion_' + options.data.ID + '"></div>').dxCheckBox({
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
						$('<div id="ChkRepeticion_ILiquidacion_' + options.data.ID + '"></div>').dxCheckBox({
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
						$('<div id="Alto_Pagina_ILiquidacion_' + options.data.ID + '"></div>').dxNumberBox({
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
						$('<div id="Borde_ILiquidacion_' + options.data.ID + '"></div>').dxSelectBox({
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
						$('<div id="OrdenC_ILiquidacion_' + options.data.ID + '"></div>').dxSelectBox({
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
						$('<div id="OrdenAZ_ILiquidacion_' + options.data.ID + '"></div>').dxSelectBox({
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

			$("#ChkFiltro1_ILiquidacion").dxCheckBox({ visible: false });

			$("#ChkFiltro3_ILiquidacion").dxCheckBox({ visible: false });

			$("#ChkObservaciones_ILiquidacion").dxCheckBox({ visible: false });

			if (txt_hgi_Informe_Liquidacion == "25304213") {
				$("#RBFechas_ILiquidacion").dxRadioGroup({ disabled: true, value: data_fechas[0], });

				$("#ChkFiltro1_ILiquidacion").dxCheckBox({ visible: true, text: 'General', value: true });

				$("#ChkFiltro3_ILiquidacion").dxCheckBox({ visible: true, text: 'Retirados', value: false });

				$("#ChkObservaciones_ILiquidacion").dxCheckBox({ visible: true, text: 'Observaciones' });
			}

			if (txt_hgi_Informe_Liquidacion == "25304215") {
				$("#RBFechas_ILiquidacion").dxRadioGroup({ disabled: false, value: data_fechas[0], });
			}

		}

		function LimpiarFiltro(id) {

			$('#ComboTabla_Lista_Filtro_ILiquidacion_' + id).show();
			$('#Texto_Filtro_ILiquidacion_' + id).dxTextBox({ visible: false });
			dataGrid_ILiquidacion.getDataSource()._items[id - 1].Texto = "";
			switch (id) {
				case 1:
					bloquear_Lista_Filtro_ILiquidacion_1();
					Set_Lista_Filtro_ILiquidacion_1("");
					$('#ComboTabla_Lista_Filtro_ILiquidacion_1').focus();
					break;
				case 2:
					bloquear_Lista_Filtro_ILiquidacion_2();
					Set_Lista_Filtro_ILiquidacion_2("");
					$('#ComboTabla_Lista_Filtro_ILiquidacion_2').focus();
					break;
				case 3:
					bloquear_Lista_Filtro_ILiquidacion_3();
					Set_Lista_Filtro_ILiquidacion_3("");
					$('#ComboTabla_Lista_Filtro_ILiquidacion_3').focus();
					break;
				case 4:
					bloquear_Lista_Filtro_ILiquidacion_4();
					Set_Lista_Filtro_ILiquidacion_4("");
					$('#ComboTabla_Lista_Filtro_ILiquidacion_4').focus();
					break;
				case 5:
					bloquear_Lista_Filtro_ILiquidacion_5();
					Set_Lista_Filtro_ILiquidacion_5("");
					$('#ComboTabla_Lista_Filtro_ILiquidacion_5').focus();
					break;
				case 6:
					bloquear_Lista_Filtro_ILiquidacion_6();
					Set_Lista_Filtro_ILiquidacion_6("");
					$('#ComboTabla_Lista_Filtro_ILiquidacion_6').focus();
					break;
				case 7:
					bloquear_Lista_Filtro_ILiquidacion_7();
					Set_Lista_Filtro_ILiquidacion_7("");
					$('#ComboTabla_Lista_Filtro_ILiquidacion_7').focus();
					break;
			}
		}

		function cargarComboTabla(campo, id, lista_campos) {

			lista_campos.forEach(function (d) {
				var datos_servicio;
				if (campo == d.Campo) {
					dataGrid_ILiquidacion.getDataSource()._items[id - 1].Texto = "*";
					if (d.ruta_servicio != "") {
						dataGrid_ILiquidacion.getDataSource()._items[id - 1].TieneMaestro = true;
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
										Actualiza_Maestro_Lista_Filtro_ILiquidacion_1(datos_servicio);
										Desbloquear_Lista_Filtro_ILiquidacion_1();
										Set_Lista_Filtro_ILiquidacion_1("");
										$('#ComboTabla_Lista_Filtro_ILiquidacion_1').focus();
										break;
									case 2:
										Actualiza_Maestro_Lista_Filtro_ILiquidacion_2(datos_servicio);
										Desbloquear_Lista_Filtro_ILiquidacion_2();
										Set_Lista_Filtro_ILiquidacion_2("");
										$('#ComboTabla_Lista_Filtro_ILiquidacion_2').focus();
										break;
									case 3:
										Actualiza_Maestro_Lista_Filtro_ILiquidacion_3(datos_servicio);
										Desbloquear_Lista_Filtro_ILiquidacion_3();
										Set_Lista_Filtro_ILiquidacion_3("");
										$('#ComboTabla_Lista_Filtro_ILiquidacion_3').focus();
										break;
									case 4:
										Actualiza_Maestro_Lista_Filtro_ILiquidacion_4(datos_servicio);
										Desbloquear_Lista_Filtro_ILiquidacion_4();
										Set_Lista_Filtro_ILiquidacion_4("");
										$('#ComboTabla_Lista_Filtro_ILiquidacion_4').focus();
										break;
									case 5:
										Actualiza_Maestro_Lista_Filtro_ILiquidacion_5(datos_servicio);
										Desbloquear_Lista_Filtro_ILiquidacion_5();
										Set_Lista_Filtro_ILiquidacion_5("");
										$('#ComboTabla_Lista_Filtro_ILiquidacion_5').focus();
										break;
									case 6:
										Actualiza_Maestro_Lista_Filtro_ILiquidacion_6(datos_servicio);
										Desbloquear_Lista_Filtro_ILiquidacion_6();
										Set_Lista_Filtro_ILiquidacion_6("");
										$('#ComboTabla_Lista_Filtro_ILiquidacion_6').focus();
										break;
									case 7:
										Actualiza_Maestro_Lista_Filtro_ILiquidacion_7(datos_servicio);
										Desbloquear_Lista_Filtro_ILiquidacion_7();
										Set_Lista_Filtro_ILiquidacion_7("");
										$('#ComboTabla_Lista_Filtro_ILiquidacion_7').focus();
										break;
								}
							}
						});

						$('#ComboTabla_Lista_Filtro_ILiquidacion_' + id).show();
						$('#Texto_Filtro_ILiquidacion_' + id).dxTextBox({ visible: false });
					} else {
						dataGrid_ILiquidacion.getDataSource()._items[id - 1].TieneMaestro = false;
						$('#ComboTabla_Lista_Filtro_ILiquidacion_' + id).hide();
						$('#Texto_Filtro_ILiquidacion_' + id).dxTextBox({ visible: true });
					}
				}
			});

		}

		$scope.TeclaEnterInformeLiquidacion_1Ctrl = function (valor) {
			dataGrid_ILiquidacion.getDataSource()._items[0].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ILiquidacion_2').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeLiquidacion_2Ctrl = function (valor) {
			dataGrid_ILiquidacion.getDataSource()._items[1].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ILiquidacion_3').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeLiquidacion_3Ctrl = function (valor) {
			dataGrid_ILiquidacion.getDataSource()._items[2].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ILiquidacion_4').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeLiquidacion_4Ctrl = function (valor) {
			dataGrid_ILiquidacion.getDataSource()._items[3].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ILiquidacion_5').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeLiquidacion_5Ctrl = function (valor) {
			dataGrid_ILiquidacion.getDataSource()._items[4].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ILiquidacion_6').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeLiquidacion_6Ctrl = function (valor) {
			dataGrid_ILiquidacion.getDataSource()._items[5].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ILiquidacion_7').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeLiquidacion_7Ctrl = function (valor) {
			dataGrid_ILiquidacion.getDataSource()._items[6].Texto = valor;
		}

		function asignarValorComboTabla(ID, Valor) {

			switch (ID) {
				case 1:
					Set_Lista_Filtro_ILiquidacion_1(Valor);
					break;
				case 2:
					Set_Lista_Filtro_ILiquidacion_2(Valor);
					break;
				case 3:
					Set_Lista_Filtro_ILiquidacion_3(Valor);
					break;
				case 4:
					Set_Lista_Filtro_ILiquidacion_4(Valor);
					break;
				case 5:
					Set_Lista_Filtro_ILiquidacion_5(Valor);
					break;
				case 6:
					Set_Lista_Filtro_ILiquidacion_6(Valor);
					break;
				case 7:
					Set_Lista_Filtro_ILiquidacion_7(Valor);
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
		Alto: "15",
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
	{ ID: 2, Descripcion: "Arriba", icon: "" },
	{ ID: 8, Descripcion: "Abajo", icon: "" },
	{ ID: 28, Descripcion: "Arriba-Abajo", icon: "" },
	{ ID: 15, Descripcion: "Todo", icon: "" },
	{ ID: 1, Descripcion: "Izquierda", icon: "" },
	{ ID: 4, Descripcion: "Derecha", icon: "" },
	{ ID: 14, Descripcion: "Izquierda-Derecha", icon: "" },
	{ ID: 29, Descripcion: "Izquieda-Derecha-Arriba", icon: "" },
	];

	var Lista_Orden_AZ = [
	{ ID: true, Descripcion: "A-Z" },
	{ ID: false, Descripcion: "Z-A" }
	];

	Lista_Campo_Orden = [
	{ Campo: "Código", ID: "Codigo", },
	{ Campo: "Descripción", ID: "Descripcion", }
	];

});

function TeclaEnterInformeLiquidacion_1() {
	angular.element('#InformesNomLiquidacionController').scope().TeclaEnterInformeLiquidacion_1Ctrl(txt_hgi_Lista_Filtro_ILiquidacion_1);
}

function TeclaEnterInformeLiquidacion_2() {
	angular.element('#InformesNomLiquidacionController').scope().TeclaEnterInformeLiquidacion_2Ctrl(txt_hgi_Lista_Filtro_ILiquidacion_2);
}

function TeclaEnterInformeLiquidacion_3() {
	angular.element('#InformesNomLiquidacionController').scope().TeclaEnterInformeLiquidacion_3Ctrl(txt_hgi_Lista_Filtro_ILiquidacion_3);
}

function TeclaEnterInformeLiquidacion_4() {
	angular.element('#InformesNomLiquidacionController').scope().TeclaEnterInformeLiquidacion_4Ctrl(txt_hgi_Lista_Filtro_ILiquidacion_4);
}

function TeclaEnterInformeLiquidacion_5() {
	angular.element('#InformesNomLiquidacionController').scope().TeclaEnterInformeLiquidacion_5Ctrl(txt_hgi_Lista_Filtro_ILiquidacion_5);
}

function TeclaEnterInformeLiquidacion_6() {
	angular.element('#InformesNomLiquidacionController').scope().TeclaEnterInformeLiquidacion_6Ctrl(txt_hgi_Lista_Filtro_ILiquidacion_6);
}

function TeclaEnterInformeLiquidacion_7() {
	angular.element('#InformesNomLiquidacionController').scope().TeclaEnterInformeLiquidacion_7Ctrl(txt_hgi_Lista_Filtro_ILiquidacion_7);
}