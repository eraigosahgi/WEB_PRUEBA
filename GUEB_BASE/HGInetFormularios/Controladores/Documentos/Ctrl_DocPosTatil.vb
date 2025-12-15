Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports System.IO
Imports System.Threading
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.ComponentModel
Imports System.Math
Imports System.Windows.Forms
Imports System.Drawing
Imports HGInetControladores
Imports DevExpress.Utils
Imports System.Linq
Imports ConexionDatosHGInet
Imports HGIFe

''' <summary>
''' Clase general controladora del punto de venta.
''' </summary>
''' <remarks></remarks>
Public Class Ctrl_DocPosTatil

#Region "Variables de Clase"
	Public forma As FrmDocPosTatil


	Public ControlesActivar(8) As Cl_Versiones.ControlesHgi
	Dim ControlActivarPago(0) As Cl_Versiones.ControlesHgi
	Dim ControlActivarComanda(0) As Cl_Versiones.ControlesHgi
	Dim ControlActivarAbrirCajon(0) As Cl_Versiones.ControlesHgi
	Public LectorDoc As BindingSource
	Public CmdDoc As Cl_EjecutarSQL
	Public CmdDet As Cl_EjecutarSQL
	Public CmdImagen As Cl_EjecutarSQL
	Public CmdLinea As Cl_EjecutarSQL
	Public CmdGrupo As Cl_EjecutarSQL
	'Dim Informe2 As New Cl_Informes
	Dim IntPorcentaje As Double
	Dim FuncionesBd As New Cl_FuncionesBD(forma)

	Public MbytIncrementaSerie As Byte
	Public GIntActualizaConsecutivo As Byte
	Public GBolIvaIncluido As Boolean
	Dim MBytPedido As Byte
	Dim MbytManejaSerie As Byte
	Dim MbytManejaDocRefD As Byte
	Dim MbytManejaSerie1 As Byte
	Public MBytPuntodeVenta As Byte
	Dim MBytCapturaEncabezado As Byte
	Dim MBytCapturaFormaPago As Byte
	Dim MBytReversaCartera As Byte
	Dim MBytValidaDiasCartera As Byte
	Dim MBytTerceroRfcia As Byte
	Dim MBytProductoP As Byte
	Dim MBytMenudeo As Byte
	Dim MbytValidaDocRef As Byte
	Dim MBytControlRangos As Byte
	Dim MBytManejaFactor As Byte
	Dim StrFactorTexto As String
	Public NoCantidadFactor As Byte
	Dim MIntFactorFactor As Single
	Dim MBytManejaEvento As Byte
	Public IntValorUnitarioTr As Byte
	Dim MIntEstadoDcto As Integer
	Dim MIntAvisoRango As Integer
	Dim MIntAvisoRangoDias As Integer
	Dim MIntRangoInicial As Long
	Dim MIntRangoFinal As Long
	Dim MDatRangoFechaVence As Date
	Dim MintRegistro As Integer
	Public MBytManejaEnsamble As Byte
	'Public MbytGenDocumentoCar1 As Byte
	Dim MbytCausacion As Byte
	Dim MintPrecio As Double
	Dim GBytImpresionLote As Byte
	Dim MintEstado As Integer
	Dim GintImprimio As Integer
	Dim IntGridDetalle As Integer
	Dim IntMostrar As Integer
	Public MintTipoTransaccion As Integer
	'Dim MintCosteoTransaccion As Integer
	Dim DBytCapturaDescuento As Byte
	Dim DBytCapturaPorDescuento As Byte
	Dim GintCapturaCosto As Byte
	'Dim GintBodegaXTercero As Byte
	'Dim GintBodegaTXTercero As Byte
	Dim GintTotalesManual As Byte
	Public MintControlExistencias As Integer
	Public MintValidaCosto As Integer
	Public MintValidaCantidad As Integer
	'Dim StrCampoMontoEscrito As String
	Dim GBytAbreCaja As Byte
	Dim GBytCortaPapel As Byte
	Dim GintActualizaIvaIncluido As Byte
	Public GintAsumeCantidadUno As Byte
	Public GintSignoCantidad As Integer
	Dim GintRechazaPrecioCero As Byte = 1
	Dim GintMuestraCosto As Byte
	Dim GintMuestraFecha1 As Byte
	Dim GintMuestraFecha2 As Byte
	Dim MBytGeneraDocumentoAuxiliar As Byte
	Dim GintIncluyeProductoEnsamble As Byte
	Dim GintFleteNoBases As Byte
	'Dim GintCapturaTemporal As Byte
	Dim GintPuntos As Byte
	Dim GintPuntosX1000 As Integer
	Dim GintImpuesto1 As Byte
	Public AsignaFactor As Byte

	Dim GintBodegaAux As Byte
	Dim GintDocumentoAuxTerceroAux As Byte
	Public GintValidaPrecio As Byte
	Public GintValidaPrecioMaximo As Byte

	Dim GintMuestraTexto1 As Byte
	Dim GStrCampoTexto1 As String
	'Dim GintArrTexto1 As Integer
	'Dim GintIzqTexto1 As Integer
	'Dim GintAnchoTexto1 As Integer
	'Dim GintLineasXpagina As Integer
	'Public GintDescuentoCompuesto As Byte
	Public GintCapturaTotal As Byte
	Public GintAjuste As Byte
	'Dim GintMuestraCantidad1 As Byte
	Dim GIntMuestraDocumento As Byte
	Dim GBytManejaFechas As Byte
	Dim GBytTipoEvento As Byte
	Public GBytMoneda As Byte
	Dim GbytSucursalDeta As Byte
	Dim GbytCCostoDet As Byte
	Dim GbytSubCCostoDet As Byte
	Dim GbytBodegaDet As Byte
	Dim GbytVendedorDet As Byte
	Dim GbytTerceroDet As Byte
	Dim BytVinculadoDet As Byte
	Dim BytMuestraExistencias As Byte
	Dim GbytImpuesto1 As Byte
	Dim GbytImpuesto2 As Byte
	Dim GbytDecimalesTr As Byte
	Dim GbytCuotasEnDocBorrar As Byte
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
	Dim GBytManMoneda1 As Byte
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

	Dim GBytCostoAgregado As Byte
	Public GBytControlFechaLote As Byte
	Public GBytMensajeMaximo As Byte
	Public GBytMensajeMinimo As Byte
	Dim GBytBloqueoFecha As Byte
	Dim StrBodegaDef As String
	Dim StrTerceroDef As String

	Dim GintSaldosXlote As Byte
	Dim MbytBodega As Byte
	Dim MbytVendedor As Byte
	Public MbytVendedorUsr As Byte
	Public GBytDescuento As Byte
	Dim MbytDescuentoFin As Byte
	Dim MbytDependencia As Byte
	Dim MbytManejaCuotas As Byte
	Dim MbytPermiteAjuste As Byte
	Dim MbytPermitePago As Byte
	Dim GbytManReferencia As Byte
	Dim GbytManReferencia1 As Byte
	Dim GbytManReferencia2 As Byte
	Dim GbytManReferencia3 As Byte
	Dim MbytManejaDocRef As Byte
	Dim BolExiste As Boolean
	'Public VIntPdes As Double
	Public BolCuotas As Boolean
	Public StrTransaccion As String
	'Public StrSerie1A As String




	Dim NumF As Byte = 0
	Public Reporte(NumF) As InformeDocumentosHgi
	Public SubReporteDetalleDoc(NumF) As SubInformeDetalleDoc
	Public SubReporteAnexo(NumF) As SubInformeCartera
	Public Reporte2 As InformeDocumentosHgi
	Public SubReporteDetalleDoc2 As SubInformeDetalleDoc
	Public ImprimeAnexo(NumF) As Boolean
	Public Agrupa(NumF) As Byte
	Public AgrupaDetalle(NumF) As Boolean
	Public ActualizaVal(NumF) As Byte
	Public Destino(NumF) As Integer
	Public Destino2 As Integer
	Public SeparaDoc(NumF) As Boolean
	Public IntFormato As Integer
	Public IntFormato2 As Integer
	Public SolicitarImp(NumF) As Boolean
	Public IntTipoFormato(NumF) As Integer
	Public GrupoDetalle(NumF) As Boolean
	Public trd(NumF) As Thread
	Public trd2 As Thread
	Public FormatoCargado(NumF) As Boolean
	Public NroRegDocumentos(NumF) As Integer
	Public StrCaja As String = String.Empty
	Public Intturno As Integer = 0
	Public IntNumDocumento As Integer = 0
	Public Shared trdEnsamble As Thread
	Dim PProductoAnt As String
	Dim xGintCarteraXTipo As Byte
	Dim EstadoTr As Byte
	Dim InactivoBtnDian As Boolean
	Public dimProductTableAdapter1 As System.Data.OleDb.OleDbDataAdapter = New System.Data.OleDb.OleDbDataAdapter()
	Public DtSet As System.Data.DataSet = New DataSet()
	Public ValidaDiaSinIva As Boolean
#End Region

#Region "Procedimientos de Operaciones"

	''' <summary>
	''' Constructor
	''' </summary>
	''' <param name="form"></param>
	''' <remarks></remarks>
	Public Sub New(ByVal form As FrmDocPosTatil)
		forma = form
		CmdDet = New Cl_EjecutarSQL()
	End Sub

	''' <summary>
	''' Load del Formulario Ppal forma
	''' </summary>
	''' <remarks></remarks>
	Public Sub LoadFormulario()
		Try
			forma.BtnTransaccion.Focus()

			HabilitarBotones(1, False)
			forma.CmdSalir.Enabled = True

			ControlesActivar(0).pcontrol = forma.CmdGrabar
			ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar
			ControlesActivar(1).pcontrol = forma.CmdRegresar
			ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Editar
			ControlesActivar(2).pcontrol = forma.CmdImprimir
			ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Imprimir
			ControlesActivar(3).pcontrol = forma.HgiPrefactura
			ControlesActivar(3).popcion = Cl_Versiones.AccionFrm.Imprimir
			ControlesActivar(4).pcontrol = forma.CmdEliminar1
			ControlesActivar(4).popcion = Cl_Versiones.AccionFrm.Eliminar
			ControlesActivar(5).pcontrol = forma.CmdAnular
			ControlesActivar(5).popcion = Cl_Versiones.AccionFrm.Anular
			'ControlesActivar(6).pcontrol = forma.CmdPago
			'ControlesActivar(6).popcion = Cl_Versiones.AccionFrm.Editar
			'ControlesActivar(7).pcontrol = forma.CmdAbrirCajon
			'ControlesActivar(7).popcion = Cl_Versiones.AccionFrm.Editar
			ControlesActivar(6).pcontrol = forma.CmdEstadoCaja1
			ControlesActivar(6).popcion = Cl_Versiones.AccionFrm.Gestion
			ControlesActivar(7).pcontrol = forma.CmdRetiro
			ControlesActivar(7).popcion = Cl_Versiones.AccionFrm.Gestion
			ControlesActivar(8).pcontrol = forma.CmdCerrarCaja
			ControlesActivar(8).popcion = Cl_Versiones.AccionFrm.Gestion




			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 4
					Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40214")
				Case Else
					Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40214")

			End Select
			'proceso para validar permiso en boton de pagos

			ControlActivarPago(0).pcontrol = forma.CmdPago
			ControlActivarPago(0).popcion = Cl_Versiones.AccionFrm.Consultar
			Cl_Versiones.ActivarOpcionesxForm(ControlActivarPago, "402141")

			'proceso para validar permiso en boton de comanda
			ControlActivarPago(0).pcontrol = forma.CmdComanda
			ControlActivarPago(0).popcion = Cl_Versiones.AccionFrm.Consultar
			Cl_Versiones.ActivarOpcionesxForm(ControlActivarPago, "402142")

			'proceso para validar permiso en boton de abrir cajon
			ControlActivarPago(0).pcontrol = forma.CmdAbrirCajon
			ControlActivarPago(0).popcion = Cl_Versiones.AccionFrm.Consultar
			Cl_Versiones.ActivarOpcionesxForm(ControlActivarPago, "402143")


			'Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "1021")
			'HabilitarCamposDocumento(1, False)
			forma.Location = New Point(0, 0)
			forma.Size = New Size(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height)
			forma.TopMost = False
			forma.TxtDocumento.Text = IntNumDocumento
			forma.DgrDetalle.Enabled = False
			forma.DatFecha.EditValue = Now.Date

			forma.BtnCrearCuenta.Visible = Cl_VariablesGlobales.SeparaCuentaTactil


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	''' <summary>
	''' Valida la transacción y sus campos
	''' </summary>
	''' <remarks></remarks>
	Public Sub ValidaTransaccion()
		Try
			forma.DocumentoG = New ConexionDatosHGInet.TblDocumentos
			forma.TransaccionG = New ConexionDatosHGInet.TblTransacciones

			StrTransaccion = forma.Transaccion

			'obtiene la información de la transacción
			Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", StrTransaccion)
			If Transaccion.Rows.Count = 0 Then
				forma.BtnTransaccion.Focus()
				Cl_FuncionesForms.MensajeCritico("Transaccion invalida")
				Exit Sub
			End If


			'convierte el DataTable al objeto
			forma.TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			StrTransaccion = forma.Transaccion
			'se valida si la transaccion esta en blanco sele asigna cero para que 
			If forma.TxtDocumento.Text = "" Then
				forma.TxtDocumento.Text = 0
			End If

			Cl_FuncionesBD.GetTblTransaccion_TblDocumento(forma.TransaccionG, forma.DocumentoG, forma.Transaccion, forma.TxtDocumento.Text)

			forma.TxtDocumento.Properties.ReadOnly = False
			forma.DatFecha.Enabled = True
			forma.Observaciones.Enabled = True
			MBytPuntodeVenta = forma.TransaccionG.IntPuntoVenta

			If MBytPuntodeVenta = 0 Then
				Cl_FuncionesForms.MensajeCritico("Transaccion No Configurada Para Punto de Venta")
				forma.BtnTransaccion.Focus()
				Exit Sub
			End If




			GBytDescuento = forma.TransaccionG.IntDescuento
			'forma.Vendedor.Enabled = ObjTransaccion.IntVendedor
			forma.LblPorDescuento.Enabled = GBytDescuento
			forma.TxtPorDescuento.Enabled = GBytDescuento
			forma.TxtDescuento.Enabled = forma.TransaccionG.IntDescuento

			MbytIncrementaSerie = forma.TransaccionG.IntIncrementaSerie
			IntValorUnitarioTr = forma.TransaccionG.IntPrecioUnitario
			'MintCosteoTransaccion1 = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intTipoCosteo")
			MintTipoTransaccion = forma.TransaccionG.IntTipoTransaccion
			GIntActualizaConsecutivo = forma.TransaccionG.IntActualizaConsecutivo
			MBytReversaCartera = forma.TransaccionG.IntRevCartera
			MBytPedido = forma.TransaccionG.IntPedido
			Try
				StrBodegaDef = forma.TransaccionG.StrBodegaDef
			Catch ex As Exception
				StrBodegaDef = ""
			End Try
			Try
				StrTerceroDef = forma.TransaccionG.StrTerceroDef
			Catch ex As Exception
				StrTerceroDef = ""
			End Try

			MbytBodega = forma.TransaccionG.IntBodega
			MbytVendedor = forma.TransaccionG.IntVendedor
			MbytVendedorUsr = forma.TransaccionG.IntVendedorUsuario

			MbytDescuentoFin = forma.TransaccionG.IntDescuentoFin
			MbytDependencia = forma.TransaccionG.IntVinculado
			GBolIvaIncluido = forma.TransaccionG.IntIvaIncluido
			GbytImpuesto1 = forma.TransaccionG.IntManImpuesto1
			GbytImpuesto2 = forma.TransaccionG.IntManImpuesto2
			GbytDecimalesTr = forma.TransaccionG.IntDecimalesDet
			MintControlExistencias = forma.TransaccionG.IntControlExistencias
			MintValidaCosto = forma.TransaccionG.IntValidaCosto
			MintValidaCantidad = forma.TransaccionG.IntValidaCantidad
			GintActualizaIvaIncluido = forma.TransaccionG.IntActualizaIvaIncluido


			MBytCapturaEncabezado = forma.TransaccionG.IntCapturaEncabezado
			MBytCapturaFormaPago = forma.TransaccionG.IntFormaPagoCap
			MbytManejaSerie = forma.TransaccionG.IntManSerie
			MbytManejaSerie1 = forma.TransaccionG.IntManSerie1
			MbytManejaDocRefD = forma.TransaccionG.IntManDocRefD
			MBytManejaEvento = forma.TransaccionG.IntManEvento
			MBytManejaFactor = forma.TransaccionG.IntManFactor
			Try
				StrFactorTexto = forma.TransaccionG.StrFactorTexto
			Catch ex As Exception
				StrFactorTexto = ""
			End Try

			NoCantidadFactor = forma.TransaccionG.IntNoCantidadFactor
			MIntFactorFactor = forma.TransaccionG.IntFactorFactor
			MbytManejaCuotas = forma.TransaccionG.IntManCuotas
			MBytControlRangos = forma.TransaccionG.IntControlRangos
			MbytValidaDocRef = forma.TransaccionG.IntValidaDocRef
			MBytMenudeo = forma.TransaccionG.IntManMenudeo
			MbytPermiteAjuste = forma.TransaccionG.IntPermiteAjuste
			MbytPermitePago = forma.TransaccionG.IntPermitePago
			MBytTerceroRfcia = forma.TransaccionG.IntTerceroRfcia
			MBytGeneraDocumentoAuxiliar = forma.TransaccionG.IntGenDocumento
			MBytManejaEnsamble = forma.TransaccionG.IntManEnsamble
			'MbytGenDocumentoCar1 = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intGenDocumentoCar")

			MBytProductoP = forma.TransaccionG.IntProductoProduccion
			GintAsumeCantidadUno = forma.TransaccionG.IntCantidadUno
			GintMuestraCosto = forma.TransaccionG.IntMuestraCosto
			DBytCapturaDescuento = forma.TransaccionG.IntCapturaDescuento
			DBytCapturaPorDescuento = forma.TransaccionG.IntCapPorDescuento
			GintTotalesManual = forma.TransaccionG.IntTotalesManual
			'xGintCarteraXTipo = forma.TransaccionG.intCarteraXTipo")
			GintMuestraFecha1 = forma.TransaccionG.IntFecha1
			GintMuestraFecha2 = forma.TransaccionG.IntFecha2
			'GintCapturaTemporal = forma.TransaccionG.intCapTempo")
			GintCapturaCosto = forma.TransaccionG.IntCapturaCosto
			GbytManReferencia = forma.TransaccionG.IntManReferencia
			GbytManReferencia1 = forma.TransaccionG.IntManReferencia1
			GbytManReferencia2 = forma.TransaccionG.IntManReferencia2
			GbytManReferencia3 = forma.TransaccionG.IntManReferencia3
			'GintBodegaXTercero = forma.TransaccionG.intBodegaXTercero")
			'GintBodegaTXTercero = forma.TransaccionG.intBodegatXTercero")
			GintIncluyeProductoEnsamble = forma.TransaccionG.IntIncluyeProductoEnsamble
			GintFleteNoBases = forma.TransaccionG.IntFleteNoBases
			GintPuntos = forma.TransaccionG.IntManejaPuntos
			GintMuestraTexto1 = forma.TransaccionG.IntMuestraTexto1
			GintImpuesto1 = forma.TransaccionG.IntManImpuesto1
			GintBodegaAux = forma.TransaccionG.IntBodegaAux
			'GintDescuentoCompuesto = forma.TransaccionG.IntDescuentoLinea")
			GintCapturaTotal = forma.TransaccionG.IntCapturaTotal
			GintDocumentoAuxTerceroAux = forma.TransaccionG.IntDocumentoAuxTerceroAux
			GintValidaPrecio = forma.TransaccionG.IntValidaPrecio1
			GintValidaPrecioMaximo = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo") 'forma.TransaccionG.IntValidaPrecioMaximo
			GBytManejaFechas = forma.TransaccionG.IntFechas
			GBytCantidadHoras = forma.TransaccionG.IntCantidadHoras
			GBytBloqueaPrecioMenorCosto = forma.TransaccionG.IntBloqueaPrecioMenorCosto
			GBytListaPreciosMinimo = forma.TransaccionG.IntListaPreciosMinimo
			GBytListaPreciosMaximo = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TransaccionG.IntIdTransaccion, "IntListaPreciosMaximo") 'forma.TransaccionG.IntListaPreciosMaximo
			GBytTipoEvento = forma.TransaccionG.IntTipoEvento
			GBytMoneda = forma.TransaccionG.IntMoneda
			GBytManMoneda1 = forma.TransaccionG.IntManMoneda
			GbytSucursalDeta = forma.TransaccionG.IntSucursalDet
			GbytCCostoDet = forma.TransaccionG.IntCCostoDet
			GbytSubCCostoDet = forma.TransaccionG.IntSubCCostoDet
			GbytVendedorDet = forma.TransaccionG.IntVendedorDet
			GbytTerceroDet = forma.TransaccionG.IntTerceroDet
			BytVinculadoDet = forma.TransaccionG.IntVinculadoDet
			BytMuestraExistencias = forma.TransaccionG.IntMuestraExistencias
			GbytValidaDescuento = forma.TransaccionG.IntValidaPorDescuento
			GbytAlfaRef1 = forma.TransaccionG.IntAlfaRef1
			GbytAlfaRef2 = forma.TransaccionG.IntAlfaRef2
			Gbytalfaref3 = forma.TransaccionG.IntAlfaRef3
			'forma.CmdImportar.visible = forma.TransaccionG.IntImportar")


			GBytValParametro1A = forma.TransaccionG.IntValParametro1
			Try
				GStrValParametro1 = forma.TransaccionG.StrValParametro1
			Catch ex As Exception
				GStrValParametro1 = ""
			End Try

			GIntPorValParametro1A = forma.TransaccionG.IntPorValParametro1
			GBytValParametro2 = forma.TransaccionG.IntValParametro2
			Try
				GStrValParametro2 = forma.TransaccionG.StrValParametro2
			Catch ex As Exception
				GStrValParametro2 = ""
			End Try

			GIntPorValParametro2 = forma.TransaccionG.IntPorValParametro2
			GBytValParametro3 = forma.TransaccionG.IntValParametro3
			Try
				GStrValParametro3 = forma.TransaccionG.StrValParametro3
			Catch ex As Exception
				GStrValParametro3 = ""
			End Try


			GBytValParametro4 = forma.TransaccionG.IntValParametro4
			Try
				GStrValParametro4 = forma.TransaccionG.StrValParametro4
			Catch ex As Exception
				GStrValParametro4 = ""
			End Try

			GIntPorValParametro4 = forma.TransaccionG.IntPorValParametro4

			GBytFletes = forma.TransaccionG.IntFletes
			GBytFleteXCiudad = forma.TransaccionG.IntFleteXCiudad

			GBytCostoAgregado = forma.TransaccionG.IntCostoAgregado
			GBytControlFechaLote = forma.TransaccionG.IntControlFechaLote
			GBytMensajeMaximo = forma.TransaccionG.IntMensajeMAx
			GBytMensajeMinimo = forma.TransaccionG.IntMensajeMin
			GBytBloqueoFecha = forma.TransaccionG.IntBloqueoFecha
			GbytBodegaDet = forma.TransaccionG.IntBodegaDet
			'GbytControlCambios = forma.TransaccionG.intControlCambios")
			GbytDescripcion1 = forma.TransaccionG.IntCargaDescripcion1
			MbytManejaDocRef = forma.TransaccionG.IntDctoRef
			GBytImpresionLote = forma.TransaccionG.IntImpresionLote
			AsignaFactor = forma.TransaccionG.IntAsignaFactor
			EstadoTr = forma.TransaccionG.IntEstado

			If Cl_VariablesGlobales.IdEdicion <= 2 Then
				GintPuntos = 0
			End If


			forma.TxtPuntos.Visible = False
			If GintPuntos > 0 Then
				forma.TxtPuntos.Visible = True
			End If

			forma.LblPuntos.Visible = forma.TxtPuntos.Visible

			'Cargar el consecutivo si lo maneja
			If Cl_VariablesGlobales.ManejoMesas = False Then
				CargaConsecutivo()
			End If



			'Establecer formato de impresion
			NumF = Cl_FuncionesBD.GetFormatosTransaccion(StrTransaccion)

			ReDim Reporte(NumF)
			ReDim SubReporteDetalleDoc(NumF)
			ReDim SubReporteAnexo(NumF)
			ReDim ImprimeAnexo(NumF)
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
			IntFormato = Cl_FuncionesBD.GetTransaccionCampoLong(StrTransaccion, "IntFormatoFactura")
			EstablecerFormato(0)
			EstablecerFormatosTransaccion(1)
			'Establecer formato de impresion prefactura
			'EstablecerFormato2()
			forma.LblImpuesto1.Visible = GbytImpuesto1
			forma.TxtImpuesto1.Visible = GbytImpuesto1

			forma.TxtValorPar1.Enabled = True
			forma.TxtValorPar1.Visible = GBytValParametro1A
			forma.LblValorPar1.Visible = GBytValParametro1A
			forma.LblValorPar1.Text = GStrValParametro1

			If forma.TransaccionG.IntTipoDocumentoElectronico <> 0 And forma.TransaccionG.IntTipoDocumentoElectronico <> 6 Then
				If forma.TransaccionG.IntEstadoFacturaE <> 0 Then
					forma.TransaccionFacturaE = True

				End If
			ElseIf forma.TransaccionFacturaE = True Then
				forma.TransaccionFacturaE = False

			End If


			LeerCategorias()

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' 
	''' </summary>
	''' <param name="POpcion">1: Cargar, 2: Imprimir</param>
	''' <param name="PComanda">false:Boton Imprimir, True:Boton Comanda</param>
	''' <remarks></remarks>
	Public Sub EstablecerFormatosTransaccion(ByVal POpcion As Byte, Optional ByVal PComanda As Boolean = False)
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Strsql As String
		Dim Linea As String
		Try
			Strsql = Cl_FuncionesBD.GetTblFormatosTransaccion(StrTransaccion)
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			Dim J As Integer
			J = 0



			For J = 0 To Lector.Rows.Count - 1
				Try

					IntFormato = Lector.Rows(J)("Formato")
					Linea = Lector.Rows(J)("Linea")
					Select Case POpcion
						Case 1
							EstablecerFormato(J + 1, False)
						Case 2
							Dim PtblLinea As New HgiComboTabla
							Dim StrCond As String
							Dim Registros As Integer
							PtblLinea.TxtClave.Text = Linea

							StrCond = Cl_FuncionesBD.GetCondCombo(PtblLinea, "TblProductos.StrLinea") & vbCrLf
							Registros = Cl_FuncionesBD.GetDetalledocumentosRegistros(StrTransaccion, forma.TxtDocumento.Text, StrCond)
							If Registros > 0 Then
								If PComanda = True Then
									Dim prubas As Object
									prubas = (Lector.Rows.Count - 1) - J
									ImprimirComanda(0, StrCond, 0, StrCond)



								Else
									ImprimirDoc(0, StrCond, 1, 0)
								End If

							End If

					End Select

				Catch ex As Exception

				End Try
			Next J
			'Actualiza los registro con 1 en el detalle
			Cl_FuncionesBD.SetDetalleDocumentoCampoInteger(StrTransaccion, forma.TxtDocumento.Text, "IntImpresion", 1)

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' Establecer formato de impreción
	''' </summary>
	''' <remarks></remarks>
	Public Function EstablecerFormatoImpresion(ByVal NumRep As Byte, Optional ByVal FormatoDestinoRuta As Boolean = True) As Boolean

		Dim Pformato As Byte()
		Dim Pformato2 As Byte()
		Dim Pformato3 As Byte()

		Reporte(NumRep) = New InformeDocumentosHgi
		SubReporteDetalleDoc(NumRep) = New SubInformeDetalleDoc
		SubReporteAnexo(NumRep) = New SubInformeCartera


		Try
			If FormatoDestinoRuta Then
				'Formato 
				IntFormato = Cl_FuncionesBD.GetTransaccionCampoInteger(StrTransaccion, "IntFormatoFactura")
			End If

			If FormatoDestinoRuta Then
				Destino(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
			End If

			'Nro de registros
			Try
				NroRegDocumentos(0) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntNroRegistros")
			Catch ex As Exception
				NroRegDocumentos(0) = 0
			End Try


			'Separa Doc
			SeparaDoc(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")

			'IntImprimeAnexo
			ImprimeAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitImprimeCartera")
			ActualizaVal(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntActualizaValores")
			Agrupa(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntAgrupa")
			AgrupaDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "IntAgrupaDetalle")

			'Informe Ppal
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")
			'Subreporte Detalle
			Pformato2 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato2")


			'Tipode formato
			IntTipoFormato(NumRep) = 1

			'Si se arma el datalle en el grupo
			GrupoDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitDetalleGrupo")

			'Crar memory strem a partir de array de bytes
			Dim Pstrem1 As New MemoryStream(Pformato)
			Dim Pstrem2 As New MemoryStream(Pformato2)
			Reporte(NumRep).LoadLayout(Pstrem1)
			SubReporteDetalleDoc(NumRep).LoadLayout(Pstrem2)


			If ImprimeAnexo(NumRep) Then
				'Subreporte Anexo
				Cl_VariablesGlobales.TipoAnexo(0) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntTipoCartera")
				Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato1")
				Dim Pstrem3 As New MemoryStream(Pformato3)
				SubReporteAnexo(NumRep).LoadLayout(Pstrem3)
			End If


			trd(NumRep).Abort()
		Catch ex As ArgumentNullException
			FormatoCargado(NumRep) = True
		Catch ex As ThreadAbortException
			FormatoCargado(NumRep) = True
		Catch ex As Exception
			If ex.Message = "" Then
				Cl_Funciones.DesplegarError(ex)
			End If
		End Try
	End Function

	''' <summary>
	''' Establecer Formato de impresión en un hilo nuevo
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstablecerFormato(ByVal NumRep As Byte, Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado(NumRep) = False
		trd(NumRep) = New Thread(DirectCast(Function() EstablecerFormatoImpresion(NumRep), ThreadStart))
		trd(NumRep).CurrentCulture = Application.CurrentCulture.Clone
		trd(NumRep).IsBackground = True
		trd(NumRep).Start()
	End Sub


	''' <summary>
	''' Establecer Formato de impresión en un hilo nuevo
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstablecerFormato2(Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado(0) = False
		trd2 = New Thread(AddressOf EstablecerFormatoImpresion2)
		trd(0).CurrentCulture = Application.CurrentCulture.Clone
		trd2.IsBackground = True
		trd2.Start()
	End Sub

	''' <summary>
	''' Establecer formato de impreción
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstablecerFormatoImpresion2(Optional ByVal FormatoDestinoRuta As Boolean = True)

		Dim Pformato As Byte()
		Dim Pformato2 As Byte()

		Reporte2 = New InformeDocumentosHgi
		SubReporteDetalleDoc2 = New SubInformeDetalleDoc

		Try
			If FormatoDestinoRuta Then
				'Formato 
				IntFormato2 = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntFormato2")
			End If

			If FormatoDestinoRuta Then
				Destino2 = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato2, "IntDestino")


			End If

			'Nro de registros
			Try
				NroRegDocumentos(0) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato2, "IntNroRegistros")
			Catch ex As Exception
				NroRegDocumentos(0) = 0
			End Try


			'Separa Doc
			SeparaDoc(0) = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato2, "BitSeparaDoc")


			'Informe Ppal
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato2, "ByteFormato")
			'Subreporte Detalle
			Pformato2 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato2, "ByteFormato2")


			'Tipode formato
			IntTipoFormato(0) = 1

			'Crar memory strem a partir de array de bytes
			Dim Pstrem1 As New MemoryStream(Pformato)
			Dim Pstrem2 As New MemoryStream(Pformato2)
			Reporte2.LoadLayout(Pstrem1)
			SubReporteDetalleDoc2.LoadLayout(Pstrem2)
			trd2.Abort()
		Catch ex As ArgumentNullException
			FormatoCargado(0) = True
		Catch ex As ThreadAbortException
			FormatoCargado(0) = True
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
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
			forma.DgrDetalle.Enabled = VActivar
			'Habilita los diferentes campos del documento segun los permiso
			HabilitarCamposDocumento(2, False)
			'Leer el encabezado y pie del documento
			If LeerEncabezado(PTransaccion, PDocumento, Foco) Then
				forma.Tercero = CmdDoc.ds.Tables("TB1").Rows(0)("Tercero").ToString()
				VActivar = True
				If Cl_FuncionesBD.GetDocumentoCampoInteger(PTransaccion, PDocumento, "Impresiones") > 0 Then
					VActivar = False
				End If

				If Cl_FuncionesBD.ValidaDocumentoPeriodo(PTransaccion, PDocumento, False) = False Then
					VActivar = False
				End If
				If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, False) = False Then
					VActivar = False
				End If
				If EstadoTr = 0 Then
					VActivar = False
				End If


				HabilitarCamposDocumento(2, VActivar)
				LeerDetalle(PTransaccion, PDocumento, Foco)
				forma.Agrego = False
				If Cl_FuncionesBD.ValidaDocumento(PTransaccion, PDocumento) = False Then

					If Foco Then
					Else
						forma.TxtDocumento.SelectAll()
					End If
					'HabilitarDetalle(2, False)
					HabilitarCamposDocumento(2, True)
				End If
			Else
				'    Cl_FuncionesBD.CreaDocumento1(PTransaccionS, PDocumento, PdatFecha, PdatVence, PstrTercero, PstrVinculado, PstrVendedor, 0, PstrReferencia, PstrReferencia2, "0", "0", "0", "0", PintDocRef, 1, PstrTerceroAux, PIntBodega, 1, 0, PStrObservaciones, PStrLocal, PDatFecha1, PDatFecha2, PstrClase, PIntPorDescuento, PDatFeclDescuentoFin, PIntTipoDoc, PintRetFte, PintRetIva, PBytTotalesManual, PIntPorDescuento, PIntFlete, 0)
				forma.CmdGrabar.Enabled = True
			End If

			'Valida si el documento ya se sincronizo a la DIAN y fue rechazado permite su modificaciòn si retorna falso no permite edicion
			If Cl_FuncionesBD.ValidaModificarDocumento(PTransaccion, PDocumento) = False Then
				HabilitarCamposDocumento(2, False)
				forma.CmdDIAN.Enabled = False
				InactivoBtnDian = True
				'se valida si el documento no ha sido impreso para activar boton imprimir
				If Cl_FuncionesBD.GetDocumentoCampoInteger(PTransaccion, forma.TxtDocumento.Text, "Impresiones") = 0 Then

					If forma.CmdImprimir.Tag = True Then
						forma.CmdImprimir.Enabled = True

					End If
				End If
				'
				Dim FacturaE As DataTable = Cl_FuncionesBD.GetTabla("TblFacturaE", PTransaccion, PDocumento)
				If FacturaE.Rows.Count <> 0 Then
					If FacturaE.Rows(0)("IntProceso") = 94 Then
						Cl_FuncionesForms.MensajeInforma("El documento se encuentra en estado pendiente de sincronización a la DIAN")
						forma.CmdDIAN.Enabled = True
					End If
				End If

			Else
				InactivoBtnDian = False
				forma.CmdDIAN.Enabled = True
			End If

			'se valida si ya se inactivo el boton de la Dian para no ingresar
			If InactivoBtnDian = False Then
				'Valida si la transaccion genera documento auxiliar
				If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntGenDocumento") Then
					'se valida si es de factura electronica y ya se sincronizo a la DIAN 
					Dim TransaccionAux As String = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion, "IntTransaccionGenDocumento")

					'Valida si el documento ya se sincronizo a la DIAN y fue rechazado permite su modificaciòn
					If Cl_FuncionesBD.ValidaModificarDocumento(TransaccionAux, PDocumento) = False Then
						HabilitarCamposDocumento(2, False)
						forma.CmdDIAN.Enabled = False
					Else
						forma.CmdDIAN.Enabled = True

					End If

				End If
			End If

			'se valida si la opcion de exclusion de iva estaactiva
			If forma.ChkExcentoIVa.Checked Then
				'se valdia si las fechas estan dentro de los dias sin iva
				If Cl_FuncionesBD.GetDiasSinIva(forma.DatFecha.Text) Then
					ValidaDiaSinIva = True
				Else
					ValidaDiaSinIva = False
				End If
			Else
				ValidaDiaSinIva = False
			End If


		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' Lee el encabezado del Documento.
	''' </summary>
	''' <param name="Ptransaccion">transaccion</param>
	''' <param name="Pdocumento">documento </param>
	''' <param name="Foco">foco</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function LeerEncabezado(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Foco As Boolean) As Boolean

		Dim StrSql As String
		If forma.Transaccion = "" Then
			Exit Function
		End If
		Try
			StrSql = "Select IntEmpresa As Empresa"
			StrSql += ",IntTransaccion As Transaccion"
			StrSql += ",IntDocumento As Documento"
			StrSql += ",IntAno As Ano"
			StrSql += ",IntPeriodo As Periodo"
			StrSql += ",DatFecha As Fecha"
			StrSql += ",DatVencimiento As Vence"
			StrSql += ",StrTercero As Tercero"
			StrSql += ",IntCartera As Cartera"
			StrSql += ",IntValor As Valor"
			StrSql += ",IntIva As Iva"
			StrSql += ",IntVrimpuesto1 As Impuesto1"
			StrSql += ",IntDDescuento As Descuento "
			StrSql += ",InTTotal  As Total"
			StrSql += ",StrDVendedor As Vendedor"
			StrSql += ",StrObservaciones As Observaciones"
			StrSql += ",IntRetFte As RetFte "
			StrSql += ",IntRetCree As RetCree"
			StrSql += ",IntRetIva As RetIva"
			StrSql += ",IntRetIca As RetIca"
			StrSql += ",IntNeto As Neto"
			'StrSql += ",StrReferencia As Referencia"
			StrSql += ",StrPlazo As Plazo"
			StrSql += ",IntTranAux As TranAux "
			StrSql += ",IntDocRef As DocRef"
			StrSql += ",IntBodegaDes As BodegaT"
			StrSql += ",IntBodega As Bodega"
			StrSql += ",IntSubtotal As Subtotal"
			StrSql += ",IntPedido As Pedido"
			StrSql += ",IntVinculado As Vinculado"
			StrSql += ",IntPorDescuento As PorDescuento"
			StrSql += ",IntPorDescuentoFin As PorDescuentoFin "
			StrSql += ",IntValDescuentoFin  As ValDescuentoFin"
			'StrSql += ",DatFeclDescuentoFin As FechaDescuentoFin"
			StrSql += ",IntCuotas As Cuotas"
			StrSql += ",IntCaja As Caja"
			StrSql += ",IntTurno As Turno"
			'StrSql += ",StrClase As Clase "
			'StrSql += ",StrTerceroAux As TerceroAux"
			StrSql += ",IntCostoAgregado As CostoAgregado"
			StrSql += ",StrSucursal As Sucursal"
			StrSql += ",StrCCosto As CCosto"
			StrSql += ",StrSubCCosto As SubCCosto"
			StrSql += ",DatFecha1 As Fecha1"
			StrSql += ",DatFecha2 As Fecha2"
			StrSql += ",DatFecha3 As Fecha3"
			StrSql += ",DatFecha4 As Fecha4"
			'  StrSql += ",StrProductoP As ProductoP"
			'StrSql += ",StrTipoEvento As TipoEvento"
			'StrSql += ",StrMoneda As Moneda"
			'StrSql += ",StrTransportador As Transportador"
			StrSql += ",StrUsuarioGra As UsuarioGra" & vbCrLf
			StrSql += ",IntPago As Pago" & vbCrLf
			StrSql += ",IntCambio As Cambio" & vbCrLf
			StrSql += ",IntValorPar1 As ValorPar1" & vbCrLf
			StrSql += ",IntValorPar2 As ValorPar2" & vbCrLf
			StrSql += ",IntValorPar3 As ValorPar3" & vbCrLf
			StrSql += ",IntValorPar4 As ValorPar4" & vbCrLf
			StrSql += ",IntPuntos As Puntos" & vbCrLf
			StrSql += ",IntAnoCartera  As AnoCartera" & vbCrLf
			StrSql += ",IntPeriodoCartera  As PeriodoCartera" & vbCrLf
			StrSql += ",IntBienCubierto  as BienCubierto" & vbCrLf

			StrSql += " FROM TblDocumentos" & vbCrLf
			StrSql += " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
			StrSql += " And IntTransaccion = '" & Ptransaccion & "'"
			StrSql += " And IntDocumento = " & Pdocumento

			LectorDoc = New BindingSource
			CmdDoc = New Cl_EjecutarSQL(1)

			With forma
				.TxtDocumento.DataBindings.Clear()
				.TxtPorDescuento.DataBindings.Clear()
				.DatFecha.DataBindings.Clear()
				.TxtValor.DataBindings.Clear()
				.TxtNeto.DataBindings.Clear()
				.TxtDescuento.DataBindings.Clear()
				.TxtIva.DataBindings.Clear()
				.TxtRetFte.DataBindings.Clear()
				.TxtRetCree.DataBindings.Clear()
				.TxtImpuesto1.DataBindings.Clear()
				.Observaciones.DataBindings.Clear()
				.DgTotal.DataBindings.Clear()


				.TxtSubTotal.DataBindings.Clear()
				.Pago.DataBindings.Clear()
				.Cambio.DataBindings.Clear()
				.TxtPuntos.DataBindings.Clear()
				.TxtValorPar1.DataBindings.Clear()
				.ChkExcentoIVa.DataBindings.Clear()

				LectorDoc.DataSource = CmdDoc.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				With CmdDoc


					.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
					.ds.Tables(0).Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
					.ds.Tables(0).Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
					.ds.Tables(0).Columns("Tercero").DefaultValue = StrTerceroDef
					forma.Tercero = StrTerceroDef
					.ds.Tables(0).Columns("Transaccion").DefaultValue = forma.Transaccion
					If MbytVendedorUsr = 1 Then
						forma.Vendedor = Cl_VariablesGlobales.Usuario.Vendedor
					Else
						forma.Vendedor = Cl_FuncionesBD.GetTerceroVendedor(StrTerceroDef)
					End If
					.ds.Tables(0).Columns("vendedor").DefaultValue = forma.Vendedor
					.ds.Tables(0).Columns("Bodega").DefaultValue = StrBodegaDef
					forma.Bodega = StrBodegaDef
					.ds.Tables(0).Columns("UsuarioGra").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario

					'.ds.Tables(0).Columns("Vence").DefaultValue = forma.DatFecha1.EditValue
					.ds.Tables(0).Columns("PorDescuento").DefaultValue = 0
					.ds.Tables(0).Columns("TranAux").DefaultValue = 0
					.ds.Tables(0).Columns("DocRef").DefaultValue = 0
					.ds.Tables(0).Columns("Pedido").DefaultValue = 0
					.ds.Tables(0).Columns("Sucursal").DefaultValue = 0
					.ds.Tables(0).Columns("CCosto").DefaultValue = 0
					.ds.Tables(0).Columns("Subccosto").DefaultValue = 0
					.ds.Tables(0).Columns("Valor").DefaultValue = 0
					.ds.Tables(0).Columns("Descuento").DefaultValue = 0
					.ds.Tables(0).Columns("SubTotal").DefaultValue = 0
					.ds.Tables(0).Columns("Iva").DefaultValue = 0
					.ds.Tables(0).Columns("Total").DefaultValue = 0
					.ds.Tables(0).Columns("Neto").DefaultValue = 0
					.ds.Tables(0).Columns("RetFte").DefaultValue = 0
					.ds.Tables(0).Columns("RetCree").DefaultValue = 0
					.ds.Tables(0).Columns("RetIva").DefaultValue = 0
					.ds.Tables(0).Columns("RetIca").DefaultValue = 0
					.ds.Tables(0).Columns("BodegaT").DefaultValue = 0
					.ds.Tables(0).Columns("Fecha").DefaultValue = Date.Now
					.ds.Tables(0).Columns("Pago").DefaultValue = 0
					.ds.Tables(0).Columns("Cambio").DefaultValue = 0
					.ds.Tables(0).Columns("ValorPar3").DefaultValue = 0
					.ds.Tables(0).Columns("ValorPar4").DefaultValue = 0
					.ds.Tables(0).Columns("CostoAgregado").DefaultValue = 0
					.ds.Tables(0).Columns("Caja").DefaultValue = StrCaja
					.ds.Tables(0).Columns("Turno").DefaultValue = Intturno
					.ds.Tables(0).Columns("Puntos").DefaultValue = 0
					.ds.Tables(0).Columns("ValorPar1").DefaultValue = 0
					.ds.Tables(0).Columns("Cartera").DefaultValue = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intDefaultCartera")
					.ds.Tables(0).Columns("AnoCartera").DefaultValue = Cl_VariablesGlobales.AgnoActual
					.ds.Tables(0).Columns("PeriodoCartera").DefaultValue = Cl_VariablesGlobales.PeriodoActual

				End With

				'Enlace de datos
				.TxtDocumento.DataBindings.Add(New Binding("Text", LectorDoc, "Documento", True))
				.TxtPorDescuento.DataBindings.Add(New Binding("EditValue", LectorDoc, "PorDescuento", True))
				.DatFecha.DataBindings.Add(New Binding("EditValue", LectorDoc, "Fecha", True))
				.TxtValor.DataBindings.Add(New Binding("Text", LectorDoc, "Valor", True))
				.TxtNeto.DataBindings.Add(New Binding("Text", LectorDoc, "Neto", True))
				.TxtDescuento.DataBindings.Add(New Binding("Text", LectorDoc, "Descuento", True))
				.TxtSubTotal.DataBindings.Add(New Binding("Text", LectorDoc, "Subtotal", True))
				.TxtIva.DataBindings.Add(New Binding("Text", LectorDoc, "Iva", True))
				.TxtRetFte.DataBindings.Add(New Binding("Text", LectorDoc, "RetFte", True))
				.TxtRetCree.DataBindings.Add(New Binding("Text", LectorDoc, "RetCree", True))
				.TxtImpuesto1.DataBindings.Add(New Binding("Text", LectorDoc, "Impuesto1", True))
				.Pago.DataBindings.Add(New Binding("Text", LectorDoc, "Pago", True))
				.Cambio.DataBindings.Add(New Binding("Text", LectorDoc, "Cambio", True))
				.DgTotal.DataBindings.Add(New Binding("Text", LectorDoc, "Total", False))

				'.DgTotal.DataBindings.Item(0).FormatString = "n"
				.Observaciones.DataBindings.Add(New Binding("Text", LectorDoc, "Observaciones", True))
				.TxtPuntos.DataBindings.Add(New Binding("Text", LectorDoc, "Puntos", True))
				.TxtValorPar1.DataBindings.Add(New Binding("Text", LectorDoc, "ValorPar1", True))
				.ChkExcentoIVa.DataBindings.Add(New Binding("Checked", LectorDoc, "BienCubierto", True))
				TotalizaDocumento()
				If Cl_FuncionesBD.ValidaDocumento(Ptransaccion, Pdocumento) = False Then
					LeerEncabezado = Nuevo(Foco)
					LeerEncabezado = False
					BolExiste = False
				Else
					LeerEncabezado = True
					BolExiste = True
				End If
				''se valida si activa el boton de pagos
				'forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402141")
				'If CBool(forma.Permisos.Consultar.Tag) = True Then
				'    forma.CmdPago.Visible = True

				'Else
				'    forma.CmdPago.Visible = False
				'End If

				''se valida si activa el boton de imprimir
				'forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402142")
				'If CBool(forma.Permisos.Consultar.Tag) = True Then

				'    forma.CmdImprimir.Visible = True

				'Else
				'    forma.CmdImprimir.Visible = False
				'End If

				''se valida si activa el boton de imprimir
				'forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402143")
				'If CBool(forma.Permisos.Consultar.Tag) = True Then
				'    forma.CmdComanda.Visible = True
				'Else
				'    forma.CmdComanda.Visible = False
				'End If

				forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402144")
				If CBool(forma.Permisos.Consultar.Tag) = True Then
					If forma.TransaccionFacturaE Then
						forma.CmdDIAN.Visible = True
					Else
						forma.CmdDIAN.Visible = False
					End If
				End If

				If forma.TransaccionG.IntPuntoVenta = 1 And forma.TransaccionG.IntControlUVT > 0 Then
					Dim Mensaje As String = String.Empty
					Dim Respuesta As Integer = 0
					Cl_FuncionesDoc.ValidaTopeUVT(forma.TransaccionG.IntIdTransaccion, forma.TxtDocumento.Text, Mensaje, Respuesta, forma.TxtSubTotal.Text)

					'se valida si activa el boton de envio a la Dian
					If Respuesta = 1 Then
						Cl_FuncionesForms.MensajeCritico(Mensaje)
					ElseIf Respuesta = 2 Then
						Cl_FuncionesForms.MensajeCritico(Mensaje)
						forma.CmdImprimir.Enabled = False
						forma.CmdPago.Enabled = False
						forma.PermitePagoPOS = False
					End If

					If Respuesta = 0 And forma.PermitePagoPOS = False Then
						forma.CmdImprimir.Enabled = True
						forma.CmdPago.Enabled = True
						forma.PermitePagoPOS = True
					End If

				End If

			End With
		Catch ex As Exception
			Throw ex
		End Try


	End Function

	''' <summary>
	''' Leer el Detalle del documento
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocumento"></param>
	''' <param name="Foco"></param>
	''' <remarks></remarks>
	'''    
	Public Sub LeerDetalle(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal Foco As Boolean)
		LeerProductos(PTransaccion, PDocumento, Foco)

	End Sub
	Public Sub LeerProductos(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Foco As Boolean)
		'Dim sqlp As String = ""
		Dim StrSql As String = ""
		Cl_VariablesGlobales.CampoActual = forma.Tercero
		GintSignoCantidad = 1
		forma.DgrDetalle.GridView1.Appearance.Row.BackColor = Color.White
		Try
			forma.DgrDetalle.Visible = True
			StrSql = "select IntEmpresa as Empresa" & vbCrLf
			StrSql += ",IntTransaccion as Transaccion" & vbCrLf
			StrSql += ",IntDocumento as Documento" & vbCrLf
			If Cl_VariablesGlobales.SeparaCuentaTactil Then
				StrSql += ",CONVERT( bit, 0) as Items" & vbCrLf
			End If
			StrSql += ",StrProducto as Producto" & vbCrLf
			StrSql += ",TblProductos.StrDescripcion as Descripcion" & vbCrLf
			StrSql += ",TblDetalleDocumentos.StrDescripcion1 as Detalle" & vbCrLf
			StrSql += ",IntGratis as Gratis" & vbCrLf
			StrSql += ",IntBodega as Bodega" & vbCrLf
			StrSql += ",StrLote as Lote" & vbCrLf
			StrSql += ",StrTalla as Talla" & vbCrLf
			StrSql += ",StrColor as Color" & vbCrLf
			StrSql += ",StrSerie as Serie" & vbCrLf
			StrSql += ",StrSerie1 as  Serie1" & vbCrLf
			StrSql += ",StrSerie2 as  Serie2" & vbCrLf
			StrSql += ",IntDocRefD as  DocRefD" & vbCrLf
			StrSql += ",IntId as Id" & vbCrLf
			StrSql += ",TblDetalleDocumentos.StrUnidad as Unidad" & vbCrLf
			StrSql += ",IntCantidadDoc as Cantidad" & vbCrLf
			StrSql += ",TblDetalleDocumentos.IntCantidad as CantidadInv" & vbCrLf

			StrSql += ",IntFactor as Factor" & vbCrLf
			StrSql += ",IntValorUnitario as VrUnitario" & vbCrLf
			StrSql += ",IntValorTotal as Valor" & vbCrLf
			StrSql += ",IntPorDescuento as PDes" & vbCrLf
			StrSql += ",IntValorDescuento as VrDes" & vbCrLf
			StrSql += ",IntValorIva as VrIva" & vbCrLf
			StrSql += ",IntVrImpuesto1 as VrImpuesto1" & vbCrLf
			StrSql += ",IntVrImpuesto2 as VrImpuesto2" & vbCrLf
			StrSql += ",IntValorTotal + (IntValorIva + IntVrImpuesto1 + IntVrImpuesto2) - IntValorDescuento  as Total" & vbCrLf
			StrSql += ",IntValorCosto as VrCosto" & vbCrLf
			StrSql += ",IntReteFte as ReteFte" & vbCrLf
			StrSql += ",IntSaldoI as SaldoI" & vbCrLf
			StrSql += ",IntVUSaldoI as VUSaldoI" & vbCrLf
			StrSql += ",IntSaldoF as SaldoF" & vbCrLf
			StrSql += ",IntVUSaldoF as VUSaldoF" & vbCrLf
			StrSql += ",DatFecha1 as Fecha1" & vbCrLf
			StrSql += ",DatFecha2 as Fecha2" & vbCrLf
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
			StrSql += ",StrSerie as SerieU" & vbCrLf
			StrSql += ",StrSerie1 as Serie1U" & vbCrLf
			StrSql += ",IntImpresion as Impresion" & vbCrLf
			StrSql += ",IntBienCubierto as BienCubierto" & vbCrLf

			StrSql += "From TblDetalleDocumentos " & vbCrLf
			StrSql += "INNER JOIN TblProductos On TblDetalleDocumentos.strProducto = TblProductos.StrIdProducto " & vbCrLf
			StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
			StrSql += "And IntDocumento = " & Pdocumento & vbCrLf
			StrSql += "order by IntId" & vbCrLf


			CmdDet = New Cl_EjecutarSQL()
			LeerProductosComando(CmdDet)
			forma.DgrDetalle.DataSource = CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


			CmdDet.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			CmdDet.ds.Tables("TB1").Columns("Transaccion").DefaultValue = Ptransaccion
			CmdDet.ds.Tables("TB1").Columns("Documento").DefaultValue = Pdocumento
			CmdDet.ds.Tables("TB1").Columns("Producto").DefaultValue = ""
			CmdDet.ds.Tables("TB1").Columns("Gratis").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("Lote").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("Talla").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("Color").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("Serie").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("Serie1").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("DocRefD").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("VrCosto").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("Cantidad").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("CantidadInv").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("SaldoI").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("VUSaldoI").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("SaldoF").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("VUSaldoF").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("Valor").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("VrIva").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("ReteFte").DefaultValue = 0


			'cmdDet.ds.Tables("TB1").Columns("VrUnitario").DefaultValue = 0
			If NoCantidadFactor = 0 Then
				CmdDet.ds.Tables("TB1").Columns("Factor").DefaultValue = 1
			Else
				CmdDet.ds.Tables("TB1").Columns("Factor").DefaultValue = 0
			End If

			CmdDet.ds.Tables("TB1").Columns("Pdes").DefaultValue = 0

			CmdDet.ds.Tables("TB1").Columns("Vrdes").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("Sucursal").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("CCosto").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("SubCCosto").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("Bodega").DefaultValue = forma.Bodega
			'cmdDet.ds.Tables("TB1").Columns("Vendedor").DefaultValue = forma.Vendedor.TxtClave.Text
			CmdDet.ds.Tables("TB1").Columns("Tercero").DefaultValue = "0"
			CmdDet.ds.Tables("TB1").Columns("Vendedor").DefaultValue = forma.Vendedor
			CmdDet.ds.Tables("TB1").Columns("Dependencia").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("VrImpuesto1").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("VrImpuesto2").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("BienCubierto").DefaultValue = 0
			'forma.DgrDetalle.GridView1.Columns("Producto").ColumnEdit = forma.LokProducto

			With forma.DgrDetalle.GridView1
				.Columns("Empresa").Visible = False
				.Columns("Transaccion").Visible = False
				.Columns("Documento").Visible = False
				.Columns("Producto").Visible = False
				.Columns("DocRefD").Visible = CBool(MbytManejaDocRefD)
				.Columns("CantidadInv").Visible = False
				.Columns("Impresion").Visible = False
				.Columns("Id").Visible = False
				.Columns("SaldoI").Visible = False
				.Columns("VUSaldoI").Visible = False
				.Columns("SaldoF").Visible = False
				.Columns("VUSaldoF").Visible = False

				.Columns("ReteFte").Visible = False
				.Columns("Producto").Tag = "TblProductos,TblProductosEquivalentes,TblProductosPr,TblProductosTercero"
				.Columns("Descripcion").OptionsColumn.AllowFocus = False
				.Columns("Detalle").Visible = CBool(GbytDescripcion1)
				If Cl_VariablesGlobales.SaldoXLote Then
					.Columns("Lote").Caption = Cl_VariablesGlobales.DesLote
					'Validación de parámetro de la transacción
					.Columns("Lote").Visible = forma.TransaccionG.IntLote
				Else
					.Columns("Lote").Visible = False

				End If

				.Columns("Lote").Tag = "QryLotes,TblLotesCant"

				If Cl_VariablesGlobales.SaldoXTalla Then
					.Columns("Talla").Visible = Cl_VariablesGlobales.SaldoXTalla
					.Columns("Talla").Caption = Cl_VariablesGlobales.DesTalla
					'Validación de parámetro de la transacción
					.Columns("Talla").Visible = forma.TransaccionG.IntTalla
				Else
					.Columns("Talla").Visible = False
				End If

				.Columns("Talla").Tag = "TblTallasDoc"

				'Validación de los parámetros generales 
				If Cl_VariablesGlobales.SaldoXColor Then
					.Columns("Color").Visible = Cl_VariablesGlobales.SaldoXColor
					.Columns("Color").Caption = Cl_VariablesGlobales.DesColor
					'Validación de parámetro de la transacción
					.Columns("Color").Visible = forma.TransaccionG.IntColor
				Else
					.Columns("Color").Visible = False
				End If
				.Columns("Color").Tag = "TblColoresDoc"

				If forma.TransaccionG.IntGratis = 1 Then
					.Columns("Gratis").Visible = True
					.Columns("Gratis").OptionsColumn.AllowFocus = True
				Else
					.Columns("Gratis").Visible = False
					.Columns("Gratis").OptionsColumn.AllowFocus = False
				End If

				.Columns("Serie").Visible = CBool(MbytManejaSerie)
				.Columns("Serie").Caption = Cl_VariablesGlobales.Serie
				.Columns("Serie1").Visible = CBool(MbytManejaSerie1)
				.Columns("Serie1").Caption = Cl_VariablesGlobales.Serie1
				.Columns("Serie2").Visible = CBool(forma.TransaccionG.IntManSerie2)
				.Columns("Serie2").Caption = Cl_VariablesGlobales.Serie2

				Select Case Cl_VariablesGlobales.PosParametro1Destino
					Case 1
						.Columns("Serie1").Tag = "TblPOSParametro1"
						.Columns("Serie1").ColumnEdit = Cl_Funciones.GetHgiLookup("TblPOSParametro1", 2)

				End Select
				Select Case Cl_VariablesGlobales.PosParametro2Destino

					Case 1
						.Columns("Serie2").Tag = "TblPOSParametro2"
						.Columns("Serie2").ColumnEdit = Cl_Funciones.GetHgiLookup("TblPOSParametro2", 2)
				End Select

				.Columns("VrCosto").Visible = CBool(GintMuestraCosto)
				.Columns("Unidad").Visible = CBool(MBytMenudeo)
				.Columns("Unidad").Tag = "QryPresentacion"
				.Columns("Factor").Visible = CBool(MBytManejaFactor)
				.Columns("PDes").Visible = CBool(GBytDescuento)
				.Columns("VrDes").Visible = CBool(GBytDescuento)
				.Columns("PDes").Caption = "% Desc"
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

				.Columns("Dependencia").Visible = CBool(BytVinculadoDet)
				.Columns("Dependencia").Tag = "TblVinculados"
				.Columns("VrImpuesto1").Visible = CBool(GbytImpuesto1)
				.Columns("VrImpuesto2").Visible = CBool(GbytImpuesto2)
				.Columns("Fecha1").Visible = CBool(GintMuestraFecha1)
				.Columns("Fecha2").Visible = CBool(GintMuestraFecha2)

				.Columns("ProductoU").Visible = False
				.Columns("BodegaU").Visible = False
				.Columns("LoteU").Visible = False
				.Columns("TallaU").Visible = False
				.Columns("ColorU").Visible = False
				.Columns("SerieU").Visible = False
				.Columns("Serie1U").Visible = False
				.Columns("VrIva").Visible = False
				.Columns("Unidad").Visible = False
				.Columns("BienCubierto").Visible = False

				.ColumnPanelRowHeight = 25
				.RowHeight = 25
				.Appearance.Row.Font = Cl_VariablesGlobales.FuenteDoc
				.Appearance.HeaderPanel.Font = Cl_VariablesGlobales.FuenteDoc
				forma.DgrDetalle.Formatogrid(False)

				forma.DgrDetalle.PonerFormatoColumna("PDes", Cl_VariablesGlobales.RepFormatoPorcentaje2)

				forma.DgrDetalle.PonerFormatoColumna("Factor", Cl_VariablesGlobales.RepFormato2Decimales)
				forma.DgrDetalle.PonerTotalGrid("Valor", 1)
				forma.DgrDetalle.PonerTotalGrid("VrDes", 1)
				forma.DgrDetalle.PonerTotalGrid("VrIva", 1)
				forma.DgrDetalle.PonerTotalGrid("VrImpuesto1", 1)
				forma.DgrDetalle.PonerTotalGrid("VrImpuesto2", 1)

				.Columns("PDes").OptionsColumn.AllowFocus = CBool(DBytCapturaPorDescuento)
				.Columns("VrDes").OptionsColumn.AllowFocus = CBool(DBytCapturaDescuento)
				.Columns("VrIva").OptionsColumn.AllowFocus = False
				.Columns("VrImpuesto1").OptionsColumn.AllowFocus = False
				.Columns("VrImpuesto2").OptionsColumn.AllowFocus = False
				.Columns("VrCosto").OptionsColumn.AllowFocus = CBool(GintCapturaCosto)
				.Columns("Producto").Width = 100
				.Columns("Descripcion").Width = 150
				.Columns("Detalle").Width = 200
				.Columns("Cantidad").Width = 15

				forma.DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCalculadoraC)
				forma.DgrDetalle.PonerFormatoColumna("VrUnitario", Cl_VariablesGlobales.RepFormatoCalculadoraV)
				forma.DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorDet)
				forma.DgrDetalle.PonerFormatoColumna("Total", Cl_VariablesGlobales.RePFormatoValorDet)
				forma.DgrDetalle.PonerFormatoColumna("VrDes", Cl_VariablesGlobales.RePFormatoValorDet)
				forma.DgrDetalle.PonerFormatoColumna("VrIva", Cl_VariablesGlobales.RePFormatoValorDet)
				forma.DgrDetalle.PonerFormatoColumna("Factor", Cl_VariablesGlobales.RepFormatoCalculadoraC)

				.Columns("Valor").OptionsColumn.AllowFocus = False
				.Columns("Total").OptionsColumn.AllowFocus = False
				.Columns("VrUnitario").OptionsColumn.AllowFocus = True

				.Columns("Factor").Caption = StrFactorTexto

				If GintCapturaTotal = 1 Then
					.Columns("Valor").OptionsColumn.AllowFocus = True
					.Columns("VrUnitario").OptionsColumn.AllowFocus = False
				End If


				Select Case IntValorUnitarioTr
					Case 3, 4
						.Columns("VrUnitario").OptionsColumn.AllowFocus = False
					Case 6
						If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) = False Then
							.Columns("VrUnitario").OptionsColumn.AllowFocus = False

						End If

				End Select

				Cl_FuncionesDoc.HabilitaPrecioUnitario(forma.DgrDetalle, IntValorUnitarioTr)


				.FocusedColumn = .Columns("Producto")

				.BestFitColumns()
				'.Columns("Serie").BestFit()
			End With
			'forma.DgrDetalle.GridView1.OptionsSelection.EnableAppearanceFocusedRow = False
			If Cl_VariablesGlobales.TotalizaCantidad Then
				forma.DgrDetalle.PonerTotalGrid("Cantidad", 1)
			End If
			With forma.DgrDetalle.GridView1.OptionsDetail


			End With


			If Foco = True Then
				forma.DgrDetalle.GridView1.FocusedColumn = forma.DgrDetalle.GridView1.Columns("Producto")
				forma.DgrDetalle.GridView1.MoveLast()
				forma.DgrDetalle.Focus()
				System.Windows.Forms.SendKeys.Send("{DOWN}")
				'forma.DgrDetalle.GridView1.AddNewRow()

			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub LeerCategorias()
		Dim StrSql As String = ""
		Dim dt As DataTable = New DataTable()
		Dim i As Integer
		Try
			StrSql = "select Imagen as Imangen" & vbCrLf
			StrSql += ", StrIdLinea as Linea" & vbCrLf
			StrSql += ", SUBSTRING(StrDescripcion,0,30) as Descripcion" & vbCrLf
			StrSql += ", IntVerGrupo as VerGrupo" & vbCrLf
			StrSql += "From TblLineas " & vbCrLf
			Dim PLineas As String = "NO"
			'se valida si la edicion es avanzada
			If Cl_VariablesGlobales.IdEdicion = 3 Then
				PLineas = Cl_Versiones.PermisosExtras(5, 0, 0)
			End If

			If PLineas <> "NO" Then
				StrSql += "where TblLineas.StrIdLinea IN(" & PLineas & ")" & vbCrLf
			End If
			CmdLinea = New Cl_EjecutarSQL()
			CmdGrupo = New Cl_EjecutarSQL()
			dt = CmdLinea.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
			forma.GalleryControl1.Gallery.Groups(0).Items.Clear()

			'para cambiar el tamaño de la imagen
			forma.GalleryControl1.Gallery.ItemAutoSizeMode = DevExpress.XtraBars.Ribbon.Gallery.GalleryItemAutoSizeMode.Vertical
			forma.GalleryControl1.Gallery.ItemSize = New Size((Cl_VariablesGlobales.AnchoImagenTactil * 1.2), forma.GalleryControl1.Gallery.ItemSize.Width)
			forma.GalleryControl1.Gallery.ItemSize = New Size(Cl_VariablesGlobales.AltoImagenTactil * 1.2, forma.GalleryControl1.Gallery.ItemSize.Height)
			forma.GalleryControl1.Gallery.ImageSize = New Size(Cl_VariablesGlobales.AltoImagenTactil, forma.GalleryControl1.Gallery.ImageSize.Height)
			forma.GalleryControl1.Gallery.ImageSize = New Size(Cl_VariablesGlobales.AnchoImagenTactil, forma.GalleryControl1.Gallery.ImageSize.Width)
			For i = 0 To dt.Rows.Count - 1
				Dim item As DevExpress.XtraBars.Ribbon.GalleryItem = New DevExpress.XtraBars.Ribbon.GalleryItem()
				item.Caption = dt.Rows(i)("Descripcion")
				Try
					If dt.Rows(i)("Imangen").ToString() <> "" Then
						item.Image = Cl_FuncionesBD.Bytes_Imagen(dt.Rows(i)("Imangen"))
					End If

				Catch ex As Exception

				End Try

				forma.GalleryControl1.Gallery.Groups(0).Items.Add(item)

			Next


		Catch ex As Exception

		End Try

		forma.CreaDetalle = False
		forma.BGrupo = False

	End Sub

	Public Sub CargarProductos(ByVal PLinea As String, ByVal PGrupo As String)
		Dim StrSql As String = ""
		Dim dt As DataTable = New DataTable()

		Dim i As Integer
		Try
			dt.TableName = "TB1"
			StrSql = "select Imagen as Imangen" & vbCrLf
			StrSql += ", StrIdCodigo as Producto" & vbCrLf
			StrSql += ", SUBSTRING(TblProductos.StrDescripcion,0,30) as Descripcion" & vbCrLf
			StrSql += "From TblImagenes " & vbCrLf
			StrSql += "inner join TblProductos on TblImagenes.StrIdCodigo=TblProductos.StrIdProducto " & vbCrLf
			StrSql += "Where Strtabla ='TblProductos' " & vbCrLf
			'StrSql += "and Imagen Is NoT Null" & vbCrLf
			StrSql += "and TblImagenes.StrDescripcion='Encabezado'" & vbCrLf
			StrSql += "and TblProductos.StrLinea='" & PLinea & "'" & vbCrLf
			If PGrupo <> "*" Then
				StrSql += "and TblProductos.StrGrupo='" & PGrupo & "'" & vbCrLf
			End If
			CmdImagen = New Cl_EjecutarSQL()
			dt = CmdImagen.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
			forma.GalleryControl1.Gallery.Groups(0).Items.Clear()

			'DtSet.Tables.Add(dt)
			'createItems(DtSet)

			For i = 0 To dt.Rows.Count - 1
				Try
					If dt.Rows(i)("Imangen").ToString() <> "" Then
						forma.GalleryControl1.Gallery.Groups(0).Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Cl_FuncionesBD.Bytes_Imagen(dt.Rows(i)("Imangen")), dt.Rows(i)("Descripcion"), dt.Rows(i)("Producto")))
					Else
						forma.GalleryControl1.Gallery.Groups(0).Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Nothing, dt.Rows(i)("Descripcion"), dt.Rows(i)("Producto")))
					End If

				Catch ex As Exception

				End Try



			Next

		Catch ex As Exception

		End Try
	End Sub
	Public Sub CargarGrupos(ByVal PLinea As String)
		Dim StrSql As String = ""
		Dim dt As DataTable = New DataTable()
		Dim i As Integer
		Try
			dt.TableName = "TB1"
			StrSql = "select distinct TblGrupos.Imagen as Imangen" & vbCrLf
			StrSql += ", StridGrupo as Grupo" & vbCrLf
			StrSql += ", TblProductos.StrLinea as Linea" & vbCrLf
			StrSql += ", SUBSTRING(TblGrupos.StrDescripcion,0,30) as Descripcion" & vbCrLf
			StrSql += "From TblGrupos " & vbCrLf
			StrSql += "inner join TblProductos on TblGrupos.StrIdGrupo=TblProductos.StrGrupo " & vbCrLf
			StrSql += "where TblProductos.StrLinea='" & PLinea & "'" & vbCrLf
			CmdGrupo = New Cl_EjecutarSQL()
			dt = CmdGrupo.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
			forma.GalleryControl1.Gallery.Groups(0).Items.Clear()


			''createItems(dt)

			For i = 0 To dt.Rows.Count - 1
				Try
					If dt.Rows(i)("Imangen").ToString() <> "" Then
						forma.GalleryControl1.Gallery.Groups(0).Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Cl_FuncionesBD.Bytes_Imagen(dt.Rows(i)("Imangen")), dt.Rows(i)("Descripcion"), ""))
					Else
						forma.GalleryControl1.Gallery.Groups(0).Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Nothing, dt.Rows(i)("Descripcion"), ""))
					End If

				Catch ex As Exception

				End Try



			Next

		Catch ex As Exception

		End Try
	End Sub

	Private Sub createItems(ByVal dt As DataTable)
		Dim i As Integer
		Try
			For row As Integer = 0 To dt.Rows.Count - 1
				forma.GalleryControl1.Gallery.Groups(0).Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Nothing, dt.Rows(i)("Descripcion"), ""))
				''forma.GalleryControl1.Gallery.Groups(0).Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Nothing, itemName, Nothing))
			Next
		Catch ex As Exception

		End Try

	End Sub

	'Private Sub galleryControlGallery1_GetThumbnailImage(sender As Object, e As DevExpress.Utils.ThumbnailImageEventArgs)
	'    Dim memStream = New MemoryStream(TryCast(adventureWorksDW2008R2DataSet.DimProduct.Rows(e.DataSourceIndex)(adventureWorksDW2008R2DataSet.DimProduct.LargePhotoColumn), Byte()))
	'    Dim thumbImg As Image = Image.FromStream(memStream)
	'    e.ThumbnailImage = e.CreateThumbnailImage(thumbImg)
	'End Sub



	Public Sub setGalleryOptions()
		'Base gallery options 
		forma.GalleryControl1.Gallery.ShowItemText = True
		forma.GalleryControl1.Gallery.ImageSize = New Size(256, 256)
		forma.GalleryControl1.Gallery.ItemCheckMode = DevExpress.XtraBars.Ribbon.Gallery.ItemCheckMode.Multiple
		forma.GalleryControl1.Gallery.ItemImageLayout = DevExpress.Utils.Drawing.ImageLayoutMode.ZoomInside
		'Image load options 
		forma.GalleryControl1.Gallery.OptionsImageLoad.AsyncLoad = True
		forma.GalleryControl1.Gallery.OptionsImageLoad.AnimationType = DevExpress.Utils.ImageContentAnimationType.SegmentedFade
		forma.GalleryControl1.Gallery.OptionsImageLoad.DesiredThumbnailSize = New Size(1024, 1024)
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

			Dim Param(45) As Cl_VariablesGlobales.Parametro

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
			Param(11).Campo = "DocRefD"
			Param(12).Campo = "Cantidad"
			Param(13).Campo = "CantidadInv"
			Param(14).Campo = "VrImpuesto1"
			Param(15).Campo = "VrUnitario"
			Param(16).Campo = "Valor"
			Param(17).Campo = "PDes"
			Param(18).Campo = "VrDes"
			Param(19).Campo = "Factor"
			Param(20).Campo = "VrIva"
			Param(21).Campo = "Unidad"
			Param(22).Campo = "Sucursal"
			Param(23).Campo = "CCosto"
			Param(24).Campo = "SubCCosto"
			Param(25).Campo = "Vendedor"
			Param(26).Campo = "VrCosto"
			Param(27).Campo = "ProductoU"
			Param(28).Campo = "BodegaU"
			Param(29).Campo = "LoteU"
			Param(30).Campo = "TallaU"
			Param(31).Campo = "ColorU"
			Param(32).Campo = "SerieU"
			Param(33).Campo = "Serie1U"
			Param(34).Campo = "Detalle"
			Param(35).Campo = "ReteFte"
			Param(36).Campo = "Tercero"
			Param(37).Campo = "Dependencia"
			Param(38).Campo = "SaldoI"
			Param(39).Campo = "VUSaldoI"
			Param(40).Campo = "SaldoF"
			Param(41).Campo = "VUSaldoF"
			Param(42).Campo = "BienCubierto"
			Param(43).Campo = "Serie2"
			Param(44).Campo = "Gratis"
			Param(45).Campo = "VrImpuesto2"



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
			StrCondicion += "And StrSerie=@SerieU" & vbCrLf
			StrCondicion += "And StrSerie1=@Serie1U" & vbCrLf

			'Comando Update
			SqlUpdate = "Update TblDetalleDocumentos " & vbCrLf
			SqlUpdate += "Set StrProducto=@Producto" & vbCrLf
			SqlUpdate += ",StrDescripcion1=@Detalle" & vbCrLf
			SqlUpdate += ",IntBodega=@Bodega" & vbCrLf
			SqlUpdate += ",StrLote=@Lote" & vbCrLf
			SqlUpdate += ",StrTalla=@Talla" & vbCrLf
			SqlUpdate += ",StrColor=@Color" & vbCrLf
			SqlUpdate += ",StrSerie=@Serie" & vbCrLf
			SqlUpdate += ",StrSerie1=@Serie1" & vbCrLf
			SqlUpdate += ",StrSerie2=@Serie2" & vbCrLf
			SqlUpdate += ",IntDocRefD=@DocRefD" & vbCrLf
			SqlUpdate += ",IntCantidadDoc=@Cantidad" & vbCrLf
			SqlUpdate += ",IntCantidad=@CantidadInv" & vbCrLf
			SqlUpdate += ",IntFactor=@Factor" & vbCrLf
			SqlUpdate += ",IntValorUnitario=@VrUnitario" & vbCrLf
			SqlUpdate += ",IntValorTotal=@Valor" & vbCrLf
			SqlUpdate += ",IntPorDescuento=@PDes" & vbCrLf
			SqlUpdate += ",IntValorDescuento=@VrDes" & vbCrLf
			SqlUpdate += ",IntVrImpuesto1=@VrImpuesto1" & vbCrLf
			SqlUpdate += ",IntVrImpuesto2=@VrImpuesto2" & vbCrLf
			SqlUpdate += ",IntValorIva=@VrIva" & vbCrLf
			SqlUpdate += ",IntReteFte=@ReteFte" & vbCrLf
			SqlUpdate += ",IntValorCosto=@VrCosto" & vbCrLf
			SqlUpdate += ",StrUnidad=@Unidad" & vbCrLf
			SqlUpdate += ",StrSucursal=@Sucursal" & vbCrLf
			SqlUpdate += ",StrCCosto=@CCosto" & vbCrLf
			SqlUpdate += ",StrSubCCosto=@SubCCosto" & vbCrLf
			SqlUpdate += ",StrVendedor=@Vendedor" & vbCrLf
			SqlUpdate += ",StrTercero=@Tercero" & vbCrLf
			SqlUpdate += ",StrVinculado=@Dependencia" & vbCrLf
			SqlUpdate += ",IntSaldoI=@SaldoI" & vbCrLf
			SqlUpdate += ",IntVUSaldoI=@VUSaldoI" & vbCrLf
			SqlUpdate += ",IntSaldoF=@SaldoF" & vbCrLf
			SqlUpdate += ",IntVUSaldoF=@VUSaldoF" & vbCrLf
			SqlUpdate += ", IntGratis =@Gratis" & vbCrLf
			SqlUpdate += ", IntBienCubierto =@BienCubierto" & vbCrLf

			SqlUpdate = SqlUpdate & StrCondicion
			Cmd.SqlUpdate.CommandText = SqlUpdate

			'Comando Insert
			SqlInsert = "Insert  into TblDetalleDocumentos(IntEmpresa,IntTransaccion,intDocumento,StrProducto,StrDescripcion1,IntBodega,StrLote"
			SqlInsert += ",StrTalla"
			SqlInsert += ",StrColor"
			SqlInsert += ",StrSerie"
			SqlInsert += ",StrSerie1"
			SqlInsert += ",StrSerie2"
			SqlInsert += ",IntDocRefD"
			SqlInsert += ",IntCantidadDoc "
			SqlInsert += ",IntCantidad "
			SqlInsert += ",IntFactor"
			SqlInsert += ",IntValorUnitario"
			SqlInsert += ",IntValorTotal"
			SqlInsert += ",IntPorDescuento"
			SqlInsert += ",IntValorDescuento"
			SqlInsert += ",IntVrImpuesto1"
			SqlInsert += ",IntVrImpuesto2"
			SqlInsert += ",IntValorIva"
			SqlInsert += ",IntReteFte"
			SqlInsert += ",IntValorCosto"
			SqlInsert += ",StrUnidad"
			SqlInsert += ",StrSucursal"
			SqlInsert += ",StrCCosto"
			SqlInsert += ",StrSubCCosto"
			SqlInsert += ",StrVendedor"
			SqlInsert += ",StrTercero"
			SqlInsert += ",StrVinculado"
			SqlInsert += ",IntSaldoI"
			SqlInsert += ",IntVUSaldoI"
			SqlInsert += ",IntSaldoF"
			SqlInsert += ",IntVUSaldoF"
			SqlInsert += ", IntGratis"
			SqlInsert += ", IntBienCubierto"
			SqlInsert += ")"
			SqlInsert += " Select @Empresa" & vbCrLf
			SqlInsert += ",@Transaccion" & vbCrLf
			SqlInsert += ",@Documento" & vbCrLf
			SqlInsert += ",@Producto" & vbCrLf
			SqlInsert += ",@Detalle" & vbCrLf
			SqlInsert += ",@Bodega" & vbCrLf
			SqlInsert += ",@Lote" & vbCrLf
			SqlInsert += ",@Talla" & vbCrLf
			SqlInsert += ",@Color" & vbCrLf
			SqlInsert += ",@Serie" & vbCrLf
			SqlInsert += ",@Serie1" & vbCrLf
			SqlInsert += ",@Serie2" & vbCrLf
			SqlInsert += ",@DocRefD" & vbCrLf
			SqlInsert += ",@Cantidad" & vbCrLf
			SqlInsert += ",@CantidadInv" & vbCrLf
			SqlInsert += ",@Factor" & vbCrLf
			SqlInsert += ",@VrUnitario" & vbCrLf
			SqlInsert += ",@Valor" & vbCrLf
			SqlInsert += ",@PDes" & vbCrLf
			SqlInsert += ",@VrDes" & vbCrLf
			SqlInsert += ",@VrImpuesto1" & vbCrLf
			SqlInsert += ",@VrImpuesto2" & vbCrLf
			SqlInsert += ",@VrIva" & vbCrLf
			SqlInsert += ",@ReteFte" & vbCrLf
			SqlInsert += ",@VrCosto" & vbCrLf
			SqlInsert += ",@Unidad" & vbCrLf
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
			SqlInsert += ",@BienCubierto" & vbCrLf
			Cmd.SqlInsert.CommandText = SqlInsert

			'Comando Delete
			SqlDelete = "Delete From TblDetalleDocumentos " & vbCrLf
			SqlDelete += StrCondicion & vbCrLf
			Cmd.SqlDelete.CommandText = SqlDelete

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Public Function Grabar(ByVal PProcesos As Boolean, ByVal PSoloTotaliza As Boolean) As Boolean
		Dim Retorno As Boolean
		Try
			''proceso general de grabar
			Retorno = ProcesoGrabar(forma.DocumentoG, forma.TransaccionG)
		Catch ex As Exception
			Return False
		End Try


		Try

			ValidaTopeCaja1()
			Return Retorno
		Catch ex As Exception
			Return False
			Throw ex
		End Try
	End Function

	Public Function ProcesoGrabar(ByRef DocumentoG As Object, ByRef TransaccionG As Object) As Boolean
		Dim cmdcuotas As New Cl_EjecutarSQL()

		Try


			LoadObjetos(DocumentoG, TransaccionG)
			forma.TxtValorPar1_TeclaEnter()
			Return ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, "0", DocumentoG, TransaccionG, forma.CambioValor, BolExiste, 0, CmdDet, cmdcuotas, False, IntFormato, forma))
		Catch ex As Exception
			Throw ex
		End Try
	End Function
	''recarga el objeto tbldocumento con los nuevos valores
	Public Sub LoadObjetos(ByRef DocumentoG As TblDocumentos, ByRef TransaccionG As TblTransacciones)
		Try
			If DocumentoG Is Nothing Then
				DocumentoG = New TblDocumentos
			End If

			DocumentoG.IntEmpresa = Cl_VariablesGlobales.EmpresaActual
			DocumentoG.IntTransaccion = forma.Transaccion
			DocumentoG.IntDocumento = If(forma.TxtDocumento.Text = "", 0, Convert.ToDouble(forma.TxtDocumento.Text))
			DocumentoG.IntAno = Cl_VariablesGlobales.AgnoActual
			DocumentoG.IntAnoCartera = Cl_VariablesGlobales.AgnoActual
			DocumentoG.IntPeriodo = Cl_VariablesGlobales.PeriodoActual
			DocumentoG.IntPeriodoCartera = Cl_VariablesGlobales.PeriodoActual
			DocumentoG.DatFecha = forma.DatFecha.EditValue
			'Forma.DocumentoG.Vencimiento = If(Forma.DatVence.EditValue Is Nothing, Forma.DatFecha.EditValue, Forma.DatVence.EditValue)
			'Forma.DocumentoG.Vencimiento = If(Forma.DatVence.EditValue Is Nothing, Forma.DatVence.EditValue, Date.MinValue)
			DocumentoG.DatVencimiento = If(IsDate(forma.DatFecha.EditValue), forma.DatFecha.EditValue, Date.Now)

			'[743226] Se agrega para que respete el tecero que tenga el documento cuando se hace el envio a la DIAN
			If DocumentoG.StrTercero <> Nothing Then
				DocumentoG.StrTercero = If(DocumentoG.StrTercero = TransaccionG.StrTerceroDef, TransaccionG.StrTerceroDef, DocumentoG.StrTercero) 'TransaccionG.StrTerceroDef
			Else
				DocumentoG.StrTercero = TransaccionG.StrTerceroDef
			End If

			DocumentoG.IntVinculado = "0"
			DocumentoG.StrTerceroAux = "0"
			DocumentoG.StrDVendedor = Cl_VariablesGlobales.Usuario.Vendedor
			DocumentoG.StrTransportador = "0"
			DocumentoG.IntDependenciaAux = "0"
			DocumentoG.IntBodega = TransaccionG.StrBodegaDef
			DocumentoG.IntBodegaDes = TransaccionG.StrBodegaDDef
			DocumentoG.StrClase = TransaccionG.StrClaseDef
			DocumentoG.StrMoneda = TransaccionG.StrMonedaDocAux
			DocumentoG.StrSucursal = TransaccionG.IntSucursalDet
			DocumentoG.StrCCosto = TransaccionG.StrCCostoDef
			DocumentoG.StrSubCCosto = TransaccionG.StrSubCCostoDef
			DocumentoG.IntDocRef = "0"
			DocumentoG.StrProductoP = "0"
			DocumentoG.IntCantidadP = 0
			DocumentoG.IntBaseP = 0
			DocumentoG.IntCosto1 = 0
			DocumentoG.StrLoteP = "0"
			DocumentoG.StrTipoEvento = "0"
			DocumentoG.IntTranAux = "0"
			DocumentoG.StrTranCostos = "0"
			DocumentoG.StrDocCostos = "0"
			DocumentoG.StrLocal = "0"
			DocumentoG.StrReferencia = "0"
			DocumentoG.StrReferencia1 = ""
			DocumentoG.StrReferencia2 = ""
			'Caso [656760] - Se asigna el temporal de la mesa para poder imprimir en Factura la mesa
			DocumentoG.StrReferencia3 = DocumentoG.IntDocumento '""

			DocumentoG.StrConceptoDocAdicional = "0"
			DocumentoG.IntPedido = 0
			DocumentoG.IntPorDescuento = If(forma.TxtPorDescuento.EditValue Is Nothing, 0, CDbl(forma.TxtPorDescuento.EditValue))
			DocumentoG.StrPlazo = 0
			DocumentoG.StrFormaDePagoDian = TransaccionG.StrFormaDePagoDef
			DocumentoG.IntTipoDoc = Cl_FuncionesBD.GetDocumentoCampoDouble(forma.Transaccion, DocumentoG.IntDocumento, "IntTipoDoc")
			DocumentoG.IntCuotas = 1
			DocumentoG.IntIntervaloCuotas = 1
			DocumentoG.IntPuntos = If(forma.TxtPuntos.Text = "", 1, CDbl(forma.TxtPuntos.Text))
			DocumentoG.DatVencimientoPuntos = If(IsDate(TransaccionG.DatVencePuntos), TransaccionG.DatVencePuntos, Cl_VariablesGlobales.FechaNula)
			DocumentoG.IntCaja = StrCaja
			DocumentoG.IntTurno = Intturno
			DocumentoG.StrParametroDoc = 0
			DocumentoG.IntConceptoNotasDian = 0
			DocumentoG.IntCartera = 0
			DocumentoG.IntTotalesManual = 0
			DocumentoG.IntValor = If(forma.TxtValor.Text = "", 0, CDbl(forma.TxtValor.Text))
			DocumentoG.IntDDescuento = If(forma.TxtDescuento.Text = "", 0, CDbl(forma.TxtDescuento.Text))
			DocumentoG.IntSubtotal = If(forma.TxtSubTotal.Text = "", 0, CDbl(forma.TxtSubTotal.Text))
			DocumentoG.IntIva = If(forma.TxtIva.Text = "", 0, CDbl(forma.TxtIva.Text))
			DocumentoG.IntVrImpuesto1 = If(forma.TxtImpuesto1.Text = "", 0, CDbl(forma.TxtImpuesto1.Text))
			DocumentoG.IntTotal = If(forma.DgTotal.Text = "", 0, CDbl(forma.DgTotal.Text))
			DocumentoG.IntRetFte = If(forma.TxtRetFte.Text = "", 0, CDbl(forma.TxtRetFte.Text))
			DocumentoG.IntRetCree = If(forma.TxtRetCree.Text = "", 0, CDbl(forma.TxtRetCree.Text))
			DocumentoG.IntRetIva = If(forma.TxtRetIva.Text = "", 0, CDbl(forma.TxtRetIva.Text))
			DocumentoG.IntValorPar1 = If(forma.TxtValorPar1.Text = "", 0, CDbl(forma.TxtValorPar1.Text))
			DocumentoG.IntNeto = If(forma.TxtNeto.Text = "", 0, CDbl(forma.TxtNeto.Text))
			DocumentoG.StrObservaciones = forma.Observaciones.Text
			DocumentoG.StrUsuarioGra = Cl_VariablesGlobales.Usuario.Usuario
			DocumentoG.StrTipoCartera = forma.TransaccionG.StrTipoCarteraDef
			DocumentoG.IntBienCubierto = If(forma.ChkExcentoIVa.EditValue, 1, 0)

		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	'realiza las validaciones del documento
	Public Function ValidacionGrabar(ByVal PRespuesta As Respuesta, Optional ByVal Imprimir As Boolean = False) As Boolean
		Dim respuesta As Boolean
		Try
			'InterfazContable = True
			For Each item As String In PRespuesta.IdRespuesta
				Select Case item

					Case 1
						'realiza el calculo del Valor Descuento Financieron


						forma.TxtValor.EditValue = forma.DocumentoG.IntValor
						forma.TxtDescuento.EditValue = forma.DocumentoG.IntDDescuento
						forma.TxtSubTotal.EditValue = forma.DocumentoG.IntSubtotal
						forma.TxtIva.EditValue = forma.DocumentoG.IntIva
						forma.TxtImpuesto1.EditValue = forma.DocumentoG.IntVrImpuesto1
						forma.DgTotal.Text = forma.DocumentoG.IntTotal
						forma.TxtRetFte.Text = forma.DocumentoG.IntRetFte
						forma.TxtRetCree.Text = forma.DocumentoG.IntRetCree
						forma.TxtRetIva.EditValue = forma.DocumentoG.IntRetIva
						forma.TxtNeto.Text = forma.DocumentoG.IntNeto
						forma.TxtValorPar1.Text = forma.DocumentoG.IntValorPar1
						respuesta = True
					Case 2

						Cl_FuncionesForms.MensajeCritico("Fecha no pertenece al Periodo")
						forma.DatFecha.Focus()
						respuesta = False
					Case 3
						Cl_FuncionesForms.MensajeCritico("Fecha del Documento Anterior Superior a Fecha Actual")
						forma.DatFecha.Focus()
						respuesta = False
					Case 4
						Cl_FuncionesForms.MensajeCritico("Fecha del Documento diferente a Fecha Actual")
						forma.DatFecha.Focus()
						respuesta = False
					Case 5
						Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo)
						respuesta = False
					Case 6
						Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva")
						forma.DatFecha.Focus()
						respuesta = False
					Case 7
						Cl_FuncionesBD.ValidaDocumentoReferencia(forma.DocumentoG.IntTransaccion, forma.DocumentoG.StrTercero, forma.DocumentoG.IntDocumento, forma.DocumentoG.IntDocRef)
						Cl_FuncionesForms.MensajeCritico("Documento Referencia ya existe para este tercero   Nro. " & Cl_FuncionesBD.ValidaDocumentoReferencia(forma.DocumentoG.IntTransaccion, forma.DocumentoG.StrTercero, forma.DocumentoG.IntDocumento, forma.DocumentoG.IntDocRef))

						respuesta = False


					Case 20
						Dim PorValor1 As Double = 0

						PorValor1 = forma.TransaccionG.IntPorValParametro1
						Cl_FuncionesForms.MensajeCritico("El Valor ingresado sobrepasa el " & (PorValor1 * 100) & "% como porcentaje máximo permitido")
						forma.TxtValorPar1.Text = Math.Round(forma.TxtSubTotal.Text * PorValor1, Cl_VariablesGlobales.DecimalesValorAdmTot)
						ProcesoGrabar(forma.DocumentoG, forma.TransaccionG)
				End Select
			Next


			Return respuesta
		Catch ex As Exception
			Throw ex
		End Try
	End Function
	Public Shared Sub HacerEnsamble(ByVal PTransaccionP As String, ByVal PIntTransaccionS As String, ByVal PDocumento As Long, ByVal PdatFecha As Date, ByVal PVendedor As String, ByVal PintIncluyeProductoEnsamble As Byte, ByVal PTipoEnsamble As Integer, ByVal PEnsamblexBodega As Byte, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double)

		Cl_Versiones.EstablecerConfiguracionRegional()
		trdEnsamble = New Thread(DirectCast(Sub() Cl_FuncionesGenerales.CreaEnsamble(PTransaccionP, PIntTransaccionS, PDocumento, PdatFecha, PVendedor, PintIncluyeProductoEnsamble, PTipoEnsamble, PEnsamblexBodega, 0, 0), ThreadStart))
		trdEnsamble.IsBackground = True
		trdEnsamble.Start()
		trdEnsamble.Join()
	End Sub

	''' <summary>
	''' Guarda Detalle del documento.
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GuardarDet1() As Boolean
		Try
			If CmdDet.ds.HasChanges Then
				CmdDet.ActualizarDatosVariasTablas()
			End If
			Return True
		Catch ex As Exception
			Return False
		End Try
	End Function

	''' <summary>
	''' Guardar Documento ppal
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GuardarDoc(PContabiliza As Boolean) As Boolean
		Dim str As String
		Try
			LectorDoc.EndEdit()
			If CmdDoc.ds.HasChanges Then
				str = CmdDoc.ActualizarDatosDataSet(CmdDoc.ds, "TB1")
				If str = "OK" Then
					If Cl_VariablesGlobales.InterfazEnlinea And PContabiliza Then
						Dim Proceso As New Cl_Contabilizacion(forma)
						Dim transaccion As HgiComboTabla = New HgiComboTabla()
						transaccion.TxtClave.Text = forma.Transaccion
						Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, transaccion, forma.TxtDocumento.Text, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)

					End If


					LoadObjetos(forma.DocumentoG, forma.TransaccionG)
					If forma.TransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(forma.DocumentoG.IntDocumento) = False) Then
						If forma.TransaccionFacturaE = True Then
							'705165 - Se agrega que totalice de nuevo para que guarde los valores correcto en tabla y se pueda enviar a la DIAN
							TotalizaDocumento()
							Cl_FuncionesGenerales.ConvertirDoc(forma.DocumentoG, forma.TransaccionG.IntActualizaConsecutivo, forma.TransaccionG.IntManConsecutivo)
							'valida que eldocumento no exista en TblFacturaE
							If Cl_FuncionesBD.GetFacturaECampoString(forma.TransaccionG.IntIdTransaccion, forma.DocumentoG.IntDocumento, "IntDocumento") = "" Then
								Cl_FuncionesGenerales.CreaDatosFacturaElectronica(forma.DocumentoG)
							End If
						End If

					End If

					Return True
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
	End Function
	Public Function Eliminar() As Boolean
		If forma.FuncionesBd.EliminaDocumento(forma.Transaccion, CDbl(forma.TxtDocumento.Text), True) Then

			'CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
			'TxtDocumento.Focus()
			forma.BtnTransaccion.Focus()
		End If
	End Function


	''' <summary>
	''' Nuevo Documento.
	''' </summary>
	''' <param name="Foco"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function Nuevo(ByVal Foco As Boolean) As Boolean
		Dim VTransaccion As String
		Dim VDocumento As Long
		Dim DocumentoNuevo As Long
		Try
			VTransaccion = forma.Transaccion
			VDocumento = forma.TxtDocumento.Text
			LectorDoc.AddNew()
			forma.Transaccion = VTransaccion
			forma.TxtDocumento.Text = VDocumento

			forma.DatFecha.EditValue = Now.Date
			Nuevo = Cl_FuncionesBD.ValidaConsecutivoDocumento(forma.Transaccion, forma.TxtDocumento.Text, DocumentoNuevo)
			If MBytControlRangos = 1 Then
				If GIntActualizaConsecutivo = 0 Then

					If Cl_FuncionesDoc.ValidaRangoFactura1(forma.Transaccion, forma.TxtDocumento.Text) = False Then
						Return False
					End If
				End If

			End If

			If Foco Then
				forma.TxtDocumento.Text = DocumentoNuevo
			End If
		Catch ex As Exception
			Throw ex
		End Try


	End Function

	Public Sub ImprimirDoc(ByVal NumRep As Byte, ByVal PCondicionDet As String, Optional ByVal PCopias As Double = 1, Optional ByVal PImpresion As Double = 1, Optional ByVal Prefactura As Boolean = False, Optional ByVal Tercero As String = "")
		Dim i As Integer = 0
		Dim NroCopias As Integer = 0
		Dim FormatoTmp As Integer
		Dim strsql As String
		'InterfazContable = True
		'Verificar que el formato este cargado si no esperar a que se carge

		Try

			If NumRep = 0 Then
				FormatoTmp = IntFormato
				If FormatoTmp <> Cl_FuncionesBD.GetTransaccionCampoLong(StrTransaccion, "IntFormatoFactura") Then
					EstablecerFormatoImpresion(0, False)
				End If
			End If

			'Obtiene el número de veces que se va a imprimir el informe.
			If PCopias = 1 Then
				NroCopias = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntNrCopias")
			Else
				NroCopias = PCopias
			End If


			'If Cl_VariablesGlobales.GrabarAlImprimir And PImpresion = 1 Then
			'    Try
			'        If Cl_FuncionesBD.GetDocumentoCampoInteger(StrTransaccion, forma.TxtDocumento.Text, "Impresiones") = 0 Then
			'            Grabar(True, False)
			'        End If

			'    Catch ex As Exception

			'    End Try

			'End If

			''Valida si la interfaz contable tiene documentos descuadreados para que no imprima el documento
			'If InterfazContable = False Then
			'    Exit Sub
			'End If
			'se valida si es prefactrura
			If Prefactura = False Then
				'se valida si tiene conceutivo al imprimir para ahcer los proceso de asignar concecutivo e interfazar a contabilidad
				If GIntActualizaConsecutivo = 1 And PImpresion = 1 Then
					If ActConsecutivodocumento(True) = False Then
						Exit Sub
					End If

				End If
			End If

			If Tercero <> "" Then
				strsql = "UPDATE TBLDocumentos " & vbCrLf
				strsql += "SET StrTercero='" & Tercero & "'" & vbCrLf
				strsql += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				strsql += "AND IntTransaccion='" & forma.Transaccion & "'" & vbCrLf
				strsql += "AND IntDocumento= " & forma.TxtDocumento.Text & vbCrLf
				Cl_Funciones.EjecutaInstruccion(strsql, 1)
			End If


			If ActualizaVal(NumRep) = 1 Then
				Call Cl_FuncionesDoc.ActualizaDocValores(StrTransaccion, forma.TxtDocumento.EditValue, 1)
			End If

			Do While FormatoCargado(NumRep) = False
			Loop


			Dim Documento As Long
			Documento = CLng(forma.TxtDocumento.Text)

			Dim Rows As New ArrayList()
			Dim j As Integer = 0
			' adicina los registros seleccionados a la lista.
			For j = 0 To forma.DgrDetalle.GridView1.SelectedRowsCount() - 1
				If (forma.DgrDetalle.GridView1.GetSelectedRows()(j) >= 0) Then
					Rows.Add(forma.DgrDetalle.GridView1.GetDataRow(forma.DgrDetalle.GridView1.GetSelectedRows()(j)))
				End If
			Next

			If NroCopias = 0 Then
				Cl_FuncionesBD.SetDocumentoCampoInteger(StrTransaccion, forma.TxtDocumento.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(StrTransaccion, forma.TxtDocumento.Text, "Impresiones") + 1)
			Else
				For i = 0 To NroCopias - 1

					Try
						forma.Informe.ImprimeDocumentoSubReporte1(GetSqlDoc(Documento), GetSqlDetalleDoc(Documento, PCondicionDet, Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep)), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), ImprimeAnexo(NumRep), Destino(NumRep), forma.TxtDocumento.Text, IntFormato, Rows)
						'si es prefactura solo imprime pero no asigna  impresiones al documento
						If Prefactura = False Then
							Cl_FuncionesBD.SetDocumentoCampoInteger(StrTransaccion, forma.TxtDocumento.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(StrTransaccion, forma.TxtDocumento.Text, "Impresiones") + 1)
						End If

					Catch ex As Exception
						Throw ex
					End Try
				Next
			End If

			'Se elimina el formato de impresión del documento
			'Para que no sobre escriba un informe que este en la vista previa.
			IntFormato = -1

		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	Private Function ActCon() As Boolean
		Dim StrSql As String
		Dim PDocumento As Long
		Try
			If forma.TxtDocumento.Text = Cl_VariablesGlobales.NroEstacion Or Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) Then
				PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1

				If MBytControlRangos = 1 Then
					Cl_FuncionesDoc.ValidaRangoFactura1(forma.Transaccion, PDocumento)
				End If
				If Cl_FuncionesBD.ValidaDocumento(forma.Transaccion, PDocumento) Then
					Cl_FuncionesForms.MensajeCritico("Documento ya Asignado, Revisar Consecutivo")
					forma.TxtDocumento.Focus()
					Exit Function
				Else
					StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & forma.Transaccion & "'" & vbCrLf
					StrSql += "And IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					Cl_FuncionesGenerales.ProcesarInventario(forma.Transaccion, PDocumento, forma.DatFecha.EditValue)

					If Cl_VariablesGlobales.InterfazEnlinea Then
						'If forma.TxtDocumento.Text <> Cl_VariablesGlobales.NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) = False Then

						Dim ProcesoC As New Cl_Contabilizacion(forma)
						Dim transaccion As HgiComboTabla = New HgiComboTabla()
						transaccion.TxtClave.Text = forma.Transaccion
						Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, transaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)

						'Return False
					End If
					'End If
				End If




				If MBytManejaEnsamble = 1 Then
					'Cl_FuncionesBD.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(forma.TblTransaccion.TxtClave.Text, "IntTrEnsamble"), Cl_VariablesGlobales.NroEstacion, False)
					Dim TransaccionW As String
					TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(forma.Transaccion, "IntTrEnsamble")



					StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & TransaccionW & "'" & vbCrLf
					StrSql += "And IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)


					Cl_FuncionesGenerales.ProcesarInventario(TransaccionW, PDocumento, forma.DatFecha.EditValue)
					'Dim proceso As New CL_FuncionesInv()
					'               proceso.KardexDocumento(TransaccionW, PDocumento, forma.DatFecha.EditValue)

				End If

				If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion, "intGenDocumentoCar") = 1 Then
					'Cl_FuncionesBD.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(forma.TblTransaccion.TxtClave.Text, "IntTrEnsamble"), Cl_VariablesGlobales.NroEstacion, False)
					Dim TransaccionW As String
					TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(forma.Transaccion, "IntTransaccionGenDocumento")



					StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & TransaccionW & "'" & vbCrLf
					StrSql += "And IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					Cl_FuncionesGenerales.ProcesarInventario(TransaccionW, PDocumento, forma.DatFecha.EditValue)

				End If




				forma.TxtDocumento.Text = PDocumento
			End If

			Return True
		Catch ex As Exception
			Throw ex
		End Try
	End Function



	Public Sub CargaConsecutivo()
		Try
			forma.LblNumDoc.Visible = False
			If GIntActualizaConsecutivo = 1 Then
				forma.TxtDocumento.Text = CInt(Cl_VariablesGlobales.NroEstacion)
				forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion)
				forma.LblNumDoc.Visible = True
			Else
				forma.TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		forma.CambioValor = False
	End Sub
#End Region

#Region "Procedimientos de Calculos"



	''' <summary>
	''' Mostrar las existencias del producto.
	''' </summary>
	''' <remarks></remarks>
	Public Sub MuestraSaldo()
		Dim PProducto As String
		Dim PLote As String
		Dim PTalla As String
		Dim PColor As String
		Dim PBodega As String
		Try
			With forma.DgrDetalle.GridView1
				PProducto = .GetRowCellValue(.FocusedRowHandle, "Producto")
				If PProducto <> Nothing Then
					PLote = .GetRowCellValue(.FocusedRowHandle, "Lote")
					PTalla = .GetRowCellValue(.FocusedRowHandle, "Talla")
					PColor = .GetRowCellValue(.FocusedRowHandle, "Color")
					PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
					'forma.LblExistencia1.Text = "Existencia: " & Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, True)
				End If

			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Calcula el valor del descuento
	''' </summary>
	''' <remarks></remarks>
	Public Sub CalculaVrDescuento()
		Dim IntVrTotal As Double
		Dim IntVrDes As Double
		Dim VIntPdes As Double
		Try
			With forma.DgrDetalle.GridView1
				VIntPdes = .GetRowCellValue(.FocusedRowHandle, "PDes")
				IntVrTotal = .GetRowCellValue(.FocusedRowHandle, "Valor")
				IntVrDes = Int(IntVrTotal * (VIntPdes))
				.SetRowCellValue(.FocusedRowHandle, "VrDes", IntVrDes)
			End With

		Catch ex As Exception
			' Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Public Sub ActualizaFila(ByVal Fila As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs)
		Try
			'        Grabar(False)
			Cl_FuncionesDoc.HabilitaPrecioUnitario(forma.DgrDetalle, IntValorUnitarioTr)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub CalculaValores(ByVal MBytManejaEnsamble As Byte)

		Try

			Cl_FuncionesDoc.Recalcularvalores(forma.DgrDetalle, StrTransaccion, forma.Tercero, forma.DocumentoG, forma.TransaccionG, ValidaDiaSinIva, GBolIvaIncluido, True)
		Catch ex As Exception

		End Try


		'Cl_FuncionesDoc.Recalcularvalores(forma.DgrDetalle, StrTransaccion, forma.TblTercero.TxtClave.Text, forma.TblBodega.TxtClave.Text, forma.DatFecha.EditValue, MBytManejaEnsamble1, GBolIvaIncluido, GbytValidaDescuento, GintAsumeCantidadUno, GBytMensajeMaximo, GBytMensajeMinimo, GintCapturaTotal, forma.TxtPorDescuento.EditValue, GintDescuentoCompuesto, MintControlExistencias, IntValorUnitarioTr, MbytIncrementaSerie, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, NoCantidadFactor, AsignaFactor, GbytImpuesto1)


		' Ojo si no se hace doble no actualiza el iva, revisar
	End Sub



	Private Function PrecioKardex(ByVal PstrProducto As String, ByVal PstrLote As String, ByVal PstrBodega As String) As Double
		Return Cl_FuncionesBD.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, forma.Transaccion, False)
	End Function

	Public Function CargarPrecio(ByVal PstrProducto As String, ByVal PintListaPrecios As Byte, ByVal PdatFecha As Date) As Double
		MintPrecio = 0
		If PintListaPrecios = 0 Then
			PintListaPrecios = 1
		End If
		If PintListaPrecios > 8 Then
			MsgBox("Lista de precios Invalida")
		Else
			MintPrecio = Cl_FuncionesBD.GetProductoPrecio(forma.Bodega, forma.Tercero, PstrProducto, 0, PdatFecha, "0")
		End If
		CargarPrecio = MintPrecio
	End Function

	''' <summary>
	''' Obtiene el sql de los documentos
	''' </summary>
	''' <param name="PDocumento"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetSqlDoc(ByVal PDocumento As Long) As String
		Return Cl_FuncionesFormatos.GetSqlDocumentos(forma.Transaccion, PDocumento, IntFormato)
	End Function

	''' <summary>
	''' SQL Detalle Documentos
	''' </summary>
	''' <returns>SQL DETALLE</returns>
	''' <remarks></remarks>
	Public Function GetSqlDetalleDoc(ByVal PDocumento As Long, ByVal PCondicion As String, PAgrupado As Byte, ByVal PFormato As Integer, ByVal PAgrupaDetalle As Boolean) As String
		Return Cl_FuncionesFormatos.GetSqlDetDoc(forma.Transaccion, PDocumento, PCondicion, PAgrupado, PFormato, PAgrupaDetalle)
	End Function

	''' <summary>
	''' Sql impresion Anexo
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetSqlAnexo(ByVal NumRep As Byte, ByVal PintFormato As Integer, ByVal PDocumento As Long) As String

		Return Cl_FuncionesFormatos.GetSqlAnexo(forma, NumRep, PintFormato, forma.Transaccion, PDocumento)
	End Function
	Private Function XValidaConsecutivoDocumento(ByVal Foco As Boolean) As Boolean

		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion, "IntManConsecutivo") = 1 Then
			Select Case GIntActualizaConsecutivo
				Case 1
					If forma.TxtDocumento.Text <> Cl_VariablesGlobales.NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) = False Then
						Cl_FuncionesForms.MensajeCritico("Consecutivo Invalido")
						If Foco Then
							forma.TxtDocumento.Text = CInt(Cl_VariablesGlobales.NroEstacion)
						End If
						Return False
					End If
				Case Else
					If forma.TxtDocumento.Text <> CType(Cl_FuncionesBD.GetDocumentoConsecutivo(forma.Transaccion), String) + 1 Then

						Cl_FuncionesForms.MensajeCritico("Consecutivo Invalido")
						If Foco Then
							forma.TxtDocumento.Text = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(forma.Transaccion), String) + 1
						End If

						Return False
					End If


			End Select

		End If
		Return True
	End Function


	''' <summary>
	''' Valida la fecha del documento.
	''' </summary>
	''' <param name="Foco"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function ValidaFechaDocumento(ByVal Foco As Boolean) As Boolean
		Dim FechaDoc1 As Date

		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion, "IntContFecha") = 1 Then
			FechaDoc1 = Cl_FuncionesBD.GetDocumentoCampoFecha(forma.Transaccion, forma.TxtDocumento.Text - 1, "DatFecha")
			If Cl_FuncionesFecha.Fecha(FechaDoc1) > Cl_FuncionesFecha.Fecha(forma.DatFecha.EditValue) Then

				Cl_FuncionesForms.MensajeCritico("Fecha del Documento Anterior Superior a Fecha Actual")
				' forma.TabEncabezado.SelectedTabPage = forma.TabEncabezado.TabPages(0)
				forma.DatFecha.Focus()
				Return False

			End If
		End If
		'If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntBloqueoFecha") = 1 Then
		'    If Cl_FuncionesFecha.Fecha(FechaDoc1) <> Cl_FuncionesFecha.Fecha(forma.DatFecha1.EditValue) Then
		'        Cl_FuncionesForms.MensajeCritico( "Fecha del Documento diferente a Fecha Actual")
		'        forma.DatFecha1.Focus()
		'        Return False
		'    End If
		'End If

		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion, "IntBloqueoFecha") = 1 Then
			FechaDoc1 = Cl_FuncionesFecha.Fecha(forma.DatFecha.EditValue)
			If Cl_FuncionesFecha.Fecha(FechaDoc1) <> Cl_FuncionesFecha.Fecha(Date.Now) Then
				Cl_FuncionesForms.MensajeCritico("Fecha del Documento diferente a Fecha Actual")
				forma.DatFecha.Focus()
				Return False
			End If
		End If

		Return True
	End Function

	Public Sub RetiroParcialCaja()
		Dim FrmAbrirCajas As New FrmAbrirCaja(1)
		FrmAbrirCajas.IdCaja = StrCaja
		FrmAbrirCajas.Operacion = 1
		FrmAbrirCajas.ShowDialog()
	End Sub
	Public Sub Recaudos()
		Dim FrmPagos As New FrmPagos(1, StrCaja, Intturno)
		'FrmAbrirCajas.IdCaja = idcaja
		'FrmAbrirCajas.Operacion = 1
		FrmPagos.WindowState = FormWindowState.Maximized
		FrmPagos.ShowDialog()
	End Sub

	''' <summary>
	''' Abre el formulario para un cierre de caja.
	''' </summary>
	''' <remarks></remarks>
	Public Sub CierreCaja()
		Dim FrmAbrirCajas As New FrmAbrirCaja(1)
		FrmAbrirCajas.IdCaja = StrCaja
		FrmAbrirCajas.Operacion = 2

		FrmAbrirCajas.ShowDialog()
		forma.Close()
	End Sub

	''' <summary>
	''' Abre el formulario para un cierre de caja.
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstadoCaja()
		Dim FrmEstadoc As New FrmEstadoCaja(StrCaja, 1)
		FrmEstadoc.ShowDialog()
	End Sub

	''' <summary>
	''' Pago del documento
	''' </summary>
	''' <remarks></remarks>
	Public Sub PagoDocumento()
		'Grabar(True, False)
		Dim Frmpago As New FrmPagoDocTactil(forma.Transaccion, CInt(forma.TxtDocumento.Text), CDbl(forma.DgTotal.Text), forma.Tercero)
		Dim Msg As String = ""
		Dim Tercero As String
		Try
			Frmpago.ShowDialog()

			Tercero = Frmpago.Tercero

			If Frmpago.Estado Then
				'Guardar valores de pago y cambio
				forma.Pago.Text = Frmpago.Pago
				forma.Cambio.Text = Frmpago.Cambio
				forma.TxtNeto.Text = forma.DgTotal.Text
				Grabar(True, False)
				Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, True)
				LoadObjetos(forma.DocumentoG, forma.TransaccionG)

				If forma.TransaccionG.IntOpcionEnvioDianPos > 0 Then

					Dim error_envio As Boolean = False
					Try
						'forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402144")
						If forma.CmdDIAN.Visible = True Then 'CBool(forma.Permisos.Consultar.Tag) = True Then
							If forma.TransaccionFacturaE Then
								Dim enviar_D As Boolean = False
								If forma.TransaccionG.IntOpcionEnvioDianPos = 1 Then
									Cl_Funciones.PararBarraProgreso()
									If Cl_FuncionesForms.MensajeInterrogacion("Transacción configurada para Facturación Electronica." & vbCrLf & vbCrLf & "¿Desea sincronizar este documento con la Dian?", False) = vbYes Then
										enviar_D = True
									End If
								Else
									enviar_D = True
								End If

								If enviar_D = True Then

									'Si manejan consecutivo al imprimir, hace lo necesario para que pueda hacer el envio del documento con el consecutivo correcto
									If GIntActualizaConsecutivo = 1 Then
										If ActConsecutivodocumento(False) = False Then
											Exit Sub
										Else
											forma.DocumentoG.IntDocumento = forma.TxtDocumento.EditValue
										End If

									End If
									Cl_Funciones.IniciarBarrarProgreso("...Procesando Documento...", True, False)
									Cl_FuncionesGenerales.EnvioDocumentoDian(forma.TransaccionG, forma.DocumentoG, error_envio)
								End If
							End If
						End If

						'End If

					Catch ex As Exception
						If ex.Message.Equals("La conversión del tipo 'DBNull' en el tipo 'String' no es válida.") Then
							Cl_FuncionesForms.MensajeCritico("Documento no enviado.")
						Else
							Cl_FuncionesForms.MensajeCritico(ex.Message)
						End If
						error_envio = True
					End Try

				End If
				Cl_Funciones.IniciarBarrarProgreso("Generando Impresión", True, False)
				'imprimir documento
				Cl_FuncionesBD.AbrirCajon(False)
				Try

					ImprimirDoc(0, "", 1, 1, False, Tercero)

				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try


				If forma.TransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(forma.DocumentoG.IntDocumento) = False) Then
					If forma.TransaccionFacturaE = True Then
						'valida que eldocumento no exista en TblFacturaE
						If Cl_FuncionesBD.GetFacturaECampoString(forma.TransaccionG.IntIdTransaccion, forma.DocumentoG.IntDocumento, "IntDocumento") = "" Then
							Cl_FuncionesGenerales.CreaDatosFacturaElectronica(forma.DocumentoG)
						End If
					End If

				End If
				'Cl_Funciones.IniciarBarrarProgreso("[I] Procesando Movimiento", True, False)
				'Cargar el consecutivo si lo maneja
				CargaConsecutivo()
				'Generar nuevo doc
				Dim StrVendedorDef As String
				StrVendedorDef = Cl_FuncionesBD.GetTerceroVendedor(StrTerceroDef)
				Cl_FuncionesBD.CreaDocumento(0, Msg, forma.Transaccion, forma.TxtDocumento.Text, forma.DatFecha.Text, New System.DateTime, "1", "0", 0, 0, StrTerceroDef, "0", StrVendedorDef, 0, "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", StrBodegaDef, "0", Intturno, False, 1, 1, "", "0", Date.Now.Date, Date.Now.Date, "0", "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, forma.TxtPorDescuento.EditValue, 0, StrCaja, 0, 0, 0, 0, 0, 0, False, "0", Date.Now, 0)
				LeerDocumento(forma.Transaccion, forma.TxtDocumento.Text, True)
				LeerCategorias()



			End If
			LeerDocumento(forma.Transaccion, CInt(forma.TxtDocumento.Text), True)
			EstablecerFormato(0, True)

		Catch ex As Exception
			Throw ex
		End Try
	End Sub




#End Region

#Region "Procedimientos de Comportamiento de controles"
	''' <summary>
	''' Habilita los diferentes campos del documento segun los permisos
	''' </summary>
	''' <param name="Paccion"></param>
	''' <param name="PHabilita"></param>
	''' <remarks></remarks>
	Public Sub HabilitarCamposDocumento(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		HabilitarEncabezado(Paccion, PHabilita)
		HabilitarBotones(Paccion, PHabilita)
		HabilitarDetalle(Paccion, forma.CmdGrabar.Enabled)
		HabilitarTotales(Paccion, forma.CmdGrabar.Enabled)

	End Sub

	''' <summary>
	''' Procedimiento al cambiar de fila en el detalle del documento
	''' </summary>
	''' <remarks></remarks>
	Public Sub CambiaFila()
		Dim nreg As Integer = 0

		Try
			nreg = CmdDet.ds.Tables(0).Rows.Count
			nreg = forma.DgrDetalle.GridView1.RowCount - 1
		Catch ex As Exception

		End Try

		Try
			Dim VDes As Double
			Dim VTotal As Double

			If NroRegDocumentos(0) = 0 Or nreg <= NroRegDocumentos(0) Then
				With forma.DgrDetalle.GridView1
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
				If BytMuestraExistencias = 1 Then
					MuestraSaldo()
				End If

			Else
				Cl_FuncionesForms.MensajeAdvertencia("Ha sobrepasado el nro de registros del formato, el cual es: " & NroRegDocumentos(0) & vbCrLf & " Si continua, la impresión se saldrá de los límites establecidos.")
			End If
			'se valida si el documento esta impreso para que no realice el recalculo del documento.
			If Cl_FuncionesBD.GetDocumentoCampoInteger(StrTransaccion, forma.TxtDocumento.Text, "Impresiones") = 0 Then
				TotalizaDocumento()
			End If

		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Sub CambiaColumna(ByVal Columna As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
		Dim PProducto As String = ""
		Dim PUnidad As String = ""
		Dim MValor As String = ""
		Dim PstrCampoAnt As String = ""
		Dim PstrCampo As String = ""
		Try


			BolExiste = True
			With forma.DgrDetalle.GridView1
				Try
					PstrCampoAnt = Columna.PrevFocusedColumn.FieldName
				Catch ex As Exception

				End Try
				Try
					PstrCampo = Columna.FocusedColumn.FieldName
					forma.Celda_Actual = PstrCampo
					If PstrCampo = "Cantidad" Or PstrCampo = "VrUnitario" Then
						If forma.CmdGrabar.Enabled Then
							forma.PnlTeclado.Visible = True
						End If
					Else
						forma.PnlTeclado.Visible = False
					End If
				Catch ex As Exception

				End Try
				Try
					MValor = .GetRowCellValue(.FocusedRowHandle, PstrCampo)
				Catch ex As Exception

				End Try


				Try
					PProducto = .GetRowCellValue(.FocusedRowHandle, "Producto")
				Catch ex As Exception
					PProducto = ""
				End Try

				Try
					PUnidad = .GetRowCellValue(.FocusedRowHandle, "Unidad")
				Catch ex As Exception
					PUnidad = ""
				End Try



				Select Case LCase(PstrCampoAnt)
					Case "producto"
						'MuestraSaldo1(0)
						PProducto = .GetRowCellValue(.FocusedRowHandle, "Producto")
						If Len(PProducto) = 0 Then
							.FocusedColumn = .Columns("Producto")
							Exit Sub

						End If
						.Columns("Vendedor").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetLineaCampoByte(Cl_FuncionesBD.GetProductoCampoString(PProducto, "StrLinea"), "IntVendedorDetalle")
						'Case "bodega"
						'    MuestraSaldo(0)
						'Case "lote"
						'    MuestraSaldo(1)
					Case Else


				End Select

				Try
					PstrCampo = Columna.FocusedColumn.FieldName
				Catch ex As Exception

				End Try



				Select Case LCase(PstrCampo)
					Case "Cantidad"

						If GintAsumeCantidadUno = 1 And forma.DgrDetalle.GridView1.IsNewItemRow(.FocusedRowHandle) = True Then

							Dim CantBase As Double
							Dim CapCant As Byte

							CapCant = Cl_FuncionesBD.GetProductoCampoByte(PProducto, "IntCapturaCantidad")

							If CapCant = 1 Then
								If Cl_VariablesGlobales.PuertoBalanza.TipoPuerto = Cl_VariablesGlobales._TipoPuerto.DataLogic Then
									forma.FuncionesHardware.EscribirPuertoSerial(Cl_VariablesGlobales.PuertoBalanza.ComandoPesa & vbCr)
								Else
									CantBase = Cl_FuncionesBD.LeerPuertoSerialDouble(Cl_VariablesGlobales.PuertoBalanza)
									Ingresacantidad(Columna, CantBase)
								End If


							Else
								CantBase = 1
								Ingresacantidad(Columna, CantBase)
							End If

						End If

					Case "lote"
						If Cl_FuncionesBD.GetProductoCampoByte(PProducto, "IntManLote") = 0 Then
							forma.DgrDetalle.SetVrDefectoGrid("Lote", MValor, True, True, False)
							.FocusedColumn = .Columns("Lote")
							SendKeys.Send("{ENTER}")
						End If


					Case "pdes"
						If DBytCapturaPorDescuento = 2 Then
							SendKeys.Send("{ENTER}")
						End If

					Case "vendedor"
						forma.LblExistencia1.Text = Cl_FuncionesBD.GetVendedorCampoString(MValor, "StrNombre")
					Case "dependencia"
						forma.LblExistencia1.Text = Cl_FuncionesBD.GetVinculadoCampoString(forma.Tercero, MValor, "StrNombre")
					Case Else
						If BytMuestraExistencias = 1 Then
							MuestraSaldo(True)
						End If
				End Select
				If forma.DgrDetalle.ActualizoColumna Then
					CalculaValores(MBytManejaEnsamble)
				End If
				forma.DgrDetalle.ActualizoColumna = False



			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Sub Ingresacantidad(ByVal Columna As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs, ByVal PCantBase As Double)
		Dim PProducto As String = ""
		Dim PUnidad As String = ""
		Dim PLote As String = ""
		Dim PTalla As String = ""
		Dim PColor As String = ""
		Dim Ubicacion As String = ""
		Dim PBodega As String = ""
		Dim Respuesta As Integer
		Dim Mensaje As String = ""
		Dim Cantidad As Double = PCantBase * GintSignoCantidad

		With forma.DgrDetalle.GridView1
			Try
				PLote = .GetRowCellValue(.FocusedRowHandle, "Lote")
			Catch ex As Exception
				PLote = "0"
			End Try

			Try
				PTalla = .GetRowCellValue(.FocusedRowHandle, "Talla")
			Catch ex As Exception
				PTalla = "0"
			End Try

			Try
				PColor = .GetRowCellValue(.FocusedRowHandle, "Color")
			Catch ex As Exception
				PColor = "0"
			End Try


			Try
				Ubicacion = .GetRowCellValue(.FocusedRowHandle, "Ubicacion ")
			Catch ex As Exception
				Ubicacion = "0"
			End Try

			Try
				PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
			Catch ex As Exception
				PBodega = "0"
			End Try

		End With


		If MintValidaCantidad = 1 Then
			If Cl_FuncionesDoc.ValidaCantidad(forma.Transaccion, GBytMensajeMaximo, GBytMensajeMinimo, MintTipoTransaccion, MintControlExistencias, MBytManejaEnsamble, PProducto, PUnidad, PLote, PTalla, PColor, PBodega, Respuesta, Mensaje, Cantidad, forma.TransaccionG.IntCantidadMinima, Ubicacion) < 2 Then

				forma.DgrDetalle.SetVrDefectoGrid("Cantidad", Cantidad, True, True, True)
				forma.DgrDetalle.GridView1.FocusedColumn = forma.DgrDetalle.GridView1.Columns("Cantidad")
				SendKeys.Send("{ENTER}")

			Else
				If Respuesta = 1 Then
					With forma.DgrDetalle.GridView1
						.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
					End With
				End If
				If Respuesta = 2 Then
					forma.DgrDetalle.GridView1.SetColumnError(forma.DgrDetalle.GridView1.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
				End If
			End If
		Else
			forma.DgrDetalle.SetVrDefectoGrid("Cantidad", Cantidad, True, True, True)
			forma.DgrDetalle.GridView1.FocusedColumn = forma.DgrDetalle.GridView1.Columns("Cantidad")
			SendKeys.Send("{ENTER}")

		End If

	End Sub
	Public Sub MuestraSaldo(ByVal PXLote As Boolean)
		Dim PProducto As String
		Dim PLote As String = "0"
		Dim PTalla As String = "0"
		Dim PColor As String = "0"
		Dim PBodega As String = "0"
		Dim SaldoI As Double
		Dim VUSaldoI As Double

		Try
			With forma.DgrDetalle.GridView1
				PProducto = .GetRowCellValue(.FocusedRowHandle, "Producto")


				If PProducto <> Nothing Then
					If PXLote Then
						PLote = .GetRowCellValue(.FocusedRowHandle, "Lote")
						PTalla = .GetRowCellValue(.FocusedRowHandle, "Talla")
						PColor = .GetRowCellValue(.FocusedRowHandle, "Color")
					Else
						PLote = "0"
						PTalla = "0"
						PColor = "0"
					End If

					PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
					'forma.LblExistencia1.Text = "Existencia: " & Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, PXLote)



				End If

				If .IsNewItemRow(.FocusedRowHandle) Then
					'SaldoI = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, True)
					.SetRowCellValue(.FocusedRowHandle, "SaldoI", SaldoI)
					VUSaldoI = Cl_FuncionesBD.GetInventarioCosto(PProducto, PLote, PBodega, forma.Transaccion, False)
					.SetRowCellValue(.FocusedRowHandle, "VUSaldoI", VUSaldoI)

				End If

			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub



	Public Sub Recalcula(ByVal e As System.Windows.Forms.KeyEventArgs)
		Dim PintColumna As Integer
		Dim Campo As String

		With forma.DgrDetalle.GridView1
			forma.DgrDetalle.ActualizoColumna = True
			PintColumna = .FocusedColumn.AbsoluteIndex
			Campo = .Columns(PintColumna).FieldName
			'PStrValor = .GetRowCellValue(.FocusedRowHandle, Campo)
			If Campo = "producto" Then
				PProductoAnt = ""
				'ValidaCampos(Campo, Respuesta, Mensaje, PStrValor, False, True)
				Cl_FuncionesDoc.ValidaCampos(forma.DgrDetalle, StrTransaccion, forma.TxtDocumento.Text, forma.Tercero, "0", forma.Bodega, forma.DatFecha.EditValue, Campo, 0, "", "", False, True, True, forma.TxtPorDescuento.EditValue, forma.TransaccionG, forma.DocumentoG)
				CalculaValores(MBytManejaEnsamble)
			End If
		End With
	End Sub


	Public Sub ValidaTecla(ByVal e As System.Windows.Forms.KeyEventArgs)

		Dim PintColumna As Integer
		Dim Campo As String
		Dim Respuesta As Byte = 0
		Dim PStrValor As String = ""
		Dim Mensaje As String = ""
		Dim BtnGrabar As Boolean = forma.CmdGrabar.Enabled
		'Proceso para modificar las formas de pago cuando el documento ya fue imprimido
		If e.KeyCode = Keys.F3 Then
			If MBytPuntodeVenta = 1 And Cl_FuncionesBD.GetDocumentoCampoDouble(StrTransaccion, forma.TxtDocumento.Text, "Impresiones") > 0 Then
				If MsgBox("Desea modificar la forma de pago ? ", vbYesNo + vbDefaultButton2) = vbYes Then
					forma.CmdGrabar.Enabled = True
				End If
			End If
		End If

		'*******************
		'Dim FormaT As Form = Nothing
		'FormaT = New Teclado()
		'FormaT.Show()
		'*******************

		If forma.CmdGrabar.Enabled = False Then
			Exit Sub
		End If
		Try
			Dim Precio As Double
			Dim Lista As Byte
			Dim Producto As String
			If e.KeyCode = Keys.Tab Then
				With forma.DgrDetalle.GridView1
					Respuesta = 0
					PStrValor = .GetRowCellValue(.FocusedRowHandle, "Producto")
					If PStrValor Is Nothing Then
						Exit Sub
					End If
					PintColumna = .FocusedColumn.AbsoluteIndex
					Campo = .Columns(PintColumna).FieldName
					'PStrValor = .GetRowCellValue(.FocusedRowHandle, Campo)
					If Campo = "producto" Then
						Cl_FuncionesDoc.ValidaCampos(forma.DgrDetalle, StrTransaccion, forma.TxtDocumento.Text, forma.Tercero, "0", forma.Bodega, forma.DatFecha.EditValue, Campo, Respuesta, Mensaje, PStrValor, False, True, True, forma.TxtPorDescuento.EditValue, forma.TransaccionG, forma.DocumentoG)
					End If


					CalculaValores(MBytManejaEnsamble)

				End With
			End If



			With forma.DgrDetalle.GridView1

				Try



					Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
					If .FocusedColumn.Name = "colCantidad" Then
						Select Case e.KeyCode
							Case Keys.F5
								CalculaValores(MBytManejaEnsamble)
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
						If e.Shift = e.Shift Then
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

							If Lista > 0 And Lista <= 8 Then
								Precio = Cl_FuncionesBD.GetProductoPrecio(forma.Bodega, "0", Producto, Lista, Date.Now, "0")
							End If
							If Lista = 11 Then
								Precio = Cl_FuncionesBD.GetProductoUltimoPrecio(forma.Transaccion, Producto, forma.Tercero)
							End If
							If Lista = 12 Then
								Precio = Cl_FuncionesBD.GetProductoUltimoPrecio(forma.Transaccion, Producto, "0")
							End If
							If Lista > 0 Then
								Dim Pmensaje As String = ""

								Cl_FuncionesDoc.ValidaVrUnitario(Producto, .GetRowCellValue(.FocusedRowHandle, "Bodega"), .GetRowCellValue(.FocusedRowHandle, "Lote"), forma.Transaccion, forma.Tercero, "0", forma.DatFecha.EditValue, Precio, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, Respuesta, Pmensaje, GBolIvaIncluido, True, forma.TransaccionG.IntCostoAValidar, GintValidaPrecioMaximo, GBytListaPreciosMaximo)
								If Respuesta <> 2 Then
									forma.DgrDetalle.SetVrDefectoGrid("VrUnitario", Precio, True, True, True)
								End If

							End If
						End If

					End If

				Catch ex As Exception

				End Try


			End With
			If Lista > 0 Then
				CalculaValores(MBytManejaEnsamble)
				Exit Sub
			End If




			If e.KeyCode = Keys.F2 Then
				Grabar(True, False)
				LeerDocumento(forma.Transaccion, forma.TxtDocumento.Text, True)


			End If

			If e.KeyCode = Keys.F3 And forma.PermitePagoPOS = True Then

				If Grabar(True, False) Then
					If MBytPuntodeVenta = 1 Then
						If CDbl(forma.DgTotal.Text) <> 0 Then
							PagoDocumento()
							forma.CmdGrabar.Enabled = BtnGrabar
						Else

							Cl_FuncionesForms.MensajeAdvertencia("Documento Sin Valor")
						End If
					Else

						CargaConsecutivo()
						forma.TxtDocumento.Focus()
					End If
				End If
			End If
			If e.KeyCode = Keys.F9 Then
				BolCuotas = Not (BolCuotas)
				LeerDetalle(forma.Transaccion, forma.TxtDocumento.Text, True)
			End If

			If forma.DgrDetalle.GridView1.FocusedColumn.Name = "colProducto" Then
				If GintAsumeCantidadUno = 1 Then
					If e.KeyCode = Keys.F1 Then
						If GintSignoCantidad = 1 Then
							GintSignoCantidad = -1
							forma.DgrDetalle.GridView1.Appearance.Row.BackColor = Color.Red
						Else
							GintSignoCantidad = 1
							forma.DgrDetalle.GridView1.Appearance.Row.BackColor = Color.White
						End If

					End If
				End If
				If e.KeyCode = Keys.F12 Then
					Dim Strsql As String
					'         Grabar (0)
					Strsql = "UPDATE TblProductos "
					Strsql += "SET TblProductos.IntPrecioUnitario1 = [TblProductos].[Intultimocosto]*( 1 + ([tblproductos].[intporcentaje]/100))"
					Strsql += "From TblProductos INNER JOIN TblDetalleDocumentos ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto "

					Strsql += "WHERE TblDetalleDocumentos.IntTransaccion='" & forma.Transaccion & "'"
					Strsql += "AND TblDetalleDocumentos.IntDocumento=" & Val(forma.TxtDocumento.Text)
					'Cl_Funciones.EjecutaInstruccion(StrSql, 1)







					Strsql = "UPDATE TblProductos  SET TblProductos.IntLiquida = 0"
					'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					Strsql = "UPDATE TblProductos "
					Strsql += "SET TblProductos.IntLiquida = 1"

					Strsql += "From TblProductos INNER JOIN TblDetalleDocumentos ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto "

					Strsql += "WHERE PTblDetalleDocumentos.IntTransaccion = '" & forma.Transaccion & "'"
					Strsql += "AND TblDetalleDocumentos.IntDocumento = " & Val(forma.TxtDocumento.Text)
					'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					Dim FormaW As Form = Nothing
					'FrmReliquidaPrecios.Show(Transaccion.TxtClave.Text, TxtDocumento.EditValue)
					FormaW = New FrmReliquidaPrecios(forma.Transaccion, forma.TxtDocumento.EditValue)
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

			If e.KeyCode = Keys.Delete Then
				TotalizaDocumento()
			End If

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Private Sub TotalizaDocumento()
		'Totales documento
		Dim PrIntValor As Double
		Dim PrIntDescuento As Double
		Dim PrIntSubtotal As Double
		Dim PrIntIva As Double
		Dim PrIntImpuesto1 As Double
		Dim PrIntImpuesto2 As Double
		Dim PrIntTotal As Double
		Dim PrIntRetFte As Double
		Dim PIntRetIva As Double
		Dim PrIntRetCree As Double
		Dim PrIntNeto As Double
		Dim PrIntPuntos As Double
		Dim PrIntValorPar1 As Double


		Try

			PrIntValorPar1 = CDbl(forma.TxtValorPar1.Text)
		Catch ex As Exception
			PrIntValorPar1 = 0
		End Try

		'obtiene la información del Documento
		Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", StrTransaccion, forma.TxtDocumento.Text)
		'convierte el DataTable al objeto
		Dim DocumentoG As TblDocumentos = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()

		'Si esta ingresando y el documento no existe
		If IsNothing(DocumentoG) Then
			DocumentoG = New TblDocumentos()
		End If

		'se valida para que el documento este impreso para que no realice el recalculo del valor del documento
		If DocumentoG.Impresiones = 0 Or forma.TransaccionFacturaE = True Then
			Cl_FuncionesBD.GetTotalesDocumento(forma.TransaccionG, forma.TxtDocumento.Text, forma.Tercero, "0", "0", "0", forma.DatFecha.EditValue, New System.DateTime, 1, 1, 1, PrIntValor, PrIntDescuento, PrIntSubtotal, PrIntIva, PrIntImpuesto1, 0, PrIntPuntos, PrIntTotal, 0, 0, 0, PrIntRetFte, PrIntRetCree, PIntRetIva, 0, PrIntNeto, 0, PrIntValorPar1, 0, 0, 0, 0, 0, 0, 0, PrIntImpuesto2)
			forma.TxtValor.Text = Round(PrIntValor, 0)

			Dim valordiferencia As Integer = 0
			If forma.CambioValor And Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntSumValaTotal") = 1 Then
				Try
					If CDbl(forma.TxtValorPar1.Text) > PrIntValorPar1 Then
						valordiferencia = CDbl(forma.TxtValorPar1.Text) - PrIntValorPar1
						PrIntTotal = PrIntTotal + valordiferencia
						PrIntNeto = PrIntNeto + valordiferencia
					Else
						valordiferencia = PrIntValorPar1 - CDbl(forma.TxtValorPar1.Text)
						PrIntTotal = PrIntTotal - valordiferencia
						PrIntNeto = PrIntNeto - valordiferencia
					End If
					PrIntValorPar1 = CDbl(forma.TxtValorPar1.Text)
				Catch ex As Exception
				End Try
			ElseIf forma.CambioValor Then
				PrIntValorPar1 = CDbl(forma.TxtValorPar1.Text)
			ElseIf DocumentoG.Impresiones > 0 Then
				PrIntValorPar1 = DocumentoG.IntValorPar1 'Cl_FuncionesBD.GetDocumentoCampoInteger(StrTransaccion, forma.TxtDocumento.Text, "IntValorPar1")
				PrIntTotal = DocumentoG.IntTotal
				PrIntNeto = DocumentoG.IntNeto
			End If

			forma.TxtPuntos.Text = PrIntPuntos

			forma.TxtValor.Text = Round(PrIntValor, 0)
			forma.TxtDescuento.Text = Round(PrIntDescuento, 0)
			forma.TxtSubTotal.Text = Round(PrIntSubtotal, 0)
			forma.TxtIva.Text = Round(PrIntIva, 0)

			forma.TxtImpuesto1.Text = Round(PrIntImpuesto1 + PrIntImpuesto2, 0)
			'forma.Txttotal.Text = Round(PrIntTotal1, 0)
			forma.TxtRetFte.Text = Round(PrIntRetFte, 0).ToString
			forma.TxtRetIva.Text = Round(PIntRetIva, 0).ToString
			forma.TxtRetCree.Text = Round(PrIntRetCree, 0).ToString
			forma.TxtNeto.Text = Round(PrIntNeto, 0).ToString
			forma.TxtValorPar1.Text = PrIntValorPar1
		End If
		CL_FuncionesPOS.MostrarGauge(forma.DgTotal, forma.TxtNeto.Text, True)

		'Dim Texto As New HgiText
		'Texto.TipoDato = HgiText.TipoDatos.Valor
		'Texto.Text = Round(PrIntNeto, 0)
		'forma.DgTotal1.Text = Texto.Text

		'forma.DgTotal1.DigitCount = 10
		'forma.DgTotal.DisplayMode = DevExpress.XtraGauges.Core.Model.DigitalGaugeDisplayMode.FourteenSegment




	End Sub

	Private Sub ValidaTopeCaja1()
		forma.FuncionesPos.SetEstadoCaja(StrCaja, 1)
		Dim dtcajas As DataTable
		Dim Saldo As Double
		Dim Tope As Double
		Try
			Tope = Cl_FuncionesBD.GetCajaCampoDouble(StrCaja, "IntValorTope")
			If Tope > 0 Then
				dtcajas = Nothing
				dtcajas = forma.FuncionesPos.GetEstadoCaja(StrCaja)
				If dtcajas.Rows.Count > 0 Then
					With dtcajas
						Saldo = CDbl(.Rows(0)("Saldo"))
					End With
				End If
				If Saldo > Tope Then
					Cl_FuncionesForms.MensajeAdvertencia("Esta sobrepasando el Tope de la caja")
				End If
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub HabilitarBotones(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		'Cl_Versiones.ActivarOpcionesxForm(forma.ControlesActivar, "1021")
		Dim PControl As Object

		For Each PControl In forma.PanelBotones.Controls
			If PControl.tag = True Then
				Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
			End If
		Next
		If Paccion = 2 Then
			If Cl_VariablesGlobales.Reimprimir Then
				If forma.CmdImprimir.Tag = True Then
					forma.CmdImprimir.Enabled = True
					'forma.CmdImprimirLote1.Enabled = True
					'forma.CmdImprimirLote.EvaluarEdicion()
				End If
			End If
		End If

	End Sub

	Public Sub HabilitarEncabezado(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		'Dim pcontrol As System.Windows.Forms.Control
		'Dim j As Integer
		'For j = 0 To forma.TabEncabezado.TabPages.Count - 1
		'    For Each pcontrol In forma.TabEncabezado.TabPages(j).Controls
		'        Cl_FuncionesForms.HabilitarControles(pcontrol, Paccion, PHabilita)
		'    Next
		'Next
	End Sub

	Public Sub HabilitarDetalle(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		'Dim PControl As Object
		'For Each PControl In forma.PanelDetalle.Controls
		'Cl_FuncionesForms.HabilitarControles(PControl, Paccion, PHabilita)
		'Next
		Cl_FuncionesForms.HabilitaControl(forma.DgrDetalle, Paccion, PHabilita)

	End Sub

	Public Sub HabilitarTotales(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		'Dim PControl As Object
		'For Each PControl In forma.PanelTotal.Controls
		'Cl_FuncionesForms.HabilitarControles(PControl, Paccion, PHabilita)
		'Next
		'For Each PControl In forma.PanelTotales1.Controls
		'Cl_FuncionesForms.HabilitarControles(PControl, 1, PHabilita)
		'Next
		'For Each pcontrol In forma.PanelTotales.Controls
		'Cl_FuncionesForms.HabilitarControles(pcontrol, 2, False)
		'Next
	End Sub

#End Region

	Public Function ConverteColumnasAFilas(ByVal dt As DataTable, ByVal mostranombre As Boolean) As DataTable
		Dim dtnew As DataTable = New DataTable()
		Dim i As Integer = 0
		Dim j As Integer = 0
		Dim k As Integer = 0
		Dim dr As DataRow

		Try
			dtnew.TableName = "TB1"
			For i = 0 To dt.Rows.Count - 1
				Try
					dtnew.Columns.Add(Convert.ToString(i))
					dtnew.Columns(i).DataType() = System.Type.GetType("System.Byte[]")
					If mostranombre = True Then
						dtnew.Columns(i).ColumnName = dt.Rows(i)("Descripcion")
					End If
				Catch ex As Exception
					If mostranombre = True Then
						dtnew.Columns(i).ColumnName = dtnew.Columns(i).ColumnName & dt.Rows(i)("Descripcion")
					End If
				End Try
			Next

			For j = 0 To 1 - 1
				Try
					dr = dtnew.NewRow()
					For k = 0 To dt.Rows.Count - 1
						dr(k) = dt.Rows(k)(j)
					Next
					dtnew.Rows.Add(dr)
				Catch ex As Exception

				End Try

			Next
		Catch ex As Exception

		End Try
		Return dtnew

	End Function

	Public Sub registroTactil(ByVal PstrCampo As String)
		Dim i As Integer
		Dim MValor As String = ""
		Dim PUnidad As String = ""
		Dim VrlUnitario As Double
		Dim PorDescuento As Double
		Try

			'With forma.DgrImagenes.GridView1
			'	PstrCampo = .FocusedColumn.FieldName
			'End With


			For i = 0 To CmdImagen.ds.Tables("TB1").Rows.Count
				If CmdImagen.ds.Tables("TB1").Rows(i)("Producto") = PstrCampo Then
					MValor = CmdImagen.ds.Tables("TB1").Rows(i)("Producto")
					PUnidad = Cl_FuncionesBD.GetProductoCampoString(MValor, "StrUnidad")
					VrlUnitario = Cl_FuncionesDoc.ProductoVrUnitario(forma.Bodega, forma.Tercero, "0", MValor, PUnidad, "0", "0", "0", 0, forma.DatFecha.EditValue, GintCapturaTotal, IntValorUnitarioTr, GBolIvaIncluido, forma.Transaccion)
					PorDescuento = forma.TxtPorDescuento.EditValue
					Cl_FuncionesDoc.CreaDetalleDocumentos(forma.Transaccion, forma.TxtDocumento.EditValue, MValor, PUnidad, "0", "0", "0", "0", "0", 1, 1, VrlUnitario, CStr(CmdDet.ds.Tables("TB1").Rows.Count + 1), "0", "0", "0", 1, Now.Date, Now.Date, forma.Bodega, False, 0, PorDescuento, 0, forma.Vendedor, "0", "0", "0", 0, VrlUnitario, "", True, 1, "")

				End If
			Next
		Catch ex As Exception

		End Try



	End Sub

	Public Sub CargarPanel(ByVal dt As DataTable)
		Dim i As Integer = 0

		If IsNothing(dt) = False Then
			forma.GalleryControl1.Gallery.Groups(0).Items.Clear()
			For i = 0 To dt.Rows.Count - 1
				Try
					If dt.Rows(i)("Imangen").ToString() <> "" Then
						forma.GalleryControl1.Gallery.Groups(0).Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Cl_FuncionesBD.Bytes_Imagen(dt.Rows(i)("Imangen")), dt.Rows(i)("Descripcion"), ""))
						forma.GalleryControl1.Gallery.MaxItemWidth = 10
					Else
						forma.GalleryControl1.Gallery.Groups(0).Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Nothing, dt.Rows(i)("Descripcion"), ""))
						forma.GalleryControl1.Gallery.MaxItemWidth = 10
					End If

				Catch ex As Exception

				End Try



			Next
		End If

	End Sub



	Public Sub ImprimirComanda(ByVal NumRep As Byte, ByVal PCondicionDet As String, ByVal NumFormatos As Integer, ByVal StrCondicion As String)
		Dim i As Integer = 0
		Dim NroCopias As Integer = 0
		Dim FormatoTmp As Integer
		''InterfazContable = True
		'Verificar que el formato este cargado si no esperar a que se carge

		Try

			NroCopias = 1

			If NumRep = 0 Then
				FormatoTmp = IntFormato
				If FormatoTmp <> Cl_FuncionesBD.GetTransaccionCampoLong(StrTransaccion, "IntFormatoFactura") Then
					EstablecerFormatoImpresion(0, False)
				End If
			End If

			If ActualizaVal(NumRep) = 1 Then
				Call Cl_FuncionesDoc.ActualizaDocValores(StrTransaccion, forma.TxtDocumento.EditValue, 1)
			End If

			Do While FormatoCargado(NumRep) = False
			Loop


			Dim Documento As Long
			Documento = CLng(forma.TxtDocumento.Text)

			Dim Rows As New ArrayList()

			For i = 0 To NroCopias - 1

				Try
					forma.Informe.ImprimeDocumentoSubReporte1(GetSqlDoc(Documento), GetSqlDetalleDoc(Documento, PCondicionDet, Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep)), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), ImprimeAnexo(NumRep), Destino(NumRep), forma.TxtDocumento.Text, IntFormato, Rows, "0", True, True)


				Catch ex As Exception
					Throw ex
				End Try
			Next

			'Se elimina el formato de impresión del documento
			'Para que no sobre escriba un informe que este en la vista previa.
			IntFormato = -1

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Function SepararCuenta(ByVal Items As DataTable, ByRef Documento As Long) As Boolean

		Dim i As Integer
		Dim IdS As String = ""
		Try
			Dim strsql As String = ""


			Documento = Cl_FuncionesBD.GetDocumentoConsecutivo(forma.Transaccion) + 1


			strsql = "Select IntEmpresa" & vbCrLf
			strsql += ",'" & forma.Transaccion & "'" & vbCrLf
			strsql += "," & CLng(Documento) & vbCrLf
			strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
			strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			strsql += ", DatFecha " & vbCrLf
			strsql += ", DatVencimiento  " & vbCrLf
			strsql += ",'" & 0 & "'"
			strsql += ",StrFormaDePagoDian ,IntTranAux,IntDocRef, " & vbCrLf
			strsql += " 0" & vbCrLf
			strsql += " ,StrTercero,StrDVendedor, IntBodega,IntBodegaDes,IntTurno,IntVinculado,StrTerceroAux,IntDependenciaAux,StrTransportador, StrReferencia , StrReferencia1 ,StrReferencia2 , StrReferencia3 , StrConceptoDocAdicional, StrSucursal , StrCCosto , StrSubCCosto,StrClase,StrMoneda,StrProductoP,StrLoteP,StrLocal,IntTipoDoc,StrTipoEvento,IntCaja,IntCartera,IntCuotas,IntIntervaloCuotas,IntTotalesManual,StrObservaciones,IntValor, InTTotal,IntRetFte,IntRetIva, IntCostoAgregado, IntFletes,IntPorDescuento,DatFecha1,DatFecha2, DatFecha3, DatFecha4"
			strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			strsql += ",'" & Date.Now.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hora) & "'" & vbCrLf
			strsql += ",IntValorPar1" & vbCrLf
			strsql += ",IntValorPar2" & vbCrLf
			strsql += ",IntValorPar3" & vbCrLf
			strsql += ",IntValorPar4" & vbCrLf
			strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
			strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			strsql += ",StrParametroDoc" & vbCrLf
			strsql += ",IntConceptoNotasDian" & vbCrLf
			strsql += ",'" & 0 & "'" & vbCrLf
			strsql += ",'" & 0 & "'" & vbCrLf
			strsql += ",'" & 0 & "'" & vbCrLf
			strsql += "From TblDocumentos" & vbCrLf
			strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			strsql += "And IntTransaccion = '" & forma.Transaccion & "'" & vbCrLf
			strsql += "AND IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
			'se valida que se crea el encabezado del documento
			If Cl_FuncionesBD.TblDocumentosInsertar(strsql, 1, False, Cl_VariablesGlobales.EmpresaActual, forma.Transaccion, forma.TxtDocumento.EditValue, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1) Then


				For i = 0 To Items.Rows.Count - 1
					If IdS = "" Then
						IdS = Items.Rows(i)("Id")
					Else
						IdS = IdS + ", " & Items.Rows(i)("Id")
					End If
				Next
				'se valida si se crea el detalle
				If creardetalleDocumento(IdS, Documento) Then
					'se valida si se elimina los items seleccioandos
					If EliminarProdutosFactura(IdS) Then
						Return True
					Else
						Return False
					End If
				Else
					Return False
				End If
			Else
				Return False
			End If


		Catch ex As Exception
			Throw ex
		End Try
	End Function


	Function creardetalleDocumento(ByVal PStrids As String, ByVal PIntDocumento As Long) As Boolean
		Try
			Dim strsql As String = ""

			strsql = "INSERT INTO  [dbo].[TblDetalleDocumentos]  ([IntEmpresa] ,[IntTransaccion] ,[IntDocumento] ,[StrProducto] ,[StrLote] ,[StrTalla] ,[StrColor] ,[IntBodega] ,[StrSerie]
                                                                   ,[StrSerie1] ,[StrSerie2] ,[IntCantidadDoc] ,[IntCantidad] ,[StrUnidad]  ,[IntFactor] , [IntValorUnitario] ,[IntValorTotal]
                                                                   ,[IntPorDescuento] ,[IntValorDescuento] ,[IntValorIva] ,[IntVrImpuesto1] ,[IntValorCosto]  ,[IntDocRefD] ,[IntCostoAgregado]
                                                                   ,[IntReteFte]   ,[IntGratis]  ,[IntVlrBaseImpto]  ,[IntBienCubierto]    ,[StrUbicacion], [IntVrImpuesto2] )" & vbCrLf


			strsql += "SELECT IntEmpresa ,IntTransaccion , " & PIntDocumento & " ,[StrProducto] ,[StrLote] ,[StrTalla] ,[StrColor] ,[IntBodega] ,[StrSerie]
                                                                   ,[StrSerie1] ,[StrSerie2] ,[IntCantidadDoc] ,[IntCantidad] ,[StrUnidad]  ,[IntFactor] , [IntValorUnitario] ,[IntValorTotal]
                                                                   ,[IntPorDescuento] ,[IntValorDescuento] ,[IntValorIva] ,[IntVrImpuesto1] ,[IntValorCosto]  ,[IntDocRefD] ,[IntCostoAgregado]
                                                                   ,[IntReteFte]   ,[IntGratis]  ,[IntVlrBaseImpto]  ,[IntBienCubierto]    ,[StrUbicacion], [IntVrImpuesto1] " & vbCrLf
			strsql += " From TblDetalleDocumentos   " & vbCrLf
			strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			strsql += "And IntTransaccion = '" & forma.Transaccion & "'" & vbCrLf
			strsql += "AND IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
			strsql += "AND IntId In ( " & PStrids & " )" & vbCrLf

			If Cl_Funciones.EjecutaInstruccion(strsql, 1) = "OK" Then
				Return True
			Else
				Return False
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Function

	Function EliminarProdutosFactura(ByVal PStrids As String) As Boolean
		Try
			Dim strsql As String = ""
			strsql = "Delete From TblDetalleDocumentos " & vbCrLf
			strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			strsql += "And IntTransaccion = '" & forma.Transaccion & "'" & vbCrLf
			strsql += "AND IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
			strsql += "AND IntId In ( " & PStrids & " )" & vbCrLf

			If Cl_Funciones.EjecutaInstruccion(strsql, 1) = "OK" Then
				Return True
			Else
				Return False
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Function

	Private Function ActConsecutivodocumento(ByVal Impresion) As Boolean
		Dim StrSql As String
		Dim PDocumento As Long
		Dim DocAct As Long
		Dim BolInsertaDoc As Boolean = True
		Dim MensajeResp As String = String.Empty

		Try
			Cl_Funciones.IniciarBarrarProgreso("[] Procesando Documento", True, False)
			If forma.TxtDocumento.Text = Cl_VariablesGlobales.NroEstacion Or Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) Then
				Cl_Funciones.IniciarBarrarProgreso("[I] Procesando Documento", True, False)
				PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1

				If MBytControlRangos = 1 Then
					Cl_Funciones.IniciarBarrarProgreso("[II] Procesando Documento", True, False)
					Cl_FuncionesDoc.ValidaRangoFactura1(forma.Transaccion, PDocumento)
				End If

				Cl_Funciones.IniciarBarrarProgreso("[III] Procesando Documento", True, False)
				If Cl_FuncionesBD.ValidaDocumento(forma.Transaccion, PDocumento) Then
					Cl_FuncionesForms.MensajeCritico("Documento ya Asignado, Revisar Consecutivo")
					forma.TxtDocumento.Focus()
					Exit Function
				Else
					DocAct = forma.TxtDocumento.EditValue

					Cl_Funciones.IniciarBarrarProgreso("[IV] Procesando Documento ", True, False)
					Do While BolInsertaDoc
						Dim resp As Integer = Cl_FuncionesDoc.InsertarEncabezadoDocumento(forma.Transaccion, DocAct, PDocumento, MensajeResp)

						If resp = 1 Then
							PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1
						Else
							If resp = 2 AndAlso Cl_VariablesGlobales.IdAplicativo < 23 Then
								Cl_FuncionesForms.MensajeError(MensajeResp)
							End If
							BolInsertaDoc = False
						End If
					Loop

					StrSql = "UPDATE TblDetalleDocumentos Set IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & forma.Transaccion & "'" & vbCrLf
					StrSql += "And IntDocumento = " & DocAct & vbCrLf

					'se valida que el documento nuevo si se haya creado correctamente
					If Cl_FuncionesBD.ValidaDocumento(forma.Transaccion, PDocumento) = False Then
						Return False
					Else
						Cl_Funciones.IniciarBarrarProgreso("[V] Procesando Documento", True, False)
						Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					End If

					'Se actualizan las formas de pago cambiando el temporal por el nuevo documento
					StrSql = "UPDATE TblDocumentosPago Set IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & forma.Transaccion & "'" & vbCrLf
					StrSql += "And IntDocumento = " & DocAct & vbCrLf

					Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					'actualiza el documento de pago temporal cuando es nota credito con el nuevo consecutivo
					StrSql = "UPDATE TblDocpagos SET IntRecibo = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTiporecibo = '" & forma.Transaccion & "'" & vbCrLf
					StrSql += "And IntRecibo = " & forma.TxtDocumento.EditValue & vbCrLf


					Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					If Cl_VariablesGlobales.InterfazEnlinea And Impresion = True Then
						'If forma.TxtDocumento.Text <> Cl_VariablesGlobales.NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) = False Then
						Dim combotransaccion As HgiComboTabla = New HgiComboTabla
						combotransaccion.TxtClave.Text = forma.Transaccion
						If Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, combotransaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing) = False Then
							Return False
						End If
						'End If
					End If


					'If Cl_VariablesGlobales.InterfazEnlinea Then

					'    StrSql = "UPDATE TblConDocumentos SET IntDocumento = " & PDocumento & vbCrLf
					'    StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					'    StrSql += "AND StrComprobante = '" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
					'    StrSql += "And IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
					'    Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					'End If

					If MBytManejaEnsamble = 1 Then
						'Cl_FuncionesBD.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(forma.TblTransaccion.TxtClave.Text, "IntTrEnsamble"), Cl_VariablesGlobales.NroEstacion, False)
						Dim TransaccionW As String
						TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(forma.Transaccion, "IntTrEnsamble")
						Cl_Funciones.IniciarBarrarProgreso("[VI] Procesando Documento", True, False)


						StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
						StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
						StrSql += "AND IntTransaccion = '" & TransaccionW & "'" & vbCrLf
						StrSql += "And IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
						Cl_Funciones.EjecutaInstruccion(StrSql, 1)

						'***753829 - Se hace que genere el proceso de grabar para que cree correctamente el documento auxiliar con el ensamble, no lo hace como pos o documento
						If Impresion = True Then
							'obtiene la información del Documento
							Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", StrTransaccion, PDocumento)
							'convierte el DataTable al objeto
							Dim DocumentoG As TblDocumentos = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()

							Dim cmdcuotas As New Cl_EjecutarSQL()

							Cl_FuncionesGenerales.Grabar(True, False, "0", DocumentoG, forma.TransaccionG, forma.CambioValor, BolExiste, 0, CmdDet, cmdcuotas, False, IntFormato, forma)

							'Dim proceso As New CL_FuncionesInv()
							'proceso.KardexDocumento(TransaccionW, PDocumento, forma.DatFecha.EditValue)
						End If


					End If

					If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion, "intGenDocumentoCar") = 1 Then
						'Cl_FuncionesBD.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(forma.TblTransaccion.TxtClave.Text, "IntTrEnsamble"), Cl_VariablesGlobales.NroEstacion, False)
						Dim TransaccionW As String
						TransaccionW = forma.TransaccionG.IntTransaccionGenDocumento

						Cl_Funciones.IniciarBarrarProgreso("[VII] Procesando Documento", True, False)

						StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
						StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
						StrSql += "AND IntTransaccion = '" & TransaccionW & "'" & vbCrLf
						StrSql += "And IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
						Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					End If

					'se valida si la transacion maneja caso para que actualice el evento
					If forma.TransaccionG.IntCasos = 1 And Impresion = True Then
						Cl_FuncionesBD.ActualziaConcecutivoDocumentoCaso(forma.Transaccion, PDocumento, forma.TxtDocumento.EditValue)
					End If

					If forma.TransaccionG.IntPuntoVenta = 1 Then
						Cl_Funciones.IniciarBarrarProgreso("[VIII] Procesando Documento", True, False)
						Dim TransaccionPago As String
						TransaccionPago = forma.TransaccionG.IntTipoReciboPago
						Cl_FuncionesBD.ActualizaDocumentoPagoPos(TransaccionPago, PDocumento, forma.TxtDocumento.EditValue)
					End If
					'Se elimina el documento temporal
					forma.FuncionesBd.EliminaDocumento(forma.Transaccion, DocAct, False)
					forma.TxtDocumento.Text = PDocumento

					'747935 - Se agrega validacion para que genere la cartera si tiene esta parametrizacion
					'****No se maneja cartera en el pos tactil
					'If forma.DocumentoG.IntCartera = 1 Then

					'    forma.DocumentoG.IntDocumento = PDocumento
					'    If forma.TransaccionG.IntManCuotas = 0 Then
					'        forma.TransaccionG.IntManCuotas = 1
					'    End If

					'    Cl_FuncionesBD.GeneraCuotasDocumento(forma.DocumentoG, forma.TransaccionG)

					'End If
				End If
			Else
				'Se Agrega este proceso por si es consecutivo al imprimir y tiene envio a la DIAN automatico y en el primer proceso ya se creo el documento
				If Impresion = True Then

					PDocumento = forma.TxtDocumento.EditValue
					If Cl_VariablesGlobales.InterfazEnlinea Then
						'If forma.TxtDocumento.Text <> Cl_VariablesGlobales.NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) = False Then
						Dim combotransaccion As HgiComboTabla = New HgiComboTabla
						combotransaccion.TxtClave.Text = forma.Transaccion
						Cl_Funciones.PararBarraProgreso()
						If Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, combotransaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing) = False Then
							Return False
						End If
						'End If
					End If

					If MBytManejaEnsamble = 1 Then

						'obtiene la información del Documento
						Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", StrTransaccion, PDocumento)
						'convierte el DataTable al objeto
						Dim DocumentoG As TblDocumentos = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()

						Dim cmdcuotas As New Cl_EjecutarSQL()

						Cl_FuncionesGenerales.Grabar(True, False, "0", DocumentoG, forma.TransaccionG, forma.CambioValor, BolExiste, 0, CmdDet, cmdcuotas, False, IntFormato, forma)

						'Dim proceso As New CL_FuncionesInv()
						'proceso.KardexDocumento(TransaccionW, PDocumento, forma.DatFecha.EditValue)

					End If

					'se valida si la transacion maneja caso para que actualice el evento
					If forma.TransaccionG.IntCasos = 1 Then
						Cl_FuncionesBD.ActualziaConcecutivoDocumentoCaso(forma.Transaccion, PDocumento, forma.TxtDocumento.EditValue)
					End If

				End If
			End If
			Return True
		Catch ex As Exception
			Throw ex
		End Try
	End Function

End Class
