var dataGrid_IInventarios;

app.controller('InformesInventariosController', function InformesInventariosController($scope, $rootScope, $location, SrvListaGenerica, SrvComboTabla, SrvInformes, SrvEmpresas, SrvPlantillas) {

	var txt_hgi_Fecha_Desde_Informe_Inventario = new Date().toDateString();
	var txt_hgi_Fecha_Hasta_Informe_Inventario = new Date().toDateString();
	var txt_hgi_Informe_Inventario;
	var txt_hgi_Plantilla_Filtros_IInventario, txt_hgi_Plantilla_Guid_IInventario;
	var txt_hgi_Titulo_Informe_IInventario;
	var Ingresar, Editar, Eliminar, titulo_informe_defecto_IInventario;
	var txt_hgi_Tipo_Fecha_Informe_Inventario = "Periodo";
	var txt_hgi_Expresado_En_IInventario = "Pesos";

	var txt_hgi_Filtro1_IInventario = false, txt_hgi_Filtro2_IInventario = false, txt_hgi_Filtro3_IInventario = false, txt_hgi_Filtro4_IInventario = false;
	var txt_hgi_Columna1_IInventario = "", txt_hgi_Columna2_IInventario = "", txt_hgi_Columna3_IInventario = "", txt_hgi_Columna4_IInventario = "";
	var txt_hgi_Texto1_IInventario = 0;
	var txt_hgi_RgTipo1_IInventario;
	var combotablaGenerico;

	$('#Lista_Informes_IInventarios').dxSelectBox({
		placeholder: "",
	});

	$('#Lista_Plantillas_IInventarios').dxSelectBox({
		placeholder: "Seleccione una Plantilla",
	});

	SrvListaGenerica.ObtenerFiltro({
		Nombre: 'Usuario_IInventario',
		Titulo: 'Usuario',
		urlapi: '/api/Usuarios/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		index: 1,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "StrIdUsuario",
		Campo_Descripcion: "StrNombre",
	}).then(function (Datos) {
		$scope.txtPlantillaFiltros_Usuario_IInventarios = Datos;
	});

	$("#BtnCancelarCopiaPlantillaFiltros_IInventarios").dxButton({
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros_IInventarios');
		}
	});

	$("#BtnGuardarCopiaPlantillaFiltros_IInventarios").dxButton({
		icon: "copy",
		text: "Copiar",
		type: "default",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros_IInventarios');
			SrvPlantillas.CopiarPlantilla(txt_hgi_Informe_Inventario, txt_hgi_Plantilla_Guid_IInventario, txt_hgi_Usuario_IInventario).then(function (result) {
				LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + result.Usuario, 'btn btn-success', 'Aceptar');
			});
		}
	});

	$("#txtInformeTitulo_IInventarios").dxTextBox({
		value: "",
		showClearButton: true,
		placeholder: "Título del Informe",
		onValueChanged: function (data) {
			txt_hgi_Titulo_Informe_IInventario = data.value;
		}
	});

	//Consultar lista de informes a los que tiene permiso	
	SrvInformes.ObtenerInformes("2310413").then(function (result) {

		$('#Lista_Informes_IInventarios').dxSelectBox({
			placeholder: "Seleccione el Informe",
			dataSource: new DevExpress.data.ArrayStore({
				data: result,
				key: "Opcion"
			}),
			displayExpr: "Descripcion",
			valueExpr: "Opcion",

			onValueChanged: function (data) {
				txt_hgi_Informe_Inventario = data.value;

				var datos_item = data.component.option('selectedItem');
				Ingresar = datos_item.Ingresar;
				Editar = datos_item.Editar;
				Eliminar = datos_item.Eliminar;

				titulo_informe_defecto_IInventario = datos_item.Descripcion;

				$("#txtInformeTitulo_IInventarios").dxTextBox({
					value: titulo_informe_defecto_IInventario,
				});

				//*******************
				Evento_Lista_Informes();
				//*******************
			}
		})

		CargarFiltros();
		dataGrid_IInventarios.option({ disabled: true });

		$("#BtnGuardarPlantillaInforme_IInventarios").dxButton({
			icon: "save",
			hint: "Guardar Plantilla",
			onClick: function (e) {
				if (!txt_hgi_Informe_Inventario)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_IInventario)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar o digitar el nombre de plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					var filtros = ConstruirFiltros();
					SrvPlantillas.Guardar(filtros).then(function (result) {
						CargarPlantillasInforme();
					});
				}
			}
		});

		$("#BtnEliminarPlantillaInforme_IInventarios").dxButton({
			icon: "clear",
			hint: "Eliminar Plantilla",
			onClick: function (e) {
				if (!txt_hgi_Informe_Inventario)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_IInventario)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					SrvPlantillas.Eliminar(txt_hgi_Informe_Inventario, txt_hgi_Plantilla_Filtros_IInventario).then(function (result) {
						Evento_Lista_Informes();
					});
				}
			}
		});

		$("#BtnCopiarPlantillaInforme_IInventarios").dxButton({
			icon: "copy",
			hint: "Copiar Plantilla",
			onClick: function (e) {

				if (!txt_hgi_Informe_Inventario)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
				else if (!txt_hgi_Plantilla_Filtros_IInventario)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
				else {
					abrirModal("modal_CopiaPlantillaFiltros_IInventarios");
				}

			}
		});

		$("#BtnCargarPlantillaDefectoInforme_IInventarios").dxButton({
			icon: "refresh",
			hint: "Cargar Plantilla Defecto",
			onClick: function (e) {

				if (!txt_hgi_Informe_Inventario)
					LoadSwalBasic('error', 'Notificación', "Debe seleccionar un informe para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
				else {
					Evento_Lista_Informes();
					CargarFiltros();
				}

			}
		});

		$("#BtnGenerar_IInventarios").dxButton({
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

		$("#RBFechas_IInventarios").dxRadioGroup({
			items: data_fechas,
			value: data_fechas[0],
			layout: "horizontal",
			onValueChanged: function (data) {
				txt_hgi_Tipo_Fecha_Informe_Inventario = data.value;

				var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
				var anyo = datos_usuario[0].IntAnoAd;
				var periodo = datos_usuario[0].IntPeriodoAd;

				var fecha_base = new Date();

				if (data.value == "Periodo") {

					txt_hgi_Fecha_Desde_Informe_Inventario = new Date(anyo, periodo, 1).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Inventario = new Date(anyo, periodo + 1, 1).toDateString();

					$("#FechaDesde_IInventarios").dxDateBox({ visible: false, value: txt_hgi_Fecha_Desde_Informe_Inventario });
					$("#FechaHasta_IInventarios").dxDateBox({ visible: false, value: txt_hgi_Fecha_Hasta_Informe_Inventario });
				}

				if (data.value == "Rango") {
					txt_hgi_Fecha_Desde_Informe_Inventario = new Date(anyo, periodo - 1, 1).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Inventario = new Date(anyo, periodo - 1, fecha_base.getDate()).toDateString();

					$("#FechaDesde_IInventarios").dxDateBox({ visible: true, value: txt_hgi_Fecha_Desde_Informe_Inventario });
					$("#FechaHasta_IInventarios").dxDateBox({ visible: true, value: txt_hgi_Fecha_Hasta_Informe_Inventario });
				}

				if (data.value == "Fecha") {
					txt_hgi_Fecha_Desde_Informe_Inventario = new Date(fecha_base).toDateString();
					txt_hgi_Fecha_Hasta_Informe_Inventario = new Date(fecha_base).toDateString();

					$("#FechaDesde_IInventarios").dxDateBox({ visible: true, value: txt_hgi_Fecha_Desde_Informe_Inventario });
					$("#FechaHasta_IInventarios").dxDateBox({ visible: false, value: txt_hgi_Fecha_Hasta_Informe_Inventario });
				}

			}
		});

		$("#FechaDesde_IInventarios").dxDateBox({
			type: "date",
			visible: false,
			value: new Date().toDateString(),
			displayFormat: "yyyy-MM-dd",
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					txt_hgi_Fecha_Desde_Informe_Inventario = null;
				} else {
					txt_hgi_Fecha_Desde_Informe_Inventario = new Date(data.value).toDateString();
				}
			}
			, onKeyDown: function (data) {

			}

		});

		$("#FechaHasta_IInventarios").dxDateBox({
			type: "date",
			visible: false,
			value: new Date().toDateString(),
			displayFormat: "yyyy-MM-dd",
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					txt_hgi_Fecha_Hasta_Informe_Inventario = null;
				} else {
					txt_hgi_Fecha_Hasta_Informe_Inventario = new Date(data.value).toDateString();
				}
			}
			, onKeyDown: function (data) {

			}

		});

		$("#TxtExpresadoEn_IInventarios").dxSelectBox({
			items: data_expresado_en,
			value: data_expresado_en[0],
			onValueChanged: function (data) {
				txt_hgi_Expresado_En_IInventario = data.value;
			}
		});

		$("#ChkFiltro1_IInventarios").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro1_IInventario = data.value;
			}
		});

		$("#ChkFiltro2_IInventarios").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro2_IInventario = data.value;
			}
		});

		$("#ChkFiltro3_IInventarios").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro3_IInventario = data.value;
			}
		});

		$("#ChkFiltro4_IInventarios").dxCheckBox({
			value: false,
			onValueChanged: function (data) {
				txt_hgi_Filtro4_IInventario = data.value;
			}
		});

		$("#CboColumna1_IInventarios").dxSelectBox({
			width: '60%',
			placeholder: "",
			onValueChanged: function (data) {
				txt_hgi_Columna1_IInventario = data.value;
			}
		});

		$("#CboColumna2_IInventarios").dxSelectBox({
			width: '60%',
			placeholder: "",
			onValueChanged: function (data) {
				txt_hgi_Columna2_IInventario = data.value;
			}
		});

		$("#CboColumna3_IInventarios").dxSelectBox({
			width: '60%',
			placeholder: "",
			onValueChanged: function (data) {
				txt_hgi_Columna3_IInventario = data.value;
			}
		});

		$("#CboColumna4_IInventarios").dxSelectBox({
			width: '60%',
			placeholder: "",
			onValueChanged: function (data) {
				txt_hgi_Columna4_IInventario = data.value;
			}
		});

		$("#TxtTexto1_IInventarios").dxNumberBox({
			value: 0,
			width: '20%',
			onValueChanged: function (data) {
				txt_hgi_Texto1_IInventario = data.value;
			}
		});

		$("#RgTipo1_IInventarios").dxRadioGroup({
			layout: "vertical",
			displayExpr: "Descripcion",
			valueExpr: "Codigo",
			onValueChanged: function (data) {
				txt_hgi_RgTipo1_IInventario = data.value;
			},
		});

		function Evento_Lista_Informes() {
			if (txt_hgi_Informe_Inventario) {

				SrvInformes.ObtenerCamposInventarios(txt_hgi_Informe_Inventario).then(function (result) {
					$("#txtInformeTitulo_IInventarios").dxTextBox({
						value: titulo_informe_defecto_IInventario,
					});

					CargarFiltros(result);
					dataGrid_IInventarios.option({ disabled: false });

					$('#Lista_Plantillas_IInventarios').dxSelectBox({ value: null });
					CargarPlantillasInforme();
				});
			}
		}

		function CargarPlantillasInforme() {
			SrvPlantillas.ObtenerPlantillasInforme(txt_hgi_Informe_Inventario).then(function (result) {

				$("#BtnGuardarPlantillaInforme_IInventarios").dxButton({ disabled: (Editar) ? false : true });
				$("#BtnEliminarPlantillaInforme_IInventarios").dxButton({ disabled: (Eliminar) ? false : true });
				$("#BtnCopiarPlantillaInforme_IInventarios").dxButton({ disabled: (Editar) ? false : true });

				$('#Lista_Plantillas_IInventarios').dxSelectBox({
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
						id: "SlbListaPlantillas",
					},
					onFocusOut: function (data) {
						$('#Lista_Plantillas_IInventarios').dxSelectBox({ placeholder: "" });
						$('#SlbListaPlantillas').val(txt_hgi_Plantilla_Filtros_IInventario);
					},
					onKeyUp: function (data) {
						txt_hgi_Plantilla_Filtros_IInventario = $('#SlbListaPlantillas').val();
					},
					onValueChanged: function (data) {

						if (data.value != undefined) {
							var datos_item = data.component.option('selectedItem');
							txt_hgi_Plantilla_Filtros_IInventario = datos_item.Plantilla;
							txt_hgi_Plantilla_Guid_IInventario = datos_item.IdSeguridad;

							CargarPlantillaFiltros(datos_item, 'IInventarios');

						} else
							txt_hgi_Plantilla_Filtros_IInventario = data.component.option('selectedItem');
					}
				});
			});
		}

		function CargarFiltrosPorInforme(datos_item) {
			if (txt_hgi_Informe_Inventario == "23104134") {
				$("#ChkFiltro1_IInventarios").dxCheckBox({
					value: datos_item.IntChk1,
				});

				$("#ChkFiltro2_IInventarios").dxCheckBox({
					value: datos_item.IntChk2,
				});

				$("#ChkFiltro3_IInventarios").dxCheckBox({
					value: datos_item.IntChk3,
				});
			}

			if (txt_hgi_Informe_Inventario == "23104132") {
				$("#ChkFiltro1_IInventarios").dxCheckBox({
					value: datos_item.IntChk1,
				});

				$("#ChkFiltro2_IInventarios").dxCheckBox({
					value: datos_item.IntChk2,
				});

				$("#ChkFiltro3_IInventarios").dxCheckBox({
					value: datos_item.IntChk3,
				});

				$("#ChkFiltro4_IInventarios").dxCheckBox({
					value: datos_item.IntChk4,
				});

				$("#CboColumna1_IInventarios").dxSelectBox({ value: datos_item.StrCol1 });
				$("#CboColumna2_IInventarios").dxSelectBox({ value: datos_item.StrCol2 });
				$("#CboColumna3_IInventarios").dxSelectBox({ value: datos_item.StrCol3 });
				$("#CboColumna4_IInventarios").dxSelectBox({ value: datos_item.StrCol4 });

				$("#TxtTexto1_IInventarios").dxNumberBox({ value: datos_item.StrTxt1 });
			}

			if (txt_hgi_Informe_Inventario == "23104131") {
				$("#ChkFiltro1_IInventarios").dxCheckBox({
					value: datos_item.IntChk1,
				});
			}
		}

		function ConstruirFiltros() {

			if (dataGrid_IInventarios.getDataSource()._items[0].TieneMaestro) {
				dataGrid_IInventarios.getDataSource()._items[0].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IInventarios_1]').val();
			}

			if (dataGrid_IInventarios.getDataSource()._items[1].TieneMaestro) {
				dataGrid_IInventarios.getDataSource()._items[1].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IInventarios_2]').val();
			}

			if (dataGrid_IInventarios.getDataSource()._items[2].TieneMaestro) {
				dataGrid_IInventarios.getDataSource()._items[2].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IInventarios_3]').val();
			}

			if (dataGrid_IInventarios.getDataSource()._items[3].TieneMaestro) {
				dataGrid_IInventarios.getDataSource()._items[3].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IInventarios_4]').val();
			}

			if (dataGrid_IInventarios.getDataSource()._items[4].TieneMaestro) {
				dataGrid_IInventarios.getDataSource()._items[4].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IInventarios_5]').val();
			}

			if (dataGrid_IInventarios.getDataSource()._items[5].TieneMaestro) {
				dataGrid_IInventarios.getDataSource()._items[5].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IInventarios_6]').val();
			}

			if (dataGrid_IInventarios.getDataSource()._items[6].TieneMaestro) {
				dataGrid_IInventarios.getDataSource()._items[6].Texto = $('input:text[name=txt_filtro_Lista_Filtro_IInventarios_7]').val();
			}

			if (txt_hgi_Tipo_Fecha_Informe_Inventario == "Fecha")
				txt_hgi_Fecha_Hasta_Informe_Inventario = txt_hgi_Fecha_Desde_Informe_Inventario;

			var reporte = {
				InformePadre: "2310413",
				Informe: txt_hgi_Informe_Inventario,
				ExpresadoEn: txt_hgi_Expresado_En_IInventario,
				OptIntervalo: txt_hgi_Tipo_Fecha_Informe_Inventario,
				Filtro1: txt_hgi_Filtro1_IInventario,
				Filtro2: txt_hgi_Filtro2_IInventario,
				Filtro3: txt_hgi_Filtro3_IInventario,
				Filtro4: txt_hgi_Filtro4_IInventario,
				RgTipo1: txt_hgi_RgTipo1_IInventario,
				Combo1: txt_hgi_Columna1_IInventario,
				Combo2: txt_hgi_Columna2_IInventario,
				Combo3: txt_hgi_Columna3_IInventario,
				Combo4: txt_hgi_Columna4_IInventario,
				Texto1: txt_hgi_Texto1_IInventario,
				Fecha_Desde: txt_hgi_Fecha_Desde_Informe_Inventario,
				Fecha_Hasta: txt_hgi_Fecha_Hasta_Informe_Inventario,
				AGrupoRep: dataGrid_IInventarios.getDataSource()._items,
				TblPlantilla_Plantilla: txt_hgi_Plantilla_Filtros_IInventario,
				Titulo_Informe: txt_hgi_Titulo_Informe_IInventario,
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

			dataGrid_IInventarios = $("#Informes_IInventarios").dxDataGrid({
				height: 310,
				dataSource: ProcesarCamposDefecto(Lista_Campos_Defecto),
				keyExpr: "ID",
				//focusedRowEnabled: true,
				showBorders: true,
				onContentReady: function (e) {
					$('#Informes_IInventarios .dx-row.dx-data-row.dx-column-lines').removeClass("dx-row dx-data-row dx-column-lines")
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
						$('<div id="Muestra_IInventarios_' + options.data.ID + '" style="margin-top: 20%;"></div>').dxCheckBox({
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
						$('<div id="tCampo_IInventarios_' + options.data.ID + '"></div>').dxSelectBox({
							placeholder: "Seleccione el Campo",
							dataSource: new DevExpress.data.ArrayStore({
								data: Lista_Campos,
								key: "Campo"
							}),
							inputAttr: {
								id: "txtCampo_IInventarios_IInventarios_" + options.data.ID,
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
									$("#txt_filtro_Lista_Filtro_IInventarios_" + options.data.ID).focus();
									$("#tCampo_IInventarios_" + options.data.ID).dxSelectBox("instance").close();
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

						$('<div id="Texto_Filtro_IInventarios_' + options.data.ID + '"></div>').dxTextBox({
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
							Nombre: "Lista_Filtro_IInventarios_" + options.data.ID,
							ValidarVacio: true,
							LargoCodigo: 3,
							LargoTexto: 9,
							EsFiltro: true,
							index: 99999999,
							Nombre_Function: "TeclaEnterInformeInventario_" + options.data.ID + "();",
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
						$('<div id="ChkSp_IInventarios_' + options.data.ID + '"></div>').dxCheckBox({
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
						$('<div id="ChkRepeticion_IInventarios_' + options.data.ID + '"></div>').dxCheckBox({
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
						$('<div id="Alto_Pagina_IInventarios_' + options.data.ID + '"></div>').dxNumberBox({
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
						$('<div id="Borde_IInventarios_' + options.data.ID + '"></div>').dxSelectBox({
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
						$('<div id="OrdenC_IInventarios_' + options.data.ID + '"></div>').dxSelectBox({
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
						$('<div id="OrdenAZ_IInventarios_' + options.data.ID + '"></div>').dxSelectBox({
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
			$("#ChkFiltro1_IInventarios").dxCheckBox({ visible: false });
			$("#ChkFiltro2_IInventarios").dxCheckBox({ visible: false });
			$("#ChkFiltro3_IInventarios").dxCheckBox({ visible: false });
			$("#ChkFiltro4_IInventarios").dxCheckBox({ visible: false });
			$("#RgTipo1_IInventarios").dxRadioGroup({ visible: false });
			$("#CboColumna1_IInventarios").dxSelectBox({ visible: false });
			$("#CboColumna2_IInventarios").dxSelectBox({ visible: false });
			$("#CboColumna3_IInventarios").dxSelectBox({ visible: false });
			$("#CboColumna4_IInventarios").dxSelectBox({ visible: false });
			$("#TxtTexto1_IInventarios").dxNumberBox({ visible: false });
			$('#LblCboColumna1_IInventarios').text("");
			$('#LblCboColumna2_IInventarios').text("");
			$('#LblCboColumna3_IInventarios').text("");
			$('#LblTxtTexto1_IInventarios').text("");

			if (txt_hgi_Informe_Inventario == "23104134") {
				$("#RBFechas_IInventarios").dxRadioGroup({ disabled: true });
				$("#ChkFiltro1_IInventarios").dxCheckBox({ visible: true, text: 'Físico', value: false });
				$("#ChkFiltro2_IInventarios").dxCheckBox({ visible: true, text: 'Solo Diferencias', value: true });
				$("#ChkFiltro3_IInventarios").dxCheckBox({ visible: true, text: 'Observaciones', value: false });
				$("#RgTipo1_IInventarios").dxRadioGroup({ visible: true, items: datos_RgTipo1_23104134, value: datos_RgTipo1_23104134[0].Codigo });
			}

			if (txt_hgi_Informe_Inventario == "23104132") {
				$("#RBFechas_IInventarios").dxRadioGroup({ disabled: true });
				$("#ChkFiltro1_IInventarios").dxCheckBox({ visible: true, text: 'Saldo Positivo', value: true });
				$("#ChkFiltro2_IInventarios").dxCheckBox({ visible: true, text: 'Saldo Negativo', value: true });
				$("#ChkFiltro3_IInventarios").dxCheckBox({ visible: true, text: 'Sin Saldo', value: false });
				$("#ChkFiltro4_IInventarios").dxCheckBox({ visible: true, text: 'Valoriza', value: true });

				SrvEmpresas.ConsultarAutenticadaSinPermiso().then(function (response) {
					var lista_combo1 = ["", "CodAlterno", "Ean", "Grupo", "Unidad", "Lote", "Ubicacion", "Ubic_Lote", response.StrParam1Producto, response.StrParam2Producto, response.StrParam3Producto];
					$('#LblCboColumna1_IInventarios').text("Col 3");
					$("#CboColumna1_IInventarios").dxSelectBox({ visible: true, items: lista_combo1, value: "" });
				});

				$('#LblCboColumna2_IInventarios').text("Col 5");
				$("#CboColumna2_IInventarios").dxSelectBox({ visible: true, items: datos_CboColumna4_23104132, value: "" });

				$('#LblCboColumna3_IInventarios').text("Col 6");
				$("#CboColumna3_IInventarios").dxSelectBox({ visible: true, items: datos_CboColumna4_23104132, value: "" });

				$('#LblCboColumna4_IInventarios').text("");
				$("#CboColumna1_IInventarios").dxSelectBox({ visible: true, items: datos_CboColumna4_23104132, value: "Costo" });

				$('#LblTxtTexto1_IInventarios').text("Cantidad <");
				$("#TxtTexto1_IInventarios").dxNumberBox({ visible: true, value: 0 });
			}

			if (txt_hgi_Informe_Inventario == "23104131") {
				$("#RBFechas_IInventarios").dxRadioGroup({ disabled: false });
				$("#ChkFiltro1_IInventarios").dxCheckBox({ visible: true, text: 'Solo Cantidad', value: false });
			}
		}

		function LimpiarFiltro(id) {

			$('#ComboTabla_Lista_Filtro_IInventarios_' + id).show();
			$('#Texto_Filtro_IInventarios_' + id).dxTextBox({ visible: false });
			dataGrid_IInventarios.getDataSource()._items[id - 1].Texto = "";
			switch (id) {
				case 1:
					Bloquear_Lista_Filtro_IInventarios_1();
					Set_Lista_Filtro_IInventarios_1("");
					$('#ComboTabla_Lista_Filtro_IInventarios_1').focus();
					break;
				case 2:
					Bloquear_Lista_Filtro_IInventarios_2();
					Set_Lista_Filtro_IInventarios_2("");
					$('#ComboTabla_Lista_Filtro_IInventarios_2').focus();
					break;
				case 3:
					Bloquear_Lista_Filtro_IInventarios_3();
					Set_Lista_Filtro_IInventarios_3("");
					$('#ComboTabla_Lista_Filtro_IInventarios_3').focus();
					break;
				case 4:
					Bloquear_Lista_Filtro_IInventarios_4();
					Set_Lista_Filtro_IInventarios_4("");
					$('#ComboTabla_Lista_Filtro_IInventarios_4').focus();
					break;
				case 5:
					Bloquear_Lista_Filtro_IInventarios_5();
					Set_Lista_Filtro_IInventarios_5("");
					$('#ComboTabla_Lista_Filtro_IInventarios_5').focus();
					break;
				case 6:
					Bloquear_Lista_Filtro_IInventarios_6();
					Set_Lista_Filtro_IInventarios_6("");
					$('#ComboTabla_Lista_Filtro_IInventarios_6').focus();
					break;
				case 7:
					Bloquear_Lista_Filtro_IInventarios_7();
					Set_Lista_Filtro_IInventarios_7("");
					$('#ComboTabla_Lista_Filtro_IInventarios_7').focus();
					break;
			}

		}

		function cargarComboTabla(campo, id, lista_campos) {

			lista_campos.forEach(function (d) {
				var datos_servicio;
				if (campo == d.Campo) {
					dataGrid_IInventarios.getDataSource()._items[id - 1].Texto = "*";
					if (d.ruta_servicio != "") {
						dataGrid_IInventarios.getDataSource()._items[id - 1].TieneMaestro = true;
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
										Actualiza_Maestro_Lista_Filtro_IInventarios_1(datos_servicio);
										Desbloquear_Lista_Filtro_IInventarios_1();
										Set_Lista_Filtro_IInventarios_1("");
										$('#ComboTabla_Lista_Filtro_IInventarios_1').focus();
										break;
									case 2:
										Actualiza_Maestro_Lista_Filtro_IInventarios_2(datos_servicio);
										Desbloquear_Lista_Filtro_IInventarios_2();
										Set_Lista_Filtro_IInventarios_2("");
										$('#ComboTabla_Lista_Filtro_IInventarios_2').focus();
										break;
									case 3:
										Actualiza_Maestro_Lista_Filtro_IInventarios_3(datos_servicio);
										Desbloquear_Lista_Filtro_IInventarios_3();
										Set_Lista_Filtro_IInventarios_3("");
										$('#ComboTabla_Lista_Filtro_IInventarios_3').focus();
										break;
									case 4:
										Actualiza_Maestro_Lista_Filtro_IInventarios_4(datos_servicio);
										Desbloquear_Lista_Filtro_IInventarios_4();
										Set_Lista_Filtro_IInventarios_4("");
										$('#ComboTabla_Lista_Filtro_IInventarios_4').focus();
										break;
									case 5:
										Actualiza_Maestro_Lista_Filtro_IInventarios_5(datos_servicio);
										Desbloquear_Lista_Filtro_IInventarios_5();
										Set_Lista_Filtro_IInventarios_5("");
										$('#ComboTabla_Lista_Filtro_IInventarios_5').focus();
										break;
									case 6:
										Actualiza_Maestro_Lista_Filtro_IInventarios_6(datos_servicio);
										Desbloquear_Lista_Filtro_IInventarios_6();
										Set_Lista_Filtro_IInventarios_6("");
										$('#ComboTabla_Lista_Filtro_IInventarios_6').focus();
										break;
									case 7:
										Actualiza_Maestro_Lista_Filtro_IInventarios_7(datos_servicio);
										Desbloquear_Lista_Filtro_IInventarios_7();
										Set_Lista_Filtro_IInventarios_7("");
										$('#ComboTabla_Lista_Filtro_IInventarios_7').focus();
										break;
								}
							}
						});

						$('#ComboTabla_Lista_Filtro_IInventarios_' + id).show();
						$('#TextTexto_Filtro_IInventarios_o_Filtro_' + id).dxTextBox({ visible: false });
					} else {
						dataGrid_IInventarios.getDataSource()._items[id - 1].TieneMaestro = false;
						$('#ComboTabla_Lista_Filtro_IInventarios_' + id).hide();
						$('#Texto_Filtro_IInventarios_' + id).dxTextBox({ visible: true });
					}
				}
			});

		}

		$scope.TeclaEnterInformeInventario_1Ctrl = function (valor) {
			dataGrid_IInventarios.getDataSource()._items[0].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IInventarios_2').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeInventario_2Ctrl = function (valor) {
			dataGrid_IInventarios.getDataSource()._items[1].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IInventarios_3').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeInventario_3Ctrl = function (valor) {
			dataGrid_IInventarios.getDataSource()._items[2].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IInventarios_4').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeInventario_4Ctrl = function (valor) {
			dataGrid_IInventarios.getDataSource()._items[3].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IInventarios_5').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeInventario_5Ctrl = function (valor) {
			dataGrid_IInventarios.getDataSource()._items[4].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IInventarios_6').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeInventario_6Ctrl = function (valor) {
			dataGrid_IInventarios.getDataSource()._items[5].Texto = valor;
			setTimeout(function (e) {
				$('#txtCampo_IInventarios_7').focus();
			}, 1000);
		}

		$scope.TeclaEnterInformeInventario_7Ctrl = function (valor) {
			dataGrid_IInventarios.getDataSource()._items[6].Texto = valor;
		}

		function asignarValorComboTabla(ID, Valor) {

			switch (ID) {
				case 1:
					Set_Lista_Filtro_IInventarios_1(Valor);
					break;
				case 2:
					Set_Lista_Filtro_IInventarios_2(Valor);
					break;
				case 3:
					Set_Lista_Filtro_IInventarios_3(Valor);
					break;
				case 4:
					Set_Lista_Filtro_IInventarios_4(Valor);
					break;
				case 5:
					Set_Lista_Filtro_IInventarios_5(Valor);
					break;
				case 6:
					Set_Lista_Filtro_IInventarios_6(Valor);
					break;
				case 7:
					Set_Lista_Filtro_IInventarios_7(Valor);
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

	Lista_Campo_Orden = [{ Campo: "Código", ID: "Codigo", },
{ Campo: "Descripción", ID: "Descripcion", }]

	var datos_RgTipo1_23104134 = [{ Codigo: 0, Descripcion: 'Faltantes', }, { Codigo: 1, Descripcion: 'Sobrantes', }, { Codigo: 2, Descripcion: 'Ambos', }]

	var datos_CboColumna4_23104132 = ["", "Costo", "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "PrecioCompra", "Ubicacion"];
});



function TeclaEnterInformeInventario_1() { angular.element('#InformesInventariosController').scope().TeclaEnterInformeInventario_1Ctrl(txt_hgi_Lista_Filtro_IInventarios_1); }
function TeclaEnterInformeInventario_2() { angular.element('#InformesInventariosController').scope().TeclaEnterInformeInventario_2Ctrl(txt_hgi_Lista_Filtro_IInventarios_2); }
function TeclaEnterInformeInventario_3() { angular.element('#InformesInventariosController').scope().TeclaEnterInformeInventario_3Ctrl(txt_hgi_Lista_Filtro_IInventarios_3); }
function TeclaEnterInformeInventario_4() { angular.element('#InformesInventariosController').scope().TeclaEnterInformeInventario_4Ctrl(txt_hgi_Lista_Filtro_IInventarios_4); }
function TeclaEnterInformeInventario_5() { angular.element('#InformesInventariosController').scope().TeclaEnterInformeInventario_5Ctrl(txt_hgi_Lista_Filtro_IInventarios_5); }
function TeclaEnterInformeInventario_6() { angular.element('#InformesInventariosController').scope().TeclaEnterInformeInventario_6Ctrl(txt_hgi_Lista_Filtro_IInventarios_6); }
function TeclaEnterInformeInventario_7() { angular.element('#InformesInventariosController').scope().TeclaEnterInformeInventario_7Ctrl(txt_hgi_Lista_Filtro_IInventarios_7); }