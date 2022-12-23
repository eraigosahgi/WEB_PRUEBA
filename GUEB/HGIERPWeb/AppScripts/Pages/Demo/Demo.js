
var dataGrid;

var seleccion;
var indexSeleccionado = 0;
var IdSeleccionado;


const filter = [
  ['Product_Current_Inventory', '<>', 0],
  'or',
  [
    ['Product_Name', 'contains', 'HD'],
    'and',
    ['Product_Cost', '<', 200],
  ],
];

const fields = [
  {
  	caption: 'ID',
  	width: 50,
  	dataField: 'Product_ID',
  	dataType: 'number',
  }, {
  	dataField: 'Product_Name',
  	dataType: 'string',
  }, {
  	caption: 'Cost',
  	dataField: 'Product_Cost',
  	dataType: 'number',
  	format: 'currency',
  }, {
  	dataField: 'Product_Sale_Price',
  	caption: 'Sale Price',
  	dataType: 'number',
  	format: 'currency',
  }, {
  	dataField: 'Product_Retail_Price',
  	caption: 'Retail Price',
  	dataType: 'number',
  	format: 'currency',
  }, {
  	dataField: 'Product_Current_Inventory',
  	dataType: 'number',
  	caption: 'Inventory',
  },
];


const TAB_SIZE = 4;


app.controller('DemoController', function DemoController($scope, $rootScope, $location, SrvComboTabla) {



	$(() => {
		$('#gridContainer').dxDataGrid({
			dataSource: '/DiccionarioAyuda.json',
			columns: ['CompanyName', 'City', 'State', 'Phone', 'Fax'],
			showBorders: true,
		});
	});




	$('#filterBuilder').dxFilterBuilder({
		onValueChanged: updateTexts,
		fields,
		value: filter,
	});

	function updateTexts(e) {
		$('#dataSourceText').text(formatValue(e.component.getFilterExpression(), 4));
	}


	function formatValue(value, spaces) {
		if (value && Array.isArray(value[0])) {
			return `[${getLineBreak(spaces)}${value.map((item) => (Array.isArray(item[0]) ? formatValue(item, spaces + TAB_SIZE) : JSON.stringify(item))).join(`,${getLineBreak(spaces)}`)}${getLineBreak(spaces - TAB_SIZE)}]`;
		}
		return JSON.stringify(value);
	}

	function getLineBreak(spaces) {
		return `\r\n${new Array(spaces + 1).join(' ')}`;
	}



	var txt_hgi_Fecha_Desde_Informe_Documentos = new Date().toDateString();
	var txt_hgi_Fecha_Hasta_Informe_Documentos = new Date().toDateString();
	var txt_hgi_Informe_Documentos;
	var txt_hgi_Tipo_Fecha_Informe_Documentos = "Periodo";
	var combotablaGenerico;

	$('#Lista_Informes').dxSelectBox({
		dataSource: new DevExpress.data.ArrayStore({
			data: data_informes,
			key: "ID"
		}),
		displayExpr: "Descripcion",
		valueExpr: "ID",

		onValueChanged: function (data) {
			txt_hgi_Informe_Documentos = data.value;
			//*******************
			if (txt_hgi_Informe_Documentos) {
				$.ajax({

					url: sessionStorage.getItem("RutaServicios") + '/api/InformeDocumentos/ConsultarCampos', type: 'GET',
					headers:
					{
						'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
					},
					success: function (result) {
						CargarFiltros(result);
						dataGrid.option({ disabled: false });
					}
				});
			}
			//*******************
		}
	})

	$("#txtPlantilla").dxTextBox({
		value: "Plantilla de Prueba"
	});

	$("#btnGuardarPlantilla").dxButton({
		icon: "save",
		onClick: function (e) {
			DevExpress.ui.notify("The Done button was clicked");
		}
	});

	$("#btnEliminarPlantilla").dxButton({
		icon: "remove",
		onClick: function (e) {
			DevExpress.ui.notify("The Done button was clicked");
		}
	});

	$("#btnUsuariosPlantilla").dxButton({
		icon: "search",
		onClick: function (e) {
			DevExpress.ui.notify("The Done button was clicked");
		}
	});




	$("#txtTitulo").dxTextBox({
		value: "Título de Prueba"
	});




	CargarFiltros();
	dataGrid.option({ disabled: true });


	/*
	$("#BtnSubir").dxButton({
		icon: "arrowup",
		onClick: function (e) {
			if (indexSeleccionado > 0) {
				var seleccionTemporal = IdSeleccionado;
				data_campos.splice(indexSeleccionado, 1);
				data_campos.splice(indexSeleccionado - 1, 0, seleccion);
				dataGrid.refresh();

				indexSeleccionado = indexSeleccionado - 1;
				dataGrid.option("focusedRowKey", 0);
				dataGrid.option("focusedRowKey", IdSeleccionado);

				$("#BtnSubir").dxButton({ disabled: true });
				setTimeout(function () {
					dataGrid.option("focusedRowKey", 0);
					dataGrid.option("focusedRowKey", seleccionTemporal);
					$("#BtnSubir").dxButton({ disabled: false });
				}, 500);
			}
		}
	});

	$("#BtnBajar").dxButton({
		icon: "arrowdown",
		onClick: function (e) {
			if (indexSeleccionado < 6) {
				var seleccionTemporal = IdSeleccionado;
				data_campos.splice(indexSeleccionado, 1);
				data_campos.splice(indexSeleccionado + 1, 0, seleccion);
				dataGrid.refresh();

				indexSeleccionado = indexSeleccionado + 1;
				dataGrid.option("focusedRowKey", 0);
				dataGrid.option("focusedRowKey", IdSeleccionado);

				$("#BtnBajar").dxButton({ disabled: true });
				setTimeout(function () {
					dataGrid.option("focusedRowKey", 0);
					dataGrid.option("focusedRowKey", seleccionTemporal);
					$("#BtnBajar").dxButton({ disabled: false });
				}, 500);
			}
		}
	});
	*/


	$("#BtnGenerar").dxButton({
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


					if (dataGrid._options.dataSource[0].TieneMaestro && txt_hgi_Lista_Filtro_1 == "" && dataGrid._options.dataSource[0].Texto != "") {
						dataGrid._options.dataSource[0].Texto = "*";
					}

					if (dataGrid._options.dataSource[1].TieneMaestro && txt_hgi_Lista_Filtro_2 == "" && dataGrid._options.dataSource[1].Texto != "") {
						dataGrid._options.dataSource[1].Texto = "*";
					}

					if (dataGrid._options.dataSource[2].TieneMaestro && txt_hgi_Lista_Filtro_3 == "" && dataGrid._options.dataSource[2].Texto != "") {
						dataGrid._options.dataSource[2].Texto = "*";
					}

					if (dataGrid._options.dataSource[3].TieneMaestro && txt_hgi_Lista_Filtro_4 == "" && dataGrid._options.dataSource[3].Texto != "") {
						dataGrid._options.dataSource[3].Texto = "*";
					}

					if (dataGrid._options.dataSource[4].TieneMaestro && txt_hgi_Lista_Filtro_5 == "" && dataGrid._options.dataSource[4].Texto != "") {
						dataGrid._options.dataSource[4].Texto = "*";
					}

					if (dataGrid._options.dataSource[5].TieneMaestro && txt_hgi_Lista_Filtro_6 == "" && dataGrid._options.dataSource[5].Texto != "") {
						dataGrid._options.dataSource[5].Texto = "*";
					}

					if (dataGrid._options.dataSource[6].TieneMaestro && txt_hgi_Lista_Filtro_7 == "" && dataGrid._options.dataSource[6].Texto != "") {
						dataGrid._options.dataSource[6].Texto = "*";
					}

					var reporte = {
						Informe: txt_hgi_Informe_Documentos,
						OptIntervalo: txt_hgi_Tipo_Fecha_Informe_Documentos,
						Fecha_Desde: txt_hgi_Fecha_Desde_Informe_Documentos,
						Fecha_Hasta: txt_hgi_Fecha_Hasta_Informe_Documentos,
						AGrupoRep: dataGrid._options.dataSource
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

	$("#RBFechas").dxRadioGroup({
		items: data_fechas,
		value: data_fechas[0],
		layout: "horizontal",
		onValueChanged: function (data) {
			txt_hgi_Tipo_Fecha_Informe_Documentos = data.value;
			if (data.value == "Periodo") {
				$("#FechaDesde").dxDateBox({ visible: false });
				$("#FechaHasta").dxDateBox({ visible: false });
			}

			if (data.value == "Rango") {
				$("#FechaDesde").dxDateBox({ visible: true });
				$("#FechaHasta").dxDateBox({ visible: true });
			}

			if (data.value == "Fecha") {
				$("#FechaDesde").dxDateBox({ visible: true });
				$("#FechaHasta").dxDateBox({ visible: false });
			}

		}
	});

	$("#FechaDesde").dxDateBox({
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
		}
		, onKeyDown: function (data) {

		}

	});

	$("#FechaHasta").dxDateBox({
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
		}
		, onKeyDown: function (data) {

		}

	});


	function CargarFiltros(Lista_Campos) {
		dataGrid = $("#Informes").dxDataGrid({
			height: 310,
			dataSource: data_campos,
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
				width: 50,
				cellTemplate: function (container, options) {
					$('<div id=Muestra_"' + options.data.ID + 'style=" margin-top: 20%; "></div>').dxCheckBox({
						value: options.data.Muestra,
						onValueChanged: function (data) {
							options.data.Muestra = data.value;

						},
					}).appendTo(container);
				}
			},
			{
				dataField: "Campo",
				cellTemplate: function (container, options) {
					$('<div id="tCampo_' + options.data.ID + '"></div>').dxSelectBox({
						dataSource: new DevExpress.data.ArrayStore({
							data: Lista_Campos,
							key: "campo"
						}),
						inputAttr: {
							id: "txtCampo_" + options.data.ID,
						},
						searchEnabled: true,
						displayExpr: "campo",
						valueExpr: "campo",
						onValueChanged: function (data) {

							options.data.Campo = data.value;

							if (data.value == null) {
								LimpiarFiltro(options.data.ID);
							} else {
								cargarComboTabla(options.data.Campo, options.data.ID, Lista_Campos);
							}

						}
						, onKeyDown: function (data) {
							if (data.event.key == "Enter") {
								$("#txt_filtro_Lista_Filtro_" + options.data.ID).focus();
								$("#tCampo_" + options.data.ID).dxSelectBox("instance").close();
							}
						}
					}).appendTo(container);
				}

			},


			{
				dataField: "Texto",
				caption: "Texto",
				cellTemplate: function (container, options) {

					$('<div id="Texto_Filtro_' + options.data.ID + '"></div>').dxTextBox({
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
						Nombre: "Lista_Filtro_" + options.data.ID,
						ValidarVacio: true,
						LargoCodigo: 3,
						LargoTexto: 9,
						EsFiltro: true,
						index: 99999999,
						Nombre_Function: "TeclaEnterInformeDocumentos_" + options.data.ID + "();",
					}).then(function (Datos) {
						$(Datos).appendTo(container);
						setTimeout(function (e) {
							LimpiarFiltro(options.data.ID);
						}, 1000);

					});

				}

			},
			{
				dataField: "Sp",
				caption: "Sp de Página",
				width: 50,
				cellTemplate: function (container, options) {
					$('<div id="ChkSp_"' + options.data.ID + '></div>').dxCheckBox({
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
				width: 50,
				cellTemplate: function (container, options) {
					$('<div id="ChkRepeticion_"' + options.data.ID + '></div>').dxCheckBox({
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
				width: 60,
				cellTemplate: function (container, options) {
					$("<div id='Alto_Pagina_'" + options.data.ID + "></div>").dxNumberBox({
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
				width: 300,
				cellTemplate: function (container, options) {
					$('<div id="Borde_"' + options.data.ID + '></div>').dxSelectBox({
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
				width: 100,
				cellTemplate: function (container, options) {
					$('<div id="OrdenC_"' + options.data.ID + '></div>').dxSelectBox({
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
				width: 100,
				cellTemplate: function (container, options) {
					$('<div id="OrdenAZ_"' + options.data.ID + '></div>').dxSelectBox({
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

			//onFocusedRowChanged: function (e) {
			//	const taskItem = getTaskDataItem(e.row);
			//	const focusedRowKey = e.component.option("focusedRowKey");
			//	seleccion = e.row.data;
			//	IdSeleccionado = e.row.data.ID;
			//	indexSeleccionado = e.rowIndex;
			//}
		}).dxDataGrid("instance");
	}













	function LimpiarFiltro(id) {

		$('#ComboTabla_Lista_Filtro_' + id).show();
		$('#Texto_Filtro_' + id).dxTextBox({ visible: false });
		dataGrid._options.dataSource[id - 1].Texto = "";
		switch (id) {
			case 1:
				Bloquear_Lista_Filtro_1();
				Set_Lista_Filtro_1("");
				$('#ComboTabla_Lista_Filtro_1').focus();
				break;
			case 2:
				Bloquear_Lista_Filtro_2();
				Set_Lista_Filtro_2("");
				$('#ComboTabla_Lista_Filtro_2').focus();
				break;
			case 3:
				Bloquear_Lista_Filtro_3();
				Set_Lista_Filtro_3("");
				$('#ComboTabla_Lista_Filtro_3').focus();
				break;
			case 4:
				Bloquear_Lista_Filtro_4();
				Set_Lista_Filtro_4("");
				$('#ComboTabla_Lista_Filtro_4').focus();
				break;
			case 5:
				Bloquear_Lista_Filtro_5();
				Set_Lista_Filtro_5("");
				$('#ComboTabla_Lista_Filtro_5').focus();
				break;
			case 6:
				Bloquear_Lista_Filtro_6();
				Set_Lista_Filtro_6("");
				$('#ComboTabla_Lista_Filtro_6').focus();
				break;
			case 7:
				Bloquear_Lista_Filtro_7();
				Set_Lista_Filtro_7("");
				$('#ComboTabla_Lista_Filtro_7').focus();
				break;
		}

	}








	function cargarComboTabla(campo, id, lista_campos) {

		lista_campos.forEach(function (d) {
			var datos_servicio;
			if (campo == d.campo) {
				dataGrid._options.dataSource[id - 1].Texto = "*";
				if (d.ruta_servicio != "") {
					dataGrid._options.dataSource[id - 1].TieneMaestro = true;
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
									Actualiza_Maestro_Lista_Filtro_1(datos_servicio);
									Desbloquear_Lista_Filtro_1();
									Set_Lista_Filtro_1("");
									$('#ComboTabla_Lista_Filtro_1').focus();
									break;
								case 2:
									Actualiza_Maestro_Lista_Filtro_2(datos_servicio);
									Desbloquear_Lista_Filtro_2();
									Set_Lista_Filtro_2("");
									$('#ComboTabla_Lista_Filtro_2').focus();
									break;
								case 3:
									Actualiza_Maestro_Lista_Filtro_3(datos_servicio);
									Desbloquear_Lista_Filtro_3();
									Set_Lista_Filtro_3("");
									$('#ComboTabla_Lista_Filtro_3').focus();
									break;
								case 4:
									Actualiza_Maestro_Lista_Filtro_4(datos_servicio);
									Desbloquear_Lista_Filtro_4();
									Set_Lista_Filtro_4("");
									$('#ComboTabla_Lista_Filtro_4').focus();
									break;
								case 5:
									Actualiza_Maestro_Lista_Filtro_5(datos_servicio);
									Desbloquear_Lista_Filtro_5();
									Set_Lista_Filtro_5("");
									$('#ComboTabla_Lista_Filtro_5').focus();
									break;
								case 6:
									Actualiza_Maestro_Lista_Filtro_6(datos_servicio);
									Desbloquear_Lista_Filtro_6();
									Set_Lista_Filtro_6("");
									$('#ComboTabla_Lista_Filtro_6').focus();
									break;
								case 7:
									Actualiza_Maestro_Lista_Filtro_7(datos_servicio);
									Desbloquear_Lista_Filtro_7();
									Set_Lista_Filtro_7("");
									$('#ComboTabla_Lista_Filtro_7').focus();
									break;
							}
						}
					});

					$('#ComboTabla_Lista_Filtro_' + id).show();
					$('#Texto_Filtro_' + id).dxTextBox({ visible: false });
				} else {
					dataGrid._options.dataSource[id - 1].TieneMaestro = false;
					$('#ComboTabla_Lista_Filtro_' + id).hide();
					$('#Texto_Filtro_' + id).dxTextBox({ visible: true });
				}
			}
		});

	}







	$scope.TeclaEnterInformeDocumentos_1Ctrl = function (valor) {
		dataGrid._options.dataSource[0].Texto = valor;
		setTimeout(function (e) {
			$('#txtCampo_2').focus();
		}, 1000);
	}

	$scope.TeclaEnterInformeDocumentos_2Ctrl = function (valor) {
		dataGrid._options.dataSource[1].Texto = valor;
		setTimeout(function (e) {
			$('#txtCampo_3').focus();
		}, 1000);
	}

	$scope.TeclaEnterInformeDocumentos_3Ctrl = function (valor) {
		dataGrid._options.dataSource[2].Texto = valor;
		setTimeout(function (e) {
			$('#txtCampo_4').focus();
		}, 1000);
	}

	$scope.TeclaEnterInformeDocumentos_4Ctrl = function (valor) {
		dataGrid._options.dataSource[3].Texto = valor;
		setTimeout(function (e) {
			$('#txtCampo_5').focus();
		}, 1000);
	}

	$scope.TeclaEnterInformeDocumentos_5Ctrl = function (valor) {
		dataGrid._options.dataSource[4].Texto = valor;
		setTimeout(function (e) {
			$('#txtCampo_6').focus();
		}, 1000);
	}

	$scope.TeclaEnterInformeDocumentos_6Ctrl = function (valor) {
		dataGrid._options.dataSource[5].Texto = valor;
		setTimeout(function (e) {
			$('#txtCampo_7').focus();
		}, 1000);
	}

	$scope.TeclaEnterInformeDocumentos_7Ctrl = function (valor) {
		dataGrid._options.dataSource[6].Texto = valor;
	}

	function asignarValorComboTabla(ID, Valor) {

		switch (ID) {
			case 1:
				Set_Lista_Filtro_1(Valor);
				break;
			case 2:
				Set_Lista_Filtro_2(Valor);
				break;
			case 3:
				Set_Lista_Filtro_3(Valor);
				break;
			case 4:
				Set_Lista_Filtro_4(Valor);
				break;
			case 5:
				Set_Lista_Filtro_5(Valor);
				break;
			case 6:
				Set_Lista_Filtro_6(Valor);
				break;
			case 7:
				Set_Lista_Filtro_7(Valor);
				break;
		}
	}

});




Lista_Campo_Orden = [
{
	Campo: "Codigo",
	ID: "Codigo",
}, {
	Campo: "Descripcion",
	ID: "Descripcion",
}]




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
	OrdenAsc: false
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
	OrdenAsc: false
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
	OrdenAsc: false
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
	OrdenAsc: false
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
	OrdenAsc: false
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
	OrdenAsc: false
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
	OrdenAsc: false
}
];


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


var data_informes = [
    { ID: 1, Descripcion: "Documentos" },
    //{ ID: 2, Descripcion: "DocumentosT" },
    //{ ID: 3, Descripcion: "Detalle" },
    //{ ID: 4, Descripcion: "DetalleT" }
];



var Lista_Orden_AZ = [
    { ID: false, Descripcion: "A-Z" },
    { ID: true, Descripcion: "Z-A" }
];


function TeclaEnterInformeDocumentos_1() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_1Ctrl(txt_hgi_Lista_Filtro_1);
}

function TeclaEnterInformeDocumentos_2() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_2Ctrl(txt_hgi_Lista_Filtro_2);
}
function TeclaEnterInformeDocumentos_3() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_3Ctrl(txt_hgi_Lista_Filtro_3);
}
function TeclaEnterInformeDocumentos_4() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_4Ctrl(txt_hgi_Lista_Filtro_4);
}
function TeclaEnterInformeDocumentos_5() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_5Ctrl(txt_hgi_Lista_Filtro_5);
}
function TeclaEnterInformeDocumentos_6() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_6Ctrl(txt_hgi_Lista_Filtro_6);
}
function TeclaEnterInformeDocumentos_7() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_7Ctrl(txt_hgi_Lista_Filtro_7);
}

function TeclaEnter_1Ctrl(valor) {
	console.log(valor);
	dataGrid._options.dataSource[0].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_2').focus();
	}, 1000);
}
function TeclaEnter_2Ctrl(valor) {
	dataGrid._options.dataSource[1].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_3').focus();
	}, 1000);
}
function TeclaEnter_3Ctrl(valor) {
	dataGrid._options.dataSource[2].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_4').focus();
	}, 1000);
}
function TeclaEnter_4Ctrl(valor) {
	dataGrid._options.dataSource[3].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_5').focus();
	}, 1000);
}
function TeclaEnter_5Ctrl(valor) {
	dataGrid._options.dataSource[4].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_6').focus();
	}, 1000);
}
function TeclaEnter_6Ctrl(valor) {
	dataGrid._options.dataSource[5].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_7').focus();
	}, 1000);
}
function TeclaEnter_7Ctrl(valor) {
	dataGrid._options.dataSource[6].Texto = valor;
}