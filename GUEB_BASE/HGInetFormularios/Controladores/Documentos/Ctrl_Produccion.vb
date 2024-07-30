Option Explicit On
'Option Strict On
Imports FworkHgi
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports LibreriaValidacionesHGInet
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports System.IO
Imports System.Threading
Imports System.Drawing
Imports System.Windows.Forms
Imports LibreriaGlobalHGInet
Imports HgiCrmPuntos.PuntosColombia
Imports HgiCrmPuntos.Enumerables
Imports LibreriaGlobalHGInet.Funciones
Imports HGIFe

Public Class Ctrl_Produccion
	Private Forma As FrmProduccion
	Public CmdImagenes As Cl_EjecutarSQL
	Public CmdDescuentoFin As Cl_EjecutarSQL
	Public CmdAnexos As New Cl_EjecutarSQL()
	Public CmdExtencionesDian As New Cl_EjecutarSQL()
	'Public IntTipoFormato As Integer
	Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Friend WithEvents FormatoBtnAnexo As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Public PIntCaso As Integer = 0
	Public BolCerrado As Boolean
	Public IntClase As Integer = 0
	Public dtCasos As DataTable = New DataTable()
	'Inherits DevExpress.XtraEditors.XtraForm
	'As Windows.Forms.For
	Dim FuncionesBd As New Cl_FuncionesBD(Forma)
	Dim InterfazContable As Boolean = True

	Dim rep As New DevExpress.XtraReports.UI.XtraReport
	Public CmdDet As Cl_EjecutarSQL
	Public CmdCuotas As Cl_EjecutarSQL
	Public MbytIncrementaSerie As Byte
	Dim StrTransaccionW As Integer
	Dim IntDocumentoW As Long
	Dim GintDestinoFormato As Byte
	Dim MBytAjusta As Byte
	Dim MintValorBase As Double
	Dim IntPorcentaje As Double
	Public GIntActualizaConsecutivo As Byte
	Dim mintmuestra As Integer
	Dim MintRegistros As Integer
	Dim MinttotalCantidad As Double
	Dim MDblCostoAgregado As Double
	Public MBytPedido As Byte
	Public MBytPlazoDoc1 As Byte = 0
	Dim MbytManejaSerie As Byte
	Dim MbytManejaSerie1 As Byte
	Public MbytManejaSerie2 As Byte
	Public MbytManejaSerie3 As Byte
	Dim MbytManejaDocRefD1 As Byte
	Public MbytParametro1 As Byte
	Public MBytPuntodeVenta As Byte
	Public MBytPagoF3 As Byte
	Dim MBytCapturaEncabezado As Byte
	Dim MBytCapturaFormaPago As Byte
	Public MBytReversaCartera As Byte
	Dim MBytValidaDiasCartera As Byte
	Dim MBytTerceroRfcia As Byte
	Dim MBytProductoP As Byte
	Dim MBytMenudeo As Byte
	Public MbytValidaDocRef As Byte
	Dim MBytControlRangos As Byte
	Dim MBytManejaFactor As Byte
	Dim StrFactorTexto As String
	Public NoCantidadFactor As Byte
	Dim MIntFactorFactor1 As Single
	Dim MBytManejaEvento As Byte
	Public IntValorUnitarioTr As Byte
	Dim MIntAvisoRango As Integer
	Dim MIntAvisoRangoDias As Integer
	Dim MIntRangoInicial As Long
	Dim MIntRangoFinal As Long
	Dim MDatRangoFechaVence As Date
	Dim MintRegistro As Integer
	Public MBytManejaEnsamble As Byte
	Dim MbytCausacion As Byte
	Dim MintPrecio As Double
	Dim GBytImpresionLote As Byte
	Dim GintImprimio As Integer
	Dim IntGridDetalle As Integer
	Dim IntMostrar As Integer
	Dim GintControlCambio As Integer
	''' <summary>
	''' Tipo Transaccion
	''' </summary>
	''' <remarks>1:entradas; 3: No Kardex 4: Traslado 20: Salida   </remarks>
	Public MintTipoTransaccion As Integer
	'Dim MintCosteoTransaccion As Integer
	Dim DBytCapturaDescuento As Byte
	Dim DBytCapturaPorDescuento As Byte
	Dim GintCapturaCosto1 As Byte
	'Dim GintBodegaXTercero As Byte
	'Dim GintBodegaTXTercero As Byte
	Dim GintTotalesManual As Byte
	Public MintControlExistencias As Integer
	Public MintValidaCosto As Byte
	Public MintValidaCantidad As Byte
	Dim MintSignoCantidad As Integer
	'Dim StrCampoMontoEscrito As String
	Dim GBytAbreCaja As Byte
	Dim GBytCortaPapel As Byte
	Public GBolIvaIncluido1 As Boolean
	Dim GintActualizaIvaIncluido As Byte
	Public GintAsumeCantidadUno As Byte
	Public GintSignoCantidad As Integer
	Dim GintMuestraCosto As Byte
	Dim GintMuestraFecha1 As Byte
	Dim GintMuestraFecha2 As Byte
	Dim MBytGeneraDocumentoAuxiliar As Byte
	Dim GintIncluyeProductoEnsamble As Byte
	Dim GintFleteNoBases As Byte
	'Dim GintCapturaTemporal As Byte

	Dim GintImpuesto1 As Byte
	Dim GintBodegaAux As Byte
	Dim GintDocumentoAuxTerceroAux As Byte
	Public GintValidaPrecio As Byte
	Public GintValidaPrecioMaximo As Byte
	Public GintPuntos1 As Byte
	Public GintMuestraTexto As Integer

	'Public GintDescuentoCompuesto As Byte
	Public GintCapturaTotal As Byte
	Public GintAjuste As Byte
	Dim GintMuestraCantidad As Byte
	Dim GintCapturaCartera1 As Byte
	Dim GintDefaultCartera As Byte
	Dim GintCapturaCarteraOtroPer As Byte
	Dim GIntMuestraDocumento As Byte
	Dim GBytManejaFechas As Byte
	Dim GBytTipoEvento As Byte

	Dim GbytSucursalDeta As Byte
	Dim GbytCCostoDet As Byte
	Dim GbytSubCCostoDet As Byte
	Dim GbytBodegaDet As Byte
	Dim GbytVendedorDet As Byte
	Dim GbytTerceroDet As Byte
	Dim BytDependenciaDet As Byte
	Dim BytMuestraExistencias As Byte
	Dim GbytImpuesto1 As Byte
	Dim GbytDecimalesTr As Byte
	'Dim GbytCuotasEnDocBorrar As Byte
	'Dim GbytControlCambios As Byte
	Dim GbytDescripcion1 As Byte
	Public GbytValidaDescuento As Byte
	Dim GbytAlfaRef1 As Byte
	Dim GbytAlfaRef2 As Byte
	Dim Gbytalfaref3 As Byte
	Public GBytCantidadHoras As Byte
	Dim GBytBloqueaPrecioMenorCosto As Byte
	Public GBytListaPreciosMinimo As Byte
	Public GBytListaPreciosMaximo As Byte

	Dim GSAutoRetencion As String
	Dim GBytValParametro1A As Byte
	Dim GStrValParametro1 As String
	Dim GIntPorValParametro1A As Single
	Dim GBytValParametro2 As Byte
	Dim GStrValParametro2 As String
	Dim GIntPorValParametro2 As Single
	Dim GBytValParametro3 As Byte
	Dim GStrValParametro3 As String
	Dim GIntPorValParametro3 As Single
	Dim GBytValParametro4 As Byte
	Dim GStrValParametro4 As String
	Dim GIntPorValParametro4 As Single
	Dim GBytFletes As Byte
	Dim GBytFleteXCiudad As Byte
	Public AsignaFactor As Byte
	Public GBytValidaFactor As Byte

	Dim GBytCostoAgregado As Byte
	Public GBytControlFechaLote As Byte
	Public GBytMensajeMaximo As Byte
	Public GBytMensajeMinimo As Byte
	Dim GBytBloqueoFecha As Byte
	Dim StrBodegaDef1 As String
	Dim StrBodegaDDef As String
	Dim StrTerceroDef As String
	Dim StrClaseDef As String
	Dim StrCCostoDef As String
	Dim StrSubCCostoDef As String
	Dim StrSucursalesDef As String
	Dim StrTransaccionDef As String
	Dim StrFormaDePagoDef As String
	Dim StrConceptoDocAdicionalDef As String

	Dim GintSaldosXlote As Byte
	Dim MbytBodega As Byte
	Dim MbytBodegaD As Byte
	Dim MbytVendedor As Byte
	Public MbytVendedorUsr1 As Byte
	Public GBytDescuento As Byte
	Dim MbytDescuentoFin As Byte
	Dim MbytDependencia As Byte
	Dim MbytManejaCuotas As Byte
	Dim MIntIntervaloCuotas As Byte
	Dim MbytManejaInteresesEnCuotas As Byte
	Dim MbytPermiteAjuste As Byte
	Dim MbytPermitePago As Byte
	Dim GbytManReferencia As Byte
	Dim GbytManReferencia1 As Byte
	Dim GbytManReferencia2 As Byte
	Dim GbytManReferencia3 As Byte
	Dim MbytManejaDocRef As Byte
	Dim GbytManejaInteres As Byte
	Public GBytOrigenTasa As Byte

	Public BolExiste As Boolean
	Dim NumF As Byte = 0
	'Public VIntPdes As Double
	Public BolCuotas As Boolean
	Public StrTransaccion As String
	'Public StrSerie As String
	'Public StrSerie1 As String
	Dim GbytTallaDet As Byte
	Dim GbytColorDet As Byte
	Dim GbytLoteDet As Byte
	Dim GbytControlPeriodo As Byte
	Public Reporte(NumF) As InformeDocumentosHgi
	Public SubReporteDetalleDoc(NumF) As SubInformeDetalleDoc
	Public SubReporteAnexo(NumF) As SubInformeCartera


	Public ImprimeAnexo(NumF) As Boolean
	Public Agrupa(NumF) As Boolean
	Public AgrupaDetalle(NumF) As Boolean
	Public AnexoSoloTr(NumF) As Boolean
	Public ActualizaVal(NumF) As Byte
	Public Destino(NumF) As Integer
	Public SeparaDoc(NumF) As Boolean
	Public IntFormato As Integer
	Public SolicitarImp(NumF) As Boolean
	Public IntTipoFormato(NumF) As Integer
	Public GrupoDetalle(NumF) As Boolean
	Public trd(NumF) As Thread
	Public trdEnsamble As Thread
	Public FormatoCargado(NumF) As Boolean
	Public NroRegDocumentos(NumF) As Integer
	Public PProductoAnt As String
	Dim XGintCarteraXTipo As Byte
	Public GBytMoneda As Byte
	Public GStrMoneda As String
	Dim GBytManMoneda As Byte
	Public EstadoTr As Byte
	'Public DocumentoActivo As Boolean = True
	'Campos lista de chequeo
	Public producto As String = "0"
	Public talla As String = "0"
	Public lote As String = "0"
	Public colorLista As String = "0"
	Public bodega As String = "0"
	Public serie As String = "0"
	Public serie1 As String = "0"
	Public BolBtnTrasladarGestion As Boolean
	Public BolBtnRecibirGestion As Boolean
	Public BolBtnTerminarGestion As Boolean
	Public GbytDiasProducto As Byte

	Public Contador As Integer
	Public Sub New(ByVal form As FrmProduccion)
		Forma = form
		CmdDet = New Cl_EjecutarSQL()
		CmdCuotas = New Cl_EjecutarSQL()


	End Sub

	''' <summary>
	''' Consulta el Documento invocado
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocumento"></param>
	''' <param name="Foco"></param>
	''' <remarks></remarks>
	Public Sub LeerDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal Foco As Boolean)
		Dim VActivar As Boolean = True
		Try

			Forma.QuitarAlertas()

			Forma.DgrDetalle.Enabled = VActivar
			Forma.DgrCuotas.Enabled = VActivar
			'HabilitarCamposDocumento1(2, False)
			If LeerEncabezado(PTransaccion, PDocumento, Foco) Then

				VActivar = True
				'se valida si el documento esta impreso o si la transaccion maneja bloqueo en la gestion de documentos y el doc esta gestionado 
				If Cl_FuncionesBD.GetDocumentoCampoInteger(PTransaccion, PDocumento, "Impresiones") > 0 Or (Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntAccionGestionPedido") = 1 And Cl_FuncionesBD.GetDocumentoCampoInteger(PTransaccion, PDocumento, "IntGestion") > 0) Then
					VActivar = False
				End If

				'Valida si el documento es nuvo
				If Cl_FuncionesBD.ValidaDocumento(PTransaccion, PDocumento) = False Then
					' Valida si esta dentro del periodo
					If Cl_FuncionesBD.ValidaDocumentoPeriodo(PTransaccion, PDocumento, False) = False Then
						VActivar = False
					End If
				Else
					'valida si el parametro de No Control Periodo esta activo
					If GbytControlPeriodo = 0 Then
						If Cl_FuncionesBD.ValidaDocumentoPeriodo(PTransaccion, PDocumento, False) = False Then
							VActivar = False
						End If
					End If
				End If


				If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, False) = False Then
					VActivar = False
				End If
				If EstadoTr = 0 Then
					VActivar = False
				End If





				HabilitarCamposDocumento(2, VActivar, False)




				'se valida si el documento no hassido impreso para activar boton imprimir
				If Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones") = 0 Then

					If Forma.CmdImprimir.Tag = True Then
						Forma.CmdImprimir.Enabled = True

					End If
				End If
				'


				'Valida si la transaccion genera documento auxiliar
				If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntGenDocumento") Then
					'se valida si es de factura electronica y ya se sincronizo a la DIAN 
					Dim TransaccionAux As String = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion, "IntTransaccionGenDocumento")

					'Valida si el documento ya se sincronizo a la DIAN y fue rechazado permite su modificaciòn
					If Cl_FuncionesBD.ValidaModificarDocumento(TransaccionAux, PDocumento) = False Then
						HabilitarCamposDocumento(2, False, False)
					End If

				End If




				Forma.PcamposTab0 = MayorTabindex(Forma.TabEncabezado1, 0)
				Forma.PcamposTab1 = MayorTabindex(Forma.TabEncabezado1, 1)
				Forma.Pcampo1Tab0 = Campo1Tabindex(Forma.TabEncabezado1, 0)
				Forma.Pcampo1Tab1a = Campo1Tabindex(Forma.TabEncabezado1, 1)
				LeerDetalle(PTransaccion, PDocumento, Foco)
				If Cl_FuncionesBD.ValidaDocumento(PTransaccion, PDocumento) = False Then

					If Foco Then
						If Forma.PcamposTab0 > 0 Then
							CambiaPagina(0)
							Forma.Pcampo1Tab0.focus()
						End If
					Else
						Forma.TxtDocumento.SelectAll()
					End If
					'HabilitarDetalle(2, False)
					HabilitarCamposDocumento(2, True, False)
					'Se valida si la trasaccion no es punto de venta
					If Cl_VariablesGlobales.IdAplicativo = 4 Then
						If Forma.TransaccionG.IntPuntoVenta = 1 Then
							HabilitarCamposDocumento(2, False, False)
						End If
					End If

				End If
				Forma.Agrego = False
			Else
				'Cl_FuncionesBD.CreaDocumento1(PTransaccionS, PDocumento, PdatFecha, PdatVence, PstrTercero, PstrVinculado, PstrVendedor, 0, PstrReferencia, PstrReferencia2, "0", "0", "0", "0", PintDocRef, 1, PstrTerceroAux, PIntBodega, 1, 0, PStrObservaciones, PStrLocal, PDatFecha1, PDatFecha2, PstrClase, PIntPorDescuento, PDatFeclDescuentoFin, PIntTipoDoc, PintRetFte, PintRetIva, PBytTotalesManual, PIntPorDescuento, PIntFlete, 0)


			End If

			Forma.TxtTotal.Enabled = Forma.CmdGrabar.Enabled


			Dim controlador As New Ctrl_PuntosColombia
			'Si el tercero en puntos colombia ya fue consultado, entonces no se consulta nuevamente
			Cl_VariablesGlobales.TerceroActual = Forma.TblTercero.TxtClave.Text

			'se valida si la transaccion tiene el parametro de bloqueo fecha
			If Forma.TransaccionG.IntBloqueoFecha Then
				'se compara la fecha actual con la del documento
				If Cl_FuncionesFecha.Fecha(Forma.DatFecha.EditValue) <> Cl_FuncionesFecha.Fecha(Date.Now) Then
					Cl_FuncionesGenerales.HabilitarDetalle(2, False, Forma)
				End If

			End If
		Catch ex As Exception
			Throw ex
		End Try


	End Sub

	Public Sub LeerDetalle(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal Foco As Boolean)
		Try

			Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(1)
			Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(0)

			Forma.TblTransaccion.Enabled = False
			LeerProductos(PTransaccion, PDocumento, Foco)
			LeerTRansaccionesSumanCosto()
			LeerTRansaccionesRestaCosto()
			Forma.TblTransaccion.Enabled = True
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub LeerProductos(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Foco As Boolean)
		'Dim sqlp As String = ""
		Dim StrSql As String = ""
		Cl_VariablesGlobales.CampoActual = Forma.TblTercero.TxtClave.Text
		GintSignoCantidad = 1
		Forma.DgrDetalle.GridView1.Appearance.Row.BackColor = Color.White

		Try
			Forma.DgrDetalle.Visible = True
			StrSql = SqlDetalleDoc(Ptransaccion, Pdocumento)

			CmdDet = New Cl_EjecutarSQL()
			LeerProductosComando(CmdDet)

			Forma.DgrDetalle.DataSource = CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

			With CmdDet
				.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				.ds.Tables("TB1").Columns("Transaccion").DefaultValue = Ptransaccion
				.ds.Tables("TB1").Columns("Documento").DefaultValue = Pdocumento
				.ds.Tables("TB1").Columns("Producto").DefaultValue = ""
				.ds.Tables("TB1").Columns("Gratis").DefaultValue = 0
				.ds.Tables("TB1").Columns("Lote").DefaultValue = 0
				.ds.Tables("TB1").Columns("Talla").DefaultValue = 0
				.ds.Tables("TB1").Columns("Color").DefaultValue = 0
				.ds.Tables("TB1").Columns("Ubicacion").DefaultValue = 0
				.ds.Tables("TB1").Columns("Serie").DefaultValue = 0
				.ds.Tables("TB1").Columns("Serie1").DefaultValue = 0
				.ds.Tables("TB1").Columns("Serie2").DefaultValue = 0
				.ds.Tables("TB1").Columns("Serie3").DefaultValue = 0
				.ds.Tables("TB1").Columns("DocRefD").DefaultValue = 0
				.ds.Tables("TB1").Columns("VrCosto").DefaultValue = 0
				.ds.Tables("TB1").Columns("Cantidad").DefaultValue = 0
				.ds.Tables("TB1").Columns("SaldoI").DefaultValue = 0
				.ds.Tables("TB1").Columns("VUSaldoI").DefaultValue = 0
				.ds.Tables("TB1").Columns("SaldoF").DefaultValue = 0
				.ds.Tables("TB1").Columns("VUSaldoF").DefaultValue = 0
				.ds.Tables("TB1").Columns("VrBaseImpto").DefaultValue = 0
				.ds.Tables("TB1").Columns("Sucursal").DefaultValue = 0
				.ds.Tables("TB1").Columns("CCosto").DefaultValue = 0
				.ds.Tables("TB1").Columns("SubCCosto").DefaultValue = 0


				'cmdDet.ds.Tables("TB1").Columns("VrUnitario").DefaultValue = 0
				If NoCantidadFactor = 0 Then
					.ds.Tables("TB1").Columns("Factor").DefaultValue = 1
				Else
					.ds.Tables("TB1").Columns("Factor").DefaultValue = 0
				End If


				Try
					.ds.Tables("TB1").Columns("Pdes").DefaultValue = 0

				Catch ex As Exception
					.ds.Tables("TB1").Columns("Pdes").DefaultValue = 0
				End Try
				.ds.Tables("TB1").Columns("Pdes").DefaultValue = 0
				.ds.Tables("TB1").Columns("Vrdes").DefaultValue = 0

				.ds.Tables("TB1").Columns("Bodega").DefaultValue = Forma.TblBodega.TxtClave.Text
				'cmdDet.ds.Tables("TB1").Columns("Vendedor").DefaultValue = forma.Vendedor.TxtClave.Text
				.ds.Tables("TB1").Columns("Tercero").DefaultValue = "0"
				.ds.Tables("TB1").Columns("Vendedor").DefaultValue = "0"
				.ds.Tables("TB1").Columns("Dependencia").DefaultValue = Forma.TblDependencia1.TxtClave.Text
				.ds.Tables("TB1").Columns("VrImpuesto1").DefaultValue = 0
				.ds.Tables("TB1").Columns("BienCubierto").DefaultValue = 0

				'forma.DgrDetalle.GridView1.Columns("Producto").ColumnEdit = forma.LokProducto
			End With
			With Forma.DgrDetalle.GridView1
				.Columns("Empresa").Visible = False
				.Columns("Transaccion").Visible = False
				.Columns("Documento").Visible = False
				'.Columns("DocRefD1").Visible = False
				.Columns("DocRefD").Visible = CBool(MbytManejaDocRefD1)
				.Columns("CantidadInv").Visible = GintMuestraCantidad
				.Columns("SaldoI").Visible = False
				.Columns("VUSaldoI").Visible = False
				.Columns("SaldoF").Visible = False
				.Columns("VUSaldoF").Visible = False

				.Columns("ReteFte").Visible = False
				.Columns("Producto").Tag = "TblProductos,TblProductosEquivalentes,TblProductosPr,TblProductosTercero,TblProductosPed"
				'.Columns("Producto").Tag = "TblProductos,TblProductosEquivalentes,TblProductosPed,TblProductosTercero"
				.Columns("Descripcion").OptionsColumn.AllowFocus = False
				.Columns("CampoProd").OptionsColumn.AllowFocus = False
				Select Case Cl_FuncionesBD.GetTransaccionCampoByte(Ptransaccion, "IntCampoProdDet")
					Case 1
						StrSql += ",TblProductos.StrParam3 as CampoProd" & vbCrLf
						.Columns("CampoProd").Caption = Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto")
					Case Else
						.Columns("CampoProd").Visible = False

				End Select



				.Columns("Detalle").Visible = CBool(GbytDescripcion1)
				'Validación de los parámetros generales 
				If Cl_VariablesGlobales.SaldoXLote Then
					.Columns("Lote").Visible = Cl_VariablesGlobales.SaldoXLote
					.Columns("Lote").Caption = Cl_VariablesGlobales.DesLote
					'Validación de parámetro de la transacción
					.Columns("Lote").Visible = CBool(GbytLoteDet)
				Else
					.Columns("Lote").Visible = False

				End If

				.Columns("Lote").Tag = "QryLotes,TblLotesCant,TblDetalleDocumentos"

				'Validación de los parámetros generales 
				If Cl_VariablesGlobales.SaldoXTalla Then
					.Columns("Talla").Visible = Cl_VariablesGlobales.SaldoXTalla
					.Columns("Talla").Caption = Cl_VariablesGlobales.DesTalla
					'Validación de parámetro de la transacción
					.Columns("Talla").Visible = CBool(GbytTallaDet)
				Else
					.Columns("Talla").Visible = False
				End If

				.Columns("Talla").Tag = "TblTallasDoc"

				'Validación de los parámetros generales 
				If Cl_VariablesGlobales.SaldoXColor Then
					.Columns("Color").Visible = Cl_VariablesGlobales.SaldoXColor
					.Columns("Color").Caption = Cl_VariablesGlobales.DesColor
					'Validación de parámetro de la transacción
					.Columns("Color").Visible = CBool(GbytColorDet)
				Else
					.Columns("Color").Visible = False
				End If

				.Columns("Color").Tag = "TblColoresDoc"


				'Validación de los parámetros generales 
				'If Cl_VariablesGlobales.SaldoXUbicacion Then

				'Validación de parámetro de la transacción
				.Columns("Ubicacion").Visible = Forma.TransaccionG.IntManUbicacion
				'Else
				'.Columns("Ubicacion").Visible = False
				'End If

				.Columns("Ubicacion").Tag = "TblUbicaciones"

				.Columns("Serie").Visible = CBool(MbytManejaSerie)
				.Columns("Serie").Caption = Cl_VariablesGlobales.Serie
				.Columns("Serie1").Visible = CBool(MbytManejaSerie1)
				.Columns("Serie1").Caption = Cl_VariablesGlobales.Serie1
				.Columns("Serie2").Visible = CBool(MbytManejaSerie2)
				.Columns("Serie2").Caption = Cl_VariablesGlobales.Serie2
				.Columns("Serie3").Visible = CBool(MbytManejaSerie3)
				.Columns("Serie3").Caption = Cl_VariablesGlobales.Serie3
				.Columns("VrCosto").Visible = CBool(GintMuestraCosto)
				.Columns("VrIva").Visible = False
				.Columns("Total").Visible = False

				If Forma.TransaccionG.IntUndMedida Then
					.Columns("Unidad").Visible = True
					.Columns("Unidad").OptionsColumn.AllowFocus = False
				Else
					.Columns("Unidad").Visible = False
					.Columns("Unidad").OptionsColumn.AllowFocus = False
				End If

				If MBytMenudeo Then
					.Columns("Unidad").Visible = CBool(MBytMenudeo)
					.Columns("Unidad").OptionsColumn.AllowFocus = True
				End If

				If Forma.TransaccionG.IntGratis = 1 Then
					.Columns("Gratis").Visible = True
					.Columns("Gratis").OptionsColumn.AllowFocus = True
				Else
					.Columns("Gratis").Visible = False
					.Columns("Gratis").OptionsColumn.AllowFocus = False
				End If

				If Forma.TransaccionG.IntBaseImptoDet = 1 Then
					.Columns("VrBaseImpto").Visible = True
					.Columns("VrBaseImpto").OptionsColumn.AllowFocus = False
				Else
					.Columns("VrBaseImpto").Visible = False
					.Columns("VrBaseImpto").OptionsColumn.AllowFocus = False
				End If

				'.Columns("Unidad").Tag = "TblUnidades"
				.Columns("Unidad").Tag = "QryPresentacion"


				.Columns("Factor").Visible = CBool(MBytManejaFactor)
				.Columns("Factor").OptionsColumn.AllowFocus = True
				If AsignaFactor <> 0 Then
					.Columns("Factor").OptionsColumn.AllowFocus = False

				End If


				.Columns("PDes").Visible = CBool(GBytDescuento)
				.Columns("VrDes").Visible = CBool(GBytDescuento)
				.Columns("Sucursal").Visible = CBool(GbytSucursalDeta)
				.Columns("Sucursal").Tag = "TblSucursales"
				.Columns("CCosto").Visible = CBool(GbytCCostoDet)
				.Columns("CCosto").Tag = "TblCCosto"
				.Columns("SubCCosto").Visible = CBool(GbytSubCCostoDet)
				.Columns("SubCCosto").Tag = "TblSubCCosto"
				.Columns("Vendedor").Visible = CBool(GbytVendedorDet)
				.Columns("Vendedor").Tag = "TblVendedores"
				.Columns("Bodega").Visible = CBool(GbytBodegaDet)
				.Columns("Bodega").Tag = "TblBodegas"
				.Columns("Tercero").Visible = CBool(GbytTerceroDet)
				.Columns("Tercero").Tag = "TblTerceros"

				.Columns("Dependencia").Visible = CBool(BytDependenciaDet)
				.Columns("Dependencia").Tag = "TblVinculados"
				.Columns("VrImpuesto1").Visible = CBool(GbytImpuesto1)
				'.Columns("VrImpuesto1").Visible = False
				.Columns("Fecha1").Visible = CBool(GintMuestraFecha1)
				.Columns("Fecha2").Visible = CBool(GintMuestraFecha2)
				'formato de fecha corta o larga
				If Forma.TransaccionG.IntFormatoFecha = 1 Then
					.Columns("Fecha1").ColumnEdit = Cl_VariablesGlobales.RepFormatoFechaHora
					.Columns("Fecha2").ColumnEdit = Cl_VariablesGlobales.RepFormatoFechaHora
				Else
					.Columns("Fecha1").ColumnEdit = Nothing
					.Columns("Fecha2").ColumnEdit = Nothing
				End If

				.Columns("ProductoU").Visible = False
				.Columns("BodegaU").Visible = False
				.Columns("LoteU").Visible = False
				.Columns("TallaU").Visible = False
				.Columns("ColorU").Visible = False
				.Columns("UbicacionU").Visible = False
				.Columns("SerieU").Visible = False
				.Columns("Serie1U").Visible = False
				'.Columns("Id").Visible = False
				Forma.DgrDetalle.SetOpcionesDocumento()
				.Columns("Producto").Width = 100
				.Columns("Descripcion").Width = 200
				.Columns("Detalle").Width = 200
				'Forma.DgrDetalle.SetOpcionesDocumento()

				Forma.DgrDetalle.Formatogrid(False)




				Forma.DgrDetalle.PonerFormatoColumna("PDes", Cl_VariablesGlobales.RepFormatoPorcentaje2)








				'.Columns("PDes").DisplayFormat.FormatString = "P2"



				.Columns("PDes").OptionsColumn.AllowFocus = CBool(DBytCapturaPorDescuento)
				.Columns("VrDes").OptionsColumn.AllowFocus = CBool(DBytCapturaDescuento)
				.Columns("VrIva").OptionsColumn.AllowFocus = False
				.Columns("VrImpuesto1").OptionsColumn.AllowFocus = False
				'.Columns("VrCosto").OptionsColumn.AllowFocus = CBool(GintCapturaCosto1)

				'forma.DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.FormatoCantidad)
				'.Columns("VrUnitario").ColumnEdit = Cl_VariablesGlobales.FormatoCalculadoraV

				Forma.DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCalculadoraC)
				Forma.DgrDetalle.PonerFormatoColumna("CantidadInv", Cl_VariablesGlobales.RepFormatoCalculadoraC)
				Forma.DgrDetalle.PonerFormatoColumna("VrUnitario", Cl_VariablesGlobales.RepFormatoCalculadoraV)
				Forma.DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorDet)
				Forma.DgrDetalle.PonerFormatoColumna("Total", Cl_VariablesGlobales.RePFormatoValorDet)
				Forma.DgrDetalle.PonerFormatoColumna("VrDes", Cl_VariablesGlobales.RePFormatoValorDet)
				Forma.DgrDetalle.PonerFormatoColumna("VrIva", Cl_VariablesGlobales.RePFormatoValorDet)
				Forma.DgrDetalle.PonerFormatoColumna("Factor", Cl_VariablesGlobales.RepFormatoCalculadoraC)
				Forma.DgrDetalle.PonerFormatoColumna("Serie2", Cl_VariablesGlobales.RepFormatoCalculadoraC)
				Forma.DgrDetalle.PonerFormatoColumna("Serie3", Cl_VariablesGlobales.RepFormatoPorcentaje2)

				.Columns("Valor").OptionsColumn.AllowFocus = False
				.Columns("Total").OptionsColumn.AllowFocus = False
				.Columns("VrUnitario").OptionsColumn.AllowFocus = True

				.Columns("Factor").Caption = StrFactorTexto

				If GintCapturaTotal = 1 Then
					.Columns("Valor").OptionsColumn.AllowFocus = True
					.Columns("VrUnitario").OptionsColumn.AllowFocus = False
				End If
				.Columns("BienCubierto").Visible = False
				Cl_FuncionesDoc.HabilitaPrecioUnitario(Forma.DgrDetalle, IntValorUnitarioTr)

				'se hace una validacion para si el documento es electro
				If Forma.TransaccionG.IntTipoDocumentoElectronico = 6 Then
					.Columns("PDes").OptionsColumn.AllowFocus = False
					.Columns("VrDes").OptionsColumn.AllowFocus = False
					.Columns("Valor").OptionsColumn.AllowFocus = False
					.Columns("VrUnitario").OptionsColumn.AllowFocus = False
					.Columns("Cantidad").OptionsColumn.AllowFocus = False
					.Columns("CantidadInv").OptionsColumn.AllowFocus = False
				End If

				.Columns("Serie").BestFit()
			End With
			Forma.DgrDetalle.GridView1.OptionsSelection.EnableAppearanceFocusedRow = False
			If Cl_VariablesGlobales.TotalizaCantidad Then
				Forma.DgrDetalle.PonerTotalGrid("Cantidad", 1)
			End If



			'With forma.DgrDetalle.GridView1.OptionsView
			'.ColumnAutoWidth = Cl_FuncionesBD.GetEmpresaCampoBoolean("IntGridAltoAnchar")
			'End With
			If Foco = True Then
				Forma.DgrDetalle.GridView1.FocusedColumn = Forma.DgrDetalle.GridView1.Columns("Producto")
				Forma.DgrDetalle.GridView1.MoveLast()
				Forma.DgrDetalle.Focus()
				'forma.DgrDetalle.GridView1.AddNewRow()

			End If

			'no permite ver las columnas ocultas en el Seleccionador de Columnas
			Forma.DgrDetalle.GridView1.OptionsCustomization.AllowColumnMoving = False

		Catch ex As Exception
			Throw ex
		End Try
	End Sub


	Public Sub LeerTRansaccionesSumanCosto()
		Try
			Dim StrSql As String = ""
			Dim DtDocSuma As DataTable
			Dim DtDetalle As DataTable
			Dim DtDocumentos As DataTable


			StrSql = "Select IntTransaccion as Tr" & vbCrLf

			StrSql += " ,TblTransacciones.StrDescripcion as Descripcion" & vbCrLf
			StrSql += " ,IntDocumento As Doc" & vbCrLf

			If Forma.TransaccionG.IntIvaenCosto Then
				StrSql += ", InTTotal AS Total " & vbCrLf
			Else
				StrSql += ", IntSubtotal AS Total " & vbCrLf
			End If

			StrSql += " FROM TblDocumentos " & vbCrLf
			StrSql += " INNER JOIN  TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
			StrSql += "Where tbldocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And TblDocumentos.StrTranCostos = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And TblDocumentos.StrDocCostos = '" & Forma.TxtDocumento.Text & "'" & vbCrLf
			StrSql += " and TblTransacciones.IntUtilidad = 1 " & vbCrLf
			StrSql += "ORDER BY Datfecha" & vbCrLf

			Forma.CMDDocSumaCosto = New Cl_EjecutarSQL

			DtDocSuma = Forma.CMDDocSumaCosto.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

			If DtDocSuma.Rows.Count <= 0 Then
				Forma.DgrSuma.DataSource = DtDocSuma
				Exit Sub
			End If


			DtDocumentos = DtDocSuma.Copy()
			DtDetalle = GetDetalleDocumentos(DtDocumentos, 0)

			With Forma.DgrSuma
				.DataSource = Nothing
				.DataSource = CrearVistaGrid(DtDocumentos, DtDetalle, 0) ' DtDocSuma 'Forma.CMDDocSumaCosto.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				.PonerFormatoColumna("Total", Cl_VariablesGlobales.RePFormatoValorDet)
				.GridView1.Columns("Tr").Width = 30
				.GridView1.Columns("Descripcion").Width = 250
				.GridView1.Columns("Doc").Width = 40
				.GridView1.Columns("Total").Width = 100
				.PonerTotalGrid("Total", 1)
				.GridView1.OptionsDetail.ShowDetailTabs = False
				.GridView1.OptionsDetail.SmartDetailExpand = True

			End With

		Catch ex As Exception
			Throw ex
		End Try
	End Sub


	Public Sub LeerTRansaccionesRestaCosto()
		Try
			Dim StrSql As String = ""
			Dim DtDocResta As DataTable
			Dim DtDetalle As DataTable
			Dim DtDocumentos As DataTable


			StrSql = "Select IntTransaccion as Tr, 
                       TblTransacciones.StrDescripcion as Descripcion" & vbCrLf
			StrSql += " ,IntDocumento as Doc" & vbCrLf

			If Forma.TransaccionG.IntIvaenCosto Then
				StrSql += ", InTTotal AS Total " & vbCrLf
			Else
				StrSql += ", IntSubtotal AS Total " & vbCrLf
			End If
			StrSql += " FROM TblDocumentos " & vbCrLf
			StrSql += " INNER JOIN  TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
			StrSql += "Where tbldocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And TblDocumentos.StrTranCostos = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And TblDocumentos.StrDocCostos = '" & Forma.TxtDocumento.Text & "'" & vbCrLf
			StrSql += " and TblTransacciones.IntUtilidad = -1 " & vbCrLf
			StrSql += "ORDER BY Datfecha" & vbCrLf

			Forma.CMDDocRestaCosto = New Cl_EjecutarSQL

			DtDocResta = Forma.CMDDocRestaCosto.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

			If DtDocResta.Rows.Count <= 0 Then
				Forma.DgrResta.DataSource = DtDocResta
				Exit Sub
			End If


			DtDocumentos = DtDocResta.Copy()
			DtDetalle = GetDetalleDocumentos(DtDocumentos, 1)

			With Forma.DgrResta
				.DataSource = Nothing
				.DataSource = CrearVistaGrid(DtDocumentos, DtDetalle, 1)
				.PonerFormatoColumna("Total", Cl_VariablesGlobales.RePFormatoValorDet)
				.GridView1.Columns("Tr").Width = 30
				.GridView1.Columns("Descripcion").Width = 250
				.GridView1.Columns("Doc").Width = 40
				.GridView1.Columns("Total").Width = 100
				.PonerTotalGrid("Total", 1)
				.GridView1.OptionsDetail.ShowDetailTabs = False
			End With

		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	Private Sub LeerProductosComando(ByRef Cmd As Cl_EjecutarSQL)
		Dim j As Integer
		Dim SqlUpdate As String
		Dim SqlInsert As String
		Dim SqlDelete As String
		Dim StrCondicion As String
		Cmd.da.UpdateCommand = Cmd.SqlUpdate
		Cmd.da.DeleteCommand = Cmd.SqlDelete
		Cmd.da.InsertCommand = Cmd.SqlInsert
		Try

			Dim Param(50) As Cl_VariablesGlobales.Parametro

			Dim CmdTipoD1 As New Cl_EjecutarSQL(1)
			Param(1).Campo = "Empresa"
			Param(2).Campo = "Transaccion"
			Param(3).Campo = "Documento"
			Param(4).Campo = "Producto"
			Param(5).Campo = "Bodega"
			Param(6).Campo = "Lote"
			Param(7).Campo = "Talla"
			Param(8).Campo = "Color"
			Param(9).Campo = "Serie"
			Param(10).Campo = "Serie1"
			Param(11).Campo = "Serie2"
			Param(12).Campo = "Serie3"
			Param(13).Campo = "DocRefD"
			Param(14).Campo = "Cantidad"
			Param(15).Campo = "CantidadInv"
			Param(16).Campo = "VrImpuesto1"
			Param(17).Campo = "VrUnitario"
			Param(18).Campo = "Valor"
			Param(19).Campo = "PDes"
			Param(20).Campo = "VrDes"
			Param(21).Campo = "Factor"
			Param(22).Campo = "VrIva"
			Param(23).Campo = "Unidad"
			Param(24).Campo = "Fecha1"
			Param(25).Campo = "Fecha2"
			Param(26).Campo = "Sucursal"
			Param(27).Campo = "CCosto"
			Param(28).Campo = "SubCCosto"
			Param(29).Campo = "Vendedor"
			Param(30).Campo = "VrCosto"
			Param(31).Campo = "Detalle"
			Param(32).Campo = "ReteFte"
			Param(33).Campo = "Tercero"
			Param(34).Campo = "Dependencia"
			Param(35).Campo = "SaldoI"
			Param(36).Campo = "VUSaldoI"
			Param(37).Campo = "SaldoF"
			Param(38).Campo = "VUSaldoF"
			Param(39).Campo = "ProductoU"
			Param(40).Campo = "BodegaU"
			Param(41).Campo = "LoteU"
			Param(42).Campo = "TallaU"
			Param(43).Campo = "ColorU"
			Param(44).Campo = "SerieU"
			Param(45).Campo = "Serie1U"
			Param(46).Campo = "Gratis"
			Param(47).Campo = "VrBaseImpto"
			Param(48).Campo = "BienCubierto"
			Param(49).Campo = "Ubicacion"
			Param(50).Campo = "UbicacionU"
			'Param(44).Campo = "Id"





			For j = 1 To UBound(Param)
				Cl_FuncionesBD.GetDatosParametro(Param(j))
				Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
				Cmd.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
				Cmd.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
			Next

			'Condicion de los comandos
			StrCondicion = " Where IntEmpresa=@Empresa" & vbCrLf
			StrCondicion += "And IntTransaccion=@Transaccion" & vbCrLf
			StrCondicion += "And IntDocumento=@Documento" & vbCrLf
			StrCondicion += "And StrProducto=@ProductoU" & vbCrLf
			StrCondicion += "And IntBodega=@BodegaU" & vbCrLf
			StrCondicion += "And StrLote=@LoteU" & vbCrLf
			StrCondicion += "And StrTalla=@TallaU" & vbCrLf
			StrCondicion += "And StrColor=@ColorU" & vbCrLf
			StrCondicion += "And StrUbicacion=@UbicacionU" & vbCrLf
			StrCondicion += "And StrSerie=@SerieU" & vbCrLf
			StrCondicion += "And StrSerie1=@Serie1U" & vbCrLf
			'StrCondicion += "And IntGratis=@Gratis" & vbCrLf
			'StrCondicion += "And IntVlrBaseImpto=@VrBaseImpto" & vbCrLf
			'StrCondicion += " And IntId=@Id" & vbCrLf



			'Comando Update
			SqlUpdate = "Update TblDetalleDocumentos " & vbCrLf
			SqlUpdate += "Set StrProducto=@Producto" & vbCrLf
			SqlUpdate += ", StrDescripcion1 =@Detalle" & vbCrLf
			SqlUpdate += ", IntBodega =@Bodega" & vbCrLf
			SqlUpdate += ", StrLote =@Lote" & vbCrLf
			SqlUpdate += ", StrTalla =@Talla" & vbCrLf
			SqlUpdate += ", StrColor =@Color" & vbCrLf
			SqlUpdate += ", StrUbicacion=@Ubicacion" & vbCrLf
			SqlUpdate += ", StrSerie =@Serie" & vbCrLf
			SqlUpdate += ", StrSerie1 =@Serie1" & vbCrLf
			SqlUpdate += ", StrSerie2 =@Serie2" & vbCrLf
			SqlUpdate += ", StrSerie3 =@Serie3" & vbCrLf
			SqlUpdate += ", IntDocRefD =@DocRefD" & vbCrLf
			SqlUpdate += ", IntCantidadDoc =@Cantidad" & vbCrLf
			If Forma.TransaccionG.IntManMenudeo = 0 Then
				SqlUpdate += ", IntCantidad =@Cantidad" & vbCrLf
			Else
				SqlUpdate += ", IntCantidad =@CantidadInv" & vbCrLf
			End If
			SqlUpdate += ", IntFactor =@Factor" & vbCrLf
			SqlUpdate += ", IntValorUnitario =@VrUnitario" & vbCrLf
			SqlUpdate += ", IntValorTotal =@Valor" & vbCrLf
			SqlUpdate += ", IntPorDescuento =@PDes" & vbCrLf
			SqlUpdate += ", IntValorDescuento =@VrDes" & vbCrLf
			SqlUpdate += ", IntVrImpuesto1 =@VrImpuesto1" & vbCrLf
			SqlUpdate += ", IntValorIva =@VrIva" & vbCrLf
			SqlUpdate += ", IntReteFte =@ReteFte" & vbCrLf
			SqlUpdate += ", IntValorCosto =@VrCosto" & vbCrLf
			SqlUpdate += ", StrUnidad =@Unidad" & vbCrLf
			SqlUpdate += ", DatFecha1 =@Fecha1" & vbCrLf
			SqlUpdate += ", DatFecha2 =@Fecha2" & vbCrLf
			SqlUpdate += ", StrSucursal =@Sucursal" & vbCrLf
			SqlUpdate += ", StrCCosto =@CCosto" & vbCrLf
			SqlUpdate += ", StrSubCCosto =@SubCCosto" & vbCrLf
			SqlUpdate += ", StrVendedor =@Vendedor" & vbCrLf
			SqlUpdate += ", StrTercero =@Tercero" & vbCrLf
			SqlUpdate += ", StrVinculado =@Dependencia" & vbCrLf
			SqlUpdate += ", IntSaldoI =@SaldoI" & vbCrLf
			SqlUpdate += ", IntVUSaldoI =@VUSaldoI" & vbCrLf
			SqlUpdate += ", IntSaldoF =@SaldoF" & vbCrLf
			SqlUpdate += ", IntVUSaldoF =@VUSaldoF" & vbCrLf
			SqlUpdate += ", IntGratis =@Gratis" & vbCrLf
			SqlUpdate += ", IntVlrBaseImpto =@VrBaseImpto" & vbCrLf
			SqlUpdate += ", IntBienCubierto =@BienCubierto" & vbCrLf

			SqlUpdate = SqlUpdate & StrCondicion
			Cmd.SqlUpdate.CommandText = SqlUpdate

			'Comando Insert
			SqlInsert = "Insert  into TblDetalleDocumentos(IntEmpresa, IntTransaccion, intDocumento, StrProducto, StrDescripcion1, IntBodega, StrLote, StrTalla, StrColor,  StrUbicacion"
			SqlInsert += ", StrSerie"
			SqlInsert += ", StrSerie1"
			SqlInsert += ", StrSerie2"
			SqlInsert += ", StrSerie3"
			SqlInsert += ", IntDocRefD"
			SqlInsert += ", IntCantidadDoc "
			SqlInsert += ", IntCantidad "
			SqlInsert += ", IntFactor"
			SqlInsert += ", IntValorUnitario"
			SqlInsert += ", IntValorTotal"
			SqlInsert += ", IntPorDescuento"
			SqlInsert += ", IntValorDescuento"
			SqlInsert += ", IntVrImpuesto1"
			SqlInsert += ", IntValorIva"
			SqlInsert += ", IntReteFte"
			SqlInsert += ", IntValorCosto"
			SqlInsert += ", StrUnidad"
			SqlInsert += ", DatFecha1"
			SqlInsert += ", DatFecha2"
			SqlInsert += ", StrSucursal"
			SqlInsert += ", StrCCosto"
			SqlInsert += ", StrSubCCosto"
			SqlInsert += ", StrVendedor"
			SqlInsert += ", StrTercero"
			SqlInsert += ", StrVinculado"
			SqlInsert += ", IntSaldoI"
			SqlInsert += ", IntVUSaldoI"
			SqlInsert += ", IntSaldoF"
			SqlInsert += ", IntVUSaldoF"
			SqlInsert += ", IntGratis"
			SqlInsert += ", IntVlrBaseImpto"
			SqlInsert += ", IntBienCubierto"
			SqlInsert += ") "
			SqlInsert += " Select @Empresa" & vbCrLf
			SqlInsert += ",@Transaccion" & vbCrLf
			SqlInsert += ",@Documento" & vbCrLf
			SqlInsert += ",@Producto" & vbCrLf
			SqlInsert += ",@Detalle" & vbCrLf
			SqlInsert += ",@Bodega" & vbCrLf
			SqlInsert += ",@Lote" & vbCrLf
			SqlInsert += ",@Talla" & vbCrLf
			SqlInsert += ",@Color" & vbCrLf
			SqlInsert += ", @Ubicacion" & vbCrLf
			SqlInsert += ",@Serie" & vbCrLf
			SqlInsert += ",@Serie1" & vbCrLf
			SqlInsert += ",@Serie2" & vbCrLf
			SqlInsert += ",@Serie3" & vbCrLf
			SqlInsert += ",@DocRefD" & vbCrLf
			SqlInsert += ",@Cantidad" & vbCrLf
			If Forma.TransaccionG.IntManMenudeo = 0 Then
				SqlInsert += ",@Cantidad" & vbCrLf
			Else
				SqlInsert += ",@CantidadInv" & vbCrLf
			End If
			SqlInsert += ",@Factor" & vbCrLf
			SqlInsert += ",@VrUnitario" & vbCrLf
			SqlInsert += ",@Valor" & vbCrLf
			SqlInsert += ",@PDes" & vbCrLf
			SqlInsert += ",@VrDes" & vbCrLf
			SqlInsert += ",@VrImpuesto1" & vbCrLf
			SqlInsert += ",@VrIva" & vbCrLf
			SqlInsert += ",@ReteFte" & vbCrLf
			SqlInsert += ",@VrCosto" & vbCrLf
			SqlInsert += ",@Unidad" & vbCrLf
			SqlInsert += ",@Fecha1" & vbCrLf
			SqlInsert += ",@Fecha2" & vbCrLf
			SqlInsert += ",@Sucursal" & vbCrLf
			SqlInsert += ",@CCosto" & vbCrLf
			SqlInsert += ",@SubCCosto" & vbCrLf
			SqlInsert += ",@Vendedor" & vbCrLf
			SqlInsert += ",@Tercero" & vbCrLf
			SqlInsert += ",@Dependencia" & vbCrLf
			SqlInsert += ",@SaldoI" & vbCrLf
			SqlInsert += ",@VUSaldoI" & vbCrLf
			SqlInsert += ",@SaldoF" & vbCrLf
			SqlInsert += ",@VUSaldoF" & vbCrLf
			SqlInsert += ",@Gratis" & vbCrLf
			SqlInsert += ",@VrBaseImpto" & vbCrLf
			SqlInsert += ",@BienCubierto" & vbCrLf
			Cmd.SqlInsert.CommandText = SqlInsert

			'Comando Delete
			SqlDelete = "Delete From TblDetalleDocumentos " & vbCrLf
			SqlDelete += StrCondicion & vbCrLf
			Cmd.SqlDelete.CommandText = SqlDelete

		Catch ex As Exception
			Throw ex
		End Try
	End Sub



	Public Sub LeerCuotas(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Foco As Boolean)

		Dim StrSql As String = ""

		Try
			Forma.DgrCuotas.Visible = True
			StrSql = "Select IntEmpresa As Empresa" & vbCrLf
			StrSql += ",IntTransaccion As Transaccion" & vbCrLf
			StrSql += ",IntDocumento As Documento" & vbCrLf
			StrSql += ",IntCuota As Cuota" & vbCrLf
			StrSql += ",DatVencimiento As Vence" & vbCrLf
			StrSql += ",IntPorcentaje As Porcentaje" & vbCrLf
			StrSql += ",IntValor As Valor" & vbCrLf
			StrSql += ",IntCapital As Capital" & vbCrLf
			StrSql += ",IntInteres As Interes" & vbCrLf

			StrSql += "From TblDocumentosCuotas " & vbCrLf
			StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
			StrSql += "And IntDocumento = " & Pdocumento & vbCrLf
			StrSql += "Order by intCuota" & vbCrLf
			Forma.DgrCuotas.DataSource = CmdCuotas.SelectSqlDataSet(StrSql, "TB1").Tables(0)
			CmdCuotas.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			CmdCuotas.ds.Tables(0).Columns("Transaccion").DefaultValue = Ptransaccion
			CmdCuotas.ds.Tables(0).Columns("Documento").DefaultValue = Pdocumento
			'cmdCuotas.ds.Tables(0).Columns("Producto").DefaultValue = ""
			FormatoGridCuotas()


			If Foco = True Then
				Forma.DgrCuotas.GridView1.FocusedColumn = Forma.DgrCuotas.GridView1.Columns("Cuota")
				Forma.DgrCuotas.GridView1.MoveLast()
				Forma.DgrCuotas.Focus()
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	Public Sub CambiaColumna(ByVal Columna As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
		Dim PProducto1 As String = ""
		Dim PUnidad1 As String = ""
		Dim MValor As String = ""
		Dim PstrCampoAnt As String = ""
		Dim PstrCampo As String = ""

		Try
			Forma.DgrDetalle.ContextMenuStrip = Nothing

			BolExiste = True
			With Forma.DgrDetalle.GridView1
				Try
					PstrCampoAnt = Columna.PrevFocusedColumn.FieldName
				Catch ex As Exception

				End Try
				Try
					PstrCampo = Columna.FocusedColumn.FieldName
				Catch ex As Exception

				End Try
				Try
					MValor = .GetRowCellValue(.FocusedRowHandle, PstrCampo)
				Catch ex As Exception

				End Try

				Try
					PProducto1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
				Catch ex As Exception
					PProducto1 = ""
				End Try

				Try
					PUnidad1 = .GetRowCellValue(.FocusedRowHandle, "Unidad")
				Catch ex As Exception
					PUnidad1 = ""
				End Try



				Select Case LCase(PstrCampoAnt)
					Case "producto"
						MuestraDatos(PstrCampoAnt)
						'se valida si es el primer registro
						If .RowCount = 1 Then
							'se consulta si ya el encabezado del documento existe
							If Cl_FuncionesBD.ValidaDocumentoExista(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text) = 0 Then
								Cl_FuncionesForms.MensajeAdvertencia("El documento no se ha grabado")
								LeerDetalle(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, False)
								Exit Sub
							End If
						End If
						If Len(PProducto1) = 0 Then
							.FocusedColumn = .Columns("Producto")
							Exit Sub

						End If
						If .Columns("Vendedor").Visible Then
							.Columns("Vendedor").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetLineaCampoByte(Cl_FuncionesBD.GetProductoCampoString(PProducto1, "StrLinea"), "IntVendedorDetalle")
						End If

					Case "cantidad"
						Dim CantidadParaPorrateo As Double
						Dim Cant As Double = .GetRowCellValue(.FocusedRowHandle, "Cantidad")
						CantidadParaPorrateo = Cant * (1 - (Forma.TransaccionG.IntFactorFactor / 100))
						.SetRowCellValue(.FocusedRowHandle, "Serie2", CantidadParaPorrateo)

					Case Else


				End Select

				Try
					PstrCampo = Columna.FocusedColumn.FieldName
				Catch ex As Exception

				End Try

				Select Case LCase(PstrCampo)
					Case "producto"
						Forma.DgrDetalle.ContextMenuStrip = Forma.ContextMenuStrip1()
						With Forma.DgrDetalle.GridView1
							Try
								PProducto1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
							Catch ex As Exception
								PProducto1 = ""
							End Try
						End With
					Case "cantidad"


						If (GintAsumeCantidadUno = 1 Or GintAsumeCantidadUno = 2) And Forma.DgrDetalle.GridView1.IsNewItemRow(.FocusedRowHandle) = True Then
							Dim CantBase As Double
							Dim CapCant As Byte

							With Forma.DgrDetalle.GridView1
								Try
									PProducto1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
								Catch ex As Exception
									PProducto1 = ""
								End Try


								CapCant = Cl_FuncionesBD.GetProductoCampoByte(PProducto1, "IntCapturaCantidad")

								If CapCant = 1 Then
									If Cl_VariablesGlobales.PuertoBalanza.TipoPuerto = Cl_VariablesGlobales._TipoPuerto.DataLogic Then
										Forma.FuncionesHardware.EscribirPuertoSerial(Cl_VariablesGlobales.PuertoBalanza.ComandoPesa & vbCr)
									Else
										CantBase = Cl_FuncionesBD.LeerPuertoSerialDouble(Cl_VariablesGlobales.PuertoBalanza)
										Ingresacantidad(Columna, CantBase, GintAsumeCantidadUno)
									End If

								Else
									CantBase = 1
									Ingresacantidad(Columna, CantBase, GintAsumeCantidadUno)
								End If


							End With


						End If
					Case "lote"
						If Cl_FuncionesBD.GetProductoCampoByte(PProducto1, "IntManLote") = 0 Then
							Forma.DgrDetalle.SetVrDefectoGrid("Lote", MValor, True, True, False)
							.FocusedColumn = .Columns("Lote")
							SendKeys.Send("{ENTER}")
						End If

					Case "pdes"

						If DBytCapturaPorDescuento = 2 Then
							SendKeys.Send("{ENTER}")
						End If


				End Select


				MuestraDatos(PstrCampo)


				If Forma.DgrDetalle.ActualizoColumna Then
					'se hace validacion si el documento es diferente a una compra electronica
					If Forma.TransaccionG.IntTipoDocumentoElectronico <> 6 Then
						CalculaValores()
					End If

					PstrCampo = PstrCampo

				End If
				Forma.DgrDetalle.ActualizoColumna = False




			End With
		Catch ex As Exception
			Throw ex
		End Try

	End Sub
	Public Sub Ingresacantidad(ByVal Columna As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs, ByVal PCantBase As Double, ByVal GintAsumeCantidadUno As Integer)
		Dim PProducto1 As String = ""
		Dim PUnidad1 As String = ""
		Dim PLote As String = ""
		Dim PTalla As String = ""
		Dim PColor As String = ""
		Dim PUbicacion As String = ""
		Dim PBodega As String = ""
		Dim Respuesta As Integer
		Dim Mensaje As String = ""
		Dim Cantidad As Double = PCantBase * GintSignoCantidad

		Try
			With Forma.DgrDetalle.GridView1

				Try
					PProducto1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
				Catch ex As Exception
					PProducto1 = ""
				End Try

				Try
					PLote = .GetRowCellValue(.FocusedRowHandle, "Lote")
				Catch ex As Exception
					PLote = ""
				End Try

				Try
					PTalla = .GetRowCellValue(.FocusedRowHandle, "Talla")
				Catch ex As Exception
					PTalla = ""
				End Try

				Try
					PColor = .GetRowCellValue(.FocusedRowHandle, "Color")
				Catch ex As Exception
					PColor = ""
				End Try

				Try
					PUbicacion = .GetRowCellValue(.FocusedRowHandle, "Ubicacion")
				Catch ex As Exception
					PUbicacion = ""
				End Try

				Try
					PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
				Catch ex As Exception
					PBodega = ""
				End Try
				Try
					PUnidad1 = .GetRowCellValue(.FocusedRowHandle, "Unidad")
				Catch ex As Exception
					PUnidad1 = ""
				End Try
			End With

			If MintValidaCantidad = 1 Then
				Dim CantidadMinima As Double = Cl_FuncionesBD.GetTransaccionCampoDouble(Forma.TblTransaccion.TxtClave.Text, "IntCantidadMinima")
				If Cl_FuncionesDoc.ValidaCantidad(Forma.TblTransaccion.TxtClave.Text, GBytMensajeMaximo, GBytMensajeMinimo, MintTipoTransaccion, MintControlExistencias, MBytManejaEnsamble, PProducto1, PUnidad1, PLote, PTalla, PColor, PBodega, Respuesta, Mensaje, Cantidad, CantidadMinima, PUbicacion) < 2 Then

					Forma.DgrDetalle.SetVrDefectoGrid("Cantidad", Cantidad, True, True, True)
					Forma.DgrDetalle.GridView1.FocusedColumn = Forma.DgrDetalle.GridView1.Columns("Cantidad")
					If GintAsumeCantidadUno = 1 Then
						SendKeys.Send("{ENTER}")
					End If

				Else
					If Respuesta = 1 Then
						With Forma.DgrDetalle.GridView1
							.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
						End With
					End If
					If Respuesta = 2 Then
						Forma.DgrDetalle.GridView1.SetColumnError(Forma.DgrDetalle.GridView1.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
					End If

				End If
			Else
				Forma.DgrDetalle.SetVrDefectoGrid("Cantidad", Cantidad, True, True, True)
				Forma.DgrDetalle.GridView1.FocusedColumn = Forma.DgrDetalle.GridView1.Columns("Cantidad")
				If GintAsumeCantidadUno = 1 Then
					SendKeys.Send("{ENTER}")
				End If

			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Sub


	Public Sub ActualizaFila(ByVal Fila As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs)
		Try

			Dim valor As String
			With Forma.DgrDetalle.GridView1
				valor = .GetRowCellValue(.FocusedRowHandle, "Producto")
			End With

			Cl_FuncionesDoc.HabilitaPrecioUnitario(Forma.DgrDetalle, IntValorUnitarioTr, valor)

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Private Sub MuestraDatos(PstrCampo1 As String)
		'Dim PstrCampo As String = ""
		Dim MValor As String = ""

		Try
			With Forma.DgrDetalle.GridView1

				'Try
				'    PstrCampo = .FocusedColumn.FieldName
				'Catch ex As Exception
				'End Try

				Try
					MValor = .GetRowCellValue(.FocusedRowHandle, PstrCampo1)
				Catch ex As Exception

				End Try
			End With




		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	Public Sub MuestraSaldo(ByVal PxLote As Boolean, ByVal PxTalla As Boolean, ByVal PxColor As Boolean)
		Dim PProducto As String = ""
		Dim PLote As String = "0"
		Dim PTalla As String = "0"
		Dim PColor As String = "0"
		Dim PBodega As String = "0"


		Try
			With Forma.DgrDetalle.GridView1
				Try
					PProducto = .GetRowCellValue(.FocusedRowHandle, "Producto")
				Catch ex As Exception

				End Try



				If PProducto <> Nothing Then
					If PxLote Or PxTalla Or PxColor Then
						PLote = .GetRowCellValue(.FocusedRowHandle, "Lote")
						PTalla = .GetRowCellValue(.FocusedRowHandle, "Talla")
						PColor = .GetRowCellValue(.FocusedRowHandle, "Color")
					Else
						PLote = "0"
						PTalla = "0"
						PColor = "0"
					End If

					PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")


				End If

			End With
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub CalculaValores()

		Try

			Cl_FuncionesDoc.Recalcularvalores(Forma.DgrDetalle, StrTransaccion, Forma.TblTercero.TxtClave.Text, Forma.DocumentoG, Forma.TransaccionG, False, GBolIvaIncluido1, True)
			' Ojo si no se hace doble no actualiza el iva, revisar
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	Public Sub NuevaFila()



		Dim nreg As Integer = 0
		nreg = CmdDet.ds.Tables(0).Rows.Count

		Try

			If NroRegDocumentos(0) = 0 Or nreg < NroRegDocumentos(0) Then

			Else

				Cl_FuncionesForms.MensajeAdvertencia("Ha sobrepasado el nro de registros del formato, el cual es: " & NroRegDocumentos(0) & vbCrLf & " Si continua, la impresión se saldrá de los límites establecidos.")
			End If
		Catch ex As Exception
			Throw ex
		End Try
		'Forma.DgrDetalle.GridView1.Columns("PDes").OptionsColumn.AllowFocus = CBool(DBytCapturaPorDescuento)
		'Forma.DgrDetalle.GridView1.Columns("PDes").OptionsColumn.AllowFocus = False

	End Sub
	''' <summary>
	''' Procedimiento al cambiar de fila en el detalle del documento
	''' </summary>
	''' <remarks></remarks>
	Public Sub CambiaFila()
		Dim nreg As Integer = 0
		Dim PstrCampo As String = ""

		nreg = CmdDet.ds.Tables(0).Rows.Count

		Try
			Dim VDes As Double
			Dim VTotal As Double

			If NroRegDocumentos(0) = 0 Or nreg <= NroRegDocumentos(0) Then
				With Forma.DgrDetalle.GridView1
					Try
						PstrCampo = .FocusedColumn.FieldName
					Catch ex As Exception

					End Try


					Try
						VTotal = .GetRowCellValue(.FocusedRowHandle, "Valor")
					Catch ex As Exception
						VTotal = 0
					End Try
					Try
						VDes = .GetRowCellValue(.FocusedRowHandle, "VrDes")
					Catch ex As Exception
					End Try
				End With

				MuestraDatos(PstrCampo)


			Else

				'Forma.FuncionesForms.MensajeAdvertencia("Ha sobrepasado el nro de registros del formato, el cual es: " & NroRegDocumentos(0) & vbCrLf & " Si continua, la impresión se saldrá de los límites establecidos.")
			End If
			With Forma.DgrDetalle.GridView1
				Try
					PProductoAnt = .GetRowCellValue(.FocusedRowHandle, "Producto")
				Catch ex As Exception

				End Try



			End With
			''caso de avicola, diferencia en cantidad y cantidad doc
			''si la transaccion permite grabar realzia actualzaicion de lo que este en cantidad doc se lo asigna a cantidad
			'If Forma.CmdGrabar.Enabled Then
			'    If Forma.TransaccionG.IntManMenudeo = 0 Then
			'        Dim strsql As String = "Update TblDetalledocumentos set IntCantidad = IntcantidadDoc " & vbCrLf
			'        strsql += "Where intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			'        strsql += "And inttransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			'        strsql += "And intdocumento = " & Forma.TxtDocumento.Text & vbCrLf
			'        strsql += "And IntCantidad <> IntcantidadDoc " & vbCrLf
			'        Cl_Funciones.EjecutaInstruccion(strsql, 1)
			'    End If
			'End If

			'Validación de la lista de chequeo
			If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntManLista") Then
				If Cl_FuncionesBD.GetProductoCampoByte(PProductoAnt, "IntListaChequeo") Then
					With Forma.DgrDetalle.GridView1
						Try
							producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
							lote = .GetRowCellValue(.FocusedRowHandle, "Lote")
							talla = .GetRowCellValue(.FocusedRowHandle, "Talla")
							colorLista = .GetRowCellValue(.FocusedRowHandle, "Color")
							bodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
							serie = .GetRowCellValue(.FocusedRowHandle, "Serie")
							serie1 = .GetRowCellValue(.FocusedRowHandle, "Serie1")
						Catch ex As Exception

						End Try

					End With


				Else
					GbytDiasProducto = 0
				End If
			Else
				GbytDiasProducto = 0
			End If

		Catch ex As Exception
			Throw ex
		End Try
		'Forma.DgrDetalle.GridView1.Columns("PDes").OptionsColumn.AllowFocus = True

	End Sub

	Public Function X_GuardarDoc() As Boolean

		Try
			Dim str As String
			Forma.LectorDoc.EndEdit()
			If Forma.CmdDoc.ds.HasChanges Then
				str = Forma.CmdDoc.ActualizarDatosDataSet(Forma.CmdDoc.ds, "TB1")
				If str = "OK" Then
					CmdDescuentoFin.GrabarGrid()
				Else
					Cl_FuncionesForms.MensajeCritico(str)
					Return False
				End If
			Else
				Return True
			End If

		Catch ex As Exception
			Return False
		End Try
		Return True
	End Function

	Public Function Nuevo(ByVal Foco As Boolean) As Boolean
		Dim VTransaccion As String
		Dim VDocumento As Long
		Dim DocumentoNuevo As Long

		Try
			VTransaccion = Forma.TblTransaccion.TxtClave.Text
			VDocumento = Forma.TxtDocumento.Text
			Forma.LectorDoc.AddNew()
			Forma.TblTransaccion.TxtClave.Text = VTransaccion
			Forma.Observaciones.Text = Cl_FuncionesBD.GetTransaccionCampoString(VTransaccion, "StrObservaciones")


			Forma.TxtDocumento.Text = VDocumento
			Forma.TxtDocumento.Focus()
			If VDocumento <> 0 Then
				Nuevo = Cl_FuncionesBD.ValidaConsecutivoDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, DocumentoNuevo)
			Else
				Nuevo = True
			End If


			If MBytControlRangos = 1 And VDocumento <> 0 Then
				If GIntActualizaConsecutivo = 0 Then

					If Cl_FuncionesDoc.ValidaRangoFactura1(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text) = False Then
						Return False
					End If
				End If

			End If

			If Foco Then
				Forma.TxtDocumento.Text = DocumentoNuevo
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Function


	Public Sub FormatoGridCuotas()
		'    forma.DgrDetalle.New1()

		Try
			With Forma.DgrCuotas.GridView1
				.Columns("Empresa").Visible = False
				.Columns("Transaccion").Visible = False
				.Columns("Documento").Visible = False
				Forma.DgrCuotas.Formatogrid(False)
				Forma.DgrCuotas.AltoAnchoGrid(800, 800, 8)
				Forma.DgrCuotas.Top = Forma.TabEncabezado1.Top + Forma.TabEncabezado1.Height
				Forma.DgrCuotas.Width = Forma.TabEncabezado1.Width
				Forma.DgrCuotas.Left = Forma.TabEncabezado1.Left
				.FocusedColumn = .Columns("Cuota")
				.Columns("Porcentaje").DisplayFormat.FormatString = "P"
				Forma.DgrCuotas.PonerTotalGrid("Valor", 1)
				Forma.DgrCuotas.PonerTotalGrid("Capital", 1)
				Forma.DgrCuotas.PonerTotalGrid("Interes", 1)
				Forma.DgrCuotas.PonerTotalGrid("Porcentaje", 1)
				Forma.DgrCuotas.PonerTotalGrid("Cuota", 2)
			End With
			Forma.DgrCuotas.GridView1.OptionsSelection.EnableAppearanceFocusedRow = False
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Function LeerEncabezado(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Foco As Boolean) As Boolean
		Dim StrSql As String
		If Forma.TblTransaccion.TxtClave.Text = "" Then
			Exit Function
		End If

		StrSql = "Select IntEmpresa As Empresa" & vbCrLf
		StrSql += ",IntTransaccion As Transaccion" & vbCrLf
		StrSql += ",IntDocumento As Documento" & vbCrLf
		StrSql += ",IntAno As Ano" & vbCrLf
		StrSql += ",IntPeriodo As Periodo" & vbCrLf
		StrSql += ",DatFecha As Fecha" & vbCrLf
		StrSql += ",DatVencimiento As Vence" & vbCrLf
		StrSql += ",StrTercero As Tercero" & vbCrLf
		StrSql += ",IntValor As Valor" & vbCrLf
		StrSql += ",IntIva As Iva" & vbCrLf
		StrSql += ",IntVrImpuesto1 As Impuesto1" & vbCrLf
		StrSql += ",IntDDescuento As Descuento" & vbCrLf
		StrSql += ",InTTotal  As Total" & vbCrLf
		StrSql += ",StrDVendedor As Vendedor" & vbCrLf
		StrSql += ",StrObservaciones As Observaciones" & vbCrLf
		'StrSql = StrSql & ",IntPasoCupo " & vbCrLf
		StrSql += ",IntRetFte As RetFte " & vbCrLf
		StrSql += ",IntRetIva As RetIva" & vbCrLf
		StrSql += ",IntRetCree As RetCree " & vbCrLf
		StrSql += ",IntRetIca As RetIca" & vbCrLf
		StrSql += ",InTNeto As Neto" & vbCrLf
		StrSql += ",IntEstado Estado" & vbCrLf
		StrSql += ",IntTotalesManual As TotalesManual" & vbCrLf
		StrSql += ",StrReferencia As Referencia" & vbCrLf
		StrSql += ",StrPlazo As Plazo" & vbCrLf
		StrSql += ",StrFormaDePagoDian As FormaDePagoDian" & vbCrLf
		StrSql += ",IntTranAux As TranAux" & vbCrLf
		StrSql += ",IntDocRef As DocRef" & vbCrLf
		StrSql += ",IntBodegaDes As BodegaT" & vbCrLf
		StrSql += ",IntBodega As Bodega" & vbCrLf
		'StrSql = StrSql & ",IntCosto"  & vbCrLf
		StrSql += ",IntSubtotal As Subtotal" & vbCrLf
		StrSql += ",IntPedido As Pedido" & vbCrLf
		StrSql += ",IntVinculado As Dependencia" & vbCrLf

		StrSql += ",IntPorDescuento As PorDescuento" & vbCrLf
		StrSql += ",IntPorDescuentoFin As PorDescuentoFin" & vbCrLf
		StrSql += ",IntValDescuentoFin  As ValDescuentoFin" & vbCrLf
		StrSql += ",DatFeclDescuentoFin As FechaDescuentoFin" & vbCrLf
		StrSql += ",IntPago As Pago" & vbCrLf
		StrSql += ",IntCambio As Cambio" & vbCrLf
		'StrSql = StrSql & ",IntFormaPago " & vbCrLf
		'StrSql = StrSql & ",IntDocumentoPago " & vbCrLf
		'StrSql = StrSql & ",IntRegistros " & vbCrLf
		StrSql += ",IntCuotas As Cuotas" & vbCrLf
		StrSql += ",IntIntervaloCuotas As IntervaloCuotas" & vbCrLf
		StrSql = StrSql & ",StrUsuarioGra As UsuarioGra" & vbCrLf
		'StrSql = StrSql & ",DatFechaMod " & vbCrLf
		'StrSql = StrSql & ",StrUsuarioMod " & vbCrLf
		'StrSql = StrSql & ",IntHAceRet " & vbCrLf
		'StrSql = StrSql & ",DatHoraGrab " & vbCrLf
		StrSql = StrSql & ",IntCaja As Caja " & vbCrLf
		'StrSql = StrSql & ",IntTurno " & vbCrLf
		'StrSql = StrSql & ",IntTCantidad " & vbCrLf
		StrSql += ",StrClase As Clase " & vbCrLf
		StrSql += ",StrLocal As Local " & vbCrLf

		'StrSql = StrSql & ",IntOtrosCobros " & vbCrLf
		StrSql += ",StrTerceroAux As TerceroAux" & vbCrLf
		StrSql += ",StrReferencia1 As Referencia1" & vbCrLf
		StrSql += ",StrReferencia2 As Referencia2" & vbCrLf
		StrSql += ",StrReferencia3 As Referencia3" & vbCrLf
		StrSql += ",StrConceptoDocAdicional As ConceptoDocAdicional" & vbCrLf
		'StrSql = StrSql & ",IntExportado "

		StrSql += ",IntCostoAgregado As CostoAgregado" & vbCrLf
		'StrSql = StrSql & ",StrCopia " & vbCrLf
		StrSql += ",IntCartera As Cartera" & vbCrLf
		'StrSql = StrSql & ",IntMargen " & vbCrLf
		StrSql += ",StrSucursal As Sucursal" & vbCrLf
		StrSql += ",StrCCosto As CCosto" & vbCrLf
		StrSql += ",StrSubCCosto As SubCCosto" & vbCrLf
		'StrSql = StrSql & ",IntValor1 " & vbCrLf
		'StrSql = StrSql & ",IntValor2 " & vbCrLf
		'StrSql = StrSql & ",IntValor3 " & vbCrLf
		'StrSql = StrSql & ",IntValor4 " & vbCrLf
		StrSql += ",DatFecha1 As Fecha1" & vbCrLf
		StrSql += ",DatFecha2 As Fecha2" & vbCrLf
		StrSql += ",DatFecha3 As Fecha3" & vbCrLf
		StrSql += ",DatFecha4 As Fecha4" & vbCrLf
		StrSql += ",StrProductoP As ProductoP" & vbCrLf
		StrSql += ",IntCantidadP As CantidadP" & vbCrLf
		StrSql += ",IntBaseP As BaseP" & vbCrLf
		StrSql += ",IntCosto1 As Costo1" & vbCrLf
		StrSql += ",StrLoteP As LoteP" & vbCrLf
		StrSql += ",StrTipoEvento As TipoEvento" & vbCrLf
		StrSql += ",StrCampo1 As Campo1" & vbCrLf
		'StrSql = StrSql & ",StrObs2 " & vbCrLf
		StrSql += ",StrMoneda As Moneda" & vbCrLf
		StrSql += ",StrTransportador As Transportador" & vbCrLf
		'StrSql = StrSql & ",IntControl "
		StrSql += ",IntValorPar1 As ValorPar1" & vbCrLf
		StrSql += ",IntValorPar2 As ValorPar2" & vbCrLf
		StrSql += ",IntValorPar3 As ValorPar3" & vbCrLf
		StrSql += ",IntValorPar4 As ValorPar4" & vbCrLf
		StrSql += ",IntFletes As Fletes" & vbCrLf
		StrSql += ",IntIntereses As Intereses" & vbCrLf
		StrSql += ",IntPorIntereses As PorIntereses" & vbCrLf
		StrSql += ",IntPuntos As Puntos" & vbCrLf
		StrSql += ",DatVencimientoPuntos As VencimientoPuntos" & vbCrLf
		StrSql += ",StrParametroDoc As ParametroDoc" & vbCrLf
		StrSql += ",IntAnoCartera  As AnoCartera" & vbCrLf
		StrSql += ",IntPeriodoCartera  As PeriodoCartera" & vbCrLf
		StrSql += ",IntConceptoNotasDian  As ConceptoNotasDian" & vbCrLf
		StrSql += ",IntBienCubierto  As BienCubierto" & vbCrLf


		'StrSql = StrSql & ",IntDescuentoPie"
		'StrSql = StrSql & ",StrCampo1"
		StrSql += "FROM TblDocumentos" & vbCrLf
		StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
		StrSql += "And IntDocumento = " & Pdocumento & vbCrLf
		Forma.LectorDoc = New BindingSource
		Forma.CmdDoc = New Cl_EjecutarSQL(1)

		With Forma

			.TblTransaccion.TxtClave.DataBindings.Clear()
			.TxtDocumento.DataBindings.Clear()
			.TblTercero.TxtClave.DataBindings.Clear()
			.TblBodega.TxtClave.DataBindings.Clear()
			.TblBodegaD.TxtClave.DataBindings.Clear()

			.TblDependencia1.TxtClave.DataBindings.Clear()
			.TblProductoP.TxtClave.DataBindings.Clear()
			.TxtCantidadProd.DataBindings.Clear()
			.TblClase.TxtClave.DataBindings.Clear()
			.TblLoteP.TxtClave.DataBindings.Clear()
			.DatFecha.DataBindings.Clear()
			.DatVence.DataBindings.Clear()
			.TxtTransRef.DataBindings.Clear()
			.CboPedido.DataBindings.Clear()
			.DocRef1.DataBindings.Clear()

			.TxtTotal.DataBindings.Clear()
			.Observaciones.DataBindings.Clear()
			.TxtValorPar1.DataBindings.Clear()
			.TxtValorPar2.DataBindings.Clear()
			.TxtValorPar3.DataBindings.Clear()
			.TxtValorPar4.DataBindings.Clear()

			.TxtCostoAgregado.DataBindings.Clear()
			.LectorDoc.DataSource = Forma.CmdDoc.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
			.CmdDoc.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			.CmdDoc.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
			.CmdDoc.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual

			.CmdDoc.ds.Tables("TB1").Columns("Referencia1").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Referencia2").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Referencia3").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("ConceptoDocAdicional").DefaultValue = StrConceptoDocAdicionalDef
			.CmdDoc.ds.Tables("TB1").Columns("FormaDePagoDian").DefaultValue = StrFormaDePagoDef
			.CmdDoc.ds.Tables("TB1").Columns("Dependencia").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Cuotas").DefaultValue = 1
			.CmdDoc.ds.Tables("TB1").Columns("IntervaloCuotas").DefaultValue = MIntIntervaloCuotas
			.CmdDoc.ds.Tables("TB1").Columns("Caja").DefaultValue = Cl_VariablesGlobales.NroEstacion
			.CmdDoc.ds.Tables("TB1").Columns("Clase").DefaultValue = StrClaseDef
			.CmdDoc.ds.Tables("TB1").Columns("Local").DefaultValue = "0"
			.CmdDoc.ds.Tables("TB1").Columns("PorDescuento").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("TerceroAux").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Campo1").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("TranAux").DefaultValue = StrTransaccionDef
			.CmdDoc.ds.Tables("TB1").Columns("DocRef").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Pedido").DefaultValue = 0

			.CmdDoc.ds.Tables("TB1").Columns("Sucursal").DefaultValue = StrSucursalesDef
			.CmdDoc.ds.Tables("TB1").Columns("CCosto").DefaultValue = StrCCostoDef
			.CmdDoc.ds.Tables("TB1").Columns("Subccosto").DefaultValue = StrSubCCostoDef


			.CmdDoc.ds.Tables("TB1").Columns("ProductoP").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(Forma.TblProductoP.Tabla)
			.CmdDoc.ds.Tables("TB1").Columns("CantidadP").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("BaseP").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Costo1").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("LoteP").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(Forma.TblLoteP.Tabla)
			'.CmdDoc.ds.Tables("TB1").Columns("Moneda").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(Forma.TblMoneda.Tabla)
			.CmdDoc.ds.Tables("TB1").Columns("Moneda").DefaultValue = GStrMoneda
			.CmdDoc.ds.Tables("TB1").Columns("Cartera").DefaultValue = GintDefaultCartera
			.CmdDoc.ds.Tables("TB1").Columns("Valor").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Descuento").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("SubTotal").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Iva").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Total").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Neto").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Pago").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Cambio").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("TotalesManual").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("RetFte").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("RetIva").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("RetIca").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Tercero").DefaultValue = StrTerceroDef
			.CmdDoc.ds.Tables("TB1").Columns("Bodega").DefaultValue = StrBodegaDef1
			.CmdDoc.ds.Tables("TB1").Columns("BodegaT").DefaultValue = StrBodegaDDef
			.CmdDoc.ds.Tables("TB1").Columns("ParametroDoc").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("ConceptoNotasDian").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Puntos").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("VencimientoPuntos").DefaultValue = Cl_FuncionesBD.GetTransaccionCampoDate(Forma.TblTransaccion.TxtClave.Text, "DatVencePuntos")
			If Cl_VariablesGlobales.FechaActualDoc = 1 Then
				.CmdDoc.ds.Tables("TB1").Columns("Fecha").DefaultValue = Date.Now.Date
			Else
				.CmdDoc.ds.Tables("TB1").Columns("Fecha").DefaultValue = Forma.DatFecha.DateTime

			End If

			.CmdDoc.ds.Tables("TB1").Columns("Vence").DefaultValue = Date.Now.Date
			.CmdDoc.ds.Tables("TB1").Columns("ValorPar1").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("ValorPar2").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("ValorPar3").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("ValorPar4").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Intereses").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("PorIntereses").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("Puntos").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("CostoAgregado").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("PorDescuentoFin").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("ValDescuentoFin").DefaultValue = 0
			.CmdDoc.ds.Tables("TB1").Columns("FechaDescuentoFin").DefaultValue = Now.Date
			.CmdDoc.ds.Tables("TB1").Columns("Fecha1").DefaultValue = Now.Date
			.CmdDoc.ds.Tables("TB1").Columns("Fecha2").DefaultValue = Now.Date
			.CmdDoc.ds.Tables("TB1").Columns("Fecha3").DefaultValue = Now.Date
			.CmdDoc.ds.Tables("TB1").Columns("Fecha4").DefaultValue = Now.Date
			'.CmdDoc.ds.Tables("TB1").Columns("FechaGra").DefaultValue = Now.Date
			.CmdDoc.ds.Tables("TB1").Columns("UsuarioGra").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario
			.CmdDoc.ds.Tables("TB1").Columns("AnoCartera").DefaultValue = Cl_VariablesGlobales.AgnoActual
			.CmdDoc.ds.Tables("TB1").Columns("PeriodoCartera").DefaultValue = Cl_VariablesGlobales.PeriodoActual
			.CmdDoc.ds.Tables("TB1").Columns("BienCubierto").DefaultValue = 0


			'.LectorDoc.MoveFirst()


			'Enlace de datos

			.TblTransaccion.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Transaccion", True))
			.TxtDocumento.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Documento", True))
			.TblTercero.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Tercero", True))
			.TblBodega.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Bodega", True))
			.TblBodegaD.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "BodegaT", True, 0, "0"))

			.TblDependencia1.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Dependencia"))
			.TblProductoP.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ProductoP", True))
			.TxtCantidadProd.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "CantidadP", True))
			.TblLoteP.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "LoteP", True))
			.TblClase.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Clase", True))
			.DatFecha.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Fecha", True))
			.DatVence.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Vence", True))
			.TxtTransRef.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "TranAux", True))
			.DocRef1.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "DocRef", True))
			.CboPedido.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Pedido", True))
			.TxtTotal.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Total", True))
			.Observaciones.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Observaciones", True))
			.TxtValorPar1.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ValorPar1", True))
			.TxtValorPar2.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ValorPar2", True))
			.TxtValorPar3.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ValorPar3", True))
			.TxtValorPar4.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ValorPar4", True))
			.TxtCostoAgregado.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "CostoAgregado", True))

		End With

		'If Foco Then
		If Cl_FuncionesBD.ValidaDocumento(Ptransaccion, Pdocumento) = False Then
			LeerEncabezado = Nuevo(Foco)
			BolExiste = False
		Else
			LeerEncabezado = True
			BolExiste = True
		End If


		Dim ds As DataTable = Forma.LectorDoc.DataSource
		''activa los permisos de los botones trasladar


		'se valida si activa el boton de Imprimir
		Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102115")
		If CBool(Forma.Permisos.Consultar.Tag) = True Then
			If Forma.TransaccionG.IntImpresionLote Then
				Forma.CmdImprimirLote.Visible = True
			Else
				Forma.CmdImprimirLote.Visible = False
			End If
		Else
			Forma.CmdImprimirLote.Visible = False
		End If

		If ds.Rows.Count >= 1 Then
			If ds.Rows.Count >= 1 Then
				'validaciòn del parametro
				If Forma.TransaccionG.IntValidaEstado Then
					Select Case Cl_VariablesGlobales.IdAplicativo
						Case 1
							Cl_Versiones.ActivarOpcionesxTransaccion(Forma.ControlesActivar, Forma.TblTransaccion.TxtClave.Text, CInt(ds.Rows(0)("Estado")))
					End Select
				End If


			Else
				Forma.LblAnulado.Visible = False
			End If
		Else
			Forma.LblAnulado.Visible = False
		End If

		Forma.TblLoteP.CampoClave1 = Forma.TblProductoP.TxtClave.Text



	End Function



	''' <summary>
	''' Habilita todos los objetos que se encuentran el formulario de documentos.
	''' </summary>
	''' <param name="Paccion">1=Habilitar, 2= SoloLectura</param>
	''' <param name="PHabilita"></param>
	''' <remarks></remarks>
	Public Sub HabilitarCamposDocumento(ByVal Paccion As Byte, ByVal PHabilita As Boolean, ByVal PTodos As Boolean)
		Try
			HabilitarEncabezado(Paccion, PHabilita)

			HabilitarBotones(Paccion, PHabilita, PTodos)
			Cl_FuncionesGenerales.HabilitarDetalle(Paccion, Forma.CmdGrabar.Enabled, Forma)
			HabilitarTotales(Paccion, Forma.CmdGrabar.Enabled)
		Catch ex As Exception
			Throw ex
		End Try


	End Sub

	Public Sub HabilitarEncabezado(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		Dim pcontrol As System.Windows.Forms.Control
		Dim j As Integer
		Try
			For j = 0 To Forma.TabEncabezado1.TabPages.Count - 1
				For Each pcontrol In Forma.TabEncabezado1.TabPages(j).Controls
					Cl_FuncionesForms.HabilitaControl(pcontrol, Paccion, PHabilita)
				Next
			Next
		Catch ex As Exception
			Throw ex
		End Try
	End Sub



	Public Sub HabilitarTotales(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		Dim PControl As Object
		Try

			For Each PControl In Forma.PanelTotales1.Controls
				Cl_FuncionesForms.HabilitaControl(PControl, 1, PHabilita)
			Next

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub HabilitarBotones(ByVal Paccion As Byte, ByVal PHabilita As Boolean, ByVal PTodos As Boolean)
		'Cl_Versiones.ActivarOpcionesxForm(forma.ControlesActivar, "1021")
		Dim PControl As Object
		Try
			For Each PControl In Forma.PanelBotones.Controls
				If PControl.tag = True Then
					'MessageBox.Show(PControl.text)
					Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
				Else
					'MessageBox.Show(PControl.text)
				End If
			Next

			If Paccion = 2 Then

				If Cl_VariablesGlobales.Reimprimir And PTodos = False Then
					If Forma.CmdImprimir.Tag = True Then
						Forma.CmdImprimir.Enabled = True
						'forma.CmdImprimirLote1.Enabled = True
						Forma.CmdImprimirLote.EvaluarEdicion()
					End If
				End If


			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Function MayorTabindex(ByVal Tab As HgiTab, ByVal Pagina As Byte) As Integer
		Dim pcontrol As System.Windows.Forms.Control
		Try
			For Each pcontrol In Forma.TabEncabezado1.TabPages(Pagina).Controls
				If pcontrol.Enabled = True Then
					'Valida si el control es diferente a  Descuento Financiero.
					If pcontrol.TabIndex <> 772 Then
						If pcontrol.TabIndex > MayorTabindex Then
							MayorTabindex = pcontrol.TabIndex
						End If
					End If

				End If
			Next
		Catch ex As Exception
			Throw ex
		End Try
	End Function

	Public Function Campo1Tabindex(ByVal Tab As HgiTab, ByVal Pagina As Byte) As Object
		Dim Menor As Integer = 1000
		Try
			Campo1Tabindex = Nothing
			Dim pcontrol As System.Windows.Forms.Control
			For Each pcontrol In Forma.TabEncabezado1.TabPages(Pagina).Controls
				If pcontrol.Enabled = True And pcontrol.TabIndex > 0 <> 0 Then
					If TypeOf (pcontrol) Is HgiLabel Then
					Else

						If pcontrol.TabIndex < Menor Then
							Menor = pcontrol.TabIndex
							Campo1Tabindex = pcontrol
						End If
					End If
				End If
			Next
		Catch ex As Exception
			Throw ex
		End Try
	End Function
	''' <summary>
	''' Valida la configuración de la transacción 
	''' </summary>
	''' <param name="documento">si el valor es verdadero carga el consecutivo en el documento </param>
	''' <remarks></remarks>
	Public Sub ValidaTransaccion(ByVal documento As Boolean)
		Try
			Forma.DocumentoG = New ConexionDatosHGInet.TblDocumentos
			Forma.TransaccionG = New ConexionDatosHGInet.TblTransacciones
			StrTransaccion = Forma.TblTransaccion.TxtClave.Text

			'obtiene la información de la transacción
			Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", StrTransaccion)
			If Transaccion.Rows.Count = 0 Then
				Forma.TblTransaccion.Focus()
				Cl_FuncionesForms.MensajeCritico("Transacción inválida.")
				Exit Sub
			End If
			'convierte el DataTable al objeto
			Forma.TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			Forma.LbLTituloTransaccion.Text = Forma.TblTransaccion.CboDatos.Text
			'Validar si es una causacion o un pago 
			If Forma.TransaccionG.IntCausacion <> 1 Then
				Cl_FuncionesForms.MensajeCritico("Transacción inválida.")
				Forma.TblTransaccion.Focus()
				Exit Sub
			Else

				'se valida si la transaccion es de produccion 
				If Forma.TransaccionG.IntProductoProduccion = 0 Then
					Cl_FuncionesForms.MensajeCritico("La transacción no está configurada como producción.")
					Forma.TblTransaccion.Focus()
					Exit Sub
				End If

			End If

			'se valida si la transaccion es de punto de venta
			If Forma.TransaccionG.IntPuntoVenta = 1 Then
				'se valida si el aplicativo es pos 
				If Cl_VariablesGlobales.IdAplicativo = 4 Then
					Cl_FuncionesForms.MensajeCritico("La transacción está configurada como punto de venta; no se permite el ingreso por documentos.")
					Forma.TblTransaccion.Focus()
					Exit Sub
				End If

			End If

			Forma.TxtDocumento.Properties.ReadOnly = False
			Forma.TblTercero.Enabled = True
			Forma.DatFecha.Enabled = True
			Forma.Observaciones.Enabled = True


			MbytParametro1 = Forma.TransaccionG.IntParametro1
			MbytIncrementaSerie = Forma.TransaccionG.IntIncrementaSerie
			IntValorUnitarioTr = Forma.TransaccionG.IntPrecioUnitario
			'MintCosteoTransaccion = Forma.TransaccionG.intTipoCosteo
			MintTipoTransaccion = Forma.TransaccionG.IntTipoTransaccion
			GIntActualizaConsecutivo = Forma.TransaccionG.IntActualizaConsecutivo
			MBytReversaCartera = Forma.TransaccionG.IntRevCartera
			MBytPedido = Forma.TransaccionG.IntPedido
			MBytPlazoDoc1 = Forma.TransaccionG.IntPlazoDoc
			'se controla que algunas variables no esten en blanco
			Try
				StrBodegaDef1 = Forma.TransaccionG.StrBodegaDef
			Catch ex As Exception
				StrBodegaDef1 = ""
			End Try
			Try
				StrBodegaDDef = Forma.TransaccionG.StrBodegaDDef
			Catch ex As Exception
				StrBodegaDDef = ""
			End Try
			Try
				StrTerceroDef = Forma.TransaccionG.StrTerceroDef
			Catch ex As Exception
				StrTerceroDef = ""
			End Try
			Try
				StrClaseDef = Forma.TransaccionG.StrClaseDef
			Catch ex As Exception
				StrClaseDef = ""
			End Try
			Try
				StrSucursalesDef = Forma.TransaccionG.StrSucursalesDef
			Catch ex As Exception
				StrSucursalesDef = ""
			End Try
			Try
				StrCCostoDef = Forma.TransaccionG.StrCCostoDef
			Catch ex As Exception
				StrCCostoDef = ""
			End Try
			Try
				StrSubCCostoDef = Forma.TransaccionG.StrSubCCostoDef
			Catch ex As Exception
				StrSubCCostoDef = ""
			End Try

			Try
				StrTransaccionDef = Forma.TransaccionG.StrTransaccionDef
			Catch ex As Exception
				StrTransaccionDef = "0"
			End Try

			Try
				StrConceptoDocAdicionalDef = Forma.TransaccionG.StrConceptoDocAdicionalDef
			Catch ex As Exception
				StrConceptoDocAdicionalDef = "0"
			End Try

			Try
				StrFormaDePagoDef = Forma.TransaccionG.StrFormaDePagoDef
			Catch ex As Exception
				StrFormaDePagoDef = "1"
			End Try
			MbytBodega = Forma.TransaccionG.IntBodega
			MbytBodegaD = Forma.TransaccionG.IntBodegaDestino
			MbytVendedor = Forma.TransaccionG.IntVendedor
			MbytVendedorUsr1 = Forma.TransaccionG.IntVendedorUsuario
			GBytDescuento = Forma.TransaccionG.IntDescuento
			If GBytDescuento = 2 Then
				GBytDescuento = 0
			End If
			MbytDescuentoFin = Forma.TransaccionG.IntDescuentoFin
			MbytDependencia = Forma.TransaccionG.IntVinculado
			GBolIvaIncluido1 = Forma.TransaccionG.IntIvaIncluido
			GbytImpuesto1 = Forma.TransaccionG.IntManImpuesto1
			GbytDecimalesTr = Forma.TransaccionG.IntDecimalesDet
			MintControlExistencias = Forma.TransaccionG.IntControlExistencias
			MintValidaCosto = Forma.TransaccionG.IntValidaCosto
			MintValidaCantidad = Forma.TransaccionG.IntValidaCantidad
			GintActualizaIvaIncluido = Forma.TransaccionG.IntActualizaIvaIncluido
			MBytPuntodeVenta = Forma.TransaccionG.IntPuntoVenta
			MBytPagoF3 = Forma.TransaccionG.IntPagoF3
			MBytCapturaEncabezado = Forma.TransaccionG.IntCapturaEncabezado
			MBytCapturaFormaPago = Forma.TransaccionG.IntFormaPagoCap
			MbytManejaSerie = Forma.TransaccionG.IntManSerie
			MbytManejaSerie1 = Forma.TransaccionG.IntManSerie1
			MbytManejaSerie2 = Forma.TransaccionG.IntManSerie2
			MbytManejaSerie3 = Forma.TransaccionG.IntManSerie3
			MbytManejaDocRefD1 = Forma.TransaccionG.IntManDocRefD
			MBytManejaEvento = Forma.TransaccionG.IntManEvento
			MBytManejaFactor = Forma.TransaccionG.IntManFactor
			Try
				StrFactorTexto = Forma.TransaccionG.StrFactorTexto
			Catch ex As Exception
				StrFactorTexto = ""
			End Try
			NoCantidadFactor = Forma.TransaccionG.IntNoCantidadFactor
			MIntFactorFactor1 = Forma.TransaccionG.IntFactorFactor
			MbytManejaCuotas = Forma.TransaccionG.IntManCuotas
			MbytManejaInteresesEnCuotas = Forma.TransaccionG.IntManInteres
			MIntIntervaloCuotas = Forma.TransaccionG.IntIntervaloCuotas
			MBytControlRangos = Forma.TransaccionG.IntControlRangos
			MbytValidaDocRef = Forma.TransaccionG.IntValidaDocRef
			MBytMenudeo = Forma.TransaccionG.IntManMenudeo
			MbytPermiteAjuste = Forma.TransaccionG.IntPermiteAjuste
			MbytPermitePago = Forma.TransaccionG.IntPermitePago
			MBytTerceroRfcia = Forma.TransaccionG.IntTerceroRfcia
			MBytGeneraDocumentoAuxiliar = Forma.TransaccionG.IntGenDocumento
			MBytManejaEnsamble = Forma.TransaccionG.IntManEnsamble
			MBytProductoP = Forma.TransaccionG.IntProductoProduccion
			GintAsumeCantidadUno = Forma.TransaccionG.IntCantidadUno
			GintMuestraCosto = Forma.TransaccionG.IntMuestraCosto
			DBytCapturaDescuento = Forma.TransaccionG.IntCapturaDescuento
			DBytCapturaPorDescuento = Forma.TransaccionG.IntCapPorDescuento
			GintTotalesManual = Forma.TransaccionG.IntTotalesManual
			'XGintCarteraXTipo = Forma.TransaccionG.intCarteraXTipo
			GintMuestraFecha1 = Forma.TransaccionG.IntFecha1
			GintMuestraFecha2 = Forma.TransaccionG.IntFecha2
			'GintCapturaTemporal = Forma.TransaccionG.intCapTempo")
			GintCapturaCosto1 = Forma.TransaccionG.IntCapturaCosto
			GbytManReferencia = Forma.TransaccionG.IntManReferencia
			GbytManReferencia1 = Forma.TransaccionG.IntManReferencia1
			GbytManReferencia2 = Forma.TransaccionG.IntManReferencia2
			GbytManReferencia3 = Forma.TransaccionG.IntManReferencia3
			'GintBodegaXTercero = Forma.TransaccionG.intBodegaXTercero
			'GintBodegaTXTercero = Forma.TransaccionG.intBodegatXTercero
			GintIncluyeProductoEnsamble = Forma.TransaccionG.IntIncluyeProductoEnsamble
			GintFleteNoBases = Forma.TransaccionG.IntFleteNoBases
			GintPuntos1 = Forma.TransaccionG.IntManejaPuntos

			GintMuestraTexto = Forma.TransaccionG.IntMuestraTexto1
			GintImpuesto1 = Forma.TransaccionG.IntManImpuesto1
			'GBytPorIntereses = Forma.TransaccionG.IntCapPorIntereses
			GintBodegaAux = Forma.TransaccionG.IntBodegaAux
			'GintDescuentoCompuesto = Forma.TransaccionG.IntDescuentoLinea
			GintCapturaTotal = Forma.TransaccionG.IntCapturaTotal
			GintAjuste = Forma.TransaccionG.IntAjuste
			GintMuestraCantidad = Forma.TransaccionG.IntMuestraCantidad
			GintCapturaCartera1 = Forma.TransaccionG.IntCapCartera
			GintDefaultCartera = Forma.TransaccionG.IntDefaultCartera
			GintCapturaCarteraOtroPer = Forma.TransaccionG.IntCarteraOtroPeriodo
			GintDocumentoAuxTerceroAux = Forma.TransaccionG.IntDocumentoAuxTerceroAux
			GintValidaPrecio = Forma.TransaccionG.IntValidaPrecio1
			GintValidaPrecioMaximo = Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo") 'forma.TransaccionG.IntValidaPrecioMaximo
			GBytManejaFechas = Forma.TransaccionG.IntFechas
			GBytCantidadHoras = Forma.TransaccionG.IntCantidadHoras
			GBytBloqueaPrecioMenorCosto = Forma.TransaccionG.IntBloqueaPrecioMenorCosto
			GBytListaPreciosMinimo = Forma.TransaccionG.IntListaPreciosMinimo
			GBytListaPreciosMaximo = Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TransaccionG.IntIdTransaccion, "IntListaPreciosMaximo") 'forma.TransaccionG.IntListaPreciosMaximo
			GBytTipoEvento = Forma.TransaccionG.IntTipoEvento
			GBytMoneda = Forma.TransaccionG.IntMoneda
			GBytManMoneda = Forma.TransaccionG.IntManMoneda
			EstadoTr = Forma.TransaccionG.IntEstado
			Try
				GStrMoneda = Forma.TransaccionG.StrMonedaDocAux
			Catch ex As Exception

			End Try

			GbytSucursalDeta = Forma.TransaccionG.IntSucursalDet
			GbytCCostoDet = Forma.TransaccionG.IntCCostoDet
			GbytSubCCostoDet = Forma.TransaccionG.IntSubCCostoDet
			GbytVendedorDet = Forma.TransaccionG.IntVendedorDet
			GbytTerceroDet = Forma.TransaccionG.IntTerceroDet
			BytDependenciaDet = Forma.TransaccionG.IntVinculadoDet
			BytMuestraExistencias = Forma.TransaccionG.IntMuestraExistencias
			GbytValidaDescuento = Forma.TransaccionG.IntValidaPorDescuento
			GbytAlfaRef1 = Forma.TransaccionG.IntAlfaRef1
			GbytAlfaRef2 = Forma.TransaccionG.IntAlfaRef2
			Gbytalfaref3 = Forma.TransaccionG.IntAlfaRef3


			GSAutoRetencion = Cl_FuncionesBD.GetEmpresaCampoString("StrDesAutoRetencion")
			GBytValParametro1A = Forma.TransaccionG.IntValParametro1
			GStrValParametro1 = Forma.TransaccionG.StrValParametro1
			GIntPorValParametro1A = Forma.TransaccionG.IntPorValParametro1
			GBytValParametro2 = Forma.TransaccionG.IntValParametro2
			Try
				GStrValParametro2 = Forma.TransaccionG.StrValParametro2
			Catch ex As Exception
				GStrValParametro2 = ""
			End Try
			GIntPorValParametro2 = Forma.TransaccionG.IntPorValParametro2
			GBytValParametro3 = Forma.TransaccionG.IntValParametro3
			Try
				GStrValParametro3 = Forma.TransaccionG.StrValParametro3
			Catch ex As Exception
				GStrValParametro3 = ""
			End Try

			GIntPorValParametro3 = Forma.TransaccionG.IntPorValParametro3
			GBytValParametro4 = Forma.TransaccionG.IntValParametro4
			Try
				GStrValParametro4 = Forma.TransaccionG.StrValParametro4
			Catch ex As Exception
				GStrValParametro4 = ""
			End Try

			GIntPorValParametro4 = Forma.TransaccionG.IntPorValParametro4

			GBytFletes = Forma.TransaccionG.IntFletes
			GBytFleteXCiudad = Forma.TransaccionG.IntFleteXCiudad

			GBytCostoAgregado = Forma.TransaccionG.IntCostoAgregado
			GBytControlFechaLote = Forma.TransaccionG.IntControlFechaLote
			GBytMensajeMaximo = Forma.TransaccionG.IntMensajeMAx
			GBytMensajeMinimo = Forma.TransaccionG.IntMensajeMin
			GBytBloqueoFecha = Forma.TransaccionG.IntBloqueoFecha
			GbytBodegaDet = Forma.TransaccionG.IntBodegaDet
			'GbytControlCambios = Forma.TransaccionG.intControlCambios
			GbytDescripcion1 = Forma.TransaccionG.IntCargaDescripcion1
			MbytManejaDocRef = Forma.TransaccionG.IntDctoRef
			'GBytDescuentoPie = Forma.TransaccionG.intDescuentoPie
			GBytImpresionLote = Forma.TransaccionG.IntImpresionLote
			GbytManejaInteres = Forma.TransaccionG.IntManInteres
			GBytOrigenTasa = Forma.TransaccionG.IntCapPorIntereses

			GbytTallaDet = Forma.TransaccionG.IntTalla
			GbytColorDet = Forma.TransaccionG.IntColor
			GbytLoteDet = Forma.TransaccionG.IntLote
			GbytControlPeriodo = Forma.TransaccionG.IntControlPeriodo
			'se valida si la transaccion maneja cartera o tiene el parametro costo por etapas
			If MBytReversaCartera Or Forma.TransaccionG.IntCostoXEtapas = 1 Then
				Forma.TxtTransRef.Enabled = True
				Forma.DocRef1.TipoDato = HgiText.TipoDatos.NumSf
			Else
				Forma.TxtTransRef.Enabled = False
				Forma.DocRef1.TipoDato = HgiText.TipoDatos.Texto
			End If


			Forma.TblDependencia1.Enabled = MbytDependencia
			AsignaFactor = Forma.TransaccionG.IntAsignaFactor
			GBytValidaFactor = Forma.TransaccionG.IntValidaCantidadFactor

			If Cl_VariablesGlobales.IdEdicion <= 2 Then
				GintPuntos1 = 0
			End If


			'si es true es por que se presiona Enter en el código de la transacción
			If documento Then
				CargaConsecutivo()
			End If

			Forma.LblDocRef.Enabled = MbytManejaDocRef
			Forma.DocRef1.Enabled = MbytManejaDocRef
			Forma.LblPedido.Enabled = MBytPedido
			Forma.CboPedido.Enabled = MBytPedido
			Forma.TblBodega.Enabled = MbytBodega
			Forma.TblBodegaD.Enabled = MbytBodegaD


			Call VisiblePuntoDeVenta(MBytPuntodeVenta, MBytCapturaFormaPago)


			If MintTipoTransaccion = 4 Then
				Forma.TblBodega.titulo = "De Bodega"
				Forma.TblBodegaD.titulo = "A Bodega"
			End If
			If GintBodegaAux = 1 Then
				Forma.TblBodegaD.titulo = "Bodega Aux"

			End If



			'  forma.ChkInteres.Enabled = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intPermiteInteres")
			Forma.TblProductoP.Enabled = MBytProductoP
			Forma.CmdProductoP.Enabled = MBytProductoP
			Forma.CmdProductoP.Visible = MBytProductoP


			Forma.LblCantidadProd.Enabled = MBytProductoP
			Forma.TxtCantidadProd.Enabled = MBytProductoP


			If MBytProductoP Then
				Forma.TblLoteP.Enabled = Cl_VariablesGlobales.SaldoXLote
			Else
				Forma.TblLoteP.Enabled = MBytProductoP
			End If

			Forma.TblLoteP.titulo = Cl_VariablesGlobales.DesLote



			Forma.TblClase.Enabled = Forma.TransaccionG.IntManClase
			GIntMuestraDocumento = Cl_FuncionesBD.GetEmpresaCampoByte("IntMuestraDocumento")

			Dim Bolverdad As Boolean
			Bolverdad = False



			If GBytManejaFechas = 1 Then

				Bolverdad = True
			End If


			'asigna el nombre a los campos de valor
			Forma.TxtValorPar1.Enabled = Forma.TransaccionG.IntEditableValor1
			Forma.TxtValorPar1.Visible = GBytValParametro1A
			Forma.LblValorPar1.Visible = GBytValParametro1A
			Forma.LblValorPar1.Text = GStrValParametro1

			Forma.TxtValorPar2.Enabled = Forma.TransaccionG.IntEditableValor2
			Forma.TxtValorPar2.Visible = GBytValParametro2
			Forma.LblValorPar2.Visible = GBytValParametro2
			Forma.LblValorPar2.Text = GStrValParametro2

			Forma.TxtValorPar3.Enabled = Forma.TransaccionG.IntEditableValor3
			Forma.TxtValorPar3.Visible = GBytValParametro3
			Forma.LblValorPar3.Visible = GBytValParametro3
			Forma.LblValorPar3.Text = GStrValParametro3

			Forma.TxtValorPar4.Enabled = Forma.TransaccionG.IntEditableValor4
			Forma.TxtValorPar4.Visible = GBytValParametro4
			Forma.LblValorPar4.Visible = GBytValParametro4
			Forma.LblValorPar4.Text = GStrValParametro4

			Forma.TxtCostoAgregado.Visible = GBytCostoAgregado
			Forma.LblCostoAgregado.Visible = GBytCostoAgregado
			Forma.TxtCostoAgregado.Enabled = True


			'Establecer formato de impresion
			If documento Then
				RedimensionarFormatosTransaccion()

				IntFormato = Forma.TransaccionG.IntFormatoFactura
				Contador = 0
				EstablecerFormato(0, IntFormato)

				EstablecerFormatosTransaccion(1)
			End If

			Cl_VariablesGlobales.CondicionTipoTercero = Forma.TransaccionG.StrTipoTerceroRef



			'Se valida si la transaccion es tipo documento electronico, para realizar los proceso de factura E
			If documento = True Then
				If Forma.TransaccionG.IntTipoDocumentoElectronico <> 0 And Forma.TransaccionG.IntTipoDocumentoElectronico <> 6 Then
					If Forma.TransaccionG.IntEstadoFacturaE <> 0 Then
						Forma.TransaccionFacturaE = True

					End If
				ElseIf Forma.TransaccionFacturaE = True Then
					Forma.TransaccionFacturaE = False

				End If
			End If

			'EstablecerFormatoImpresion(0)
			'EstablecerFormatoImpresion(1)
			'FormatoCargado = True


		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub RedimensionarFormatosTransaccion()
		Try
			NumF = Cl_FuncionesBD.GetFormatosTransaccion(Forma.TblTransaccion.TxtClave.Text)

			ReDim Reporte(NumF)
			ReDim SubReporteDetalleDoc(NumF)
			ReDim SubReporteAnexo(NumF)
			ReDim ImprimeAnexo(NumF)
			ReDim AnexoSoloTr(NumF)
			ReDim Cl_VariablesGlobales.TipoAnexo(NumF)
			ReDim ActualizaVal(NumF)
			ReDim Agrupa(NumF)
			ReDim AgrupaDetalle(NumF)
			ReDim Destino(NumF)
			ReDim SeparaDoc(NumF)
			ReDim SolicitarImp(NumF)
			ReDim IntTipoFormato(NumF)
			ReDim GrupoDetalle(NumF)
			ReDim trd(NumF)
			ReDim FormatoCargado(NumF)
			ReDim NroRegDocumentos(NumF)
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="POpcion">1: Cargar, 2: Imprimir</param>
	''' <remarks></remarks>
	Public Sub EstablecerFormatosTransaccion(ByVal POpcion As Byte)
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Strsql As String
		Dim Linea As String
		Try
			Strsql = Cl_FuncionesBD.GetTblFormatosTransaccion(Forma.TblTransaccion.TxtClave.Text)
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			Dim J As Integer
			J = 0



			For J = 0 To Lector.Rows.Count - 1


				IntFormato = Lector.Rows(J)("Formato")
				Linea = Lector.Rows(J)("Linea")
				Select Case POpcion
					Case 1
						Contador = 0
						EstablecerFormato(J + 1, IntFormato)
					Case 2
						Dim PtblLinea As New HgiComboTabla
						Dim StrCond As String
						Dim Registros As Integer
						PtblLinea.TxtClave.Text = Linea

						StrCond = Cl_FuncionesBD.GetCondCombo(PtblLinea, "TblProductos.StrLinea") & vbCrLf
						Registros = Cl_FuncionesBD.GetDetalledocumentosRegistros(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, StrCond)
						If Registros > 0 Then
							Do While FormatoCargado(J + 1) = False

							Loop
							ImprimirDoc(J + 1, StrCond, 1, 0)
						End If


				End Select

			Next J

		Catch ex As Exception
			'Se valida si ya se hizo el proceso
			If Contador = 0 Then
				'se asigna 1 para indicar que ya se hizo el porceso
				Contador = 1
				If ex.Message = "Índice fuera de los límites de la matriz." Then
					'se envia para agregar la cantidad de formatos que tiene la transaccion
					RedimensionarFormatosTransaccion()
					'se trata de repetir el proceso.
					EstablecerFormatosTransaccion(POpcion)
				End If
			End If
		End Try


	End Sub

	Private Sub VisiblePuntoDeVenta(ByVal BytVisible As Byte, ByVal BytFormaPago As Byte)
		Dim BolVisible As Boolean
		Try
			If BytVisible = 1 Then
				BolVisible = False
			Else
				BolVisible = True
			End If
			Forma.DatVence.Enabled = BolVisible
			Forma.LblVence.Enabled = BolVisible
			Forma.CmdImprimirLote.Visible = GBytImpresionLote


		Catch ex As Exception
			Throw ex
		End Try
	End Sub



	''' <summary>
	''' Establecer formato de impreción
	''' </summary>
	''' <remarks></remarks>
	Public Function EstablecerFormatoImpresion(ByVal NumRep As Byte, ByVal PIntFormato As Integer, ByVal FormatoDestinoRuta As Boolean) As Boolean






		Dim Pformato1 As Byte()
		Dim Pformato2 As Byte()
		Dim Pformato3 As Byte()
		Try


			Reporte(NumRep) = New InformeDocumentosHgi
			SubReporteDetalleDoc(NumRep) = New SubInformeDetalleDoc
			SubReporteAnexo(NumRep) = New SubInformeCartera


			Try


				If FormatoDestinoRuta Then
					'Destino
					Destino(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntDestino")

				End If

				'Nro de registros
				Try
					NroRegDocumentos(0) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntNroRegistros")
				Catch ex As Exception
					NroRegDocumentos(0) = 0
				End Try


				'Separa Doc
				SeparaDoc(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitSeparaDoc")

				Cl_VariablesGlobales.TipoAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntTipoCartera")

				ImprimeAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitImprimeCartera")
				AnexoSoloTr(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "IntAnexoSoloTr")
				ActualizaVal(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntActualizaValores")
				Agrupa(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntAgrupa")
				AgrupaDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "IntAgrupaDetalle")

				'Informe Ppal
				Pformato1 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato")
				'Subreporte Detalle
				Pformato2 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato2")


				'Tipode formato
				IntTipoFormato(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntTipo")

				'Si se arma el datalle en el grupo
				GrupoDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitDetalleGrupo")


				'Crar memory strem a partir de array de bytes
				Dim Pstrem1 As New MemoryStream(Pformato1)
				Dim Pstrem2 As New MemoryStream(Pformato2)
				Reporte(NumRep).LoadLayout(Pstrem1)
				SubReporteDetalleDoc(NumRep).LoadLayout(Pstrem2)

				If ImprimeAnexo(NumRep) Then
					'Subreporte Cartera
					Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato1")
					Dim Pstrem3 As New MemoryStream(Pformato3)
					SubReporteAnexo(NumRep).LoadLayout(Pstrem3)
				End If

				Try
					FormatoCargado(NumRep) = True
					trd(NumRep).Abort()
				Catch ex As Exception

				End Try


			Catch ex As ArgumentNullException
				FormatoCargado(NumRep) = True
			Catch ex As ThreadAbortException
				FormatoCargado(NumRep) = True
				'MsgBox("termine de cargar el formato")
			Catch ex As Exception
				'trd.Abort()
				'Cl_Funciones.PararBarraProgreso()
				Throw ex
			End Try
		Catch ex As Exception
			'Se valida si ya se hizo el proceso
			If Contador = 0 Then
				'se asigna 1 para indicar que ya se hizo el porceso
				Contador = 1
				If ex.Message = "Índice fuera de los límites de la matriz." Then
					'se envia para agregar la cantidad de formatos que tiene la transaccion
					RedimensionarFormatosTransaccion()
					'se trata de repetir el proceso.
					EstablecerFormatoImpresion(NumRep, PIntFormato, FormatoDestinoRuta)
				End If
			End If

			Throw ex
		End Try
	End Function


	Public Sub ImprimirDoc(ByVal NumRep As Byte, ByVal PCondicionDet As String, Optional ByVal PCopias As Double = 1, Optional ByVal PImpresion As Double = 1, Optional Grabar As Double = True)

		'Verificar que el formato este cargado si no esperar a que se carge
		Dim FormatoTmp As Integer
		Dim i As Integer = 0
		Dim NroCopias As Integer = 0


		Try

			If NumRep = 0 Then


				FormatoTmp = IntFormato
				IntFormato = Cl_FuncionesBD.GetTransaccionCampoLong(Forma.TblTransaccion.TxtClave.Text, "IntFormatoFactura")
				If FormatoTmp <> IntFormato Then
					EstablecerFormatoImpresion(0, IntFormato, True)
				End If
			End If
			'Obtiene el número de veces que se va a imprimir el informe.
			If PCopias = 1 Then
				NroCopias = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntNrCopias")
			Else
				NroCopias = PCopias
			End If



			'se valida si al imprimir se debe grabar el documento, cuando viene de F3 se envia en falso ya que con F3 grabo el documento
			If Grabar Then
				'Valida que el boton grabar esta activo.
				If Forma.CmdGrabar.Enabled Then
					If Cl_VariablesGlobales.GrabarAlImprimir And PImpresion = 1 Then
						Try
							LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
							'ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, "0", DocumentoG, TransaccionG, Forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, Forma))
							ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, "0", Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE), True)
						Catch ex As Exception
							Cl_FuncionesForms.MensajeCritico(ex.Message)
						End Try

					End If
				End If
			End If

			If GIntActualizaConsecutivo = 1 And PImpresion = 1 Then

				ActualizaconsecutivoDocumento()
			End If


			'Valida si la interfaz contable tiene documentos descuadreados para que no imprima el documento
			If InterfazContable = False Then
				Exit Sub
			End If
			'realiza los procesos antes de Imprimir
			Ctrl_FacturaE.ProcesosImprimirDoc(NumRep, PCondicionDet, IntFormato, Forma.DocumentoG, Forma.TransaccionG, ActualizaVal(NumRep), True, Reporte(NumF), SubReporteDetalleDoc(NumF), SubReporteAnexo(NumF))

			Do While FormatoCargado(NumRep) = False
			Loop


			Dim Documento As Long
			Documento = CLng(Forma.TxtDocumento.Text)



			If GrupoDetalle(NumRep) Then
				DetalleGrupo()
			End If

			'Proceso para la impresión de Stikers
			Dim Rows As New ArrayList()
			' adicina los registros seleccionados a la lista.
			For i = 0 To Forma.DgrDetalle.GridView1.SelectedRowsCount() - 1
				If (Forma.DgrDetalle.GridView1.GetSelectedRows()(i) >= 0) Then
					Rows.Add(Forma.DgrDetalle.GridView1.GetDataRow(Forma.DgrDetalle.GridView1.GetSelectedRows()(i)))
				End If
			Next

			'se valida el tipo de documento electronico
			Select Case Forma.TransaccionG.IntTipoDocumentoElectronico
				'se valida si la transaccion es una compra electronica para imprimir el formato descargado y almacenado en gestion documental
				Case 6
					Dim Archivo As String = Cl_FuncionesBD.GetGestionDocumentosCampoString(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, "StrArchivo")
					'Se valida si trajo ruta de archivo
					If IsNothing(Archivo) Then
						Cl_FuncionesForms.MensajeInforma("No se encuentra Pdf almacenado para este documento")
					Else
						Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 1)
					End If
					'se valida si es documento soporte 
				Case 7, 8
					Dim Archivo As String = Cl_FuncionesBD.GetFacturaECampoString(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, "StrRutaPdf")
					'Se valida si trajo ruta de archivo
					If IsNothing(Archivo) Then
						Cl_FuncionesForms.MensajeInforma("Documento sin enviar a la Plataforma de Factura Electrónica")
					Else
						Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
					End If
					'si es cualqueir otro tipo de documento
				Case Else
					If NroCopias = 0 Then
						Cl_FuncionesBD.SetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones") + 1)

					Else

						For i = 0 To NroCopias - 1
							Try
								If IntTipoFormato(NumRep) = 20 Then
									Forma.Informe.ImprimeDocumentoSubReporte1(Cl_FuncionesDoc.GetSqlDoc(Forma.DocumentoG, Forma.TransaccionG, IntFormato, True), Cl_FuncionesFormatos.GetSqlDetDocEnsamble(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, PCondicionDet, Agrupa(NumRep), IntFormato), Cl_FuncionesDoc.GetSqlAnexoDoc(NumRep, IntFormato, Forma.DocumentoG, Forma.TransaccionG, Forma), Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), ImprimeAnexo(NumRep), Destino(NumRep), Forma.TxtDocumento.Text, IntFormato, Rows, Forma.TblTransaccion.TxtClave.Text,)
								Else

									Forma.Informe.ImprimeDocumentoSubReporte1(Cl_FuncionesDoc.GetSqlDoc(Forma.DocumentoG, Forma.TransaccionG, IntFormato, True), Cl_FuncionesDoc.GetSqlDetalleDoc(Forma.DocumentoG, Forma.TransaccionG, PCondicionDet, Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep)), Cl_FuncionesDoc.GetSqlAnexoDoc(NumRep, IntFormato, Forma.DocumentoG, Forma.TransaccionG, Forma), Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), ImprimeAnexo(NumRep), Destino(NumRep), Forma.TxtDocumento.Text, IntFormato, Rows, Forma.TblTransaccion.TxtClave.Text,)
								End If

								'asigna el valor 1 en el campo impresiones de la transacción de pedidos
								Cl_FuncionesBD.SetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones") + 1)
							Catch ex As Exception
								Throw ex
							End Try
						Next
					End If
			End Select




			'realiza los procesos despues de imprimir
			Ctrl_FacturaE.ProcesosImprimirDoc(NumRep, PCondicionDet, IntFormato, Forma.DocumentoG, Forma.TransaccionG, ActualizaVal(NumRep), False, Reporte(NumF), SubReporteDetalleDoc(NumF), SubReporteAnexo(NumF))


			'Se elimina el formato de impresión del documento
			'Para que no sobre escriba un informe que este en la vista previa.
			IntFormato = -1

			If String.IsNullOrEmpty(Cl_FuncionesBD.GetDocumentoCampoString(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "StrFacturaECufe")) And Forma.TransaccionFacturaE = True And (Forma.TransaccionG.IntTipoDocumentoElectronico <> 4 And Forma.TransaccionG.IntTipoDocumentoElectronico <> 7 And Forma.TransaccionG.IntTipoDocumentoElectronico <> 8) Then
				Cl_FuncionesForms.MensajeAdvertencia("Documento sin enviar a la Plataforma de Factura Electrónica")
			ElseIf Cl_FuncionesBD.GetDocumentoCampoString(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "StrFacturaECufe") = "0" And Forma.TransaccionFacturaE = True And (Forma.TransaccionG.IntTipoDocumentoElectronico <> 4 And Forma.TransaccionG.IntTipoDocumentoElectronico <> 7 And Forma.TransaccionG.IntTipoDocumentoElectronico <> 8) Then
				Cl_FuncionesForms.MensajeAdvertencia("Documento sin enviar a la Plataforma de Factura Electrónica")
			End If




		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub ActualizaconsecutivoDocumento()
		Dim PDocumento As Long
		Dim DocAct As Long
		Dim docTmp As String = "-1"
		Dim StrSql As String

		If Cl_FuncionesBD.GetPendienteDocumento(Forma.TxtDocumento.EditValue) Then
			'Almacena el documento temporal
			docTmp = Forma.TxtDocumento.Text
			PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1
			If MBytControlRangos = 1 Then
				If Cl_FuncionesDoc.ValidaRangoFactura1(Forma.TblTransaccion.TxtClave.Text, PDocumento) = False Then
					Exit Sub
				End If
			End If
			If Cl_FuncionesBD.ValidaDocumento(Forma.TblTransaccion.TxtClave.Text, PDocumento) Then
				Cl_FuncionesForms.MensajeCritico("Documento ya Asignado, Revisar Consecutivo")
				Forma.TxtDocumento.Focus()
				Exit Sub
			Else

				'actualiza el documento temporal con el nuevo consecutivo
				DocAct = Forma.TxtDocumento.EditValue
				StrSql = "UPDATE TblDocumentos Set IntDocumento = " & PDocumento & vbCrLf
				StrSql += ",DatFechaGra  = '" & Now & "'" & vbCrLf
				StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "AND IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += "And IntDocumento = " & DocAct & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1)

				Forma.DocumentoG.IntDocumento = PDocumento
				'actualiza el documento de pago temporal cuando es nota credito con el nuevo consecutivo
				StrSql = "UPDATE TblDocpagos SET IntRecibo = " & PDocumento & vbCrLf
				StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "AND IntTiporecibo = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += "And IntRecibo = " & DocAct & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1)

				If Forma.TransaccionG.IntManejaAnexos = 1 Then
					StrSql = "UPDATE TblDocumentosAnexos Set IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
					StrSql += "And IntDocumento = " & DocAct & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)
				End If

				'valida  si tienen interfaz en linea
				If Cl_VariablesGlobales.InterfazEnlinea Then
					InterfazContable = Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.TblTransaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)
				End If
				'genera elporceso de inventario  con el nuevo documento.
				Cl_FuncionesGenerales.ProcesarInventario(Forma.TblTransaccion.TxtClave.Text, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.DatFecha)


				'valida si genera documento auxiliar para cambiar el documnto
				If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "intGenDocumento") = 1 Then
					Dim TransaccionW As String
					TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "IntTransaccionGenDocumento")
					StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & TransaccionW & "'" & vbCrLf
					StrSql += "And IntDocumento = " & Forma.TxtDocumento.EditValue & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					'genera el porceso de inventario  con el nuevo documento.
					Cl_FuncionesGenerales.ProcesarInventario(TransaccionW, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.DatFecha)

				End If
				Forma.TxtDocumento.Text = PDocumento
				'valida si maneja ensamble
				If MBytManejaEnsamble = 1 Then
					Forma.FuncionesBd.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "IntTrEnsamble"), DocAct, False)
					LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, True)
					LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
					ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, IntFormato, Forma))
				End If
				'Valida si es punto de venta para cambiar el documento de pago en el caso que lo tenga asociado
				If MBytPuntodeVenta = 1 Then
					Dim TransaccionPago As String
					TransaccionPago = Forma.TransaccionG.IntTipoReciboPago
					Cl_FuncionesBD.ActualizaDocumentoPagoPos(TransaccionPago, PDocumento, DocAct)
				End If
				'Valida si la Empresa Genera Facturacion Electronica para que actualice la informacion con el consecutivo nuevo
				If Forma.TransaccionFacturaE = True Then
					ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE))
				End If

			End If


		End If




	End Sub
	''' <summary>
	''' Acumular Puntos Colombia, envia la solicitud para la acumulación de PC.
	''' </summary>
	''' <param name="Documento">Numero del Documento o de transacción</param>
	''' <param name="Transaccion">Numero de traansacción con la que se desea redimir(25 Factura pos, 10 Factura de venta, etc)</param>
	''' <param name="TotalFactuaDoc">Total de la factura</param>
	Public Function AcumularPC(Documento As String, Transaccion As String, TotalFactuaDoc As Double) As Boolean
		AcumularPC = False
		Try
			Dim DtPC As DataTable = New DataTable()
			Dim cmdPC As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
			'Obtener detalle de los metodos de pago
			Dim DetallePago As New Cl_EjecutarSQL
			Dim dtpagos As DataTable = DetallePago.SelectSqlDataSet(Cl_FuncionesBD.GetSqlDetallePagoPC(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True), "TB1").Tables("TB1")
			Dim ListaMetodosPago As New List(Of paymentMethod)
			Dim TotalFactura As Double
			Dim rowFP As DataRow
			For Each rowFP In dtpagos.Rows
				Dim ObjMetodoPago As New paymentMethod

				'Aqui se debe validar que no se agregue a la lista de pagos, el metodo de PUNTOS.
				If rowFP("FormaPagoPColombia").ToString() <> MetodoPago.Puntos.GetHashCode() And rowFP("FormaPagoPColombia").ToString() <> MetodoPago.Ninguno.GetHashCode() Then
					Try
						ObjMetodoPago.code = Enumeracion.GetDescription(Enumeracion.GetEnumObjectByValue(Of MetodoPago)(rowFP("FormapagoPColombia")))
					Catch ex As Exception
						ObjMetodoPago.code = Enumeracion.GetDescription(Enumeracion.GetEnumObjectByValue(Of MetodoPago)(MetodoPago.No_Indentificado.GetHashCode()))
					End Try
					'Por el momento se hace una validación para restar el cambio del metodo de pago efectivo.
					If rowFP("FormaPagoPColombia").ToString() = MetodoPago.Efectivo.GetHashCode() Then
						ObjMetodoPago.amount = rowFP("Valor").ToString() - Ctrl_Documentos.CambioPuntosColombia
					Else
						ObjMetodoPago.amount = rowFP("Valor").ToString()
					End If
					'Almacena el monto total de los metodos de pago que acumulan
					TotalFactura += rowFP("Valor")
					ListaMetodosPago.Add(ObjMetodoPago)
				End If
			Next rowFP
			'Si no existe ningún metodo de pago que acumule, entonces fin del proceso de acumulación.
			If ListaMetodosPago.Count() = 0 Then
				AcumularPC = True
				Exit Function
			End If
			'Obtener del detalle de los pagos
			Dim ListaProductos As New List(Of product)
			Dim dtDetalle As DataTable = DetallePago.SelectSqlDataSet(Cl_FuncionesBD.GetSQLDetalleDocumento(Forma.TxtDocumento.Text, Forma.TblTransaccion.TxtClave.Text), "TB2").Tables("TB2")

			Dim rowDetalle As DataRow
			For Each rowDetalle In dtDetalle.Rows
				Dim Producto As New product
				Producto.code = rowDetalle.Item("StrProducto").ToString()
				Producto.totalPrice = rowDetalle.Item("IntValorTotal").ToString()
				Producto.quantity = rowDetalle.Item("IntCantidad").ToString()
				ListaProductos.Add(Producto)
			Next
			Dim controlador2 As New Ctrl_PuntosColombia
			'Valida si del pago existe algun valor con pago diferente a puntos para acumular                            
			Dim PCAcumula As New Processsale()
			Dim PCIdentificador As New transactionIdentifier()

			'Obtener Configuracion de Puntos Colombia
			DtPC = Cl_FuncionesBD.ObtenerConfigPC(Forma.TblTransaccion.TxtClave.Text)
			'Aqui se llenan los objetos que se van a enviar en la solitud
			PCIdentificador.cashierId = Cl_VariablesGlobales.Usuario.Usuario
			PCIdentificador.locationCode = DtPC.Rows(0)("LocationCode").ToString()
			PCIdentificador.terminalId = Cl_VariablesGlobales.NroEstacion
			PCIdentificador.transactionId = Documento
			PCIdentificador.transactionDate = Fecha.GetFecha()
			PCIdentificador.nut = String.Empty

			PCAcumula.documentNo = Ctrl_Documentos.TerceroPuntosColombia
			PCAcumula.documentType = Ctrl_Documentos.TipoDocumentoPuntosColombia
			PCAcumula.partnerCode = DtPC.Rows(0)("partnerCode").ToString() '"800089663" 
			PCAcumula.transactionIdentifier = PCIdentificador
			PCAcumula.products = ListaProductos
			PCAcumula.paymentMethods = ListaMetodosPago
			'Variable de retorno del metodo
			Dim OutProcessSale As New OutProcessSale
			Dim PCErrorAcumula As New PCError
			Dim controlador As New Ctrl_PuntosColombia

			If (controlador2.Acumular(PCAcumula, DtPC.Rows(0)("UrlPuntosColombia").ToString(), DtPC.Rows(0)("RutaCertificado").ToString(), DtPC.Rows(0)("ClaveCertificado").ToString(), Ctrl_Documentos.TokenPuntosColombia, PCErrorAcumula, OutProcessSale)) Then
				AcumularPC = True
				'Aqui debe almacenar tanto la petición como la respuesta de la operación con Puntos Colombia
				Cl_Funciones.GuardarTransaccionPC(PCAcumula, OutProcessSale, Guid.NewGuid(), Cl_VariablesGlobales.EmpresaActual, Transaccion, Documento, PCIdentificador.transactionDate, String.Format("{0}{1}{2}", Documento, Ctrl_Documentos.TerceroPuntosColombia, PCIdentificador.transactionDate.ToString("yyyyMMddhhmmss")), "Canal", Cl_VariablesGlobales.NroEstacion, Cl_VariablesGlobales.Usuario.Usuario, TipoTransaccion.Acumulacion.GetHashCode(), TotalFactura, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 1, "IpLocal", Cl_VariablesGlobales.NroEstacion)
			Else
				AcumularPC = False
				' Cl_FuncionesForms.MensajeAdvierte(String.Format("El documento no tuvo respuesta exitosa de puntos Colombia. (Acumulación)"))

				Try
					' Dim ss As String = Enumeracion.GetDescription(PCError.resultCode)
					Cl_FuncionesForms.MensajeCritico(String.Format("{1}  {2}Documento Nº {0} {3}{4}", Documento, controlador.GetDescriptionFromName(Of ResultCodePC)(PCErrorAcumula.errorCode), vbCrLf, vbCrLf, PCErrorAcumula.errorMsg))
				Catch ex As Exception
					Cl_FuncionesForms.MensajeCritico(String.Format("Error: {0} {1}Codigo: {2}No fue posible la redeción de Puntos Colombia", PCErrorAcumula.errorMsg, vbCrLf, PCErrorAcumula.errorCode))
				End Try

				Cl_Funciones.GuardarTransaccionPC(PCAcumula, PCErrorAcumula, Guid.NewGuid(), Cl_VariablesGlobales.EmpresaActual, Transaccion, Documento, PCIdentificador.transactionDate, String.Format("{0}{1}{2}", Documento, Ctrl_Documentos.TerceroPuntosColombia, PCIdentificador.transactionDate.ToString("yyyyMMddhhmmss")), "Canal", Cl_VariablesGlobales.NroEstacion, Cl_VariablesGlobales.Usuario.Usuario, TipoTransaccion.Acumulacion.GetHashCode(), TotalFactura, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 0, "IpLocal", Cl_VariablesGlobales.NroEstacion)
			End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeAdvierte(String.Format("Error en el proceso de acumulacion de Puntos Colombia: {0}", ex.Message))
		End Try
	End Function


	''' <summary>
	''' Imprime Documento en lote
	''' </summary>
	''' <param name="DocInicio">Documento Inicial</param>
	''' <param name="DocFinal">Documento Final</param>
	''' <remarks></remarks>
	Public Sub ImprimirDocLote(ByVal NumRep As Byte, ByVal DocInicio As Integer, ByVal DocFinal As Integer, ByVal PCondicionDet As String, ByVal Linea As ArrayList, ByVal PNomFacturaE As Boolean)
		Dim Informe As New Cl_Informes(Forma)
		Dim i As Integer = 0
		Dim Ndoc As Integer = 0
		Ndoc = DocFinal - DocInicio + 1
		Dim SqlDoc(1) As String
		Dim SqlDetalleDoc(1) As String
		Dim SqlAnexoDoc(1) As String
		Dim Doc As Integer = 0


		'Se valida si es del proceso de impresion por lote en true nombre Factura Electronica para que recalcule el CUFE y lo actualice en la tabla
		'If PNomFacturaE Then

		'	Try
		'		Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Recalculando CUFE en Documentos... " & vbCrLf & "del " & DocInicio & " al " & DocFinal
		'		Cl_FuncionesGenerales.GeneraFacturaE(DocInicio, DocFinal, Forma.TransaccionG, True)

		'	Catch ex As Exception
		'		Throw ex
		'	End Try
		'End If


		Doc = DocInicio
		Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando impresión en lote ... " & vbCrLf & "de " & DocInicio & " a " & DocFinal
		Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
		Try

			Array.Resize(SqlDoc, Ndoc)
			Array.Resize(SqlDetalleDoc, Ndoc)
			Array.Resize(SqlAnexoDoc, Ndoc)



			For i = 0 To Ndoc - 1
				If Cl_FuncionesBD.ValidaDocumento(Forma.TblTransaccion.TxtClave.Text, Doc) Then
					If ActualizaVal(NumRep) = 1 Then
						Call Cl_FuncionesDoc.ActualizaDocValores(Forma.TblTransaccion.TxtClave.Text, Doc, 1)
					End If

					Try
						'If Cl_FuncionesBD.GetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones") = 0 Then
						Forma.TxtDocumento.Text = Doc
						LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)
						LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
						'Valida que el boton grabar esta activo.
						If Forma.CmdGrabar.Enabled Then
							'se valida si tiene grabar al imprimir
							If Cl_VariablesGlobales.GrabarAlImprimir Then
								'Se envia True al final para indicar que es impresion por lote y no Haga procesos de FacturaE
								ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE))
							End If
							'se valida si tiene concecutivo al imprimir
							If Forma.TransaccionG.IntActualizaConsecutivo = 1 Then
								ActualizaconsecutivoDocumento()
								'Doc = Forma.DocumentoG.IntDocumento
							End If
							'End If
						End If



					Catch ex As Exception
					End Try

					Select Case Forma.TransaccionG.IntTipoDocumentoElectronico


				'se valida si la transaccion es una compra electronica para imprimir el formato descargado y almacenado en gestion documental
						Case 6
							Dim Archivo As String = Cl_FuncionesBD.GetGestionDocumentosCampoString(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, "StrArchivo")
							'Se valida si trajo ruta de archivo
							If IsNothing(Archivo) Then
								Cl_FuncionesForms.MensajeInforma("No se encuentra Pdf almacenado para este documento")
							Else
								Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 1)
							End If
					'se valida si es documento soporte 
						Case 6, 7, 8
							Dim Archivo As String = Cl_FuncionesBD.GetFacturaECampoString(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, "StrRutaPdf")
							'Se valida si trajo ruta de archivo
							If IsNothing(Archivo) Then
								Cl_FuncionesForms.MensajeInforma("Documento sin enviar a la Plataforma de Factura Electrónica")
							Else
								Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
							End If
							'si es cualqueir otro tipo de documento
						Case Else
							SqlDoc(i) = Cl_FuncionesDoc.GetSqlDoc(Forma.DocumentoG, Forma.TransaccionG, Forma.DocumentoG.IntDocumento, True)
							If IntTipoFormato(NumRep) = 20 Then

								SqlDetalleDoc(i) = Cl_FuncionesFormatos.GetSqlDetDocEnsamble(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, PCondicionDet, Agrupa(NumRep), IntFormato)
							Else
								SqlDetalleDoc(i) = Cl_FuncionesDoc.GetSqlDetalleDoc(Forma.DocumentoG, Forma.TransaccionG, PCondicionDet, Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep))
							End If

							If ImprimeAnexo(NumRep) Then
								SqlAnexoDoc(i) = Cl_FuncionesDoc.GetSqlAnexoDoc(NumRep, IntFormato, Forma.DocumentoG, Forma.TransaccionG)
							Else
								SqlAnexoDoc(i) = ""
							End If


							If String.IsNullOrEmpty(Cl_FuncionesBD.GetDocumentoCampoString(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "StrFacturaECufe")) And Forma.TransaccionFacturaE = True Then
								Cl_FuncionesForms.MensajeAdvertencia("Documento sin enviar a la Plataforma de Factura Electrónica")
							ElseIf Cl_FuncionesBD.GetDocumentoCampoString(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "StrFacturaECufe") = "0" And Forma.TransaccionFacturaE = True Then
								Cl_FuncionesForms.MensajeAdvertencia("Documento sin enviar a la Plataforma de Factura Electrónica")
							End If
					End Select
					Cl_Funciones.PararBarraProgreso()


				Else
					Cl_FuncionesForms.MensajeAdvertencia("El Documento " & Doc & " no existe")
					Cl_Funciones.PararBarraProgreso()
					Exit Sub
				End If



				Doc += 1
			Next i
			Dim Envio As Integer
			Envio = Cl_FuncionesBD.GetCorreoEnvio
			Select Case Forma.TransaccionG.IntTipoDocumentoElectronico
				Case 6, 7, 8
				Case Else
					Informe.ImprimeDocumentoLote2SubReportes(SqlDoc, SqlDetalleDoc, SqlAnexoDoc, Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), Forma.TblTransaccion.TxtClave.Text, DocInicio, DocFinal, IntFormato, Destino(NumRep), ImprimeAnexo(NumRep), Envio, Linea, "1", PNomFacturaE)
					Informe.FinalizaImpresionLote(Destino(NumRep), Envio)
			End Select

			Dim StrSql As String
			StrSql = "Update TblDocumentos" & vbCrLf
			StrSql += "Set Impresiones = Impresiones + 1" & vbCrLf
			StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And IntDocumento >= " & DocInicio & vbCrLf
			StrSql += "And IntDocumento <= " & DocFinal & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1)




			'Doc = DocInicio
			'For i = 0 To Ndoc - 1
			'Cl_FuncionesBD.SetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, Doc, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, Doc, "Impresiones") + 1)
			'Doc += 1
			'Next i
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Function X_CargarPrecio(ByVal PstrProducto As String, ByVal PintListaPrecios As Byte, ByVal PdatFecha As Date) As Double
		Try
			MintPrecio = 0
			If PintListaPrecios = 0 Then
				PintListaPrecios = 1
			End If
			If PintListaPrecios > 8 Then
				MsgBox("Lista de precios Invalida")
			Else
				MintPrecio = Cl_FuncionesBD.GetProductoPrecio(Forma.TblBodega.TxtClave.Text, Forma.TblTercero.TxtClave.Text, PstrProducto, 0, PdatFecha, Forma.TblDependencia1.TxtClave.Text)
			End If
			X_CargarPrecio = MintPrecio
		Catch ex As Exception
			Throw ex
		End Try
	End Function




	Public Function ValidaDocRef() As Boolean
		Dim Msg As String = ""
		Try
			ValidaDocRef = True
			If MBytReversaCartera = 1 Then
				If Cl_FuncionesBD.ValidaDocumento(Forma.TxtTransRef.EditValue, Forma.DocRef1.EditValue) = False Then
					If MsgBox("Documento no Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
						If Cl_FuncionesBD.ValidaFechaPeriodo(Forma, Forma.DatFecha.DateTime.Date, True) = True Then
							Cl_FuncionesBD.CreaDocumento(1, Msg, Forma.TxtTransRef.EditValue, Forma.DocRef1.EditValue, Forma.DatFecha.EditValue, Forma.DatFecha.EditValue, "1", "0", 0, 0, Forma.TblTercero.TxtClave.Text, 0, "0", 0, "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTransaccionCampoString(Forma.TxtTransRef.EditValue, "StrBodegaDef"), "0", 0, 1, 1, 1, "", "0", Date.Now.Date, Date.Now.Date, "0", "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, "0", "0", False, "0", Now.Date)
						Else

							Forma.DatFecha.Focus()

							Return True

						End If


					End If


				End If
				If Cl_FuncionesBD.GetDocumentoCampoString(Forma.TxtTransRef.EditValue, Forma.DocRef1.EditValue, "StrTercero") <> Forma.TblTercero.TxtClave.Text Then
					Cl_FuncionesForms.MensajeCritico("El Documento Referencia no Pertenece al tercero")
					Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(0)

					Return False
				End If
			End If
		Catch ex As Exception
			Throw ex
		End Try




	End Function

	Public Sub CambiaPagina(ByVal PPagina As Integer)
		Dim PCampo As Object = Nothing
		Dim PCampos As Integer = 0
		Try

			Select Case PPagina
				Case 0
					PCampos = Forma.PcamposTab0
					PCampo = Forma.Pcampo1Tab0

				Case 1
					PCampos = Forma.PcamposTab1
					PCampo = Forma.Pcampo1Tab1a
					If PCampos = 0 Then
						PCampos = Forma.PcamposTab2
						PCampo = Forma.Pcampo1Tab2
						PPagina = 2
					End If
				Case 2
					PCampos = Forma.PcamposTab2
					PCampo = Forma.Pcampo1Tab2

				Case 3
					PCampos = 0
					PCampo = Forma.CmdGrabar

			End Select
			If PCampos > 0 Then
				Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(PPagina)
				PCampo.focus()
			Else
				Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(0)
				Forma.CmdGrabar.Focus()
				Forma.CmdGrabar.Focus()
				Forma.CmdGrabar.Focus()
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	''' <summary>
	''' Calcula el detalle del Grupo agrupando los item del detalle en un solo grupo
	''' </summary>
	''' <remarks></remarks>
	Public Sub DetalleGrupo()
		Dim Strsql As String = ""
		Dim PrStrDetalle As String
		Dim dtgrupos As DataTable
		Dim dtdetalle As DataTable
		Dim cmd As New Cl_EjecutarSQL
		Dim cmd2 As New Cl_EjecutarSQL
		Dim i As Integer = 0
		Dim j As Integer = 0
		Dim PGrupo As String = ""

		Try

			Strsql = "SELECT TblProductos.StrGrupo" & vbCrLf
			Strsql += "FROM TblProductos INNER JOIN TblDetalleDocumentos  ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
			Strsql += "WHERE TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntTransaccion='" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
			Strsql += "GROUP BY TblProductos.StrGrupo" & vbCrLf

			dtgrupos = cmd.SelectSql(Strsql)
			If dtgrupos.Rows.Count > 0 Then
				'Recorrer cada grupo del detalle
				For i = 0 To dtgrupos.Rows.Count - 1
					PGrupo = dtgrupos.Rows(i)("StrGrupo")
					Strsql = "SELECT TblProductos.StrDescripcion, Sum(TblDetalleDocumentos.IntCantidadDoc) AS SumaDeIntCantidad" & vbCrLf
					Strsql += "FROM TblProductos INNER JOIN TblDetalleDocumentos  ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
					Strsql += "WHERE TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "AND TblDetalleDocumentos.IntTransaccion='" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
					Strsql += "AND TblDetalleDocumentos.IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
					Strsql += "AND TblProductos.StrGrupo = '" & PGrupo & "'" & vbCrLf
					Strsql += "GROUP BY TblProductos.StrDescripcion" & vbCrLf

					dtdetalle = Nothing
					cmd2.dt.Clear()
					dtdetalle = cmd2.SelectSql(Strsql)
					j = 0
					PrStrDetalle = ""
					For j = 0 To dtdetalle.Rows.Count - 1
						PrStrDetalle += dtdetalle.Rows(j)("SumaDeIntCantidad") & "  " & dtdetalle.Rows(j)("StrDescripcion") & "; "
					Next


				Next

			End If
		Catch ex As Exception
			Throw ex
		End Try


	End Sub


	''' <summary>
	''' Iniciar barra de progreso
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstablecerFormato(ByVal NumRep As Byte, ByVal PintFormato As Integer)

		Try
			FormatoCargado(NumRep) = False
			'trd = New Thread(AddressOf EstablecerFormatoImpresion1)

			trd(NumRep) = New Thread(DirectCast(Function() EstablecerFormatoImpresion(NumRep, PintFormato, True), ThreadStart))
			trd(NumRep).CurrentCulture = Application.CurrentCulture.Clone
			'EstablecerFormatoImpresion(NumRep, PintFormato)
			trd(NumRep).IsBackground = True
			trd(NumRep).Start()
			trd(NumRep).Join()


			'Dim _ts As ThreadStart = Function()
			'                             EstablecerFormatoImpresion(NumRep, PintFormato, True)
			'                         End Function

			'trd(NumRep) = New Thread(_ts)
			'trd(NumRep).Start()
			'trd(NumRep).Join()

		Catch ex As Exception
			'Se valida si ya se hizo el proceso
			If Contador = 0 Then
				'se asigna 1 para indicar que ya se hizo el porceso
				Contador = 1
				If ex.Message = "Índice fuera de los límites de la matriz." Then
					'se envia para agregar la cantidad de formatos que tiene la transaccion
					RedimensionarFormatosTransaccion()
					'se trata de repetir el proceso.
					EstablecerFormato(NumRep, PintFormato)
				End If
			End If

			Throw ex
		End Try
	End Sub


	''' <summary>
	''' Obtiene el consecutivo
	''' </summary>
	''' <param name="opcion">Si es mayor que cero indica que lo estan llamado del boton de imprimir</param>
	''' <remarks></remarks>
	Public Sub CargaConsecutivo(Optional ByVal opcion As Integer = 0)
		Try
			Forma.LblNumDoc.Visible = False
			If opcion = 0 Then
				If GIntActualizaConsecutivo = 1 Then
					Forma.TxtDocumento.Text = CInt(Cl_VariablesGlobales.NroEstacion)
					Forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion)
					Forma.LblNumDoc.Visible = True
				Else
					'si la transaccion controla el consecutivo se asigna cero y cuando graba toma el consecutivo
					If Forma.TransaccionG.IntManConsecutivo Then
						Forma.TxtDocumento.Text = 0
						Forma.CambioValor = False
						Forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion)
						Forma.LblNumDoc.Visible = True
					Else
						'si no controla el consecutivo, le sugiere el siguiente numero
						Forma.TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1
						Forma.CambioValor = False
					End If

				End If
			Else
				If GIntActualizaConsecutivo = 1 Then
					Forma.TxtDocumento.Text = CInt(Cl_VariablesGlobales.NroEstacion)
					Forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion)
					Forma.LblNumDoc.Visible = True
				End If

			End If

		Catch ex As Exception
			Throw ex
		End Try

	End Sub
	Public Sub Recalcula(ByVal e As System.Windows.Forms.KeyEventArgs)
		Dim PintColumna As Integer
		Dim Campo As String


		Dim Respuesta As Byte = 0
		Dim PStrValor As String = ""
		Dim Mensaje As String = ""

		Try

			With Forma.DgrDetalle.GridView1
				Forma.DgrDetalle.ActualizoColumna = True

				PintColumna = .FocusedColumn.AbsoluteIndex
				Campo = .Columns(PintColumna).FieldName


				If Campo = "producto" Or Campo = "Producto" Then
					PProductoAnt = ""
					Cl_FuncionesDoc.ValidaCampos(Forma.DgrDetalle, StrTransaccion, Forma.TxtDocumento.Text, Forma.TblTercero.TxtClave.Text, Forma.TblDependencia1.TxtClave.Text, Forma.TblBodega.TxtClave.Text, Forma.DatFecha.EditValue, Campo, Respuesta, Mensaje, PStrValor, False, True, False, 0, Forma.TransaccionG, Forma.DocumentoG)

					CalculaValores()
				End If
			End With
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub ValidaTecla(ByVal e As System.Windows.Forms.KeyEventArgs)

		Dim PintColumna As Integer
		Dim Campo As String
		Dim Respuesta As Byte = 0
		Dim PStrValor As String = ""
		Dim Mensaje As String = ""
		Dim BtnGrabar As Boolean = Forma.CmdGrabar.Enabled


		Try
			Dim Precio As Double
			Dim Lista As Byte
			Dim Producto As String = ""
			Dim Lote As String
			Dim Unidad As String



			If e.KeyCode = Keys.Tab Then



				With Forma.DgrDetalle.GridView1
					Respuesta = 0
					PStrValor = .GetRowCellValue(.FocusedRowHandle, "Producto")
					If PStrValor Is Nothing Then
						Exit Sub
					End If



					PintColumna = .FocusedColumn.AbsoluteIndex
					Campo = .Columns(PintColumna).FieldName
					'PStrValor = .GetRowCellValue(.FocusedRowHandle, Campo)
					If Campo = "producto" Then
						Cl_FuncionesDoc.ValidaCampos(Forma.DgrDetalle, StrTransaccion, Forma.TxtDocumento.Text, Forma.TblTercero.TxtClave.Text, Forma.TblDependencia1.TxtClave.Text, Forma.TblBodega.TxtClave.Text, Forma.DatFecha.EditValue, Campo, Respuesta, Mensaje, PStrValor, False, True, True, 0, Forma.TransaccionG, Forma.DocumentoG)
					End If


					CalculaValores()

				End With
			End If



			With Forma.DgrDetalle.GridView1

				Try


					Try
						Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
					Catch ex As Exception
						Producto = "0"
					End Try
					Try
						Lote = .GetRowCellValue(.FocusedRowHandle, "Lote")
					Catch ex As Exception
						Lote = "0"
					End Try
					Try
						Unidad = .GetRowCellValue(.FocusedRowHandle, "Unidad")
					Catch ex As Exception
						Unidad = "Und"
					End Try


					If .FocusedColumn.Name = "colProducto" Then

						Select Case e.KeyCode

							Case Keys.F8
								Dim strsql As String = ""
								strsql = "Select TblProductos.StrIdProducto as Producto" & vbCrLf
								strsql += ",TblProductos.StrDescripcion as Descripcion" & vbCrLf
								'se valida si maneja saldo por lote
								If Cl_VariablesGlobales.SaldoXLote Then
									strsql += ",TblSaldosInv.Strlote as " & Cl_VariablesGlobales.DesLote & vbCrLf
								End If
								'se valida si maneja saldo por talla
								If Cl_VariablesGlobales.SaldoXTalla Then
									strsql += ",TblSaldosInv.StrTalla as " & Cl_VariablesGlobales.DesTalla & vbCrLf
								End If
								'se valida si maneja saldo por color
								If Cl_VariablesGlobales.SaldoXColor Then
									strsql += ",TblSaldosInv.StrColor as " & Cl_VariablesGlobales.DesColor & vbCrLf
								End If
								'se valida si maneja saldo por Ubicacion
								If Cl_VariablesGlobales.SaldoXUbicacion Then
									strsql += ",TblSaldosInv.StrUbicacion as Ubicacion " & vbCrLf
								End If
								strsql += ",TblSaldosInv.IntBodega as Bodega" & vbCrLf
								strsql += ",TblSaldosInv.IntCantidadFinal as CantidadInv" & vbCrLf
								strsql += ",0.0 as CantidadDoc" & vbCrLf
								strsql += "From QrySaldosInvCant as TblSaldosInv" & vbCrLf
								strsql += "Inner Join TblProductos on  TblSaldosInv.StrProducto = TblProductos.StrIdProducto " & vbCrLf
								strsql += "Where TblSaldosinv.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
								strsql += "And TblSaldosinv.IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
								strsql += "And TblSaldosinv.IntPeriodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
								strsql += "And TblProductos.IntVigente<>0" & vbCrLf
								If Cl_FuncionesBD.GetEmpresaCampoString("Intf8SoloBodega") = 1 Then
									strsql += "And TblSaldosinv.IntBodega = '" & Cl_VariablesGlobales.BodegaActual & "'" & vbCrLf
								End If
								strsql += "Order By TblSaldosinv.StrProducto,TblSaldosinv.IntBodega" & vbCrLf

								Dim FrmSeleccion As Form = Nothing
								FrmSeleccion = New FrmSeleccionDocDetalle(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, strsql, True)
								FrmSeleccion.ShowDialog(Forma)
								LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, False)
							Case Keys.F10
								Dim strsql As String = ""
								'se valida si la transaccion reversa cartera
								If Forma.TransaccionG.IntRevCartera Then
									strsql = SqlDetalleDoc(Forma.DocumentoG.IntTranAux, Forma.DocumentoG.IntDocRef, True)
									Dim FrmSeleccion As Form = Nothing
									FrmSeleccion = New FrmSeleccionDocDetalle(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, strsql, False)
									FrmSeleccion.ShowDialog(Forma)
									'realiza los procesos del documento
									LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
									Cl_FuncionesGenerales.GrabarProcesosDocumento(Forma.DocumentoG, Forma.TransaccionG, 0, False, False, True, True, False, 0)
									LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, False)
								End If

						End Select

					End If


					If .FocusedColumn.Name = "colCantidad" Then
						Select Case e.KeyCode
							Case Keys.F5
								CalculaValores()
						End Select
					End If
					If .FocusedColumn.Name = "colDetalle" Then
						Select Case e.KeyCode
							Case Keys.F4
								Dim TDetalle As String
								TDetalle = Cl_FuncionesBD.GetProductoCampoString(Producto, "StrDescripcion")
								.SetRowCellValue(.FocusedRowHandle, "Detalle", TDetalle)
						End Select


					End If

					If .FocusedColumn.Name = "colVrUnitario" Then

						'If e.Shift = True Then
						If e.Shift = False Then
							Lista = 0
							Select Case e.KeyCode
								Case Keys.F1
									Lista = 1
								Case Keys.F2
									Lista = 2
								Case Keys.F3
									Lista = 3
								Case Keys.F4
									Lista = 4
								Case Keys.F5
									Lista = 5
								Case Keys.F6
									Lista = 6
								Case Keys.F7
									Lista = 7
								Case Keys.F8
									Lista = 8
								Case Keys.F11
									Lista = 11
								Case Keys.F12
									Lista = 12
								Case Else
									Lista = 0
							End Select
						End If
						If e.Shift = True Then
							Lista = 0
							Select Case e.KeyCode
								Case Keys.F8
									Lista = 13
								Case Keys.F11
									Lista = 14
								Case Keys.F12
									Lista = 15
								Case Else
									Lista = 0
							End Select
						End If

						If Lista > 0 And Lista <= 8 Then
							If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntManMenudeo") = False Then
								Precio = Cl_FuncionesBD.GetProductoPrecio(Forma.TblBodega.TxtClave.Text, Forma.TblTercero.TxtClave.Text, Producto, Lista, Date.Now, Forma.TblDependencia1.TxtClave.Text)
							Else
								Precio = Cl_FuncionesDoc.GetProductoVrUnitario(Forma.TblBodega.TxtClave.Text, Forma.TblTercero.TxtClave.Text, Producto, Forma.DatFecha.EditValue, Unidad, Lista)
							End If

						End If
						Select Case Lista
							Case 11
								Precio = Cl_FuncionesBD.GetProductoUltimoPrecio(Forma.TblTransaccion.TxtClave.Text, Producto, Forma.TblTercero.TxtClave.Text)
							Case 12
								Precio = Cl_FuncionesBD.GetProductoUltimoPrecio(Forma.TblTransaccion.TxtClave.Text, Producto, "0")
							Case 13
								Precio = Cl_FuncionesBD.GetInventarioCosto(Producto, Lote, Forma.TblBodega.TxtClave.Text, Forma.TblTransaccion.TxtClave.Text, False)
							Case 14
								Precio = Cl_FuncionesBD.GetProductoUltimoPrecioIngreso(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, Producto, Forma.TblTercero.TxtClave.Text)
							Case 15
								Precio = Cl_FuncionesBD.GetProductoUltimoPrecioIngreso(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, Producto, "0")
						End Select

						'                  If Lista = 11 Then
						'	Precio = Cl_FuncionesBD.GetProductoUltimoPrecio(Forma.TblTransaccion.TxtClave.Text, Producto, Forma.TblTercero.TxtClave.Text)

						'End If
						'If Lista = 12 Then
						'                      Precio = Cl_FuncionesBD.GetProductoUltimoPrecio(Forma.TblTransaccion.TxtClave.Text, Producto, "0")
						'                  End If
						'If Lista = 13 Then
						'	Precio = Cl_FuncionesBD.GetInventarioCosto(Producto, Lote, Forma.TblBodega.TxtClave.Text, Forma.TblTransaccion.TxtClave.Text, False)
						'End If
						If Lista > 0 Then
							Dim Pmensaje As String = ""

							Cl_FuncionesDoc.ValidaVrUnitario(Producto, .GetRowCellValue(.FocusedRowHandle, "Bodega"), .GetRowCellValue(.FocusedRowHandle, "Lote"), Forma.TblTransaccion.TxtClave.Text, Forma.TblTercero.TxtClave.Text, Forma.TblDependencia1.TxtClave.Text, Forma.DatFecha.EditValue, Precio, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, Respuesta, Pmensaje, Forma.TransaccionG.IntIvaIncluido, True, Forma.TransaccionG.IntCostoAValidar, GintValidaPrecioMaximo, GBytListaPreciosMaximo)
							If Respuesta <> 2 Then
								Forma.DgrDetalle.SetVrDefectoGrid("VrUnitario", Precio, True, True, True)
							End If

							' forma.DgrDetalle.SetVrDefectoGrid("VrUnitario", Precio, True, True)
							'.SetRowCellValue(.FocusedRowHandle, "VrUnitario", Precio)
						End If


					End If

				Catch ex As Exception

				End Try


			End With
			If Lista > 0 Then
				CalculaValores()
				Exit Sub
			End If




			If e.KeyCode = Keys.F2 Then
				LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
				ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, IntFormato, Forma))
				LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)

			End If
			If e.KeyCode = Keys.F3 Then
				'se valida si en la transaccion el F3 no realzia ninguna accion
				If MBytPagoF3 <> 2 Then
					LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
					'se envia proceso en falso para que no genere interfaz mientras se esta apenas haciendo el documento pricipalmente cuando tiene concecutivo al grabar.
					ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, IntFormato, Forma))

					If MBytPuntodeVenta = 1 Then
						If Forma.TxtTotal.EditValue <> 0 Then

							Forma.CmdGrabar.Enabled = BtnGrabar
							LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)
						Else
							'Cl_FuncionesForms.MensajeCritico("Documento Sin Valor")
							Cl_FuncionesForms.MensajeAdvertencia("Documento Sin Valor")

						End If

					Else
						CargaConsecutivo()
						Forma.TxtDocumento.Focus()
					End If
				End If

			End If


			If Forma.DgrDetalle.GridView1.FocusedColumn.Name = "colProducto" Then
				If GintAsumeCantidadUno = 1 Then
					If e.KeyCode = Keys.F1 Then
						If GintSignoCantidad = 1 Then
							GintSignoCantidad = -1
							Forma.DgrDetalle.GridView1.Appearance.Row.BackColor = Color.Red
						Else
							GintSignoCantidad = 1
							Forma.DgrDetalle.GridView1.Appearance.Row.BackColor = Color.White
						End If

					End If
				End If


				If e.KeyCode = Keys.F12 Then
					Dim Strsql As String
					'         Grabar (0)
					Strsql = "UPDATE TblProductos "
					Strsql += "SET TblProductos.IntPrecioUnitario1 = [TblProductos].[Intultimocosto]*( 1 + ([tblproductos].[intporcentaje]/100))"
					Strsql += "From TblProductos INNER JOIN TblDetalleDocumentos ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto "

					Strsql += "WHERE TblDetalleDocumentos.IntTransaccion='" & Forma.TblTransaccion.TxtClave.Text & "'"
					Strsql += "AND TblDetalleDocumentos.IntDocumento=" & Val(Forma.TxtDocumento.Text)
					'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					Strsql = "UPDATE TblProductos  SET TblProductos.IntLiquida = 0"
					'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					Strsql = "UPDATE TblProductos "
					Strsql += "SET TblProductos.IntLiquida = 1"

					Strsql += "From TblProductos INNER JOIN TblDetalleDocumentos ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto "

					Strsql += "WHERE PTblDetalleDocumentos.IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'"
					Strsql += "AND TblDetalleDocumentos.IntDocumento = " & Val(Forma.TxtDocumento.Text)
					'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					Dim FormaW As Form = Nothing
					'FrmReliquidaPrecios.Show(Transaccion.TxtClave.Text, TxtDocumento.EditValue)
					FormaW = New FrmReliquidaPrecios(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue)
					FormaW.Show()

				End If
			End If
			'If e.Control Then
			'    If e.KeyCode = Keys.Enter Then
			'        With forma.DgrDetalle.GridView1
			'            forma.DgrDetalle.ActualizoColumna = True
			'            PintColumna = .FocusedColumn.AbsoluteIndex
			'            Campo = LCase(.Columns(PintColumna).FieldName)
			'            'PStrValor = .GetRowCellValue(.FocusedRowHandle, Campo)
			'            If Campo = "producto" Then
			'                PProductoAnt = ""
			'                ValidaCampos(Campo, Respuesta, Mensaje, PStrValor, False, True)
			'                CalculaValores()
			'            End If
			'        End With
			'    End If
			'End If

			If Forma.DgrDetalle.GridView1.FocusedColumn.Name = "colLote" Then
				If e.Shift = True Then
					Select Case e.KeyCode
						Case Keys.F10
							Dim j As Integer
							Dim frm As FrmCreaLoteSerie = New FrmCreaLoteSerie(Producto, Forma.DatFecha.DateTime)
							frm.ShowDialog()

							Try

								For j = 1 To frm.cantidad

									Cl_FuncionesDoc.CreaDetalleDocumentos(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, Producto, Cl_FuncionesBD.GetProductoCampoString(Producto, "StrUnidad"), frm.consecutivo + j, "0", "0", "0", "0", 1, 1, frm.VrlUnitario, "0", "0", "0", "0", 1, Now.Date, Now.Date, Forma.TblBodega.TxtClave.Text, False, 0, 0, Forma.TblDependencia1.TxtClave.Text, "0", 0, 0, 0, 0, frm.VrlUnitario, "", True, 1, "")

								Next

								LeerDetalle(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)
								Forma.ActualizaDetalleDoc()
								LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
								ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, IntFormato, Forma))
							Catch ex As Exception

							End Try

					End Select
				End If



			End If

		Catch ex As Exception
			Throw ex
		End Try
	End Sub



	''' <summary>
	''' muestra las extenciones de los tipos de archivos a consultar.
	''' </summary>
	''' <param name="Archivo"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function BuscarArchivo(ByVal Archivo As String) As String

		Dim StrArchivos As String
		Dim nuevaruta As String = ""
		StrArchivos = "Archivos jpg (*bmp;*.jpg;*.jpeg;*.gif;*.png)|*BPM;*.JPG;*.JPEG;*.GIF;*.PNG|Todos los archivos (*.*)|*.*"
		Try
			If Cl_FuncionesBD.GetEmpresaCampoString("StrRutaImagenes") = "" Then
				Cl_FuncionesForms.MensajeCritico("No se ha configurado una ruta por defecto para guardar las imágenes.")
				Return ""
				Exit Function
			End If
			With Me
				Forma.OpenFileDialog1.FileName = ""
				Forma.OpenFileDialog1.InitialDirectory = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaImagenes")
				Forma.OpenFileDialog1.Filter = StrArchivos
				Forma.OpenFileDialog1.ShowDialog()
				Try
					'Copie el archivo a una nueva carpeta, sobrescribiendo el archivo existente.
					Dim rutaDestino As String = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaImagenes") & "\" & Forma.OpenFileDialog1.SafeFileName
					My.Computer.FileSystem.CopyFile(
				Forma.OpenFileDialog1.FileName,
				rutaDestino,
				Microsoft.VisualBasic.FileIO.UIOption.AllDialogs,
				Microsoft.VisualBasic.FileIO.UICancelOption.DoNothing)

					Archivo = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaImagenes") & "\" & Forma.OpenFileDialog1.SafeFileName
				Catch ex As Exception
					Archivo = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaImagenes") & "\" & Forma.OpenFileDialog1.SafeFileName
				End Try
			End With
		Catch ex As Exception
			Throw ex
		End Try
		Return Archivo
	End Function

	''' <summary>
	''' 
	''' </summary>
	''' <param name="Archivo"></param>
	''' <returns></returns>
	Private Function BuscarArchivoAnexo(ByVal Archivo As String) As String

		Dim StrArchivos As String
		StrArchivos = "Archivos Pdf (*.Pdf)|*.Pdf|Todos los archivos (*.*)|*.*"
		'LblArchivo.Text = PTitulo
		Try
			With Me

				Forma.OpenFileDialog1.FileName = ""
				Forma.OpenFileDialog1.Filter = StrArchivos
				Forma.OpenFileDialog1.ShowDialog()
				Try
					'Copie el archivo a una nueva carpeta, sobrescribiendo el archivo existente.
					Dim rutaDestino As String = Dms.ObtenerCarpeta(Cl_VariablesGlobales.RutaDocumentos, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True) & "\" & Forma.OpenFileDialog1.SafeFileName
					My.Computer.FileSystem.CopyFile(
				Forma.OpenFileDialog1.FileName,
				rutaDestino,
				Microsoft.VisualBasic.FileIO.UIOption.AllDialogs,
				Microsoft.VisualBasic.FileIO.UICancelOption.DoNothing)

					Archivo = rutaDestino
				Catch ex As Exception
					Archivo = Dms.ObtenerCarpeta(Cl_VariablesGlobales.RutaDocumentos, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True) & "\" & Forma.OpenFileDialog1.SafeFileName
				End Try

			End With
		Catch ex As Exception

		End Try
		Return Archivo
	End Function
	''' <summary>
	''' Convierte una imagen que esta en una ruta fisica a Byte
	''' </summary>
	''' <param name="Foto">imagen fisica</param>
	''' <returns>Arreglo de Byte</returns>
	''' <remarks></remarks>
	Shared Function Imagen_Bytes(ByVal Foto As Image) As Byte()
		Try
			If Not Foto Is Nothing Then
				Dim Codi As New MemoryStream
				Foto.Save(Codi, Imaging.ImageFormat.Jpeg)
				Return Codi.GetBuffer
			Else
				Return Nothing
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Function
	''' <summary>
	''' Convertir un byte[] en una imagen
	''' </summary>
	''' <param name="Foto">byte[]</param>
	''' <returns>imagen</returns>
	''' <remarks></remarks>
	Shared Function Bytes_Imagen(ByVal Foto As Byte()) As Image
		Try
			If Not Foto Is Nothing Then
				Dim Codi As New MemoryStream(Foto)
				Dim resultado As Image = Image.FromStream(Codi)
				Return resultado
			Else
				Return Nothing
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Function




	Public Function EliminaDetDoc(ByVal PTransaccion As String, ByVal PDocumento As Long) As Boolean
		Dim Strsql As String

		Try

			EliminaDetDoc = False
			Strsql = "delete  Top (1) from TblDetalleDocumentos" & vbCrLf
			Strsql += "where IntId in (select top 1 IntId from TblDetalleDocumentos "
			Strsql += "Inner Join TblProductos on TblProductos.StrIdProducto=TblDetalleDocumentos.StrProducto" & vbCrLf
			Strsql += "Inner Join TblClases on TblProductos.StrClase=TblClases.StrIdClase" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And inttransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "And intdocumento = " & PDocumento & vbCrLf
			Strsql += "And TblClases.StrIdClase = " & Cl_VariablesGlobales.StrClase & vbCrLf
			Strsql += "order by IntId desc)"
			If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
				EliminaDetDoc = True
			End If

		Catch ex As Exception
			Throw ex
		End Try
	End Function



	Public Sub LoadObjetos(ByRef DocumentoG As TblDocumentos, ByRef TransaccionG As TblTransacciones)
		Try
			'se valida el estado del usaurio para saber si se continua con el proceso
			If Cl_Versiones.VerificarEstadoUsuario(Cl_VariablesGlobales.FormaPpal, "MDocumentos") Then


				'obtiene la información de la transacción
				Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Forma.TblTransaccion.TxtClave.Text)

				'convierte el DataTable al objeto
				TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

				DocumentoG.IntEmpresa = Cl_VariablesGlobales.EmpresaActual
				DocumentoG.IntTransaccion = Forma.TblTransaccion.TxtClave.Text
				DocumentoG.IntDocumento = If(Forma.TxtDocumento.Text = "", 0, Convert.ToDouble(Forma.TxtDocumento.Text))
				DocumentoG.IntAno = Cl_VariablesGlobales.AgnoActual
				DocumentoG.IntPeriodo = Cl_VariablesGlobales.PeriodoActual

				DocumentoG.IntAnoCartera = Cl_VariablesGlobales.AgnoActual
				DocumentoG.IntPeriodoCartera = Cl_VariablesGlobales.PeriodoActual

				DocumentoG.DatFecha = Forma.DatFecha.EditValue
				'Forma.DocumentoG.Vencimiento = If(Forma.DatVence.EditValue Is Nothing, Forma.DatFecha.EditValue, Forma.DatVence.EditValue)
				'Forma.DocumentoG.Vencimiento = If(Forma.DatVence.EditValue Is Nothing, Forma.DatVence.EditValue, Date.MinValue)
				DocumentoG.DatVencimiento = If(IsDate(Forma.DatVence.EditValue), Forma.DatVence.EditValue, Date.Now)
				DocumentoG.StrTercero = Forma.TblTercero.TxtClave.Text
				DocumentoG.IntVinculado = Forma.TblDependencia1.TxtClave.Text
				DocumentoG.StrTerceroAux = 0
				DocumentoG.StrDVendedor = "0"
				DocumentoG.StrTransportador = 0
				DocumentoG.IntBodega = Forma.TblBodega.TxtClave.Text
				DocumentoG.IntBodegaDes = Forma.TblBodegaD.TxtClave.Text
				DocumentoG.StrClase = Forma.TblClase.TxtClave.Text
				DocumentoG.StrMoneda = 0
				DocumentoG.StrSucursal = 0
				DocumentoG.StrCCosto = 0
				DocumentoG.StrSubCCosto = 0
				DocumentoG.IntDependenciaAux = 0
				DocumentoG.IntDocRef = If(Forma.DocRef1.Text = "", 0, Forma.DocRef1.Text)
				DocumentoG.StrProductoP = Forma.TblProductoP.TxtClave.Text
				DocumentoG.IntCantidadP = Forma.TxtCantidadProd.EditValue
				DocumentoG.IntBaseP = 100
				DocumentoG.IntCosto1 = 0
				DocumentoG.StrLoteP = Forma.TblLoteP.TxtClave.Text
				DocumentoG.StrTipoEvento = 0
				DocumentoG.StrTranCostos = "0"
				DocumentoG.StrDocCostos = "0"
				DocumentoG.IntTranAux = Forma.TxtTransRef.Text
				DocumentoG.StrLocal = "0"
				DocumentoG.StrReferencia = "0"
				DocumentoG.StrReferencia1 = 0
				DocumentoG.StrReferencia2 = 0
				DocumentoG.StrReferencia3 = 0
				DocumentoG.StrConceptoDocAdicional = 0
				DocumentoG.IntPedido = If(Forma.CboPedido.Text = "", 0, CDbl(Forma.CboPedido.Text))
				DocumentoG.IntPorDescuento = 0
				DocumentoG.StrPlazo = 0
				DocumentoG.StrFormaDePagoDian = 0
				DocumentoG.IntTipoDoc = Cl_FuncionesBD.GetDocumentoCampoDouble(Forma.TblTransaccion.TxtClave.Text, DocumentoG.IntDocumento, "IntTipoDoc")
				DocumentoG.IntCuotas = 1
				DocumentoG.IntIntervaloCuotas = 1
				DocumentoG.IntPuntos = 0
				DocumentoG.DatVencimientoPuntos = If(IsDate(TransaccionG.DatVencePuntos), TransaccionG.DatVencePuntos, Cl_VariablesGlobales.FechaNula)
				DocumentoG.IntCaja = Cl_VariablesGlobales.NroEstacion
				DocumentoG.IntTurno = 0
				DocumentoG.StrParametroDoc = 0
				DocumentoG.IntConceptoNotasDian = 0
				DocumentoG.DatFecha1 = Cl_VariablesGlobales.FechaNula
				DocumentoG.DatFecha2 = Cl_VariablesGlobales.FechaNula
				DocumentoG.DatFecha3 = Cl_VariablesGlobales.FechaNula
				DocumentoG.DatFecha4 = Cl_VariablesGlobales.FechaNula
				'Forma.DocumentoG.Cartera = Forma.ChkCartera.EditValue
				DocumentoG.IntCartera = 1
				DocumentoG.IntTotalesManual = 0
				DocumentoG.IntTotal = If(Forma.TxtTotal.Text = "", 0, CDbl(Forma.TxtTotal.Text))
				DocumentoG.IntRetFte = 0
				DocumentoG.IntRetCree = 0
				DocumentoG.IntRetIva = 0
				DocumentoG.IntRetIca = 0
				DocumentoG.IntValorPar1 = If(Forma.TxtValorPar1.Text = "", 0, CDbl(Forma.TxtValorPar1.Text))
				DocumentoG.IntValorPar2 = If(Forma.TxtValorPar2.Text = "", 0, CDbl(Forma.TxtValorPar2.Text))
				DocumentoG.IntValorPar3 = If(Forma.TxtValorPar3.Text = "", 0, CDbl(Forma.TxtValorPar3.Text))
				DocumentoG.IntValorPar4 = If(Forma.TxtValorPar4.Text = "", 0, CDbl(Forma.TxtValorPar4.Text))
				DocumentoG.IntCostoAgregado = If(Forma.TxtCostoAgregado.Text = "", 0, CDbl(Forma.TxtCostoAgregado.Text))
				DocumentoG.IntNeto = 0
				DocumentoG.IntFletes = 0
				DocumentoG.StrObservaciones = Forma.Observaciones.Text
				DocumentoG.StrUsuarioGra = Cl_VariablesGlobales.Usuario.Usuario
				DocumentoG.StrTipoCartera = Forma.TransaccionG.StrTipoCarteraDef
				DocumentoG.IntBienCubierto = 0
			Else
				Global.System.Windows.Forms.Application.Exit()
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Function ProcesoGrabar(ByRef DocumentoG As Object, ByRef TransaccionG As Object) As Boolean
		Try

			LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)

			Return ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, "0", DocumentoG, TransaccionG, Forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE))

		Catch ex As Exception
			Throw ex
		End Try
	End Function
	Public Function ValidacionGrabar(ByVal PRespuesta As Respuesta, Optional ByVal Imprimir As Boolean = False) As Boolean
		Dim respuesta As Boolean
		Try
			InterfazContable = True
			For Each item As String In PRespuesta.IdRespuesta
				Select Case item

					Case 1

						If Forma.TxtDocumento.Text = 0 Then
							Forma.TxtDocumento.Text = Forma.DocumentoG.IntDocumento
						End If

						Forma.TxtValorPar1.Text = Forma.DocumentoG.IntValorPar1
						Forma.TxtValorPar2.Text = Forma.DocumentoG.IntValorPar2
						Forma.TxtValorPar3.Text = Forma.DocumentoG.IntValorPar3
						Forma.TxtValorPar4.Text = Forma.DocumentoG.IntValorPar4
						respuesta = True
					Case 2

						Cl_FuncionesForms.MensajeCritico("Fecha no pertenece al Periodo")
						Forma.DatFecha.Focus()
						respuesta = False
					Case 3
						Cl_FuncionesForms.MensajeCritico("Fecha del Documento Anterior Superior a Fecha Actual")
						Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(0)
						Forma.DatFecha.Focus()
						respuesta = False
					Case 4
						Cl_FuncionesForms.MensajeCritico("Fecha del Documento diferente a Fecha Actual")
						Forma.DatFecha.Focus()
						respuesta = False
					Case 5
						Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo)
						respuesta = False
					Case 6
						Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva")
						Forma.DatFecha.Focus()
						respuesta = False
					Case 7
						Cl_FuncionesBD.ValidaDocumentoReferencia(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.StrTercero, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.IntDocRef)
						Cl_FuncionesForms.MensajeCritico("Documento Referencia ya existe para este tercero   Nro. " & Cl_FuncionesBD.ValidaDocumentoReferencia(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.StrTercero, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.IntDocRef))
						Forma.DocRef1.Focus()
						respuesta = False


					Case 11
						Cl_FuncionesForms.MensajeCritico("Documento Sobrepasa el Presupuesto")
						EliminaDetDoc(Forma.DocumentoG.IntTransaccion, Forma.TxtDocumento.EditValue)
						LeerDetalle(Forma.DocumentoG.IntTransaccion, Forma.TxtDocumento.EditValue, False)
						ProcesoGrabar(Forma.DocumentoG, Forma.TransaccionG)
						respuesta = False
					Case 12
						If MsgBox("Documento Referencia no Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
							Cl_FuncionesBD.CreaDocumento(0, "", Forma.TxtTransRef.Text, Forma.DocRef1.Text, Forma.DatFecha.EditValue, Forma.DatFecha.EditValue, "1", "0", 0, 0, Forma.TblTercero.TxtClave.Text, 0, Cl_FuncionesBD.GetTerceroCampoString(Forma.TblTercero.TxtClave.Text, "StrVendedor"), 0, "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTransaccionCampoString(Forma.TxtTransRef.Text, "StrBodegaDef"), "0", 0, 1, 1, 1, "", "0", Now.Date, Now.Date, "0", "0", "0", "0", 0, Now.Date, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Now.Date)
							ProcesoGrabar(Forma.DocumentoG, Forma.TransaccionG)
						End If
						respuesta = False
					Case 13
						InterfazContable = False

					Case 18
						Cl_FuncionesForms.MensajeCritico("Este documento ya fue sincronizado a Facturación Electrónica")
						HabilitarBotones(2, False, False)
						respuesta = False
					Case 19

						Cl_FuncionesForms.MensajeCritico(PRespuesta.Mensaje)

					Case 21
						Cl_FuncionesForms.MensajeCritico(PRespuesta.Mensaje)
						Forma.CboPedido.Focus()
						respuesta = False
					Case 22
						Dim mensaje As String
						mensaje = "" &
						Cl_FuncionesForms.MensajeInforma("No se pudo grabar el detalle del documento, acontinuación se recargará el contenido")
						Forma.Documento_TeclaEnter(Forma)
				End Select
			Next

			'Se valida si el documento actual, es un temporal
			If Forma.TransaccionG.IntActualizaConsecutivo = 0 Or (Forma.DocumentoG.IntDocumento <> Cl_VariablesGlobales.NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(Forma.DocumentoG.IntDocumento) = False) Then
				'si la factura tiene impresión entonces se puede ir a cancelar
				If Imprimir = True And Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones") = 0 Then

				End If
			End If
			Return respuesta
		Catch ex As Exception
			Throw ex
		End Try
	End Function

	Public Function SqlDetalleDoc(ByVal Ptransaccion As String, ByVal Pdocumento As Long, Optional ByVal BoolColumnaAdicional As Boolean = False) As String
		Dim StrSql As String

		StrSql = "select IntEmpresa as Empresa" & vbCrLf
		StrSql += ",IntTransaccion as Transaccion" & vbCrLf
		StrSql += ",IntDocumento as Documento" & vbCrLf
		StrSql += ",StrProducto as Producto" & vbCrLf
		StrSql += ",TblProductos.StrDescripcion as Descripcion" & vbCrLf
		Select Case Forma.TransaccionG.IntCampoProdDet
			Case 1
				StrSql += ",TblProductos.StrParam3 as CampoProd" & vbCrLf
			Case Else
				StrSql += ",'0' as CampoProd" & vbCrLf

		End Select

		StrSql += ",TblDetalleDocumentos.StrDescripcion1 as Detalle" & vbCrLf
		StrSql += ",IntGratis as Gratis" & vbCrLf
		StrSql += ",IntBodega as Bodega" & vbCrLf
		StrSql += ",StrLote as Lote" & vbCrLf
		StrSql += ",StrTalla as Talla" & vbCrLf
		StrSql += ",StrColor as Color" & vbCrLf
		StrSql += ",StrUbicacion as Ubicacion" & vbCrLf
		StrSql += ",StrSerie as Serie" & vbCrLf
		StrSql += ",StrSerie1 as  Serie1" & vbCrLf
		StrSql += ",StrSerie2 as  Serie2" & vbCrLf
		StrSql += ",StrSerie3 as  Serie3" & vbCrLf
		StrSql += ",IntDocRefD as  DocRefD" & vbCrLf
		StrSql += ",TblDetalleDocumentos.StrUnidad as Unidad" & vbCrLf
		StrSql += ",IntCantidadDoc as Cantidad" & vbCrLf
		StrSql += ",TblDetalleDocumentos.IntCantidad as CantidadInv" & vbCrLf
		StrSql += ",IntFactor as Factor" & vbCrLf
		StrSql += ",IntValorUnitario as VrUnitario" & vbCrLf
		StrSql += ",IntValorTotal as Valor" & vbCrLf
		StrSql += ",IntPorDescuento as PDes" & vbCrLf
		StrSql += ",IntValorDescuento as VrDes" & vbCrLf
		StrSql += ",IntValorIva as VrIva" & vbCrLf
		StrSql += ",IntValorTotal + (IntValorIva + IntVrImpuesto1) - IntValorDescuento  as Total" & vbCrLf
		StrSql += ",IntValorCosto as VrCosto" & vbCrLf
		StrSql += ",IntVlrBaseImpto as VrBaseImpto" & vbCrLf
		StrSql += ",IntReteFte as ReteFte" & vbCrLf
		StrSql += ",IntSaldoI as SaldoI" & vbCrLf
		StrSql += ",IntVUSaldoI as VUSaldoI" & vbCrLf
		StrSql += ",IntSaldoF as SaldoF" & vbCrLf
		StrSql += ",IntVUSaldoF as VUSaldoF" & vbCrLf
		StrSql += ",DatFecha1 as Fecha1" & vbCrLf
		StrSql += ",DatFecha2 as Fecha2" & vbCrLf
		StrSql += ",IntVrImpuesto1 as VrImpuesto1" & vbCrLf
		StrSql += ",StrSucursal as Sucursal" & vbCrLf
		StrSql += ",StrCCosto as CCosto" & vbCrLf
		StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
		StrSql += ",StrVendedor as Vendedor" & vbCrLf
		StrSql += ",StrTercero as Tercero" & vbCrLf
		StrSql += ",StrVinculado as Dependencia" & vbCrLf
		StrSql += ",StrProducto as ProductoU" & vbCrLf
		StrSql += ",IntBodega as BodegaU" & vbCrLf
		StrSql += ",StrLote as LoteU" & vbCrLf
		StrSql += ",StrTalla as TallaU" & vbCrLf
		StrSql += ",StrColor as ColorU" & vbCrLf
		StrSql += ",StrUbicacion as UbicacionU" & vbCrLf
		StrSql += ",StrSerie as SerieU" & vbCrLf
		StrSql += ",StrSerie1 as Serie1U" & vbCrLf
		StrSql += ",IntBienCubierto as BienCubierto" & vbCrLf

		If BoolColumnaAdicional Then
			StrSql += ",0.0  as CantidadDoc" & vbCrLf
		End If
		StrSql += "From TblDetalleDocumentos " & vbCrLf
		StrSql += "INNER JOIN TblProductos On TblDetalleDocumentos.strProducto = TblProductos.StrIdProducto " & vbCrLf
		StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
		StrSql += "And IntDocumento = " & Pdocumento & vbCrLf
		StrSql += "order by IntId" & vbCrLf

		Return StrSql
	End Function

	Function ReecalculaValorUnitario()
		Dim ProductoDet As String = ""
		Dim IntCantidad As Double
		Dim Porcentaje As Double
		Dim VrUnitrarioPv As Double
		Dim VrUnitrarioTotalPv As Double
		Dim VrUnitrarioCostoTotal As Double
		Dim VrUnitrarioCosto As Double
		Dim VrUnit_doc As Double
		Dim VrUnitTot_doc As Double
		Dim VrUnitCosto_doc As Double
		Dim DtDetalleDoc As DataTable
		Dim ProcesoImportacion As Boolean
		Dim Mensaje As String
		Dim filaProducto() As DataRow = Nothing

		Try
			Dim TotalCostos As Double
			Dim TotalFacturaPV As Double
			Dim StrSql As String

			'obtiene la información de la transacción
			Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Forma.TblTransaccion.TxtClave.Text)

			'convierte el DataTable al objeto
			Dim TransaccionG As TblTransacciones = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			'Dependiendo si la tr maneja Impuestos en costos carga el total o el subtotal
			If TransaccionG.IntIvaenCosto Then
				StrSql = "Select sum(InTTotal * TblTransacciones.IntUtilidad) Total " & vbCrLf
			Else
				StrSql = "Select sum(IntSubtotal * TblTransacciones.IntUtilidad) Total " & vbCrLf
			End If
			StrSql += " FROM TblDocumentos " & vbCrLf
			StrSql += " INNER JOIN  TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
			StrSql += "Where tbldocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And TblDocumentos.StrTranCostos = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And TblDocumentos.StrDocCostos = '" & Forma.TxtDocumento.Text & "'" & vbCrLf
			Try
				TotalCostos = Cl_VariablesGlobales.RetornaSql(StrSql)
			Catch ex As Exception
				If ex.Message.Contains("Null") Then
					Cl_FuncionesForms.MensajeInforma("No se ha ingresado compras para la liquidacion.")
					Return False
				Else
					Throw ex
				End If
			End Try


			Try
				'Se obtiene el detalle del documento principal
				DtDetalleDoc = ObtenerValoresDoc(TransaccionG, Forma.TxtDocumento.Text)
			Catch ex As Exception
				If ex.Message.Contains("Boolean") Then
					Return False
				Else
					Throw ex
				End If
			End Try

			ProcesoImportacion = True

			'Cuando el datatable del detalle no tiene nada, es por que se realizará el proceso como desposte.
			If IsNothing(DtDetalleDoc) Then
				ProcesoImportacion = False
			End If

			'Se obtiene el valor total del documento
			If ProcesoImportacion Then
				TotalFacturaPV = Convert.ToDouble(DtDetalleDoc.Compute("SUM(ValorTotal)", String.Empty))
			Else
				TotalFacturaPV = CalcularValorTotalDeventa()
			End If

			'Se valida que el total del documento sea mayor a 0
			If TotalFacturaPV <= 0 Then
				Mensaje = "No se pudo realizar el proceso." & vbCrLf & vbCrLf & "Por favor, verifique que el Precio 1 de los productos y la cantidad ingresada en el documento sean diferentes de 0."
				Cl_FuncionesForms.MensajeCritico(Mensaje)
				Return False
			End If

			''se hace el recorrido del detalle para hallar la proporcion y actualizar el valor del detalle del documento
			Dim j As Integer
			For j = 0 To Forma.DgrDetalle.GridView1.RowCount - 1
				Forma.DgrDetalle.GridView1.FocusedRowHandle = j
				With Forma.DgrDetalle.GridView1
					Try
						ProductoDet = .GetRowCellValue(.FocusedRowHandle, "Producto")
					Catch ex As Exception

					End Try

					If ProcesoImportacion Then
						filaProducto = DtDetalleDoc.Select("Producto = '" & ProductoDet & "'")

						VrUnitrarioPv = filaProducto(0)("VrUnitario")
					Else
						VrUnitrarioPv = Cl_FuncionesBD.GetProductoCampoDouble(ProductoDet, "IntPrecio1")
					End If

					''Se validad que el precio 1 del producto sea mayor a 0
					'If VrUnitrarioPv <= 0 Then
					'	Mensaje = "Proceso detenido." & vbCrLf & vbCrLf & "Por favor, verifique el precio 1 para el producto " & ProductoDet & " (Registro " & j + 1 & ")"
					'	Cl_FuncionesForms.MensajeCritico(Mensaje)
					'	Return False
					'End If

					Try

						Dim Cant As Double = .GetRowCellValue(.FocusedRowHandle, "Cantidad")
						IntCantidad = Cant * (1 - (Forma.TransaccionG.IntFactorFactor / 100))

					Catch ex As Exception
						IntCantidad = 0
					End Try

					'Se validad que la cantidad sea mayor a 0
					If IntCantidad <= 0 Then
						Mensaje = "Proceso detenido." & vbCrLf & vbCrLf & "Por favor, verifique la cantidad ingresada para el producto " & ProductoDet & " (Registro " & j + 1 & ")"
						Cl_FuncionesForms.MensajeCritico(Mensaje)
						Return False
					End If

					'se calcula  el calor unitario total
					VrUnitrarioTotalPv = IntCantidad * VrUnitrarioPv

					'se calcula el porcentaje sobre el total
					Porcentaje = (VrUnitrarioTotalPv) / TotalFacturaPV

					'se calcula el costo totral del item
					VrUnitrarioCostoTotal = TotalCostos * Porcentaje

					'se calcula el valor unitario
					VrUnitrarioCosto = VrUnitrarioCostoTotal / IntCantidad

					'Se obtiene el valor unitario y valor actual del producto en el documento
					If ProcesoImportacion = True Then

						VrUnit_doc = filaProducto(0)("VrUnitario")
						VrUnitTot_doc = filaProducto(0)("ValorTotal")
						VrUnitCosto_doc = filaProducto(0)("ValorCosto")
					Else
						VrUnit_doc = 0
						VrUnitTot_doc = 0
						VrUnitCosto_doc = 0
					End If

					'Costeo: 1 - Valor Documento, 3 - Valor Costo 
					If TransaccionG.IntTipoCosteo = 3 Then
						.SetRowCellValue(.FocusedRowHandle, "VrCosto", VrUnitrarioCosto + VrUnitCosto_doc)
					Else
						.SetRowCellValue(.FocusedRowHandle, "VrUnitario", VrUnitrarioCosto + VrUnit_doc)
						.SetRowCellValue(.FocusedRowHandle, "Valor", VrUnitrarioCostoTotal + VrUnitTot_doc)
					End If

					'se asigna a la serie 2 la cantida con la que realizo el proceso de prorateo del costo
					.SetRowCellValue(.FocusedRowHandle, "Serie2", IntCantidad)
					'se asigna el porcentaje en la casilla serie3 para que se tenga este valor informativo
					Dim Serie3p As Double
					Serie3p = Decimal.Round(Porcentaje * 100, 2, MidpointRounding.AwayFromZero)
					.SetRowCellValue(.FocusedRowHandle, "Serie3", Serie3p)

				End With

			Next
			'se envia a la funcion de recalcular valores
			CalculaValores()
			Return True
		Catch ex As Exception
			Throw ex
		End Try


	End Function

	Function CalcularValorTotalDeventa() As Double
		Dim TotalFactura As Double
		Dim StrSql As String

		Try
			StrSql = " Select sum((IntCantidadDoc* (1 - (t.IntFactorFactor / 100)) * IntPrecio1 ))  "
			StrSql += "From TblDetalleDocumentos " & vbCrLf
			StrSql += "INNER JOIN TblProductos On TblDetalleDocumentos.strProducto = TblProductos.StrIdProducto " & vbCrLf
			StrSql += " inner join TblTransacciones t on TblDetalleDocumentos.IntEmpresa = t.IntEmpresa and TblDetalleDocumentos.IntTransaccion =t.IntIdTransaccion " & vbCrLf
			StrSql += "Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf

			TotalFactura = Cl_VariablesGlobales.RetornaSql(StrSql)

		Catch ex As Exception

		End Try

		Return TotalFactura
	End Function
	'''<Summary>
	'''Obtiene los item del detalle de los documentos que se pasan como parametro.
	'''</Summary>
	'''<param name = "DtDocumentos" >DataTable que contiene los documentos y la transacciones que se quieren consultar</param>
	'''<param name = "Tipo" >Tipo de consulta a realizar: 0 para suma de costos - 1 para resta de costos</param>
	'''<returns>DataTable con los Items del detalle</returns>
	'''<remarks>
	'''	Esta función realiza una consulta SQL para obtener los detalles de documentos según los parámetros proporcionados.
	'''</remarks>
	Function GetDetalleDocumentos(ByVal DtDocumentos As DataTable, ByVal Tipo As Integer)
		Dim StrSql As String
		Dim columnasAConservar As New List(Of String) From {"Tr", "Doc"}
		Dim DtDocsTr As DataTable
		Dim DecimalesVal As String
		Dim DecimalesCant As String

		Try
			DtDocsTr = DtDocumentos.Copy

			'Se deja el dt solo con la columna Tr y Doc
			For i As Integer = DtDocsTr.Columns.Count - 1 To 0 Step -1
				If Not columnasAConservar.Contains(DtDocsTr.Columns(i).ColumnName) Then
					DtDocsTr.Columns.RemoveAt(i)
				End If
			Next

			' Crear listas para almacenar los valores de Tr y Doc
			Dim ListaTransacciones As New List(Of String)()
			Dim ListaDocumentos As New List(Of String)()

			' Se asignan los valores de Tr y Doc a la respectiva lista
			For Each row As DataRow In DtDocsTr.Rows
				ListaTransacciones.Add(row("Tr").ToString())
				ListaDocumentos.Add(row("Doc").ToString())
			Next

			Dim TrValues As String = String.Join(",", ListaTransacciones)
			Dim DocValues As String = String.Join(",", ListaDocumentos)

			DecimalesVal = Cl_VariablesGlobales.FormatoValorD
			DecimalesCant = Cl_VariablesGlobales.FormatoCantidad

			StrSql = "SELECT ROW_NUMBER() OVER(PARTITION BY IntTransaccion, IntDocumento ORDER BY IntDocumento) AS 'Nº Reg'" & vbCrLf
			StrSql += ",IntDocumento AS Doc" & vbCrLf
			StrSql += ",StrProducto AS Producto " & vbCrLf
			StrSql += ",FORMAT(IntCantidadDoc, '" & DecimalesCant & "') AS Cantidad" & vbCrLf
			StrSql += ",StrUnidad AS Unidad" & vbCrLf
			StrSql += ",FORMAT(IntValorUnitario, '" & DecimalesVal & "') AS VrUnitario " & vbCrLf
			StrSql += ",FORMAT(IntValorTotal, '" & DecimalesVal & "') AS VrTotal " & vbCrLf
			StrSql += ",FORMAT(IntValorIva, '" & DecimalesVal & "') AS VrIVa " & vbCrLf
			StrSql += "FROM TblDetalleDocumentos" & vbCrLf
			StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "AND (" & vbCrLf

			' Añadir todas las combinaciones de Tr y Doc
			For i As Integer = 0 To ListaTransacciones.Count - 1
				StrSql += "( IntTransaccion = '" & ListaTransacciones(i) & "' AND IntDocumento = '" & ListaDocumentos(i) & "')"
				If i < ListaTransacciones.Count - 1 Then
					StrSql += " OR " & vbCrLf
				End If
			Next
			StrSql += ")"

			'Dependiendo si es suma o resta retorna el respectivo DataSet
			If Tipo = 0 Then
				Forma.CMDDetSumaCosto = New Cl_EjecutarSQL
				Return Forma.CMDDetSumaCosto.SelectSqlDataSet(StrSql, "TB2").Tables("TB2")
			Else
				Forma.CMDDetRestaCosto = New Cl_EjecutarSQL
				Return Forma.CMDDetRestaCosto.SelectSqlDataSet(StrSql, "TB2").Tables("TB2")
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Function
	''' <summary>
	''' Crea una vista de grid anidando la información del detalle y del documento.
	''' </summary>
	''' <param name="DtDocumentos">DataTable que contiene los documentos.</param>
	''' <param name="DtDetalle">DataTable que contiene los detalles de los documentos.</param>
	''' <param name="IntTipo">Entero que indica el tipo de operación (0 para suma, otro valor para resta).</param>
	''' <returns>El DataTable resultante después de crear las relaciones y vistas correspondientes.</returns>
	''' <exception cref="Exception">Lanza una excepción si ocurre un error durante el proceso.</exception>
	Function CrearVistaGrid(ByVal DtDocumentos As DataTable, ByVal DtDetalle As DataTable, ByVal IntTipo As Integer)

		Dim vistaDocumentos As DataTable = New DataTable
		Dim vistaDetalle As DataTable = New DataTable

		Try
			vistaDocumentos = DtDocumentos.Copy
			vistaDetalle = DtDetalle.Copy

			If IntTipo = 0 Then
				Forma.DataSetDocumentosSuma.Relations.Clear()
				Forma.DataSetDocumentosSuma.Reset()
				Forma.DataSetDocumentosSuma.Tables.Clear()
				Forma.DataSetDocumentosSuma.Tables.Add(vistaDocumentos)
				Forma.DataSetDocumentosSuma.Tables.Add(vistaDetalle)

				Try
					Dim ClavePrimaria As DataColumn = Forma.DataSetDocumentosSuma.Tables("TB1").Columns("Doc")
					Dim ClaveForanea As DataColumn = Forma.DataSetDocumentosSuma.Tables("TB2").Columns("Doc")
					Dim relacion As DataRelation = Forma.DataSetDocumentosSuma.Relations.Add("Detalle Documentos", ClavePrimaria, ClaveForanea)
				Catch ex As Exception
					Dim mensaje = ex.Message
				End Try

				Return Forma.DataSetDocumentosSuma.Tables("TB1")
			Else
				Forma.DataSetDocumentosResta.Relations.Clear()
				Forma.DataSetDocumentosResta.Reset()
				Forma.DataSetDocumentosResta.Tables.Clear()
				Forma.DataSetDocumentosResta.Tables.Add(vistaDocumentos)
				Forma.DataSetDocumentosResta.Tables.Add(vistaDetalle)

				Try
					Dim ClavePrimaria As DataColumn = Forma.DataSetDocumentosResta.Tables("TB1").Columns("Doc")
					Dim ClaveForanea As DataColumn = Forma.DataSetDocumentosResta.Tables("TB2").Columns("Doc")
					Forma.DataSetDocumentosResta.Relations.Add("", ClavePrimaria, ClaveForanea)
				Catch ex As Exception
					Dim mensaje = ex.Message
				End Try

				Return Forma.DataSetDocumentosResta.Tables("TB1")
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Function
	''' <summary>
	''' Obtiene los valores del detalle del documento principal.
	''' </summary>
	''' <param name="TransaccionAuxG">Objeto de tipo TblTransacciones que conrresponde a la transacción auxiliar.</param>
	''' <param name="DocumentoAuxiliar">Numero del documento auxiliar.</param>
	''' <returns>Devuelve un DataTable con los detalles del documento principal.</returns>
	''' <exception cref="Exception">Lanza una excepción si ocurre un error durante la ejecución.</exception>
	Function ObtenerValoresDoc(ByVal TransaccionAuxG As TblTransacciones, ByVal DocumentoAuxiliar As String)
		Dim TrPrincipal As String
		Dim Strsql As String
		Dim CodigoISOMoneda As String
		Dim ValorMoneda As Double
		Dim cmd As New Cl_EjecutarSQL
		Dim TransaccionPpalG As TblTransacciones = Nothing
		Dim DocumentoPpalG As TblDocumentos = Nothing
		Dim DTDetalleDoc As DataTable = Nothing

		Try
			'Se obtiene la transacción principal
			Strsql = "SELECT TOP 1 IntIdTransaccion FROM TblTransacciones" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND IntTransaccionGenDocumento = '" & TransaccionAuxG.IntIdTransaccion & "'" & vbCrLf

			TrPrincipal = Cl_VariablesGlobales.RetornaSql(Strsql, True)

			'Se valida que si exista una tr Ppal
			If IsNothing(TrPrincipal) Then
				Return DTDetalleDoc
			End If

			'Se valida que el documento ppal exista
			If Cl_FuncionesBD.ValidaDocumento(TrPrincipal, Forma.TxtDocumento.Text) = False Then
				Return DTDetalleDoc
			End If

			'Se crea el objeto de la tr ppal y el Doc Principal
			Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransaccionPpalG, DocumentoPpalG, TrPrincipal, Forma.TxtDocumento.Text)

			'Se valida si la tr Ppal Genera Documento Auxiliar
			If TransaccionPpalG.IntGenDocumento = False Then
				Return DTDetalleDoc
			End If

			'Se valida que el tercero sea el mismo en el Doc ppal y el auxiliar
			If Forma.TblTercero.TxtClave.Text <> DocumentoPpalG.StrTercero Then
				Return DTDetalleDoc
			End If

			'Se valida que la fecha sea el mismo en el Doc ppal y el auxiliar
			If Forma.DatFecha.Text <> DocumentoPpalG.DatFecha.ToString(Fecha.formato_fecha_hginet) Then
				Return DTDetalleDoc
			End If

			CodigoISOMoneda = Cl_FuncionesBD.GetCampoTablaString("TblMonedas", "StrCodigoMonedaIso", "WHERE StrIdMoneda = '" & DocumentoPpalG.StrMoneda & "'").ToLower()

			'Se obtiene el valor de la moneda cuando es diferente a COP
			If DocumentoPpalG.StrMoneda <> "0" And DocumentoPpalG.StrMoneda <> "01" And CodigoISOMoneda <> "cop" Then
				ValorMoneda = Cl_FuncionesBD.GetMonedaCambio(DocumentoPpalG.StrMoneda, DocumentoPpalG.DatFecha.Date, False, True)

				If ValorMoneda = 0 Then
					Return False
				End If
			Else
				ValorMoneda = 1
			End If

			Strsql = "SELECT IntTransaccion AS Transaccion" & vbCrLf
			Strsql += ",IntDocumento AS Documento" & vbCrLf
			Strsql += ",StrProducto AS Producto" & vbCrLf
			Strsql += ",IntValorUnitario * " & ValorMoneda & " AS VrUnitario" & vbCrLf
			Strsql += ",IntValorTotal * " & ValorMoneda & " AS ValorTotal " & vbCrLf
			Strsql += ",IntValorCosto * " & ValorMoneda & " AS ValorCosto" & vbCrLf
			Strsql += "FROM TblDetalleDocumentos" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND IntTransaccion = '" & TrPrincipal & "'" & vbCrLf
			Strsql += "AND IntDocumento = '" & Forma.TxtDocumento.Text & "'" & vbCrLf
			Strsql += "ORDER BY IntId" & vbCrLf

			DTDetalleDoc = cmd.SelectSql(Strsql)
			Return DTDetalleDoc
		Catch ex As Exception
			Throw ex
		End Try
	End Function



End Class
