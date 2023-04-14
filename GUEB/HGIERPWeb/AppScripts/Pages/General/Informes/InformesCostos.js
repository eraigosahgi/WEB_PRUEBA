
var dataGrid_ICostos;

var seleccion;
var indexSeleccionado = 0;
var IdSeleccionado;

app.controller('InformesCostosController', function InformesCostosController($scope, $rootScope, $location, SrvListaGenerica, SrvComboTabla, SrvInformes, SrvPlantillas) {

	var txt_hgi_Fecha_Desde_Informe_Costos = new Date().toDateString();
	var txt_hgi_Fecha_Hasta_Informe_Costos = new Date().toDateString();
	var txt_hgi_Informe_Costos;
	var txt_hgi_Plantilla_Filtros_ICostos, txt_hgi_Plantilla_Guid_ICostos;
	var txt_hgi_Titulo_Informe_ICostos;
	var Ingresar, Editar, Eliminar, titulo_informe_defecto_ICostos;
	var txt_hgi_Tipo_Fecha_Informe_Costos = "Periodo";
	var txt_hgi_Expresado_En_ICostos = "Pesos";
	var txt_hgi_Filtro1_ICostos = false;
	var combotablaGenerico;

	$('#Lista_Informes_ICostos').dxSelectBox({
		placeholder: "",
	});

	$('#Lista_Plantillas_ICostos').dxSelectBox({
		placeholder: "Seleccione una Plantilla",
	});

	SrvListaGenerica.ObtenerFiltro({
		Nombre: 'Usuario_ICostos',
		Titulo: 'Usuario',
		urlapi: '/api/Usuarios/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		index: 1,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "StrIdUsuario",
		Campo_Descripcion: "StrNombre",
	}).then(function (Datos) {
		$scope.txtPlantillaFiltros_Usuario_ICostos = Datos;
	});

	$("#BtnCancelarCopiaPlantillaFiltros_ICostos").dxButton({
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros_ICostos');
		}
	});

	$("#BtnGuardarCopiaPlantillaFiltros_ICostos").dxButton({
		icon: "copy",
		text: "Copiar",
		type: "default",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros_ICostos');
			SrvPlantillas.CopiarPlantilla(txt_hgi_Informe_Costos, txt_hgi_Plantilla_Guid_ICostos, txt_hgi_Usuario_ICostos).then(function (result) {
				LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + result.Usuario, 'btn btn-success', 'Aceptar');
			});
		}
	});

	$("#txtInformeTitulo_ICostos").dxTextBox({
		value: "",
		showClearButton: true,
		placeholder: "Título del Informe",
		onValueChanged: function (data) {
			txt_hgi_Titulo_Informe_ICostos = data.value;
		}
	});

	//Consultar lista de informes a los que tiene permiso	
	SrvInformes.ObtenerInformes("2310422").then(function (result) {

		$('#Lista_Informes_ICostos').dxSelectBox({
			placeholder: "Seleccione el Informe",
			dataSource: new DevExpress.data.ArrayStore({
				data: result,
				key: "Opcion"
			}),
			displayExpr: "Descripcion",
			valueExpr: "Opcion",
			onValueChanged: function (data) {
				txt_hgi_Informe_Costos = data.value;

				var datos_item = data.component.option('selectedItem');
				Ingresar = datos_item.Ingresar;
				Editar = datos_item.Editar;
				Eliminar = datos_item.Eliminar;

				titulo_informe_defecto_ICostos = datos_item.Descripcion;

				$("#txtInformeTitulo_ICostos").dxTextBox({
					value: titulo_informe_defecto_ICostos,
				});

				//*******************
				Evento_Lista_Informes();
				//*******************
			}
		})

		CargarFiltros();
		dataGrid_ICostos.option({ disabled: true });

		$("#BtnGuardarPlantillaInforme_ICostos").dxButton({
			icon: "save",
			hint: "Guardar Plantilla",
			onClick: function (e) {
				if (!txt_hgi_Informe_Costos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_ICostos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar o digitar el nombre de plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					var filtros = ConstruirFiltros();
					SrvPlantillas.Guardar(filtros).then(function (result) {
						CargarPlantillasInforme();
					});
				}
			}
		});

		$("#BtnEliminarPlantillaInforme_ICostos").dxButton({
			icon: "clear",
			hint: "Eliminar Plantilla",
			onClick: function (e) {
				if (!txt_hgi_Informe_Costos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_ICostos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					SrvPlantillas.Eliminar(txt_hgi_Informe_Costos, txt_hgi_Plantilla_Filtros_ICostos).then(function (result) {
						Evento_Lista_Informes();
					});
				}
			}
		});

		$("#BtnCopiarPlantillaInforme_ICostos").dxButton({
			icon: "copy",
			hint: "Copiar Plantilla",
			onClick: function (e) {

				if (!txt_hgi_Informe_Costos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_ICostos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					abrirModal("modal_CopiaPlantillaFiltros_ICostos");
				}

			}
		});

		$("#BtnCargarPlantillaDefectoInforme_ICostos").dxButton({
			icon: "refresh",
			hint: "Cargar Plantilla Defecto",
			onClick: function (e) {

				if (!txt_hgi_Informe_Costos)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
				else {
					Evento_Lista_Informes();
					CargarFiltros();
				}

			}
		});

		$("#BtnGenerar_ICostos").dxButton({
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

		$("#RBFechas_ICostos").dxRadioGroup({
			items: data_fechas,
			value: data_fechas[0],
			layout: "horizontal",
			onValueChanged: function (data) {
				txt_hgi_Tipo_Fecha_Informe_Costos = data.value;

				var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
				var anyo = datos_usuario[0].IntAnoAd;
				var periodo = datos_usuario[0].IntPeriodoAd;

				var fecha_base = new Date();

				if (data.value == "Periodo") {

					txt_hgi_Fecha_Desde_Informe_Costos = new Date(anyo, periodo, 1).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Costos = new Date(anyo, periodo + 1, 1).toDateString();

					$("#FechaDesde_ICostos").dxDateBox({ visible: false, value: txt_hgi_Fecha_Desde_Informe_Costos });
					$("#FechaHasta_ICostos").dxDateBox({ visible: false, value: txt_hgi_Fecha_Hasta_Informe_Costos });
				}

				if (data.value == "Rango") {
					txt_hgi_Fecha_Desde_Informe_Costos = new Date(anyo, periodo - 1, 1).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Costos = new Date(anyo, periodo - 1, fecha_base.getDate()).toDateString();

					$("#FechaDesde_ICostos").dxDateBox({ visible: true, value: txt_hgi_Fecha_Desde_Informe_Costos });
					$("#FechaHasta_ICostos").dxDateBox({ visible: true, value: txt_hgi_Fecha_Hasta_Informe_Costos });
				}

				if (data.value == "Fecha") {
					txt_hgi_Fecha_Desde_Informe_Costos = new Date(fecha_base).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Costos = new Date(fecha_base).toDateString();

					$("#FechaDesde_ICostos").dxDateBox({ visible: true, value: txt_hgi_Fecha_Desde_Informe_Costos });
					$("#FechaHasta_ICostos").dxDateBox({ visible: false, value: txt_hgi_Fecha_Hasta_Informe_Costos });
				}

			}
		});

		$("#FechaDesde_ICostos").dxDateBox({
			type: "date",
			visible: false,
			value: new Date().toDateString(),
			displayFormat: "yyyy-MM-dd",
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					txt_hgi_Fecha_Desde_Informe_Costos = null;
				} else {
					txt_hgi_Fecha_Desde_Informe_Costos = new Date(data.value).toDateString();
				}
			}, onKeyDown: function (data) { }
		});

		$("#FechaHasta_ICostos").dxDateBox({
			type: "date",
			visible: false,
			value: new Date().toDateString(),
			displayFormat: "yyyy-MM-dd",
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					txt_hgi_Fecha_Hasta_Informe_Costos = null;
				} else {
					txt_hgi_Fecha_Hasta_Informe_Costos = new Date(data.value).toDateString();
				}
			}, onKeyDown: function (data) { }
		});

		$("#TxtExpresadoEn_ICostos").dxSelectBox({
			items: data_expresado_en,
			value: data_expresado_en[0],
			onValueChanged: function (data) {
				txt_hgi_Expresado_En_ICostos = data.value;
			}
		});

		$("#ChkFiltro1_ICostos").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro1_ICostos = data.value;
			}
		});

		function Evento_Lista_Informes() {
			if (txt_hgi_Informe_Costos) {

				SrvInformes.ObtenerCamposCostos(txt_hgi_Informe_Costos).then(function (result) {
					$("#txtInformeTitulo_ICostos").dxTextBox({
						value: titulo_informe_defecto_ICostos,
					});

					CargarFiltros(result);
					dataGrid_ICostos.option({ disabled: false });

					$('#Lista_Plantillas_ICostos').dxSelectBox({ value: null });
					CargarPlantillasInforme();
				});
			}
		}

		function CargarPlantillasInforme() {
			SrvPlantillas.ObtenerPlantillasInforme(txt_hgi_Informe_Costos).then(function (result) {

				$("#BtnGuardarPlantillaInforme_ICostos").dxButton({ disabled: (Editar) ? false : true });
				$("#BtnEliminarPlantillaInforme_ICostos").dxButton({ disabled: (Eliminar) ? false : true });
				$("#BtnCopiarPlantillaInforme_ICostos").dxButton({ disabled: (Editar) ? false : true });

				$('#Lista_Plantillas_ICostos').dxSelectBox({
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
						id: "SlbListaPlantillas_Icostos",
					},
					onFocusOut: function (data) {
						$('#Lista_Plantillas_ICostos').dxSelectBox({ placeholder: "" });
						$('#SlbListaPlantillas_Icostos').val(txt_hgi_Plantilla_Filtros_ICostos);
					},
					onKeyUp: function (data) {
						txt_hgi_Plantilla_Filtros_ICostos = $('#SlbListaPlantillas_Icostos').val();
					},
					onValueChanged: function (data) {

						if (data.value != undefined) {
							var datos_item = data.component.option('selectedItem');
							txt_hgi_Plantilla_Filtros_ICostos = datos_item.Plantilla;
							txt_hgi_Plantilla_Guid_ICostos = datos_item.IdSeguridad;

							CargarPlantillaFiltros(datos_item, 'Icostos');
							CargarFiltrosPorInforme(datos_item);
						} else
							txt_hgi_Plantilla_Filtros_ICostos = data.component.option('selectedItem');
					}
				});
			});
		}

		function CargarFiltrosPorInforme(datos_item) {
			if (txt_hgi_Informe_Costos == "23104221") {

				$("#ChkFiltro1_ICostos").dxCheckBox({
					value: datos_item.IntChk1,
				});
			}
		}

		function ConstruirFiltros() {

			if (dataGrid_ICostos.getDataSource()._items[0].TieneMaestro) {
				dataGrid_ICostos.getDataSource()._items[0].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ICostos_1]').val();
			}

			if (dataGrid_ICostos.getDataSource()._items[1].TieneMaestro) {
				dataGrid_ICostos.getDataSource()._items[1].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ICostos_2]').val();
			}

			if (dataGrid_ICostos.getDataSource()._items[2].TieneMaestro) {
				dataGrid_ICostos.getDataSource()._items[2].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ICostos_3]').val();
			}

			if (dataGrid_ICostos.getDataSource()._items[3].TieneMaestro) {
				dataGrid_ICostos.getDataSource()._items[3].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ICostos_4]').val();
			}

			if (dataGrid_ICostos.getDataSource()._items[4].TieneMaestro) {
				dataGrid_ICostos.getDataSource()._items[4].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ICostos_5]').val();
			}

			if (dataGrid_ICostos.getDataSource()._items[5].TieneMaestro) {
				dataGrid_ICostos.getDataSource()._items[5].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ICostos_6]').val();
			}

			if (dataGrid_ICostos.getDataSource()._items[6].TieneMaestro) {
				dataGrid_ICostos.getDataSource()._items[6].Texto = $('input:text[name=txt_filtro_Lista_Filtro_ICostos_7]').val();
			}

			if (txt_hgi_Tipo_Fecha_Informe_Costos == "Fecha")
				txt_hgi_Fecha_Hasta_Informe_Costos = txt_hgi_Fecha_Desde_Informe_Costos;

			var reporte = {
				InformePadre: "2310422",
				Informe: txt_hgi_Informe_Costos,
				ExpresadoEn: txt_hgi_Expresado_En_ICostos,
				OptIntervalo: txt_hgi_Tipo_Fecha_Informe_Costos,
				Filtro1: txt_hgi_Filtro1_ICostos,
				Fecha_Desde: txt_hgi_Fecha_Desde_Informe_Costos,
				Fecha_Hasta: txt_hgi_Fecha_Hasta_Informe_Costos,
				AGrupoRep: dataGrid_ICostos.getDataSource()._items,
				TblPlantilla_Plantilla: txt_hgi_Plantilla_Filtros_ICostos,
				Titulo_Informe: txt_hgi_Titulo_Informe_ICostos,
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

			dataGrid_ICostos = $("#Informes_ICostos").dxDataGrid({
				height: 310,
				dataSource: ProcesarCamposDefecto(Lista_Campos_Defecto),
				keyExpr: "ID",
				//focusedRowEnabled: true,
				showBorders: true,
				onContentReady: function (e) {
					$('#Informes_ICostos .dx-row.dx-data-row.dx-column-lines').removeClass("dx-row dx-data-row dx-column-lines")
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
						$('<div id="Muestra_ICostos_' + options.data.ID + '" style="margin-top: 20%;"></div>').dxCheckBox({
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
						$('<div id="tCampo_ICostos_' + options.data.ID + '"></div>').dxSelectBox({
							placeholder: "Seleccione el Campo",
							dataSource: new DevExpress.data.ArrayStore({
								data: Lista_Campos,
								key: "Campo"
							}),
							inputAttr: {
								id: "txtCampo_ICostos_" + options.data.ID,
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
									$("#txt_filtro_Lista_Filtro_ICostos_" + options.data.ID).focus();
									$("#tCampo_ICostos_" + options.data.ID).dxSelectBox("instance").close();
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

						$('<div id="Texto_Filtro_ICostos_' + options.data.ID + '"></div>').dxTextBox({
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
							Nombre: "Lista_Filtro_ICostos_" + options.data.ID,
							ValidarVacio: true,
							LargoCodigo: 3,
							LargoTexto: 9,
							EsFiltro: true,
							index: 99999999,
							Nombre_Function: "TeclaEnterInformeCostos_" + options.data.ID + "();",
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
						$('<div id="ChkSp_ICostos_' + options.data.ID + '"></div>').dxCheckBox({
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
						$('<div id="ChkRepeticion_ICostos_' + options.data.ID + '"></div>').dxCheckBox({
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
						$('<div id="Alto_Pagina_ICostos_' + options.data.ID + '"></div>').dxNumberBox({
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
						$('<div id="Borde_ICostos_' + options.data.ID + '"></div>').dxSelectBox({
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
						$('<div id="OrdenC_ICostos_' + options.data.ID + '"></div>').dxSelectBox({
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
						$('<div id="OrdenAZ_ICostos_' + options.data.ID + '"></div>').dxSelectBox({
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
			$("#ChkFiltro1_ICostos").dxCheckBox({ visible: false, text: '' });

			if (txt_hgi_Informe_Costos == "23104221") {
				$("#ChkFiltro1_ICostos").dxCheckBox({ visible: true, text: 'Solo Kardex', value: false });
			}
		}

		function LimpiarFiltro(id) {

			$('#ComboTabla_Lista_Filtro_ICostos_' + id).show();
			$('#Texto_Filtro_ICostos_' + id).dxTextBox({ visible: false });
			dataGrid_ICostos.getDataSource()._items[id - 1].Texto = "";
			switch (id) {
				case 1:
					Bloquear_Lista_Filtro_ICostos_1();
					Set_Lista_Filtro_ICostos_1("");
					$('#ComboTabla_Lista_Filtro_ICostos_1').focus();
					break;
				case 2:
					Bloquear_Lista_Filtro_ICostos_2();
					Set_Lista_Filtro_ICostos_2("");
					$('#ComboTabla_Lista_Filtro_ICostos_2').focus();
					break;
				case 3:
					Bloquear_Lista_Filtro_ICostos_3();
					Set_Lista_Filtro_ICostos_3("");
					$('#ComboTabla_Lista_Filtro_ICostos_3').focus();
					break;
				case 4:
					Bloquear_Lista_Filtro_ICostos_4();
					Set_Lista_Filtro_ICostos_4("");
					$('#ComboTabla_Lista_Filtro_ICostos_4').focus();
					break;
				case 5:
					Bloquear_Lista_Filtro_ICostos_5();
					Set_Lista_Filtro_ICostos_5("");
					$('#ComboTabla_Lista_Filtro_ICostos_5').focus();
					break;
				case 6:
					Bloquear_Lista_Filtro_ICostos_6();
					Set_Lista_Filtro_ICostos_6("");
					$('#ComboTabla_Lista_Filtro_ICostos_6').focus();
					break;
				case 7:
					Bloquear_Lista_Filtro_ICostos_7();
					Set_Lista_Filtro_ICostos_7("");
					$('#ComboTabla_Lista_Filtro_ICostos_7').focus();
					break;
			}

		}

		function cargarComboTabla(campo, id, lista_campos) {

			lista_campos.forEach(function (d) {
				var datos_servicio;
				if (campo == d.Campo) {
					dataGrid_ICostos.getDataSource()._items[id - 1].Texto = "*";
					if (d.ruta_servicio != "") {
						dataGrid_ICostos.getDataSource()._items[id - 1].TieneMaestro = true;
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
										Actualiza_Maestro_Lista_Filtro_ICostos_1(datos_servicio);
										Desbloquear_Lista_Filtro_ICostos_1();
										Set_Lista_Filtro_ICostos_1("");
										$('#ComboTabla_Lista_Filtro_ICostos_1').focus();
										break;
									case 2:
										Actualiza_Maestro_Lista_Filtro_ICostos_2(datos_servicio);
										Desbloquear_Lista_Filtro_ICostos_2();
										Set_Lista_Filtro_ICostos_2("");
										$('#ComboTabla_Lista_Filtro_ICostos_2').focus();
										break;
									case 3:
										Actualiza_Maestro_Lista_Filtro_ICostos_3(datos_servicio);
										Desbloquear_Lista_Filtro_ICostos_3();
										Set_Lista_Filtro_ICostos_3("");
										$('#ComboTabla_Lista_Filtro_ICostos_3').focus();
										break;
									case 4:
										Actualiza_Maestro_Lista_Filtro_ICostos_4(datos_servicio);
										Desbloquear_Lista_Filtro_ICostos_4();
										Set_Lista_Filtro_ICostos_4("");
										$('#ComboTabla_Lista_Filtro_ICostos_4').focus();
										break;
									case 5:
										Actualiza_Maestro_Lista_Filtro_ICostos_5(datos_servicio);
										Desbloquear_Lista_Filtro_ICostos_5();
										Set_Lista_Filtro_ICostos_5("");
										$('#ComboTabla_Lista_Filtro_ICostos_5').focus();
										break;
									case 6:
										Actualiza_Maestro_Lista_Filtro_ICostos_6(datos_servicio);
										Desbloquear_Lista_Filtro_ICostos_6();
										Set_Lista_Filtro_ICostos_6("");
										$('#ComboTabla_Lista_Filtro_ICostos_6').focus();
										break;
									case 7:
										Actualiza_Maestro_Lista_Filtro_ICostos_7(datos_servicio);
										Desbloquear_Lista_Filtro_ICostos_7();
										Set_Lista_Filtro_ICostos_7("");
										$('#ComboTabla_Lista_Filtro_ICostos_7').focus();
										break;
								}
							}
						});

						$('#ComboTabla_Lista_Filtro_ICostos_' + id).show();
						$('#Texto_Filtro_ICostos_' + id).dxTextBox({ visible: false });
					} else {
						dataGrid_ICostos.getDataSource()._items[id - 1].TieneMaestro = false;
						$('#ComboTabla_Lista_Filtro_ICostos_' + id).hide();
						$('#Texto_Filtro_ICostos_' + id).dxTextBox({ visible: true });
					}
				}
			});

		}

		$scope.TeclaEnterInformeCostos_1Ctrl = function (valor) {
			dataGrid_ICostos.getDataSource()._items[0].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ICostos_2').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeCostos_2Ctrl = function (valor) {
			dataGrid_ICostos.getDataSource()._items[1].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ICostos_3').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeCostos_3Ctrl = function (valor) {
			dataGrid_ICostos.getDataSource()._items[2].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ICostos_4').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeCostos_4Ctrl = function (valor) {
			dataGrid_ICostos.getDataSource()._items[3].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ICostos_5').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeCostos_5Ctrl = function (valor) {
			dataGrid_ICostos.getDataSource()._items[4].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ICostos_6').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeCostos_6Ctrl = function (valor) {
			dataGrid_ICostos.getDataSource()._items[5].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_ICostos_7').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeCostos_7Ctrl = function (valor) {
			dataGrid_ICostos.getDataSource()._items[6].Texto = valor;
		}

		function asignarValorComboTabla(ID, Valor) {

			switch (ID) {
				case 1:
					Set_Lista_Filtro_ICostos_1(Valor);
					break;
				case 2:
					Set_Lista_Filtro_ICostos_2(Valor);
					break;
				case 3:
					Set_Lista_Filtro_ICostos_3(Valor);
					break;
				case 4:
					Set_Lista_Filtro_ICostos_4(Valor);
					break;
				case 5:
					Set_Lista_Filtro_ICostos_5(Valor);
					break;
				case 6:
					Set_Lista_Filtro_ICostos_6(Valor);
					break;
				case 7:
					Set_Lista_Filtro_ICostos_7(Valor);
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

	var data_fechas = ["Periodo", "Rango", "Fecha"];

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

	var Lista_Orden_AZ = [{ ID: true, Descripcion: "A-Z" }, { ID: false, Descripcion: "Z-A" }];

	Lista_Campo_Orden = [{ Campo: "Código", ID: "Codigo", },
	{ Campo: "Descripción", ID: "Descripcion", }]

});

function TeclaEnterInformeCostos_1() { angular.element('#InformesCostosController').scope().TeclaEnterInformeCostos_1Ctrl(txt_hgi_Lista_Filtro_1); }
function TeclaEnterInformeCostos_2() { angular.element('#InformesCostosController').scope().TeclaEnterInformeCostos_2Ctrl(txt_hgi_Lista_Filtro_2); }
function TeclaEnterInformeCostos_3() { angular.element('#InformesCostosController').scope().TeclaEnterInformeCostos_3Ctrl(txt_hgi_Lista_Filtro_3); }
function TeclaEnterInformeCostos_4() { angular.element('#InformesCostosController').scope().TeclaEnterInformeCostos_4Ctrl(txt_hgi_Lista_Filtro_4); }
function TeclaEnterInformeCostos_5() { angular.element('#InformesCostosController').scope().TeclaEnterInformeCostos_5Ctrl(txt_hgi_Lista_Filtro_5); }
function TeclaEnterInformeCostos_6() { angular.element('#InformesCostosController').scope().TeclaEnterInformeCostos_6Ctrl(txt_hgi_Lista_Filtro_6); }
function TeclaEnterInformeCostos_7() { angular.element('#InformesCostosController').scope().TeclaEnterInformeCostos_7Ctrl(txt_hgi_Lista_Filtro_7); }
