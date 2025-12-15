Imports FworkHgi
Imports System.IO
Imports System.Threading
Imports System.Math
Imports System.Drawing
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports HGIFe

''' <summary>
''' Clase general controladora del punto de venta.
''' </summary>
''' <remarks></remarks>
Public Class Ctrl_DocumentosPos

#Region "Variables de Clase"
	Public forma As FrmDocumentosPos


	Public ControlesActivar(8) As Cl_Versiones.ControlesHgi
	Public LectorDoc As BindingSource
	Public CmdDoc As Cl_EjecutarSQL
	Public CmdDet As Cl_EjecutarSQL

	'Dim Informe2 As New Cl_Informes
	Dim IntPorcentaje As Double


	Public MbytIncrementaSerie As Byte
	Public GIntActualizaConsecutivo As Byte
	Public GBolIvaIncluido As Boolean
	Public MBytPedido As Byte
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
	Dim GintImpuesto2 As Byte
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
	Dim GintCapturaCartera As Byte
	Dim GintDefaultCartera As Byte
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
	Public SubReporteAnexo2 As SubInformeCartera
	Public ImprimeAnexo(NumF) As Boolean
	Public Agrupa(NumF) As Byte
	Public AgrupaDetalle(NumF) As Boolean
	Public ActualizaVal(NumF) As Byte
	Public Destino(NumF) As Integer
	Public AnexoSoloTr(NumF) As Boolean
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
	Public StrCaja As String = ""
	Public Intturno As Integer = 0
	Public StrTransaccioninicial As String
	Dim InterfazContable As Boolean = True

	Dim PProductoAnt As String
	Dim xGintCarteraXTipo As Byte
	Dim EstadoTr As Byte
	Dim InactivoBtnDian As Boolean
	Public ValidaDiaSinIva As Boolean
	Public ProcesoConvertirFE As Boolean = False
	Public Contador As Integer
	Public EmpresaG = New ConexionDatosHGInet.TblEmpresas
	Public MostrarFormticket As Boolean = False
	Public LecturaTicket As Boolean = False
	Public VentanaPago As Boolean = False
#End Region

#Region "Procedimientos de Operaciones"

	''' <summary>
	''' Constructor
	''' </summary>
	''' <param name="form"></param>
	''' <remarks></remarks>
	Public Sub New(ByVal form As FrmDocumentosPos)
		forma = form
		CmdDet = New Cl_EjecutarSQL()

		Dim Empresa As DataTable = Cl_FuncionesBD.GetTabla("TblEmpresas", Cl_VariablesGlobales.EmpresaActual)

		EmpresaG = Empresa.DataTableToList(Of TblEmpresas)().FirstOrDefault()

	End Sub

	''' <summary>
	''' Load del Formulario Ppal forma
	''' </summary>
	''' <remarks></remarks>
	Public Sub LoadFormulario()
		'CtrlForma.StrSerie1 = Cl_FuncionesBD.GetEmpresaCampoString("StrDescSerie1")
		'Cl_FuncionesForms.RecorreControlesForma(forma, False, 1)
		Try


			forma.TblTransaccion.Focus()

			HabilitarBotones(1, False)
			forma.CmdSalir.Enabled = True





			ControlesActivar(0).pcontrol = forma.CmdGrabar
			ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar
			ControlesActivar(1).pcontrol = forma.CmdImprimir
			ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Imprimir
			ControlesActivar(2).pcontrol = forma.CmdUnirDocs
			ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Imprimir
			ControlesActivar(3).pcontrol = forma.CmdComanda
			ControlesActivar(3).popcion = Cl_Versiones.AccionFrm.Imprimir
			ControlesActivar(4).pcontrol = forma.CmdEliminar
			ControlesActivar(4).popcion = Cl_Versiones.AccionFrm.Eliminar
			ControlesActivar(5).pcontrol = forma.CmdAnular
			ControlesActivar(5).popcion = Cl_Versiones.AccionFrm.Anular
			'ControlesActivar(5).pcontrol = forma.CmdGestion
			'ControlesActivar(5).popcion = Cl_Versiones.AccionFrm.Gestion
			'controlesActivar(5).pOculta = True

			ControlesActivar(6).pcontrol = forma.CmdPago
			ControlesActivar(6).popcion = Cl_Versiones.AccionFrm.Editar
			ControlesActivar(7).pcontrol = forma.CmdAbrirCajon
			ControlesActivar(7).popcion = Cl_Versiones.AccionFrm.Editar
			ControlesActivar(8).pcontrol = forma.CmdImprimirLote
			ControlesActivar(8).popcion = Cl_Versiones.AccionFrm.Imprimir

			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 4
					Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40213")
				Case Else
					Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40213")

			End Select

			forma.DgrDetalle.ListaValidacion = ({"Cantidad", "VrUnitario", "Sucursal", "CCosto", "SubCCosto", "Vendedor"})
			'Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "1021")
			'HabilitarCamposDocumento(1, False)
			forma.Location = New Point(0, 0)
			forma.Size = New Size(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height)
			forma.TopMost = False
			forma.TblTransaccion.LblNombre.ForeColor = Color.White
			forma.TblTercero.LblNombre.ForeColor = Color.White
			forma.TblVendedor1.LblNombre.ForeColor = Color.White
			forma.TblBodega.LblNombre.ForeColor = Color.White
			forma.TxtDocumento.Text = 0
			forma.DgrDetalle.Enabled = False
			If Cl_VariablesGlobales.IdEdicion <= 2 Then
				forma.ChkCartera.Checked = False
				forma.ChkCartera.Visible = False
				forma.LblVence.Visible = False
				forma.DatVence.Visible = False
			End If
			forma.DatFecha.EditValue = Now.Date
			forma.BtnConvertirDoc.Visible = False

			'Valida permisos para los botones de Estado de caja, Recuados, Retiro y cerrar caja
			forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402133")
			forma.CmdEstadoCaja1.Visible = CBool(forma.Permisos.Consultar.Tag)

			forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402134")
			forma.CmdRecaudos.Visible = CBool(forma.Permisos.Consultar.Tag)

			forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402135")
			forma.CmdRetiro.Visible = CBool(forma.Permisos.Consultar.Tag)

			forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402136")
			forma.CmdCerrarCaja.Visible = CBool(forma.Permisos.Consultar.Tag)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' Valida la transacción y sus campos
	''' </summary>
	''' <remarks></remarks>

	Public Sub ValidaTransaccion(consecutivo As Boolean)
		Try
			forma.PDocumentoG = New ConexionDatosHGInet.TblDocumentos
			forma.PTransaccionG = New ConexionDatosHGInet.TblTransacciones
			StrTransaccion = forma.TblTransaccion.TxtClave.Text

			'obtiene la información de la transacción
			Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", StrTransaccion)
			If Transaccion.Rows.Count = 0 Then
				forma.TblTransaccion.Focus()
				Cl_FuncionesForms.MensajeCritico("Transaccion invalida")
				Exit Sub
			End If
			'convierte el DataTable al objeto
			forma.PTransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			MBytPuntodeVenta = forma.PTransaccionG.IntPuntoVenta

			If forma.PTransaccionG.IntCausacion <> 1 Then
				Cl_FuncionesForms.MensajeCritico("Transaccion invalida")
				forma.TblTransaccion.Focus()
				Exit Sub
			End If

			If MBytPuntodeVenta = 0 Then
				Cl_FuncionesForms.MensajeCritico("Transaccion No Configurada Para Punto de Venta")
				HabilitarBotones(1, False)
				forma.TblTransaccion.Focus()
				Exit Sub
			End If

			forma.TxtDocumento.Properties.ReadOnly = False
			forma.TblTercero.Enabled = True
			forma.DatFecha.Enabled = True
			forma.Observaciones.Enabled = True


			forma.TblParametro1.titulo = Cl_VariablesGlobales.DocParametro1
			forma.TblParametro1.Enabled = forma.PTransaccionG.IntParametro1
			MbytIncrementaSerie = forma.PTransaccionG.IntIncrementaSerie
			IntValorUnitarioTr = forma.PTransaccionG.IntPrecioUnitario
			MintTipoTransaccion = forma.PTransaccionG.IntTipoTransaccion
			GIntActualizaConsecutivo = forma.PTransaccionG.IntActualizaConsecutivo
			MBytReversaCartera = forma.PTransaccionG.IntRevCartera
			MBytPedido = forma.PTransaccionG.IntPedido
			StrBodegaDef = forma.PTransaccionG.StrBodegaDef
			StrTerceroDef = forma.PTransaccionG.StrTerceroDef
			MbytBodega = forma.PTransaccionG.IntBodega
			MbytVendedor = forma.PTransaccionG.IntVendedor
			MbytVendedorUsr = forma.PTransaccionG.IntVendedorUsuario
			GBytDescuento = forma.PTransaccionG.IntDescuento
			If GBytDescuento = 2 Then
				GBytDescuento = 0
			End If

			forma.TxtPorDescuento.Enabled = GBytDescuento
			forma.TxtDescuento.Enabled = GBytDescuento
			forma.LblPorDescuento.Enabled = GBytDescuento
			MbytDescuentoFin = forma.PTransaccionG.IntDescuentoFin
			MbytDependencia = forma.PTransaccionG.IntVinculado
			GBolIvaIncluido = forma.PTransaccionG.IntIvaIncluido
			GbytImpuesto1 = forma.PTransaccionG.IntManImpuesto1
			GbytImpuesto2 = forma.PTransaccionG.IntManImpuesto2
			GbytDecimalesTr = forma.PTransaccionG.IntDecimalesDet
			MintControlExistencias = forma.PTransaccionG.IntControlExistencias
			MintValidaCosto = forma.PTransaccionG.IntValidaCosto
			MintValidaCantidad = forma.PTransaccionG.IntValidaCantidad
			GintActualizaIvaIncluido = forma.PTransaccionG.IntActualizaIvaIncluido
			MBytCapturaEncabezado = forma.PTransaccionG.IntCapturaEncabezado
			MBytCapturaFormaPago = forma.PTransaccionG.IntFormaPagoCap
			MbytManejaSerie = forma.PTransaccionG.IntManSerie
			MbytManejaSerie1 = forma.PTransaccionG.IntManSerie1
			MbytManejaDocRefD = forma.PTransaccionG.IntManDocRefD
			MBytManejaEvento = forma.PTransaccionG.IntManEvento
			MBytManejaFactor = forma.PTransaccionG.IntManFactor
			StrFactorTexto = forma.PTransaccionG.StrFactorTexto
			NoCantidadFactor = forma.PTransaccionG.IntNoCantidadFactor
			MIntFactorFactor = forma.PTransaccionG.IntFactorFactor
			MbytManejaCuotas = forma.PTransaccionG.IntManCuotas
			MBytControlRangos = forma.PTransaccionG.IntControlRangos
			MbytValidaDocRef = forma.PTransaccionG.IntValidaDocRef
			MBytMenudeo = forma.PTransaccionG.IntManMenudeo
			MbytPermiteAjuste = forma.PTransaccionG.IntPermiteAjuste
			MbytPermitePago = forma.PTransaccionG.IntPermitePago
			MBytTerceroRfcia = forma.PTransaccionG.IntTerceroRfcia
			MBytGeneraDocumentoAuxiliar = forma.PTransaccionG.IntGenDocumento
			MBytManejaEnsamble = forma.PTransaccionG.IntManEnsamble
			'MbytGenDocumentoCar1 = forma.PTransaccionG.intGenDocumentoCar

			MBytProductoP = forma.PTransaccionG.IntProductoProduccion
			GintAsumeCantidadUno = forma.PTransaccionG.IntCantidadUno
			GintMuestraCosto = forma.PTransaccionG.IntMuestraCosto
			DBytCapturaDescuento = forma.PTransaccionG.IntCapturaDescuento
			DBytCapturaPorDescuento = forma.PTransaccionG.IntCapPorDescuento
			GintTotalesManual = forma.PTransaccionG.IntTotalesManual
			'xGintCarteraXTipo = forma.PTransaccionG.intCarteraXTipo
			GintMuestraFecha1 = forma.PTransaccionG.IntFecha1
			GintMuestraFecha2 = forma.PTransaccionG.IntFecha2
			'GintCapturaTemporal = forma.PTransaccionG.intCapTempo
			GintCapturaCosto = forma.PTransaccionG.IntCapturaCosto
			GbytManReferencia = forma.PTransaccionG.IntManReferencia
			GbytManReferencia1 = forma.PTransaccionG.IntManReferencia1
			GbytManReferencia2 = forma.PTransaccionG.IntManReferencia2
			GbytManReferencia3 = forma.PTransaccionG.IntManReferencia3
			'GintBodegaXTercero = forma.PTransaccionG.intBodegaXTercero
			'GintBodegaTXTercero = forma.PTransaccionG.intBodegatXTercero
			GintIncluyeProductoEnsamble = forma.PTransaccionG.IntIncluyeProductoEnsamble
			GintFleteNoBases = forma.PTransaccionG.IntFleteNoBases
			GintPuntos = forma.PTransaccionG.IntManejaPuntos
			GintMuestraTexto1 = forma.PTransaccionG.IntMuestraTexto1
			GintImpuesto1 = forma.PTransaccionG.IntManImpuesto1
			GintImpuesto2 = forma.PTransaccionG.IntManImpuesto2
			GintBodegaAux = forma.PTransaccionG.IntBodegaAux
			'GintDescuentoCompuesto = forma.PTransaccionG.IntDescuentoLinea
			GintCapturaTotal = forma.PTransaccionG.IntCapturaTotal
			GintAjuste = forma.PTransaccionG.IntAjuste
			'GintMuestraCantidad1 = forma.PTransaccionG.intMuestraCantidad
			GintCapturaCartera = forma.PTransaccionG.IntCapCartera
			GintDefaultCartera = forma.PTransaccionG.IntDefaultCartera
			GintDocumentoAuxTerceroAux = forma.PTransaccionG.IntDocumentoAuxTerceroAux
			GintValidaPrecio = forma.PTransaccionG.IntValidaPrecio1
			GintValidaPrecioMaximo = Cl_FuncionesBD.GetTransaccionCampoByte(forma.PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo") 'forma.TransaccionG.IntValidaPrecioMaximo
			GBytManejaFechas = forma.PTransaccionG.IntFechas
			GBytCantidadHoras = forma.PTransaccionG.IntCantidadHoras
			GBytBloqueaPrecioMenorCosto = forma.PTransaccionG.IntBloqueaPrecioMenorCosto
			GBytListaPreciosMinimo = forma.PTransaccionG.IntListaPreciosMinimo
			GBytListaPreciosMaximo = Cl_FuncionesBD.GetTransaccionCampoByte(forma.PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo") 'forma.TransaccionG.IntListaPreciosMaximo
			GBytTipoEvento = forma.PTransaccionG.IntTipoEvento
			GBytMoneda = forma.PTransaccionG.IntMoneda
			GBytManMoneda1 = forma.PTransaccionG.IntManMoneda
			GbytSucursalDeta = forma.PTransaccionG.IntSucursalDet
			GbytCCostoDet = forma.PTransaccionG.IntCCostoDet
			GbytSubCCostoDet = forma.PTransaccionG.IntSubCCostoDet
			GbytVendedorDet = forma.PTransaccionG.IntVendedorDet
			GbytTerceroDet = forma.PTransaccionG.IntTerceroDet
			BytVinculadoDet = forma.PTransaccionG.IntVinculadoDet
			BytMuestraExistencias = forma.PTransaccionG.IntMuestraExistencias
			GbytValidaDescuento = forma.PTransaccionG.IntValidaPorDescuento
			GbytAlfaRef1 = forma.PTransaccionG.IntAlfaRef1
			GbytAlfaRef2 = forma.PTransaccionG.IntAlfaRef2
			Gbytalfaref3 = forma.PTransaccionG.IntAlfaRef3
			'forma.CmdImportar.visible = forma.PTransaccionG.IntImportar

			' Se elimina la data de la lista de conceptos Dian para que cada vez que se cambie de transacción busque la lista que corresponda
			forma.TxtConceptosDIAN.CboDatos.Properties.Items.Clear()

			GBytValParametro1A = forma.PTransaccionG.IntValParametro1
			GStrValParametro1 = forma.PTransaccionG.StrValParametro1
			GIntPorValParametro1A = forma.PTransaccionG.IntPorValParametro1
			GBytValParametro2 = forma.PTransaccionG.IntValParametro2
			GStrValParametro2 = forma.PTransaccionG.StrValParametro2
			GIntPorValParametro2 = forma.PTransaccionG.IntPorValParametro2
			GBytValParametro3 = forma.PTransaccionG.IntValParametro3
			GStrValParametro3 = forma.PTransaccionG.StrValParametro3
			GIntPorValParametro3 = forma.PTransaccionG.IntPorValParametro3
			GBytValParametro4 = forma.PTransaccionG.IntValParametro4
			GStrValParametro4 = forma.PTransaccionG.StrValParametro4
			GIntPorValParametro4 = forma.PTransaccionG.IntPorValParametro4

			GBytFletes = forma.PTransaccionG.IntFletes
			GBytFleteXCiudad = forma.PTransaccionG.IntFleteXCiudad

			GBytCostoAgregado = forma.PTransaccionG.IntCostoAgregado
			GBytControlFechaLote = forma.PTransaccionG.IntControlFechaLote
			GBytMensajeMaximo = forma.PTransaccionG.IntMensajeMAx
			GBytMensajeMinimo = forma.PTransaccionG.IntMensajeMin
			GBytBloqueoFecha = forma.PTransaccionG.IntBloqueoFecha
			GbytBodegaDet = forma.PTransaccionG.IntBodegaDet
			'GbytControlCambios = forma.PTransaccionG.intControlCambios
			GbytDescripcion1 = forma.PTransaccionG.IntCargaDescripcion1
			MbytManejaDocRef = forma.PTransaccionG.IntDctoRef
			GBytImpresionLote = forma.PTransaccionG.IntImpresionLote
			AsignaFactor = forma.PTransaccionG.IntAsignaFactor
			EstadoTr = forma.PTransaccionG.IntEstado

			If Cl_VariablesGlobales.IdEdicion <= 2 Then
				GintPuntos = 0
			End If


			forma.TblVendedor1.Enabled = MbytVendedor
			If MbytVendedorUsr = 1 Then
				forma.TblVendedor1.Enabled = False

			End If
			forma.TblBodega.Enabled = MbytBodega
			forma.TblFDePagoDian.Enabled = forma.PTransaccionG.IntForPagoDIAN
			forma.ChkCartera.Checked = GintDefaultCartera
			forma.ChkCartera.Enabled = GintCapturaCartera
			forma.LblVence.Visible = forma.ChkCartera.Checked
			forma.DatVence.Visible = forma.ChkCartera.Checked
			forma.TxtPuntos.Visible = False
			If GintPuntos > 0 Then
				forma.TxtPuntos.Visible = True
			End If

			forma.LblPuntos.Visible = forma.TxtPuntos.Visible
			'se valida si la transaccion reversa cartera 
			If MBytReversaCartera Then
				forma.TxtTransRef.Enabled = True
				forma.DocRef1.TipoDato = HgiText.TipoDatos.NumSf
			Else
				forma.TxtTransRef.Enabled = False
				forma.DocRef1.TipoDato = HgiText.TipoDatos.Texto
			End If

			forma.DocRef1.Enabled = MbytManejaDocRef
			'forma.TxtTransRef.Enabled = MBytReversaCartera

			'forma.TblDependencia.Enabled = MbytDependencia
			'forma.ChkIvaIncluido.Checked = GBolIvaIncluido
			'forma.TblTransportador.Enabled = GBytFleteXCiudad

			'Cargar el consecutivo si lo maneja
			If consecutivo = True Then
				CargaConsecutivo()
			End If


			'Establecer formato de impresion
			NumF = Cl_FuncionesBD.GetFormatosTransaccion(forma.TblTransaccion.TxtClave.Text)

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
			IntFormato = forma.PTransaccionG.IntFormatoFactura
			'EstablecerFormato(0)
			'EstablecerFormatosTransaccion(1)

			forma.LblImpuesto1.Visible = GbytImpuesto1
			forma.TxtImpuesto1.Visible = GbytImpuesto1

			forma.TxtValorPar1.Enabled = True
			forma.TxtValorPar1.Visible = GBytValParametro1A
			forma.LblValorPar1.Visible = GBytValParametro1A
			forma.LblValorPar1.Text = GStrValParametro1

			If forma.PTransaccionG.IntTipoDocumentoElectronico <> 0 And forma.PTransaccionG.IntTipoDocumentoElectronico <> 6 Then
				If forma.PTransaccionG.IntEstadoFacturaE <> 0 Then
					forma.TransaccionFacturaE = True

				End If
			ElseIf forma.TransaccionFacturaE = True Then
				forma.TransaccionFacturaE = False

			End If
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
		Try
			Reporte(NumRep) = New InformeDocumentosHgi
			SubReporteDetalleDoc(NumRep) = New SubInformeDetalleDoc
			SubReporteAnexo(NumRep) = New SubInformeCartera


			Try
				If FormatoDestinoRuta Then
					'Formato 
					IntFormato = forma.PTransaccionG.IntFormatoFactura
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

				Cl_VariablesGlobales.TipoAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntTipoCartera")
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
					Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato1")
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


			End Try
		Catch ex As Exception
			Select Case Runtime.InteropServices.Marshal.GetHRForException(ex)
				Case -2146233040
					ex = Nothing
			End Select
			'If ex = vbEmpty Then
			'    Select Case ex.Message
			'        Case "Subproceso anulado.", "Referencia a objeto no establecida como instancia de un objeto", "Thread was being aborted"
			'            Dim xx As Object
			'            xx = Runtime.InteropServices.Marshal.GetHRForException(ex)
			'            ex = Nothing
			'        Case Else
			'            Cl_FuncionesForms.MensajeCritico(ex.Message)
			'    End Select
			' End If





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
		Dim Pformato3 As Byte()

		Reporte2 = New InformeDocumentosHgi
		SubReporteDetalleDoc2 = New SubInformeDetalleDoc
		SubReporteAnexo2 = New SubInformeCartera

		Try
			If FormatoDestinoRuta Then
				'Formato 
				IntFormato2 = forma.PTransaccionG.IntFormato2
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
			'IntImprimeAnexo
			ImprimeAnexo(0) = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitImprimeCartera")
			ActualizaVal(0) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntActualizaValores")
			Agrupa(0) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntAgrupa")
			AgrupaDetalle(0) = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "IntAgrupaDetalle")

			'Informe Ppal
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato2, "ByteFormato")
			'Subreporte Detalle
			Pformato2 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato2, "ByteFormato2")


			'Tipode formato
			IntTipoFormato(0) = 1
			'Si se arma el datalle en el grupo
			GrupoDetalle(0) = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitDetalleGrupo")

			'Crar memory strem a partir de array de bytes
			Dim Pstrem1 As New MemoryStream(Pformato)
			Dim Pstrem2 As New MemoryStream(Pformato2)
			Reporte2.LoadLayout(Pstrem1)
			SubReporteDetalleDoc2.LoadLayout(Pstrem2)


			If ImprimeAnexo(0) Then
				'Subreporte Anexo
				Cl_VariablesGlobales.TipoAnexo(0) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntTipoCartera")
				Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato1")
				Dim Pstrem3 As New MemoryStream(Pformato3)
				SubReporteAnexo2.LoadLayout(Pstrem3)
			End If



			Try
				FormatoCargado(0) = True
				trd(0).Abort()
			Catch ex As Exception

			End Try

		Catch ex As ArgumentNullException
			FormatoCargado(0) = True
		Catch ex As ThreadAbortException
			FormatoCargado(0) = True

		Catch ex As Exception
			Throw ex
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

				'*****validar si viene de convertir
				If ProcesoConvertirFE = True Then
					StrTransaccion = PTransaccion
				End If

				Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", StrTransaccion)
				forma.PTransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

				MBytPuntodeVenta = forma.PTransaccionG.IntPuntoVenta
				If MBytPuntodeVenta = 0 Then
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
				MBytPuntodeVenta = forma.PTransaccionG.IntPuntoVenta

				If MBytPuntodeVenta = 1 Then
					forma.CmdGrabar.Enabled = True
				End If

			End If


			'Valida si el documento ya se sincronizo a la DIAN y fue rechazado permite su modificaciòn si retorna falso no permite edicion
			If Cl_FuncionesBD.ValidaModificarDocumento(PTransaccion, PDocumento) = False Then
				HabilitarCamposDocumento(2, False)
				forma.CmdDIAN.Enabled = False
				InactivoBtnDian = True
				'se valida si el documento no hassido impreso para activar boton imprimir
				If Cl_FuncionesBD.GetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones") = 0 Then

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

			'se valida si activa el boton de Impresion Lote
			forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102115")
			If CBool(forma.Permisos.Consultar.Tag) = True Then
				If forma.PTransaccionG.IntImpresionLote Then
					forma.CmdImprimirLote.Visible = True
				Else
					forma.CmdImprimirLote.Visible = False
				End If
			Else
				forma.CmdImprimirLote.Visible = False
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
		If forma.TblTransaccion.TxtClave.Text = "" Then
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
			StrSql += ",StrFormaDePagoDian As FormaDePagoDian" & vbCrLf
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
			StrSql += ",IntConceptoNotasDian  As ConceptoNotasDian" & vbCrLf
			StrSql += ",StrParametroDoc As ParametroDoc" & vbCrLf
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
			StrSql += ",IntBienCubierto  As BienCubierto" & vbCrLf

			StrSql += " FROM TblDocumentos" & vbCrLf
			StrSql += " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
			StrSql += " And IntTransaccion = '" & Ptransaccion & "'"
			StrSql += " And IntDocumento = " & Pdocumento

			LectorDoc = New BindingSource
			CmdDoc = New Cl_EjecutarSQL(1)

			With forma
				.TblTransaccion.TxtClave.DataBindings.Clear()
				.TxtDocumento.DataBindings.Clear()
				.TblTercero.TxtClave.DataBindings.Clear()
				.TblVendedor1.TxtClave.DataBindings.Clear()
				.ChkCartera.DataBindings.Clear()
				.TxtPorDescuento.DataBindings.Clear()
				.DatFecha.DataBindings.Clear()
				.DatVence.DataBindings.Clear()
				.TxtValor.DataBindings.Clear()
				.TxtNeto.DataBindings.Clear()
				.TxtDescuento.DataBindings.Clear()
				.TxtIva1.DataBindings.Clear()
				.TxtRetFte.DataBindings.Clear()
				.TxtRetCree.DataBindings.Clear()
				.TxtImpuesto1.DataBindings.Clear()
				.Observaciones.DataBindings.Clear()
				.DgTotal.DataBindings.Clear()
				.TblFDePagoDian.TxtClave.DataBindings.Clear()
				.TblParametro1.TxtClave.DataBindings.Clear()
				.TxtConceptosDIAN.TxtClave.DataBindings.Clear()
				.DocRef1.DataBindings.Clear()
				.TxtTransRef.DataBindings.Clear()

				.TxtSubTotal.DataBindings.Clear()
				.Pago.DataBindings.Clear()
				.Cambio.DataBindings.Clear()
				.TblBodega.TxtClave.DataBindings.Clear()
				.TxtPuntos.DataBindings.Clear()
				.TxtValorPar1.DataBindings.Clear()
				.ChkExcentoIVa.DataBindings.Clear()

				LectorDoc.DataSource = CmdDoc.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				With CmdDoc


					.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
					.ds.Tables(0).Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
					.ds.Tables(0).Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
					.ds.Tables(0).Columns("Tercero").DefaultValue = StrTerceroDef
					.ds.Tables(0).Columns("Bodega").DefaultValue = StrBodegaDef
					.ds.Tables(0).Columns("vendedor").DefaultValue = Cl_FuncionesBD.GetTerceroVendedor(StrTerceroDef)
					.ds.Tables(0).Columns("cartera").DefaultValue = forma.ChkCartera.Checked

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
					.ds.Tables(0).Columns("AnoCartera").DefaultValue = Cl_VariablesGlobales.AgnoActual
					.ds.Tables(0).Columns("PeriodoCartera").DefaultValue = Cl_VariablesGlobales.PeriodoActual
					.ds.Tables("TB1").Columns("ParametroDoc").DefaultValue = 0
					.ds.Tables(0).Columns("ConceptoNotasDian").DefaultValue = 0
					Try
						.ds.Tables("TB1").Columns("FormaDePagoDian").DefaultValue = forma.PTransaccionG.StrFormaDePagoDef
					Catch ex As Exception
						.ds.Tables("TB1").Columns("FormaDePagoDian").DefaultValue = "1"
					End Try

				End With

				'Enlace de datos
				.TblTransaccion.TxtClave.DataBindings.Add(New Binding("Text", LectorDoc, "Transaccion", True))
				.TxtDocumento.DataBindings.Add(New Binding("Text", LectorDoc, "Documento", True))
				.TblTercero.TxtClave.DataBindings.Add(New Binding("Text", LectorDoc, "Tercero", True))
				.TblVendedor1.TxtClave.DataBindings.Add(New Binding("Text", LectorDoc, "Vendedor", True))
				.TblBodega.TxtClave.DataBindings.Add(New Binding("Text", LectorDoc, "Bodega", True))
				.ChkCartera.DataBindings.Add(New Binding("Checked", LectorDoc, "Cartera", True))
				.TxtPorDescuento.DataBindings.Add(New Binding("EditValue", LectorDoc, "PorDescuento", True))
				.DatFecha.DataBindings.Add(New Binding("EditValue", LectorDoc, "Fecha", True))
				.DatVence.DataBindings.Add(New Binding("EditValue", LectorDoc, "Vence", True))
				.TxtValor.DataBindings.Add(New Binding("Text", LectorDoc, "Valor", True))
				.TxtNeto.DataBindings.Add(New Binding("Text", LectorDoc, "Neto", True))
				.TxtDescuento.DataBindings.Add(New Binding("Text", LectorDoc, "Descuento", True))
				.TxtSubTotal.DataBindings.Add(New Binding("Text", LectorDoc, "Subtotal", True))
				.TxtIva1.DataBindings.Add(New Binding("Text", LectorDoc, "Iva", True))
				.TxtRetFte.DataBindings.Add(New Binding("Text", LectorDoc, "RetFte", True))
				.TxtRetCree.DataBindings.Add(New Binding("Text", LectorDoc, "RetCree", True))
				.TxtImpuesto1.DataBindings.Add(New Binding("Text", LectorDoc, "Impuesto1", True))
				.Pago.DataBindings.Add(New Binding("Text", LectorDoc, "Pago", True))
				.Cambio.DataBindings.Add(New Binding("Text", LectorDoc, "Cambio", True))
				.DgTotal.DataBindings.Add(New Binding("Text", LectorDoc, "Total", False))

				.TblFDePagoDian.TxtClave.DataBindings.Add(New Binding("Text", LectorDoc, "FormaDePagoDian", True))
				'.DgTotal.DataBindings.Item(0).FormatString = "n"
				.Observaciones.DataBindings.Add(New Binding("Text", LectorDoc, "Observaciones", True))
				.TxtPuntos.DataBindings.Add(New Binding("Text", LectorDoc, "Puntos", True))
				.TxtValorPar1.DataBindings.Add(New Binding("Text", LectorDoc, "ValorPar1", True))
				.ChkExcentoIVa.DataBindings.Add(New Binding("Checked", LectorDoc, "BienCubierto", True))
				.TxtConceptosDIAN.TxtClave.DataBindings.Add(New Binding("Text", LectorDoc, "ConceptoNotasDian", True))
				.TxtTransRef.DataBindings.Add(New Binding("Text", LectorDoc, "TranAux", True))
				.DocRef1.DataBindings.Add(New Binding("Text", LectorDoc, "DocRef", True))
				.TblParametro1.TxtClave.DataBindings.Add(New Binding("Text", LectorDoc, "ParametroDoc", True))
				TotalizaDocumento()

				If Cl_FuncionesBD.ValidaDocumento(Ptransaccion, Pdocumento) = False Then
					LeerEncabezado = Nuevo(True)

					If LeerEncabezado = False And EmpresaG.IntTempxUsuario And Cl_VariablesGlobales.IdAplicativo = 4 Then
						forma.TblTransaccion.Focus()
					End If

					LeerEncabezado = False
					BolExiste = False
				Else
					' Se valida el consecutivo
					If Cl_FuncionesBD.ValidaConsecutivoDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, 0) = True Then
						LeerEncabezado = True
						BolExiste = True
					Else
						LeerEncabezado = False
						BolExiste = False
						forma.TblTransaccion.Focus()
					End If
				End If

				'se valida si activa el boton de envio a la Dian

				forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402131")
				If CBool(forma.Permisos.Consultar.Tag) = True Then
					If forma.TransaccionFacturaE Then
						forma.CmdDIAN.Visible = True
					Else
						forma.CmdDIAN.Visible = False
					End If
				End If

				forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "40213")
				If CBool(forma.Permisos.Imprimir.Tag) = True Then
					forma.CmdImprimirLote.Visible = True
				Else
					forma.CmdDIAN.Visible = False
				End If

				If forma.PTransaccionG.IntPuntoVenta = 1 And forma.PTransaccionG.IntControlUVT > 0 And ProcesoConvertirFE = False Then
					Dim Mensaje As String = String.Empty
					Dim Respuesta As Integer = 0
					Cl_FuncionesDoc.ValidaTopeUVT(forma.PTransaccionG.IntIdTransaccion, forma.TxtDocumento.Text, Mensaje, Respuesta, forma.TxtSubTotal.Text)


					Select Case Respuesta
						Case 0
							forma.BtnConvertirDoc.Enabled = False
						Case 1
							Cl_FuncionesForms.MensajeCritico(Mensaje)
							forma.BtnConvertirDoc.Enabled = True
						Case 2
							Cl_FuncionesForms.MensajeCritico(Mensaje)
							forma.CmdImprimir.Enabled = False
							forma.CmdPago.Enabled = False
							forma.PermitePagoPOS = False
							forma.BtnConvertirDoc.Enabled = True
					End Select

					If Respuesta = 0 And forma.PermitePagoPOS = False Then
						forma.CmdImprimir.Enabled = True
						forma.CmdPago.Enabled = True
						forma.PermitePagoPOS = True
						forma.BtnConvertirDoc.Enabled = False
					End If

				End If

				If forma.BtnConvertirDoc.Enabled = True And forma.CmdGrabar.Enabled = False Then
					forma.BtnConvertirDoc.Enabled = False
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
		Cl_VariablesGlobales.CampoActual = forma.TblTercero.TxtClave.Text
		GintSignoCantidad = 1
		forma.DgrDetalle.GridView1.Appearance.Row.BackColor = Color.White
		Try
			forma.DgrDetalle.Visible = True
			StrSql = "select IntEmpresa as Empresa" & vbCrLf
			StrSql += ",IntTransaccion as Transaccion" & vbCrLf
			StrSql += ",IntDocumento as Documento" & vbCrLf
			StrSql += ",StrProducto as Producto" & vbCrLf
			StrSql += ",TblProductos.StrDescripcion as Descripcion" & vbCrLf
			StrSql += ",TblDetalleDocumentos.StrDescripcion1 as Detalle" & vbCrLf
			StrSql += ",IntGratis as Gratis" & vbCrLf
			StrSql += ",IntBodega as Bodega" & vbCrLf
			StrSql += ",StrLote as Lote" & vbCrLf
			StrSql += ",StrTalla as Talla" & vbCrLf
			StrSql += ",StrColor as Color" & vbCrLf
			StrSql += ",StrUbicacion as Ubicacion" & vbCrLf
			StrSql += ",StrSerie as Serie" & vbCrLf
			StrSql += ",StrSerie1 as  Serie1" & vbCrLf
			StrSql += ",IntDocRefD as  DocRefD" & vbCrLf
			'StrSql += ",IntId as Id" & vbCrLf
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
			StrSql += ",IntVlrBaseImpto as VrBaseImpto" & vbCrLf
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
			CmdDet.ds.Tables("TB1").Columns("Ubicacion").DefaultValue = 0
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
			CmdDet.ds.Tables("TB1").Columns("VrBaseImpto").DefaultValue = 0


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
			CmdDet.ds.Tables("TB1").Columns("Bodega").DefaultValue = forma.TblBodega.TxtClave.Text
			'cmdDet.ds.Tables("TB1").Columns("Vendedor").DefaultValue = forma.Vendedor.TxtClave.Text
			CmdDet.ds.Tables("TB1").Columns("Tercero").DefaultValue = "0"
			CmdDet.ds.Tables("TB1").Columns("Vendedor").DefaultValue = forma.TblVendedor1.TxtClave.Text
			CmdDet.ds.Tables("TB1").Columns("Dependencia").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("VrImpuesto1").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("VrImpuesto2").DefaultValue = 0
			CmdDet.ds.Tables("TB1").Columns("BienCubierto").DefaultValue = 0
			'forma.DgrDetalle.GridView1.Columns("Producto").ColumnEdit = forma.LokProducto

			With forma.DgrDetalle.GridView1
				.Columns("Empresa").Visible = False
				.Columns("Transaccion").Visible = False
				.Columns("Documento").Visible = False
				'.Columns("DocRefD1").Visible = False
				.Columns("DocRefD").Visible = CBool(MbytManejaDocRefD)
				.Columns("CantidadInv").Visible = False
				'.Columns("Id").Visible = False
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
					.Columns("Lote").Visible = forma.PTransaccionG.IntLote
				Else
					.Columns("Lote").Visible = False

				End If
				'.Columns("Lote").Visible = Cl_VariablesGlobales.SaldoXLote
				'.Columns("Lote").Tag = "TblLotes,TblLotesCant"
				.Columns("Lote").Tag = "QryLotes,TblLotesCant"
				'.Columns("Lote").Caption = Cl_VariablesGlobales.DesLote

				If Cl_VariablesGlobales.SaldoXTalla Then
					.Columns("Talla").Visible = Cl_VariablesGlobales.SaldoXTalla
					.Columns("Talla").Caption = Cl_VariablesGlobales.DesTalla
					'Validación de parámetro de la transacción
					.Columns("Talla").Visible = forma.PTransaccionG.IntTalla
				Else
					.Columns("Talla").Visible = False
				End If

				.Columns("Talla").Tag = "TblTallasDoc"

				'Validación de los parámetros generales 
				If Cl_VariablesGlobales.SaldoXColor Then
					.Columns("Color").Visible = Cl_VariablesGlobales.SaldoXColor
					.Columns("Color").Caption = Cl_VariablesGlobales.DesColor
					'Validación de parámetro de la transacción
					.Columns("Color").Visible = forma.PTransaccionG.IntColor
				Else
					.Columns("Color").Visible = False
				End If

				If forma.PTransaccionG.IntGratis = 1 Then
					.Columns("Gratis").Visible = True
					.Columns("Gratis").OptionsColumn.AllowFocus = True
				Else
					.Columns("Gratis").Visible = False
					.Columns("Gratis").OptionsColumn.AllowFocus = False
				End If

				If forma.PTransaccionG.IntBaseImptoDet = 1 Then
					.Columns("VrBaseImpto").Visible = True
					.Columns("VrBaseImpto").OptionsColumn.AllowFocus = True
				Else
					.Columns("VrBaseImpto").Visible = False
					.Columns("VrBaseImpto").OptionsColumn.AllowFocus = False
				End If

				.Columns("Color").Tag = "TblColoresDoc"
				.Columns("Ubicacion").Visible = False
				.Columns("Serie").Visible = CBool(MbytManejaSerie)
				.Columns("Serie").Caption = Cl_VariablesGlobales.Serie
				.Columns("Serie1").Visible = CBool(MbytManejaSerie1)
				.Columns("Serie1").Caption = Cl_VariablesGlobales.Serie1
				.Columns("VrCosto").Visible = CBool(GintMuestraCosto)
				.Columns("Unidad").Visible = CBool(MBytMenudeo)
				.Columns("Unidad").Tag = "TblUnidades"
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
				.Columns("BienCubierto").Visible = False
				forma.DgrDetalle.SetOpcionesDocumento()
				'forma.DgrDetalle, 0, 0, 5)

				forma.DgrDetalle.Formatogrid(False)




				forma.DgrDetalle.PonerFormatoColumna("PDes", Cl_VariablesGlobales.RepFormatoPorcentaje2)

				forma.DgrDetalle.PonerFormatoColumna("Factor", Cl_VariablesGlobales.RepFormato2Decimales)
				forma.DgrDetalle.PonerTotalGrid("Valor", 1)
				forma.DgrDetalle.PonerTotalGrid("VrDes", 1)
				forma.DgrDetalle.PonerTotalGrid("VrIva", 1)
				forma.DgrDetalle.PonerTotalGrid("VrImpuesto1", 1)
				forma.DgrDetalle.PonerTotalGrid("VrImpuesto2", 1)







				'.Columns("PDes").DisplayFormat.FormatString = "P2"



				.Columns("PDes").OptionsColumn.AllowFocus = CBool(DBytCapturaPorDescuento)
				.Columns("VrDes").OptionsColumn.AllowFocus = CBool(DBytCapturaDescuento)
				.Columns("VrIva").OptionsColumn.AllowFocus = False
				.Columns("VrImpuesto1").OptionsColumn.AllowFocus = False
				.Columns("VrImpuesto2").OptionsColumn.AllowFocus = False
				.Columns("VrCosto").OptionsColumn.AllowFocus = CBool(GintCapturaCosto)
				.Columns("Producto").Width = 100
				.Columns("Descripcion").Width = 200
				.Columns("Detalle").Width = 200
				'forma.DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.FormatoCantidad)
				'.Columns("VrUnitario").ColumnEdit = Cl_VariablesGlobales.FormatoCalculadoraV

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


				'Select Case IntValorUnitarioTr
				'    Case 3, 4
				'        .Columns("VrUnitario").OptionsColumn.AllowFocus = False
				'    Case 6
				'        If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) = False Then
				'            .Columns("VrUnitario").OptionsColumn.AllowFocus = False

				'        End If


				'End Select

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
				forma.DgrDetalle.GridView1.ShowEditor()
				System.Windows.Forms.SendKeys.Send("{DOWN}")
				'forma.DgrDetalle.GridView1.AddNewRow()


			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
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
			Param(43).Campo = "Gratis"
			Param(44).Campo = "VrBaseImpto"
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
			SqlUpdate += ", IntVlrBaseImpto =@VrBaseImpto" & vbCrLf

			SqlUpdate = SqlUpdate & StrCondicion
			Cmd.SqlUpdate.CommandText = SqlUpdate

			'Comando Insert
			SqlInsert = "Insert  into TblDetalleDocumentos(IntEmpresa,IntTransaccion,intDocumento,StrProducto,StrDescripcion1,IntBodega,StrLote"
			SqlInsert += ",StrTalla"
			SqlInsert += ",StrColor"
			SqlInsert += ",StrSerie"
			SqlInsert += ",StrSerie1"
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
			SqlInsert += ", IntVlrBaseImpto"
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
			SqlInsert += ",@VrBaseImpto" & vbCrLf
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
		Dim PPuntos1 As Double
		Dim Puntos As Double
		Dim IntBase As Double
		Try

			If Cl_FuncionesBD.ValidaFechaPeriodo(forma, forma.DatFecha.Text, PProcesos) = False Then
				If PProcesos = True Then
					forma.DatFecha.Focus()
				End If
				Return False
			End If
			If EstadoTr = 0 Then
				Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva")
				Cl_Funciones.PararBarraProgreso()
				forma.DatFecha.Focus()
				Return False
			End If

			If ValidaFechaDocumento(True) = False Then
				forma.DatFecha.Focus()
				Return False
			End If
			'If GuardarDoc(False) = False Then
			'Return False
			'End If

			'valida si el documento existe para grabar detalle y generacion de puntos
			If Cl_FuncionesBD.ValidaDocumento(StrTransaccion, forma.TxtDocumento.Text) Then
				'Guardar el detalle del documento
				If GuardarDet() = False Then
					Return False
				End If
				TotalizaDocumento()
				'Cl_FuncionesBD.GetTotalesDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, forma.TblTercero.TxtClave.Text, "0", "0", "0", forma.DatFecha.EditValue, forma.DatVence.EditValue, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, PrIntPuntos, 0, 0, 0, 0, PrRetFte, PrRetCree, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0)
				'forma.TxtPuntos.Text = PrIntPuntos
				'forma.TxtRetFte.Text = PrRetFte
				'forma.TxtRetCree.Text = PrRetCree
				forma.TxtValorPar1_TeclaEnter()
				'Manejo de Puntos	
				If forma.PTransaccionG.IntManejaPuntos = 1 Or forma.PTransaccionG.IntManejaPuntos = 2 Then
					Dim CantidadPuntos As Double = 0
					Dim valorXPuntos As Double = 0
					Dim StrSql As String
					Dim dtPuntos As DataTable = New DataTable()
					Dim data As DataTable = Cl_FuncionesBD.GetProductosXDetalleDoc(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text)

					If data.Rows.Count() > 0 Then


						Dim j As Integer

						For j = 0 To data.Rows.Count() - 1

							dtPuntos = Cl_FuncionesBD.GetPuntosXProducto(data.Rows(j)("Producto"), forma.TblTransaccion.TxtClave.Text)

							If dtPuntos.Rows.Count > 0 Then
								CantidadPuntos = dtPuntos.Rows(0)("Puntos")
								valorXPuntos = dtPuntos.Rows(0)("Valor")
							End If

							'Obtiene los puntos segun la parametrización.
							Try
								Puntos = Cl_FuncionesBD.GetPuntosProductoCampo(1, data.Rows(j)("Total"), data.Rows(j)("Cantidad"), data.Rows(j)("Producto"))
								If Puntos = 0 Then
									Puntos = Cl_FuncionesBD.GetPuntosProductoCampo(2, data.Rows(j)("Total"), data.Rows(j)("Cantidad"), data.Rows(j)("Producto"))
								End If
							Catch ex As Exception
								Puntos = 0
							End Try

							If Puntos > 0 Then

								'Obtiene el valor base para el calculo de los puntos
								IntBase = valorXPuntos
								If IntBase = 0 Then
									GintPuntos = 2
								Else
									GintPuntos = 1
								End If


								Select Case GintPuntos
									Case 1, 2
										PPuntos1 += Cl_FuncionesBD.GetDocumentoPuntos(CDbl(data.Rows(j)("Total")), CantidadPuntos, GintPuntos, Puntos, IntBase, data.Rows(j)("Cantidad"))
								End Select
							End If
						Next
						If forma.PTransaccionG.IntManejaPuntos = 1 Then 'Suma puntos
							forma.TxtPuntos.Text = PPuntos1
						ElseIf forma.PTransaccionG.IntManejaPuntos = 2 Then 'Resta puntos
							forma.TxtPuntos.Text = PPuntos1 * -1
						End If
					End If
					StrSql = "Update TblDocumentos"
					StrSql += " Set DatVencimientoPuntos ='" & Cl_FuncionesBD.GetTransaccionCampoDate(StrTransaccion, "DatVencePuntos") & "'" & vbCrLf
					StrSql += "where IntTransaccion = '" & StrTransaccion & "'" & vbCrLf
					StrSql += "And Intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "And IntDocumento = " & forma.TxtDocumento.Text & vbCrLf

					Cl_Funciones.EjecutaInstruccion(StrSql, 0)

				End If
				If GuardarDoc(True) = False Then
					Return False
				End If
			Else
				'Guarda el encabezado y contabiliza
				LoadObjetos(forma.PDocumentoG, forma.PTransaccionG)
				If Cl_FuncionesGenerales.ConvertirDoc(forma.PDocumentoG, forma.PTransaccionG.IntActualizaConsecutivo, forma.PTransaccionG.IntManConsecutivo) = False Then
					Return False
				End If
				forma.TxtDocumento.Text = forma.PDocumentoG.IntDocumento
			End If
			LoadObjetos(forma.PDocumentoG, forma.PTransaccionG)

			'700552 - Se valida si se pago algo a credito
			Dim IntValor_credito As Double
			Dim IntValor_pago As Double
			Dim BTienePago As Boolean = True
			Try
				IntValor_pago = Cl_VariablesGlobales.RetornaSql(Cl_FuncionesBD.GetSqlTotalDetallePagoDocumentoPos(forma.PDocumentoG.IntTransaccion, forma.PDocumentoG.IntDocumento, True))

			Catch ex As Exception
				'Cl_Funciones.DesplegarError(ex)
				IntValor_pago = 0
				BTienePago = False
				'Se valida si hay un pago total a credito para que genere la cuota correspondiente
				Try
					If Cl_VariablesGlobales.RetornaSql(Cl_FuncionesBD.GetSqlTotalDetallePagoDocumentoPos(forma.PDocumentoG.IntTransaccion, forma.PDocumentoG.IntDocumento)) > 0 Then
						BTienePago = True
					End If
				Catch exc As Exception

				End Try
			End Try

			IntValor_credito = forma.PDocumentoG.IntNeto - IntValor_pago

			'Si no maneja cartera y se paga algo a credito,el sistema hace el ajuste necesario para que genere la cuota y el documento en cartera
			If (forma.PDocumentoG.IntCartera Or IntValor_credito > 0) And BTienePago = True Then
				If forma.PDocumentoG.IntCartera = 0 Then
					forma.PDocumentoG.IntCartera = 1
					Cl_FuncionesGenerales.ConvertirDoc(forma.PDocumentoG, forma.PTransaccionG.IntActualizaConsecutivo, forma.PTransaccionG.IntManConsecutivo)
				End If

				If forma.PTransaccionG.IntManCuotas = 0 Then
					forma.PTransaccionG.IntManCuotas = 1
				End If

				Cl_FuncionesBD.GeneraCuotasDocumento(forma.PDocumentoG, forma.PTransaccionG)

			End If

			'706676 - Se agrega proceso para que costee el detalle del documento
			'715294 - Se agrega validacion para validar cuando el documento no tiene detalle y no cambie el tercero.
			Dim calcular_costoDet As Boolean = False
			'Si no tiene el autoguardar independiente de la opcion de costeo se va a costear cuando se presione el boton da grabar
			If Cl_VariablesGlobales.AutoGuardar = False Then
				calcular_costoDet = True
			ElseIf Cl_VariablesGlobales.IntKardexAutomatico = 2 Then
				calcular_costoDet = True
			End If

			If calcular_costoDet = True And Cl_FuncionesBD.ValidaDocumento(forma.PTransaccionG.IntIdTransaccion, forma.PDocumentoG.IntDocumento) = True And Cl_FuncionesBD.GetDetalledocumentosRegistros(forma.PTransaccionG.IntIdTransaccion, forma.PDocumentoG.IntDocumento, "") > 0 Then

				'715463 - Se quita procesos de hilos y se simplifica la obtencion de los productos del detalle
				Dim j As Integer
				Dim Productos_detalle As DataTable
				Dim Strsql As String

				Strsql = "Select StrProducto" & vbCrLf
				Strsql += "From TblDetalleDocumentos" & vbCrLf
				Strsql += "Inner Join TblProductos on TblDetalleDocumentos.StrProducto = TblProductos.StridProducto" & vbCrLf
				Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "AND IntTransaccion = '" & forma.PTransaccionG.IntIdTransaccion & "'" & vbCrLf
				Strsql += "AND IntDocumento = " & forma.PDocumentoG.IntDocumento & vbCrLf

				Productos_detalle = Cl_FuncionesBD.GetDetalleDocumentosXProductos(Strsql)

				For j = 0 To Productos_detalle.Rows.Count - 1
					Try
						Dim Producto As String
						Try
							Producto = Productos_detalle.Rows(j)("StrProducto")
						Catch ex As Exception
							Producto = ""
						End Try

						'Cl_FuncionesGenerales.TrdGeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 1, DatFecha.EditValue)

						Cl_FuncionesGenerales.ProcesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, 1, 0, 0, 0, forma.PDocumentoG.DatFecha, forma.PTransaccionG.IntIdTransaccion, forma.PDocumentoG.IntDocumento, 0, False)

					Catch ex As Exception
						Cl_Funciones.DesplegarError(ex)
					End Try
				Next

				'For j = 0 To DgrDetalle.GridView1.RowCount - 1
				'                DgrDetalle.GridView1.FocusedRowHandle = j
				'                With DgrDetalle.GridView1
				'                    Try
				'                        Dim Producto As String
				'                        DgrDetalle.Refresh()
				'                        With DgrDetalle.GridView1
				'                            Try
				'                                Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
				'                            Catch ex As Exception
				'                                Producto = ""
				'                            End Try
				'                        End With

				'                        'Cl_FuncionesGenerales.TrdGeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 1, DatFecha.EditValue)


				'			Cl_FuncionesGenerales.ProcesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, 1, 0, 0, 0, DatFecha.EditValue, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 0, False)

				'			'TxtValorPar1_TeclaEnter()
				'                        'CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, False)

				'                    Catch ex As Exception
				'                        Cl_Funciones.DesplegarError(ex)
				'                    End Try
				'                    'End If
				'                End With
				'            Next

			End If

			'Se valida si la transacción tiene el parámetro de Costo Agregado para que modifique el campo de Valor Costo
			If forma.PTransaccionG.IntCostoAgregado = 1 Then
				Call Cl_FuncionesBD.CostoAgregado(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, 1, forma.PTransaccionG.IntAfectaCosto, forma.PDocumentoG.IntCostoAgregado, forma.PTransaccionG.IntManInteres, forma.PDocumentoG.IntValorPar1, forma.PDocumentoG.IntValorPar2, forma.PDocumentoG.IntValorPar3, forma.PDocumentoG.IntValorPar4)
			End If

			If MBytManejaEnsamble = 1 Then
				Dim TransaccionW As String
				Dim DocumentoW As Long
				Dim Tipo As Integer
				Dim EnsambleXBodega As Byte
				TransaccionW = forma.PTransaccionG.IntTrEnsamble
				DocumentoW = CLng(forma.TxtDocumento.Text)
				Tipo = forma.PTransaccionG.IntTipoEnsamble
				EnsambleXBodega = forma.PTransaccionG.IntEnsamblexBodega


				Cl_FuncionesGenerales.CreaEnsamble(forma.TblTransaccion.TxtClave.Text, TransaccionW, DocumentoW, forma.DatFecha.DateTime.Date, forma.TblVendedor1.TxtClave.Text, GintIncluyeProductoEnsamble, Tipo, EnsambleXBodega, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
				Dim proceso As New CL_FuncionesInv()
				proceso.KardexDocumento(TransaccionW, DocumentoW, forma.DatFecha.EditValue)
			End If

			If forma.PTransaccionG.IntRevCartera = 1 Then
				Dim Tr As String
				Dim Doc As Long
				Tr = forma.PDocumentoG.IntTranAux
				Doc = forma.PDocumentoG.IntDocRef
				'If Cl_FuncionesBD.ValidaDocumento(Tr, Doc) = False Then
				'    CodRespuesta.Add("12")

				'End If
				Cl_FuncionesGenerales.DevuelveCartera(forma.PDocumentoG)

				'If PDocumentoG.IntCartera Then

				'    If Cl_FuncionesBD.ValidaCarteraDocumento(Tr, Doc, True) = False Then
				'        CodRespuesta.Add("19")
				'    End If
				'End If



			End If


			BolExiste = True
			ValidaTopeCaja1()
			Return True
		Catch ex As Exception
			Throw ex
		End Try
	End Function

	''' <summary>
	''' Guarda Detalle del documento.
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GuardarDet() As Boolean
		Try
			If CmdDet.ds.HasChanges Then
				Dim respuesta As String = CmdDet.ActualizarDatosVariasTablas()

				If respuesta.Contains("UpdateCommand afectó a 0 de los 1 registros esperados") Or respuesta.Contains("DeleteCommand afectó a 0 de los 1 registros esperados.") Then
					Dim mensaje As String
					mensaje = "" &
						Cl_FuncionesForms.MensajeInforma("No se pudo grabar el detalle del documento, acontinuación se recargará el contenido")
					forma.HgiText1_TeclaEnter(forma)
				End If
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
						If GIntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.Text) = False) Then
							If Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, forma.TblTransaccion, forma.TxtDocumento.Text, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing) = False Then
								InterfazContable = False
							End If
						End If


					End If

					LoadObjetos(forma.PDocumentoG, forma.PTransaccionG)

					'[772711] Se valida si un documento configurado como punto de venta, no tiene pago
					Dim pagoPuntoDeVenta As Boolean = True
					If forma.PTransaccionG.IntPuntoVenta = 1 AndAlso Cl_FuncionesDoc.ValidaPago(forma.PTransaccionG.IntIdTransaccion, forma.PDocumentoG.IntDocumento, forma.PTransaccionG.IntPuntoVenta, forma.PDocumentoG.IntCartera, forma.PDocumentoG.IntNeto, Nothing, False) = False Then
						pagoPuntoDeVenta = False
					End If

					If forma.PTransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(forma.PDocumentoG.IntDocumento) = False) Then
						If forma.TransaccionFacturaE = True And pagoPuntoDeVenta = True Then
							'705165 - Se agrega que totalice de nuevo para que guarde los valores correcto en tabla y se pueda enviar a la DIAN
							TotalizaDocumento()
							Cl_FuncionesGenerales.ConvertirDoc(forma.PDocumentoG, forma.PTransaccionG.IntActualizaConsecutivo, forma.PTransaccionG.IntManConsecutivo)
							'valida que eldocumento no exista en TblFacturaE
							If Cl_FuncionesBD.GetFacturaECampoString(forma.PTransaccionG.IntIdTransaccion, forma.PDocumentoG.IntDocumento, "IntDocumento") = "" Then
								Cl_FuncionesGenerales.CreaDatosFacturaElectronica(forma.PDocumentoG)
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
		If forma.FuncionesBd.EliminaDocumento(forma.TblTransaccion.TxtClave.Text, CDbl(forma.TxtDocumento.Text), True) Then

			'CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
			'TxtDocumento.Focus()
			forma.TblTransaccion.Focus()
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
			VTransaccion = forma.TblTransaccion.TxtClave.Text
			VDocumento = forma.TxtDocumento.Text
			LectorDoc.AddNew()
			forma.TblTransaccion.TxtClave.Text = VTransaccion
			forma.TxtDocumento.Text = VDocumento

			forma.DatFecha.EditValue = Now.Date
			forma.DatVence.EditValue = forma.DatFecha.EditValue

			If VDocumento <> 0 Then
				Nuevo = Cl_FuncionesBD.ValidaConsecutivoDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, DocumentoNuevo)
			Else
				'Se agrega para que se valide el documento 0 cuando se manejan temporalesxusuario
				If EmpresaG.IntTempxUsuario Then
					Nuevo = Cl_FuncionesBD.ValidaConsecutivoDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, DocumentoNuevo)
				Else
					Nuevo = True
				End If

			End If

			'Nuevo = Cl_FuncionesBD.ValidaConsecutivoDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, DocumentoNuevo)
			If MBytControlRangos = 1 Then
				If GIntActualizaConsecutivo = 0 Then

					Dim PDocumento As Long = 0
					If VDocumento <> 0 Then
						PDocumento = forma.TxtDocumento.Text
					Else
						PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1
					End If

					If Cl_FuncionesDoc.ValidaRangoFactura1(forma.TblTransaccion.TxtClave.Text, PDocumento) = False Then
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

	Public Sub ImprimirDoc(ByVal NumRep As Byte, ByVal PCondicionDet As String, Optional ByVal PCopias As Double = 1, Optional ByVal PImpresion As Double = 1, Optional BolGrabarDocuemnto As Boolean = True)
		Dim i As Integer = 0
		Dim NroCopias As Integer = 0
		Dim FormatoTmp As Integer
		InterfazContable = True
		Dim valida_pago = forma.ChkCartera.Checked
		'Verificar que el formato este cargado si no esperar a que se carge

		Try

			If NumRep = 0 Then
				FormatoTmp = IntFormato
				If FormatoTmp <> Cl_FuncionesBD.GetTransaccionCampoLong(forma.TblTransaccion.TxtClave.Text, "IntFormatoFactura") Then
					EstablecerFormatoImpresion(0, False)
				End If
			End If

			'Obtiene el número de veces que se va a imprimir el informe.
			If PCopias = 1 Then
				NroCopias = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntNrCopias")
			Else
				NroCopias = PCopias
			End If

			'706753 - Si tiene cartera y una de las opciones que valide si tiene pago 
			If (forma.PTransaccionG.IntPagoF3 = 0 Or forma.PTransaccionG.IntPagoF3 = 2) And forma.ChkCartera.Checked = True Then
				valida_pago = False
			End If


			If Cl_FuncionesDoc.ValidaPago(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, MBytPuntodeVenta, valida_pago, CDbl(forma.DgTotal.Text)) = False Then
				Exit Sub
			End If
			'se valida si el parametro de grabar etsa activo para validar las condiciones de grabar
			If BolGrabarDocuemnto Then
				If Cl_VariablesGlobales.GrabarAlImprimir And PImpresion = 1 Then
					Try
						If Cl_FuncionesBD.GetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones") = 0 Then
							Grabar(True, False)
						End If

					Catch ex As Exception

					End Try

				End If
			End If


			'Valida si la interfaz contable tiene documentos descuadreados para que no imprima el documento
			If InterfazContable = False Then
				Exit Sub
			End If

			If GIntActualizaConsecutivo = 1 And PImpresion = 1 Then
				If ActConsecutivodocumento(True) = False Then
					Exit Sub
				End If

			End If

			If ActualizaVal(NumRep) = 1 Then
				Call Cl_FuncionesDoc.ActualizaDocValores(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.EditValue, 1)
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
				Cl_FuncionesBD.SetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones") + 1)
			Else
				For i = 0 To NroCopias - 1

					Try
						forma.Informe.ImprimeDocumentoSubReporte1(GetSqlDoc(Documento, True), GetSqlDetalleDoc(Documento, PCondicionDet, Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep)), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), ImprimeAnexo(NumRep), Destino(NumRep), forma.TxtDocumento.Text, IntFormato, Rows)
						Cl_FuncionesBD.SetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones") + 1)
					Catch ex As Exception
						Throw ex
					End Try
				Next
			End If

			If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntEmailAuto") = 1 Then
				forma.Informe.ImprimeDocumentoParaEnvio(IntFormato, GetSqlDoc(Documento, True), GetSqlDetalleDoc(Documento, PCondicionDet, Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep)), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), 1, 4, forma.TblTercero.TxtClave.Text, forma.TblTransaccion.TxtClave.Text, Documento)
			End If

			'Se elimina el formato de impresión del documento
			'Para que no sobre escriba un informe que este en la vista previa.
			IntFormato = -1

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub ImprimirComanda(ByVal NumRep As Byte, ByVal PCondicionDet As String, ByVal NumFormatos As Integer, ByVal StrCondicion As String)
		Dim i As Integer = 0
		Dim NroCopias As Integer = 0
		Dim FormatoTmp As Integer
		InterfazContable = True
		'Verificar que el formato este cargado si no esperar a que se carge

		Try

			NroCopias = 1

			If NumRep = 0 Then
				FormatoTmp = IntFormato
				If FormatoTmp <> Cl_FuncionesBD.GetTransaccionCampoLong(forma.TblTransaccion.TxtClave.Text, "IntFormatoFactura") Then
					EstablecerFormatoImpresion(0, False)
				End If
			End If

			If ActualizaVal(NumRep) = 1 Then
				Call Cl_FuncionesDoc.ActualizaDocValores(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.EditValue, 1)
			End If

			Do While FormatoCargado(NumRep) = False
			Loop


			Dim Documento As Long
			Documento = CLng(forma.TxtDocumento.Text)

			Dim Rows As New ArrayList()

			For i = 0 To NroCopias - 1

				Try
					forma.Informe.ImprimeDocumentoSubReporte1(GetSqlDoc(Documento, False), GetSqlDetalleDoc(Documento, PCondicionDet, Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep)), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), ImprimeAnexo(NumRep), Destino(NumRep), forma.TxtDocumento.Text, IntFormato, Rows, "0", True, True)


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
					Cl_FuncionesDoc.ValidaRangoFactura1(forma.TblTransaccion.TxtClave.Text, PDocumento)
				End If
				Cl_Funciones.IniciarBarrarProgreso("[III] Procesando Documento", True, False)
				If Cl_FuncionesBD.ValidaDocumento(forma.TblTransaccion.TxtClave.Text, PDocumento) Then
					Cl_Funciones.PararBarraProgreso()
					Cl_FuncionesForms.MensajeCritico("Documento ya Asignado, Revisar Consecutivo")
					forma.TxtDocumento.Focus()
					Exit Function
				Else
					DocAct = forma.TxtDocumento.EditValue

					Cl_Funciones.IniciarBarrarProgreso("[IV] Procesando Documento ", True, False)
					Do While BolInsertaDoc
						Dim resp As Integer = Cl_FuncionesDoc.InsertarEncabezadoDocumento(forma.TblTransaccion.TxtClave.Text, DocAct, PDocumento, MensajeResp)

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
					StrSql += "AND IntTransaccion = '" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
					StrSql += "And IntDocumento = " & DocAct & vbCrLf

					'se valida que el documento nuevo si se haya creado correctamente
					If Cl_FuncionesBD.ValidaDocumento(forma.TblTransaccion.TxtClave.Text, PDocumento) = False Then
						Return False
					Else
						Cl_Funciones.IniciarBarrarProgreso("[V] Procesando Documento", True, False)
						Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					End If

					'Se actualizan las formas de pago cambiando el temporal por el nuevo documento
					StrSql = "UPDATE TblDocumentosPago Set IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
					StrSql += "And IntDocumento = " & DocAct & vbCrLf

					Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					'actualiza el documento de pago temporal cuando es nota credito con el nuevo consecutivo
					StrSql = "UPDATE TblDocpagos SET IntRecibo = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTiporecibo = '" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
					StrSql += "And IntRecibo = " & forma.TxtDocumento.EditValue & vbCrLf


					Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					If Cl_VariablesGlobales.InterfazEnlinea And Impresion = True Then
						'If forma.TxtDocumento.Text <> Cl_VariablesGlobales.NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) = False Then

						If Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, forma.TblTransaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing) = False Then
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
						Cl_Funciones.IniciarBarrarProgreso("[VI] Procesando Documento", True, False)
						Dim TransaccionW As String
						TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(forma.TblTransaccion.TxtClave.Text, "IntTrEnsamble")



						StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
						StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
						StrSql += "AND IntTransaccion = '" & TransaccionW & "'" & vbCrLf
						StrSql += "And IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
						Cl_Funciones.EjecutaInstruccion(StrSql, 1)

						Dim proceso As New CL_FuncionesInv()
						proceso.KardexDocumento(TransaccionW, PDocumento, forma.DatFecha.EditValue)



					End If

					If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "intGenDocumentoCar") = 1 Then
						Cl_Funciones.IniciarBarrarProgreso("[VII] Procesando Documento", True, False)
						'Cl_FuncionesBD.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(forma.TblTransaccion.TxtClave.Text, "IntTrEnsamble"), Cl_VariablesGlobales.NroEstacion, False)
						Dim TransaccionW As String
						TransaccionW = forma.PTransaccionG.IntTransaccionGenDocumento

						StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
						StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
						StrSql += "AND IntTransaccion = '" & TransaccionW & "'" & vbCrLf
						StrSql += "And IntDocumento = " & forma.TxtDocumento.EditValue & vbCrLf
						Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					End If

					'se valida si la transacion maneja caso para que actualice el evento
					If forma.PTransaccionG.IntCasos = 1 And Impresion = True Then
						Cl_FuncionesBD.ActualziaConcecutivoDocumentoCaso(forma.TblTransaccion.TxtClave.Text, PDocumento, forma.TxtDocumento.EditValue)
					End If

					If forma.PTransaccionG.IntPuntoVenta = 1 Then
						Cl_Funciones.IniciarBarrarProgreso("[VIII] Procesando Documento", True, False)
						Dim TransaccionPago As String
						TransaccionPago = forma.PTransaccionG.IntTipoReciboPago
						Cl_FuncionesBD.ActualizaDocumentoPagoPos(TransaccionPago, PDocumento, forma.TxtDocumento.EditValue)
					End If
					'Se elimina el documento temporal
					forma.FuncionesBd.EliminaDocumento(forma.TblTransaccion.TxtClave.Text, DocAct, False)
					forma.TxtDocumento.Text = PDocumento

					'747935 - Se agrega validacion para que genere la cartera si tiene esta parametrizacion
					If forma.PDocumentoG.IntCartera = 1 And Impresion = True Then

						forma.PDocumentoG.IntDocumento = PDocumento
						If forma.PTransaccionG.IntManCuotas = 0 Then
							forma.PTransaccionG.IntManCuotas = 1
						End If

						Cl_FuncionesBD.GeneraCuotasDocumento(forma.PDocumentoG, forma.PTransaccionG)

					End If
				End If

			Else
				'Se Agrega este proceso por si es consecutivo al imprimir y tiene envio a la DIAN automatico y en el primer proceso ya se creo el documento
				If Impresion = True Then

					PDocumento = forma.TxtDocumento.EditValue
					If Cl_VariablesGlobales.InterfazEnlinea Then
						'If forma.TxtDocumento.Text <> Cl_VariablesGlobales.NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) = False Then

						If Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, forma.TblTransaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing) = False Then
							Return False
						End If
						'End If
					End If

					'se valida si la transacion maneja caso para que actualice el evento
					If forma.PTransaccionG.IntCasos = 1 Then
						Cl_FuncionesBD.ActualziaConcecutivoDocumentoCaso(forma.TblTransaccion.TxtClave.Text, PDocumento, forma.TxtDocumento.EditValue)
					End If

					'747935 - Se agrega validacion para que genere la cartera si tiene esta parametrizacion
					If forma.PDocumentoG.IntCartera = 1 Then

						'forma.PDocumentoG.IntDocumento = PDocumento
						If forma.PTransaccionG.IntManCuotas = 0 Then
							forma.PTransaccionG.IntManCuotas = 1
						End If

						Cl_FuncionesBD.GeneraCuotasDocumento(forma.PDocumentoG, forma.PTransaccionG)

					End If

				End If
			End If


			Return True
		Catch ex As Exception
			Throw ex
		End Try
	End Function

	'Public Sub ImprimirDoc2(ByVal NumRep As Byte, ByVal PCondicionDet As String)
	'    'Verificar que el formato este cargado si no esperar a que se carge
	'    Do While FormatoCargado = False
	'    Loop

	'    Dim Documento As Long
	'    Documento = CLng(forma.TxtDocumento.Text)


	'    Try
	'        Informe2.ImprimeDocumento(GetSqlDoc(Documento), GetSqlDetalleDoc(Documento, PCondicionDet), GetSqlAnexo1(NumRep, Documento, IntFormato), Reporte2, SubReporteDetalleDoc2, SubReporteCartera, ImprimeAnexo, Destino2, forma.TxtDocumento.Text)

	'    Catch ex As Exception
	'        Cl_Funciones.DesplegarError(ex)
	'    End Try
	'End Sub


	Public Sub CargaConsecutivo()
		Try
			forma.LblNumDoc.Visible = False
			If GIntActualizaConsecutivo = 1 Then
				forma.TxtDocumento.Text = CInt(Cl_VariablesGlobales.NroEstacion)
				forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion)
				forma.LblNumDoc.Visible = True
			Else
				'si la transaccion controla el consecutivo se asigna cero y cuando graba toma el consecutivo
				If forma.PTransaccionG.IntManConsecutivo Then
					forma.TxtDocumento.Text = 0
					forma.CambioValor = False
					forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion)
					forma.LblNumDoc.Visible = True
				Else
					'si no controla el consecutivo, le sugiere el siguiente numero
					forma.TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1
					forma.CambioValor = False
				End If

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
		Dim Saldo As Double
		Dim SaldoDisponible As Double
		Try
			With forma.DgrDetalle.GridView1
				PProducto = .GetRowCellValue(.FocusedRowHandle, "Producto")
				If PProducto <> Nothing Then

					PLote = .GetRowCellValue(.FocusedRowHandle, "Lote")
					PTalla = .GetRowCellValue(.FocusedRowHandle, "Talla")
					PColor = .GetRowCellValue(.FocusedRowHandle, "Color")
					PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")

					Saldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, "0", True, True, True, True)
					forma.LblExistencia1.Text = "Existencia: " & Saldo


					If forma.PTransaccionG.IntControlExistencias = 3 Then
						SaldoDisponible = Saldo - Cl_FuncionesBD.GetSaldoPedidoTotalXProducto(forma.PTransaccionG.IntIdTransaccion, PProducto)
						forma.LblExistencia1.Text += "  " & "Disponible:  " & SaldoDisponible
					End If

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

			Cl_FuncionesDoc.Recalcularvalores(forma.DgrDetalle, StrTransaccion, forma.TblTercero.TxtClave.Text, forma.PDocumentoG, forma.PTransaccionG, ValidaDiaSinIva, GBolIvaIncluido, True)

		Catch ex As Exception

		End Try

		'Cl_FuncionesDoc.Recalcularvalores(forma.DgrDetalle, StrTransaccion, forma.TblTercero.TxtClave.Text, forma.TblBodega.TxtClave.Text, forma.DatFecha.EditValue, MBytManejaEnsamble1, GBolIvaIncluido, GbytValidaDescuento, GintAsumeCantidadUno, GBytMensajeMaximo, GBytMensajeMinimo, GintCapturaTotal, forma.TxtPorDescuento.EditValue, GintDescuentoCompuesto, MintControlExistencias, IntValorUnitarioTr, MbytIncrementaSerie, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, NoCantidadFactor, AsignaFactor, GbytImpuesto1)


		' Ojo si no se hace doble no actualiza el iva, revisar
	End Sub



	Private Function PrecioKardex(ByVal PstrProducto As String, ByVal PstrLote As String, ByVal PstrBodega As String) As Double
		Return Cl_FuncionesBD.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, forma.TblTransaccion.TxtClave.Text, False)
	End Function

	Public Function CargarPrecio(ByVal PstrProducto As String, ByVal PintListaPrecios As Byte, ByVal PdatFecha As Date) As Double
		MintPrecio = 0
		If PintListaPrecios = 0 Then
			PintListaPrecios = 1
		End If
		If PintListaPrecios > 8 Then
			MsgBox("Lista de precios Invalida")
		Else
			MintPrecio = Cl_FuncionesBD.GetProductoPrecio(forma.TblBodega.TxtClave.Text, forma.TblTercero.TxtClave.Text, PstrProducto, 0, PdatFecha, "0")
		End If
		CargarPrecio = MintPrecio
	End Function

	''' <summary>
	''' Obtiene el sql de los documentos
	''' </summary>
	''' <param name="PDocumento"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetSqlDoc(ByVal PDocumento As Long, ByVal BtnImprmir As Boolean) As String
		Return Cl_FuncionesFormatos.GetSqlDocumentos(forma.TblTransaccion.TxtClave.Text, PDocumento, IntFormato, BtnImprmir)
	End Function

	''' <summary>
	''' SQL Detalle Documentos
	''' </summary>
	''' <returns>SQL DETALLE</returns>
	''' <remarks></remarks>
	Public Function GetSqlDetalleDoc(ByVal PDocumento As Long, ByVal PCondicion As String, PAgrupado As Byte, ByVal PFormato As Integer, ByVal PAgrupaDetalle As Boolean) As String
		Return Cl_FuncionesFormatos.GetSqlDetDoc(forma.TblTransaccion.TxtClave.Text, PDocumento, PCondicion, PAgrupado, PFormato, PAgrupaDetalle)
	End Function

	''' <summary>
	''' Sql impresion Anexo
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetSqlAnexo(ByVal NumRep As Byte, ByVal PintFormato As Integer, ByVal PDocumento As Long) As String

		Return Cl_FuncionesFormatos.GetSqlAnexo(forma, NumRep, PintFormato, forma.TblTransaccion.TxtClave.Text, PDocumento)
	End Function
	Private Function XValidaConsecutivoDocumento(ByVal Foco As Boolean) As Boolean

		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntManConsecutivo") = 1 Then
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
					If forma.TxtDocumento.Text <> CType(Cl_FuncionesBD.GetDocumentoConsecutivo(forma.TblTransaccion.TxtClave.Text), String) + 1 Then

						Cl_FuncionesForms.MensajeCritico("Consecutivo Invalido")
						If Foco Then
							forma.TxtDocumento.Text = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(forma.TblTransaccion.TxtClave.Text), String) + 1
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

		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntContFecha") = 1 Then
			FechaDoc1 = Cl_FuncionesBD.GetDocumentoCampoFecha(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text - 1, "DatFecha")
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

		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntBloqueoFecha") = 1 Then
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
		FrmPagos.WindowState = FormWindowState.Normal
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
		Dim Frmpago As New FrmPagoDoc(forma.TblTransaccion.TxtClave.Text, CInt(forma.TxtDocumento.Text), CDbl(forma.DgTotal.Text), forma.TblTercero.TxtClave.Text)
		Dim Msg As String = ""

		Try
			If forma.PTransaccionG.IntPagoF3 = 0 Then
				Frmpago.ShowDialog()
			Else

				If forma.ChkCartera.Checked = False Then
					Frmpago.ShowDialog()

				Else

					Frmpago.Estado = True
				End If
			End If






			If Frmpago.Estado Then

				'Guardar valores de pago y cambio
				forma.Pago.Text = Frmpago.Pago
				forma.Cambio.Text = Frmpago.Cambio
				forma.TxtNeto.Text = forma.DgTotal.Text
				Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, True)
				Grabar(True, False)

				If forma.PTransaccionG.IntOpcionEnvioDianPos > 0 Then

					Dim error_envio As Boolean = False
					Try
						'forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "402131")
						If forma.CmdDIAN.Visible = True Then 'CBool(forma.Permisos.Consultar.Tag) = True Then
							If forma.TransaccionFacturaE Then
								Dim enviar_D As Boolean = False
								If forma.PTransaccionG.IntOpcionEnvioDianPos = 1 Then
									Cl_Funciones.PararBarraProgreso()
									If Cl_FuncionesForms.MensajeInterrogacion("Transacción configurada para procesos de Documento Electrónico." & vbCrLf & vbCrLf & "¿Desea sincronizar este documento con la Dian?", False) = vbYes Then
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
											forma.PDocumentoG.IntDocumento = forma.TxtDocumento.EditValue
										End If

									End If
									Cl_Funciones.IniciarBarrarProgreso("...Procesando Documento...", True, False)
									Cl_FuncionesGenerales.EnvioDocumentoDian(forma.PTransaccionG, forma.PDocumentoG, error_envio)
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
					ImprimirDoc(0, "", Frmpago.IntCopias, 1, False)
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try

				'se valida si desde el formualrio de pago trae numero de copias
				If Frmpago.IntCopias <> 0 Then
					EstablecerFormatosTransaccion(2)
				End If


				If Cl_VariablesGlobales.MostrarBanco Then
					GrabaPagoxFormaPago()
				End If

				LoadObjetos(forma.PDocumentoG, forma.PTransaccionG)
				If forma.PTransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(forma.PDocumentoG.IntDocumento) = False) Then
					If forma.TransaccionFacturaE = True Then
						'valida que eldocumento no exista en TblFacturaE
						If Cl_FuncionesBD.GetFacturaECampoString(forma.PTransaccionG.IntIdTransaccion, forma.PDocumentoG.IntDocumento, "IntDocumento") = "" Then
							Cl_FuncionesGenerales.CreaDatosFacturaElectronica(forma.PDocumentoG)
						End If
					End If

				End If

				'Cargar el consecutivo si lo maneja
				CargaConsecutivo()
				'Generar nuevo doc
				Dim StrVendedorDef As String
				'se valida si el vendedor es del usuario o toma el defecto de la tabla.
				If forma.PTransaccionG.IntVendedorUsuario Then
					StrVendedorDef = Cl_VariablesGlobales.Usuario.Vendedor
				Else
					StrVendedorDef = Cl_FuncionesBD.GetTerceroVendedor(StrTerceroDef)
				End If
				' se valida si el control consecutivo es falso es al grabar y se debe asignar siempre y cuando controle consecutivo
				If forma.PTransaccionG.IntActualizaConsecutivo = 0 Then
					If forma.PTransaccionG.IntManConsecutivo Then
						forma.TxtDocumento.Text = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(forma.TblTransaccion.TxtClave.Text), String) + 1
					End If

				End If

				Dim DescuentoTerceroDef As Double = Cl_FuncionesBD.GetTerceroCampoDouble(StrTerceroDef, "IntDescuento")

				If forma.PTransaccionG.IntCreaEncabezadoDoc = 1 Then
					Cl_FuncionesBD.CreaDocumento(0, Msg, forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, forma.DatFecha.Text, forma.DatVence.Text, "1", "0", 0, 0, StrTerceroDef, "0", StrVendedorDef, 0, "0", "0", "0", "0", "0", forma.PTransaccionG.StrSucursalesDef, forma.PTransaccionG.StrCCostoDef, forma.PTransaccionG.StrSubCCostoDef, "0", "0", "0", StrBodegaDef, forma.PTransaccionG.StrBodegaDDef, Intturno, GintDefaultCartera, 1, 1, "", "0", Date.Now.Date, Date.Now.Date, forma.PTransaccionG.StrClaseDef, "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, DescuentoTerceroDef, 0, StrCaja, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Date.Now)
				Else
					forma.DgrDetalle.MDefecto()
					forma.TxtDocumento.Enabled = True
					forma.HgiText1_TeclaEnter(0)
					forma.TxtDocumento.Focus()
				End If

				' Para que no cargue 2 veces el documento y muestre el mismo mensaje de inconsistencia varias veces
				If EmpresaG.IntTempxUsuario = False Then
					LeerDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, True)
				End If
			End If
			LeerDocumento(forma.TblTransaccion.TxtClave.Text, CInt(forma.TxtDocumento.Text), True)
			EstablecerFormato(0, True)


			'[735933]
			If Frmpago.CambiaUsuario = True Then
				'Se recarga el formulario para que active nuevamente los botones dependiendo de los permisos del usuario
				LoadFormulario()
				forma.TblTransaccion.Focus()
				forma.LblUsuario.Text = " USUARIO:  " & Cl_VariablesGlobales.Usuario.Nombre
				SendKeys.Send("{ENTER}")
			End If

			'[744007] Se agrega para que luego de hacer el pago vuelva a levantar la ventana de lectura de ticket
			If Frmpago.Estado Then
				If forma.PTransaccionG.IntCreaEncabezadoDoc = 1 And forma.DgrDetalle.GridView1.RowCount <= 1 And forma.PTransaccionG.IntIngresoTicket Then
					LecturaTicket = True
				End If
			End If
		Catch ex As Exception
			Throw ex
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
			Strsql = Cl_FuncionesBD.GetTblFormatosTransaccion(forma.TblTransaccion.TxtClave.Text)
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
							Registros = Cl_FuncionesBD.GetDetalledocumentosRegistros(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, StrCond)
							If Registros > 0 Then
								If PComanda = True Then
									ImprimirComanda(0, StrCond, (Lector.Rows.Count - 1) - J, StrCond)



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

			'Se agrega para que al cambiar de fila solo totalice si no se maneja autoguardar
			If Cl_VariablesGlobales.AutoGuardar = False Then
				TotalizaDocumento()
			End If

			'[744007] Se agrega para que cada que se cree un nuevo registro en el detalle, levante el formulario de lectura de ticket
			If forma.DgrDetalle.GridView1.FocusedRowHandle = DevExpress.XtraGrid.GridControl.NewItemRowHandle And forma.PTransaccionG.IntIngresoTicket And forma.DgrDetalle.GridView1.RowCount >= 1 Then
				System.Windows.Forms.SendKeys.Send("{F1}")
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

			'Forma.DgrDetalle.ContextMenuStrip = Nothing

			BolExiste = True
			With forma.DgrDetalle.GridView1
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

						'Se valida si se maneja SaldoxLote
						If EmpresaG.IntInventarioLote Then
							'Si maneja Fecha de Vencimiento en los lotes y la TR tiene marcado LotexVencimiento asigna el lote proximo a vencer
							If EmpresaG.IntFechaLote And Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntLotexVencimiento") Then
								Dim Lote As String = Cl_FuncionesBD.LoteProximoVencer(PProducto, .GetRowCellValue(.FocusedRowHandle, "Bodega"), 0)
								.SetRowCellValue(.FocusedRowHandle, "Lote", Lote)
							End If
						Else
							.SetRowCellValue(.FocusedRowHandle, "Lote", 0)
						End If

					Case "cantidad"


						If .GetRowCellValue(.FocusedRowHandle, PstrCampoAnt) < forma.PTransaccionG.IntCantidadMinima Then
							forma.DgrDetalle.Valido = False
						End If

						If PstrCampo = "Producto" And .FocusedRowHandle = -2147483647 Then
							forma.DgrDetalle.Valido = True
						End If

						If forma.DgrDetalle.Valido = False Then

							Try
								.FocusedColumn = .Columns("Cantidad")
							Catch ex As Exception

							End Try

							Exit Sub
						End If

						'Case "vrunitario"

						'	If forma.DgrDetalle.Valido = False And PstrCampo = ""
						'		'forma.DgrDetalle.GridView1.FocusedColumn = forma.DgrDetalle.GridView1.Columns("cantidad")

						'		.FocusedColumn = .Columns("Producto")
						'		'forma.DgrDetalle.Focus()
						'                       Exit Sub
						'	End If
						'Case "pdes"

						'	If forma.DgrDetalle.Valido = False 
						'		'forma.DgrDetalle.GridView1.FocusedColumn = forma.DgrDetalle.GridView1.Columns("cantidad")
						'		'forma.DgrDetalle.Focus()
						'		.FocusedColumn = .Columns("Cantidad")
						'                       Exit Sub
						'	End If

					Case Else


				End Select

				Try
					If Columna.PrevFocusedColumn.AbsoluteIndex > 16 And forma.DgrDetalle.Valido = False And PstrCampo <> "Producto" Then
						.SetRowCellValue(.FocusedRowHandle, "Cantidad", 0)
						.SetRowCellValue(.FocusedRowHandle, "CantidadInv", 0)
						.FocusedColumn = .Columns("Cantidad")
						Exit Sub
					End If
				Catch ex As Exception

				End Try


				Try
					PstrCampo = Columna.FocusedColumn.FieldName
				Catch ex As Exception

				End Try



				Select Case LCase(PstrCampo)
					Case "cantidad"

						If (GintAsumeCantidadUno = 1 Or GintAsumeCantidadUno = 2) And forma.DgrDetalle.GridView1.IsNewItemRow(.FocusedRowHandle) = True Then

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
						forma.LblExistencia1.Text = Cl_FuncionesBD.GetVinculadoCampoString(forma.TblTercero.TxtClave.Text, MValor, "StrNombre")
					Case "vrunitario"

						If forma.PTransaccionG.IntPrecioUnitario = 8 Then
							SendKeys.Send("{ENTER}")
						End If
					Case Else
						If BytMuestraExistencias = 1 Then
							MuestraSaldo(True, True, True)
						End If
				End Select

				'Se agrega validacion para que no haga calculos cuando aun no se tiene cantidad en el detalle
				'caso - 704583
				Dim calcula_val As Boolean = True
				If PstrCampo.ToLower().Equals("gratis") Then
					calcula_val = False
				ElseIf PstrCampo.ToLower().Equals("producto") Or PstrCampo.ToLowerInvariant().Equals("lote") Or PstrCampo.ToLowerInvariant().Equals("unidad") Or PstrCampoAnt.ToLower().Equals("cantidad") Then
					calcula_val = False
				ElseIf PstrCampo.ToLower().Equals("cantidad") Then

					If MValor = 0 Then
						calcula_val = False
					End If
				End If
				If calcula_val = True Then

					If forma.DgrDetalle.ActualizoColumna And forma.DgrDetalle.Valido = True Then
						CalculaValores(MBytManejaEnsamble)
					End If
				End If

				forma.DgrDetalle.ActualizoColumna = False

				If forma.DgrDetalle.Valido = True And PstrCampoAnt = "Cantidad" Then
					.SetColumnError(.Columns("Cantidad"), String.Empty, vbEmpty)
				End If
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
		Dim PUbicacion As String = ""
		Dim PBodega As String = ""
		Dim Respuesta As Integer
		Dim Mensaje As String = ""
		Dim Cantidad As Double = PCantBase * GintSignoCantidad

		With forma.DgrDetalle.GridView1

			Try
				PProducto = .GetRowCellValue(.FocusedRowHandle, "Producto")
			Catch ex As Exception
				PProducto = ""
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
				PUnidad = .GetRowCellValue(.FocusedRowHandle, "Unidad")
			Catch ex As Exception
				PUnidad = ""
			End Try
		End With


		If MintValidaCantidad = 1 Then
			Dim CantidadMinima As Double = Cl_FuncionesBD.GetTransaccionCampoDouble(forma.TblTransaccion.TxtClave.Text, "IntCantidadMinima")
			If Cl_FuncionesDoc.ValidaCantidad(forma.TblTransaccion.TxtClave.Text, GBytMensajeMaximo, GBytMensajeMinimo, MintTipoTransaccion, MintControlExistencias, MBytManejaEnsamble, PProducto, PUnidad, PLote, PTalla, PColor, PBodega, Respuesta, Mensaje, Cantidad, CantidadMinima, PUbicacion) < 2 Then

				forma.DgrDetalle.SetVrDefectoGrid("Cantidad", Cantidad, True, True, True)
				forma.DgrDetalle.GridView1.FocusedColumn = forma.DgrDetalle.GridView1.Columns("Cantidad")
				If GintAsumeCantidadUno = 1 Then
					SendKeys.Send("{ENTER}")
				End If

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
			If GintAsumeCantidadUno = 1 Then
				SendKeys.Send("{ENTER}")
			End If

		End If

	End Sub
	Public Sub MuestraSaldo(ByVal PXLote As Boolean, ByVal PXTalla As Boolean, ByVal PXColor As Boolean)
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
					If PXLote Or PXTalla Or PXColor Then
						PLote = .GetRowCellValue(.FocusedRowHandle, "Lote")
						PTalla = .GetRowCellValue(.FocusedRowHandle, "Talla")
						PColor = .GetRowCellValue(.FocusedRowHandle, "Color")
					Else
						PLote = "0"
						PTalla = "0"
						PColor = "0"
					End If

					PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
					If BytMuestraExistencias = 1 Then
						MuestraSaldo()
					End If

					'forma.LblExistencia1.Text = "Existencia: " & Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, "0", PXLote, PXTalla, PXColor, True)



				End If

				If .IsNewItemRow(.FocusedRowHandle) Then
					SaldoI = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, "0", True, True, True, True)
					.SetRowCellValue(.FocusedRowHandle, "SaldoI", SaldoI)
					VUSaldoI = Cl_FuncionesBD.GetInventarioCosto(PProducto, PLote, PBodega, forma.TblTransaccion.TxtClave.Text, False)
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
				Cl_FuncionesDoc.ValidaCampos(forma.DgrDetalle, StrTransaccion, forma.TxtDocumento.Text, forma.TblTercero.TxtClave.Text, "0", forma.TblBodega.TxtClave.Text, forma.DatFecha.EditValue, Campo, 0, "", "", False, True, True, forma.TxtPorDescuento.EditValue, forma.PTransaccionG, forma.PDocumentoG)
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

		If VentanaPago = False Then
			VentanaPago = True
		Else
			VentanaPago = False
			Exit Sub
		End If

		'Proceso para modificar las formas de pago cuando el documento ya fue imprimido
		If e.KeyCode = Keys.F3 Then

			If Cl_FuncionesBD.ValidaModificarDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text) = False Then
				Cl_FuncionesForms.MensajeAdvierte("El documento ya esta sincronizado a la Dian")
				Exit Sub
			End If

			If MBytPuntodeVenta = 1 And Cl_FuncionesBD.GetDocumentoCampoDouble(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones") > 0 Then

				If Cl_FuncionesBD.GetEmpresaCampoByte("IntModificaFpago") = 0 Then
					Exit Sub
				End If

				If MsgBox("Desea modifcar la forma de pago ? ", vbYesNo + vbDefaultButton2) = vbYes Then
					forma.CmdGrabar.Enabled = True
				End If
			End If
		End If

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
						Cl_FuncionesDoc.ValidaCampos(forma.DgrDetalle, StrTransaccion, forma.TxtDocumento.Text, forma.TblTercero.TxtClave.Text, "0", forma.TblBodega.TxtClave.Text, forma.DatFecha.EditValue, Campo, Respuesta, Mensaje, PStrValor, False, True, True, forma.TxtPorDescuento.EditValue, forma.PTransaccionG, forma.PDocumentoG)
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
							Case Keys.Escape, Keys.Left, Keys.Down, Keys.Up, Keys.F3
								Dim CantDigitada As String = .EditingValue
								Dim Cantidad As String = .GetRowCellValue(.FocusedRowHandle, "Cantidad")

								If IsNothing(CantDigitada) Then
									CantDigitada = Cantidad
								End If

								If Cantidad IsNot Nothing And CantDigitada IsNot Nothing Then
									If Cantidad < forma.PTransaccionG.IntCantidadMinima Or CantDigitada < forma.PTransaccionG.IntCantidadMinima Then
										e.SuppressKeyPress = True
										.SetColumnError(.Columns("Cantidad"), "La cantidad minima debe ser: " & forma.PTransaccionG.IntCantidadMinima, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
										forma.PermitePagoPOS = False
									Else
										forma.PermitePagoPOS = True
									End If
								End If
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
								Precio = Cl_FuncionesBD.GetProductoPrecio(forma.TblBodega.TxtClave.Text, "0", Producto, Lista, Date.Now, "0")
							End If
							If Lista = 11 Then
								Precio = Cl_FuncionesBD.GetProductoUltimoPrecio(forma.TblTransaccion.TxtClave.Text, Producto, forma.TblTercero.TxtClave.Text)
							End If
							If Lista = 12 Then
								Precio = Cl_FuncionesBD.GetProductoUltimoPrecio(forma.TblTransaccion.TxtClave.Text, Producto, "0")
							End If
							If Lista > 0 Then
								Dim Pmensaje As String = ""

								Cl_FuncionesDoc.ValidaVrUnitario(Producto, .GetRowCellValue(.FocusedRowHandle, "Bodega"), .GetRowCellValue(.FocusedRowHandle, "Lote"), forma.TblTransaccion.TxtClave.Text, forma.TblTercero.TxtClave.Text, "0", forma.DatFecha.EditValue, Precio, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, Respuesta, Pmensaje, GBolIvaIncluido, True, forma.PTransaccionG.IntCostoAValidar, GintValidaPrecioMaximo, GBytListaPreciosMaximo)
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
				LeerDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, True)


			End If

			If e.KeyCode = Keys.F3 And forma.PermitePagoPOS = True Then
				If Grabar(True, False) Then
					If MBytPuntodeVenta = 1 Then
						If CDbl(forma.DgTotal.Text) <> 0 Then
							PagoDocumento()
							forma.CmdGrabar.Enabled = BtnGrabar
						ElseIf Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.Text) = False Then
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
				LeerDetalle(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, True)
			End If

			If e.KeyCode = Keys.F9 Then
				BolCuotas = Not (BolCuotas)
				LeerDetalle(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, True)
			End If

			If Not IsNothing(forma.DgrDetalle.GridView1.FocusedColumn) Then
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
				End If
				'se valida si buscar los item de la factura en el codigo de barras
				'735583 - Se agrega validacion para que cargue solo al inicio
				Dim Hab_formTicket As Boolean = False



				If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntIngresoTicket") = 0 And MostrarFormticket = True Then
					Hab_formTicket = False
					If Cl_FuncionesBD.GetDetalledocumentosRegistros(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "") = 0 And e.KeyCode = Keys.F1 Then
						Hab_formTicket = True
					End If
				Else
					If Cl_FuncionesBD.GetDetalledocumentosRegistros(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "") = 0 And MostrarFormticket = True Then
						'System.Windows.Forms.SendKeys.Send("{F1}")
						Hab_formTicket = True
					End If
				End If

				If Cl_FuncionesBD.GetDetalledocumentosRegistros(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "") > 0 And e.KeyCode = Keys.F1 And MostrarFormticket = True Then
					Hab_formTicket = True
				End If

				'[744007] Se agrega para que muestre correctamente el formulario al oprimir la tecla F1
				If e.KeyCode = Keys.F1 And MostrarFormticket = False Then
					MostrarFormticket = True
					Hab_formTicket = False
				End If

				If Hab_formTicket = True Then
					'Evita que aparezca la barra de busqueda en la parte superior del grid
					forma.DgrDetalle.GridView1.OptionsFind.AllowFindPanel = False
					Dim frm As New FrmSeleccionTextoTeclaEnter("EAN", "Leer Ticket", HgiText.TipoDatos.NumSf, "", False)
					Dim resp As DialogResult = frm.ShowDialog

					If resp = DialogResult.OK Then
						Dim NuevoText As String
						'Se agrega para que no se genere una excepcion cuando no se ingresa ningun valor
						If IsNothing(frm.StrTexto) Then
							MostrarFormticket = False
							Hab_formTicket = False
							Exit Sub
						Else
							'se elimina el ultimo caracter ya que es un numero aleatorio
							NuevoText = frm.StrTexto.Substring(0, frm.StrTexto.Length - 1)
						End If
						insertarDetalleBalanza(NuevoText)
						MostrarFormticket = False
						Hab_formTicket = False

						'[744007] Se actualiza el documento para que levante el formulario de lectura ticket luego de leer un ticket
						If forma.PTransaccionG.IntIngresoTicket Then
							LeerDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.EditValue, True)
						End If
					Else
						MostrarFormticket = False
						Hab_formTicket = False
					End If
				End If
			End If

			If e.KeyCode = Keys.F12 Then
				Dim Strsql As String
				Dim dtP As DataTable = New DataTable()
				Dim cmdP As New Cl_EjecutarSQL

				Strsql = CL_Permisos.GetPermisos("4011", 1, 1)
				dtP = cmdP.SelectSql(Strsql)

				If dtP.Rows.Count > 0 Then
					'         Grabar (0)
					Strsql = "UPDATE TblProductos "
					Strsql += "SET TblProductos.IntPrecioUnitario1 = [TblProductos].[Intultimocosto]*( 1 + ([tblproductos].[intporcentaje]/100))"
					Strsql += "From TblProductos INNER JOIN TblDetalleDocumentos ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto "

					Strsql += "WHERE TblDetalleDocumentos.IntTransaccion='" & forma.TblTransaccion.TxtClave.Text & "'"
					Strsql += "AND TblDetalleDocumentos.IntDocumento=" & Val(forma.TxtDocumento.Text)
					'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					Strsql = "UPDATE TblProductos  SET TblProductos.IntLiquida = 0"
					'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					Strsql = "UPDATE TblProductos "
					Strsql += "SET TblProductos.IntLiquida = 1"

					Strsql += "From TblProductos INNER JOIN TblDetalleDocumentos ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto "

					Strsql += "WHERE PTblDetalleDocumentos.IntTransaccion = '" & forma.TblTransaccion.TxtClave.Text & "'"
					Strsql += "AND TblDetalleDocumentos.IntDocumento = " & Val(forma.TxtDocumento.Text)
					'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					Dim FormaW As Form = Nothing
					'FrmReliquidaPrecios.Show(Transaccion.TxtClave.Text, TxtDocumento.EditValue)
					FormaW = New FrmReliquidaPrecios(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.EditValue)
					FormaW.Show()
				Else
					Cl_FuncionesForms.MensajeCritico("El Usuario no cuenta con los permisos necesarios para hacer modificaciones en el Maestro de Productos.")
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

			'[744007] Se asigna MostrarFormTicket en true para que muestre el ticket cuando vuelva a entrar a este metodo
			' Se asigna LecturaTicket en false para que no vuelva a entrar a esta condicion y no muestre el fromulario de lectura nuevamente
			If forma.PTransaccionG.IntCreaEncabezadoDoc = 1 And forma.DgrDetalle.GridView1.RowCount <= 1 And forma.PTransaccionG.IntIngresoTicket And LecturaTicket = True Then
				MostrarFormticket = True
				LecturaTicket = False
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
		Dim PrIntInteres As Double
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

		If DocumentoG.Impresiones = 0 Or forma.TransaccionFacturaE = True Then
			If Cl_VariablesGlobales.AutoGuardar = True Then
				Cl_FuncionesBD.GetTotalesDocumento(forma.PTransaccionG, forma.TxtDocumento.Text, forma.TblTercero.TxtClave.Text, "0", "0", "0", forma.DatFecha.EditValue, forma.DatVence.EditValue, 1, 1, 1, PrIntValor, PrIntDescuento, PrIntSubtotal, PrIntIva, PrIntImpuesto1, 0, PrIntInteres, PrIntTotal, 0, 0, 0, PrIntRetFte, PrIntRetCree, PIntRetIva, 0, PrIntNeto, 0, PrIntValorPar1, 0, 0, 0, 0, 0, 0, GintAjuste, PrIntImpuesto2)
			Else
				'724493
				Try
					Dim DTDetalle As DataTable = CmdDet.ds.Tables(0)
					Dim StrTercero As String
					PrIntValor = DTDetalle.Compute("SUM(Valor)", Nothing)
					PrIntDescuento = DTDetalle.Compute("SUM(VrDes)", Nothing)
					PrIntSubtotal = PrIntValor - PrIntDescuento
					PrIntIva = DTDetalle.Compute("SUM(VrIva)", Nothing)
					PrIntImpuesto1 = DTDetalle.Compute("SUM(VrImpuesto1)", Nothing)
					PrIntImpuesto2 = DTDetalle.Compute("SUM(VrImpuesto2)", Nothing)
					PrIntRetFte = DTDetalle.Compute("SUM(ReteFte)", Nothing)
					PrIntNeto = PrIntSubtotal + PrIntIva + PrIntImpuesto1 + PrIntImpuesto2

					'[764649] Se agrega para que calcule las retenciones cuando no se tiene el parametro AutoGuardarPos
					If forma.PTransaccionG.IntBasesTerceroReferencia = 1 Then
						StrTercero = "0"
					Else
						StrTercero = forma.TblTercero.TxtClave.Text
					End If

					PIntRetIva = Cl_FuncionesBD.GetRetencionDeIva(forma.PTransaccionG.IntIdTransaccion, forma.TxtDocumento.Text, PrIntSubtotal, 0, StrTercero, PrIntIva, PrIntRetFte)
					PrIntRetCree = Cl_FuncionesBD.GetRetencionCree(forma.PTransaccionG.IntIdTransaccion, forma.TxtDocumento.Text, 0, "", PrIntSubtotal, 0, StrTercero)
					PrIntTotal = PrIntNeto

				Catch ex As Exception

				End Try

			End If

			forma.TxtValor.Text = Decimal.Round(PrIntValor, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PrIntValor, 0)'

			Dim valordiferencia As Integer = 0
			If forma.CambioValor And forma.PTransaccionG.IntSumValaTotal = 1 Then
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


			forma.TxtValor.Text = Decimal.Round(PrIntValor, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PrIntValor, 0)'
			forma.TxtDescuento.Text = Decimal.Round(PrIntDescuento, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PrIntDescuento, 0)'
			forma.TxtSubTotal.Text = Decimal.Round(PrIntSubtotal, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PrIntSubtotal, 0)'
			forma.TxtIva1.Text = Decimal.Round(PrIntIva, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PrIntIva, 0)'

			forma.TxtImpuesto1.Text = Decimal.Round(PrIntImpuesto1 + PrIntImpuesto2, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PrIntImpuesto1, 0)'
			'forma.Txttotal.Text = Round(PrIntTotal1, 0)
			forma.TxtRetFte.Text = Decimal.Round(PrIntRetFte, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PrIntRetFte, 0).ToString'
			forma.TxtRetIva.Text = Decimal.Round(PIntRetIva, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PIntRetIva, 0).ToString'
			forma.TxtRetCree.Text = Decimal.Round(PrIntRetCree, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PrIntRetCree, 0).ToString'
			forma.TxtNeto.Text = Decimal.Round(PrIntNeto, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'Round(PrIntNeto, 0).ToString'
			forma.TxtValorPar1.Text = Decimal.Round(PrIntValorPar1, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) 'PrIntValorPar1'
			forma.TxtTotal.Text = Decimal.Round(PrIntTotal, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
			'705165 - Se asigna los valores que se obtiene de los calculos
			forma.PDocumentoG.IntValor = Decimal.Round(PrIntValor, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
			forma.PDocumentoG.IntDDescuento = Decimal.Round(PrIntDescuento, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
			forma.PDocumentoG.IntSubtotal = Decimal.Round(PrIntSubtotal, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
			forma.PDocumentoG.IntIva = Decimal.Round(PrIntIva, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
			forma.PDocumentoG.IntVrImpuesto1 = Decimal.Round(PrIntImpuesto1 + PrIntImpuesto2, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
			forma.PDocumentoG.IntRetFte = Decimal.Round(PrIntRetFte, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
			forma.PDocumentoG.IntRetIva = Decimal.Round(PIntRetIva, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
			forma.PDocumentoG.IntRetCree = Decimal.Round(PrIntRetCree, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
			forma.PDocumentoG.IntValorPar1 = Decimal.Round(PrIntValorPar1, forma.PTransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)

		End If
		CL_FuncionesPOS.MostrarGauge(forma.DgTotal, forma.TxtNeto.Text, True)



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
					forma.CmdImprimirLote.Enabled = True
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

	''' <summary>
	''' Crea un documento de pago con la información que se registro en el pago
	''' </summary>
	''' <remarks></remarks>
	Private Sub GrabaPagoxFormaPago()
		Dim DetallePago As New Cl_EjecutarSQL
		Dim J As Integer = 0
		Dim StrSql1 As String = ""
		Try

			Cl_FuncionesBD.EliminaPago(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text)
			Cl_FuncionesBD.GrabaCabPago(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, forma.TblTercero.TxtClave.Text, forma.DatFecha.DateTime.Date, forma.TblVendedor1.TxtClave.Text)
			Dim dtpagos As DataTable = DetallePago.SelectSqlDataSet(Cl_FuncionesBD.GetSqlDetallePago(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text), "TB1").Tables("TB1")
			For J = 0 To dtpagos.Rows.Count - 1

				StrSql1 = "Insert Into TblForPagos(IntEmpresa,IntTipoRecibo,IntRecibo,IntRegistro,IntForPago,StrBanco,StrDocumento,IntValor,IntNaturaleza,Intturno,StrCaja)" & vbCrLf
				StrSql1 += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql1 += ",'" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
				StrSql1 += "," & forma.TxtDocumento.Text & vbCrLf
				StrSql1 += "," & dtpagos.Rows(J)("IdRegistro") & vbCrLf
				StrSql1 += "," & dtpagos.Rows(J)("FormaPago") & vbCrLf
				StrSql1 += ",'" & dtpagos.Rows(J)("Banco") & "'" & vbCrLf
				StrSql1 += ",'" & dtpagos.Rows(J)("DocRef") & "'" & vbCrLf
				'Valida si la forma de pago es efectivo
				If Cl_FuncionesBD.GetTblFormasdePago(dtpagos.Rows(J)("FormaPago"), "IntFPGrupo") = 1 Then
					StrSql1 += "," & dtpagos.Rows(J)("Valor") - Cl_FuncionesBD.GetDocumentoCampoDouble(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "IntCambio") & vbCrLf
				Else
					StrSql1 += "," & dtpagos.Rows(J)("Valor") & vbCrLf
				End If
				StrSql1 += ", 1" & vbCrLf
				StrSql1 += ",'0'" & vbCrLf
				StrSql1 += ",'" & Cl_VariablesGlobales.NroEstacion & "'" & vbCrLf

				Cl_Funciones.EjecutaInstruccion(StrSql1, 1)
			Next

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub


	Public Sub LoadObjetos(ByRef DocumentoG As TblDocumentos, ByRef TransaccionG As TblTransacciones)
		Try
			'se valida el estado del usaurio para saber si se continua con el proceso
			If Cl_Versiones.VerificarEstadoUsuario(Cl_VariablesGlobales.FormaPpal, "MDocumentos") Then


				'obtiene la información de la transacción
				Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", forma.TblTransaccion.TxtClave.Text)

				'convierte el DataTable al objeto
				TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

				DocumentoG.IntEmpresa = Cl_VariablesGlobales.EmpresaActual
				DocumentoG.IntTransaccion = forma.TblTransaccion.TxtClave.Text
				DocumentoG.IntDocumento = If(forma.TxtDocumento.Text = "", 0, Convert.ToDouble(forma.TxtDocumento.Text))
				DocumentoG.IntAno = Cl_VariablesGlobales.AgnoActual
				DocumentoG.IntPeriodo = Cl_VariablesGlobales.PeriodoActual
				DocumentoG.IntAnoCartera = Cl_VariablesGlobales.AgnoActual
				DocumentoG.IntPeriodoCartera = Cl_VariablesGlobales.PeriodoActual
				DocumentoG.DatFecha = forma.DatFecha.EditValue
				'forma.PDocumentoG.Vencimiento = If(Forma.DatVence.EditValue Is Nothing, Forma.DatFecha.EditValue, Forma.DatVence.EditValue)
				'forma.PDocumentoG.Vencimiento = If(Forma.DatVence.EditValue Is Nothing, Forma.DatVence.EditValue, Date.MinValue)
				DocumentoG.DatVencimiento = If(IsDate(forma.DatVence.EditValue), forma.DatVence.EditValue, Date.Now)
				DocumentoG.StrTercero = forma.TblTercero.TxtClave.Text
				DocumentoG.IntVinculado = "0"
				DocumentoG.StrTerceroAux = "0"
				DocumentoG.IntDependenciaAux = "0"
				DocumentoG.StrDVendedor = forma.TblVendedor1.TxtClave.Text
				DocumentoG.StrTransportador = "0"
				DocumentoG.IntBodega = forma.TblBodega.TxtClave.Text
				DocumentoG.IntBodegaDes = "0"
				DocumentoG.StrClase = TransaccionG.StrClaseDef
				DocumentoG.StrMoneda = "0"
				DocumentoG.StrSucursal = TransaccionG.StrSucursalesDef
				DocumentoG.StrCCosto = TransaccionG.StrCCostoDef
				DocumentoG.StrSubCCosto = TransaccionG.StrSubCCostoDef
				DocumentoG.IntDocRef = If(forma.DocRef1.Text = "", 0, forma.DocRef1.Text)
				DocumentoG.IntTranAux = If(forma.TxtTransRef.Text = "", 0, forma.TxtTransRef.Text)
				DocumentoG.StrTranCostos = "0"
				DocumentoG.StrDocCostos = "0"
				DocumentoG.StrProductoP = "0"
				DocumentoG.IntCantidadP = "0"
				DocumentoG.IntBaseP = "0"
				DocumentoG.IntCosto1 = "0"
				DocumentoG.StrLoteP = "0"
				DocumentoG.StrTipoEvento = "0"
				DocumentoG.StrLocal = "0"
				DocumentoG.StrReferencia = "0"
				DocumentoG.StrReferencia1 = "0"
				DocumentoG.StrReferencia2 = "0"
				DocumentoG.StrReferencia3 = "0"
				DocumentoG.StrConceptoDocAdicional = TransaccionG.StrConceptoDocAdicionalDef
				DocumentoG.IntPedido = "0"
				DocumentoG.IntPorDescuento = If(forma.TxtPorDescuento.Text = "", 0, Val(forma.TxtPorDescuento.Text.Substring(0, forma.TxtPorDescuento.Text.Length - 1)) / 100)
				DocumentoG.StrPlazo = "0"
				DocumentoG.StrFormaDePagoDian = forma.TblFDePagoDian.TxtClave.Text
				DocumentoG.IntTipoDoc = Cl_FuncionesBD.GetDocumentoCampoDouble(forma.TblTransaccion.TxtClave.Text, DocumentoG.IntDocumento, "IntTipoDoc")
				DocumentoG.IntCuotas = 1
				DocumentoG.IntIntervaloCuotas = 1
				DocumentoG.IntPuntos = If(forma.TxtPuntos.Text = "", 0, CDbl(forma.TxtPuntos.Text))
				DocumentoG.DatVencimientoPuntos = If(IsDate(TransaccionG.DatVencePuntos), TransaccionG.DatVencePuntos, Cl_VariablesGlobales.FechaNula)
				DocumentoG.IntCaja = StrCaja
				DocumentoG.IntTurno = Intturno
				DocumentoG.StrParametroDoc = forma.TblParametro1.TxtClave.Text
				DocumentoG.IntConceptoNotasDian = If(forma.TxtConceptosDIAN.TxtClave.Text = "", 0, CInt(forma.TxtConceptosDIAN.TxtClave.Text))
				DocumentoG.DatFecha1 = Cl_VariablesGlobales.FechaNula
				DocumentoG.DatFecha2 = Cl_VariablesGlobales.FechaNula
				DocumentoG.DatFecha3 = Cl_VariablesGlobales.FechaNula
				DocumentoG.DatFecha4 = Cl_VariablesGlobales.FechaNula
				'Forma.DocumentoG.Cartera = Forma.ChkCartera.EditValue
				DocumentoG.IntCartera = If(forma.ChkCartera.EditValue, 1, 0)
				DocumentoG.IntTotalesManual = "0"
				DocumentoG.IntValor = If(forma.TxtValor.Text = "", 0, CDbl(forma.TxtValor.Text))
				DocumentoG.IntDDescuento = If(forma.TxtDescuento.Text = "", 0, CDbl(forma.TxtDescuento.Text))
				DocumentoG.IntSubtotal = If(forma.TxtSubTotal.Text = "", 0, CDbl(forma.TxtSubTotal.Text))
				DocumentoG.IntIva = If(forma.TxtIva1.Text = "", 0, CDbl(forma.TxtIva1.Text))
				DocumentoG.IntVrImpuesto1 = If(forma.TxtImpuesto1.Text = "", 0, CDbl(forma.TxtImpuesto1.Text))
				DocumentoG.IntTotal = If(forma.TxtTotal.Text = "", 0, CDbl(forma.TxtTotal.Text))
				DocumentoG.IntRetFte = If(forma.TxtRetFte.Text = "", 0, CDbl(forma.TxtRetFte.Text))
				DocumentoG.IntRetCree = If(forma.TxtRetCree.Text = "", 0, CDbl(forma.TxtRetCree.Text))
				DocumentoG.IntRetIva = If(forma.TxtRetIva.Text = "", 0, CDbl(forma.TxtRetIva.Text))
				DocumentoG.intPorIntereses = 0
				DocumentoG.IntRetIca = 0
				DocumentoG.IntValorPar1 = If(forma.TxtValorPar1.Text = "", 0, CDbl(forma.TxtValorPar1.Text))
				DocumentoG.IntValorPar2 = 0
				DocumentoG.IntValorPar3 = 0
				DocumentoG.IntValorPar4 = 0
				DocumentoG.IntCostoAgregado = 0
				DocumentoG.IntNeto = If(forma.TxtNeto.Text = "", 0, CDbl(forma.TxtNeto.Text))
				DocumentoG.IntFletes = 0
				DocumentoG.StrObservaciones = forma.Observaciones.Text
				DocumentoG.StrUsuarioGra = Cl_VariablesGlobales.Usuario.Usuario
				DocumentoG.StrTipoCartera = forma.PTransaccionG.StrTipoCarteraDef
				DocumentoG.IntBienCubierto = If(forma.ChkExcentoIVa.EditValue, 1, 0)
			Else
				Global.System.Windows.Forms.Application.Exit()
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Sub insertarDetalleBalanza(ByVal PstrCodigoEanDoc As String)
		Try
			Dim strSQL As String
			strSQL = "Select Count(*) FROM TblDetalleDocumentos" & vbCrLf
			strSQL += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			strSQL += "And IntBodega = '" & forma.TblBodega.TxtClave.Text & "'" & vbCrLf
			strSQL += " And StrSerie3 = '" & PstrCodigoEanDoc & "'" & vbCrLf
			strSQL += " And DatFecha1 = '" & Date.Now.Date & "'" & vbCrLf
			Dim Registros As Integer = Cl_VariablesGlobales.RetornaSql(strSQL)


			If Registros > 0 Then
				'se valida si el ticket ya fue descargado, buscando la cantidad de registros 
				If MsgBox("Ya este Ticket fue facturado, desea Volver a facturar", vbYesNo) = vbYes Then
					Cl_Funciones.IniciarBarrarProgreso("... Descargando Productos ...", False, False)
					Cl_FuncionesDoc.insertarDetalleBalanzaProceso(PstrCodigoEanDoc, forma.TblBodega.TxtClave.Text, forma.TblTransaccion.TxtClave.Text, CLng(forma.TxtDocumento.Text), forma.TblTercero.TxtClave.Text, "0", forma.TxtDescuento.EditValue)
					ActualizaVistaDocumento()
				Else
					LeerDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.EditValue, True)
					Cl_Funciones.PararBarraProgreso()
					Exit Sub
				End If
			Else
				Cl_Funciones.IniciarBarrarProgreso("... Descargando Productos ...", False, False)
				Cl_FuncionesDoc.insertarDetalleBalanzaProceso(PstrCodigoEanDoc, forma.TblBodega.TxtClave.Text, forma.TblTransaccion.TxtClave.Text, CLng(forma.TxtDocumento.Text), forma.TblTercero.TxtClave.Text, "0", forma.TxtDescuento.EditValue)
				ActualizaVistaDocumento()

				'Pone el foco en la ultima fila
				forma.DgrDetalle.GridView1.ClearSelection()
				forma.DgrDetalle.GridView1.FocusedRowHandle = DevExpress.XtraGrid.GridControl.NewItemRowHandle
			End If
			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Sub ActualizaVistaDocumento()
		Try
			LoadObjetos(forma.PDocumentoG, forma.PTransaccionG)
			Dim CmdCuotas As New Cl_EjecutarSQL
			Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, forma.PDocumentoG, forma.PTransaccionG, forma.CambioValor, BolExiste, 0, CmdDet, CmdCuotas, False, IntFormato, Me, forma.TransaccionFacturaE)
			LeerDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.EditValue, True)
		Catch ex As Exception

		End Try
	End Sub

	Public Function ValidaDocRef() As Boolean
		Dim Msg As String = ""
		Try
			ValidaDocRef = True
			If MBytReversaCartera = 1 Then
				If Cl_FuncionesBD.ValidaDocumento(forma.TxtTransRef.EditValue, forma.DocRef1.EditValue) = False Then
					If MsgBox("Documento no Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
						If Cl_FuncionesBD.ValidaFechaPeriodo(forma, forma.DatFecha.DateTime.Date, True) = True Then
							Cl_FuncionesBD.CreaDocumento(1, Msg, forma.TxtTransRef.EditValue, forma.DocRef1.EditValue, forma.DatFecha.EditValue, forma.DatFecha.EditValue, "1", "0", 0, 0, forma.TblTercero.TxtClave.Text, 0, forma.TblVendedor1.TxtClave.Text, 0, "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTransaccionCampoString(forma.TxtTransRef.EditValue, "StrBodegaDef"), "0", 0, 1, 0, 0, "", "0", Date.Now.Date, Date.Now.Date, "0", "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, 0, 0, False, "0", Now.Date)
						Else

							forma.DatFecha.Focus()

							Return True

						End If


					End If


				End If
				If Cl_FuncionesBD.GetDocumentoCampoString(forma.TxtTransRef.EditValue, forma.DocRef1.EditValue, "StrTercero") <> forma.TblTercero.TxtClave.Text Then
					Cl_FuncionesForms.MensajeCritico("El Documento Referencia no Pertenece al tercero")
					'forma.TabEncabezado1.SelectedTabPage = forma.TabEncabezado1.TabPages(0)

					Return False
				End If
			End If
		Catch ex As Exception
			Throw ex
		End Try




	End Function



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

	Public Sub RedimensionarFormatosTransaccion()
		Try
			NumF = Cl_FuncionesBD.GetFormatosTransaccion(forma.TblTransaccion.TxtClave.Text)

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
	''' Imprime Documento en lote
	''' </summary>
	''' <param name="DocInicio">Documento Inicial</param>
	''' <param name="DocFinal">Documento Final</param>
	''' <remarks></remarks>
	Public Sub ImprimirDocLote(ByVal NumRep As Byte, ByVal DocInicio As Integer, ByVal DocFinal As Integer, ByVal PCondicionDet As String, ByVal Linea As ArrayList, ByVal PNomFacturaE As Boolean, Optional ByVal EnvAnexo As Boolean = False)
		Dim Informe As New Cl_Informes(forma)
		Dim i As Integer = 0
		Dim Ndoc As Integer = 0
		Ndoc = DocFinal - DocInicio + 1
		Dim SqlDoc(1) As String
		Dim SqlDetalleDoc(1) As String
		Dim SqlAnexoDoc(1) As String
		Dim Doc As Integer = 0
		Dim valida_pago As Boolean


		'Se valida si es del proceso de impresion por lote en true nombre Factura Electronica para que recalcule el CUFE y lo actualice en la tabla
		'If PNomFacturaE Then

		'	Try
		'		Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Recalculando CUFE en Documentos... " & vbCrLf & "del " & DocInicio & " al " & DocFinal
		'		Cl_FuncionesGenerales.GeneraFacturaE(DocInicio, DocFinal, forma.PTransaccionG, True)

		'	Catch ex As Exception
		'		Throw ex
		'	End Try
		'End If

		Doc = DocInicio

		Try
			Array.Resize(SqlDoc, Ndoc)
			Array.Resize(SqlDetalleDoc, Ndoc)
			Array.Resize(SqlAnexoDoc, Ndoc)

			For i = 0 To Ndoc - 1

				Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando impresión en lote ... " & vbCrLf & "de " & Doc & " a " & DocFinal
				Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, False, False)
				If Cl_FuncionesBD.ValidaDocumento(forma.TblTransaccion.TxtClave.Text, Doc) Then
					If ActualizaVal(NumRep) = 1 Then
						Call Cl_FuncionesDoc.ActualizaDocValores(forma.TblTransaccion.TxtClave.Text, Doc, 1)
					End If

					Try
						'706753 - Si tiene cartera y una de las opciones que valide si tiene pago 
						If (forma.PTransaccionG.IntPagoF3 = 0 Or forma.PTransaccionG.IntPagoF3 = 2) And forma.ChkCartera.Checked = True Then
							valida_pago = False
						End If

						If Cl_FuncionesDoc.ValidaPago(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, MBytPuntodeVenta, valida_pago, CDbl(forma.DgTotal.Text)) = False Then
							Exit Sub
						End If
						'If Cl_FuncionesBD.GetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones") = 0 Then
						forma.TxtDocumento.Text = Doc
						LeerDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, True)
						LoadObjetos(forma.PDocumentoG, forma.PTransaccionG)
						'Valida que el boton grabar esta activo.
						If forma.CmdGrabar.Enabled Then
							'se valida si tiene grabar al imprimir
							If Cl_VariablesGlobales.GrabarAlImprimir Then
								'Se envia True al final para indicar que es impresion por lote y no Haga procesos de FacturaE
								Grabar(True, False)
								' ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, forma.PDocumentoG, forma.PTransaccionG, forma.CambioValor, BolExiste, forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, forma, forma.TransaccionFacturaE))
							End If
							'se valida si tiene concecutivo al imprimir
							If forma.PTransaccionG.IntActualizaConsecutivo = 1 Then
								If ActConsecutivodocumento(True) = False Then
									Exit Sub
								End If

								'Cuando los Documentos Inicial o Final del rango son temporales, se cambian por los consecutivos asignados
								If forma.PDocumentoG.IntDocumento = DocInicio Then
									DocInicio = forma.TxtDocumento.Text
								End If

								If forma.PDocumentoG.IntDocumento = DocFinal Then
									DocFinal = forma.TxtDocumento.Text
								End If

								forma.PDocumentoG.IntDocumento = forma.TxtDocumento.Text
								'ActualizaconsecutivoDocumento()
								'Doc = forma.PDocumentoG.IntDocumento
							End If
							'End If
						End If

					Catch ex As Exception
					End Try

					Select Case forma.PTransaccionG.IntTipoDocumentoElectronico
					'se valida si es documento soporte 
						Case 7, 8
							Dim Archivo As String = Cl_FuncionesBD.GetFacturaECampoString(forma.PDocumentoG.IntTransaccion, forma.PDocumentoG.IntDocumento, "StrRutaPdf")
							'Se valida si trajo ruta de archivo
							If IsNothing(Archivo) Then
								Cl_FuncionesForms.MensajeInforma("Documento sin enviar a la Plataforma de Factura Electrónica")
							Else
								Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
							End If
							'si es cualqueir otro tipo de documento
						Case Else
							SqlDoc(i) = Cl_FuncionesDoc.GetSqlDoc(forma.PDocumentoG, forma.PTransaccionG, forma.PDocumentoG.IntDocumento, True)
							If IntTipoFormato(NumRep) = 20 Then

								SqlDetalleDoc(i) = Cl_FuncionesFormatos.GetSqlDetDocEnsamble(forma.PDocumentoG.IntTransaccion, forma.PDocumentoG.IntDocumento, PCondicionDet, Agrupa(NumRep), IntFormato)
							Else
								SqlDetalleDoc(i) = Cl_FuncionesDoc.GetSqlDetalleDoc(forma.PDocumentoG, forma.PTransaccionG, PCondicionDet, Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep))
							End If

							If ImprimeAnexo(NumRep) Then
								SqlAnexoDoc(i) = Cl_FuncionesDoc.GetSqlAnexoDoc(NumRep, IntFormato, forma.PDocumentoG, forma.PTransaccionG)
							Else
								SqlAnexoDoc(i) = ""
							End If


							If String.IsNullOrEmpty(Cl_FuncionesBD.GetDocumentoCampoString(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "StrFacturaECufe")) And forma.TransaccionFacturaE = True Then
								Cl_FuncionesForms.MensajeAdvertencia("Documento sin enviar a la Plataforma de Factura Electrónica")
							ElseIf Cl_FuncionesBD.GetDocumentoCampoString(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "StrFacturaECufe") = "0" And forma.TransaccionFacturaE = True Then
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

			Cl_Funciones.PararBarraProgreso()
			Dim Envio As Integer
			Envio = Cl_FuncionesBD.GetCorreoEnvio
			Select Case forma.PTransaccionG.IntTipoDocumentoElectronico
				Case 7, 8
				Case Else
					Informe.ImprimeDocumentoLote2SubReportes(SqlDoc, SqlDetalleDoc, SqlAnexoDoc, Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), forma.TblTransaccion.TxtClave.Text, DocInicio, DocFinal, IntFormato, Destino(NumRep), ImprimeAnexo(NumRep), Envio, Linea, "1", PNomFacturaE, EnvAnexo)
					Informe.FinalizaImpresionLote(Destino(NumRep), Envio)
			End Select

			Dim StrSql As String
			StrSql = "Update TblDocumentos" & vbCrLf
			StrSql += "Set Impresiones = Impresiones + 1" & vbCrLf
			StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion = '" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And IntDocumento >= " & DocInicio & vbCrLf
			StrSql += "And IntDocumento <= " & DocFinal & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1)




			'Doc = DocInicio
			'For i = 0 To Ndoc - 1
			'Cl_FuncionesBD.SetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, Doc, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(forma.TblTransaccion.TxtClave.Text, Doc, "Impresiones") + 1)
			'Doc += 1
			'Next i

			forma.DgrDetalle.MDefecto()
			forma.TxtDocumento.Focus()
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
End Class
