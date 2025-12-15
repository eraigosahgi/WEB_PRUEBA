Option Explicit On
'Option Strict On


Imports DevExpress.Data.PivotGrid
Imports DevExpress.XtraCharts
Imports DevExpress.Utils
Imports DevExpress.XtraPivotGrid
Imports DevExpress.XtraPrinting
Imports System.Drawing.Imaging

Public Class FrmGrafico
	Event CustomGroupInterval As PivotCustomGroupIntervalEventHandler
	Dim CMD As New Cl_EjecutarSQL
	Dim PvValor As New DevExpress.XtraPivotGrid.PivotGridField
	Dim PvPpto As New DevExpress.XtraPivotGrid.PivotGridField
	Dim PvCosto As New DevExpress.XtraPivotGrid.PivotGridField

	Dim PvCantidad As New DevExpress.XtraPivotGrid.PivotGridField
	Dim PvCantidadP As New DevExpress.XtraPivotGrid.PivotGridField

	'Dim PvVariacion As New DevExpress.XtraPivotGrid.PivotGridField

	Dim Filtros As Integer
	Dim SwFiltro As Boolean
	Dim Origen As Integer
	Dim IdGrafico As Integer
	Dim BolRecargaConsulta As Boolean = True


	'Dim XyDiagram1 As DevExpress.XtraCharts.XYDiagram = New DevExpress.XtraCharts.XYDiagram
	'Dim XyDiagram1 As DevExpress.XtraCharts.XYDiagram
	'Dim dvTutorial As DataView = Nothing
	Public Structure Filtro
		Dim StrCampo As String
		Dim IntAncho As Integer
		Dim BolFiltro As Boolean
		Dim StrRelacion1 As String
		Dim StrRelacion2 As String
		Dim PVarea As PivotArea
		Dim IntTipo As Byte
		Dim PVintervalo As PivotGroupInterval


	End Structure
	Dim FilAno As Filtro
	Dim FilSemestre As Filtro
	Dim FilCuatrimestre As Filtro
	Dim FilTrimestre As Filtro
	Dim FilBimestre As Filtro

	Dim FilMes As Filtro
	Dim FilSemana As Filtro
	Dim FilDia As Filtro

	Dim FilCiudad As Filtro
	Dim FilBarrio As Filtro
	Dim FilSector As Filtro
	Dim FilCiudadDep As Filtro
	Dim FilCiudadDepDet As Filtro

	Dim FilTercero As Filtro
	Dim FilTerceroAux As Filtro
	Dim FilTerParametro1 As Filtro
	Dim FilTerParametro2 As Filtro

	Dim FilTipoTercero As Filtro
	Dim FilTransaccion As Filtro
	Dim FilFormaPago As Filtro
	Dim FilZona As Filtro
	Dim FilZonaDep As Filtro
	Dim FilZonaDepDet As Filtro
	Dim FilVendedor As Filtro
	Dim FilSupervisor As Filtro
	Dim FilVendedorDet As Filtro
	Dim FilDependencia As Filtro
	Dim FilDependenciaDet As Filtro
	Dim FilBodega As Filtro
	Dim FilClase As Filtro
	Dim FilClaseProducto As Filtro
	Dim FilSucursal As Filtro
	Dim FilSucursalDet As Filtro
	Dim FilCCosto As Filtro
	Dim FilCCostoDet As Filtro
	Dim FilSubCCosto As Filtro
	Dim FilSubCCostoDet As Filtro
	Dim FilReferencia As Filtro
	Dim FilProducto As Filtro
	Dim FilProductoC As Filtro
	Dim FilProductoPpal As Filtro
	Dim FilFechaVenceDoc As Filtro
	Dim FilFechaDoc As Filtro
	Dim FilLinea As Filtro
	Dim FilGrupo As Filtro
	Dim FilTipo As Filtro
	Dim FilIdLinea As Filtro

	Dim FilProdParametro1 As Filtro
	Dim FilProdParametro2 As Filtro
	Dim FilProdParametro3 As Filtro
	Dim FilProdParametro4 As Filtro
	Dim FilProdParametro5 As Filtro
	Dim FilProdParametro6 As Filtro
	Dim FilCodProdParametro1 As Filtro
	Dim FilCodProdParametro2 As Filtro
	Dim FilCodProdParametro3 As Filtro
	Dim FilCodProdParametro4 As Filtro
	Dim FilCodProdParametro5 As Filtro
	Dim FilCodProdParametro6 As Filtro

	Dim FilProdDato3 As Filtro

	Dim FilLote As Filtro
	Dim FilLoteFecha As Filtro
	Dim FilUbicLote As Filtro
	Dim FilLoteVence As Filtro
	Dim FilTalla As Filtro
	Dim FilColor As Filtro

	Dim FilNivel As Filtro
	Dim FilDescripcion As Filtro

	Dim FilCuenta As Filtro


	Dim FilEmpleado As Filtro
	Dim FilEvaluacion As Filtro

	Dim FilAnimal1 As Filtro
	Dim FilArea As Filtro
	Dim FilIndicador As Filtro



	Dim FilVar As Filtro
	Dim FilValor As Filtro
	Dim FilPpto As Filtro
	Dim FilCantidad1 As Filtro
	Dim FilCantidadP As Filtro
	Dim FilSaldoInv As Filtro

	Dim FilPrecio1 As Filtro

	Dim FilDif As Filtro
	Dim FilDifC As Filtro
	Dim FilCump As Filtro
	Dim FilCumpCant As Filtro
	Dim FilInmueble As Filtro
	Dim FilInmuebleC As Filtro

	Dim FilPago As Filtro
	Dim FilDocPago As Filtro
	Dim FilFechaDocPago As Filtro

	Dim FilEstado As Filtro
	Dim FilProveedor As Filtro
	Dim FilSKU As Filtro
	Dim FilTarifaIva As Filtro
	Dim FilUbicacionInv As Filtro
	Dim FilSalida As Filtro
	Dim FilSaldoFinal As Filtro
	Dim FilDias As Filtro
	Dim FilPromedio As Filtro
	Dim FilRequerimiento As Filtro
	Dim FilComprar As Filtro
	Dim FilMinimo As Filtro

	Dim IVar As Integer
	Dim FormatoPor0 As String = "{VP:p0}"
	Dim FormatoNum0 As String = "{V:n0}"
	Dim FormatoTextP As String


	'Se captura el numero de decimales configurado para informes
	Dim DecimalesCantidad As String = If(Cl_VariablesGlobales.FormatoICantidad.Substring(1) = "", "0", Cl_VariablesGlobales.FormatoICantidad.Substring(1))
	Dim DecimalesValor As String = If(Cl_VariablesGlobales.FormatoIValor.Substring(1) = "", "0", Cl_VariablesGlobales.FormatoIValor.Substring(1))
	'Dim FormatoEjeY1 As NumericFormat
	Dim Elementos As Integer = 0
	Enum HgiTGrafico
		Barras = 1
		Lineas = 2
		Circular = 3
		Areas = 4
	End Enum



	Public Structure HgiTipoGrafico
		Dim Tipo1 As HgiTGrafico
		Dim D3D As Boolean
	End Structure
	Dim TipoGrafico As HgiTipoGrafico









	Public Sub New(ByVal POrigen As Integer)
		InitializeComponent()

		HgiGrafico.DataSource = HgiPivote1
		HgiGrafico.SeriesDataMember = "Series"
		HgiGrafico.SeriesTemplate.ArgumentDataMember = "Arguments"
		HgiGrafico.SeriesTemplate.ValueDataMembers.AddRange(New String() {"Values"})
		Origen = POrigen
		BarraTipoGrafico1.Visible = ChkBarra.Checked




	End Sub
	Private Sub FrmGraficos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		DatFechaI.DateTime = Cl_VariablesGlobales.FechaInicial
		DatFechaF.DateTime = Cl_VariablesGlobales.FechaFinal
		DatFechaI.DateTime = Cl_VariablesGlobales.AgnoActual & "-01-01"
		DatFechaF.DateTime = Cl_VariablesGlobales.AgnoActual & "-12-31"
		CambiarTipoGrafico()



		BarraTipoGrafico1.SelectedLink = NavGrupoBarras.ItemLinks(0)
		HgiPivotMes.GroupInterval = PivotGroupInterval.DateMonth
		HgiPivotMes.Caption = "Mes"

		With CboConsulta


			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 1
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("GraficoAdm")
				Case 2
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("GraficoCon")
				Case 3
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("GraficoNom")
				Case 4
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("GraficoPos")
				Case 6
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("GraficoGan")
				Case Else
					Me.Close()
			End Select
			.Inicializa1()
			VisibleConsultas(False)
			.EditValue = 10
			'CargarInforme()
		End With

		'With CboModelo3D


		'    .Properties.DisplayMember = "Descripcion"
		'    .Properties.ValueMember = "Codigo"
		'    .Properties.DataSource = Cl_Funciones.GetDatosFijos("Modelo3D")

		'    .Inicializa()
		'    .Properties.Columns(0).Visible = False
		'    .Properties.Columns(2).Visible = False

		'    .EditValue = "0"
		'End With





	End Sub
	'Mostrar labels

	'Solo mostrar lo seleccionado
	Private Sub ceSelectionOnly_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiCheckGraficarSeleccion.CheckedChanged
		CambiaOpcionesGrafico()

	End Sub
	Private Sub CambiarTipoGrafico()

		Try




			If IdGrafico < 100 Then

				HgiGrafico.SeriesTemplate.ChangeView(CType(IdGrafico, ViewType))
				'HgiChartControl1.SeriesTemplate.ChangeView(ViewType.SwiftPlot)





				If TypeOf HgiGrafico.Diagram Is XYDiagram3D Then
					Dim diagram As XYDiagram3D = CType(HgiGrafico.Diagram, XYDiagram3D)
					diagram.RuntimeRotation = True
					diagram.RuntimeZooming = True
					diagram.RuntimeScrolling = True
					diagram.ZoomPercent = 180






					diagram.AxisX.Label.EnableAntialiasing = DefaultBoolean.True
					diagram.AxisX.Label.Staggered = False
					diagram.AxisX.Label.Angle = 0
					diagram.AxisY.Label.TextPattern = FormatoTextP



					'diagram.AxisY.Title.Text = "Valor"
					'diagram.AxisY.Title.Visible = True
					diagram.AxisY.LogarithmicBase = 1000
				End If
				If TypeOf HgiGrafico.Diagram Is Diagram3D Then
					Dim Ddiagram As Diagram3D = CType(HgiGrafico.Diagram, Diagram3D)
					Ddiagram.RuntimeRotation = True
					Ddiagram.RuntimeZooming = True
					Ddiagram.RuntimeScrolling = True
					Ddiagram.ZoomPercent = 100







					'3Ddiagram.AxisY.Title.Text = "Valor"
					'3Ddiagram.AxisY.Title.Visible = True
					'Ddiagram.AxisY.LogarithmicBase = 1000








				End If


				If TypeOf HgiGrafico.Diagram Is XYDiagram Then
					Try


						Dim DiagramXYa As XYDiagram = CType(HgiGrafico.Diagram, XYDiagram)


						Dim Pane1 As New XYDiagramPane
						With DiagramXYa



							Pane1.Name = "Pane 1"

							.Panes.Clear()

							'.Panes.Add(Pane1)
							'HgiChartControl1.Series(1).ChangeView(ViewType.Line)
							'Dim View1 As XYDiagramSeriesViewBase = TryCast(HgiChartControl1.Series(1).View, XYDiagramSeriesViewBase)
							'



							' With View1
							'.RangeControlOptions.ViewType = RangeControlViewType.Area



							'Dim Secejey As New DevExpress.XtraCharts.SecondaryAxisY
							'Secejey.Name = "SECAJ1"
							'Secejey.Alignment = AxisAlignment.Far


							' Secejey.SetVisibilityInPane(True, Pane1)

							'DiagramXYa.SecondaryAxesY.Clear()
							'DiagramXYa.SecondaryAxesY.Add(Secejey)

							'.AxisY = Secejey


							''.Pane = Pane1

							'.AxisY.Title.Text = "Cantidad"
							'.AxisY.Title.Visible = True
							'.AxisY.LogarithmicBase = 10







							'End With




							.AxisX.Label.EnableAntialiasing = DefaultBoolean.True
							.AxisX.Label.Staggered = False
							.AxisX.Label.Angle = 0
							'.AxisX.GridLines.Visible = True



							.AxisY.Label.TextPattern = FormatoTextP

							.AxisY.Title.Text = "Valor"
							.AxisY.Title.Visibility = True
							.AxisY.Logarithmic = False
							'.AxisY.LogarithmicBase = 1000
							.AxisY.GridLines.Visible = True
							'.AxisY.GridLines.MinorVisible = True
							'.AxisY.Interlaced = True
							'.AxisY.GridSpacingAuto = True
							'.AxisY.MinorCount = 2








						End With















						''diagramXY.AxisY.ScaleBreaks.Add(New ScaleBreak("Scale Break 1", 1, 30000000))
						''diagramXY.AxisY.ScaleBreaks.Add(New ScaleBreak("Scale Break 2", 30000000, 50000000))

						' '' Define the scale breaks' options.
						''diagramXY.AxisY.ScaleBreakOptions.Style = ScaleBreakStyle.Ragged
						''diagramXY.AxisY.ScaleBreakOptions.SizeInPixels = 20
						''diagramXY.AxisY.ScaleBreakOptions.Color = Color.Turquoise




						'diagramXY.EnableAxisXZooming = True
						'diagramXY.EnableAxisYZooming = True
					Catch ex As Exception

					End Try
				End If


				If TypeOf HgiGrafico.Diagram Is SwiftPlotDiagram Then
					Try


						'Dim DiagramXYa As XYDiagram = CType(HgiChartControl1.Diagram, XYDiagram)
						Dim DiagramXYa As SwiftPlotDiagram = CType(HgiGrafico.Diagram, SwiftPlotDiagram)

						With DiagramXYa




							.AxisX.Label.EnableAntialiasing = DefaultBoolean.True
							.AxisX.Label.Staggered = False
							.AxisX.Label.Angle = 0
							'.AxisX.GridLines.Visible = True



							.AxisY.Label.TextPattern = FormatoTextP

							.AxisY.Title.Text = "Valor"
							.AxisY.Title.Visibility = True
							.AxisY.Logarithmic = False
							'.AxisY.LogarithmicBase = 1000
							.AxisY.GridLines.Visible = True
							'.AxisY.GridLines.MinorVisible = True
							'.AxisY.Interlaced = True
							'.AxisY.GridSpacingAuto = True
							'.AxisY.MinorCount = 2








						End With















						''diagramXY.AxisY.ScaleBreaks.Add(New ScaleBreak("Scale Break 1", 1, 30000000))
						''diagramXY.AxisY.ScaleBreaks.Add(New ScaleBreak("Scale Break 2", 30000000, 50000000))

						' '' Define the scale breaks' options.
						''diagramXY.AxisY.ScaleBreakOptions.Style = ScaleBreakStyle.Ragged
						''diagramXY.AxisY.ScaleBreakOptions.SizeInPixels = 20
						''diagramXY.AxisY.ScaleBreakOptions.Color = Color.Turquoise




						'diagramXY.EnableAxisXZooming = True
						'diagramXY.EnableAxisYZooming = True
					Catch ex As Exception

					End Try
				End If

				If TypeOf HgiGrafico.Diagram Is SimpleDiagram3D Then
					Dim diagram3Dsimple As SimpleDiagram3D = CType(HgiGrafico.Diagram, SimpleDiagram3D)
					diagram3Dsimple.RotationType = RotationType.UseMouseAdvanced
				End If
				If TypeOf HgiGrafico.Diagram Is SimpleDiagram Then
					Dim diagramsimple As SimpleDiagram = CType(HgiGrafico.Diagram, SimpleDiagram)
					'diagramsimple.RotationType = RotationType.UseMouseAdvanced
				End If
				CboPosicionEtiqueta.Enabled = False
				CboModoExpansion.Enabled = False
				ChkEtiquetas1.Enabled = False
				ChkValorComoPorcentaje1.Enabled = False

				ChkMarcador.Enabled = False
				txtDistancia1.Enabled = False
				CboPosicionEtiqueta.Properties.Items.Clear()
				CboModoExpansion.Properties.Items.Clear()
				Select Case TipoGrafico.Tipo1
					Case HgiTGrafico.Barras
						ChkEtiquetas1.Enabled = True
						CboPosicionEtiqueta.Enabled = True
						LblPosicionEtiqueta.Text = "Posicion"
						CboPosicionEtiqueta.Properties.Items.AddRange(New String() {"Superior", "Centro", "Arriba", "Abajo"})
						CboPosicionEtiqueta.SelectedIndex = 1

						Select Case TipoGrafico.D3D
							Case True
								CboModoExpansion.Enabled = True
								LblModoExpansion.Text = "Modelo 3D"

								CboModoExpansion.Properties.Items.AddRange(New String() {"Caja", "Cilindro", "Cono", "Piramide"})
								CboModoExpansion.SelectedIndex = 0
							Case False


						End Select

					Case HgiTGrafico.Lineas, HgiTGrafico.Areas
						ChkEtiquetas1.Enabled = True
						ChkMarcador.Enabled = True
						Select Case TipoGrafico.D3D
							Case False
								CboPosicionEtiqueta.Enabled = True
								LblPosicionEtiqueta.Text = "Marcador"
								'CboPosicionEtiqueta.Properties.Items.AddRange(New String() {"Cuadrado", "Diamante", "Triangulo", "Triangulo Invertido", "Circulo", "Cruz", "X", "Estrella 3P", "Estrella 4P", "Estrella 5P", "Estrella 6P", "Estrella 10P", "Pentagono", "Hexagono"})
								CboPosicionEtiqueta.Properties.Items.AddRange(New String() {"Cuadrado", "Diamante", "Triangulo", "Triangulo Invertido", "Circulo", "Cruz", "X", "Estrella 3P", "Estrella 4P", "Estrella 5P"})
								CboPosicionEtiqueta.SelectedIndex = 1


								'CboPosicionEtiqueta.Properties.Items.AddRange(New String() {"Superior", "Centro", "Arriba", "Abajo"})

						End Select



					Case HgiTGrafico.Circular
						ChkEtiquetas1.Enabled = True
						ChkValorComoPorcentaje1.Enabled = True
						CboPosicionEtiqueta.Enabled = True
						LblPosicionEtiqueta.Text = "Posicion"
						CboPosicionEtiqueta.Properties.Items.AddRange(New String() {"Dentro", "Fuera", "Dos Columnas", "Radial", "Tangente"})
						CboPosicionEtiqueta.SelectedIndex = 1


						CboModoExpansion.Enabled = True
						txtDistancia1.Enabled = True
						LblModoExpansion.Text = "Modo Exp"
						InitExplodeModeComboBox()
						CboModoExpansion.SelectedIndex = 1


				End Select
				'CboPosicionEtiqueta.SelectedIndex = 0
				LblPosicionEtiqueta.Enabled = CboPosicionEtiqueta.Enabled
				LblModoExpansion.Enabled = CboModoExpansion.Enabled
				CambiaOpcionesGrafico()

			Else
				Select Case IdGrafico
					'Grafico

					Case 100
						ExportGrafico("Archivos PDF", "Archivos PDF (*.pdf)|*.pdf", "PDF", 2)
					Case 101
						ExportGrafico("Archivos HTML", "Archivos HTML(*.htm; *.html)|*.htm; *.html", "HTML", 2)
					Case 102
						ExportGrafico("Archivos Excel", "Archivos Excel(*.xls)|*.xls", "XLS", 2)
					Case 103
						Dim CODEINFO As ImageCodecInfo = Nothing
						Dim imagformato As ImageFormat = ImageFormat.Jpeg
						Dim infos As ImageCodecInfo() = ImageCodecInfo.GetImageEncoders()
						For Each item As ImageCodecInfo In infos
							If item.FormatID.Equals(imagformato.Guid) Then
								CODEINFO = item
								Exit For
							End If
						Next item
						ExportarGraficoAImagen(CODEINFO, ImageFormat.Jpeg)
					Case 104
						'HgiChartControl1.OptionsPrint.SizeMode = DevExpress.XtraCharts.Printing.PrintSizeMode.Stretch

						'HgiChartControl1.ShowPrintPreview()

						Dim Pcl As New PrintableComponentLink(New PrintingSystem)


						Pcl.Component = HgiGrafico
						HgiGrafico.OptionsPrint.SizeMode = DevExpress.XtraCharts.Printing.PrintSizeMode.Stretch
						Pcl.Landscape = True
						Pcl.ShowPreviewDialog()



						'DATOS
					Case 110
						ExportGrafico("Archivos PDF", "Archivos PDF (*.pdf)|*.pdf", "PDF", 1)
					Case 111
						ExportGrafico("Archivos HTML", "Archivos HTML(*.htm; *.html)|*.htm; *.html", "HTML", 1)
					Case 112
						ExportGrafico("Archivos Excel", "Archivos Excel(*.xlsx)|*.xlsx", "XLSX", 1)
					Case 113
						ExportGrafico("Archivos Word", "Archivos Word(*.doc)|*.doc", "RTF", 1)
					Case 114

						HgiPivote1.ShowPrintPreview()
				End Select
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)


		End Try
	End Sub
	Private Sub CambiaOpcionesGrafico()
		Try
			Dim Titulo As New DevExpress.XtraCharts.ChartTitle
			Titulo.Text = Me.TxtTitulo.Text
			HgiGrafico.Titles.Clear()
			If Len(TxtTitulo.Text) > 0 Then
				HgiGrafico.Titles.Add(Titulo)
			End If
			HgiPivote1.OptionsSelection.CellSelection = True
			HgiPivote1.OptionsSelection.EnableAppearanceFocusedCell = True
			HgiPivote1.OptionsSelection.MultiSelect = True

			HgiPivote1.OptionsView.ShowColumnGrandTotals = ChkTotalColumna.Checked
			Try
				HgiPivote1.OptionsView.ShowColumnTotals = ChkSubTotalColumna1.Checked
			Catch ex As Exception

			End Try

			HgiPivote1.OptionsView.ShowRowGrandTotals = ChkTotalFila.Checked
			HgiPivote1.OptionsView.ShowRowTotals = ChkSubTotalFila.Checked





			HgiPivote1.OptionsChartDataSource.ProvideColumnGrandTotals = ChkTotalColumna.Checked

			HgiPivote1.OptionsChartDataSource.ProvideRowGrandTotals = ChkTotalFila.Checked





			HgiGrafico.SeriesTemplate.LabelsVisibility = Cl_Funciones.DefaultBoolean(ChkEtiquetas1.Checked)
			Try
				HgiGrafico.SeriesTemplate.Label.LineVisibility = False
			Catch ex As Exception

			End Try


			HgiGrafico.Legend.Visibility = ChkLeyenda.Checked








			HgiPivote1.OptionsChartDataSource.SelectionOnly = HgiCheckGraficarSeleccion.Checked
			HgiPivote1.OptionsChartDataSource.MaxAllowedPointCountInSeries = Elementos

			'HgiPanelSplit.PanelVisibility = CboMostrarPanel.SelectedIndex
			'If ChkDatos1.Checked And ChkGrafico.Checked Then
			'HgiPanelSplit.PanelVisibility = SplitPanelVisibility.Both
			'End If
			'HgiPanelSplit.PanelVisibility = Me.RgPanel.SelectedIndex
			HgiPanelSplit.PanelVisibility = Me.RgPanel1.EditValue




			Dim i As Integer = 0
			For i = 0 To HgiGrafico.Series.Count - 1
				Try
					'HgiGrafico.Series(i).Label.PointOptions.ValueNumericOptions.Format = FormatoLabel

					If ChkValorComoPorcentaje1.Checked Then
						HgiGrafico.Series(i).LegendTextPattern = FormatoPor0
					Else
						HgiGrafico.Series(i).LegendTextPattern = FormatoTextP
					End If

				Catch ex As Exception

				End Try











			Next i
			HgiPivote1.OptionsChartDataSource.ProvideDataByColumns = ChkSerieXColumna.Checked



			Select Case TipoGrafico.Tipo1

				Case HgiTGrafico.Barras

					Select Case TipoGrafico.D3D
						Case True
							For i = 0 To HgiGrafico.Series.Count - 1
								Dim label As BarSeriesLabel = TryCast(HgiGrafico.Series(i).Label, Bar3DSeriesLabel)
								Dim MyView As Bar3DSeriesView = CType(HgiGrafico.Series(i).View, Bar3DSeriesView)

								If Not label Is Nothing Then
									'label.Position = CType(CboPosicionEtiqueta1.SelectedIndex, BarSeriesLabelPosition)
									label.Position = CType(CboPosicionEtiqueta.SelectedIndex, Integer)

								End If

								MyView.Model = Me.CboModoExpansion.SelectedIndex
								MyView.ShowFacet = False
							Next i
						Case False
							For i = 0 To HgiGrafico.Series.Count - 1
								Dim label As BarSeriesLabel = TryCast(HgiGrafico.Series(i).Label, BarSeriesLabel)
								If Not label Is Nothing Then
									label.Position = CType(CboPosicionEtiqueta.SelectedIndex, Integer)
								End If
							Next i




					End Select

				Case HgiTGrafico.Lineas, HgiTGrafico.Areas
					Select Case TipoGrafico.D3D
						Case True
							For i = 0 To HgiGrafico.Series.Count - 1


								Try
									Dim MyView As Line3DSeriesView = CType(HgiGrafico.Series(i).View, Line3DSeriesView)
									'MyView.MarkerLineVisible = Cl_Funciones.DefaultBoolean(ChkMarcador.EditValue)
									'MyView.MarkerLineStyle = CType(CboPosicionEtiqueta.SelectedIndex, DevExpress.XtraCharts.MarkerKind)
								Catch ex As Exception

								End Try
							Next i
						Case Else
							For i = 0 To HgiGrafico.Series.Count - 1


								Try
									Dim MyView As LineSeriesView = CType(HgiGrafico.Series(i).View, LineSeriesView)
									MyView.MarkerVisibility = Cl_Funciones.DefaultBoolean(ChkMarcador.EditValue)
									'MyView.LineMarkerOptions.Kind = CType(CboPosicionEtiqueta1.SelectedIndex, Integer)
									MyView.LineMarkerOptions.Kind = CType(CboPosicionEtiqueta.SelectedIndex, DevExpress.XtraCharts.MarkerKind)
								Catch ex As Exception

								End Try
							Next i

					End Select




				Case HgiTGrafico.Circular


					For i = 0 To HgiGrafico.Series.Count - 1


						Dim label As PieSeriesLabel = TryCast(HgiGrafico.Series(i).Label, PieSeriesLabel)
						If Not label Is Nothing Then
							'label.Position = CType(CboPosicionEtiqueta.SelectedIndex, PieSeriesLabelPosition)
							label.Position = CType(CboPosicionEtiqueta.SelectedIndex, Integer)

						End If

						Select Case TipoGrafico.D3D
							Case False




								Dim View0 As PieSeriesView = TryCast(HgiGrafico.Series(i).View, PieSeriesView)
								If Not View0 Is Nothing Then
									View0.ExplodedDistancePercentage = Convert.ToDouble(Me.txtDistancia1.EditValue)
								End If

								If Not View0 Is Nothing Then
									Dim mode As String = CStr(CboModoExpansion.SelectedItem)
									PieExplodingHelper.ApplyMode(View0, mode)
								End If

							Case True
								Dim View1 As Pie3DSeriesView = TryCast(HgiGrafico.Series(i).View, Pie3DSeriesView)
								If Not View1 Is Nothing Then
									View1.ExplodedDistancePercentage = Convert.ToDouble(Me.txtDistancia1.EditValue)
								End If
								If Not View1 Is Nothing Then
									Dim mode As String = CStr(CboModoExpansion.SelectedItem)
									PieExplodingHelper.ApplyMode(View1, mode)
								End If


						End Select
					Next i

			End Select
			Dim campo As DevExpress.XtraPivotGrid.PivotGridField


			'MostrarVariacion(HgiPivote.Fields.Item(IVar1))
			Dim j As Integer
			For j = 0 To HgiPivote1.Fields.Count - 1
				If HgiPivote1.Fields(j).Area = PivotArea.ColumnArea Then
					HgiPivote1.Fields(j).RunningTotal = CBool(ChkAcumulaCol.EditValue)
				End If
				If ChkTopN.Checked Then
					If HgiPivote1.Fields(j).Area = PivotArea.RowArea Then
						campo = GetCampoArea()
						HgiPivote1.Fields(j).SortBySummaryInfo.Field = campo
						'HgiPivote.Fields(j).SortOrder = PivotSortOrder.Descending
						HgiPivote1.Fields(j).TopValueCount = SpnTopN1.EditValue
						HgiPivote1.Fields(j).TopValueShowOthers = True
						HgiPivote1.Fields(j).TopValueType = PivotTopValueType.Absolute

					End If
				Else
					If HgiPivote1.Fields(j).Area = PivotArea.RowArea Then


						HgiPivote1.Fields(j).SortBySummaryInfo.Field = Nothing
						HgiPivote1.Fields(j).TopValueCount = Elementos
					End If

				End If
				'HgiPivote1.Fields(j).SummaryType = PivotSummaryType.Su
				HgiPivote1.Fields(j).SummaryType = CboTotales.EditValue
			Next



			'HgiPivote.Refresh()
		Catch ex As Exception

		End Try
	End Sub
	Private Sub HgiPivotGrid1_CellClick(ByVal sender As Object, ByVal e As DevExpress.XtraPivotGrid.PivotCellEventArgs) Handles HgiPivote1.CellClick
		CambiaOpcionesGrafico()
	End Sub
	Private Sub HgiPivotGrid1_CellSelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiPivote1.CellSelectionChanged
		CambiaOpcionesGrafico()
	End Sub
	''' <summary>
	''' obtiene la consulta dela evaluación de empleados
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function SqlGraficoEvaluacionDesempeno() As String
		Dim Strsql As String
		FilEmpleado.BolFiltro = True
		Strsql = " select IntAno as Año" & vbCrLf
		Strsql += ",StrPeriodo as Periodo" & vbCrLf
		Strsql += ",IntCalificacion AS Valor " & vbCrLf
		Strsql += CamposFiltros()
		Strsql += " FROM TblEmpleadoEvaluacion" & vbCrLf
		Strsql += PonerRelacion1()

		Return Strsql

	End Function
	Private Function SqlGraficoConSaldos() As String


		Dim StrSql As String
		Dim J As Integer
		StrSql = "select tblcalendarioAdm.datfechaFinal as Fecha" & vbCrLf
		StrSql += ",9 as Nivel"
		StrSql += ",TblConsaldos.StrCuenta as Cuenta "
		StrSql += ",TblPlanContable.StrDescripcion as Descripcion" & vbCrLf
		StrSql += ",CAST(sum (IntValor) AS numeric(18," & DecimalesValor & "))AS Valor " & vbCrLf
		StrSql += ",sum (IntSaldoAnt) AS Inicial" & vbCrLf
		StrSql += ",sum (IntDebito) AS Debitos" & vbCrLf
		StrSql += ",sum (IntCredito) AS Creditos" & vbCrLf
		StrSql += ",sum (IntSaldo) AS Saldo" & vbCrLf

		StrSql += CamposFiltros()
		If Cl_VariablesGlobales.ModoActual = 1 Then
			StrSql += "FROM QryConSaldosNIIF as TblConSaldos" & vbCrLf
		Else
			StrSql += "FROM QryConSaldosPCGA as TblConSaldos" & vbCrLf
		End If

		StrSql += "inner join tblcalendarioadm on  tblconsaldos.intano = tblCalendarioAdm.intano  and  tblconsaldos.intPeriodo = tblCalendarioAdm.intPeriodo " & vbCrLf
		'StrSql += " inner join tblPlanContable on  TblConsaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
		StrSql += "inner join " & Cl_VariablesGlobales.PlanContable & " as tblPlanContable on Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConsaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf


		StrSql += PonerRelacion1()
		StrSql += "WHERE" & vbCrLf
		StrSql += "TblConsaldos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += " And cast(left(tblcalendarioAdm.datfechaFinal,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		StrSql += " AND TblConsaldos.IntPeriodo <= 12" & vbCrLf
		StrSql += " group by TblConsaldos.StrCuenta, TblPlanContable.StrDescripcion, tblcalendarioadm.DatFechaFinal " & vbCrLf
		StrSql += Gruposfiltros() & vbCrLf






		For J = 1 To 4
			If J <> 3 Then
				StrSql += "Union All" & vbCrLf
				StrSql += "Select tblcalendarioAdm.datfechaFinal As Fecha" & vbCrLf
				StrSql += "," & J & " As Nivel" & vbCrLf
				StrSql += ",Left(TblConsaldos.StrCuenta," & J & ") As Cuenta " & vbCrLf
				StrSql += ",TblPlanContable.StrDescripcion As Descripcion" & vbCrLf
				StrSql += ",sum (IntValor) AS Valor " & vbCrLf
				StrSql += ",sum (IntSaldoAnt) AS Inicial" & vbCrLf
				StrSql += ",sum (IntDebito) AS Debitos" & vbCrLf
				StrSql += ",sum (IntCredito) AS Creditos" & vbCrLf
				StrSql += ",sum (IntSaldo) AS Saldo" & vbCrLf

				StrSql += CamposFiltros()
				'StrSql += "FROM QryConSaldos As TblConSaldos " & vbCrLf
				If Cl_VariablesGlobales.ModoActual = 1 Then
					StrSql += "FROM QryConSaldosNIIF As TblConSaldos" & vbCrLf
				Else
					StrSql += "FROM QryConSaldosPCGA As TblConSaldos" & vbCrLf
				End If
				StrSql += "inner join tblcalendarioadm On  tblconsaldos.intano = tblCalendarioAdm.intano  And  tblconsaldos.intPeriodo = tblCalendarioAdm.intPeriodo " & vbCrLf
				'StrSql += "inner join tblPlanContable On  Left(TblConsaldos.StrCuenta," & J & ") = TblPlanContable.StrIdCuenta" & vbCrLf
				StrSql += "inner join " & Cl_VariablesGlobales.PlanContable & " As tblPlanContable On Tblconsaldos.Intempresa = TblPlancontable.Intempresa and  Left(TblConsaldos.StrCuenta," & J & ") = TblPlanContable.StrIdCuenta" & vbCrLf
				StrSql += PonerRelacion1()
				StrSql += "WHERE" & vbCrLf
				StrSql += "TblConsaldos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += " And cast(left(tblcalendarioAdm.datfechaFinal,11) As datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
				StrSql += " AND TblConsaldos.IntPeriodo <= 12"

				StrSql += " group by Left(TblConsaldos.StrCuenta," & J & "), TblPlanContable.StrDescripcion, tblcalendarioadm.DatFechaFinal " & vbCrLf
				StrSql += Gruposfiltros() & vbCrLf
			End If
		Next

		Return StrSql







	End Function







	Private Sub icbVariationType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboVariacion.SelectedIndexChanged, CboCampoVar.SelectedIndexChanged
		MostrarVariacion(HgiPivote1.Fields.Item(IVar))
	End Sub

	Private Sub HgiComboColores_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiComboColores.SelectedIndexChanged
		Try
			HgiGrafico.PaletteName = HgiComboColores.EditValue.ToString
		Catch ex As Exception

		End Try

	End Sub
	Private Sub HgiComboApariencia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboComboApariencia.SelectedIndexChanged
		Try
			HgiGrafico.AppearanceName = CboComboApariencia.EditValue.ToString
		Catch ex As Exception

		End Try

	End Sub
	Private Sub HgiComboColorSerie_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboColorSerie.SelectedIndexChanged
		Try

			HgiGrafico.PaletteBaseColorNumber = CType(CboColorSerie.EditValue, Integer)


		Catch ex As Exception

		End Try


	End Sub


	''' <summary>
	''' Muestra variación
	''' </summary>
	''' <remarks></remarks>

	Private Sub MostrarVariacion(ByRef XPvVariacion As DevExpress.XtraPivotGrid.PivotGridField)
		Try
			With XPvVariacion
				.SummaryDisplayType = CType(CboVariacion.EditValue, DevExpress.Data.PivotGrid.PivotSummaryDisplayType)
				'.FieldName = HgiPivote1.Fields(CboCampoVar.SelectedIndex + 1).FieldName
				.FieldName = HgiPivote1.Fields(CboCampoVar.Text).FieldName
				.Name = HgiPivote1.Fields(CboCampoVar.Text).Name
				.CellFormat.FormatType = FormatType.Numeric
				.Caption = ""
				Select Case CboVariacion.EditValue
					Case 1
						.CellFormat.FormatString = "n0"
						.Caption = "#V "

					Case 2
						.CellFormat.FormatString = "P"
						.Caption = "%P "
					Case 3
						.CellFormat.FormatString = "P"
						.Caption = "%C "
					Case 4
						.CellFormat.FormatString = "P"
						.Caption = "%F "
					Case Else
				End Select
				.Caption += CboCampoVar.Text


			End With

		Catch ex As Exception

		End Try

	End Sub
	Private Sub ExportGrafico(ByVal title As String, ByVal filter As String, ByVal exportFormat As String, ByVal Objeto As Integer)
		ExportarGrafico(title, filter, exportFormat, Nothing, True, Objeto)
	End Sub
	''' <summary>
	''' Exportar grafico a
	''' </summary>
	''' <param name="title"></param>
	''' <param name="filter"></param>
	''' <param name="exportFormat"></param>
	''' <param name="format"></param>
	''' <param name="checkPrinterAvailable"></param>
	''' <remarks></remarks>
	Private Sub ExportarGrafico(ByVal title As String, ByVal filter As String, ByVal exportFormat As String, ByVal format As ImageFormat, ByVal checkPrinterAvailable As Boolean, ByVal objeto As Integer)
		Dim fileName As String = ShowSaveFileDialog(title, filter)
		'Dim Opciones As New DevExpress.XtraPrinting.XlsExportOptions
		Dim Opciones As New DevExpress.XtraPrinting.XlsxExportOptionsEx
		With Opciones
			'.ExportHyperlinks = False
			'.ExportHyperlinks = True
			.ExportMode = XlsExportMode.SingleFile
			'.WorkbookColorPaletteCompliance = WorkbookColorPaletteCompliance.AdjustColorsToDefaultPalette
			'.ShowGridLines = True
			.ExportType = DevExpress.Export.ExportType.WYSIWYG
			'.ShowGroupSummaries = DefaultBoolean.True

		End With



		If fileName <> "" Then
			Dim currentCursor As Cursor = Cursor.Current
			Cursor.Current = Cursors.WaitCursor
			HgiPivote1.OptionsPrint.PrintFilterHeaders = DefaultBoolean.False
			HgiPivote1.OptionsPrint.PrintDataHeaders = DefaultBoolean.False



			Select Case objeto
				'Datos  
				Case 1
					Select Case exportFormat
						Case "PDF"
							HgiPivote1.ExportToPdf(fileName)
						Case "HTML"
							HgiPivote1.ExportToHtml(fileName)
						Case "XLS"
							HgiPivote1.ExportToXls(fileName)


						Case "XLSX"
							HgiPivote1.ExportToXlsx(fileName, Opciones)

						Case "RTF"
							HgiPivote1.ExportToRtf(fileName)
						Case Else


					End Select

					'Grafico
				Case 2
					HgiGrafico.OptionsPrint.SizeMode = DevExpress.XtraCharts.Printing.PrintSizeMode.Stretch
					Select Case exportFormat
						Case "PDF"
							'Dim opc As DevExpress.XtraPrinting.PdfDocumentOptions
							'Dim Pcl As New PrintableComponentLink(New PrintingSystem)


							'Pcl.Component = HgiChartControl1
							'HgiChartControl1.OptionsPrint.SizeMode = DevExpress.XtraCharts.Printing.PrintSizeMode.Zoom
							'Pcl.Landscape = True
							'Pcl.ShowPreviewDialog()
							'Pcl.CreateDocument()
							'Pcl.PrintingSystem.Exportopdf(fileName)


							'HgiChartControl1.OptionsPrint.SizeMode = DevExpress.XtraCharts.Printing.PrintSizeMode.Stretch
							'HgiChartControl1.ExportToPdf(fileName)

							HgiGrafico.OptionsPrint.SizeMode = DevExpress.XtraCharts.Printing.PrintSizeMode.Stretch
							HgiGrafico.ExportToPdf(fileName)
						Case "HTML"
							HgiGrafico.ExportToHtml(fileName)
						Case "XLS"
							HgiGrafico.ExportToXls(fileName)
						Case "IMAGE"
							HgiGrafico.ExportToImage(fileName, format)
					End Select
			End Select
			Cursor.Current = currentCursor

			If Cl_FuncionesForms.MensajeInterrogacion("Desea Abrir el archivo guardado?", False) = DialogResult.Yes Then
				Cl_FuncionesArchivos.AbrirArchivo(fileName)
			End If
		End If
	End Sub
	''' <summary>
	''' Mostrar cuadro de dialogo
	''' </summary>
	''' <param name="title"></param>
	''' <param name="filter"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function ShowSaveFileDialog(ByVal title As String, ByVal filter As String) As String
		Dim dlg As SaveFileDialog = New SaveFileDialog()
		Dim name As String = "Graficos"
		Dim n As Integer = name.LastIndexOf(".") + 1
		If n > 0 Then
			name = name.Substring(n, name.Length - n)
		End If
		dlg.Title = "Exportar a " & title
		dlg.FileName = name
		dlg.Filter = filter
		If dlg.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
			Return dlg.FileName
		End If
		Return ""
	End Function
	Public Sub ExportarGraficoAImagen(ByVal imageCodecInfo As ImageCodecInfo, ByVal format As ImageFormat)
		Dim formatTitle As String = String.Format("{0} image", imageCodecInfo.FormatDescription)
		Dim fileMask As String = imageCodecInfo.FilenameExtension
		ExportarGrafico(formatTitle, String.Format("{0} ({1})|{1}", formatTitle, fileMask), "IMAGE", format, False, 2)
	End Sub

	Private Sub CargarCampos()
		CboCampos.Properties.Items.Clear()
		Select Case CboConsulta.Text
			Case "Cartera", "Cuenta por Pagar"
				With CboCampos


					.Properties.Items.Add("Valor")
					.Properties.Items.Add("Dif")

					'.Properties.Items.Add("Cantidad")
					'.Properties.Items.Add("CantidadP")
					'.Properties.Items.Add("CumpC")
					'.Properties.Items.Add("DifC")




					'.Properties.Items.Add("CCosto")
					.Properties.Items.Add("Ciudad")
					'.Properties.Items.Add("CiudadDep")
					.Properties.Items.Add("Dependencia")

					'.Properties.Items.Add("SubCCosto")
					'.Properties.Items.Add("Sucursal")

					.Properties.Items.Add("Tercero")

					.Properties.Items.Add("TipoTercero")
					.Properties.Items.Add("Transaccion")
					.Properties.Items.Add("Vendedor")
					.Properties.Items.Add("Zona")
					'.Properties.Items.Add("ZonaDep")

					.Properties.Items.Add("Año")
					.Properties.Items.Add("Trimestre")
					.Properties.Items.Add("Mes")
					.Properties.Items.Add("Semana")


					.Properties.Items.Add(Cl_VariablesGlobales.TerParametro1)
					.Properties.Items.Add(Cl_VariablesGlobales.TerParametro2)
					.Properties.Items.Add("Inmueble")
					.Properties.Items.Add("InmuebleC")
					.Properties.Sorted = True


				End With
			Case "Documentos", "Ventas", "VentasC"
				With CboCampos
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("ValorUnitario")
					.Properties.Items.Add("Cantidad")

					.Properties.Items.Add("Ppto")
					.Properties.Items.Add("PptoCant")

					.Properties.Items.Add("Dif")

					If CboConsulta.Text = "Documentos" Then
						.Properties.Items.Add("Documento")
						.Properties.Items.Add("FechaVenceDoc")
					End If

					.Properties.Items.Add("Barrio")
					.Properties.Items.Add("Bodega")
					.Properties.Items.Add("CCosto")
					.Properties.Items.Add("CCostoDet")
					.Properties.Items.Add("Ciudad")
					.Properties.Items.Add("CiudadDep")
					.Properties.Items.Add("CiudadDepDet")
					.Properties.Items.Add("Clase")
					.Properties.Items.Add("ClaseProducto")
					.Properties.Items.Add("Costo")
					.Properties.Items.Add("Dependencia")
					.Properties.Items.Add("DependenciaDet")
					.Properties.Items.Add("Grupo")
					.Properties.Items.Add("Linea")

					.Properties.Items.Add("Producto")
					.Properties.Items.Add("ProductoC")
					.Properties.Items.Add("SaldoInv")
					.Properties.Items.Add("Sector")
					.Properties.Items.Add("SubCCosto")
					.Properties.Items.Add("SubCCostoDet")
					.Properties.Items.Add("Sucursal")
					.Properties.Items.Add("SucursalDet")
					.Properties.Items.Add("Supervisor")

					.Properties.Items.Add("Tercero")
					.Properties.Items.Add("TerceroAux")

					.Properties.Items.Add("Tipo")
					.Properties.Items.Add("TipoTercero")
					.Properties.Items.Add("Transaccion")
					.Properties.Items.Add("Vendedor")
					.Properties.Items.Add("VendedorDet")
					.Properties.Items.Add("Zona")
					.Properties.Items.Add("ZonaDep")
					.Properties.Items.Add("ZonaDepDet")

					.Properties.Items.Add("Año")
					.Properties.Items.Add("Semestre")
					.Properties.Items.Add("Cuatrimestre")
					.Properties.Items.Add("Trimestre")
					.Properties.Items.Add("Bimestre")
					.Properties.Items.Add("Mes")
					.Properties.Items.Add("Semana")
					.Properties.Items.Add("Dia")

					.Properties.Items.Add(Cl_VariablesGlobales.DesTalla)
					.Properties.Items.Add(Cl_VariablesGlobales.DesLote)
					.Properties.Items.Add(Cl_VariablesGlobales.DesColor)

					.Properties.Items.Add(Cl_VariablesGlobales.TerParametro1)
					.Properties.Items.Add(Cl_VariablesGlobales.TerParametro2)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro1)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro2)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro3)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro4)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro5)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro6)

					.Properties.Items.Add("Inmueble")
					.Properties.Items.Add("InmuebleC")
					.Properties.Sorted = True


				End With

			Case "Saldos de Inventario"
				With CboCampos
					.Properties.Items.Add("ProductoC")
					.Properties.Items.Add("Producto")
					.Properties.Items.Add("Bodega")
					.Properties.Items.Add("Grupo")
					.Properties.Items.Add("Linea")
					.Properties.Items.Add("Clase")
					.Properties.Items.Add(Cl_VariablesGlobales.DesTalla)
					.Properties.Items.Add(Cl_VariablesGlobales.DesLote)
					.Properties.Items.Add(Cl_VariablesGlobales.DesColor)
					.Properties.Items.Add("Cantidad")
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("ValorUnitario")
					.Properties.Items.Add("LoteVencimiento")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro1)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro2)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro3)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro4)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro5)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro6)

					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro1 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro2 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro3 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro4 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro5 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro6 & "Cod")
					'.Properties.Items.Add("Precio1")

					.Properties.Sorted = True


				End With

			Case "Generador de Reportes"
				With CboCampos
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("Ppto")
					.Properties.Items.Add("Cump")
					.Properties.Items.Add("Dif")



					.Properties.Items.Add("CCosto")
					.Properties.Items.Add("Descripcion")
					.Properties.Items.Add("IdLinea")
					.Properties.Items.Add("Nivel")
					.Properties.Items.Add("SubCCosto")
					.Properties.Items.Add("Sucursal")


					.Properties.Items.Add("Año")
					.Properties.Items.Add("Mes")
				End With
			Case "Indicadores"
				With CboCampos
					.Properties.Items.Add("Indicador")
					.Properties.Items.Add("Area")

					.Properties.Items.Add("Valor")
					.Properties.Items.Add("Ppto")
					.Properties.Items.Add("Cump")
					.Properties.Items.Add("Dif")


					.Properties.Items.Add("Sucursal")
					.Properties.Items.Add("CCosto")
					.Properties.Items.Add("SubCCosto")
					.Properties.Items.Add("Referencia")



					.Properties.Items.Add("Año")
					.Properties.Items.Add("Mes")
					.Properties.Items.Add("Trimestre")
				End With
			Case "Saldos"
				With CboCampos

					.Properties.Items.Add("Valor")
					.Properties.Items.Add("Inicial")
					.Properties.Items.Add("Debitos")
					.Properties.Items.Add("Creditos")
					.Properties.Items.Add("Saldo")

					.Properties.Items.Add("CCosto")
					.Properties.Items.Add("Cuenta")
					.Properties.Items.Add("Descripcion")
					.Properties.Items.Add("Nivel")
					.Properties.Items.Add("SubCCosto")
					.Properties.Items.Add("Sucursal")
					.Properties.Items.Add("Tercero")

					.Properties.Items.Add("Año")
					.Properties.Items.Add("Mes")
				End With
			Case "Evaluacion Desempeño"
				With CboCampos
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("Empleado")
					.Properties.Items.Add("Evaluacion")
					.Properties.Items.Add("Año")
					.Properties.Items.Add("Periodo")
					.Properties.Items.Add("CCosto")
					.Properties.Items.Add("Sucursal")
					.Properties.Items.Add("SubCCosto")
				End With
			Case "Produccion"
				With CboCampos
					.Properties.Items.Add("Valor")

					.Properties.Items.Add("Animal")
					.Properties.Items.Add("Lactancia")
					.Properties.Items.Add("Dia")
					.Properties.Items.Add("DiaL")
					.Properties.Items.Add("Fecha")
					.Properties.Items.Add("Mes")
					.Properties.Items.Add("Semana")

				End With
			Case "Pagos"
				With CboCampos
					.Properties.Items.Add("FormaPago")
					.Properties.Items.Add("Transaccion")
					.Properties.Items.Add("Año")
					.Properties.Items.Add("Mes")
					.Properties.Sorted = True
				End With
			Case "Saldos de Cartera"
				With CboCampos
					.Properties.Items.Add("Documento")
					.Properties.Items.Add("TransaccionC")
					.Properties.Items.Add("Transaccion")
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("DocPago")
					.Properties.Items.Add("Pago")
					.Properties.Items.Add("TerceroId")
					.Properties.Items.Add("Tercero")
					.Properties.Items.Add("FechaDoc")
					.Properties.Items.Add("FechaDocPago")
					.Properties.Items.Add("TerceroAux")
					.Properties.Items.Add("Ciudad")
					.Properties.Items.Add("CCosto")
					.Properties.Items.Add("SubCCosto")
					.Properties.Items.Add("Sucursal")
					.Properties.Items.Add("Dependencia")
					.Properties.Items.Add("ValorDoc")

					.Properties.Sorted = True


				End With

			Case "Saldos vs Ord. Compra"
				With CboCampos
					.Properties.Items.Add("Bodega")
					.Properties.Items.Add("BodegaDes")
					.Properties.Items.Add("Clase")
					.Properties.Items.Add("Estado")
					.Properties.Items.Add("Grupo")
					.Properties.Items.Add("Linea")
					.Properties.Items.Add("LoteFecha")
					.Properties.Items.Add("ProductoNombre")
					.Properties.Items.Add("ProductoC")
					.Properties.Items.Add("ProductoPpalC")
					.Properties.Items.Add("ProductoPpalNombre")
					.Properties.Items.Add("Proveedor")
					.Properties.Items.Add("SKU")
					'.Properties.Items.Add("TarifaIva")
					.Properties.Items.Add("Tipo")
					.Properties.Items.Add("TransaccionC")
					.Properties.Items.Add("Transaccion")
					'.Properties.Items.Add("Ubicacion")
					.Properties.Items.Add("Ubic_Lote")
					'.Properties.Items.Add("UbicacionInv")

					.Properties.Items.Add("Salida")
					.Properties.Items.Add("SaldoFinal")
					.Properties.Items.Add("Dias")
					.Properties.Items.Add("Promedio")
					.Properties.Items.Add("Requerimiento")
					.Properties.Items.Add("Comprar")
					.Properties.Items.Add("Minimo")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato3)

					.Properties.Items.Add(Cl_VariablesGlobales.DesTalla)
					.Properties.Items.Add(Cl_VariablesGlobales.DesLote)
					.Properties.Items.Add(Cl_VariablesGlobales.DesColor)

					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro1)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro2)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro3)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro4)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro5)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro6)

					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro1 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro2 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro3 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro4 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro5 & "Cod")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdParametro6 & "Cod")

					.Properties.Sorted = True


				End With

			Case "[Vacío]", ""
			Case Else
				Cl_FuncionesForms.NoCampo()
		End Select





	End Sub
	Private Function GetCampoArea() As DevExpress.XtraPivotGrid.PivotGridField
		Dim j As Integer
		Dim campo As DevExpress.XtraPivotGrid.PivotGridField = Nothing
		For j = 0 To HgiPivote1.Fields.Count - 1
			If HgiPivote1.Fields(j).Area = PivotArea.DataArea Then
				campo = HgiPivote1.Fields(j)
				Return campo
				j = HgiPivote1.Fields.Count

			End If


		Next
		Return campo
	End Function
	Private Sub CargarInforme(ByVal PCargaDatos As Boolean)

		Select Case CboConsulta.Text
			Case "Cartera", "Cuenta por Pagar"
				DatosGrafico(False)
			Case "Documentos", "Pagos"
				DatosGrafico(False)
			Case "Produccion"
				DatosGrafico(False)
			Case "Ventas"
				DatosGrafico(True)
			Case "Saldos de Inventario"
				DatosGrafico(False)
			Case "Saldos de Cartera"
				DatosGrafico(False)
			Case "Saldos vs Ord. Compra"
				DatosGrafico(False)
			Case "Generador de Reportes"
				Dim Ptabla As New HgiComboTabla
				Ptabla.TxtClave.Text = "*"
				Dim Periodos(1) As String
				If TblInforme.TxtClave.Text <> "" Then
					If PCargaDatos Then

						Dim Campo1 As Cl_FuncionesBD.CampoInfo
						Dim Campo2 As Cl_FuncionesBD.CampoInfo
						Campo1.Muestra = True
						Campo1.Ano = Cl_VariablesGlobales.AgnoActual
						Campo1.Periodo = 0
						Campo1.PerAcum = "Per"
						Campo1.Fuente = "Pcga"
						If Cl_VariablesGlobales.ModoActual = 1 Then
							Campo1.Fuente = "Niif"
						End If

						Campo2.Muestra = True
						Campo2.Ano = Cl_VariablesGlobales.AgnoActual
						Campo2.Periodo = 0
						Campo2.PerAcum = "Per"
						Campo2.Fuente = "Ppto"


						Cl_FuncionesBD.CargarDatosInforme(TblInforme.TxtClave.Text, 2, 1, 0, True, True, True, Ptabla, Ptabla, Ptabla, True, Me.DatFechaI.DateTime, Me.DatFechaF.DateTime, Campo1, Campo2, True, "0")

					End If

					DatosGrafico(True)
					'GraficoIndicadores(TblInforme.TxtClave.Text)

				End If
			Case "Indicadores"
				DatosGrafico(True)



			Case "Saldos"
				DatosGrafico(True)
			Case "Evaluacion Desempeño"
				DatosGrafico(True)
			Case "[Vacío]", ""
			Case Else
				Cl_FuncionesForms.NoCampo()
		End Select

		CambiaOpcionesGrafico()




	End Sub

	Private Sub HgiPivotGrid1_CustomGroupInterval(ByVal sender As Object, ByVal e As DevExpress.XtraPivotGrid.PivotCustomGroupIntervalEventArgs) Handles HgiPivote1.CustomGroupInterval
		'HgiPivote1.CollapseAllRows()

		'If e.Field.Caption <> "Product Group" Then Return
		'If Convert.ToChar(e.Value.ToString().Chars(0)) < "F"c Then
		'    e.GroupValue = "A-E"
		'    Return
		'End If
		'If Convert.ToChar(e.Value.ToString().Chars(0)) > "E"c _
		'  AndAlso Convert.ToChar(e.Value.ToString().Chars(0)) < "T"c Then
		'    e.GroupValue = "F-S"
		'    Return
		'End If
		'If Convert.ToChar(e.Value.ToString().Chars(0)) > "S"c Then
		'    e.GroupValue = "T-Z"
		'End If
		Select Case e.Field.Caption

			Case "Semestre"
				e.GroupValue = Cl_FuncionesFecha.Semestre(e.Value)
			Case "Cuatrimestre"
				e.GroupValue = Cl_FuncionesFecha.Cuatrimestre(e.Value)
			Case "Bimestre"
				e.GroupValue = Cl_FuncionesFecha.Bimestre(e.Value)
			Case Else



		End Select


	End Sub



	Private Sub TblInforme_TeclaEnter(ByVal Sender As Object) Handles TblInforme.TeclaEnter
		CargarInforme(True)
	End Sub









	Private Sub ChkBarra_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkBarra.CheckedChanged
		BarraTipoGrafico1.Visible = ChkBarra.Checked
	End Sub

	Private Sub BarraTipoGrafico_LinkPressed2(ByVal sender As Object, ByVal e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles BarraTipoGrafico1.LinkPressed
		'TipoGrafico = e.Link.Item.Tag
		'CambiarTipoGrafico()
		'HgiChartControl1.Focus()
		Try
			Try
				'MessageBox.Show(e.Link.Group.Name)
			Catch ex As Exception

			End Try

			Select Case e.Link.Item.Name
				Case "NavBarLineas"
					IdGrafico = ViewType.Line
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Lineas
					TipoGrafico.D3D = False

				Case "NavBarLineas3D"
					IdGrafico = ViewType.Line3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Lineas
					TipoGrafico.D3D = True
				Case "NavBarLineasPaso"

					'Paso step
					IdGrafico = ViewType.StepLine
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Lineas
					TipoGrafico.D3D = False
				Case "NavBarLineasPaso3D"
					IdGrafico = ViewType.StepLine3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Lineas
					TipoGrafico.D3D = True
				Case "NavBarLineasSuavizadas"
					'Sp
					IdGrafico = ViewType.Spline
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Lineas
					TipoGrafico.D3D = False
				Case "NavBarLineasSuavizadas3D"
					IdGrafico = ViewType.Spline3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Lineas
					TipoGrafico.D3D = True

				Case "NavBarBurbuja"
					'Bubble

					IdGrafico = ViewType.Bubble
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Lineas
					TipoGrafico.D3D = False
				Case "NavBarPuntos"
					'Points
					IdGrafico = ViewType.Point
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Lineas
					TipoGrafico.D3D = False

				Case "NavBarILineasSwift"
					IdGrafico = ViewType.SwiftPlot
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Lineas
					TipoGrafico.D3D = False
				Case "NavBarBarras"
					IdGrafico = ViewType.Bar
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Barras
					TipoGrafico.D3D = False

				Case "NavBarBarras3D"
					IdGrafico = ViewType.Bar3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Barras
					TipoGrafico.D3D = True

				Case "NavBarBarrasApiladas"
					'stacked
					IdGrafico = ViewType.StackedBar
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Barras
					TipoGrafico.D3D = False

				Case "NavBarBarrasApiladas3D"
					IdGrafico = ViewType.StackedBar3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Barras
					TipoGrafico.D3D = True

				Case "NavBarBarrasApiladas100"
					'Full stacked
					IdGrafico = ViewType.FullStackedBar
					FormatoTextP = FormatoPor0
					TipoGrafico.Tipo1 = HgiTGrafico.Barras
					TipoGrafico.D3D = False

				Case "NavBarBarrasApiladas1003D"
					'Full stacked 3d
					IdGrafico = ViewType.FullStackedBar3D
					FormatoTextP = FormatoPor0
					TipoGrafico.Tipo1 = HgiTGrafico.Barras
					TipoGrafico.D3D = True

				Case "NavBarBarras3DM"
					'Full stacked 3d
					IdGrafico = ViewType.SideBySideFullStackedBar
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Barras
					TipoGrafico.D3D = True

				Case "NavBarCircular"
					'Pie
					IdGrafico = ViewType.Pie
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Circular
					TipoGrafico.D3D = False

				Case "NavBarCircular3D"
					'Pie 3d
					IdGrafico = ViewType.Pie3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Circular
					TipoGrafico.D3D = True

				Case "NavBarAnillo"
					'Doughnut
					IdGrafico = ViewType.Doughnut
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Circular
					TipoGrafico.D3D = False

				Case "NavBarAnillo3D"
					''Doughnut 3d
					IdGrafico = ViewType.Doughnut3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Circular
					TipoGrafico.D3D = True

				Case "NavBarEmbudo"
					'Funnel
					IdGrafico = ViewType.Funnel
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Circular
					TipoGrafico.D3D = False

				Case "NavBarEmbudo3D"
					''Funnel 3d
					IdGrafico = ViewType.Funnel3D
					FormatoTextP = FormatoNum0

					TipoGrafico.Tipo1 = HgiTGrafico.Circular
					TipoGrafico.D3D = True

				Case "NavBarArea"
					'Area
					IdGrafico = ViewType.Area
					FormatoTextP = FormatoNum0

					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = False

				Case "NavBarArea3D"
					'Area 3d
					IdGrafico = ViewType.Area3D
					FormatoTextP = FormatoNum0

					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = True
				Case "NavBarAreaApilada"
					'StackedArea
					IdGrafico = ViewType.StackedArea
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = False

				Case "NavBarAreaApilada3D"
					'StackedArea 3d
					IdGrafico = ViewType.StackedArea3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = True
				Case "NavBarAreaApilada100"
					'FullStackedArea
					IdGrafico = ViewType.FullStackedArea
					FormatoTextP = FormatoPor0
					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = False

				Case "NavBarAreaApilada1003D"
					'FullStackedArea 3d
					IdGrafico = ViewType.FullStackedArea3D
					FormatoTextP = FormatoPor0
					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = True



				Case "NavBarAreaSuave"
					IdGrafico = ViewType.SplineArea
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = False

				Case "AreaSuave3D"
					'Area 3d
					IdGrafico = ViewType.SplineArea3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = True
				Case "NavBarAreaSuaveApilada"
					'StepArea
					IdGrafico = ViewType.StepArea
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = False

				Case "NavBarAreaSuaveApilada3D"
					'StepArea 3d
					IdGrafico = ViewType.StepArea3D
					FormatoTextP = FormatoNum0
					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = True


				Case "NavBarAreaSuaveApilada100"

					IdGrafico = ViewType.FullStackedSplineArea
					FormatoTextP = FormatoPor0
					TipoGrafico.Tipo1 = HgiTGrafico.Areas
					TipoGrafico.D3D = False



				Case Else
					e.Link.Item.Name = e.Link.Item.Name
					IdGrafico = e.Link.Item.Tag
			End Select
			If IdGrafico < 100 Then
				HgiGrafico.SeriesTemplate.ChangeView(CType(IdGrafico, ViewType))
				'HgiChartControl1.SeriesTemplate.ChangeView(CType(TipoGrafico, ViewType))

			End If
			CambiarTipoGrafico()
			HgiGrafico.Focus()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try



	End Sub

	Private Sub CboConsulta_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboConsulta.EditValueChanged
		Try

			CboPlantilla.Text = ""
			IniciaFiltros()
			CargarPlantillas(CboPlantilla, CboConsulta.Text)
			VisibleConsultas(False)
			BolRecargaConsulta = True
			Select Case CboConsulta.Text

				Case "Generador de Reportes"
					VisbleConsultaGeneradorReportes(True)
				Case "Indicadores"
					VisbleConsultaIndicadores(True)
				Case "Saldos"
					VisbleConsultaSaldosCon(True)
				Case "Documentos", "Ventas", "VentasC", "Cartera", "Cuenta por Pagar", "Pagos", "Saldos de Cartera", "Saldos vs Ord. Compra"
					VisbleConsultaVentas(True)
				Case "Evaluacion Desempeño"
				Case "Produccion"
					VisbleConsultaProduccion(True)
				Case "[Vacío]", ""

				Case Else
					Cl_FuncionesForms.NoCampo()

			End Select
			CargarCampos()
			'CargarInforme1(True)
			IniciaGrafico(True)
			CargarPlantillaDefault()




		Catch ex As Exception

		End Try
	End Sub

	Private Sub VisbleConsultaIndicadores(ByVal PVisible As Boolean)
		Me.TblInforme.Visible = False
		'Me.LblFechaI1.Visible = PVisible
		Me.LblFechaF1.Visible = PVisible
		Me.DatFechaI.Visible = PVisible
		Me.DatFechaF.Visible = PVisible

	End Sub
	Private Sub VisbleConsultaGeneradorReportes(ByVal PVisible As Boolean)
		Me.TblInforme.Visible = PVisible
		'Me.LblFechaI1.Visible = PVisible
		Me.LblFechaF1.Visible = PVisible
		Me.DatFechaI.Visible = PVisible
		Me.DatFechaF.Visible = PVisible

	End Sub
	Private Sub VisbleConsultaSaldosCon(ByVal PVisible As Boolean)
		'Me.LblFechaI1.Visible = PVisible
		Me.LblFechaF1.Visible = PVisible
		Me.DatFechaI.Visible = PVisible
		Me.DatFechaF.Visible = PVisible
	End Sub
	Private Sub VisbleConsultaVentas(ByVal PVisible As Boolean)
		'Me.LblFechaI1.Visible = PVisible
		Me.LblFechaF1.Visible = PVisible
		Me.DatFechaI.Visible = PVisible
		Me.DatFechaF.Visible = PVisible

	End Sub
	Private Sub VisbleConsultaProduccion(ByVal PVisible As Boolean)
		'Me.LblFechaI1.Visible = PVisible
		Me.LblFechaF1.Visible = PVisible
		Me.DatFechaI.Visible = PVisible
		Me.DatFechaF.Visible = PVisible

	End Sub
	Private Sub VisibleConsultas(ByVal PVisible As Boolean)
		VisbleConsultaIndicadores(PVisible)
		VisbleConsultaVentas(PVisible)
		VisbleConsultaSaldosCon(PVisible)
	End Sub
	Private Function SqlGraficoGeneradorReportes(ByVal Pinforme As String) As String
		Dim Strsql As String = ""
		Dim DigitosNivel As Integer
		Try


			DigitosNivel = Cl_FuncionesBD.GetInformeCampoString(Pinforme, "IntDigitos")
			'Nivel = CInt(Forma.CboNivel1.Text) * DigitosNivel

			Strsql = "Select IdInforme as IdInforme" & vbCrLf
			Strsql += ",Fecha" & vbCrLf
			Strsql += CamposFiltros()
			'Strsql += ",IdLinea" & vbCrLf
			Strsql += ",Len(Linea) as Nivel" & vbCrLf
			'Strsql += ",Usuario" & vbCrLf
			'Strsql += ",Sucursal" & vbCrLf
			'Strsql += ",CCosto" & vbCrLf
			'Strsql += ",SubCCosto" & vbCrLf
			'Strsql += ",Descripcion" & vbCrLf
			Strsql += ",Valor1 as Valor" & vbCrLf
			Strsql += ",Valor2 as Ppto" & vbCrLf
			'Strsql += ",Visible" & vbCrLf
			'Strsql += ",Formato" & vbCrLf

			Strsql += "From TmpInforme" & vbCrLf
			'Strsql += "INNER JOIN TblDetalleInformes as TblDetalleInformes ON TmpInforme.idInforme = TblDetalleInformes.IntInforme and TmpInforme.Linea = TblDetalleInformes.StrLinea" & vbCrLf
			Strsql += PonerRelacion1()
			Strsql += "Where Usuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			'Strsql += "and TblDetalleInformes.IntVer <> 0" & vbCrLf
			Strsql += "and TmpInforme.Visible <> 0" & vbCrLf




		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		Return Strsql



	End Function

	Private Sub DatosGrafico(ByVal PSoloVentas As Boolean)
		Dim StrSql As String = ""

		Try
			EstablecerRelaciones()

			Select Case CboConsulta.Text
				Case "Cartera"
					StrSql = SqlGraficoCartera(True, 0)
				Case "Cuenta por Pagar"
					StrSql = SqlGraficoCartera(True, 1)
				Case "Ventas"
					StrSql = SqlGraficoVentas(True, 0)
				Case "Saldos de Inventario"
					StrSql = SqlGraficoSaldosInventarios()
				Case "Saldos de Cartera"
					StrSql = SqlGraficoSaldosCartera()
				Case "Produccion"
					StrSql = SqlGraficoProduccion(True, 0)


				Case "Documentos"
					StrSql = SqlGraficoVentas(False, 0)
				Case "Generador de Reportes"
					StrSql = SqlGraficoGeneradorReportes(TblInforme.TxtClave.Text)
				Case "Indicadores"
					StrSql = SqlGraficoIndicadores(TblInforme.TxtClave.Text)

				Case "Saldos"
					StrSql = SqlGraficoConSaldos()


				Case "Evaluacion Desempeño"
					StrSql = SqlGraficoEvaluacionDesempeno()
				Case "Pagos"
					StrSql = SqlGraficoPagos()
				Case "Saldos vs Ord. Compra"
					StrSql = SqlGraficoSaldosvsOrdCompra()

				Case "[Vacío]", ""
				Case Else
					Cl_FuncionesForms.NoCampo()
			End Select


			ActualizaDatosGrafico(StrSql, False)
			Cl_Funciones.IniciarBarrarProgreso("Mostrando Datos", True, False)
			TerminaGrafico()
			CambiaOpcionesGrafico()
			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception

		End Try

	End Sub
	Private Function SqlGraficoVentasPpto(ByVal PSoloVentas As Boolean) As String
		Dim StrSql As String
		FilTransaccion.BolFiltro = True
		StrSql = "Select TblDocumentos.DatFecha as Fecha" & vbCrLf
		StrSql += ",'Real' as RealPpto " & vbCrLf
		StrSql += ",CAST((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) * TblTransacciones.intOperacionDoc AS numeric(18," & DecimalesValor & "))AS Valor " & vbCrLf
		StrSql += ",CAST((TblDetalleDocumentos.IntCantidad * TblTransacciones.intOperacionDoc)  AS numeric(18," & DecimalesCantidad & ")) AS Cantidad " & vbCrLf
		StrSql += CamposFiltros()
		StrSql += "FROM TblDetalleDocumentos" & vbCrLf
		StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento" & vbCrLf


		StrSql += PonerRelacion1()
		StrSql += "WHERE" & vbCrLf
		StrSql += "TblDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "and TblTransacciones.IntIdTransaccion <> '0'"
		If PSoloVentas Then
			StrSql += "and TblTransacciones.IntFactura = 1"
		End If
		StrSql += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf

		StrSql += "union" & vbCrLf

		StrSql += "Select TblCalendarioAdm.DatFechaInicial as Fecha" & vbCrLf
		StrSql += ",'Ppto' as RealPpto " & vbCrLf
		StrSql += ",TblPresupuestoVentas.IntValor AS Valor " & vbCrLf
		StrSql += ",TblPresupuestoVentas.IntCantidad AS Cantidad" & vbCrLf
		StrSql += CamposFiltros()
		'If FilTransaccion.BolFiltro Then
		'    StrSql += ",'0' AS Transaccion" & vbCrLf
		'End If
		StrSql += "FROM TblPresupuestoVentas" & vbCrLf
		StrSql += "INNER JOIN TblCalendarioAdm ON TblPresupuestoVentas.IntAno = TblCalendarioAdm.IntAno And TblPresupuestoVentas.IntPeriodo = TblCalendarioAdm.IntPeriodo" & vbCrLf
		StrSql += PonerRelacion2()

		StrSql += "WHERE" & vbCrLf
		StrSql += "TblPresupuestoVentas.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		StrSql += " And cast(left(TblCalendarioAdm.DatFechaInicial,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		Return StrSql




	End Function

	Private Function SqlGraficoVentas(ByVal PSoloVentas As Boolean, ByVal PDato As Byte) As String
		Dim StrSql As String

		FilTransaccion.BolFiltro = True
		StrSql = "Select TblDocumentos.DatFecha as Fecha" & vbCrLf
		PDato = 2
		Select Case PDato
			Case 0
				StrSql += ",CAST((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) * TblTransacciones.intOperacionDoc AS numeric(18," & DecimalesValor & "))AS Valor " & vbCrLf
				StrSql += ",0 AS Ppto " & vbCrLf
			Case 1
				StrSql += ",CAST((TblDetalleDocumentos.IntCantidad * TblTransacciones.intOperacionDoc)  AS numeric(18," & DecimalesValor & "))AS Valor " & vbCrLf
				StrSql += ",0 AS Ppto " & vbCrLf
			Case 2
				StrSql += ",CAST((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) * TblTransacciones.intOperacionDoc AS numeric(18," & DecimalesValor & ")) AS Valor " & vbCrLf
				StrSql += ",CAST((TblDetalleDocumentos.IntCantidad * TblTransacciones.intOperacionDoc) AS numeric(18," & DecimalesCantidad & ")) AS Cantidad " & vbCrLf
				StrSql += ",(TblDetalleDocumentos.IntValorCosto * TblTransacciones.intOperacionDoc) As Costo" & vbCrLf
				StrSql += ",CAST((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) * TblTransacciones.intOperacionDoc / "
				StrSql += "Case When (TblDetalleDocumentos.IntCantidad * TblTransacciones.intOperacionDoc)=0 then 1 else (TblDetalleDocumentos.IntCantidad * TblTransacciones.intOperacionDoc) end AS numeric(18," & DecimalesValor & ")) AS ValorUnitario " & vbCrLf
				StrSql += ",0 AS Ppto " & vbCrLf
				StrSql += ",0 AS PptoCant " & vbCrLf

		End Select
		StrSql += ", TblDocumentos.IntDocumento As Documento" & vbCrLf
		StrSql += CamposFiltros()
		StrSql += "FROM TblDetalleDocumentos" & vbCrLf
		StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento" & vbCrLf
		StrSql += PonerRelacion1()
		StrSql += "WHERE" & vbCrLf
		StrSql += "TblDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "and TblTransacciones.IntIdTransaccion <> '0'"
		If PSoloVentas Then
			StrSql += "and TblTransacciones.IntFactura = 1"
		End If
		StrSql += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		'Return StrSql

		StrSql += "union all" & vbCrLf

		StrSql += "Select TblCalendarioAdm.DatFechaInicial as Fecha" & vbCrLf
		Select Case PDato
			Case 0
				StrSql += ",0 AS Valor " & vbCrLf
				StrSql += ",TblPresupuestoVentas.IntValor AS Ppto " & vbCrLf
			Case 1
				StrSql += ",0 AS Valor " & vbCrLf
				StrSql += ",TblPresupuestoVentas.IntCantidad AS Ppto " & vbCrLf
			Case 2
				StrSql += ",0 AS Valor " & vbCrLf
				StrSql += ",0 AS Cantidad " & vbCrLf
				StrSql += ",0 AS Costo " & vbCrLf
				StrSql += ",0 AS ValorUnitario " & vbCrLf
				StrSql += ",TblPresupuestoVentas.IntValor AS Ppto " & vbCrLf
				StrSql += ",TblPresupuestoVentas.IntCantidad AS PptoCant " & vbCrLf
		End Select
		StrSql += ", 0 As Documento" & vbCrLf
		StrSql += CamposFiltros(False)
		'If FilTransaccion.BolFiltro Then
		'    StrSql += ",'0' AS Transaccion" & vbCrLf
		'End If
		StrSql += "FROM TblPresupuestoVentas" & vbCrLf
		StrSql += "INNER JOIN TblCalendarioAdm ON TblPresupuestoVentas.IntAno = TblCalendarioAdm.IntAno And TblPresupuestoVentas.IntPeriodo = TblCalendarioAdm.IntPeriodo" & vbCrLf
		StrSql += PonerRelacion2()

		StrSql += "WHERE" & vbCrLf
		StrSql += "TblPresupuestoVentas.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		StrSql += " And cast(left(TblCalendarioAdm.DatFechaInicial,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		Return StrSql




	End Function

	Private Function SqlGraficoSaldosInventarios() As String
		Dim Strsql As String

		Strsql = "Select TblSaldosInv.IntEmpresa" & vbCrLf
		Strsql += ",CAST(Sum(TblSaldosInv.IntCantidadFinal) AS numeric(18," & DecimalesCantidad & "))as Cantidad" & vbCrLf
		Strsql += ",CAST(Avg(TblSaldosInv.IntValorFinal) AS numeric(18," & DecimalesValor & "))as ValorUnitario" & vbCrLf
		Strsql += ",CAST(Sum(TblSaldosInv.IntValorTotalFinal) AS numeric(18," & DecimalesValor & "))as Valor" & vbCrLf

		Strsql += CamposFiltros()

		Strsql += "FROM QrySaldosInv as TblSaldosInv " & vbCrLf
		Strsql += "INNER JOIN TblBodegas ON TblSaldosInv.IntBodega = TblBodegas.IntIdBodega " & vbCrLf

		Strsql += PonerRelacion1()

		Strsql += " Where TblSaldosInv.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += " And TblSaldosInv.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += " And TblSaldosInv.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Strsql += " group by TblSaldosInv.IntEmpresa, TblBodegas.IntIdBodega, TblBodegas.StrBodega " & vbCrLf
		Strsql += Gruposfiltros()

		Return Strsql

	End Function

	Private Function SqlGraficoIndicadores(ByVal Pinforme As String) As String
		Dim StrSql As String

		StrSql = "Select TblCalendarioAdm.DatFechaFinal as Fecha" & vbCrLf
		'StrSql += ",TblVariablesDetalle.IntVariable AS Variable" & vbCrLf
		'StrSql += ",TblVariables.StrDescripcion AS Descripcion" & vbCrLf
		'StrSql += ",TblVariables.StrArea AS Area" & vbCrLf
		StrSql += ",TblVariablesDetalle.IntAno AS Año" & vbCrLf
		StrSql += ",TblVariablesDetalle.StrSucursal AS SucursalCod" & vbCrLf
		StrSql += ",TblVariablesDetalle.StrCCosto AS CCosto" & vbCrLf
		StrSql += ",TblVariablesDetalle.StrSubCCosto AS SubCCosto" & vbCrLf
		StrSql += ",TblVariablesDetalle.StrReferencia AS ReferenciaCod" & vbCrLf
		StrSql += ",CAST(TblVariablesDetalle.IntValor AS numeric(18," & DecimalesValor & ")) AS Valor " & vbCrLf
		StrSql += ",TblVariablesDetalle.IntPresupuesto AS Ppto " & vbCrLf

		StrSql += CamposFiltros()
		StrSql += "FROM TblVariablesDetalle" & vbCrLf
		'StrSql += "INNER JOIN TblVariables ON TblVariablesDetalle.IntVariable = TblVariables.IntIdVariable" & vbCrLf
		StrSql += "INNER JOIN TblCalendarioAdm ON TblVariablesDetalle.IntAno = TblCalendarioAdm.IntAno And TblVariablesDetalle.IntPeriodo = TblCalendarioAdm.IntPeriodo" & vbCrLf
		StrSql += PonerRelacion1()
		StrSql += "WHERE" & vbCrLf
		StrSql += "TblVariablesDetalle.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		StrSql += "And cast(left(TblCalendarioAdm.DatFechaFinal,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf



		Return StrSql




	End Function
	Private Function SqlGraficoCartera(ByVal PSoloVentas1 As Boolean, ByVal PDato1 As Byte) As String
		Dim StrSql As String
		FilTransaccion.BolFiltro = True
		StrSql = "Select TblCalendarioAdm.DatFechaFinal as Fecha" & vbCrLf
		StrSql += ",CAST(TblCartera.IntSaldoF AS numeric(18," & DecimalesValor & "))AS Valor " & vbCrLf

		StrSql += CamposFiltros()
		StrSql += "FROM QryCartera as TblCartera" & vbCrLf
		StrSql += "INNER JOIN TblCalendarioAdm ON TblCartera.IntAno = TblCalendarioAdm.IntAno And TblCartera.IntPeriodo = TblCalendarioAdm.IntPeriodo" & vbCrLf
		StrSql += "INNER JOIN TblDocumentos ON TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		StrSql += PonerRelacion1()
		StrSql += "WHERE" & vbCrLf
		StrSql += "TblCartera.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		If PDato1 = 0 Then
			StrSql += "and TblTransacciones.IntCxC =1" & vbCrLf
		Else
			StrSql += "and TblTransacciones.IntCxP =1" & vbCrLf
		End If


		StrSql += " And cast(left(TblCalendarioAdm.DatFechaFinal,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		'Return StrSql


		Return StrSql




	End Function
	Private Function XSqlGraficoVentas(ByVal PSoloVentas As Boolean) As String
		Dim StrSql As String
		FilTransaccion.BolFiltro = True
		StrSql = "Select TblDocumentos.DatFecha as Fecha" & vbCrLf
		StrSql += ",(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) * TblTransacciones.intOperacionDoc AS Valor " & vbCrLf
		StrSql += ",(TblDetalleDocumentos.IntCantidad * TblTransacciones.intOperacionDoc) AS Cantidad " & vbCrLf
		StrSql += CamposFiltros()
		StrSql += "FROM TblDetalleDocumentos" & vbCrLf
		StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento" & vbCrLf
		StrSql += PonerRelacion1()
		StrSql += "WHERE" & vbCrLf
		StrSql += "TblDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "and TblTransacciones.IntIdTransaccion <> '0'"
		If PSoloVentas Then
			StrSql += "and TblTransacciones.IntFactura = 1"
		End If
		StrSql += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		Return StrSql

	End Function
	Private Function SqlGraficoProduccion(ByVal PSoloVentas As Boolean, ByVal PDato As Byte) As String
		Dim StrSql As String
		FilAnimal1.BolFiltro = True
		StrSql = "Select TblProduccion.Fecha as Fecha" & vbCrLf
		'StrSql = "Select DiaLactancia  AS Fecha" & vbCrLf

		StrSql += ",CAST((TblProduccion.Peso1 + TblProduccion.Peso2) AS numeric(18," & DecimalesValor & ")) AS Valor " & vbCrLf
		StrSql += ",Parto  AS Lactancia" & vbCrLf
		StrSql += ",cast(DiaLactancia as int)  AS DiaL" & vbCrLf
		'StrSql += ",cast(DiaLactancia as int) / 15  AS Dia" & vbCrLf
		'StrSql += ",DiaLactancia  AS Fecha" & vbCrLf
		StrSql += CamposFiltros()
		StrSql += "FROM TblProduccion" & vbCrLf


		StrSql += PonerRelacion1()
		StrSql += "WHERE" & vbCrLf
		StrSql += "TblProduccion.IntId >= 0" & vbCrLf
		StrSql += "And TblAnimales.estado = 1" & vbCrLf
		StrSql += " And cast(left(TblProduccion.Fecha,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		Return StrSql
	End Function
	Private Function SqlGraficoPagos() As String
		Dim StrSql As String
		FilTransaccion.BolFiltro = True
		FilFormaPago.BolFiltro = True
		StrSql = "Select TblDocumentos.DatFecha as Fecha" & vbCrLf
		StrSql += ",CAST(TblDocumentosPago.IntValor * TblTransacciones.IntCuadre AS numeric(18," & DecimalesValor & "))AS Valor " & vbCrLf
		StrSql += ",TblDocumentos.IntPeriodo AS Periodo " & vbCrLf
		StrSql += CamposFiltros()
		StrSql += "FROM TblDocumentosPago" & vbCrLf
		StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblDocumentosPago.IntEmpresa And TblDocumentos.IntTransaccion = TblDocumentosPago.IntTransaccion And TblDocumentos.IntDocumento = TblDocumentosPago.IntDocumento" & vbCrLf
		StrSql += PonerRelacion1()
		StrSql += "WHERE" & vbCrLf
		StrSql += "TblDocumentosPago.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		StrSql += "  And TblTransacciones.IntCausacion = 1 " & vbCrLf

		StrSql += "Union All" & vbCrLf

		StrSql += "Select TblDocPagos.DatFechaPago as Fecha" & vbCrLf
		StrSql += ",TblForPagos.IntValor * TblTransacciones.IntCuadre AS Valor " & vbCrLf
		StrSql += ",TblDocPagos.IntPeriodo AS Periodo " & vbCrLf
		StrSql += CamposFiltros()
		StrSql += "FROM TblForPagos" & vbCrLf
		StrSql += "INNER JOIN TblDocPagos ON TblDocPagos.IntEmpresa = TblForPagos.IntEmpresa And TblDocPagos.IntTipoRecibo = TblForPagos.IntTipoRecibo And TblDocPagos.IntRecibo = TblForPagos.IntRecibo" & vbCrLf
		StrSql += PonerRelacion2()
		StrSql += "WHERE" & vbCrLf
		StrSql += "TblForPagos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += " And cast(left(TblDocPagos.DatFechaPago,11) as datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		StrSql += "  And TblTransacciones.IntCausacion = 2 " & vbCrLf

		Return StrSql
	End Function
	Private Function SqlGraficoSaldosCartera() As String
		Dim StrSql As String
		StrSql = creaTablaTempSaldos() & vbCrLf

		FilTransaccion.BolFiltro = False

		StrSql += "DECLARE @Empresa AS int" & vbCrLf
		StrSql += "DECLARE @Documento AS nvarchar(400)" & vbCrLf
		StrSql += "DECLARE @ValorDoc AS decimal" & vbCrLf
		StrSql += "DECLARE @Pago AS decimal" & vbCrLf
		StrSql += "DECLARE @valor AS decimal" & vbCrLf
		StrSql += "DECLARE @saldoFInalTmp AS decimal" & vbCrLf
		StrSql += "DECLARE @TransaccionC AS nvarchar(400) " & vbCrLf
		StrSql += "DECLARE @Transaccion AS nvarchar(400)" & vbCrLf

		StrSql += Variablesfiltros() & vbCrLf



		StrSql += "DECLARE @DocumentoActual AS nvarchar(400)=0" & vbCrLf
		StrSql += "DECLARE @DocumentoAnterior AS nvarchar(400)=0" & vbCrLf
		StrSql += "DECLARE @TransaccionActual AS nvarchar(400)=0" & vbCrLf
		StrSql += "DECLARE @TransaccionAnterior AS nvarchar(400)=0" & vbCrLf

		StrSql += "DELETE  FROM TEMPSaldos" & vbCrLf
		StrSql += "DECLARE Cartera CURSOR FOR" & vbCrLf

		StrSql += "SELECT  TblCartera.IntEmpresa" & vbCrLf
		'StrSql += ",TblDocumentos.StrTercero as Tercero" & vbCrLf
		StrSql += ",TblDocumentos.IntDocumento As Documento" & vbCrLf
		StrSql += ",SUM(TblCartera.IntVrDocumento) AS ValorDoc" & vbCrLf
		StrSql += ",TblDetallePagos.IntPago As Pago" & vbCrLf

		'StrSql += ",sum(TblCartera.IntVrDocumento - (TblCartera.Intpagos - TblDetallePagos.IntPago)) As Saldo" & vbCrLf
		StrSql += ",SUM(Case When TblDetallePagos.IntPago Is NULL" & vbCrLf
		StrSql += "Then TblCartera.IntVrDocumento" & vbCrLf
		StrSql += "Else TblCartera.IntSaldoF - TblDetallePagos.IntPago" & vbCrLf
		StrSql += "End) As Valor" & vbCrLf
		StrSql += ",TblTransacciones.IntidTransaccion As TransaccionC" & vbCrLf
		StrSql += ",TblTransacciones.StrDescripcion As Transaccion" & vbCrLf
		StrSql += CamposFiltros()
		StrSql += "FROM QryCartera As TblCartera" & vbCrLf
		StrSql += "INNER JOIN TblDocumentos On TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And  TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		StrSql += "LEFT JOIN TblDetallePagos On TblCartera.IntEmpresa = TblDetallePagos.IntEmpresa And TblCartera.IntTransaccion = TblDetallePagos.IntTransaccion And TblCartera.IntDocumento = TblDetallePagos.IntDocumento And TblCartera.IntCuota = TblDetallePagos.IntCuota" & vbCrLf
		StrSql += "LEFT JOIN TblTransacciones ON TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion AND TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa" & vbCrLf

		StrSql += PonerRelacion1()
		StrSql += "WHERE TblCartera.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		StrSql += "And TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		StrSql += "And cast(left(TblDocumentos.DatFecha,11) As datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		StrSql += "And TblCartera.IntSaldoF <> 0" & vbCrLf
		StrSql += "And TblCartera.IntTransaccion IN (Select IntIdTransaccion From TblTransacciones  Where  IntEmpresa = 1 And  (IntCxC = 1 or IntCxP = 1))" & vbCrLf
		StrSql += "GROUP BY TblCartera.IntEmpresa,TblDocumentos.IntDocumento, TblCartera.IntVrDocumento,TblDetallePagos.IntPago,TblTransacciones.IntIdTransaccion,TblTransacciones.StrDescripcion " & vbCrLf
		StrSql += Gruposfiltros() & vbCrLf
		StrSql += "ORDER BY Documento" & vbCrLf

		If FilDocPago.BolFiltro = True Then
			StrSql += ", DocPago" & vbCrLf
		End If

		StrSql += "OPEN Cartera" & vbCrLf

		StrSql += "FETCH NEXT FROM Cartera INTO @Empresa,@Documento,@ValorDoc,@Pago,@Valor,@TransaccionC,@Transaccion" & vbCrLf

		StrSql += Parametrosfiltros() & vbCrLf

		StrSql += "WHILE @@fetch_status = 0" & vbCrLf

		StrSql += "BEGIN     	
	               if(@DocumentoAnterior=0)
		                begin			
			                set @DocumentoAnterior=@Documento
                            set @TransaccionAnterior=@Transaccion
			                set @saldoFInalTmp= (@ValorDoc-@Pago)			
		                end
	                else
		                begin
			                if (@DocumentoAnterior=@Documento And @TransaccionAnterior=@Transaccion)
				                begin				   
					                set @DocumentoAnterior=@Documento
                                    set @TransaccionAnterior=@Transaccion
					                set @saldoFInalTmp=@saldoFInalTmp-  @Pago					
				                end
			                else
				        begin
					        set @DocumentoAnterior=@Documento
                            set @TransaccionAnterior=@Transaccion
					        set @saldoFInalTmp= (@ValorDoc-@Pago)					
				        end
		            end" & vbCrLf

		StrSql += "INSERT INTO TEMPSaldos ( [IntEmpresa]" & vbCrLf
		StrSql += ",[documento]" & vbCrLf
		StrSql += ",[valordoc]" & vbCrLf
		StrSql += ",[pago]" & vbCrLf
		StrSql += ",[valor]" & vbCrLf
		StrSql += ",saldofinaltemp" & vbCrLf
		StrSql += ",[TransaccionC]" & vbCrLf
		StrSql += ",[Transaccion]" & vbCrLf

		StrSql += Insertfiltros() & vbCrLf

		StrSql += ")VALUES(@Empresa,@Documento,@ValorDoc,@Pago,@Valor,@saldoFInalTmp,@TransaccionC,@Transaccion" & vbCrLf

		StrSql += Parametrosfiltros() & ")" & vbCrLf

		StrSql += "FETCH NEXT FROM Cartera INTO @Empresa,@Documento,@ValorDoc,@Pago,@Valor,@TransaccionC,@Transaccion" & vbCrLf

		StrSql += Parametrosfiltros() & vbCrLf

		StrSql += "END" & vbCrLf
		StrSql += "CLOSE Cartera" & vbCrLf
		StrSql += "DEALLOCATE Cartera" & vbCrLf

		StrSql += "SELECT  [IntEmpresa]" & vbCrLf
		StrSql += ",[documento] as Documento" & vbCrLf
		StrSql += ",FORMAT(valordoc, '#,0') as ValorDoc" & vbCrLf
		StrSql += ",FORMAT(Pago, '#,0') As Pago" & vbCrLf
		'StrSql += ",[valor]" & vbCrLf
		StrSql += ",(CASE WHEN [pago] IS NULL THEN [valordoc] else saldofinaltemp end) as Valor" & vbCrLf
		StrSql += ",[TransaccionC]" & vbCrLf
		StrSql += ",[Transaccion]" & vbCrLf

		StrSql += Insertfiltros() & vbCrLf
		StrSql += "FROM TEMPSaldos" & vbCrLf

		StrSql += "DROP TABLE TEMPSaldos" & vbCrLf


		Return StrSql
	End Function
	Private Function SqlGraficoSaldosvsOrdCompra() As String
		Dim StrSql As String
		Dim StrCondicion As String
		Dim Strsql1 As String
		Dim Strsql2 As String

		BolRecargaConsulta = False

		'Se generan Qrys para el usuario actual
		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		StrCondicion += "And TblDocumentos.DatFecha >= '" & DatFechaI.DateTime.Date & "'" & vbCrLf
		StrCondicion += "And TblDocumentos.DatFecha <= '" & DatFechaF.DateTime.Date & "'" & vbCrLf


		StrCondicion += "And TblProductos.intKardex = 1" & vbCrLf
		StrCondicion += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" & vbCrLf


		Strsql1 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrProducto " & vbCrLf
		If Cl_VariablesGlobales.IntCostoxLote = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		End If
		Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrSerie" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntSaldoI) as SaldoII" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntVUSaldoI) as VUSaldoII" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntSaldoI * TblDetalleDocumentos.IntVUSaldoI) as VTSaldoII" & vbCrLf
		Strsql1 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" & vbCrLf
		If Cl_VariablesGlobales.IntCostoxLote = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote"
		End If
		Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf

		Strsql1 += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		Strsql1 += ")  NroReg" & vbCrLf
		Strsql1 += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" & vbCrLf
		Strsql1 += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf
		Strsql1 += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql1 += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql1 += "INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
		Strsql1 += "INNER JOIN TblEnsamble  On TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
		Strsql1 += "INNER JOIN TblProductos As TblProductosPpal On TblEnsamble.StrProductoPpal = TblProductosPpal.StrIdProducto" & vbCrLf

		'-----------------

		Strsql1 += "LEFT JOIN TblClases on TblProductos.StrClase = TblClases.StrIdClase" & vbCrLf
		Strsql1 += "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
		Strsql1 += "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" & vbCrLf
		Strsql1 += "INNER JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto and TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
		Strsql1 += "LEFT JOIN TblTallas ON TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla " & vbCrLf
		Strsql1 += "LEFT JOIN TblColores ON TblDetalleDocumentos.StrColor = TblColores.StrIdColor " & vbCrLf
		Strsql1 += "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
		Strsql1 += "LEFT JOIN TblTipos On TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
		Strsql1 += "Left Join TblProdParametro1 On TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1 " & vbCrLf
		Strsql1 += "Left Join TblProdParametro2 On TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro " & vbCrLf
		Strsql1 += "Left Join TblProdParametro3 On TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro " & vbCrLf
		Strsql1 += "Left Join TblProdParametro4 On TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro " & vbCrLf
		Strsql1 += "Left Join TblProdParametro6 On TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro " & vbCrLf
		'Strsql1 += PonerRelacion1() & vbCrLf
		Strsql1 += StrCondicion & vbCrLf

		Strsql1 += ") Q" & vbCrLf
		Strsql1 += "Where nroreg = 1" & vbCrLf
		Cl_FuncionesBD.ActualizaConsulta("QryK1" & Cl_VariablesGlobales.Usuario.Usuario, Strsql1)

		Strsql2 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql2 += ",TblProductos.StrLinea " & vbCrLf
		Strsql2 += ",TblProductos.StrGrupo " & vbCrLf
		Strsql2 += ",TblDetalleDocumentos.StrProducto " & vbCrLf
		If Cl_VariablesGlobales.IntCostoxLote = 1 Then
			Strsql2 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		End If
		Strsql2 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		Strsql2 += ",TblDetalleDocumentos.StrSerie" & vbCrLf
		Strsql2 += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
		Strsql2 += ",(TblDetalleDocumentos.IntSaldoF) As SaldoFF" & vbCrLf
		Strsql2 += ",(TblDetalleDocumentos.IntVUSaldoF) As VUSaldoFF" & vbCrLf
		Strsql2 += ",(TblDetalleDocumentos.IntSaldoF * TblDetalleDocumentos.IntVUSaldoF) As VTSaldoFF" & vbCrLf
		Strsql2 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" & vbCrLf
		If Cl_VariablesGlobales.IntCostoxLote = 1 Then
			Strsql2 += ",TblDetalleDocumentos.StrLote"
		End If
		Strsql2 += ",TblDetalleDocumentos.IntBodega" & vbCrLf


		Strsql2 += Cl_FuncionesBD.GetOrdenKardex(False, True) & vbCrLf
		Strsql2 += ")  NroReg" & vbCrLf
		Strsql2 += "FROM QryDetalleDocumentosCosto As TblDetalleDocumentos" & vbCrLf
		Strsql2 += "inner join TblDocumentos On TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf
		Strsql2 += "INNER JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql2 += "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql2 += "INNER JOIN TblBodegas On TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
		Strsql2 += "INNER JOIN TblEnsamble  On TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
		Strsql2 += "INNER JOIN TblProductos As TblProductosPpal On TblEnsamble.StrProductoPpal = TblProductosPpal.StrIdProducto" & vbCrLf


		'----------------------------------


		Strsql1 += "LEFT JOIN TblClases On TblProductos.StrClase = TblClases.StrIdClase" & vbCrLf
		Strsql1 += "LEFT JOIN TblLineas On TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
		Strsql1 += "LEFT JOIN TblProdParametro5 On TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" & vbCrLf
		Strsql1 += "INNER JOIN TblLotes On TblDetalleDocumentos.StrProducto = TblLotes.StrProducto And TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
		Strsql1 += "LEFT JOIN TblTallas On TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla " & vbCrLf
		Strsql1 += "LEFT JOIN TblColores On TblDetalleDocumentos.StrColor = TblColores.StrIdColor " & vbCrLf
		Strsql1 += "INNER JOIN TblGrupos On TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
		Strsql1 += "LEFT JOIN TblTipos On TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
		Strsql1 += "Left Join TblProdParametro1 On TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1 " & vbCrLf
		Strsql1 += "Left Join TblProdParametro2 On TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro " & vbCrLf
		Strsql1 += "Left Join TblProdParametro3 On TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro " & vbCrLf
		Strsql1 += "Left Join TblProdParametro4 On TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro " & vbCrLf
		Strsql1 += "Left Join TblProdParametro6 On TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro " & vbCrLf

		'Strsql2 += PonerRelacion1() & vbCrLf
		Strsql2 += StrCondicion & vbCrLf

		Strsql2 += ") Q" & vbCrLf
		Strsql2 += "Where nroreg = 1" & vbCrLf
		Cl_FuncionesBD.ActualizaConsulta("QryK2" & Cl_VariablesGlobales.Usuario.Usuario, Strsql2)
		'


		' Crea consulta para el origen de datos
		StrSql = "Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		'Entrada
		StrSql += ",Sum(Case TblTransacciones.intTipoTransaccion When 1 Then TblDetalleDocumentos.IntCantidad  Else 0 End) As Entradas" & vbCrLf
		'Salida
		StrSql += ",Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) As Salida" & vbCrLf
		'Saldo Final
		StrSql += ",(Case ROW_NUMBER() OVER (PARTITION BY TblDetalleDocumentos.IntEmpresa" & vbCrLf
		StrSql += ", TblBodegas.IntIdBodega " & vbCrLf
		StrSql += ", TblBodegas.StrBodega  " & vbCrLf
		StrSql += ", TblDetalleDocumentos.IntBodega " & vbCrLf
		StrSql += ", TblProductos.StrIdProducto  " & vbCrLf
		StrSql += ", TblProductos.StrDescripcion  " & vbCrLf
		StrSql += "ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 Then Max(QryK2.SaldoFF)  Else 0 End) As SaldoFinal " & vbCrLf
		'Dias
		StrSql += ",Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / " & Cl_FuncionesFecha.DiasEntreFechas(DatFechaI.DateTime.Date, DatFechaF.DateTime.Date, 0) & ") = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / " & Cl_FuncionesFecha.DiasEntreFechas(DatFechaI.DateTime.Date, DatFechaF.DateTime.Date, 0) & " End, 1) As Dias" & vbCrLf
		'Promedio
		StrSql += ",SaldoFF /Case When (Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / " & Cl_FuncionesFecha.DiasEntreFechas(DatFechaI.DateTime.Date, DatFechaF.DateTime.Date, 0) & ") = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / " & Cl_FuncionesFecha.DiasEntreFechas(DatFechaI.DateTime.Date, DatFechaF.DateTime.Date, 0) & " End, 1)) = 0 Then 1 Else Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / " & Cl_FuncionesFecha.DiasEntreFechas(DatFechaI.DateTime.Date, DatFechaF.DateTime.Date, 0) & ") = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / " & Cl_FuncionesFecha.DiasEntreFechas(DatFechaI.DateTime.Date, DatFechaF.DateTime.Date, 0) & " End, 1) End As Promedio" & vbCrLf
		'Requerimiento
		StrSql += ",isnull((Select  Sum(Case When (TblSaldoPedidos.IntSaldoFinal Is NULL) Then 1 Else TblSaldoPedidos.IntSaldoFinal End)" & vbCrLf
		StrSql += "FROM QrySaldoPedidos As TblSaldoPedidos " & vbCrLf
		StrSql += "INNER JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		StrSql += "INNER JOIN TblTerceros On TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
		StrSql += "INNER JOIN TblProductos On TblSaldoPedidos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		StrSql += "Where TblSaldoPedidos.IntEmpresa = TblDetalleDocumentos.IntEmpresa" & vbCrLf
		StrSql += "And TblSaldoPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		StrSql += "And TblSaldoPedidos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		StrSql += "And TblSaldoPedidos.DatVence <= GETDATE()" & vbCrLf
		StrSql += "And TblSaldoPedidos.StrProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
		StrSql += "And TblSaldoPedidos.IntBodega = TblDetalleDocumentos.IntBodega" & vbCrLf
		'StrSql += "GROUP BY TblSaldoPedidos.IntEmpresa" & vbCrLf
		'StrSql += ", TblProductos.StrIdProducto " & vbCrLf
		'StrSql += ", TblProductos.StrDescripcion" & vbCrLf
		StrSql += "),0) As Requerimiento" & vbCrLf
		'Comprar
		StrSql += ",(isnull((Select  Sum(Case When (TblSaldoPedidos.IntSaldoFinal Is NULL) Then 1 Else TblSaldoPedidos.IntSaldoFinal End) " & vbCrLf
		StrSql += "FROM QrySaldoPedidos As TblSaldoPedidos" & vbCrLf
		StrSql += "INNER JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		StrSql += "INNER JOIN TblTerceros On TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
		StrSql += "INNER JOIN TblProductos On TblSaldoPedidos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		StrSql += "Where TblSaldoPedidos.IntEmpresa = TblDetalleDocumentos.IntEmpresa" & vbCrLf
		StrSql += "And TblSaldoPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		StrSql += "And TblSaldoPedidos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		StrSql += "And TblSaldoPedidos.DatVence <= GETDATE()" & vbCrLf
		StrSql += "And TblSaldoPedidos.StrProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
		StrSql += "And TblSaldoPedidos.IntBodega = TblDetalleDocumentos.IntBodega" & vbCrLf
		'StrSql += "GROUP BY TblSaldoPedidos.IntEmpresa" & vbCrLf
		'StrSql += ", TblProductos.StrIdProducto " & vbCrLf
		'StrSql += ", TblProductos.StrDescripcion " & vbCrLf
		StrSql += " ),0)+((Select ISNULL( TRY_CAST(StrDescripcion As Decimal),0) from TblProdParametro5 where TblProdParametro5.StrIdPParametro=TblProductos.StrPParametro5) * SaldoFF /Case When (Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / 364) = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / 364 End, 1)) = 0 Then 1 Else Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / 364) = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / 364 End, 1) End)) As Comprar" & vbCrLf
		'OtrosCampos
		StrSql += ", TblBodegas.IntIdBodega  As Bodega" & vbCrLf
		StrSql += ", TblBodegas.StrBodega  As BodegaDes" & vbCrLf
		StrSql += ", TblDetalleDocumentos.IntBodega  As BodegaDet" & vbCrLf
		StrSql += ", TblProductos.StrIdProducto  As ProductoC" & vbCrLf
		StrSql += ", TblProductos.StrDescripcion  As ProductoNombre" & vbCrLf
		StrSql += ", TblProductosPpal.StrIdProducto As ProductoPpalC" & vbCrLf
		StrSql += ", TblProductosPpal.StrDescripcion As ProductoPpalNombre" & vbCrLf

		'-------------------------

		StrSql += ", TblClases.StrDescripcion As Clase" & vbCrLf
		StrSql += ", TblProductos.IntVigente As Estado" & vbCrLf
		StrSql += ",(Select IntMinimo from TblMaximoMinimo" & vbCrLf
		StrSql += "inner Join TblUbicaciones On TblMaximoMinimo.StrUbicacion = TblUbicaciones.StrIdUbicacion " & vbCrLf
		StrSql += "where StrProducto =TblProductos.StrIdProducto And IntBodega = TblBodegas.IntIdBodega And StrUbicacion = TblUbicaciones.StrIdUbicacion) As Minimo "
		StrSql += ", TblProductos.StrProveedor As Proveedor" & vbCrLf
		StrSql += ", Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) As Salida" & vbCrLf
		StrSql += ", TblTransacciones.IntidTransaccion As TransaccionC" & vbCrLf
		StrSql += ", TblTransacciones.StrDescripcion As Transaccion" & vbCrLf
		StrSql += ", TblLotes.Strlote As Lote" & vbCrLf
		StrSql += ", TblLotes.DatProduccion As LoteFecha" & vbCrLf
		StrSql += ", TblLotes.StrSKU As SKU" & vbCrLf
		StrSql += ", TblTallas.StrDescripcion As Talla" & vbCrLf
		StrSql += ", TblColores.StrDescripcion As Color" & vbCrLf
		StrSql += ", TblLineas.StrDescripcion As Linea" & vbCrLf
		StrSql += ", Tblproductos.StrParam3 As '" & Cl_VariablesGlobales.ProdDato3 & "'" & vbCrLf
		StrSql += ", TblGrupos.StrDescripcion As Grupo" & vbCrLf
		StrSql += ", TblprodParametro1.StrIdPParametro1 As '" & Cl_VariablesGlobales.ProdParametro1 & "Cod'" & vbCrLf
		StrSql += ", TblprodParametro1.StrDescripcion As '" & Cl_VariablesGlobales.ProdParametro1 & "'" & vbCrLf
		StrSql += ", TblprodParametro2.StrIdPParametro As '" & Cl_VariablesGlobales.ProdParametro2 & "Cod'" & vbCrLf
		StrSql += ", TblprodParametro2.StrDescripcion As '" & Cl_VariablesGlobales.ProdParametro2 & "'" & vbCrLf
		StrSql += ", TblprodParametro3.StrIdPParametro As '" & Cl_VariablesGlobales.ProdParametro3 & "Cod'" & vbCrLf
		StrSql += ", TblprodParametro3.StrDescripcion As '" & Cl_VariablesGlobales.ProdParametro3 & "'" & vbCrLf
		StrSql += ", TblprodParametro4.StrIdPParametro As '" & Cl_VariablesGlobales.ProdParametro4 & "Cod'" & vbCrLf
		StrSql += ", TblprodParametro4.StrDescripcion As '" & Cl_VariablesGlobales.ProdParametro4 & "'" & vbCrLf
		StrSql += ", TblprodParametro5.StrIdPParametro As '" & Cl_VariablesGlobales.ProdParametro5 & "Cod'" & vbCrLf
		StrSql += ", TblprodParametro5.StrDescripcion As '" & Cl_VariablesGlobales.ProdParametro5 & "'" & vbCrLf
		StrSql += ", TblprodParametro6.StrIdPParametro As '" & Cl_VariablesGlobales.ProdParametro6 & "Cod'" & vbCrLf
		StrSql += ", TblprodParametro6.StrDescripcion As '" & Cl_VariablesGlobales.ProdParametro6 & "'" & vbCrLf


		'Se agregan los campos al select dependiendo de los filtros seleccionados
		'StrSql += CamposFiltros() & vbCrLf

		StrSql += "FROM QryDetalleDocumentosCosto As TblDetalleDocumentos " & vbCrLf
		StrSql += "inner join TblDocumentos On TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento " & vbCrLf
		StrSql += "inner join QryK1" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK1  On TblDetalleDocumentos.IntEmpresa = QryK1.intEmpresa And TblDetalleDocumentos.StrProducto = QryK1.StrProducto " & vbCrLf
		StrSql += "And TblDetalleDocumentos.IntBodega = QryK1.intBodega" & vbCrLf
		StrSql += "inner join QryK2" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK2 On TblDetalleDocumentos.IntEmpresa = QryK2.intEmpresa And TblDetalleDocumentos.StrProducto = QryK2.StrProducto" & vbCrLf
		StrSql += "And TblDetalleDocumentos.IntBodega = QryK2.intBodega" & vbCrLf
		StrSql += "INNER JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		StrSql += "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		StrSql += "INNER JOIN TblBodegas On TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
		StrSql += "INNER JOIN TblEnsamble  On TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
		StrSql += "INNER JOIN TblProductos As TblProductosPpal On TblEnsamble.StrProductoPpal = TblProductosPpal.StrIdProducto" & vbCrLf

		'---------------------------------------

		StrSql += "LEFT JOIN TblClases On TblProductos.StrClase = TblClases.StrIdClase" & vbCrLf
		StrSql += "LEFT JOIN TblLineas On TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
		StrSql += "LEFT JOIN TblProdParametro5 On TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" & vbCrLf
		StrSql += "INNER JOIN TblLotes On TblDetalleDocumentos.StrProducto = TblLotes.StrProducto And TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
		StrSql += "LEFT JOIN TblTallas On TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla " & vbCrLf
		StrSql += "LEFT JOIN TblColores On TblDetalleDocumentos.StrColor = TblColores.StrIdColor" & vbCrLf
		StrSql += "INNER JOIN TblGrupos On TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
		StrSql += "LEFT JOIN TblTipos On TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
		StrSql += "Left Join TblProdParametro1 On TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1 " & vbCrLf
		StrSql += "Left Join TblProdParametro2 On TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro " & vbCrLf
		StrSql += "Left Join TblProdParametro3 On TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro " & vbCrLf
		StrSql += "Left Join TblProdParametro4 On TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro " & vbCrLf
		StrSql += "Left Join TblProdParametro6 On TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro " & vbCrLf


		'Se agregan las relaciones dependiendo de los filtros seleccionados
		'StrSql += PonerRelacion1()

		StrSql += "WHERE TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "And TblDocumentos.DatFecha >= '" & DatFechaI.DateTime.Date & "'" & vbCrLf
		StrSql += "And TblDocumentos.DatFecha <= '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		' StrSql += "And cast(left(TblDocumentos.DatFecha,11) As datetime) BETWEEN '" & DatFechaI.DateTime.Date & "' AND '" & DatFechaF.DateTime.Date & "'" & vbCrLf
		StrSql += "And TblProductos.intKardex = 1" & vbCrLf
		StrSql += "And (TblTransacciones.IntTipoTransaccion in (1,4,20) OR (TblTransacciones.IntProductoProduccion = 1 AND TblTransacciones.IntTipoTransaccion = 3) OR (TblTransacciones.IntTipoPedido = 4 AND TblTransacciones.IntTipoTransaccion = 3))" & vbCrLf
		'StrSql += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" & vbCrLf

		StrSql += "GROUP BY TblDetalleDocumentos.IntEmpresa" & vbCrLf
		StrSql += ", TblBodegas.IntIdBodega " & vbCrLf
		StrSql += ", TblBodegas.StrBodega  " & vbCrLf
		StrSql += ", TblDetalleDocumentos.IntBodega " & vbCrLf
		StrSql += ", TblProductos.StrIdProducto " & vbCrLf
		StrSql += ", TblProductos.StrDescripcion " & vbCrLf
		StrSql += ", TblProductos.StrOrden " & vbCrLf
		StrSql += ", SaldoFF " & vbCrLf
		StrSql += ", TblProductosPpal.StrIdProducto " & vbCrLf
		StrSql += ", TblProductosPpal.StrDescripcion " & vbCrLf
		StrSql += ", TblDetalleDocumentos.StrProducto " & vbCrLf
		StrSql += ", TblProductos.StrPParametro5 " & vbCrLf
		StrSql += ", TblProductos.StrParam3" & vbCrLf



		'------

		StrSql += ",  TblClases.StrIdClase " & vbCrLf
		StrSql += ", TblClases.StrDescripcion " & vbCrLf
		StrSql += ", TblColores.StrIdColor" & vbCrLf
		StrSql += ", TblColores.StrDescripcion " & vbCrLf
		StrSql += ", TblProductos.IntVigente" & vbCrLf
		StrSql += ", TblGrupos.StrIdGrupo" & vbCrLf
		StrSql += ", TblGrupos.StrDescripcion " & vbCrLf
		StrSql += ", TblLineas.StrIdLinea " & vbCrLf
		StrSql += ", TblLineas.StrDescripcion  " & vbCrLf
		StrSql += ", TblLotes.StrLote" & vbCrLf
		StrSql += ", Convert(varchar(10), TblLotes.DatVencimiento, 23)" & vbCrLf
		StrSql += ", TblLotes.DatProduccion " & vbCrLf
		StrSql += ", TblProductos.StrIdProducto , TblProductos.StrDescripcion" & vbCrLf
		StrSql += ", TblProductosPpal.StrIdProducto" & vbCrLf
		StrSql += ", TblProductos.StrProveedor" & vbCrLf
		StrSql += ", TblLotes.StrSKU " & vbCrLf
		StrSql += ", TblTallas.StrIdTalla " & vbCrLf
		StrSql += ", TblTallas.StrDescripcion " & vbCrLf
		StrSql += " , TblTipos.StrDescripcion" & vbCrLf
		StrSql += ", TblTransacciones.IntIdTransaccion" & vbCrLf
		StrSql += ", TblTransacciones.StrDescripcion " & vbCrLf
		StrSql += " , TblprodParametro1.StrIdPParametro1 " & vbCrLf
		StrSql += " , TblprodParametro1.StrDescripcion " & vbCrLf
		StrSql += " , TblprodParametro2.StrIdPParametro " & vbCrLf
		StrSql += " , TblprodParametro2.StrDescripcion " & vbCrLf
		StrSql += " , TblprodParametro3.StrIdPParametro " & vbCrLf
		StrSql += " , TblprodParametro3.StrDescripcion " & vbCrLf
		StrSql += " , TblprodParametro4.StrIdPParametro " & vbCrLf
		StrSql += " , TblprodParametro4.StrDescripcion " & vbCrLf
		StrSql += " , TblprodParametro5.StrIdPParametro " & vbCrLf
		StrSql += " , TblprodParametro5.StrDescripcion " & vbCrLf
		StrSql += " , TblprodParametro6.StrIdPParametro " & vbCrLf
		StrSql += " , TblprodParametro6.StrDescripcion " & vbCrLf



		'Se agregan campos al GROUP BY dependiendo de los filtros seleccionados
		'StrSql += Gruposfiltros() & vbCrLf

		Return StrSql
	End Function
	''' <summary>
	''' Obtiene los campos segun el filtro seleccionado
	''' </summary>
	''' <param name="Inmueble">Indica si en la consulta existe en campo Inmueble</param>
	''' <returns>String de la consulta</returns>
	''' <remarks></remarks>
	Private Function CamposFiltros(Optional ByVal Inmueble As Boolean = True) As String
		Dim Sql As String = ""

		If FilBarrio.BolFiltro Then
			Sql += ",TblBarrios.StrDescripcion As Barrio" & vbCrLf
		End If
		If FilBodega.BolFiltro Then
			Sql += ",TblBodegas.StrBodega As Bodega" & vbCrLf
		End If
		If FilCCosto.BolFiltro Then
			Sql += ",TblCCosto.StrDescripcion As CCosto" & vbCrLf
		End If
		If FilCCostoDet.BolFiltro Then
			Sql += ",TblCCostoDet.StrDescripcion As CCostoDet" & vbCrLf
		End If
		If FilCiudad.BolFiltro Then
			Sql += ",TblCiudades.StrDescripcion As Ciudad" & vbCrLf
		End If
		If FilCiudadDep.BolFiltro Then
			Sql += ",TblCiudadesDep.StrDescripcion As CiudadDep" & vbCrLf
		End If
		If FilCiudadDepDet.BolFiltro Then
			Sql += ",TblCiudadesDepDet.StrDescripcion As CiudadDepDet" & vbCrLf
		End If
		If FilClase.BolFiltro Then
			Sql += ",TblClases.StrDescripcion As Clase" & vbCrLf
		End If
		If FilClaseProducto.BolFiltro Then
			Sql += ",TblClasesProducto.StrDescripcion As ClaseProducto" & vbCrLf
		End If
		'If FilComprar.BolFiltro Then
		'    Sql += ",(isnull((Select  Sum(Case When (TblSaldoPedidos.IntSaldoFinal Is NULL) Then 1 Else TblSaldoPedidos.IntSaldoFinal End) " & vbCrLf
		'    Sql += "FROM QrySaldoPedidos As TblSaldoPedidos" & vbCrLf
		'    Sql += "INNER JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		'    Sql += "INNER JOIN TblTerceros On TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
		'    Sql += "INNER JOIN TblProductos On TblSaldoPedidos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		'    Sql += "Where TblSaldoPedidos.IntEmpresa = TblDetalleDocumentos.IntEmpresa" & vbCrLf
		'    Sql += "And TblSaldoPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		'    Sql += "And TblSaldoPedidos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		'    Sql += "And TblSaldoPedidos.DatVence <= GETDATE()" & vbCrLf
		'    Sql += "And TblSaldoPedidos.StrProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
		'    Sql += "And TblSaldoPedidos.IntBodega = TblDetalleDocumentos.IntBodega" & vbCrLf
		'    Sql += "GROUP BY TblSaldoPedidos.IntEmpresa" & vbCrLf
		'    Sql += ", TblProductos.StrIdProducto " & vbCrLf
		'    Sql += ", TblProductos.StrDescripcion),0)+((Select ISNULL( TRY_CAST(StrDescripcion As Decimal),0) from TblProdParametro5 where TblProdParametro5.StrIdPParametro=TblProductos.StrPParametro5) * SaldoFF /Case When (Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / 364) = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / 364 End, 1)) = 0 Then 1 Else Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / 364) = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / 364 End, 1) End)) As Comprar" & vbCrLf
		'End If
		If FilDependencia.BolFiltro Then
			Sql += ",TblVinculados.StrNombre As Dependencia" & vbCrLf
		End If
		If FilDependenciaDet.BolFiltro Then
			Sql += ",TblVinculadosDet.StrNombre As DependenciaDet" & vbCrLf
		End If
		'If FilDias.BolFiltro Then
		'    Sql += ",Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / " & Cl_FuncionesFecha.DiasEntreFechas(DatFechaI.DateTime.Date, DatFechaF.DateTime.Date, 0) & ") = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / " & Cl_FuncionesFecha.DiasEntreFechas(DatFechaI.DateTime.Date, DatFechaF.DateTime.Date, 0) & " End, 1) As Dias" & vbCrLf
		'End If
		If FilDocPago.BolFiltro Then
			Sql += ",TblDocPagos.IntRecibo As DocPago" & vbCrLf
		End If
		If FilEmpleado.BolFiltro Then
			Sql += ",TblEmpleados.StrNombre As Empleado" & vbCrLf
		End If
		If FilEstado.BolFiltro Then
			Sql += ",TblProductos.IntVigente As Estado" & vbCrLf
		End If
		If FilFechaDoc.BolFiltro Then
			Sql += ",TblDocumentos.DatFecha As FechaDoc" & vbCrLf
		End If
		If FilFechaDocPago.BolFiltro Then
			Sql += ",TblDocPagos.DatFecha As FechaDocPago" & vbCrLf
		End If
		If FilFormaPago.BolFiltro Then
			Sql += ",TblFormasdePago.StrDescripcion As FormaPago" & vbCrLf
		End If
		If FilMinimo.BolFiltro Then
			Sql += ",(Select IntMinimo from TblMaximoMinimo" & vbCrLf
			Sql += "inner Join TblUbicaciones On TblMaximoMinimo.StrUbicacion = TblUbicaciones.StrIdUbicacion " & vbCrLf
			Sql += "where StrProducto =TblProductos.StrIdProducto And IntBodega = TblBodegas.IntIdBodega And StrUbicacion = TblUbicaciones.StrIdUbicacion) As Minimo " & vbCrLf
		End If
		If FilProducto.BolFiltro Then
			Sql += ",TblProductos.StrDescripcion As Producto" & vbCrLf
		End If
		If FilProductoPpal.BolFiltro Then
			Sql += ",TblProductosPpal.StrIdProducto As ProductoPpal" & vbCrLf
		End If
		If FilProductoC.BolFiltro Then
			Sql += ",TblProductos.StrIdProducto As ProductoC" & vbCrLf
		End If
		'If FilPromedio.BolFiltro Then
		'    Sql += ",SaldoFF /Case When (Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / 364) = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / 364 End, 1)) = 0 Then 1 Else Round( SaldoFF / Case When (Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) / 364) = 0 Then 1 Else Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 1 End) / 364 End, 1) End As Promedio" & vbCrLf
		'End If
		If FilProveedor.BolFiltro Then
			Sql += ",TblProductos.StrProveedor As Proveedor" & vbCrLf
		End If
		If FilReferencia.BolFiltro Then
			Sql += ",TblReferencias.StrDescripcion As Referencia" & vbCrLf
		End If
		'If FilRequerimiento.BolFiltro Then
		'    Sql += ",isnull((Select  Sum(Case When (TblSaldoPedidos.IntSaldoFinal Is NULL) Then 1 Else TblSaldoPedidos.IntSaldoFinal End)" & vbCrLf
		'    Sql += "FROM QrySaldoPedidos As TblSaldoPedidos " & vbCrLf
		'    Sql += "INNER JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		'    Sql += "INNER JOIN TblTerceros On TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
		'    Sql += "INNER JOIN TblProductos On TblSaldoPedidos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		'    Sql += "Where TblSaldoPedidos.IntEmpresa = TblDetalleDocumentos.IntEmpresa" & vbCrLf
		'    Sql += "And TblSaldoPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		'    Sql += "And TblSaldoPedidos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		'    Sql += "And TblSaldoPedidos.DatVence <= GETDATE()" & vbCrLf
		'    Sql += "And TblSaldoPedidos.StrProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
		'    Sql += "And TblSaldoPedidos.IntBodega = TblDetalleDocumentos.IntBodega" & vbCrLf
		'    Sql += "GROUP BY TblSaldoPedidos.IntEmpresa" & vbCrLf
		'    Sql += ", TblProductos.StrIdProducto " & vbCrLf
		'    Sql += ", TblProductos.StrDescripcion),0) As Requerimiento" & vbCrLf
		'End If
		'If FilSaldoFinal.BolFiltro Then
		'    Sql += ",(Case ROW_NUMBER() OVER (PARTITION BY TblDetalleDocumentos.IntEmpresa" & vbCrLf
		'    Sql += ", TblBodegas.IntIdBodega " & vbCrLf
		'    Sql += ", TblBodegas.StrBodega  " & vbCrLf
		'    Sql += ", TblDetalleDocumentos.IntBodega " & vbCrLf
		'    Sql += ", TblProductos.StrIdProducto  " & vbCrLf
		'    Sql += ", TblProductos.StrDescripcion  " & vbCrLf
		'    Sql += "ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 Then Max(QryK2.SaldoFF)  Else 0 End) As SaldoFinal " & vbCrLf
		'End If
		If FilSalida.BolFiltro Then
			Sql += ",Sum(Case When (TblTransacciones.intTipoTransaccion = 20 Or TblTransacciones.intTipoTransaccion = 4) Then TblDetalleDocumentos.IntCantidad  Else 0 End) As Salida" & vbCrLf
		End If
		If FilSector.BolFiltro Then
			Sql += ",TblSectores.StrDescripcion As Sector" & vbCrLf
		End If
		If FilSubCCosto.BolFiltro Then
			Sql += ",TblSubCCosto.StrDescripcion As SubCCosto" & vbCrLf
		End If
		If FilSubCCostoDet.BolFiltro Then
			Sql += ",TblSubCCostoDet.StrDescripcion As SubCCostoDet" & vbCrLf
		End If
		If FilSupervisor.BolFiltro Then
			Sql += ",TblSupervisores.StrNombre As Supervisor" & vbCrLf
		End If
		If FilSucursal.BolFiltro Then
			Sql += ",TblSucursales.StrDescripcion As Sucursal" & vbCrLf
		End If
		If FilSucursalDet.BolFiltro Then
			Sql += ",TblSucursalesDet.StrDescripcion As SucursalDet" & vbCrLf
		End If
		If FilTercero.BolFiltro Then
			Sql += ",TblTerceros.StrIdTercero As TerceroId" & vbCrLf
			Sql += ",TblTerceros.StrNombre As Tercero" & vbCrLf
		End If
		If FilTerceroAux.BolFiltro Then
			Sql += ",TblTercerosAux.StrNombre As TerceroAux" & vbCrLf
		End If
		If FilTipoTercero.BolFiltro Then
			Sql += ",TblTiposTercero.StrDescripcion As TipoTercero" & vbCrLf
		End If
		If FilTransaccion.BolFiltro Then
			Sql += ",TblTransacciones.IntidTransaccion As TransaccionC" & vbCrLf
			Sql += ",TblTransacciones.StrDescripcion As Transaccion" & vbCrLf
		End If
		If Len(Cl_VariablesGlobales.TerParametro1) > 0 Then
			If FilTerParametro1.BolFiltro Then
				Sql += ",TblTerParametro1.StrDescripcion As " & Cl_VariablesGlobales.TerParametro1 & vbCrLf
			End If
		End If
		If Len(Cl_VariablesGlobales.TerParametro2) > 0 Then
			If FilTerParametro2.BolFiltro Then
				Sql += ",TblTerParametro2.StrDescripcion As " & Cl_VariablesGlobales.TerParametro2 & vbCrLf
			End If
		End If
		If FilVendedor.BolFiltro Then
			Sql += ",TblVendedores.StrNombre As Vendedor" & vbCrLf
		End If
		If FilVendedorDet.BolFiltro Then
			Sql += ",TblVendedoresDet.StrNombre As VendedorDet" & vbCrLf
		End If
		If FilZona.BolFiltro Then
			Sql += ",TblZonas.StrDescripcion As Zona" & vbCrLf
		End If
		If FilZonaDep.BolFiltro Then
			Sql += ",TblZonasDep.StrDescripcion As ZonaDep" & vbCrLf
		End If
		If FilZonaDepDet.BolFiltro Then
			Sql += ",TblZonasDepDet.StrDescripcion As ZonaDepDet" & vbCrLf
		End If

		If FilIdLinea.BolFiltro Then
			Sql += ",Linea As IdLinea" & vbCrLf
		End If
		If FilLote.BolFiltro Then
			Sql += ",TblLotes.Strlote As " & Cl_VariablesGlobales.DesLote & vbCrLf
		End If
		If FilLoteFecha.BolFiltro Then
			Sql += ",TblLotes.DatProduccion As LoteFecha" & vbCrLf
		End If
		If FilUbicLote.BolFiltro Then
			Sql += ",TblLotes.StrUbicacion As Ubic_Lote" & vbCrLf
		End If
		If FilSKU.BolFiltro Then
			Sql += ",TblLotes.StrSKU As SKU" & vbCrLf
		End If

		If FilLoteVence.BolFiltro Then
			Sql += ",Convert(varchar(10), TblLotes.DatVencimiento, 23)As LoteVencimiento" & vbCrLf
		End If

		If FilTalla.BolFiltro Then
			Sql += ",TblTallas.StrDescripcion As " & Cl_VariablesGlobales.DesTalla & vbCrLf
		End If

		If FilColor.BolFiltro Then
			Sql += ",TblColores.StrDescripcion As " & Cl_VariablesGlobales.DesColor & vbCrLf
		End If

		Select Case CboConsulta.Text
			Case "Saldos"
				If FilDescripcion.BolFiltro Then
					Sql += ",TblPlanContable.StrDescripcion As Descripcion" & vbCrLf
				End If
			Case "Indicadores1"

			Case Else
				If FilDescripcion.BolFiltro Then
					Sql += ",Descripcion" & vbCrLf
				End If
		End Select

		'    If FilNivel.BolFiltro Then
		'Sql += ",Len(Linea) As Nivel" & vbCrLf
		'End If
		If FilLinea.BolFiltro Then
			Sql += ",TblLineas.StrDescripcion As Linea" & vbCrLf
		End If

		If FilProdParametro1.BolFiltro Then
			Sql += ",TblprodParametro1.StrIdPParametro1 As " & Cl_VariablesGlobales.ProdParametro1 & "Cod" & vbCrLf
			Sql += ",TblprodParametro1.StrDescripcion As " & Cl_VariablesGlobales.ProdParametro1 & vbCrLf
		End If

		If FilProdParametro2.BolFiltro Then
			Sql += ",TblprodParametro2.StrIdPParametro As " & Cl_VariablesGlobales.ProdParametro2 & "Cod" & vbCrLf
			Sql += ",TblprodParametro2.StrDescripcion As " & Cl_VariablesGlobales.ProdParametro2 & vbCrLf
		End If
		If FilProdParametro3.BolFiltro Then
			Sql += ",TblprodParametro3.StrIdPParametro As " & Cl_VariablesGlobales.ProdParametro3 & "Cod" & vbCrLf
			Sql += ",TblprodParametro3.StrDescripcion As " & Cl_VariablesGlobales.ProdParametro3 & vbCrLf
		End If
		If FilProdParametro4.BolFiltro Then
			Sql += ",TblprodParametro4.StrIdPParametro As " & Cl_VariablesGlobales.ProdParametro4 & "Cod" & vbCrLf
			Sql += ",TblprodParametro4.StrDescripcion As " & Cl_VariablesGlobales.ProdParametro4 & vbCrLf
		End If

		If FilProdParametro5.BolFiltro Then
			Sql += ",TblprodParametro5.StrIdPParametro As " & Cl_VariablesGlobales.ProdParametro5 & "Cod" & vbCrLf
			Sql += ",TblprodParametro5.StrDescripcion As " & Cl_VariablesGlobales.ProdParametro5 & vbCrLf
		End If
		If FilProdParametro6.BolFiltro Then
			Sql += ",TblprodParametro6.StrIdPParametro As " & Cl_VariablesGlobales.ProdParametro6 & "Cod" & vbCrLf
			Sql += ",TblprodParametro6.StrDescripcion As " & Cl_VariablesGlobales.ProdParametro6 & vbCrLf
		End If
		If FilProdDato3.BolFiltro Then
			Sql += ",Tblproductos.StrParam3 As " & Cl_VariablesGlobales.ProdDato3 & vbCrLf
		End If
		If FilGrupo.BolFiltro Then
			Sql += ",TblGrupos.StrDescripcion As Grupo" & vbCrLf
		End If
		If FilTipo.BolFiltro Then
			Sql += ",TblTipos.StrDescripcion As Tipo" & vbCrLf
		End If

		If FilEvaluacion.BolFiltro Then
			Sql += ",TblEValuacion.StrEvaluacion As Evaluacion" & vbCrLf
		End If

		If FilAnimal1.BolFiltro Then
			'Sql += ",TblAnimales.Nombre As Animal" & vbCrLf
			Sql += ",TblAnimales.IdAnimal As Animal" & vbCrLf
		End If
		If FilIndicador.BolFiltro Then
			'Sql += ",TblVariables.IntIdVariable As Variable" & vbCrLf
			Sql += ",TblVariables.StrDescripcion As Indicador" & vbCrLf
		End If
		If FilArea.BolFiltro Then
			Sql += ",TblAreas.StrDescripcion As Area" & vbCrLf
		End If
		If FilInmueble.BolFiltro And Inmueble = True Then
			Sql += ",TblLocales.StrDescripcion As Inmueble" & vbCrLf
		ElseIf FilInmueble.BolFiltro And Inmueble = False Then
			Sql += ",'' as Inmueble" & vbCrLf
		End If
		If FilInmuebleC.BolFiltro And Inmueble = True Then
			Sql += ",Locales.StrIdLocal as InmuebleC" & vbCrLf
		ElseIf FilInmuebleC.BolFiltro And Inmueble = False Then
			Sql += ",'' as InmuebleC" & vbCrLf
		End If

		If FilSaldoInv.BolFiltro Then
			Sql += ",TblSaldos.IntCantidadFinal AS SaldoInv" & vbCrLf
		End If

		If FilPrecio1.BolFiltro Then
			Sql += ",TblProductos.IntPrecio1 as Precio1" & vbCrLf
		End If

		If FilFechaVenceDoc.BolFiltro Then
			If Inmueble = True Then
				Sql += ",TblDocumentos.DatVencimiento as FechaVenceDoc" & vbCrLf
			Else
				Sql += ",0 as FecVencimiento" & vbCrLf
			End If
		End If

		If FilPrecio1.BolFiltro Then
			Sql += ",TblIvas.StrDescripcion as TarifaIva" & vbCrLf
		End If

		'If FilPago.BolFiltro Then
		'    Sql += ",TblDetallePagos.IntPago As Pago" & vbCrLf
		'End If
		Return Sql
	End Function

	Private Function Gruposfiltros() As String
		Dim Sql As String = ""
		If FilCCosto.BolFiltro Then
			Sql += ",TblCCosto.StrDescripcion " & vbCrLf
		End If
		If FilBodega.BolFiltro Then
			Sql += ",TblBodegas.StrBodega " & vbCrLf
		End If
		If FilCiudad.BolFiltro Then
			Sql += ",TblCiudades.StrDescripcion" & vbCrLf
		End If
		If FilClase.BolFiltro Then
			Sql += ", TblClases.StrIdClase " & vbCrLf
			Sql += ", TblClases.StrDescripcion " & vbCrLf
		End If
		If FilColor.BolFiltro Then
			Sql += ",TblColores.StrIdColor " & vbCrLf
			Sql += ",TblColores.StrDescripcion " & vbCrLf
		End If
		If FilDependencia.BolFiltro Then
			Sql += ",TblVinculados.StrNombre " & vbCrLf
		End If
		If FilDocPago.BolFiltro Then
			Sql += ",TblDocPagos.IntRecibo" & vbCrLf
		End If
		If FilFechaDoc.BolFiltro Then
			Sql += ",TblDocumentos.DatFecha" & vbCrLf
		End If
		If FilEstado.BolFiltro Then
			Sql += ",TblProductos.IntVigente" & vbCrLf
		End If
		If FilFechaDocPago.BolFiltro Then
			Sql += ",TblDocPagos.DatFecha" & vbCrLf
		End If
		If FilGrupo.BolFiltro Then
			Sql += ", TblGrupos.StrIdGrupo  " & vbCrLf
			Sql += ", TblGrupos.StrDescripcion " & vbCrLf
		End If
		If FilLinea.BolFiltro Then
			Sql += ", TblLineas.StrIdLinea " & vbCrLf
			Sql += ", TblLineas.StrDescripcion " & vbCrLf
		End If
		If FilLote.BolFiltro Then
			Sql += ",TblLotes.StrLote " & vbCrLf
		End If
		If FilLote.BolFiltro Then
			Sql += ",TblLotes.StrLote " & vbCrLf
			Sql += ",Convert(varchar(10), TblLotes.DatVencimiento, 23)" & vbCrLf
		End If
		If FilLoteFecha.BolFiltro Then
			Sql += ",TblLotes.DatProduccion " & vbCrLf
		End If
		'If FilMinimo.BolFiltro Then
		'    Sql += ",TblMaximoMinimo.IntMinimo " & vbCrLf
		'End If

		If FilPago.BolFiltro Then
			Sql += ",TblDetallePagos.IntPago" & vbCrLf
		End If
		If FilProducto.BolFiltro Then
			Sql += ", TblProductos.StrIdProducto , TblProductos.StrDescripcion" & vbCrLf
		End If
		If FilProductoPpal.BolFiltro Then
			Sql += ", TblProductosPpal.StrIdProducto" & vbCrLf
		End If
		If FilProveedor.BolFiltro Then
			Sql += ", TblProductos.StrProveedor" & vbCrLf
		End If
		If FilSKU.BolFiltro Then
			Sql += ",TblLotes.StrSKU " & vbCrLf
		End If
		If FilSubCCosto.BolFiltro Then
			Sql += ",TblSubCCosto.StrDescripcion " & vbCrLf
		End If
		If FilSucursal.BolFiltro Then
			Sql += ",TblSucursales.StrDescripcion " & vbCrLf
		End If
		If FilTalla.BolFiltro Then
			Sql += ",TblTallas.StrIdTalla " & vbCrLf
			Sql += ",TblTallas.StrDescripcion " & vbCrLf
		End If
		If FilTercero.BolFiltro Then
			Sql += ",TblTerceros.StrIdTercero" & vbCrLf
			Sql += ",TblTerceros.StrNombre " & vbCrLf
		End If
		If FilTipo.BolFiltro Then
			Sql += ",TblTipos.StrDescripcion" & vbCrLf
		End If
		If FilTransaccion.BolFiltro Then
			Sql += ",TblTransacciones.IntIdTransaccion" & vbCrLf
			Sql += ",TblTransacciones.StrDescripcion " & vbCrLf
		End If
		If FilPrecio1.BolFiltro Then
			Sql += ", TblProductos.IntPrecio1" & vbCrLf
		End If
		If FilTerceroAux.BolFiltro Then
			Sql += ",TblTercerosAux.StrNombre" & vbCrLf
		End If
		'Parametros
		If FilCodProdParametro1.BolFiltro Or FilProdParametro1.BolFiltro Then
			Sql += ", TblprodParametro1.StrIdPParametro1 " & vbCrLf
			Sql += ", TblprodParametro1.StrDescripcion " & vbCrLf
		End If
		If FilCodProdParametro2.BolFiltro Or FilProdParametro2.BolFiltro Then
			Sql += ", TblprodParametro2.StrIdPParametro " & vbCrLf
			Sql += ", TblprodParametro2.StrDescripcion " & vbCrLf
		End If
		If FilCodProdParametro3.BolFiltro Or FilProdParametro3.BolFiltro Then
			Sql += ", TblprodParametro3.StrIdPParametro " & vbCrLf
			Sql += ", TblprodParametro3.StrDescripcion " & vbCrLf
		End If
		If FilCodProdParametro4.BolFiltro Or FilProdParametro4.BolFiltro Then
			Sql += ", TblprodParametro4.StrIdPParametro " & vbCrLf
			Sql += ", TblprodParametro4.StrDescripcion " & vbCrLf
		End If
		If FilCodProdParametro5.BolFiltro Or FilProdParametro5.BolFiltro Then
			Sql += ", TblprodParametro5.StrIdPParametro " & vbCrLf
			Sql += ", TblprodParametro5.StrDescripcion " & vbCrLf
		End If
		If FilCodProdParametro6.BolFiltro Or FilProdParametro6.BolFiltro Then
			Sql += ", TblprodParametro6.StrIdPParametro " & vbCrLf
			Sql += ", TblprodParametro6.StrDescripcion " & vbCrLf
		End If
		If FilProdDato3.BolFiltro Then
			Sql += ", Tblproductos.StrParam3 " & vbCrLf
		End If
		If FilTarifaIva.BolFiltro Then
			Sql += ", TblIvas.StrDescripcion as TarifaIva " & vbCrLf
		End If
		If FilUbicLote.BolFiltro Then
			Sql += ",TblLotes.StrUbicacion " & vbCrLf
		End If

		Return Sql
	End Function
	Private Function Variablesfiltros() As String
		Dim Sql As String = ""
		If FilCCosto.BolFiltro Then
			Sql += "DECLARE @CCosto AS nvarchar(400) " & vbCrLf
		End If
		If FilCiudad.BolFiltro Then
			Sql += "DECLARE @Ciudad AS nvarchar(400)" & vbCrLf
		End If
		If FilDependencia.BolFiltro Then
			Sql += "DECLARE @Dependencia AS nvarchar(400) " & vbCrLf
		End If
		If FilDocPago.BolFiltro Then
			Sql += "DECLARE @DocPago AS int" & vbCrLf
		End If
		If FilFechaDoc.BolFiltro Then
			Sql += "DECLARE @FechaDoc AS datetime" & vbCrLf
		End If
		If FilFechaDocPago.BolFiltro Then
			Sql += "DECLARE @FechaDocPago AS datetime" & vbCrLf
		End If
		If FilProducto.BolFiltro Then
			Sql += "DECLARE @Producto AS nvarchar(400)" & vbCrLf
			Sql += "DECLARE @ProductoNombre AS nvarchar(400)" & vbCrLf
		End If
		If FilSubCCosto.BolFiltro Then
			Sql += "DECLARE @SubCCosto AS nvarchar(400) " & vbCrLf
		End If
		If FilSucursal.BolFiltro Then
			Sql += "DECLARE @Sucursal AS nvarchar(400) " & vbCrLf
		End If
		If FilTercero.BolFiltro Then
			Sql += "DECLARE @TerceroId AS nvarchar(400)" & vbCrLf
			Sql += "DECLARE @Tercero AS nvarchar(400)" & vbCrLf
		End If
		If FilTerceroAux.BolFiltro Then
			Sql += "DECLARE @TerceroAux AS nvarchar(400)" & vbCrLf
		End If
		'If FilTransaccion.BolFiltro Then
		'    Sql += "DECLARE @TransaccionC AS nvarchar(400) " & vbCrLf
		'    Sql += "DECLARE @Transaccion AS nvarchar(400) " & vbCrLf
		'End If
		'If FilPago.BolFiltro Then
		'    Sql += "DECLARE @Pago AS decimal" & vbCrLf
		'End If
		Return Sql
	End Function
	Private Function Parametrosfiltros() As String
		Dim Sql As String = ""
		If FilCCosto.BolFiltro Then
			Sql += ",@CCosto" & vbCrLf
		End If
		If FilCiudad.BolFiltro Then
			Sql += ",@Ciudad" & vbCrLf
		End If
		If FilDependencia.BolFiltro Then
			Sql += ",@Dependencia" & vbCrLf
		End If
		If FilDocPago.BolFiltro Then
			Sql += ",@DocPago" & vbCrLf
		End If
		If FilFechaDoc.BolFiltro Then
			Sql += ",@FechaDoc" & vbCrLf
		End If
		If FilFechaDocPago.BolFiltro Then
			Sql += ",@FechaDocPago" & vbCrLf
		End If
		If FilProducto.BolFiltro Then
			Sql += ",@Producto" & vbCrLf
			Sql += ",@ProductoNombre" & vbCrLf
		End If
		If FilSubCCosto.BolFiltro Then
			Sql += ",@SubCCosto" & vbCrLf
		End If
		If FilSucursal.BolFiltro Then
			Sql += ",@Sucursal" & vbCrLf
		End If
		If FilTercero.BolFiltro Then
			Sql += ",@TerceroId" & vbCrLf
			Sql += ",@Tercero" & vbCrLf
		End If
		If FilTerceroAux.BolFiltro Then
			Sql += ",@TerceroAux" & vbCrLf
		End If
		'If FilTransaccion.BolFiltro Then
		'    Sql += ",@TransaccionC" & vbCrLf
		'    Sql += ",@Transaccion" & vbCrLf
		'End If
		'If FilPago.BolFiltro Then
		'    Sql += ",@Pago" & vbCrLf
		'End If
		Return Sql
	End Function
	Private Function Insertfiltros() As String
		Dim Sql As String = ""
		If FilCCosto.BolFiltro Then
			Sql += ",[CCosto]" & vbCrLf
		End If
		If FilCiudad.BolFiltro Then
			Sql += ",[Ciudad]" & vbCrLf
		End If
		If FilDependencia.BolFiltro Then
			Sql += ",[Dependencia]" & vbCrLf
		End If
		If FilDocPago.BolFiltro Then
			Sql += ",[DocPago]" & vbCrLf
		End If
		If FilFechaDoc.BolFiltro Then
			Sql += ",[FechaDoc]" & vbCrLf
		End If
		If FilFechaDocPago.BolFiltro Then
			Sql += ",[FechaDocPago]" & vbCrLf
		End If
		If FilProducto.BolFiltro Then
			Sql += ",[Producto]" & vbCrLf
			Sql += ",[ProductoNombre]" & vbCrLf
		End If
		If FilSubCCosto.BolFiltro Then
			Sql += ",[SubCCosto]" & vbCrLf
		End If
		If FilSucursal.BolFiltro Then
			Sql += ",[Sucursal]" & vbCrLf
		End If
		If FilTercero.BolFiltro Then
			Sql += ",[TerceroId]" & vbCrLf
			Sql += ",[Tercero]" & vbCrLf
		End If
		If FilTerceroAux.BolFiltro Then
			Sql += ",[TerceroAux]" & vbCrLf
		End If
		'If FilTransaccion.BolFiltro Then
		'    Sql += ",[TransaccionC]" & vbCrLf
		'    Sql += ",[Transaccion]" & vbCrLf
		'End If
		Return Sql
	End Function
	Private Sub IniciaFiltros()
		FilBodega.BolFiltro = False
		FilCiudad.BolFiltro = False
		FilSector.BolFiltro = False
		FilBarrio.BolFiltro = False
		FilCiudadDep.BolFiltro = False
		FilCiudadDepDet.BolFiltro = False
		FilClase.BolFiltro = False
		FilClaseProducto.BolFiltro = False
		FilCuenta.BolFiltro = False
		FilDescripcion.BolFiltro = False
		FilGrupo.BolFiltro = False
		FilIdLinea.BolFiltro = False
		FilProdParametro1.BolFiltro = False
		FilProdParametro2.BolFiltro = False
		FilProdParametro3.BolFiltro = False
		FilProdParametro4.BolFiltro = False
		FilProdParametro5.BolFiltro = False
		FilProdParametro6.BolFiltro = False
		FilLinea.BolFiltro = False
		FilNivel.BolFiltro = False
		FilProducto.BolFiltro = False
		FilProductoC.BolFiltro = False
		FilProductoPpal.BolFiltro = False
		FilLote.BolFiltro = False
		FilLoteFecha.BolFiltro = False
		FilUbicLote.BolFiltro = False
		FilLoteVence.BolFiltro = False
		FilTalla.BolFiltro = False
		FilColor.BolFiltro = False
		FilSucursal.BolFiltro = False
		FilSucursalDet.BolFiltro = False
		FilCCosto.BolFiltro = False
		FilCCostoDet.BolFiltro = False
		FilSubCCosto.BolFiltro = False
		FilSubCCostoDet.BolFiltro = False
		FilReferencia.BolFiltro = False
		FilFechaVenceDoc.BolFiltro = False
		FilFechaDoc.BolFiltro = False
		FilFechaDocPago.BolFiltro = False

		FilTercero.BolFiltro = False
		FilTerceroAux.BolFiltro = False
		FilTerParametro1.BolFiltro = False
		FilTerParametro2.BolFiltro = False
		FilTipo.BolFiltro = False
		FilTipoTercero.BolFiltro = False
		FilTransaccion.BolFiltro = False
		FilFormaPago.BolFiltro = False
		FilVendedor.BolFiltro = False
		FilSupervisor.BolFiltro = False
		FilVendedorDet.BolFiltro = False
		FilDependencia.BolFiltro = False
		FilDependenciaDet.BolFiltro = False
		FilZona.BolFiltro = False
		FilZonaDep.BolFiltro = False
		FilZonaDepDet.BolFiltro = False

		FilEmpleado.BolFiltro = False
		FilEvaluacion.BolFiltro = False

		FilPrecio1.BolFiltro = False

		FilAnimal1.BolFiltro = False
		FilIndicador.BolFiltro = False
		FilArea.BolFiltro = False
		FilInmueble.BolFiltro = False
		FilInmuebleC.BolFiltro = False
		FilSaldoInv.BolFiltro = False

		FilPago.BolFiltro = False
		FilDocPago.BolFiltro = False

		FilEstado.BolFiltro = False
		FilProveedor.BolFiltro = False
		FilSKU.BolFiltro = False
		FilTarifaIva.BolFiltro = False
		FilUbicacionInv.BolFiltro = False
		FilSalida.BolFiltro = False
		FilSaldoFinal.BolFiltro = False
		FilDias.BolFiltro = False
		FilPromedio.BolFiltro = False
		FilRequerimiento.BolFiltro = False
		FilComprar.BolFiltro = False
		FilMinimo.BolFiltro = False
		FilProdDato3.BolFiltro = False
	End Sub
	Private Function PonerRelacion1() As String
		Dim Sql As String = ""
		If FilTransaccion.BolFiltro Then
			Sql += FilTransaccion.StrRelacion1
		End If
		If FilFormaPago.BolFiltro Then
			Sql += FilFormaPago.StrRelacion1
		End If
		If FilTercero.BolFiltro Then
			Sql += FilTercero.StrRelacion1
		End If
		If FilTerceroAux.BolFiltro Then
			Sql += FilTerceroAux.StrRelacion1
		End If
		If FilEmpleado.BolFiltro Then
			Sql += FilEmpleado.StrRelacion1
		End If
		If FilTipoTercero.BolFiltro Then
			Sql += FilTipoTercero.StrRelacion1
		End If
		If FilTerParametro1.BolFiltro Then
			Sql += FilTerParametro1.StrRelacion1
		End If
		If FilTerParametro2.BolFiltro Then
			Sql += FilTerParametro2.StrRelacion1
		End If
		If FilCiudad.BolFiltro Then
			Sql += FilCiudad.StrRelacion1
		End If
		If FilSector.BolFiltro Then
			Sql += FilSector.StrRelacion1
		End If
		If FilBarrio.BolFiltro Then
			Sql += FilBarrio.StrRelacion1
		End If
		If FilZona.BolFiltro Then
			Sql += FilZona.StrRelacion1
		End If

		If FilVendedor.BolFiltro Then
			Sql += FilVendedor.StrRelacion1
		End If
		If FilSupervisor.BolFiltro Then
			Sql += FilSupervisor.StrRelacion1
		End If
		If FilVendedorDet.BolFiltro Then
			Sql += FilVendedorDet.StrRelacion1
		End If
		If FilDependencia.BolFiltro Then
			Sql += FilDependencia.StrRelacion1
		End If
		If FilCiudadDep.BolFiltro Then
			Sql += FilCiudadDep.StrRelacion1
		End If
		If FilZonaDep.BolFiltro Then
			Sql += FilZonaDep.StrRelacion1
		End If
		If FilProducto.BolFiltro Then
			Sql += FilProducto.StrRelacion1
		End If
		If FilProductoPpal.BolFiltro Then
			Sql += FilProductoPpal.StrRelacion1
		End If
		If FilBodega.BolFiltro Then
			Sql += FilBodega.StrRelacion1
		End If
		If FilMinimo.BolFiltro Then
			Sql += FilMinimo.StrRelacion1
		End If
		If FilDependenciaDet.BolFiltro Then
			Sql += FilDependenciaDet.StrRelacion1
		End If
		If FilCiudadDepDet.BolFiltro Then
			Sql += FilCiudadDepDet.StrRelacion1
		End If
		If FilZonaDepDet.BolFiltro Then
			Sql += FilZonaDepDet.StrRelacion1
		End If
		If FilClase.BolFiltro Then
			Sql += FilClase.StrRelacion1
		End If
		If FilClaseProducto.BolFiltro Then
			Sql += FilClaseProducto.StrRelacion1
		End If
		If FilSucursal.BolFiltro Then
			Sql += FilSucursal.StrRelacion1
		End If
		If FilSucursalDet.BolFiltro Then
			Sql += FilSucursalDet.StrRelacion1
		End If
		If FilCCosto.BolFiltro Then
			Sql += FilCCosto.StrRelacion1
		End If
		If FilCCostoDet.BolFiltro Then
			Sql += FilCCostoDet.StrRelacion1
		End If
		If FilSubCCosto.BolFiltro Then
			Sql += FilSubCCosto.StrRelacion1
		End If
		If FilSubCCostoDet.BolFiltro Then
			Sql += FilSubCCostoDet.StrRelacion1
		End If
		If FilReferencia.BolFiltro Then
			Sql += FilReferencia.StrRelacion1
		End If

		If FilLinea.BolFiltro Then
			Sql += FilLinea.StrRelacion1
		End If
		If FilProdParametro1.BolFiltro Then
			Sql += FilProdParametro1.StrRelacion1
		End If
		If FilProdParametro2.BolFiltro Then
			Sql += FilProdParametro2.StrRelacion1
		End If
		If FilProdParametro3.BolFiltro Then
			Sql += FilProdParametro3.StrRelacion1
		End If
		If FilProdParametro4.BolFiltro Then
			Sql += FilProdParametro4.StrRelacion1
		End If
		If FilProdParametro5.BolFiltro Then
			Sql += FilProdParametro5.StrRelacion1
		End If
		If FilProdParametro6.BolFiltro Then
			Sql += FilProdParametro6.StrRelacion1
		End If
		If FilLote.BolFiltro Then
			Sql += FilLote.StrRelacion1
		End If
		If FilTalla.BolFiltro Then
			Sql += FilTalla.StrRelacion1
		End If
		If FilColor.BolFiltro Then
			Sql += FilColor.StrRelacion1
		End If
		If FilGrupo.BolFiltro Then
			Sql += FilGrupo.StrRelacion1
		End If
		If FilTipo.BolFiltro Then
			Sql += FilTipo.StrRelacion1
		End If
		If FilEvaluacion.BolFiltro Then
			Sql += FilEvaluacion.StrRelacion1
		End If

		If FilAnimal1.BolFiltro Then
			Sql += FilAnimal1.StrRelacion1
		End If
		If FilIndicador.BolFiltro Then
			Sql += FilIndicador.StrRelacion1
		End If
		If FilArea.BolFiltro Then
			Sql += FilArea.StrRelacion1
		End If
		If FilInmueble.BolFiltro Then
			Sql += FilInmueble.StrRelacion1
		End If
		If FilInmuebleC.BolFiltro Then
			Sql += FilInmuebleC.StrRelacion1
		End If
		If FilSaldoInv.BolFiltro Then
			Sql += FilSaldoInv.StrRelacion1
		End If
		If FilPrecio1.BolFiltro Then
			Sql += FilPrecio1.StrRelacion1
		End If
		If FilPago.BolFiltro Then
			Sql += FilPago.StrRelacion1
		End If
		If FilDocPago.BolFiltro Then
			Sql += FilDocPago.StrRelacion1
		End If
		If FilTarifaIva.BolFiltro Then
			Sql += FilTarifaIva.StrRelacion1
		End If
		Return Sql
	End Function
	Private Function PonerRelacion2() As String
		Dim Sql As String = ""
		If FilTransaccion.BolFiltro Then
			Sql += FilTransaccion.StrRelacion2
		End If
		If FilFormaPago.BolFiltro Then
			Sql += FilFormaPago.StrRelacion2
		End If
		If FilTercero.BolFiltro Then
			Sql += FilTercero.StrRelacion2
		End If
		If FilTerceroAux.BolFiltro Then
			Sql += FilTerceroAux.StrRelacion2
		End If
		If FilTipoTercero.BolFiltro Then
			Sql += FilTipoTercero.StrRelacion2
		End If
		If FilTerParametro1.BolFiltro Then
			Sql += FilTerParametro1.StrRelacion2
		End If
		If FilTerParametro2.BolFiltro Then
			Sql += FilTerParametro2.StrRelacion2
		End If
		If FilCiudad.BolFiltro Then
			Sql += FilCiudad.StrRelacion2
		End If
		If FilSector.BolFiltro Then
			Sql += FilSector.StrRelacion2
		End If
		If FilBarrio.BolFiltro Then
			Sql += FilBarrio.StrRelacion2
		End If

		If FilZona.BolFiltro Then
			Sql += FilZona.StrRelacion2
		End If

		If FilVendedor.BolFiltro Then
			Sql += FilVendedor.StrRelacion2
		End If
		If FilSupervisor.BolFiltro Then
			Sql += FilSupervisor.StrRelacion2
		End If
		If FilVendedorDet.BolFiltro Then
			Sql += FilVendedorDet.StrRelacion2
		End If
		If FilDependencia.BolFiltro Then
			Sql += FilDependencia.StrRelacion2
		End If
		If FilCiudadDep.BolFiltro Then
			Sql += FilCiudadDep.StrRelacion2
		End If
		If FilZonaDep.BolFiltro Then
			Sql += FilZonaDep.StrRelacion2
		End If
		If FilDependenciaDet.BolFiltro Then
			Sql += FilDependenciaDet.StrRelacion2
		End If
		If FilCiudadDepDet.BolFiltro Then
			Sql += FilCiudadDepDet.StrRelacion2
		End If
		If FilZonaDepDet.BolFiltro Then
			Sql += FilZonaDepDet.StrRelacion2
		End If
		If FilBodega.BolFiltro Then
			Sql += FilBodega.StrRelacion2
		End If
		If FilProducto.BolFiltro Then
			Sql += FilProducto.StrRelacion2
		End If
		If FilProductoPpal.BolFiltro Then
			Sql += FilProductoPpal.StrRelacion2
		End If
		If FilClase.BolFiltro Then
			Sql += FilClase.StrRelacion2
		End If
		If FilClaseProducto.BolFiltro Then
			Sql += FilClaseProducto.StrRelacion2
		End If
		If FilSucursal.BolFiltro Then
			Sql += FilSucursal.StrRelacion2
		End If
		If FilSucursalDet.BolFiltro Then
			Sql += FilSucursalDet.StrRelacion2
		End If
		If FilCCosto.BolFiltro Then
			Sql += FilCCosto.StrRelacion2
		End If
		If FilCCostoDet.BolFiltro Then
			Sql += FilCCostoDet.StrRelacion2
		End If
		If FilSubCCosto.BolFiltro Then
			Sql += FilSubCCosto.StrRelacion2
		End If
		If FilSubCCostoDet.BolFiltro Then
			Sql += FilSubCCostoDet.StrRelacion2
		End If
		If FilReferencia.BolFiltro Then
			Sql += FilReferencia.StrRelacion2
		End If

		If FilLinea.BolFiltro Then
			Sql += FilLinea.StrRelacion2
		End If
		If FilProdParametro1.BolFiltro Then
			Sql += FilProdParametro1.StrRelacion2
		End If
		If FilProdParametro2.BolFiltro Then
			Sql += FilProdParametro2.StrRelacion2
		End If
		If FilProdParametro3.BolFiltro Then
			Sql += FilProdParametro3.StrRelacion2
		End If
		If FilProdParametro4.BolFiltro Then
			Sql += FilProdParametro4.StrRelacion2
		End If
		If FilProdParametro5.BolFiltro Then
			Sql += FilProdParametro5.StrRelacion2
		End If
		If FilProdParametro6.BolFiltro Then
			Sql += FilProdParametro6.StrRelacion2
		End If
		If FilLote.BolFiltro Then
			Sql += FilLote.StrRelacion2
		End If
		If FilTalla.BolFiltro Then
			Sql += FilTalla.StrRelacion2
		End If
		If FilColor.BolFiltro Then
			Sql += FilColor.StrRelacion2
		End If

		If FilGrupo.BolFiltro Then
			Sql += FilGrupo.StrRelacion2
		End If
		If FilTipo.BolFiltro Then
			Sql += FilTipo.StrRelacion2
		End If

		If FilEmpleado.BolFiltro Then
			Sql += FilEmpleado.StrRelacion2
		End If

		If FilEvaluacion.BolFiltro Then
			Sql += FilEvaluacion.StrRelacion2
		End If

		If FilAnimal1.BolFiltro Then
			Sql += FilAnimal1.StrRelacion2
		End If
		If FilIndicador.BolFiltro Then
			Sql += FilIndicador.StrRelacion2
		End If
		If FilArea.BolFiltro Then
			Sql += FilArea.StrRelacion2
		End If
		If FilSaldoInv.BolFiltro Then
			Sql += FilSaldoInv.StrRelacion2
		End If
		Return Sql
	End Function

	Public Function creaTablaTempSaldos() As String
		Dim Sql As String

		Sql = "IF OBJECT_ID('TEMPSaldos') IS NULL
               BEGIN
                    CREATE TABLE TEMPSaldos (
	                [IntEmpresa] [int] NULL,
	                [transaccion] [varchar](200) NULL,
	                [documento] [int] NULL,
	                [tercero] [nvarchar](200) NULL,
	                [valordoc] [numeric](18, 0) NULL,
	                [docpago] [numeric](18, 0) NULL,
	                [pago] [numeric](18, 0) NULL,
	                [valor] [numeric](18, 0) NULL,
	                [FechaDoc] [datetime] NULL,
	                [FechaDocPago] [datetime] NULL,
	                [saldofinal] [numeric](18, 0) NULL,
	                [saldofinaltemp] [numeric](18, 0) NULL,
	                [Sucursal] [varchar](200) NULL,
	                [CCosto] [varchar](200) NULL,
	                [SubCCosto] [varchar](200) NULL,
	                [Dependencia] [varchar](200) NULL,
	                [TerceroAux] [varchar](200) NULL,
	                [Ciudad] [varchar](200) NULL,
	                [TransaccionC] [varchar](200) NULL,
	                [TerceroId] [varchar](200) NULL
                    )
                END"

		Return Sql
	End Function




	Private Sub ChkTotalizaColumna_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkSubTotalColumna1.CheckedChanged, ChkTotalColumna.CheckedChanged, ChkTotalFila.CheckedChanged, ChkSubTotalFila.CheckedChanged, ChkTopN.CheckedChanged, SpnTopN1.Click, ChkSerieXColumna.CheckedChanged, ChkEtiquetas1.CheckedChanged, ChkLeyenda.CheckedChanged, ChkValorComoPorcentaje1.CheckedChanged, CboTotales.EditValueChanged

		CambiaOpcionesGrafico()

	End Sub
	Private Sub CreaFiltroCampo(ByVal PCampo As String, ByVal Parea As PivotArea, ByVal Pancho As Integer, ByRef PintItems As Integer, Optional ByVal ValorCampo As String = "")
		Try

			Dim PvFiltro As New DevExpress.XtraPivotGrid.PivotGridField
			Filtros += 1

			PvFiltro.FieldName = PCampo
			PvFiltro.Caption = PCampo
			'PvFiltro.Name = PCampo & Filtros
			PvFiltro.Name = "Fil" & PCampo
			PvFiltro.Area = Parea
			PvFiltro.ImageIndex = 0
			'PvFiltro.TotalsVisibility = PivotTotalsVisibility.None
			'PvFiltro.Options.AllowEdit = True
			'PvFiltro.Options.ShowCustomTotals = True
			'PvFiltro.Options.ShowSummaryTypeName = True





			If Pancho > 0 Then
				PvFiltro.Width = Pancho


			End If
			With PvFiltro
				'.CustomTotals.Clear()
				'.TotalsVisibility = PivotTotalsVisibility.CustomTotals
				'.TotalsVisibility = PivotTotalsVisibility.AutomaticTotals
				'.CustomTotals.Add(PivotSummaryType.Max)
				'.CustomTotals.Add(PivotSummaryType.Min)
				'.CustomTotals.Add(PivotSummaryType.Sum)
				'.CustomTotals.Add(PivotSummaryType.Average)
				'.RunningTotal = True
				'.Options.ShowCustomTotals = True
				'.Options.ShowSummaryTypeName = True
				'.Options.ShowButtonMode = PivotShowButtonModeEnum.ShowAlways
				'.Options.ShowInCustomizationForm = True
				'.Options.ShowUnboundExpressionMenu = True
				'.Options.AllowRunTimeSummaryChange = True



			End With
			HgiPivote1.Fields.Add(PvFiltro)

			If ValorCampo <> "" Then
				CargarDatos(PvFiltro, ValorCampo, 0)
			End If


			PintItems = PvFiltro.GetUniqueValues.Length

		Catch ex As Exception

		End Try






		'Dim i As Integer
		'i = UBound(PFiltro) + 1
		'ReDim Preserve PFiltro(i)


		'PFiltro(i) = New DevExpress.XtraPivotGrid.PivotGridField

		'HgiPivot.Fields.Add(PFiltro(i))
		'PFiltro(i).FieldName = PCampo
		'PFiltro(i).Name = PCampo & i
		'PFiltro(i).Caption = PCampo
		'PFiltro(i).Area = Parea
		'PFiltro(i).ImageIndex = 0
		'Catch ex As Exception

		'End Try
	End Sub
	Private Sub CreaFiltroFecha(ByVal PCampo As String, ByVal PTitulo As String, ByVal Parea As PivotArea, ByVal PAncho As Integer, ByVal Pintervalo As PivotGroupInterval, ByRef PintItems As Integer, Optional ByVal ValorCampo As String = "")
		Try

			Dim PvFiltro As New DevExpress.XtraPivotGrid.PivotGridField
			Filtros += 1

			HgiPivote1.Fields.Add(PvFiltro)
			PvFiltro.FieldName = PCampo
			PvFiltro.Caption = PTitulo
			PvFiltro.Name = PTitulo
			PvFiltro.Area = Parea
			PvFiltro.ImageIndex = 1
			PvFiltro.GroupInterval = Pintervalo
			PvFiltro.GroupIntervalNumericRange = 1


			If PAncho > 0 Then
				PvFiltro.Width = PAncho
			End If

			If ValorCampo <> "" Then
				CargarDatos(PvFiltro, ValorCampo, 1)
			End If

			PintItems = PvFiltro.GetUniqueValues.Length


		Catch ex As Exception

		End Try
	End Sub

	''' <summary>
	''' 
	''' </summary>
	''' <param name="PNombre"></param>
	''' <param name="PCampo"></param>
	''' <param name="PArea"></param>
	''' <param name="Operacion">1 Suma; 2 Cuenta; 3 Promedio</param>
	''' <param name="TipoGrafico"></param>
	''' <param name="PAncho"></param>
	''' <param name="PintItems"></param>
	''' <remarks></remarks>
	Private Sub CreaFiltroValor(ByVal PNombre As String, ByVal PCampo As String, ByVal PArea As PivotArea, ByVal Operacion As Byte, ByVal TipoGrafico As String, ByVal PAncho As Integer, ByRef PintItems As Integer, Optional ByVal ValorCampo As String = "")
		Try
			Select Case PNombre
				Case "Cantidad"
					TipoGrafico = Cl_VariablesGlobales.FormatoICantidad
				Case "Valor", "ValorUnitario"
					TipoGrafico = Cl_VariablesGlobales.FormatoIValor
				Case Else
					TipoGrafico = "n"
			End Select

			Dim PvFiltro As New DevExpress.XtraPivotGrid.PivotGridField


			Filtros += 1
			PvFiltro.Caption = PNombre
			PvFiltro.FieldName = PCampo
			PvFiltro.Name = PCampo & Filtros

			PvFiltro.Area = PArea
			PvFiltro.CellFormat.FormatType = FormatType.Numeric
			PvFiltro.CellFormat.FormatString = TipoGrafico
			Select Case Operacion
				Case 1
					PvFiltro.SummaryType = PivotSummaryType.Sum
				Case 2
					PvFiltro.SummaryType = PivotSummaryType.Count
				Case 3
					PvFiltro.SummaryType = PivotSummaryType.Average
			End Select

			PvFiltro.ImageIndex = 2

			If PNombre = "Dif1" Then
				PvFiltro.Options.ShowUnboundExpressionMenu = True
				'PvFiltro.UnboundExpression = "Iif([Quarter] == 4, Iif([fieldExtendedPrice] > 40000, 600, 400), 0)"
				'PvFiltro.UnboundExpression = "[Valor] - [Ppto]"
				'PvFiltro.UnboundExpression = "[Valor]"

				'PvFiltro.UnboundExpression = PCampo1
				'PvFiltro.SummaryType = PivotSummaryType.Varp
				'PvFiltro.UnboundFieldName = "[Valor]"
				'PvFiltro.FieldName = PCampo1
				'PvFiltro.UnboundFieldName = PCampo1
				PvFiltro.UnboundExpression = "[Valor] - [Ppto]"
				'PvFiltro.UnboundExpression = "Iif([Ppto] <> 0, [Valor] / [Ppto], 0)"
				PvFiltro.UnboundFieldName = PvFiltro.Name
				PvFiltro.UnboundType = DevExpress.Data.UnboundColumnType.Decimal
				'PvFiltro.UseNativeFormat = DefaultBoolean.True
			End If
			Select Case PNombre
				Case "Cantidad"
					PvCantidad = PvFiltro
				Case "PptoCant"
					PvCantidadP = PvFiltro
				Case "Cump"
					PvFiltro.Options.ShowUnboundExpressionMenu = True
					PvFiltro.UnboundFieldName = PvFiltro.Name
					PvFiltro.UnboundType = DevExpress.Data.UnboundColumnType.Decimal
					'PvFiltro.UnboundExpression = PvValor.Name & " / " & PvPpto.Name
					PvFiltro.UnboundExpression = "Iif([" & PvPpto.Name & "] <> 0, [" & PvValor.Name & "] / [" & PvPpto.Name & "], 0)"
					PvFiltro.CellFormat.FormatString = "P"

				Case "CumpCant"
					PvFiltro.Options.ShowUnboundExpressionMenu = True
					PvFiltro.UnboundFieldName = PvFiltro.Name
					PvFiltro.UnboundType = DevExpress.Data.UnboundColumnType.Decimal
					'PvFiltro.UnboundExpression = PvCantidad.Name & " / " & PvCantidadP.Name
					PvFiltro.UnboundExpression = "Iif([" & PvCantidadP.Name & "] <> 0, [" & PvCantidad.Name & "] / [" & PvCantidadP.Name & "], 0)"
					PvFiltro.CellFormat.FormatString = "P"

				Case "Costo"
					PvCosto = PvFiltro

				Case "Dif"
					PvFiltro.Options.ShowUnboundExpressionMenu = True
					PvFiltro.UnboundFieldName = PvFiltro.Name
					PvFiltro.UnboundType = DevExpress.Data.UnboundColumnType.Decimal
					PvFiltro.UnboundExpression = PvValor.Name & " - " & PvPpto.Name
					'PvFiltro.CellFormat.FormatString = "P"

				Case "DifC"
					PvFiltro.Options.ShowUnboundExpressionMenu = True
					PvFiltro.UnboundFieldName = PvFiltro.Name
					PvFiltro.UnboundType = DevExpress.Data.UnboundColumnType.Decimal
					PvFiltro.UnboundExpression = PvCantidad.Name & " - " & PvCantidadP.Name
					'PvFiltro.CellFormat.FormatString = "P"

				Case "Valor"
					PvValor = PvFiltro
				Case "ValorUnitario"
					PvFiltro.Options.ShowUnboundExpressionMenu = True
					PvFiltro.UnboundExpression = "Iif([" & PvValor.Name & "] <> 0, [" & PvValor.Name & "] / [" & PvCantidad.Name & "], 0)"
					PvFiltro.UnboundFieldName = PvFiltro.Name
					PvFiltro.UnboundType = DevExpress.Data.UnboundColumnType.Decimal
				Case "Ppto"
					PvPpto = PvFiltro

				Case Else
					PvFiltro = PvFiltro
					'PvFiltro.Name = PCampo & Filtros
					'PvFiltro.FieldName = PCampo

					'PvFiltro.Caption = PNombre




			End Select








			Try
				PvFiltro.Options.ShowGrandTotal = True
				PvFiltro.RunningTotal = True

				'PvFiltro.Options.AllowRunTimeSummaryChange = True





			Catch ex As Exception

			End Try




			If PAncho > 0 Then
				PvFiltro.Width = PAncho
			End If

			'If PNombre = "Var1" Then
			'    PvVariacion = PvFiltro
			'    HgiPivote1.Fields.Add(PvVariacion)
			'Else
			'    HgiPivote1.Fields.Add(PvFiltro)
			'End If



			HgiPivote1.Fields.Add(PvFiltro)


			If PvFiltro.FieldName <> "" Then
				If InStr(PvFiltro.FieldName, "#") = 0 And InStr(PvFiltro.FieldName, "%") = 0 Then
					CboCampoVar.Properties.Items.Add(PvFiltro.Caption)
				End If
			End If


			If ValorCampo <> "" Then
				CargarDatos(PvFiltro, ValorCampo, 2)
			End If

			PintItems = PvFiltro.GetUniqueValues.Length



		Catch ex As Exception

		End Try





	End Sub
	''' <summary>
	''' Carga los valore de los campos antes de cerrar el formulario
	''' </summary>
	''' <param name="PvFiltro">PivotGridField</param>
	''' <param name="ValorCampo">Valores dl campo</param>
	''' <param name="TipoDato">Tipo de dato 0=String; 1=Integer; 2=Decimal</param>
	Private Sub CargarDatos(ByVal PvFiltro As PivotGridField, ByVal ValorCampo As String, ByVal TipoDato As Integer)
		Try
			Dim valor As String() = ValorCampo.Split(",")
			Dim i As Integer = 0
			For Each item As String In valor
				If TipoDato = 1 Then
					PvFiltro.FilterValues.Add(CInt(item))
					'Agrega el primer registro con valor incluido 
					'y los otros valore que por defecto incluidos
					If i = 0 Then
						PvFiltro.FilterValues.ValuesIncluded = New Object() {CInt(item)}
						i += 1
					End If
				ElseIf TipoDato = 2 Then
					PvFiltro.FilterValues.Add(CDec(item))
					'Agrega el primer registro con valor incluido 
					'y los otros valore que por defecto incluidos
					If i = 0 Then
						PvFiltro.FilterValues.ValuesIncluded = New Object() {CDec(item)}
						i += 1
					End If

				Else
					PvFiltro.FilterValues.Add(item)
					'Agrega el primer registro con valor incluido 
					'y los otros valore que por defecto incluidos
					If i = 0 Then
						PvFiltro.FilterValues.ValuesIncluded = New Object() {item}
						i += 1
					End If
				End If


			Next
		Catch ex As Exception

		End Try

	End Sub
	Private Sub DatFechaI_TeclaEnter(ByVal Sender As Object) Handles DatFechaI.TeclaEnter, DatFechaF.TeclaEnter
		CargarInforme(True)
	End Sub

	Private Sub CboMostrarPanel_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		CambiaOpcionesGrafico()
	End Sub

	Private Sub cbExplodeMode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboModoExpansion.SelectedIndexChanged
		CambiaOpcionesGrafico()
	End Sub
	Private Sub InitExplodeModeComboBox()
		Dim Sel As Integer
		Sel = CboModoExpansion.SelectedIndex
		CboModoExpansion.Properties.Items.Clear()
		If HgiGrafico.Series.Count > 0 Then
			'If cbExplodeMode.Properties.Items.Count = 0 Then
			' cbExplodeMode.Properties.Items.AddRange(PieExplodingHelper.CreateModeList(HgiChartControl1.Series(0).Points, True))
			CboModoExpansion.Properties.Items.AddRange(PieExplodingHelper.CreateModeList(HgiGrafico.Series(0).Points, True))
		End If
		CboModoExpansion.SelectedIndex = Sel
	End Sub



	Private Sub HgiChartControl1_PieSeriesPointExploded(ByVal sender As Object, ByVal e As DevExpress.XtraCharts.PieSeriesPointExplodedEventArgs) Handles HgiGrafico.PieSeriesPointExploded
		If e.Dragged Then
			CboModoExpansion.SelectedItem = PieExplodingHelper.Custom
		End If
	End Sub

	Private Sub txtDistance1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDistancia1.EditValueChanged

		CambiaOpcionesGrafico()
	End Sub






	Private Sub HgiPivot_CustomCellDisplayText(ByVal sender As Object, ByVal e As DevExpress.XtraPivotGrid.PivotCellDisplayTextEventArgs) Handles HgiPivote1.CustomCellDisplayText
		Try


			Select Case CboConsulta.Text
				Case "Cartera", "Cuenta por Pagar"
				Case "Documentos"
				Case "Produccion"
				Case "Pagos"
				Case "Ventas"

				Case "Generador de Reportes"
					If e.DataField.Caption = "Diferencia" Then
						Try
							Dim Diferencia As Decimal
							Dim Ppto As Decimal = e.GetCellValue(HgiPivote1.Fields.Item("Ppto"))
							Dim Real As Decimal = e.GetCellValue(HgiPivote1.Fields.Item("Valor"))
							Diferencia = CDec(Real - Ppto)

							e.DisplayText = String.Format("{0:n}", Diferencia)
						Catch ex As Exception

						End Try
					End If
					If e.DataField.Caption = "Cumplimiento" Then
						Try
							Dim Ppto As Decimal = e.GetCellValue(HgiPivote1.Fields.Item("Ppto"))
							If Ppto = 0 Then
								Return
							End If

							Dim Real As Decimal = e.GetCellValue(HgiPivote1.Fields.Item("Valor"))
							If Real = 0 Then
								'Return
							End If


							Dim Cumplimiento As Decimal
							If Ppto <> 0 Then
								Cumplimiento = CDec(Real / Ppto)
							Else
								Cumplimiento = 0
							End If
							e.DisplayText = String.Format("{0:p}", Cumplimiento)
						Catch ex As Exception

						End Try
					End If

				Case "Saldos"
				Case "Indicadores"
				Case "Evaluacion Desempeño"
				Case "Saldos vs Ord. Compra"
				Case "[Vacío]", ""
				Case Else
					Cl_FuncionesForms.NoCampo()



			End Select
		Catch ex As Exception

		End Try

	End Sub


	Private Sub ChkAcumulados_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAcumulaCol.CheckedChanged
		'CargarInforme(False, True)
		CambiaOpcionesGrafico()
	End Sub
	Private Sub ActualizaDatosGrafico(ByVal PStrSql As String, ByVal PBorrarFiltros As Boolean)
		'BarraTipoGrafico.Visible = True


		HgiPivote1.DataSource = Nothing
		Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
		HgiPivote1.OptionsChartDataSource.ProvideDataByColumns = False
		HgiPivote1.DataSource = CMD.SelectSqlDataView(PStrSql, "TB1")


		If PBorrarFiltros Then
			HgiPivote1.Fields.Clear()
			Filtros = 0
			CboCampoVar.Properties.Items.Clear()

		End If
		Cl_Funciones.PararBarraProgreso()


		'CrearValores1()
	End Sub
	Private Sub IniciaGrafico(ByVal PBorrarFiltros As Boolean)


		If PBorrarFiltros Then
			HgiPivote1.Fields.Clear()
			Filtros = 0

		End If


		CboCampoVar.Properties.Items.Clear()





		'CrearValores1()
	End Sub
	Private Sub TerminaGrafico()
		'CboCampoVar.SelectedIndex = 0
		CboCampoVar.SelectedIndex = CboCampoVar.Properties.Items.Count - 1

	End Sub

	Private Sub CmdCargaCampo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargaCampo.Click
		SwFiltro = False
		CrearFiltro(CboCampos.Text, 0, 2, 0)
		If SwFiltro Then
			CargarInforme(False)
		End If


	End Sub
	Private Sub CrearFiltro(ByVal PCampo As String, ByVal PAncho As Integer, ByVal PArea As Integer, ByVal PIntervalo As Integer, Optional ByVal ValorCampo As String = "")
		Dim FilW As New Filtro
		Try
			Select Case PCampo

				Case "Año"
					FilW.BolFiltro = True
					FilW.IntTipo = 1
					FilW.PVintervalo = PivotGroupInterval.DateYear
					FilAno = FilW
				Case "Area"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilArea = FilW
					FilIndicador.BolFiltro = True
				Case "Dia"
					'FilW.BolFiltro = True
					'FilW.IntTipo = 0
					'FilW.PVintervalo = PivotGroupInterval.DayAge
					'FilDia = FilW



					FilW.BolFiltro = True
					FilW.IntTipo = 1
					FilW.PVintervalo = PivotGroupInterval.DateDay
					FilDia = FilW

				Case "DiaL"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilW.PVintervalo = PivotGroupInterval.DayAge
					FilDia = FilW
				Case "Animal"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilAnimal1 = FilW

				Case "Barrio"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilBarrio = FilW
					FilTercero.BolFiltro = True

				Case "Bodega"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilBodega = FilW

				Case "BodegaDes"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilBodega = FilW

				Case "Cantidad"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilCantidad1 = FilW

				Case "CantidadP"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilCantidadP = FilW


				Case "CCosto"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilCCosto = FilW


				Case "CCostoDet"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilCCostoDet = FilW

				Case "Ciudad"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilCiudad = FilW
					FilTercero.BolFiltro = True



				Case "CiudadDep"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilCiudadDep = FilW
					FilCiudad.BolFiltro = True
					FilTercero.BolFiltro = True
					FilDependencia.BolFiltro = True


				Case "CiudadDepDet"
					FilW.BolFiltro = True
					FilW.IntTipo = 0

					FilCiudad.BolFiltro = True
					FilTercero.BolFiltro = True
					FilDependenciaDet.BolFiltro = True

					FilCiudadDepDet = FilW


				Case "Clase"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilClase = FilW
					FilProducto.BolFiltro = True

				Case "ClaseProducto"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilClaseProducto = FilW
					FilProducto.BolFiltro = True

				Case "Comprar"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilComprar = FilW

				Case "Costo"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilValor = FilW

				Case "Cuenta"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilCuenta = FilW

				Case "Cump"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilCump = FilW

				Case "CumpCant"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilCumpCant = FilW

				Case "Dependencia"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilDependencia = FilW
				Case "DependenciaDet"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilDependenciaDet = FilW

				Case "Descripcion"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilDescripcion = FilW

				Case "Dias"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilDias = FilW

				Case "Dif"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilDif = FilW

				Case "DifC"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilDifC = FilW

				Case "Empleado"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilEmpleado = FilW

				Case "Estado"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilEstado = FilW
					FilProducto.BolFiltro = True

				Case "Evaluacion"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilEvaluacion = FilW

				Case "FechaVenceDoc"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilFechaVenceDoc = FilW

				Case "FechaDoc"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilFechaDoc = FilW

				Case "FechaDocPago"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilFechaDocPago = FilW
					FilDocPago.BolFiltro = True

				Case "Grupo"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilGrupo = FilW
					FilProducto.BolFiltro = True

				Case "IdLinea"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilIdLinea = FilW

				Case "Inmueble"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilInmueble = FilW

				Case "InmuebleC"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilInmuebleC = FilW

				Case "Lactancia"
					FilW.BolFiltro = True
					FilW.IntTipo = 0


				Case "Linea"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilLinea = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.DesLote
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilLote = FilW

				Case "LoteVencimiento"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilLoteVence = FilW
					FilLote.BolFiltro = True

				Case "LoteFecha"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilLoteFecha = FilW
					FilLote.BolFiltro = True

				Case Cl_VariablesGlobales.DesTalla
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTalla = FilW

				Case Cl_VariablesGlobales.DesColor
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilColor = FilW

				Case Cl_VariablesGlobales.ProdParametro1
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro1 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro1 & "Cod"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro1 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro2
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro2 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro2 & "Cod"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro2 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro3
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro3 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro3 & "Cod"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro3 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro4
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro4 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro4 & "Cod"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro4 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro5
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro5 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro5 & "Cod"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro5 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdParametro6
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro6 = FilW
					FilProducto.BolFiltro = True


				Case Cl_VariablesGlobales.ProdParametro6 & "Cod"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdParametro6 = FilW
					FilProducto.BolFiltro = True

				Case Cl_VariablesGlobales.ProdDato3
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProdDato3 = FilW

				Case "Mes"
					FilW.BolFiltro = True
					FilW.IntTipo = 1
					FilW.PVintervalo = PivotGroupInterval.DateMonth
					FilMes = FilW

				Case "Minimo"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilMinimo = FilW
					'FilProducto.BolFiltro = True






				Case "Nivel"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilNivel = FilW

				Case "Pago"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilPago = FilW

				Case "DocPago"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilDocPago = FilW

				Case "Ppto"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilPpto = FilW

				Case "Precio1"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilPrecio1 = FilW


				Case "Producto"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProducto = FilW

				Case "ProductoC"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProductoC = FilW
					FilProducto.BolFiltro = True

				Case "ProductoNombre"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProducto = FilW

				Case "ProductoPpalC"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProductoPpal = FilW

				Case "ProductoPpalNombre"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProductoPpal = FilW

				Case "Promedio"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilPromedio = FilW

				Case "Proveedor"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilProveedor = FilW
					FilProducto.BolFiltro = True

				Case "Salida"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilSalida = FilW

				Case "SaldoFinal"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilSaldoFinal = FilW
					FilBodega.BolFiltro = True

				Case "SaldoInv"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilSaldoInv = FilW


				Case "Sector"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilSector = FilW
					FilTercero.BolFiltro = True

				Case "Semana"
					FilW.BolFiltro = True
					FilW.IntTipo = 1
					FilW.PVintervalo = PivotGroupInterval.DateWeekOfYear
					FilSemana = FilW

				Case "SKU"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilSKU = FilW
					FilLote.BolFiltro = True

				Case "Sucursal"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilSucursal = FilW

				Case "SucursalDet"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilSucursalDet = FilW

				Case "SubCCosto"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilSubCCosto = FilW

				Case "SubCCostoDet"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilSubCCostoDet = FilW

				Case "Referencia"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilReferencia = FilW

				Case "Supervisor"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilSupervisor = FilW
					FilVendedor.BolFiltro = True

				Case "Requerimiento"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilRequerimiento = FilW

				Case "TarifaIva"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTarifaIva = FilW
					FilProducto.BolFiltro = True

				Case "Tercero"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTercero = FilW

				Case "TerceroId"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTercero = FilW

				Case "TerceroAux"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTerceroAux = FilW


				Case "Tipo"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTipo = FilW
					FilProducto.BolFiltro = True

				Case "TipoTercero"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTipoTercero = FilW
					FilTercero.BolFiltro = True
				Case "Transaccion"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTransaccion = FilW
				Case "TransaccionC"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTransaccion = FilW
				Case "FormaPago"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilFormaPago = FilW
				Case "Semestre"
					FilW.BolFiltro = True
					FilW.IntTipo = 1
					FilW.PVintervalo = PivotGroupInterval.Custom
					FilSemestre = FilW
				Case "Cuatrimestre"
					FilW.BolFiltro = True
					FilW.IntTipo = 1
					FilW.PVintervalo = PivotGroupInterval.Custom
					FilCuatrimestre = FilW
				Case "Trimestre"
					FilW.BolFiltro = True
					FilW.IntTipo = 1
					FilW.PVintervalo = PivotGroupInterval.DateQuarter
					FilTrimestre = FilW
				Case "Bimestre"
					FilW.BolFiltro = True
					FilW.IntTipo = 1
					FilW.PVintervalo = PivotGroupInterval.Custom
					FilBimestre = FilW

				Case "Ubic_Lote"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilUbicLote = FilW
					FilLote.BolFiltro = True

				Case "UbicacionInv"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilUbicacionInv = FilW
					FilProducto.BolFiltro = True

				Case "Valor"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilValor = FilW

				Case "ValorUnitario"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilValor = FilW

				Case "Indicador"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilIndicador = FilW

				Case "Var"
					FilW.BolFiltro = True
					FilW.IntTipo = 2
					FilVar = FilW

				Case "Vendedor"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilVendedor = FilW

				Case "VendedorDet"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilVendedorDet = FilW



				Case "Zona"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilZona = FilW

					FilCiudad.BolFiltro = True
					FilTercero.BolFiltro = True

				Case "ZonaDep"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilZonaDep = FilW

					FilDependencia.BolFiltro = True
					FilCiudadDep.BolFiltro = True

					FilCiudad.BolFiltro = True
					FilTercero.BolFiltro = True





				Case "ZonaDepDet"
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilZonaDepDet = FilW

					FilCiudad.BolFiltro = True
					FilTercero.BolFiltro = True

					FilCiudadDepDet.BolFiltro = True
					FilDependenciaDet.BolFiltro = True


				Case Cl_VariablesGlobales.TerParametro1
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTerParametro1 = FilW
					FilTercero.BolFiltro = True

				Case Cl_VariablesGlobales.TerParametro2
					FilW.BolFiltro = True
					FilW.IntTipo = 0
					FilTerParametro2 = FilW
					FilTercero.BolFiltro = True
				Case Else
					Select Case PCampo
						Case "% Var Valor", "% Var ValorUnitario", "% Var Ppto", "% Var Var"
						Case Else
							'Cl_FuncionesForms.NoCampo()
							PCampo = PCampo
							FilW.IntTipo = 2
					End Select




			End Select
			Dim Filtros As Integer
			Select Case FilW.IntTipo

				Case 0
					CreaFiltroCampo(PCampo, PArea, PAncho, Filtros, ValorCampo)
				Case 1
					PIntervalo = FilW.PVintervalo
					CreaFiltroFecha("Fecha", PCampo, PArea, PAncho, PIntervalo, Filtros, ValorCampo)
				Case 2
					'CreaFiltroValor(PCampo, PCampo, PArea, 2, "", 0, Filtros)
					CreaFiltroValor(PCampo, PCampo, PArea, 1, "", 0, Filtros, ValorCampo)


			End Select
			If Filtros <= 1 Then
				SwFiltro = True


			End If


			If CboConsulta.Text = "Saldos vs Ord. Compra" And BolRecargaConsulta = False Then
				SwFiltro = False
			End If

		Catch ex As Exception

		End Try
	End Sub
	Private Sub EstablecerRelaciones()
		Select Case CboConsulta.Text
			Case "Cartera1"
				FilTransaccion.StrRelacion1 = "LEFT JOIN TblTransacciones ON TblCartera.IntTransaccion = TblTransacciones.IntIdTransaccion AND TblCartera.IntEmpresa = TblTransacciones.IntEmpresa" & vbCrLf
				FilTercero.StrRelacion1 = "LEFT JOIN TblTerceros ON TblCartera.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
				FilTipoTercero.StrRelacion1 = "LEFT JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf
				FilTerParametro1.StrRelacion1 = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
				FilTerParametro2.StrRelacion1 = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
				FilCiudad.StrRelacion1 = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
				FilSector.StrRelacion1 = "LEFT JOIN TblSectores ON TblTerceros.StrSector = TblSectores.StrIdSector" & vbCrLf
				FilBarrio.StrRelacion1 = "LEFT JOIN TblBarrios ON TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" & vbCrLf

				FilCiudadDep.StrRelacion1 = "LEFT JOIN TblCiudades As TblCiudadesDep ON TblVinculados.StrZona = TblCiudadesDep.StrIdCiudad" & vbCrLf



				FilZona.StrRelacion1 = "LEFT JOIN TblZonas ON TblCiudades.StrZona = TblZonas.StrIdZona" & vbCrLf


				FilZonaDep.StrRelacion1 = "LEFT JOIN TblZonas as TblZonasDep ON TblCiudadesDep.StrZona = TblZonasDep.StrIdZona" & vbCrLf



				FilVendedor.StrRelacion1 = "LEFT JOIN TblVendedores ON  TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" & vbCrLf
				FilSupervisor.StrRelacion1 = "LEFT JOIN TblVendedores As TblSupervisores ON  TblVendedores.StrSupervisor = TblSupervisores.StrIdVendedor" & vbCrLf



				FilDependencia.StrRelacion1 = "LEFT JOIN TblVinculados ON  TblDocumentos.StrTercero = TblVinculados.StrTercero and TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado" & vbCrLf




				FilSucursal.StrRelacion1 = "LEFT JOIN TblSucursales ON TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal " & vbCrLf

				FilCCosto.StrRelacion1 = "LEFT JOIN TblCCosto ON TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
				FilCCosto.StrRelacion2 = "LEFT JOIN TblCCosto ON TblPresupuestoVentas.IntEmpresa = TblCCosto.IntEmpresa and TblPresupuestoVentas.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
				FilSubCCosto.StrRelacion1 = "LEFT JOIN TblSubCCosto ON TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
				FilSubCCosto.StrRelacion2 = "LEFT JOIN TblSubCCosto ON TblPresupuestoVentas.IntEmpresa = TblSubCCosto.IntEmpresa and  TblPresupuestoVentas.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf

			Case "Ventas", "Documentos", "Cartera", "Cuenta por Pagar", "Saldos de Cartera"
				FilTransaccion.StrRelacion1 = "LEFT JOIN TblTransacciones ON TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion AND TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa" & vbCrLf
				FilTransaccion.StrRelacion2 = "LEFT JOIN TblTransacciones ON TblPresupuestoVentas.IntTransaccion = TblTransacciones.IntIdTransaccion AND TblPresupuestoVentas.IntEmpresa = TblTransacciones.IntEmpresa" & vbCrLf
				FilTercero.StrRelacion1 = "LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
				FilTercero.StrRelacion2 = "LEFT JOIN TblTerceros ON TblPresupuestoVentas.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
				FilTerceroAux.StrRelacion1 = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" & vbCrLf
				FilTerceroAux.StrRelacion2 = "LEFT JOIN TblTerceros as TblTercerosAux ON TblPresupuestoVentas.StrTercero = TblTercerosAux.StrIdTercero" & vbCrLf
				'FilTerceroAux1.StrRelacion2 = "" & vbCrLf
				FilTipoTercero.StrRelacion1 = "LEFT JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf
				FilTipoTercero.StrRelacion2 = FilTipoTercero.StrRelacion1 & vbCrLf
				FilTerParametro1.StrRelacion1 = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
				FilTerParametro1.StrRelacion2 = FilTerParametro1.StrRelacion1 & vbCrLf
				FilTerParametro2.StrRelacion1 = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
				FilTerParametro2.StrRelacion2 = FilTerParametro2.StrRelacion1 & vbCrLf
				FilCiudad.StrRelacion1 = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
				FilCiudad.StrRelacion2 = FilCiudad.StrRelacion1 & vbCrLf
				FilSector.StrRelacion1 = "LEFT JOIN TblSectores ON TblTerceros.StrSector = TblSectores.StrIdSector" & vbCrLf
				FilSector.StrRelacion2 = FilSector.StrRelacion1 & vbCrLf
				FilBarrio.StrRelacion1 = "LEFT JOIN TblBarrios ON TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" & vbCrLf
				FilBarrio.StrRelacion2 = FilBarrio.StrRelacion1 & vbCrLf
				FilCiudadDep.StrRelacion1 = "LEFT JOIN TblCiudades As TblCiudadesDep ON TblVinculados.StrZona = TblCiudadesDep.StrIdCiudad" & vbCrLf
				FilCiudadDep.StrRelacion2 = "LEFT JOIN TblCiudades As TblCiudadesDep ON TblTerceros.StrCiudad = TblCiudadesDep.StrIdCiudad" & vbCrLf

				FilCiudadDepDet.StrRelacion1 = "LEFT JOIN TblCiudades As TblCiudadesDepDet ON TblVinculadosDet.StrZona = TblCiudadesDepDet.StrIdCiudad" & vbCrLf
				FilCiudadDepDet.StrRelacion2 = "LEFT JOIN TblCiudades As TblCiudadesDepDet ON TblTerceros.StrCiudad = TblCiudadesDepDet.StrIdCiudad" & vbCrLf

				FilZona.StrRelacion1 = "LEFT JOIN TblZonas ON TblCiudades.StrZona = TblZonas.StrIdZona" & vbCrLf
				FilZona.StrRelacion2 = FilZona.StrRelacion1 & vbCrLf

				FilZonaDep.StrRelacion1 = "LEFT JOIN TblZonas as TblZonasDep ON TblCiudadesDep.StrZona = TblZonasDep.StrIdZona" & vbCrLf
				FilZonaDep.StrRelacion2 = "LEFT JOIN TblZonas as TblZonasDep ON TblCiudades.StrZona = TblZonasDep.StrIdZona" & vbCrLf

				FilZonaDepDet.StrRelacion1 = "LEFT JOIN TblZonas as TblZonasDepDet ON TblCiudadesDepDet.StrZona = TblZonasDepDet.StrIdZona" & vbCrLf
				FilZonaDepDet.StrRelacion2 = "LEFT JOIN TblZonas as TblZonasDepDet ON TblCiudades.StrZona = TblZonasDepDet.StrIdZona" & vbCrLf

				FilVendedor.StrRelacion1 = "LEFT JOIN TblVendedores ON  TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" & vbCrLf
				FilVendedor.StrRelacion2 = "LEFT JOIN TblVendedores ON  TblPresupuestoVentas.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf

				FilSupervisor.StrRelacion1 = "LEFT JOIN TblVendedores As TblSupervisores ON  TblVendedores.StrSupervisor = TblSupervisores.StrIdVendedor" & vbCrLf
				FilSupervisor.StrRelacion2 = FilSupervisor.StrRelacion1


				FilVendedorDet.StrRelacion1 = "LEFT JOIN TblVendedores as TblVendedoresDet ON  TblDetalleDocumentos.StrVendedor = TblVendedoresDet.StrIdVendedor" & vbCrLf
				FilVendedorDet.StrRelacion2 = "LEFT JOIN TblVendedores as TblVendedoresDet ON  TblPresupuestoVentas.StrVendedor = TblVendedoresDet.StrIdVendedor" & vbCrLf

				FilDependencia.StrRelacion1 = "LEFT JOIN TblVinculados ON  TblDocumentos.StrTercero = TblVinculados.StrTercero and TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado" & vbCrLf
				FilDependencia.StrRelacion2 = "LEFT JOIN TblVinculados ON  TblPresupuestoVentas.StrTercero = TblVinculados.StrTercero and TblVinculados.IntIdVinculado = '0'" & vbCrLf

				FilDependenciaDet.StrRelacion1 = "LEFT JOIN TblVinculados as TblVinculadosDet ON  TblDocumentos.StrTercero = TblVinculadosDet.StrTercero and TblDetalleDocumentos.StrVinculado = TblVinculadosDet.IntIdVinculado" & vbCrLf
				FilDependenciaDet.StrRelacion2 = "LEFT JOIN TblVinculados as TblVinculadosDet ON  TblPresupuestoVentas.StrTercero = TblVinculadosDet.StrTercero and TblVinculadosDet.IntIdVinculado = '0'" & vbCrLf



				FilBodega.StrRelacion1 = "LEFT JOIN TblBodegas ON TblDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				FilBodega.StrRelacion2 = "LEFT JOIN TblBodegas ON TblPresupuestoVentas.StrDato0 = TblBodegas.IntIdBodega" & vbCrLf
				FilClase.StrRelacion1 = "LEFT JOIN TblClases on TblDocumentos.StrClase = TblClases.StrIdClase" & vbCrLf
				FilClase.StrRelacion2 = "LEFT JOIN TblClases on TblPresupuestoVentas.StrDato0 = TblClases.StrIdClase" & vbCrLf
				FilClaseProducto.StrRelacion1 = "LEFT JOIN TblClases as TblClasesProducto on TblProductos.StrClase = TblClasesProducto.StrIdClase" & vbCrLf
				FilClaseProducto.StrRelacion2 = "LEFT JOIN TblClases as TblClasesProducto on TblPresupuestoVentas.StrDato0 = TblClasesProducto.StrIdClase" & vbCrLf
				FilSucursal.StrRelacion1 = "LEFT JOIN TblSucursales ON TblDocumentos.IntEmpresa= TblSucursales.IntEmpresa and TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal " & vbCrLf
				FilSucursal.StrRelacion2 = "LEFT JOIN TblSucursales ON TblPresupuestoVentas.IntEmpresa = TblSucursales.IntEmpresa And TblPresupuestoVentas.StrSucursal = TblSucursales.StrIdSucursal " & vbCrLf
				FilCCosto.StrRelacion1 = "LEFT JOIN TblCCosto ON TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa And TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
				FilCCosto.StrRelacion2 = "LEFT JOIN TblCCosto ON TblPresupuestoVentas.IntEmpresa = TblCCosto.IntEmpresa and TblPresupuestoVentas.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
				FilSubCCosto.StrRelacion1 = "LEFT JOIN TblSubCCosto ON TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
				FilSubCCosto.StrRelacion2 = "LEFT JOIN TblSubCCosto ON TblPresupuestoVentas.IntEmpresa = TblSubCCosto.IntEmpresa And  TblPresupuestoVentas.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf

				FilSucursalDet.StrRelacion1 = "LEFT JOIN TblSucursales as TblSucursalesDet  ON TblDetalleDocumentos.IntEmpresa = TblSucursalesDet.IntEmpresa And  TblDetalleDocumentos.StrSucursal = TblSucursalesDet.StrIdSucursal " & vbCrLf
				FilSucursalDet.StrRelacion2 = "LEFT JOIN TblSucursales AS TblSucursalesDet ON TblPresupuestoVentas.IntEmpresa = TblSucursalesDet.IntEmpresa And  TblPresupuestoVentas.StrSucursal = TblSucursalesDet.StrIdSucursal " & vbCrLf
				FilCCostoDet.StrRelacion1 = "LEFT JOIN TblCCosto AS TblCCostoDet ON TblDetalleDocumentos.IntEmpresa = TblCCostoDet.IntEmpresa And  TblDetalleDocumentos.StrCCosto = TblCCostoDet.StrIdCCosto" & vbCrLf
				FilCCostoDet.StrRelacion2 = "LEFT JOIN TblCCosto AS TblCCostoDet ON TblPresupuestoVentas.IntEmpresa = TblCCostoDet.IntEmpresa and TblPresupuestoVentas.StrCCosto = TblCCostoDet.StrIdCCosto" & vbCrLf
				FilSubCCostoDet.StrRelacion1 = "LEFT JOIN TblSubCCosto  As  TblSubCCostoDet ON TblDetalleDocumentos.IntEmpresa = TblSubCCostoDet.IntEmpresa and TblDetalleDocumentos.StrSubCCosto = TblSubCCostoDet.StrIdSubCCosto" & vbCrLf
				FilSubCCostoDet.StrRelacion2 = "LEFT JOIN TblSubCCosto  AS TblSubCCostoDet ON TblPresupuestoVentas.IntEmpresa = TblSubCCostoDet.IntEmpresa and TblPresupuestoVentas.StrSubCCosto = TblSubCCostoDet.StrIdSubCCosto" & vbCrLf

				FilProducto.StrRelacion1 = "LEFT JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				FilProducto.StrRelacion2 = "LEFT JOIN TblProductos ON TblPresupuestoVentas.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				FilLinea.StrRelacion1 = "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
				FilLinea.StrRelacion2 = FilLinea.StrRelacion1 & vbCrLf
				FilProdParametro1.StrRelacion1 = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" & vbCrLf
				FilProdParametro1.StrRelacion2 = FilProdParametro1.StrRelacion1 & vbCrLf

				FilProdParametro2.StrRelacion1 = "LEFT JOIN TblProdParametro2 ON TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro" & vbCrLf
				FilProdParametro2.StrRelacion2 = FilProdParametro2.StrRelacion1 & vbCrLf
				FilProdParametro3.StrRelacion1 = "LEFT JOIN TblProdParametro3 ON TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro" & vbCrLf
				FilProdParametro3.StrRelacion2 = FilProdParametro3.StrRelacion1 & vbCrLf
				FilProdParametro4.StrRelacion1 = "LEFT JOIN TblProdParametro4 ON TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro" & vbCrLf
				FilProdParametro4.StrRelacion2 = FilProdParametro4.StrRelacion1 & vbCrLf
				FilProdParametro5.StrRelacion1 = "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" & vbCrLf
				FilProdParametro5.StrRelacion2 = FilProdParametro5.StrRelacion1 & vbCrLf
				FilProdParametro6.StrRelacion1 = "LEFT JOIN TblProdParametro6 ON TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro" & vbCrLf
				FilProdParametro6.StrRelacion2 = FilProdParametro6.StrRelacion1 & vbCrLf

				FilLote.StrRelacion1 = "LEFT JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto and TblDetalleDocumentos.Strlote = TblLotes.StrLote and  TblDetalleDocumentos.StrTalla = TblLotes.StrTalla and TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
				FilLote.StrRelacion2 = "LEFT JOIN TblLotes ON TblPresupuestoVentas.StrProducto = TblLotes.StrProducto and TblPresupuestoVentas.Strlote = TblLotes.StrLote and  TblPresupuestoVentas.StrTalla = TblLotes.StrTalla and TblPresupuestoVentas.StrColor = TblLotes.StrColor" & vbCrLf

				FilTalla.StrRelacion1 = "LEFT JOIN TblTallas ON TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla " & vbCrLf
				FilTalla.StrRelacion2 = "LEFT JOIN TblTallas ON TblPresupuestoVentas.StrTalla = TblTallas.StrIdTalla " & vbCrLf

				FilColor.StrRelacion1 = "LEFT JOIN TblColores ON TblDetalleDocumentos.StrColor = TblColores.StrIdColor " & vbCrLf
				FilColor.StrRelacion2 = "LEFT JOIN TblColores ON TblPresupuestoVentas.StrColor = TblColores.StrIdColor " & vbCrLf

				FilGrupo.StrRelacion1 = "LEFT JOIN TblGrupos On TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
				FilGrupo.StrRelacion2 = FilGrupo.StrRelacion1 & vbCrLf
				FilTipo.StrRelacion1 = "LEFT JOIN TblTipos On TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
				FilTipo.StrRelacion2 = FilTipo.StrRelacion1 & vbCrLf
				FilInmueble.StrRelacion1 = "LEFT JOIN TblLocales On TblLocales.StrIdLocal = TblDocumentos.StrLocal" & vbCrLf
				FilInmuebleC.StrRelacion1 = "LEFT JOIN TblLocales As Locales On Locales.StrIdLocal = TblDocumentos.StrLocal" & vbCrLf
				FilSaldoInv.StrRelacion1 = "LEFT JOIN QrySaldosInvCant  TblSaldos On TblDocumentos.IntEmpresa = TblSaldos.IntEmpresa And TblDocumentos.IntAno = TblSaldos.IntAno And TblDocumentos.IntPeriodo = TblSaldos.Intperiodo  And TblDetalleDocumentos.StrProducto =  Tblsaldos.StrProducto" & vbCrLf
				FilSaldoInv.StrRelacion2 = "LEFT JOIN QrySaldosInvCant TblSaldos On TblPresupuestoVentas.IntEmpresa = TblSaldos.IntEmpresa And  TblPresupuestoVentas.IntAno = TblSaldos.IntAno And TblPresupuestoVentas.IntPeriodo = TblSaldos.Intperiodo  And TblPresupuestoVentas.StrProducto =  Tblsaldos.StrProducto" & vbCrLf

				'FilPago.StrRelacion1 = "LEFT JOIN TblDetallePagos ON TblCartera.IntEmpresa = TblDetallePagos.IntEmpresa and TblCartera.IntTransaccion = TblDetallePagos.IntTransaccion And TblCartera.IntDocumento = TblDetallePagos.IntDocumento And TblCartera.IntCuota = TblDetallePagos.IntCuota" & vbCrLf
				FilDocPago.StrRelacion1 = "LEFT JOIN TblDocPagos ON TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo And TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" & vbCrLf
			Case "Saldos de Inventario"
				FilLote.StrRelacion1 = "INNER JOIN TblLotes ON TblSaldosInv.StrProducto = TblLotes.StrProducto and TblSaldosInv.StrLote = TblLotes.StrLote And TblSaldosInv.StrTalla = TblLotes.StrTalla And TblSaldosInv.StrColor = TblLotes.StrColor" & vbCrLf
				FilTalla.StrRelacion1 = "lEFT JOIN TblTallas ON TblSaldosInv.StrTalla = TblTallas.StrIdTalla" & vbCrLf
				FilColor.StrRelacion1 = "lEFT JOIN TblColores ON TblSaldosInv.StrColor = TblColores.StrIdColor" & vbCrLf
				FilLinea.StrRelacion1 = "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
				FilGrupo.StrRelacion1 = "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
				FilClase.StrRelacion1 = "LEFT JOIN TblClases on TblProductos.StrClase = TblClases.StrIdClase" & vbCrLf
				FilProducto.StrRelacion1 = "Inner Join TblProductos On TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				FilProdParametro1.StrRelacion1 = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" & vbCrLf
				FilProdParametro1.StrRelacion2 = FilProdParametro1.StrRelacion1 & vbCrLf

				FilProdParametro2.StrRelacion1 = "LEFT JOIN TblProdParametro2 ON TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro" & vbCrLf
				FilProdParametro2.StrRelacion2 = FilProdParametro2.StrRelacion1 & vbCrLf
				FilProdParametro3.StrRelacion1 = "LEFT JOIN TblProdParametro3 ON TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro" & vbCrLf
				FilProdParametro3.StrRelacion2 = FilProdParametro3.StrRelacion1 & vbCrLf
				FilProdParametro4.StrRelacion1 = "LEFT JOIN TblProdParametro4 ON TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro" & vbCrLf
				FilProdParametro4.StrRelacion2 = FilProdParametro4.StrRelacion1 & vbCrLf
				FilProdParametro5.StrRelacion1 = "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" & vbCrLf
				FilProdParametro5.StrRelacion2 = FilProdParametro5.StrRelacion1 & vbCrLf
				FilProdParametro6.StrRelacion1 = "LEFT JOIN TblProdParametro6 ON TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro" & vbCrLf
				FilPrecio1.StrRelacion1 = "" & vbCrLf

			Case "Generador de Reportes"
				FilSucursal.StrRelacion1 = "INNER JOIN TblSucursales On TmpInforme.Sucursal = TblSucursales.StrIdSucursal And TblSucursales.IntEmpresa =  " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				FilCCosto.StrRelacion1 = "INNER JOIN TblCCosto On TmpInforme.CCosto = TblCCosto.StrIdCCosto And  TblCCosto.IntEmpresa =  " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				FilSubCCosto.StrRelacion1 = "INNER JOIN TblSubCCosto On TmpInforme.SubCCosto = TblSubCCosto.StrIdSubCCosto And  TblSubCCosto.IntEmpresa =  " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Case "Indicadores"
				FilSucursal.StrRelacion1 = "INNER JOIN TblSucursales On TblVariablesDetalle.IntEmpresa = TblSucursales.IntEmpresa And  TblVariablesDetalle.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
				FilCCosto.StrRelacion1 = "INNER JOIN TblCCosto On TblVariablesDetalle.IntEmpresa = TblCCosto.IntEmpresa And  TblVariablesDetalle.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
				FilSubCCosto.StrRelacion1 = "INNER JOIN TblSubCCosto On TblVariablesDetalle.IntEmpresa = TblSubCCosto.IntEmpresa And TblVariablesDetalle.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
				FilReferencia.StrRelacion1 = "INNER JOIN TblReferencias On TblVariablesDetalle.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
				FilIndicador.StrRelacion1 = "INNER JOIN TblVariables On TblVariablesDetalle.IntVariable = TblVariables.IntIdVariable" & vbCrLf
				FilArea.StrRelacion1 = "INNER JOIN TblAreas On TblVariables.StrArea = TblAreas.StrIdArea" & vbCrLf

			Case "Saldos"
				'FilCuenta.StrRelacion = "INNER join tblPlanContable On  tblconsaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf

				FilTercero.StrRelacion1 = "INNER JOIN TblTerceros On TblConsaldos.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
				FilSucursal.StrRelacion1 = "INNER JOIN TblSucursales On TblConsaldos.IntEmpresa = TblSucursales.IntEmpresa And TblConsaldos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
				FilCCosto.StrRelacion1 = "INNER JOIN TblCCosto On  TblConsaldos.IntEmpresa = TblCCosto.IntEmpresa And TblConsaldos.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
				FilSubCCosto.StrRelacion1 = "INNER JOIN TblSubCCosto On TblConsaldos.IntEmpresa = TblSubCCosto.IntEmpresa And TblConsaldos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
			Case "Evaluacion Desempeño"
				FilEmpleado.StrRelacion1 = "INNER JOIN TblEmpleados On  TblEmpleadoEvaluacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				FilEvaluacion.StrRelacion1 = "INNER JOIN TblEvaluacion On  TblEmpleadoEvaluacion.IntEvaluacion = TblEvaluacion.IntIdEvaluacion" & vbCrLf
				'agrega 
				FilSucursal.StrRelacion1 = "INNER JOIN TblSucursales On TblEmpleados.IntEmpresa = TblSucursales.IntEmpresa And TblEmpleados.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
				FilCCosto.StrRelacion1 = "INNER JOIN TblCCosto On TblEmpleados.IntEmpresa  = TblCCosto.IntEmpresa And  TblEmpleados.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
				FilSubCCosto.StrRelacion1 = "INNER JOIN TblSubCCosto On TblEmpleados.IntEmpresa = TblSubCCosto.IntEmpresa And TblEmpleados.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
			Case "Produccion"
				FilAnimal1.StrRelacion1 = "INNER JOIN TblAnimales On  TblProduccion.Animal = TblAnimales.IdAnimal" & vbCrLf
			Case "Pagos"
				FilTransaccion.StrRelacion1 = "LEFT JOIN TblTransacciones On TblDocumentosPago.IntTransaccion = TblTransacciones.IntIdTransaccion And TblDocumentosPago.IntEmpresa = TblTransacciones.IntEmpresa" & vbCrLf
				FilTransaccion.StrRelacion2 = "LEFT JOIN TblTransacciones On TblForPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion And TblForPagos.IntEmpresa = TblTransacciones.IntEmpresa" & vbCrLf
				FilFormaPago.StrRelacion1 = "LEFT JOIN TblFormasdePago On TblDocumentosPago.IntForPago = TblFormasdePago.IntIdFormaPago" & vbCrLf
				FilFormaPago.StrRelacion2 = "LEFT JOIN TblFormasdePago On TblForPagos.IntForPago = TblFormasdePago.IntIdFormaPago" & vbCrLf
			Case "Saldos vs Ord. Compra"
				' FilBodega.StrRelacion1 = "INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				FilClase.StrRelacion1 = "LEFT JOIN TblClases on TblProductos.StrClase = TblClases.StrIdClase" & vbCrLf
				FilColor.StrRelacion1 = "LEFT JOIN TblColores ON TblDetalleDocumentos.StrColor = TblColores.StrIdColor " & vbCrLf
				FilGrupo.StrRelacion1 = "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
				FilLinea.StrRelacion1 = "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
				FilLote.StrRelacion1 = "INNER JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto and TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
				'FilMinimo.StrRelacion1 = "INNER JOIN TblMaximoMinimo ON TblProductos.StrIdProducto = TblMaximoMinimo.StrProducto and TblMaximoMinimo.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				FilProdParametro1.StrRelacion1 = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" & vbCrLf
				FilProdParametro2.StrRelacion1 = "LEFT JOIN TblProdParametro2 ON TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro" & vbCrLf
				FilProdParametro3.StrRelacion1 = "LEFT JOIN TblProdParametro3 ON TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro" & vbCrLf
				FilProdParametro4.StrRelacion1 = "LEFT JOIN TblProdParametro4 ON TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro" & vbCrLf
				FilProdParametro5.StrRelacion1 = "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" & vbCrLf
				FilProdParametro6.StrRelacion1 = "LEFT JOIN TblProdParametro6 ON TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro" & vbCrLf
				'FilProducto.StrRelacion1 = "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				' FilProductoPpal.StrRelacion1 = "INNER JOIN TblEnsamble  On TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
				' FilProductoPpal.StrRelacion1 += "INNER JOIN TblProductos As TblProductosPpal On TblEnsamble.StrProductoPpal = TblProductosPpal.StrIdProducto" & vbCrLf
				FilTalla.StrRelacion1 = "LEFT JOIN TblTallas ON TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla " & vbCrLf
				FilTarifaIva.StrRelacion1 = "INNER JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
				FilTipo.StrRelacion1 = "LEFT JOIN TblTipos On TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
			Case Else
				Cl_FuncionesForms.NoCampo()

		End Select
	End Sub

	Private Sub CmdConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsulta.Click
		CargarInforme(True)


	End Sub

	Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
		GrabarPlantilla()
		'CargarPlantilla()
		'CargarPlantillas(CboPlantilla, CboConsulta.Text)

	End Sub
	Private Function GrabarPlantilla() As Boolean
		Dim Strsql As String
		Dim Consulta As String
		Dim Plantilla As String
		Dim Campo As String = ""
		Dim Indice As Integer
		Dim Intervalo As Integer
		Dim Area As Integer
		Dim Ancho As Integer
		Dim ValorCampo As String = String.Empty


		Try
			Consulta = CboConsulta.Text
			Plantilla = CboPlantilla.Text
			If Len(Plantilla) = 0 Then

			End If
			EliminarPlantilla()

			Dim j As Integer

			For j = 0 To HgiPivote1.Fields.Count - 1
				ValorCampo = ""
				Area = PivotArea.ColumnArea
				Campo = HgiPivote1.Fields(j).Caption

				Area = HgiPivote1.Fields(j).Area
				Indice = HgiPivote1.Fields(j).AreaIndex
				Intervalo = HgiPivote1.Fields(j).GroupInterval
				Ancho = HgiPivote1.Fields(j).Width

				Select Case Campo
					Case "%P Valor", "Valor", "Dif", "ValorUnitario", "Cantidad", "Ppto", "PptoCant", "Cump", "%P Comprar", "Comprar", "Salida", "Requerimiento", "Dias", "SaldoFinal", "Promedio"
					Case Else
						'se valida si el filtro tiene alguna seleccion en los campos
						If HgiPivote1.Fields(j).FilterValues.HasFilter Then
							'Obtiene los campos seleccionas como filtro de busqueda
							For Each item As String In HgiPivote1.Fields(j).FilterValues.ValuesIncluded
								ValorCampo += item & ","
							Next
						End If

				End Select


				Try
					'Elimina la coma del ultimo campo concatenado
					ValorCampo = ValorCampo.Substring(0, ValorCampo.Length - 1)
				Catch ex As Exception

				End Try


				Strsql = "Insert into TblPlantillasGr(Aplicacion,Grafico,Usuario,Plantilla,Campo,Area,Indice,Intervalo,Ancho,ValorCampo)" & vbCrLf
				Strsql += "Select " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
				Strsql += ",'" & Consulta & "'" & vbCrLf
				Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
				Strsql += ",'" & Plantilla & "'" & vbCrLf
				Strsql += ",'" & Campo & "'" & vbCrLf
				Strsql += "," & Area & vbCrLf
				Strsql += "," & Indice & vbCrLf
				Strsql += "," & Intervalo & vbCrLf
				Strsql += "," & Ancho & vbCrLf
				Strsql += ",'" & ValorCampo & "'" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 0)

			Next

			Cl_FuncionesForms.MensajeSatisfactorio("Se creo correctamente la plantilla")
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function

	Private Function EliminarPlantilla() As Boolean
		Dim Strsql As String
		Dim Consulta As String
		Dim Plantilla As String

		Consulta = CboConsulta.Text
		Plantilla = CboPlantilla.Text
		Strsql = "Delete From TblPlantillasGr" & vbCrLf
		Strsql += "Where Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		Strsql += "And Grafico ='" & Consulta & "'" & vbCrLf
		Strsql += "And Plantilla ='" & Plantilla & "'" & vbCrLf
		Strsql += "And Usuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
	End Function
	Private Sub CargarPlantillas(ByRef Combo As HgiCombo, ByVal PConsulta As String)



		Dim J As Integer
		Dim Strsql As String
		Dim Plantilla As String = ""




		Strsql = "Select Plantilla" & vbCrLf
		Strsql += "From TblPlantillasGr" & vbCrLf
		Strsql += "Where Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		Strsql += "And Grafico ='" & PConsulta & "'" & vbCrLf
		Strsql += "And Usuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		Strsql += "Group By Plantilla" & vbCrLf



		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		Combo.Properties.Items.Clear()

		For J = 0 To Lector.Rows.Count - 1
			Plantilla = Lector.Rows(J)("Plantilla")
			Combo.Properties.Items.Add(Plantilla)
		Next J



		'dt = Cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")
		'dt = Cmd.SelectSql(Strsql)
		'Cl_Funciones.CargarDatosCombo(Combo, dt)
	End Sub
	Private Sub CargarPlantilla()
		Dim Strsql As String

		Dim Consulta As String
		Dim Plantilla As String
		Dim Campo As String
		Dim Area As Integer
		Dim Ancho As Integer
		Dim ValorCampo As String = ""

		Dim Intervalo As Integer
		Dim Varia As Boolean = False
		Try
			Cl_Funciones.IniciarBarrarProgreso("Cargando Plantilla", True, False)

			'CboCampoVar.SelectedIndex = -1
			Consulta = CboConsulta.Text
			Plantilla = CboPlantilla.Text



			Strsql = "Select Plantilla" & vbCrLf
			Strsql += ",Campo" & vbCrLf
			Strsql += ",Area" & vbCrLf
			Strsql += ",Ancho" & vbCrLf
			Strsql += ",Intervalo" & vbCrLf
			Strsql += ",ValorCampo" & vbCrLf
			Strsql += "From TblPlantillasGr" & vbCrLf
			Strsql += "Where Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
			Strsql += "And Grafico ='" & Consulta & "'" & vbCrLf
			Strsql += "And Plantilla ='" & Plantilla & "'" & vbCrLf
			Strsql += "And Usuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			Strsql += "Order By area,Indice" & vbCrLf
			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			IniciaGrafico(True)
			Dim J As Integer
			SwFiltro = False
			IVar = 0
			For J = 0 To Lector.Rows.Count - 1
				Campo = Lector.Rows(J)("Campo")
				Ancho = Lector.Rows(J)("Ancho")
				Area = Lector.Rows(J)("Area")
				Try
					ValorCampo = Lector.Rows(J)("ValorCampo")
				Catch ex As Exception

				End Try



				'Longitud = InStr(Campo, "% Var")
				'If Longitud > 0 Then
				'Campo = Mid(Campo, 6)
				'End If

				Intervalo = Lector.Rows(J)("Intervalo")
				If InStr(Campo, "#") > 0 Then
					IVar = J
					Varia = True
				End If
				If InStr(Campo, "%") > 0 Then
					IVar = J
					Varia = True
				End If
				CrearFiltro(Campo, Ancho, Area, Intervalo, ValorCampo)
				If Varia = True Then
					Dim StrCampovar As String
					Dim Strvariacion As String
					Strvariacion = Mid(Campo, 1, 2)
					StrCampovar = Mid(Campo, 4)


					CboVariacion.EditValue = 0
					CboCampoVar.Text = StrCampovar
					Select Case Strvariacion
						Case "#V"
							CboVariacion.EditValue = 1
						Case "%P"
							CboVariacion.EditValue = 2
						Case "%C"
							CboVariacion.EditValue = 3
						Case "%F"
							CboVariacion.EditValue = 4
					End Select
					'CboVariacion.Text = cbovar1



				End If
			Next J
		Catch ex As Exception

		End Try
		If SwFiltro Then
			CargarInforme(False)
		End If
		Cl_Funciones.PararBarraProgreso()


		'CboCampoVar.SelectedIndex = CboCampoVar.Properties.Items.Count - 1


	End Sub
	Private Sub CargarPlantillaDefault()
		IniciaGrafico(True)
		SwFiltro = False


		Select Case CboConsulta.Text
			Case "Ventas", "Documentos", "Cartera", "Cuenta por Pagar", "Pagos", "Saldos de Cartera"
				CrearFiltro("#V", 0, 2, 0)
				CrearFiltro("Valor", 0, 3, 0)
			Case "Produccion"
				CrearFiltro("#V", 0, 2, 0)
				CrearFiltro("Valor", 0, 3, 0)

			Case "Generador de Reportes"
				CrearFiltro("#V", 0, 2, 0)
				CrearFiltro("Valor", 0, 3, 0)

			Case "Indicadores"
				CrearFiltro("#V", 0, 2, 0)
				CrearFiltro("Valor", 0, 3, 0)

			Case "Saldos de Inventario"
				CrearFiltro("#V", 0, 2, 0)
				CrearFiltro("Valor", 0, 3, 0)
			Case "Saldos"
				CrearFiltro("#V", 0, 2, 0)
				CrearFiltro("Valor", 0, 3, 0)

			Case "Evaluacion Desempeño"
				CrearFiltro("#V", 0, 2, 0)
				CrearFiltro("Valor", 0, 3, 0)
			Case "Saldos vs Ord. Compra"
				CrearFiltro("#V", 0, 2, 0)
				CrearFiltro("Comprar", 0, 3, 0)
				SwFiltro = False
			Case "[Vacío]", ""
			Case Else
				Cl_FuncionesForms.NoCampo()
		End Select



		If SwFiltro Then
			CargarInforme(False)
		End If



	End Sub


	Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
		EliminarPlantilla()
		CboPlantilla.Text = ""
		CargarPlantillas(CboPlantilla, CboConsulta.Text)
	End Sub

	Private Sub CboPlantilla_TeclaEnter(ByVal Sender As Object) Handles CboPlantilla.TeclaEnter
		If CboPlantilla.Text <> "" Then
			CargarPlantilla()
		End If
	End Sub


	Private Sub CboModelo3D_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		CambiaOpcionesGrafico()
	End Sub

	Private Sub TxtTitulo_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TxtTitulo.EditValueChanged
		CambiaOpcionesGrafico()
	End Sub

	Private Sub cbLabelPosition_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboPosicionEtiqueta.SelectedIndexChanged
		CambiaOpcionesGrafico()
	End Sub

	Private Sub ChkMarcador_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkMarcador.CheckedChanged
		CambiaOpcionesGrafico()
	End Sub

	Private Sub ChkDatos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		CambiaOpcionesGrafico()
	End Sub


	Private Sub RgPanel_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgPanel1.SelectedIndexChanged
		CambiaOpcionesGrafico()
	End Sub

	Private Sub HgiTab1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiTab1.Click

	End Sub



	Private Sub SpnTopN_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SpnTopN1.EditValueChanged
		CambiaOpcionesGrafico()
	End Sub

	Private Sub BarraTipoGrafico1_Click(sender As Object, e As EventArgs) Handles BarraTipoGrafico1.Click

	End Sub

	Private Sub XtraTabPage1_Paint(sender As Object, e As PaintEventArgs) Handles XtraTabPage1.Paint

	End Sub

	Private Sub DatFechaI_EditValueChanged(sender As Object, e As EventArgs) Handles DatFechaI.EditValueChanged

	End Sub

	Private Sub HgiPivote1_Click(sender As Object, e As EventArgs) Handles HgiPivote1.Click

	End Sub
End Class
Public NotInheritable Class PieExplodingHelper
	Private Sub New()
	End Sub
	Private Shared Function CreateFilter(ByVal mode As String) As SeriesPointFilter
		Return New SeriesPointFilter(SeriesPointKey.Argument, DataFilterCondition.Equal, mode)
	End Function
	Private Shared Sub ApplyFilterMode(ByVal view As PieSeriesViewBase, ByVal mode As String)
		view.ExplodedPointsFilters.Clear()
		view.ExplodedPointsFilters.Add(CreateFilter(mode))
		view.ExplodeMode = PieExplodeMode.UseFilters
	End Sub


	Public Const None As String = "Ninguno"
	Public Const All As String = "Todos"
	Public Const MinValue As String = "Mínimo"
	Public Const MaxValue As String = "Máximo"
	Public Const Custom As String = "Personalizado"

	Public Shared Function CreateModeList(ByVal points As SeriesPointCollection, ByVal supportCustom As Boolean) As List(Of String)
		Dim list As New List(Of String)()
		list.Add(None)
		list.Add(All)
		list.Add(MinValue)
		list.Add(MaxValue)
		For Each point As SeriesPoint In points
			list.Add(point.Argument)
		Next point
		If supportCustom Then
			list.Add(Custom)
		End If
		Return list
	End Function
	Public Shared Sub ApplyMode(ByVal view As PieSeriesViewBase, ByVal mode As String)
		Select Case mode
			Case Custom
			Case None
				view.ExplodeMode = PieExplodeMode.None
			Case All
				view.ExplodeMode = PieExplodeMode.All
			Case MinValue
				view.ExplodeMode = PieExplodeMode.MinValue
			Case MaxValue
				view.ExplodeMode = PieExplodeMode.MaxValue
			Case Else
				ApplyFilterMode(view, mode)
		End Select
	End Sub




End Class






