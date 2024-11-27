Option Strict Off
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Threading
Imports DevExpress.XtraReports.UI
Imports System.IO
Imports System.Drawing
Imports DevExpress.XtraScheduler
Imports DevExpress.XtraScheduler.UI

Public Class FrmProductos
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	''' <summary>
	''' Comando con dataset
	''' </summary>
	''' <remarks></remarks>
	Public CMD As Cl_EjecutarSQL
	Public CmdPresentacion As Cl_EjecutarSQL
	Public CMDEquivalentes As Cl_EjecutarSQL
	Public CMDProductoRelacionado As Cl_EjecutarSQL
	Public CMDProductoMasRentables As Cl_EjecutarSQL
	Public CMDProductoVentaCruzada As Cl_EjecutarSQL
	Public CmdMaxMin As Cl_EjecutarSQL
	Public CmdLotes As Cl_EjecutarSQL
	Public CmdSaldos As Cl_EjecutarSQL
	Public CmdEntradas As Cl_EjecutarSQL
	Public CmdSalidas As Cl_EjecutarSQL
	Public CmdActividad As Cl_EjecutarSQL
	Public CmdProveedores As Cl_EjecutarSQL
	Public CmdRangoPrecio As Cl_EjecutarSQL
	'Public CMD4 As Cl_EjecutarSQL
	''' <summary>
	''' Sql de la Maestra
	''' </summary>
	''' <remarks></remarks>
	Dim StrSQL As String
	Private CtrlForma As Ctrl_Productos
	''' <summary>
	''' Binding Source
	''' </summary>
	''' <remarks></remarks>
	Public LECTOR As BindingSource
	Public TxtCosto As New HgiText
	Public IntActualizaPrecio1 As Byte
	Public IntActualizaConPrecio1 As Byte
	Public IntPorPrecio2 As Double
	Public IntPorPrecio3 As Double
	Public IntPorPrecio4 As Double
	Public IntPorPrecio5 As Double
	Public IntPorPrecio6 As Double
	Public IntPorPrecio7 As Double
	Public IntPorPrecio8 As Double
	Public IntPrecio1 As Double
	Public IntPrecio2 As Double
	Public IntPrecio3 As Double
	Public IntPrecio4 As Double
	Public IntPrecio5 As Double
	Public IntPrecio6 As Double
	Public IntPrecio7 As Double
	Public IntPrecio8 As Double
	Public PstrCampo As String = ""


	'impresion

	Public Reporte As XtraReport
	Public Destino As Integer
	Public IntFormato As Integer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoProducto")
	Public FormatoCargado As Boolean = False
	Public trd As Thread
	'Public IntTipoFormato As Integer
	Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Public CmdImagenes As Cl_EjecutarSQL
	Public CmdArbolCategoria1 As Cl_EjecutarSQL
	'Public CmdProductosCategoria1 As Cl_EjecutarSQL
	Public IntDocConsultaXUsuario As Byte = Cl_FuncionesBD.GetEmpresaCampoByte("IntDocConsultaXUsuario")
	Public StrVendedor As String = Cl_VariablesGlobales.Usuario.Vendedor

	Dim WithEvents FuncionesHardware As New Cl_FuncionesHardware(Cl_VariablesGlobales.PuertoBalanza)
	Delegate Sub DelegadoPuertoPr()
	Public StrDatoPuerto As String
	Dim IntPoneDefaults As Integer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntDefaultReg")

	Public dtImagen As DataTable = New DataTable()
	Public CmdImgEncabezado As Cl_EjecutarSQL

	Public CargaDatos As Boolean = True

#End Region

#Region "Eventos Básicos que se deben implementar"

	Private Sub FrmProductos_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
		'FuncionesHardware.CerrarPuertoSerial()
		'FuncionesHardware = Nothing
		''HgiNavegar1.Salir
		'Dispose()
		'LECTOR.Dispose()
		Try
			Salir_gen()
		Catch ex As Exception

		End Try



	End Sub
	Private Sub Salir_gen()
		FuncionesHardware.CerrarPuertoSerial()
		FuncionesHardware = Nothing
		'HgiNavegar1.Salir
		Dispose()
		LECTOR.Dispose()
		'If producto_F11 = True
		'	producto_F11 = False
		'	Codigo_prod_F11 = ""
		'End If
	End Sub

	Public Sub Salir()
		Salir_gen()
	End Sub

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		CmdArbolCategoria1 = New Cl_EjecutarSQL()
		CtrlForma = New Ctrl_Productos(Me)
		Try

			Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton
			FormatoBtn = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
			FormatoBtn.Buttons.Add(Boton1)
			FormatoBtn.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.SpinUp
			FormatoBtn.Buttons.Item(0).ToolTip = "Cargar Archivo"
			FormatoBtn.Buttons.Item(0).Visible = True
			FormatoBtn.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
			FormatoBtn.Buttons.Item(1).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
			FormatoBtn.Buttons.Item(1).ToolTip = "Visualizar Archivo"
			FormatoBtn.Buttons.Item(1).Visible = False
			With CmdArbolCategoria1
				.da.UpdateCommand = .SqlUpdate
				.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@producto", SqlDbType.NVarChar, 50, "producto"))
				.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@categoria", SqlDbType.NVarChar, 50, "categoria"))
				.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@asociado", SqlDbType.Bit, 8, "asociado"))
			End With

			StrSQL = "Update TblProductosXCategoria" & vbCrLf
			StrSQL += "Set IntValor=@asociado" & vbCrLf
			StrSQL += "Where StrProducto=@producto" & vbCrLf
			StrSQL += "And StrCategoria=@categoria" & vbCrLf
			CmdArbolCategoria1.SqlUpdate.CommandText = StrSQL
			StrSQL = ""
			'Inactiva los botones del visor de imagenes para E-Commerce
			HgiImagenes.CmdCargarImagen.Visible = False
			HgiImagenes.CmdEliminarImagen.Visible = False

			With CboVisibilidad
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("Visibilidad")
				.Inicializa1()
			End With

			With CboCaptura
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("CapturaCantidad")
				.Inicializa1()

			End With

			With CboAIU
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("AIU")
				.Inicializa1()

			End With



			'Ocultas las pestañas E-Commerse y Lista de Precios
			If Cl_VariablesGlobales.IdEdicion <= 2 Then
				Tab.TabPages(5).PageVisible = False
				Tab.TabPages(6).PageVisible = False
				Tab.TabPages(7).PageVisible = False
				Tab.TabPages(10).PageVisible = False
			End If

			If Cl_VariablesGlobales.IdEdicion <= 2 Then
				TxtPorDesc1.Enabled = False
				TxtPorDesc2.Enabled = False
				TxtPorDesc3.Enabled = False
				TxtPorDesc4.Enabled = False
				TxtPorDesc5.Enabled = False
				TxtPorDesc6.Enabled = False
				TxtPorDesc7.Enabled = False
				TxtPorDesc8.Enabled = False
			End If


			'Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10115")
			If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						TxtCosto.P_Muestra = False

						Cl_Versiones.ActivarOpcionesxCampo(TxtCosto, "1011501")
						Cl_Versiones.ActivarOpcionesxCampo(TxtDescuento, "1011502")
						Cl_Versiones.ActivarOpcionesxCampo(TxtDescuentoMax, "1011503")
						Cl_Versiones.ActivarOpcionesxCampo(TxtMargen, "1011504")
						Cl_Versiones.ActivarOpcionesxCampo(TxtUtilidad, "1011504")
						Cl_Versiones.ActivarOpcionesxCampo(TxtValorUltimaEntrada, "1011505")

					Case 4
						TxtCosto.P_Muestra = False
						Cl_Versiones.ActivarOpcionesxCampo(TxtCosto, "4011501")
						Cl_Versiones.ActivarOpcionesxCampo(TxtDescuento, "4011502")
						Cl_Versiones.ActivarOpcionesxCampo(TxtDescuentoMax, "4011503")
						Cl_Versiones.ActivarOpcionesxCampo(TxtMargen, "4011504")
						Cl_Versiones.ActivarOpcionesxCampo(TxtUtilidad, "4011504")
						Cl_Versiones.ActivarOpcionesxCampo(TxtValorUltimaEntrada, "4011506")

				End Select

			End If

			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 1
					'Validación de edicion para mostrar Imagenes
					If Cl_VariablesGlobales.IdEdicion <= 1 Then
						HgiImagen.Visible = False
					End If
				Case 4
					'Validación de edicion para mostrar Imagenes
					If Cl_VariablesGlobales.IdEdicion <= 2 Then
						HgiImagen.Visible = False
					End If
			End Select

			Dim I As Integer
			For I = 1 To 9
				Select Case I
					Case 1
						CtrlForma.PonerLabels(LblDato1, Dato1, I)
						LblDato1.Text = Cl_VariablesGlobales.ProdDato1
					Case 2
						CtrlForma.PonerLabels(LblDato2, Dato2, I)
						LblDato2.Text = Cl_VariablesGlobales.ProdDato2
					Case 3
						CtrlForma.PonerLabels(LblDato3, Dato3, I)
						LblDato3.Text = Cl_VariablesGlobales.ProdDato3
					Case 4
						CtrlForma.PonerLabels(LblDato4, Dato4, I)
						LblDato4.Text = Cl_VariablesGlobales.ProdDato4
					Case 5
						CtrlForma.PonerLabels(LblDato5, Dato5, I)
						LblDato5.Text = Cl_VariablesGlobales.ProdDato5
					Case 6
						CtrlForma.PonerLabels(LblDato6, Dato6, I)
						LblDato6.Text = Cl_VariablesGlobales.ProdDato6
					Case 7
						CtrlForma.PonerLabels(LblDato7, Dato7, I)
						LblDato7.Text = Cl_VariablesGlobales.ProdDato7
					Case 8
						CtrlForma.PonerLabels(LblDato8, Dato8, I)
						LblDato8.Text = Cl_VariablesGlobales.ProdDato8
					Case 9
						CtrlForma.PonerLabels(LblDato9, Dato9, I)
						LblDato9.Text = Cl_VariablesGlobales.ProdDato9
				End Select

			Next
			TblProdParametro1.titulo = Cl_VariablesGlobales.ProdParametro1
			'HgiText1.Tag = "TblProductos,TblProductosEquivalentes,TblProductosPr"
			If TblProdParametro1.titulo = "" Then
				TblProdParametro1.Visible = False

			End If
			TblProdParametro2.titulo = Cl_VariablesGlobales.ProdParametro2
			If TblProdParametro2.titulo = "" Then
				TblProdParametro2.Visible = False
			End If

			TblProdParametro3.titulo = Cl_VariablesGlobales.ProdParametro3
			If TblProdParametro3.titulo = "" Then
				TblProdParametro3.Visible = False
			End If

			TblProdParametro4.titulo = Cl_VariablesGlobales.ProdParametro4
			If TblProdParametro4.titulo = "" Then
				TblProdParametro4.Visible = False
			End If

			TblProdParametro5.titulo = Cl_VariablesGlobales.ProdParametro5
			If TblProdParametro5.titulo = "" Then
				TblProdParametro5.Visible = False
			End If

			TblProdParametro6.titulo = Cl_VariablesGlobales.ProdParametro6
			If TblProdParametro6.titulo = "" Then
				TblProdParametro6.Visible = False
			End If

			IntActualizaPrecio1 = Cl_FuncionesBD.GetEmpresaCampoByte("intActualizaPrecio1")
			IntActualizaConPrecio1 = Cl_FuncionesBD.GetEmpresaCampoByte("intActualizaConPrecio1")
			If IntActualizaConPrecio1 = 1 Then
				IntPorPrecio2 = Cl_FuncionesBD.GetEmpresaCampoDouble("IntPorPrecio2")
				IntPorPrecio3 = Cl_FuncionesBD.GetEmpresaCampoDouble("IntPorPrecio3")
				IntPorPrecio4 = Cl_FuncionesBD.GetEmpresaCampoDouble("IntPorPrecio4")
				IntPorPrecio5 = Cl_FuncionesBD.GetEmpresaCampoDouble("IntPorPrecio5")
				IntPorPrecio6 = Cl_FuncionesBD.GetEmpresaCampoDouble("IntPorPrecio6")
				IntPorPrecio7 = Cl_FuncionesBD.GetEmpresaCampoDouble("IntPorPrecio7")
				IntPorPrecio8 = Cl_FuncionesBD.GetEmpresaCampoDouble("IntPorPrecio8")
			End If

			EnlazarDatos()
			'Activar opciones de barra
			Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
			CtrlForma.EstablecerFormato()
			FuncionesHardware.AbrirPuertoSerial()

			If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
				ChkIncentivo.Visible = True
			End If
			TxtDesCorta.Enabled = False

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try



	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		'   System.Windows.Forms.Application.DoEvents()
		Try


			Me.Text = "Maestro de Productos"

			CMD = New Cl_EjecutarSQL(1)
			CmdPresentacion = New Cl_EjecutarSQL(1)
			CMDEquivalentes = New Cl_EjecutarSQL(1)
			CmdMaxMin = New Cl_EjecutarSQL(1)
			CmdLotes = New Cl_EjecutarSQL(1)
			CmdSaldos = New Cl_EjecutarSQL(1)
			CmdEntradas = New Cl_EjecutarSQL(1)
			CmdSalidas = New Cl_EjecutarSQL(1)
			CMDProductoRelacionado = New Cl_EjecutarSQL(1)
			CMDProductoMasRentables = New Cl_EjecutarSQL(1)
			CMDProductoVentaCruzada = New Cl_EjecutarSQL(1)
			CmdActividad = New Cl_EjecutarSQL(1)
			'CmdArbolCategoria = New Cl_EjecutarSQL(1)
			CmdProveedores = New Cl_EjecutarSQL(1)
			CmdImgEncabezado = New Cl_EjecutarSQL(1)
			CmdRangoPrecio = New Cl_EjecutarSQL(1)

			LECTOR = New BindingSource

			LECTOR.DataSource = CMD.SelectSqlDataSet(CtrlForma.EnlazarDatos(), "TB1").Tables("TB1")
			LECTOR.MoveFirst()

			'Default
			CMD.ds.Tables("TB1").Columns("ProductoPpal").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Linea").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblLinea.Tabla)
			CMD.ds.Tables("TB1").Columns("Grupo").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblGrupo.Tabla)
			CMD.ds.Tables("TB1").Columns("Clase").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblClases")
			CMD.ds.Tables("TB1").Columns("Moneda").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(CboMoneda.Tabla)
			CMD.ds.Tables("TB1").Columns("Proveedor").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(CboProveedor.Tabla)
			CMD.ds.Tables("TB1").Columns("TarifaIva").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblTarifaIva.Tabla)
			CMD.ds.Tables("TB1").Columns("Impuesto1").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblImpConsumo.Tabla)
			CMD.ds.Tables("TB1").Columns("Impuesto2").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblImpuesto2.Tabla)
			CMD.ds.Tables("TB1").Columns("Retencion").DefaultValue = Val(Cl_FuncionesBD.GetDefectoTabla(TblRetencionFte.Tabla))
			CMD.ds.Tables("TB1").Columns("Tipo").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(HgiCTTipo.Tabla)
			CMD.ds.Tables("TB1").Columns("UnidadCompra").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(HgiCTUndCompra.Tabla)
			CMD.ds.Tables("TB1").Columns("UnidadInv").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(HgiCTUndInv.Tabla)
			CMD.ds.Tables("TB1").Columns("UnidadInv").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(HgiCTUndInv.Tabla)
			CMD.ds.Tables("TB1").Columns("Parametro1").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblProdParametro1.Tabla)
			CMD.ds.Tables("TB1").Columns("Parametro2").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblProdParametro2.Tabla)
			CMD.ds.Tables("TB1").Columns("Parametro3").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblProdParametro3.Tabla)
			CMD.ds.Tables("TB1").Columns("Parametro4").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblProdParametro4.Tabla)
			CMD.ds.Tables("TB1").Columns("Parametro5").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblProdParametro5.Tabla)
			CMD.ds.Tables("TB1").Columns("Parametro6").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblProdParametro6.Tabla)
			CMD.ds.Tables("TB1").Columns("ConceptoPago").DefaultValue = "0"

			CMD.ds.Tables("TB1").Columns("Vigente").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("Kardex").DefaultValue = Cl_FuncionesBD.GetEmpresaCampoByte("KardexDef")
			CMD.ds.Tables("TB1").Columns("Precio1").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Precio2").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Precio3").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Precio4").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Precio5").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Precio6").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Precio7").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Precio8").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PorDesc1").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PorDesc2").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PorDesc3").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PorDesc4").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PorDesc5").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PorDesc6").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PorDesc7").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PorDesc8").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PrecioCompra").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Movil").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("ListaChequeo").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("ImpConsumo").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("ManLote").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Aiu").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("ActualizaDescripcion").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("IvaMonofasico").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("ActualizaPrecio").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("ImpPlastico").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("ProdExcluido").DefaultValue = 0

			'CMD.ds.Tables("TB1").Columns("CodigoCompuesto").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Marcado").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("RteIca").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("AcumulaPuntos").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Margen").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Descuento").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("DescuentoMax").DefaultValue = 0
			'CMD.ds.Tables("TB1").Columns("UltimoCosto").DefaultValue = 0
			'CMD.ds.Tables("TB1").Columns("DescPromocion").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("Control").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("FechaAct").DefaultValue = Date.Now
			CMD.ds.Tables("TB1").Columns("Incentivo").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("DescripcionUrlEcomerce").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PorcentajeProduccion").DefaultValue = 0

			'Enlace de datos
			'-------------------------
			'Principal
			'--------------------------
			HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
			Descripcion.DataBindings.Add(New Binding("EditValue", LECTOR, "Descripcion", True))
			TxtEan.DataBindings.Add(New Binding("Text", LECTOR, "CodigoBarras", True))
			TxtCodAlterno.DataBindings.Add(New Binding("Text", LECTOR, "CodAlterno", True))

			'TxtCodAlterno.DataBindings.Add(New Binding("Text", LECTOR, "CodAlterno", True))
			TxtOrden.DataBindings.Add(New Binding("Text", LECTOR, "Orden", True))
			'TblProducto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CodAlterno", True))

			'-------------------------
			'Pestaña General
			'--------------------------
			TblLinea.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Linea", True))
			TblGrupo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Grupo", True))
			HgiCTUndInv.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "UnidadInv", True))
			HgiCTUndCompra.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "UnidadCompra", True))
			TblTarifaIva.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TarifaIva", True))
			TblImpConsumo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Impuesto1", True))
			TblImpuesto2.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Impuesto2", True))
			TblRetencionFte.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Retencion", True))
			HgiCTClase.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Clase", True))
			HgiCTTipo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Tipo", True))
			TxtMargen.DataBindings.Add(New Binding("EditValue", LECTOR, "Margen", True))
			TxtDescuento.DataBindings.Add(New Binding("EditValue", LECTOR, "Descuento", True))
			TxtDescuentoMax.DataBindings.Add(New Binding("EditValue", LECTOR, "DescuentoMax", True))
			ChkKardex.DataBindings.Add(New Binding("Checked", LECTOR, "Kardex", True))
			ChkMovil.DataBindings.Add(New Binding("Checked", LECTOR, "Movil", True))
			ChkListaChequeo.DataBindings.Add(New Binding("Checked", LECTOR, "ListaChequeo", True))
			ChkManejaLote.DataBindings.Add(New Binding("Checked", LECTOR, "ManLote", True))
			ChkIncentivo.DataBindings.Add(New Binding("Checked", LECTOR, "Incentivo", True))
			ChkMarcado.DataBindings.Add(New Binding("Checked", LECTOR, "Marcado", True))
			ChkAcumulaPuntos.DataBindings.Add(New Binding("Checked", LECTOR, "AcumulaPuntos", True))
			ChkReteica.DataBindings.Add(New Binding("Checked", LECTOR, "RteIca", True))
			ChkActualizaDescripcion.DataBindings.Add(New Binding("Checked", LECTOR, "ActualizaDescripcion", True))
			ChkIvaMonofasico.DataBindings.Add(New Binding("Checked", LECTOR, "IvaMonofasico", True))
			ChkActualizaPrecio.DataBindings.Add(New Binding("Checked", LECTOR, "ActualizaPrecio", True))
			ChkVigente.DataBindings.Add(New Binding("Checked", LECTOR, "Vigente", True))
			ChkImpPlastico.DataBindings.Add(New Binding("Checked", LECTOR, "ImpPlastico", True))
			ChkProdExcluido.DataBindings.Add(New Binding("Checked", LECTOR, "ProdExcluido", True))

			TxtPrecio1.DataBindings.Add(New Binding("Text", LECTOR, "Precio1", True))
			TxtPrecio2.DataBindings.Add(New Binding("Text", LECTOR, "Precio2", True))
			TxtPrecio3.DataBindings.Add(New Binding("Text", LECTOR, "Precio3", True))
			TxtPrecio4.DataBindings.Add(New Binding("Text", LECTOR, "Precio4", True))
			TxtPrecio5.DataBindings.Add(New Binding("Text", LECTOR, "Precio5", True))
			TxtPrecio6.DataBindings.Add(New Binding("Text", LECTOR, "Precio6", True))
			TxtPrecio7.DataBindings.Add(New Binding("Text", LECTOR, "Precio7", True))
			TxtPrecio8.DataBindings.Add(New Binding("Text", LECTOR, "Precio8", True))
			TxtPorDesc1.DataBindings.Add(New Binding("EditValue", LECTOR, "PorDesc1", True))
			TxtPorDesc2.DataBindings.Add(New Binding("EditValue", LECTOR, "PorDesc2", True))
			TxtPorDesc3.DataBindings.Add(New Binding("EditValue", LECTOR, "PorDesc3", True))
			TxtPorDesc4.DataBindings.Add(New Binding("EditValue", LECTOR, "PorDesc4", True))
			TxtPorDesc5.DataBindings.Add(New Binding("EditValue", LECTOR, "PorDesc5", True))
			TxtPorDesc6.DataBindings.Add(New Binding("EditValue", LECTOR, "PorDesc6", True))
			TxtPorDesc7.DataBindings.Add(New Binding("EditValue", LECTOR, "PorDesc7", True))
			TxtPorDesc8.DataBindings.Add(New Binding("EditValue", LECTOR, "PorDesc8", True))
			TxtImpC.DataBindings.Add(New Binding("Text", LECTOR, "ImpConsumo", True))
			TxtPrecioCompra.DataBindings.Add(New Binding("Text", LECTOR, "PrecioCompra", True))

			CboCaptura.DataBindings.Add(New Binding("EditValue", LECTOR, "CapturaCantidad", True))
			CboAIU.DataBindings.Add(New Binding("EditValue", LECTOR, "AIU"))
			'--------------------------
			'--------------------------
			'HgiCTProducto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Cargo", True))
			'TxtPromocionPor.DataBindings.Add(New Binding("EditValue", LECTOR, "DescPromocion", True))
			'DatPromocionI.DataBindings.Add(New Binding("EditValue", LECTOR, "Desde", True))
			'DatPromocionF.DataBindings.Add(New Binding("EditValue", LECTOR, "Hasta", True))
			'TblImpuesto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Impuesto1", True))
			CboMoneda.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Moneda", True))
			CboProveedor.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Proveedor", True))
			'ChkCodigoCompuesto.DataBindings.Add(New Binding("Checked", LECTOR, "CodigoCompuesto", True))
			TxtControl.DataBindings.Add(New Binding("Text", LECTOR, "Control", True))

			'TxtUltimoCosto.DataBindings.Add(New Binding("Text", LECTOR, "UltimoCosto", True))



			Dato1.DataBindings.Add(New Binding("EditValue", LECTOR, "Dato1", True))
			Dato2.DataBindings.Add(New Binding("EditValue", LECTOR, "Dato2", True))
			Dato3.DataBindings.Add(New Binding("EditValue", LECTOR, "Dato3", True))
			Dato4.DataBindings.Add(New Binding("EditValue", LECTOR, "Dato4", True))
			Dato5.DataBindings.Add(New Binding("EditValue", LECTOR, "Dato5", True))
			Dato6.DataBindings.Add(New Binding("EditValue", LECTOR, "Dato6", True))
			Dato7.DataBindings.Add(New Binding("EditValue", LECTOR, "Dato7", True))
			Dato8.DataBindings.Add(New Binding("EditValue", LECTOR, "Dato8", True))
			Dato9.DataBindings.Add(New Binding("EditValue", LECTOR, "Dato9", True))
			TblProdParametro1.TxtClave.DataBindings.Add(New Binding("EditValue", LECTOR, "Parametro1", True))
			TblProdParametro2.TxtClave.DataBindings.Add(New Binding("EditValue", LECTOR, "Parametro2", True))
			TblProdParametro3.TxtClave.DataBindings.Add(New Binding("EditValue", LECTOR, "Parametro3", True))
			TblProdParametro4.TxtClave.DataBindings.Add(New Binding("EditValue", LECTOR, "Parametro4", True))
			TblProdParametro5.TxtClave.DataBindings.Add(New Binding("EditValue", LECTOR, "Parametro5", True))
			TblProdParametro6.TxtClave.DataBindings.Add(New Binding("EditValue", LECTOR, "Parametro6", True))
			TblProductoPpal.TxtClave.DataBindings.Add(New Binding("text", LECTOR, "ProductoPpal", True))
			TblConceptos.TxtClave.DataBindings.Add(New Binding("text", LECTOR, "ConceptoPago", True))

			txtPeso.DataBindings.Add(New Binding("Text", LECTOR, "Peso", True))
			TxtAlto.DataBindings.Add(New Binding("Text", LECTOR, "Alto", True))
			TxtAncho.DataBindings.Add(New Binding("Text", LECTOR, "Ancho", True))
			TxtLargo.DataBindings.Add(New Binding("Text", LECTOR, "Largo", True))
			ChkEmbalajeIndividual.DataBindings.Add(New Binding("Checked", LECTOR, "EmbalajeIndividual", True))
			'--------------------
			' Control
			'--------------------
			TxtPorcentajeProduccion.DataBindings.Add(New Binding("EditValue", LECTOR, "PorcentajeProduccion", True))
			'--------------------
			' E-Commerce
			'--------------------
			TxtDesCorta.DataBindings.Add(New Binding("HtmlText", LECTOR, "DescCorta", True))
			DatProdHabI.DataBindings.Add(New Binding("EditValue", LECTOR, "DesdeProdHab", True))
			DatProdHabF.DataBindings.Add(New Binding("EditValue", LECTOR, "HastaProdHab", True))
			DatProdNewI.DataBindings.Add(New Binding("EditValue", LECTOR, "DesdeProdNuevo", True))
			DatProdNewF.DataBindings.Add(New Binding("EditValue", LECTOR, "HastaProdNuevo", True))
			ChkHabilita.DataBindings.Add(New Binding("Checked", LECTOR, "HabilitarMensaje", True))
			ChkHabilitaProd.DataBindings.Add(New Binding("Checked", LECTOR, "HabilitarProducto", True))
			ChkBajoPedido.DataBindings.Add(New Binding("Checked", LECTOR, "BajoPedido", True))
			ChkMostarProd.DataBindings.Add(New Binding("Checked", LECTOR, "MostrarPedido", True))
			CboVisibilidad.DataBindings.Add(New Binding("EditValue", LECTOR, "Visibilidad", True))
			TxtMaxima.DataBindings.Add(New Binding("Text", LECTOR, "Maximos", True))
			txtMinima.DataBindings.Add(New Binding("Text", LECTOR, "Minimos", True))
			HgiNavegar1.DatFechaAct.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaAct", True))
			txtDescripcionURL.DataBindings.Add(New Binding("Text", LECTOR, "DescripcionUrlEcomerce", True))

			Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

			'Enlazar grid
			HgiGrid1.DataSource = LECTOR
			HgiNavegar1.frm = Me
			HgiNavegar1.AsignarForma()
			Cl_FuncionesForms.CentrarForma(Me)
			'[763661] Se agrega para que cargue los saldos cada que se consulte un producto.
			CtrlForma.GetSaldos()
			FormatoGrid()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try

	End Sub


	Public Sub FormatoGrid()
		HgiGrid1.Formatogrid(True)
	End Sub
	''' <summary>
	''' Ordenar
	''' </summary>
	''' <param name="Campo"></param>
	''' <param name="Asc"></param>
	''' <remarks></remarks>
	Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte) Handles HgiGrid1.Ordenar
		Dim PAsc As String
		If Asc = 1 Then
			PAsc = " Asc"
		Else
			PAsc = " Desc"
		End If
		LECTOR.Sort = Campo & PAsc
	End Sub

#End Region

#Region "Eventos Propios de la forma"


	Private Sub HgiText1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiText1.TextChanged
		TxtCodAlterno.Text = HgiText1.Text


	End Sub
	Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
		If TxtOrden.Text = "" Then
			TxtOrden.Text = HgiText1.Text
		End If

		CtrlForma.GetImagenesEncabezado()
	End Sub
	Private Sub Descripcion_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles Descripcion.Validating
		Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
	End Sub



	Public Sub Guardar()
		Dim Producto As String
		Producto = HgiText1.Text

		Dim validacion_dimensiones As String = ValidarDimensionesImagen(HgiImagen.PicFoto.Image, 0)

		TxtDesCorta.Enabled = False

		'[754947] Se agrega para que no cargue los saldos cuando se haga clic en guardar.
		CargaDatos = False
		''Dim richText As String = New TextRange(RichTextBox.Document.ContentStart, RichTextBox.Document.ContentEnd).Text

		If Cl_VariablesGlobales.BytPermiteDatoCeroTbl = 0 Then
			Try
				Cl_FuncionesForms.RecorreControlesTab(Registro, False, 3, Me.HgiNavegar1)
			Catch ex As Exception

			End Try
		End If

		If Cl_VariablesGlobales.ValidaCampos Then
			Tab.SelectedTabPage = Tab.TabPages(0)
			If TblProductoPpal.TxtClave.Text = "0" Then
				TblProductoPpal.TxtClave.Text = HgiText1.Text
			End If
			HgiNavegar1.Guardar(False)

			CtrlForma.GrabarGrillas()
			Cl_FuncionesBD.CreaPresentacion(Producto, HgiCTUndInv.TxtClave.Text, False)
			Cl_FuncionesBD.CreaLote(Producto)
			Cl_FuncionesBD.CreaCategorias(Producto)

		Else
			Cl_FuncionesForms.MensajeCritico("Hay Campos que no cumplen los criterios")
		End If
		Try
			txtDescripcionURL.Text = txtDescripcionURL.Text.Replace(" ", "-")
			HgiNavegar1.Guardar()
		Catch ex As Exception

		End Try


		Cl_FuncionesBD.ValidarProductosEanDup()
		Cl_FuncionesBD.ValidarProductosEanDupLote()


	End Sub

	Public Function ValidarDimensionesImagen(imagen As Image, numero As Integer) As String
		Dim ancho_maximo As Integer = 1024
		Dim ancho_minimo As Integer = 300
		Dim alto_maximo As Integer = 768
		Dim alto_minimo As Integer = 300
		Try
			Dim dimensiones_requeridas As String = "La imagen debe tener las siguientes dimnensiones " + vbCrLf + " Ancho Máximo: " + ancho_maximo.ToString() + "mpx" + vbCrLf + " Ancho Mínimo: " + ancho_minimo.ToString() + "mpx" + vbCrLf + " Alto Máximo: " + alto_maximo.ToString() + "mpx" + vbCrLf + " Alto Mínimo: " + alto_minimo.ToString() + "mpx"

			Dim pregunta As String = "¿Desea que el sistema la ajuste a las dimensiones requeridas?"

			If imagen.PhysicalDimension.Width > ancho_maximo Then
				Return dimensiones_requeridas + vbCrLf + vbCrLf + " El ancho máximo no cumple con las dimensiones" + vbCrLf + vbCrLf + pregunta
			End If

			If imagen.PhysicalDimension.Width < ancho_minimo Then
				Return dimensiones_requeridas + vbCrLf + vbCrLf + " El ancho mínimo no cumple con las dimensiones" + vbCrLf + vbCrLf + pregunta
			End If

			If imagen.PhysicalDimension.Height > alto_maximo Then
				Return dimensiones_requeridas + vbCrLf + vbCrLf + " El alto máximo no cumple con las dimensiones" + vbCrLf + vbCrLf + pregunta
			End If

			If imagen.PhysicalDimension.Height < alto_minimo Then
				Return dimensiones_requeridas + vbCrLf + vbCrLf + " El alto mínimo no cumple con las dimensiones" + vbCrLf + vbCrLf + pregunta
			End If

			Return ""
		Catch ex As Exception
			Return ""
		End Try

	End Function
	Public Sub Posicionar()
		TxtDesCorta.Enabled = HgiNavegar1.CmdGrabar.Enabled
		MostrarDatos()
	End Sub


	Public Sub Editar()
		'[754947] Se agrega para que no cargue los saldos cuando se haga clic en editar.
		CargaDatos = False

		'HgiCMTipoCuenta.Properties.Columns(0).Visible = False
		'HgiCMTipoCuenta.Properties.Columns(2).Visible = False

		HgiNavegar1.Editar()
		TxtValorUltimaEntrada.ReadOnly = True
	End Sub
	Public Sub Nuevo()


		HgiNavegar1.Nuevo()
	End Sub

	Private Sub MostrarDatos()
		Dim Tabx As DevExpress.XtraTab.XtraTabPage
		Tabx = Tab.SelectedTabPage
		Tab.SelectedTabPage = Tab.TabPages(0)
		Tab.SelectedTabPage = Tab.TabPages(1)
		Tab.SelectedTabPage = Tab.TabPages(2)
		Tab.SelectedTabPage = Tab.TabPages(3)
		Tab.SelectedTabPage = Tabx



		Try
			TxtUtilidad.EditValue = Cl_FuncionesBD.ProductoUtilidad(CStr(HgiText1.EditValue), CDbl(TxtPrecio1.EditValue))
		Catch ex As Exception
			TxtUtilidad.EditValue = 0
		End Try




		If IntPoneDefaults = 1 Then
			If HgiNavegar1.Operacion <> HgiNavegar.Accion.Nuevo Then
				PonerDefaults()
			End If


		End If

		CtrlForma.GetPresentacion()
		CtrlForma.GetEquivalentes(0)
		CtrlForma.GetMaxMin()
		If Cl_VariablesGlobales.SaldoXLote = True Or Cl_VariablesGlobales.SaldoXTalla = True Or Cl_VariablesGlobales.SaldoXColor = True Then
			CtrlForma.GetLotes()
			DgrLotes.Visible = True
		Else
			DgrLotes.Visible = False
		End If
		'[763661] Se agrega para que cargue los saldos cada que se consulte un producto.
		CtrlForma.GetSaldos()
		'[754947] Se agrega para que no cargue los saldos cuando se guarda o edita el producto.
		If ChkCargar.Checked And CargaDatos = True Then
			CtrlForma.MostrarMovimientos()
		Else
			CargaDatos = True
		End If

		CtrlForma.GetEquivalentes(1)
		CtrlForma.GetEquivalentes(2)
		CtrlForma.GetEquivalentes(3)
		CtrlForma.GetImagenes()

		CtrlForma.GetArbolCategoria()
		CtrlForma.GetActividad()
		CtrlForma.GetProveedores()
		CtrlForma.GetImagenesEncabezado()
		CtrlForma.GetListaPrecios()
	End Sub

	Private Sub PonerDefaults()
		Try


			CMD.ds.Tables("TB1").Columns("Linea").DefaultValue = TblLinea.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Grupo").DefaultValue = TblGrupo.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Clase").DefaultValue = HgiCTClase.TxtClave.Text
			'CMD.ds.Tables("TB1").Columns("Impuesto1").DefaultValue = TblImpuesto.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Moneda").DefaultValue = CboMoneda.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Proveedor").DefaultValue = CboProveedor.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("TarifaIva").DefaultValue = TblTarifaIva.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Impuesto1").DefaultValue = TblImpConsumo.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Impuesto2").DefaultValue = TblImpuesto2.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Retencion").DefaultValue = TblRetencionFte.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Tipo").DefaultValue = HgiCTTipo.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("UnidadCompra").DefaultValue = HgiCTUndCompra.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("UnidadInv").DefaultValue = HgiCTUndInv.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("UnidadInv").DefaultValue = HgiCTUndInv.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Parametro1").DefaultValue = TblProdParametro1.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Parametro2").DefaultValue = TblProdParametro2.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Parametro3").DefaultValue = TblProdParametro3.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Parametro4").DefaultValue = TblProdParametro4.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Parametro5").DefaultValue = TblProdParametro5.TxtClave.Text
			CMD.ds.Tables("TB1").Columns("Parametro6").DefaultValue = TblProdParametro6.TxtClave.Text

		Catch ex As Exception

		End Try
	End Sub
#End Region

	'Private Sub GrabarLasGrillas(ByVal sender As Object) Handles DgrMAxMin.Guardar, DgrEquivalentes.Guardar, DgrPresentacion.Guardar, DgrLotes.Guardar, DgrProveedores.Guardar
	'	CtrlForma.GrabarGrillas()
	'End Sub
	Private Sub TxtPorcentaje_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles TxtMargen.Validating
		CtrlForma.CambiaPrecio1()
	End Sub

	Private Sub TxtPrecio1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtPrecio1.EditValueChanged
		CtrlForma.CalculaPrecios(TxtPrecio1.EditValue, TxtPrecio2.EditValue, TxtPrecio3.EditValue, TxtPrecio4.EditValue, TxtPrecio5.EditValue, TxtPrecio6.EditValue, TxtPrecio7.EditValue, TxtPrecio8.EditValue)
	End Sub
	Private Sub CmdImprimirEan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimirEan.Click
		ImprimirFormatoProduto("", "", "")

	End Sub


	Private Sub ImprimirFormatoProduto(ByVal PStrlote As String, ByVal PStrTalla As String, ByVal PstrColor As String)
		Dim formato As String = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoProducto")
		Cl_FuncionesForms.CargarTabla("TblFormatosNet", formato, "", "", True)
		Try
			CtrlForma.ImprimirProducto(HgiText1.Text, formato, PStrlote, PStrTalla, PstrColor)
		Catch ex As Exception

		End Try
	End Sub

	Private Sub DgrPresentacion_ValidatingEditor(sender As Object, e As Controls.BaseContainerValidateEditorEventArgs) Handles DgrPresentacion.ValidatingEditor

		Dim PstrCampo As String
		Dim PintColumna As Integer

		Try
			PintColumna = DgrPresentacion.GridView1.FocusedColumn.AbsoluteIndex
			PstrCampo = LCase(DgrPresentacion.GridView1.Columns(PintColumna).FieldName)

			Select Case PstrCampo
				Case "precio1"
					IntPrecio1 = e.Value
					If IntActualizaConPrecio1 = 1 Then
						CtrlForma.CalculaPrecios(IntPrecio1, IntPrecio2, IntPrecio3, IntPrecio4, IntPrecio5, IntPrecio6, IntPrecio7, IntPrecio8)
						With DgrPresentacion.GridView1
							.SetRowCellValue(.FocusedRowHandle, "Precio2", IntPrecio2)
							.SetRowCellValue(.FocusedRowHandle, "Precio3", IntPrecio3)
							.SetRowCellValue(.FocusedRowHandle, "Precio4", IntPrecio4)
							.SetRowCellValue(.FocusedRowHandle, "Precio5", IntPrecio5)
							.SetRowCellValue(.FocusedRowHandle, "Precio6", IntPrecio6)
							.SetRowCellValue(.FocusedRowHandle, "Precio7", IntPrecio7)
							.SetRowCellValue(.FocusedRowHandle, "Precio8", IntPrecio8)

						End With
					End If


			End Select

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub ChkCargar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkCargar.CheckedChanged
		If ChkCargar.Checked Then

			CtrlForma.MostrarMovimientos()

		End If
	End Sub

	''' <summary>
	''' evento que se ejecuta cuando se presiona el boton para busrcar los archivos
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub Buscar(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtn.ButtonClick

		Dim Archivo As String
		Try
			With DgrImagenes.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "Archivo")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try

		Try

			Select Case e.Button.Index
				Case 0
					Archivo = CtrlForma.BuscarArchivo(Archivo)

					Dim validacion_dimensiones = ValidarDimensionesImagen(Image.FromFile(Archivo), 0)
					If validacion_dimensiones <> String.Empty Then
						If Cl_FuncionesForms.MensajeOkCancelar(validacion_dimensiones) = DialogResult.OK Then
							Dim imgbitmap As Bitmap = New Bitmap(Image.FromFile(Archivo))
							Dim resizedImage As Image = resizeImage(imgbitmap, New Size(1024, 768))
							HgiImagenes.PicFoto.Image = resizedImage
						Else
							HgiImagenes.PicFoto.Image = Nothing
							Exit Sub
						End If
					Else
						HgiImagenes.PicFoto.Image = Image.FromFile(Archivo)
					End If

					With DgrImagenes.GridView1
						.SetRowCellValue(.FocusedRowHandle, "Archivo", Archivo)
					End With
				Case 1
					Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 1)

			End Select





			With DgrImagenes.GridView1
				.SetRowCellValue(.FocusedRowHandle, "Imagen", Cl_FuncionesBD.Imagen_Bytes(HgiImagenes.PicFoto.Image))
				.SetRowCellValue(.FocusedRowHandle, "FechaAct", Date.Now())
			End With


		Catch ex As Exception

		End Try
	End Sub
	Public Shared Function resizeImage(ByVal imgToResize As Image, ByVal size As Size) As Image
		Return CType((New Bitmap(imgToResize, size)), Image)
	End Function


	''' <summary>
	''' muestra la imagen en el visor cuando se presiona Clic sobre un registro.
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub DgrImagenes_Click(sender As Object, e As EventArgs) Handles DgrImagenes.Click
		CtrlForma.VisualizarImagen()
	End Sub

	''' <summary>
	''' Cuando cambian el valor de una celda
	''' </summary>
	''' <param name="sender">sender</param>
	''' <param name="e">valor de tipo CellValueChangedEventArgs</param>
	''' <remarks></remarks>
	Private Sub ArbolCategorias_CellValueChanged(sender As Object, e As DevExpress.XtraTreeList.CellValueChangedEventArgs) Handles ArbolCategorias.CellValueChanged
		CtrlForma.ActivarOpciones(e.Node, e.Column.FieldName)
	End Sub


	Private Sub RepositoryItemCheckEdit1_CheckedChanged(sender As Object, e As EventArgs) Handles RepositoryItemCheckEdit1.CheckedChanged
		ArbolCategorias.MoveNext()
		ArbolCategorias.MovePrev()
	End Sub
	''' <summary>
	''' Validacion del valor ingesado en el campo de los productos de E-Commerce
	''' </summary>
	''' <param name="sender">sender</param>
	''' <param name="e">valor de tipo BaseContainerValidateEditorEventArgs</param>
	''' <remarks></remarks>
	Private Sub ValidarGrid(sender As Object, e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrProductosRentables.ValidatingEditor, DgrVentaCruzada.ValidatingEditor
		Dim PstrCampo As String
		Dim PintColumna As Integer
		Dim Respuesta As Byte = 0
		Dim PMensaje As String = ""
		Dim Producto As String = e.Value

		Try
			PintColumna = DgrPresentacion.GridView1.FocusedColumn.AbsoluteIndex
			PstrCampo = LCase(DgrPresentacion.GridView1.Columns(PintColumna).FieldName)


			If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntVigente") <> 1 Then
				Respuesta = 2
				PMensaje = " Producto Inactivo"
			End If
			If Cl_FuncionesBD.GetProductoValida(Producto) = False Then
				Respuesta = 2
				PMensaje = " Producto No Existe"
			End If
			If Producto = "0" Then
				If Cl_VariablesGlobales.BytPermiteDatoCeroDoc = 0 Then
					Respuesta = 2
					PMensaje = " Producto No Existe"
				End If
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' muestra la imagen en el visor cuando se realiza un desplazamiento con el teclado sobre los registros de la grid.
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub DgrImagenes_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrImagenes.CambiaFila
		CtrlForma.VisualizarImagen()
	End Sub


	Private Sub FuncionesHardware_RecibeDatoPuerto(sender As Object, e As EventArgs) Handles FuncionesHardware.RecibeDatoPuerto

		Try
			StrDatoPuerto = FuncionesHardware.LeerDato
			If Me.HgiNavegar1.CmdGrabar.Enabled Then
				CtrlForma.escribir(StrDatoPuerto)
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub DgrImagenes_ValidatingEditor(sender As Object, e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrImagenes.ValidatingEditor
		Dim PstrCampo As String = ""
		Dim PintColumna As Integer
		Dim POrden As String = ""

		With DgrImagenes.GridView1
			Try
				POrden = e.Value
			Catch ex As Exception

			End Try

			PintColumna = .FocusedColumn.AbsoluteIndex
			PstrCampo = .Columns(PintColumna).FieldName

			Select Case PstrCampo
				Case "Orden"
					If POrden = 0 Then
						e.ErrorText = "Valor no valido"
						e.Valid = False
					End If
			End Select

		End With

		DgrImagenes.Valido = e.Valid
	End Sub


	Private Sub TxtEan_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtEan.KeyDown
		Select Case e.KeyCode
			Case Keys.F8
				TxtEan.Text = Cl_FuncionesBD.GetEANOcho("TblProductos")
		End Select
	End Sub

	Private Sub VerDocumentoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenuItem.Click
		Dim transaccion As String = ""
		Dim documento As Long
		Dim TipoTr As Byte

		If DgrEntradas.Focused = True Then
			With DgrEntradas.GridView1
				transaccion = .GetRowCellValue(.FocusedRowHandle, "Tr")
				documento = .GetRowCellValue(.FocusedRowHandle, "Doc")
			End With
		End If

		If DgrSalidas.Focused = True Then
			With DgrSalidas.GridView1
				transaccion = .GetRowCellValue(.FocusedRowHandle, "Tr")
				documento = .GetRowCellValue(.FocusedRowHandle, "Doc")
			End With
		End If

		TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
		CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
	End Sub

	Private Sub DgrEntradas_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrEntradas.CambiaColumna
		DgrEntradas.ContextMenuStrip = Nothing
		With DgrEntradas.GridView1
			Try
				PstrCampo = e.FocusedColumn.FieldName
				Select Case PstrCampo
					Case "Tr"
						DgrEntradas.ContextMenuStrip = ContextMenuStrip1()
				End Select
			Catch ex As Exception

			End Try
		End With
	End Sub

	Private Sub DgrSalidas_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrSalidas.CambiaColumna
		DgrSalidas.ContextMenuStrip = Nothing
		With DgrSalidas.GridView1
			Try
				PstrCampo = e.FocusedColumn.FieldName
				Select Case PstrCampo
					Case "Tr"
						DgrSalidas.ContextMenuStrip = ContextMenuStrip1()
				End Select
			Catch ex As Exception

			End Try
		End With
	End Sub
	Private Sub DgrLotes_EditorKeyDown(sender As Object, e As KeyEventArgs) Handles DgrLotes.EditorKeyDown
		With DgrLotes.GridView1
			If .FocusedColumn.Name = "colEAN" Then
				Select Case e.KeyCode
					Case Keys.F8
						Dim Ean8 As String
						Ean8 = Cl_FuncionesBD.GetEANOcho("TblLotes")
						.SetRowCellValue(.FocusedRowHandle, "EAN", Ean8)
				End Select
			End If
		End With
	End Sub

	Private Sub HgiBoton1_Click(sender As Object, e As EventArgs) Handles HgiBoton1.Click
		Try
			ImprimirFormatoProduto(DgrLotes.GridView1.GetRowCellDisplayText(DgrLotes.GridView1.FocusedRowHandle, "Lote"), DgrLotes.GridView1.GetRowCellDisplayText(DgrLotes.GridView1.FocusedRowHandle, "Talla"), DgrLotes.GridView1.GetRowCellDisplayText(DgrLotes.GridView1.FocusedRowHandle, "Color"))
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try

	End Sub
	''' <summary>
	''' Valida si se modifico el check de movil para actualizar la fecha
	''' </summary>
	Public Sub ValidaChkMovil()
		If ChkVigente.Checked Then
			CtrlForma.ActualizaFechaMovil()
		End If
	End Sub

	Private Sub ChkMovil_Click(sender As Object, e As EventArgs) Handles ChkMovil.Click
		ValidaChkMovil()
	End Sub

	Private Sub ChkMovil_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ChkMovil.KeyPress
		ValidaChkMovil()
	End Sub
	''' <summary>
	''' Valida si se actualizo el Check de vigente para actualizar la fecha
	''' </summary>
	Private Sub ValidaChkVigente()
		If ChkMovil.Checked Then
			CtrlForma.ActualizaFechaMovil()
		End If
	End Sub

	Private Sub ChkVigente_Click(sender As Object, e As EventArgs) Handles ChkVigente.Click
		ValidaChkVigente()
	End Sub

	Private Sub ChkVigente_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ChkVigente.KeyPress
		ValidaChkVigente()
	End Sub

	Private Sub HgiText1_TeclaEnter(Sender As Object) Handles HgiText1.TeclaEnter
		MostrarDatos()
	End Sub

	Private Sub HgiImagen_Load(sender As Object, e As EventArgs) Handles HgiImagen.Load

	End Sub

	Private Sub HgiImagen_SizeChanged(sender As Object, e As EventArgs) Handles HgiImagen.SizeChanged

	End Sub

	Private Sub HgiImagen_ClientSizeChanged(sender As Object, e As EventArgs) Handles HgiImagen.ClientSizeChanged

	End Sub

	Private Sub DgrProveedores_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrProveedores.CambiaFila
		Try
			With DgrProveedores.GridView1
				Me.TblTercero.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Tercero")
			End With

		Catch ex As Exception

		End Try
	End Sub
End Class
