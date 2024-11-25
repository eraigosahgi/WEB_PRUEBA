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
Imports System.Net

Public Class Ctrl_Documentos
	Private Forma As FrmDocumentos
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
	Public MbytActivoFijo As Byte
	Dim MbytImptoPlastico As Byte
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
	Dim GintImpuesto2 As Byte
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
	Dim GbytImpuesto2 As Byte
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
	Dim StrTerceroAuxDef As String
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
	Dim MbytDependenciaAux As Byte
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
	Public EnvAnexo As Boolean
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
	'Variables para el manejo de puntos Colombia
	Public Shared TerceroTienePuntosColombia As Boolean
	Public Shared OperacionesPC As New OperacionesPC
	Public Shared PuntosColombiaDisponible As Integer
	Public Shared PlataDisponiblePuntosColombia As Double
	Public Shared ValorPuntosColombia As Integer
	Public Shared TokenPuntosColombia As String
	Public Shared TerceroPuntosColombia As String
	Public Shared TipoDocumentoPuntosColombia As String
	Public Shared NintentosPuntosColombia As Integer
	Public Shared PinRedimirPuntosColombia As Integer = 0
	Public Shared TransaccionManejaPuntosColombia As Integer
	'Aqui se almacena el codigo de forma de pago de la empresa con la que esta asociada la forma de pago de Puntos Colombia
	Public Shared CodigoFPPuntosColombiaEmpresa As Integer
	Public Shared DocumentoConsecutivoActual As Integer ' Se utiliza para saber cual es el codigo del documento para enviar en las peticiones de balance y envio de codigo OTP al cliente
	Public Shared TransaccionActual As String ' Se utiliza para saber cual es el codigo de la transaccion para enviar en las peticiones de balance y envio de codigo OTP al cliente
	Public Shared CambioPuntosColombia As Double ' Se utiliza para saber cual es el cambio que de debe restar a la forma de pago para no enviar todo ya que estariamos reportando un acumulado errado.
	Public ValidaDiaSinIva As Boolean
	Dim InactivoBtnDian As Boolean
	Public Contador As Integer
	Public ProcesoConvertirFE As Boolean = False
	Public EmpresaG = New ConexionDatosHGInet.TblEmpresas

	Public Sub New(ByVal form As FrmDocumentos, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Forma = form
		CmdDet = New Cl_EjecutarSQL(obj_variables_globales)
		CmdCuotas = New Cl_EjecutarSQL(obj_variables_globales)

		Forma.LblDato1A.Text = ""
		Forma.LblDato2A.Text = ""
		Forma.LblDato3a.Text = ""
		Forma.LblDato4a.Text = ""

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If
		Dim Empresa As DataTable = Cl_FuncionesBD.GetTabla("TblEmpresas", EmpresaActual, 0, obj_variables_globales)

		EmpresaG = Empresa.DataTableToList(Of TblEmpresas)().FirstOrDefault()

	End Sub

	''' <summary>
	''' Consulta el Documento invocado
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocumento"></param>
	''' <param name="Foco"></param>
	''' <remarks></remarks>
	Public Sub LeerDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal Foco As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VActivar As Boolean = True
		Try

			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			If Not IsNothing(obj_variables_globales) Then
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdAplicativo = obj_variables_globales.IdAplicativo
			End If

			Forma.QuitarAlertas()

			Forma.DgrDetalle.Enabled = VActivar
			Forma.DgrCuotas.Enabled = VActivar
			'HabilitarCamposDocumento1(2, False)
			If LeerEncabezado(PTransaccion, PDocumento, Foco, obj_variables_globales) Then

				VActivar = True
				'se valida si el documento esta impreso o si la transaccion maneja bloqueo en la gestion de documentos y el doc esta gestionado 
				If Cl_FuncionesBD.GetDocumentoCampoInteger(PTransaccion, PDocumento, "Impresiones", obj_variables_globales) > 0 Or (Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntAccionGestionPedido", obj_variables_globales) = 1 And Cl_FuncionesBD.GetDocumentoCampoInteger(PTransaccion, PDocumento, "IntGestion", obj_variables_globales) > 0) Then
					VActivar = False
				End If

				' ojo caso 176661

				'If forma.CmdGestion1.Enabled = True Then
				'VActivar = True
				'End If


				If Forma.CmdGestion.Tag = True Then
					VActivar = True
				End If



				'Valida si el documento es nuvo
				If Cl_FuncionesBD.ValidaDocumento(PTransaccion, PDocumento, obj_variables_globales) = False Then
					' Valida si esta dentro del periodo
					If Cl_FuncionesBD.ValidaDocumentoPeriodo(PTransaccion, PDocumento, False, obj_variables_globales) = False Then
						VActivar = False
					End If
				Else
					'valida si el parametro de No Control Periodo esta activo
					If GbytControlPeriodo = 0 Then
						If Cl_FuncionesBD.ValidaDocumentoPeriodo(PTransaccion, PDocumento, False, obj_variables_globales) = False Then
							VActivar = False
						End If
					End If
				End If


				If Cl_FuncionesBD.GetPeriodoAbierto(AgnoActual, PeriodoActual, False, False, obj_variables_globales) = False Then
					VActivar = False
				End If
				If EstadoTr = 0 Then
					VActivar = False
				End If


				Try
					'Puntos Colombia
					'Valida si el documento tiene alguna transacción exitosa de de redencion o acumulación para entonces Bloquear el Documento
					Dim DtTransaccionPC As DataTable = New DataTable()
					'El parametro TipoTransaccion es para que pueda buscar tanto las transacciones de redención, como las de acumulación y asi cancelar ambas, en caso de que las tenga.
					'cuando esta en cero, busca todas.
					DtTransaccionPC = Cl_FuncionesBD.ObtenerTransaccionPC(PTransaccion, PDocumento, String.Format("{0},{1},{2}", TipoTransaccion.Redencion.GetHashCode(), TipoTransaccion.Acumulacion.GetHashCode, TipoTransaccion.Anulacion.GetHashCode), 1, obj_variables_globales)
					If DtTransaccionPC.Rows.Count() > 0 Then
						VActivar = False
					End If
				Catch ex As Exception

				End Try


				HabilitarCamposDocumento(2, VActivar, False)


				If Forma.CmdGestion.Tag = False Then
					'Validación del parametro de Control Cambios
					GintControlCambio = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntControlCambios", obj_variables_globales)
					If GintControlCambio = 1 Then
						HabilitarEncabezado(2, False)
						HabilitarTotales(2, False)
					End If
				End If


				'Valida si el documento ya se sincronizo a la DIAN y fue rechazado permite su modificaciòn si retorna falso no permite edicion
				If Cl_FuncionesBD.ValidaModificarDocumento(PTransaccion, PDocumento, obj_variables_globales) = False Then
					HabilitarCamposDocumento(2, False, False)
					Forma.CmdDIAN.Enabled = False
					InactivoBtnDian = True
					'se valida si el documento no hassido impreso para activar boton imprimir
					If Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones", obj_variables_globales) = 0 Then

						If Forma.CmdImprimir.Tag = True Then
							Forma.CmdImprimir.Enabled = True

						End If
					End If
					'
					Dim FacturaE As DataTable = Cl_FuncionesBD.GetTabla("TblFacturaE", PTransaccion, PDocumento, obj_variables_globales)
					If FacturaE.Rows.Count <> 0 Then
						If FacturaE.Rows(0)("IntProceso") = 94 Then
							Cl_FuncionesForms.MensajeInforma("El documento se encuentra en estado pendiente de sincronización a la DIAN")
							Forma.CmdDIAN.Enabled = True
						End If
					End If

				Else
					InactivoBtnDian = False
					Forma.CmdDIAN.Enabled = True
				End If

				'se valida si ya se inactivo el boton de la Dian para no ingresar
				If InactivoBtnDian = False Then
					'Valida si la transaccion genera documento auxiliar
					If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntGenDocumento", obj_variables_globales) Then
						'se valida si es de factura electronica y ya se sincronizo a la DIAN 
						Dim TransaccionAux As String = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion, "IntTransaccionGenDocumento", obj_variables_globales)

						'Valida si el documento ya se sincronizo a la DIAN y fue rechazado permite su modificaciòn
						If Cl_FuncionesBD.ValidaModificarDocumento(TransaccionAux, PDocumento, obj_variables_globales) = False Then
							HabilitarCamposDocumento(2, False, False)
							Forma.CmdDIAN.Enabled = False
						Else
							Forma.CmdDIAN.Enabled = True

						End If

					End If
				End If

				'If Forma.TransaccionFacturaE Then
				'    Forma.TxtDocumento.BackColor = Color.Coral
				'    Forma.TxtDocumento.ToolTip = "Mensaje en caso de Error"
				'Else
				'    Forma.TxtDocumento.BackColor = Color.White
				'End If

				Forma.btnMostrar.Enabled = True
				Forma.PcamposTab0 = MayorTabindex(Forma.TabEncabezado1, 0)
				Forma.PcamposTab1 = MayorTabindex(Forma.TabEncabezado1, 1)
				Forma.PcamposTab2 = MayorTabindex(Forma.TabEncabezado1, 2)
				Forma.Pcampo1Tab0 = Campo1Tabindex(Forma.TabEncabezado1, 0)
				Forma.Pcampo1Tab1a = Campo1Tabindex(Forma.TabEncabezado1, 1)
				Forma.Pcampo1Tab2 = Campo1Tabindex(Forma.TabEncabezado1, 2)
				LeerDetalle(PTransaccion, PDocumento, Foco, obj_variables_globales)
				If Cl_FuncionesBD.ValidaDocumento(PTransaccion, PDocumento, obj_variables_globales) = False Then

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
					If IdAplicativo = 4 Then
						If Forma.TransaccionG.IntPuntoVenta = 1 Then
							HabilitarCamposDocumento(2, False, False)
						End If
					End If

				End If
				Forma.Agrego = False
			Else
				'Cl_FuncionesBD.CreaDocumento1(PTransaccionS, PDocumento, PdatFecha, PdatVence, PstrTercero, PstrVinculado, PstrVendedor, 0, PstrReferencia, PstrReferencia2, "0", "0", "0", "0", PintDocRef, 1, PstrTerceroAux, PIntBodega, 1, 0, PStrObservaciones, PStrLocal, PDatFecha1, PDatFecha2, PstrClase, PIntPorDescuento, PDatFeclDescuentoFin, PIntTipoDoc, PintRetFte, PintRetIva, PBytTotalesManual, PIntPorDescuento, PIntFlete, 0)


			End If
			Forma.BtnListaChequeo.Enabled = True
			LeerDescuento(PTransaccion, PDocumento, obj_variables_globales)

			Dim controlador As New Ctrl_PuntosColombia
			'Si el tercero en puntos colombia ya fue consultado, entonces no se consulta nuevamente
			Cl_VariablesGlobales.TerceroActual = Forma.TblTercero.TxtClave.Text
			If TerceroPuntosColombia <> controlador.ObtenerTerceroPC(Forma.TblTercero.TxtClave.Text) Then
				TerceroPuntosColombia = String.Empty
			End If
			Forma.ValidaterceroPuntosColombia(False)
			'se valida si la opcion de exclusion de iva estaactiva
			If Forma.ChkExcentoIVa.Checked Then
				'se valdia si las fechas estan dentro de los dias sin iva
				If Cl_FuncionesBD.GetDiasSinIva(Forma.DatFecha.Text, obj_variables_globales) Then
					ValidaDiaSinIva = True
				Else
					ValidaDiaSinIva = False
				End If
			Else
				ValidaDiaSinIva = False
			End If
			'se valida si la transaccion tiene el parametro de bloqueo fecha
			If Forma.TransaccionG.IntBloqueoFecha Then
				'se compara la fecha actual con la del documento
				If Cl_FuncionesFecha.Fecha(Forma.DatFecha.EditValue) <> Cl_FuncionesFecha.Fecha(Date.Now) Then
					Cl_FuncionesGenerales.HabilitarDetalle(2, False, Forma)
				End If

			End If

			If Forma.TransaccionG.IntProductoProduccion Then
				ActivaDetProduccion(obj_variables_globales)
			End If

			If Forma.TransaccionG.IntCostoXEtapas = 2 And Forma.CmdGrabar.Enabled Then
				Forma.GbLiqCostos.Enabled = True
			Else
				Forma.GbLiqCostos.Enabled = False
			End If
		Catch ex As Exception
			Throw ex
		End Try


	End Sub

	Public Sub LeerDetalle(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal Foco As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(2)
			Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(1)
			Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(0)

			Forma.TblTransaccion.Enabled = False

			If BolCuotas = True Then
				Forma.DgrCuotas.Visible = True
				Forma.DgrDetalle.Visible = False
				LeerCuotas(PTransaccion, PDocumento, Foco, obj_variables_globales)

			Else
				Forma.DgrCuotas.Visible = False
				Forma.DgrDetalle.Visible = True
				LeerProductos(PTransaccion, PDocumento, Foco, obj_variables_globales)

			End If
			Forma.TblTransaccion.Enabled = True
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub LeerProductos(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Foco As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'Dim sqlp As String = ""
		Dim StrSql As String = ""
		Cl_VariablesGlobales.CampoActual = Forma.TblTercero.TxtClave.Text
		GintSignoCantidad = 1
		Forma.DgrDetalle.GridView1.Appearance.Row.BackColor = Color.White

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim TotalizaCantidad As Boolean = Cl_VariablesGlobales.TotalizaCantidad
		Dim RepFormatoPorcentaje2 As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim RepFormatoFechaHora As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim Serie3 As String = Cl_VariablesGlobales.Serie3
		Dim Serie2 As String = Cl_VariablesGlobales.Serie2
		Dim serie1 As String = Cl_VariablesGlobales.Serie1
		Dim serie As String = Cl_VariablesGlobales.Serie
		Dim IdEdicion As Integer = Cl_VariablesGlobales.IdEdicion
		Dim DesColor As String = Cl_VariablesGlobales.DesColor
		Dim SaldoXColor As Boolean = Cl_VariablesGlobales.SaldoXColor
		Dim DesTalla As String = Cl_VariablesGlobales.DesTalla
		Dim SaldoXTalla As Boolean = Cl_VariablesGlobales.SaldoXTalla
		Dim DesLote As String = Cl_VariablesGlobales.DesLote
		Dim SaldoXLote As Boolean = Cl_VariablesGlobales.SaldoXLote

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			TotalizaCantidad = obj_variables_globales.TotalizaCantidad
			RepFormatoPorcentaje2 = obj_variables_globales.EmpresaActual
			RepFormatoFechaHora = obj_variables_globales.EmpresaActual
			Serie3 = obj_variables_globales.Serie3
			Serie2 = obj_variables_globales.Serie2
			serie1 = obj_variables_globales.EmpresaActual
			serie = obj_variables_globales.Serie
			IdEdicion = obj_variables_globales.IdEdicion
			DesColor = obj_variables_globales.DesColor
			SaldoXColor = obj_variables_globales.SaldoXColor
			DesTalla = obj_variables_globales.DesTalla
			SaldoXTalla = obj_variables_globales.SaldoXTalla
			DesLote = obj_variables_globales.DesLote
			SaldoXLote = obj_variables_globales.SaldoXLote
		End If

		Try
			Forma.DgrDetalle.Visible = True
			StrSql = SqlDetalleDoc(Ptransaccion, Pdocumento, False, obj_variables_globales)

			CmdDet = New Cl_EjecutarSQL(obj_variables_globales)
			'If Not IsNothing(obj_variables_globales) Then
			'	CmdDet.CerrarConexionSQL()
			'	CmdDet = New Cl_EjecutarSQL(obj_variables_globales)
			'End If

			LeerProductosComando(CmdDet)

			'Forma.DgrDetalle.DataSource = CmdDet.SelectSqlDataSet(StrSql, "TB1", True, obj_variables_globales).Tables("TB1")

			'With CmdDet
			'	.ds.Tables("TB1").Columns("Empresa").DefaultValue = EmpresaActual
			'	.ds.Tables("TB1").Columns("Transaccion").DefaultValue = Ptransaccion
			'	.ds.Tables("TB1").Columns("Documento").DefaultValue = Pdocumento
			'	.ds.Tables("TB1").Columns("Producto").DefaultValue = ""
			'	.ds.Tables("TB1").Columns("Gratis").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Remesa").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Lote").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("ActivoFijo").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Talla").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Color").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Ubicacion").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Serie").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Serie1").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Serie2").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Serie3").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("DocRefD").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("VrCosto").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Cantidad").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("SaldoI").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("VUSaldoI").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("SaldoF").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("VUSaldoF").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("VrBaseImpto").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("ImptoPlastico").DefaultValue = 0

			'	'cmdDet.ds.Tables("TB1").Columns("VrUnitario").DefaultValue = 0
			'	If NoCantidadFactor = 0 Then
			'		.ds.Tables("TB1").Columns("Factor").DefaultValue = 1
			'	Else
			'		.ds.Tables("TB1").Columns("Factor").DefaultValue = 0
			'	End If


			'	Try
			'		.ds.Tables("TB1").Columns("Pdes").DefaultValue = 0

			'	Catch ex As Exception
			'		.ds.Tables("TB1").Columns("Pdes").DefaultValue = 0
			'	End Try
			'	.ds.Tables("TB1").Columns("Pdes").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Vrdes").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Sucursal").DefaultValue = Forma.TblSucursal.TxtClave.Text
			'	.ds.Tables("TB1").Columns("CCosto").DefaultValue = Forma.TblCCosto.TxtClave.Text
			'	.ds.Tables("TB1").Columns("SubCCosto").DefaultValue = Forma.TblSubCCosto.TxtClave.Text
			'	.ds.Tables("TB1").Columns("Bodega").DefaultValue = Forma.TblBodega.TxtClave.Text
			'	'cmdDet.ds.Tables("TB1").Columns("Vendedor").DefaultValue = forma.Vendedor.TxtClave.Text
			'	.ds.Tables("TB1").Columns("Tercero").DefaultValue = "0"
			'	.ds.Tables("TB1").Columns("Vendedor").DefaultValue = "0"
			'	.ds.Tables("TB1").Columns("Dependencia").DefaultValue = Forma.TblDependencia1.TxtClave.Text
			'	.ds.Tables("TB1").Columns("VrImpuesto1").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("VrImpuesto2").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("BienCubierto").DefaultValue = 0
			'	.ds.Tables("TB1").Columns("Fecha1").DefaultValue = Forma.DatFecha.EditValue
			'	.ds.Tables("TB1").Columns("Fecha2").DefaultValue = Forma.DatFecha.EditValue

			'	'forma.DgrDetalle.GridView1.Columns("Producto").ColumnEdit = forma.LokProducto
			'End With
			'With Forma.DgrDetalle.GridView1
			'	.Columns("Empresa").Visible = False
			'	.Columns("Transaccion").Visible = False
			'	.Columns("Documento").Visible = False
			'	'.Columns("DocRefD1").Visible = False
			'	.Columns("DocRefD").Visible = CBool(MbytManejaDocRefD1)
			'	.Columns("CantidadInv").Visible = GintMuestraCantidad
			'	.Columns("SaldoI").Visible = False
			'	.Columns("VUSaldoI").Visible = False
			'	.Columns("SaldoF").Visible = False
			'	.Columns("VUSaldoF").Visible = False

			'	.Columns("ReteFte").Visible = False
			'	.Columns("Producto").Tag = "TblProductos,TblProductosEquivalentes,TblProductosPr,TblProductosTercero,TblProductosPed"
			'	'.Columns("Producto").Tag = "TblProductos,TblProductosEquivalentes,TblProductosPed,TblProductosTercero"
			'	.Columns("Descripcion").OptionsColumn.AllowFocus = False
			'	.Columns("CampoProd").OptionsColumn.AllowFocus = False
			'	Select Case Cl_FuncionesBD.GetTransaccionCampoByte(Ptransaccion, "IntCampoProdDet", obj_variables_globales)
			'		Case 1
			'			StrSql += ",TblProductos.StrParam3 as CampoProd" & vbCrLf
			'			.Columns("CampoProd").Caption = Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto", obj_variables_globales)
			'		Case 2
			'			StrSql += ",TblProductos.IntPrecio1 as CampoProd" & vbCrLf
			'			.Columns("CampoProd").Caption = "Precio1"
			'		Case Else
			'			.Columns("CampoProd").Visible = False

			'	End Select



			'	.Columns("Detalle").Visible = CBool(GbytDescripcion1)
			'	'Validación de los parámetros generales 
			'	If SaldoXLote Then
			'		.Columns("Lote").Visible = SaldoXLote
			'		.Columns("Lote").Caption = DesLote
			'		'Validación de parámetro de la transacción
			'		.Columns("Lote").Visible = CBool(GbytLoteDet)
			'	Else
			'		.Columns("Lote").Visible = False

			'	End If

			'	.Columns("Lote").Tag = "QryLotes,TblLotesCant,TblDetalleDocumentos"

			'	'Validación de los parámetros generales 
			'	If SaldoXTalla Then
			'		.Columns("Talla").Visible = SaldoXTalla
			'		.Columns("Talla").Caption = DesTalla
			'		'Validación de parámetro de la transacción
			'		.Columns("Talla").Visible = CBool(GbytTallaDet)
			'	Else
			'		.Columns("Talla").Visible = False
			'	End If

			'	.Columns("Talla").Tag = "TblTallasDoc"

			'	'Validación de los parámetros generales 
			'	If SaldoXColor Then
			'		.Columns("Color").Visible = SaldoXColor
			'		.Columns("Color").Caption = DesColor
			'		'Validación de parámetro de la transacción
			'		.Columns("Color").Visible = CBool(GbytColorDet)
			'	Else
			'		.Columns("Color").Visible = False
			'	End If

			'	.Columns("Color").Tag = "TblColoresDoc"


			'	'Validación de los parámetros generales 
			'	'If Cl_VariablesGlobales.SaldoXUbicacion Then

			'	'Validación de parámetro de la transacción
			'	.Columns("Ubicacion").Visible = Forma.TransaccionG.IntManUbicacion
			'	'709935 - Si es edicion estandar no deberia mostrar esta informacion
			'	If IdEdicion = 2 Then
			'		.Columns("Ubicacion").Visible = False
			'	End If
			'	'Else
			'	'.Columns("Ubicacion").Visible = False
			'	'End If

			'	.Columns("Ubicacion").Tag = "TblUbicaciones"

			'	.Columns("Serie").Visible = CBool(MbytManejaSerie)
			'	.Columns("Serie").Caption = serie
			'	.Columns("Serie1").Visible = CBool(MbytManejaSerie1)
			'	.Columns("Serie1").Caption = serie1
			'	.Columns("Serie2").Visible = CBool(MbytManejaSerie2)
			'	.Columns("Serie2").Caption = Serie2
			'	.Columns("Serie3").Visible = CBool(MbytManejaSerie3)
			'	.Columns("Serie3").Caption = Serie3
			'	.Columns("ActivoFijo").Visible = CBool(MbytActivoFijo)
			'	.Columns("VrCosto").Visible = CBool(GintMuestraCosto)

			'	If Forma.TransaccionG.IntUndMedida Then
			'		.Columns("Unidad").Visible = True
			'		.Columns("Unidad").OptionsColumn.AllowFocus = False
			'	Else
			'		.Columns("Unidad").Visible = False
			'		.Columns("Unidad").OptionsColumn.AllowFocus = False
			'	End If

			'	If MBytMenudeo Then
			'		.Columns("Unidad").Visible = CBool(MBytMenudeo)
			'		.Columns("Unidad").OptionsColumn.AllowFocus = True
			'	End If

			'	If Forma.TransaccionG.IntGratis = 1 Then
			'		.Columns("Gratis").Visible = True
			'		.Columns("Gratis").OptionsColumn.AllowFocus = True
			'	Else
			'		.Columns("Gratis").Visible = False
			'		.Columns("Gratis").OptionsColumn.AllowFocus = False
			'	End If

			'	If Forma.TransaccionG.IntBaseImptoDet = 1 Then
			'		.Columns("VrBaseImpto").Visible = True
			'		.Columns("VrBaseImpto").OptionsColumn.AllowFocus = True
			'	Else
			'		.Columns("VrBaseImpto").Visible = False
			'		.Columns("VrBaseImpto").OptionsColumn.AllowFocus = False
			'	End If

			'	'.Columns("Unidad").Tag = "TblUnidades"
			'	.Columns("Unidad").Tag = "QryPresentacion"


			'	.Columns("Factor").Visible = CBool(MBytManejaFactor)
			'	.Columns("Factor").OptionsColumn.AllowFocus = True
			'	If AsignaFactor <> 0 Then
			'		.Columns("Factor").OptionsColumn.AllowFocus = False

			'	End If


			'	.Columns("PDes").Visible = CBool(GBytDescuento)
			'	.Columns("VrDes").Visible = CBool(GBytDescuento)
			'	.Columns("Sucursal").Visible = CBool(GbytSucursalDeta)
			'	.Columns("Sucursal").Tag = "TblSucursales"
			'	.Columns("CCosto").Visible = CBool(GbytCCostoDet)
			'	.Columns("CCosto").Tag = "TblCCosto"
			'	.Columns("SubCCosto").Visible = CBool(GbytSubCCostoDet)
			'	.Columns("SubCCosto").Tag = "TblSubCCosto"
			'	.Columns("Vendedor").Visible = CBool(GbytVendedorDet)
			'	.Columns("Vendedor").Tag = "TblVendedores"
			'	.Columns("Bodega").Visible = CBool(GbytBodegaDet)
			'	.Columns("Bodega").Tag = "TblBodegas"
			'	.Columns("Tercero").Visible = CBool(GbytTerceroDet)
			'	.Columns("Tercero").Tag = "TblTerceros"

			'	.Columns("Dependencia").Visible = CBool(BytDependenciaDet)
			'	.Columns("Dependencia").Tag = "TblVinculados"
			'	.Columns("VrImpuesto1").Visible = CBool(GbytImpuesto1)
			'	.Columns("VrImpuesto2").Visible = CBool(GbytImpuesto2)
			'	If Forma.TransaccionG.IntCxP = 1 And Forma.TransaccionG.IntCausacion = 1 And Forma.TransaccionG.IntManImpuesto2 = 1 Then
			'		.Columns("VrImpuesto2").OptionsColumn.AllowEdit = True
			'		.Columns("VrImpuesto2").OptionsColumn.AllowFocus = True
			'		Forma.DgrDetalle.PonerFormatoColumna("VrImpuesto2", Cl_VariablesGlobales.RepFormatoCalculadoraV)
			'	Else
			'		.Columns("VrImpuesto2").OptionsColumn.AllowEdit = False
			'		.Columns("VrImpuesto2").OptionsColumn.AllowFocus = False
			'	End If
			'	.Columns("ImptoPlastico").Visible = CBool(MbytImptoPlastico)
			'	.Columns("ImptoPlastico").OptionsColumn.AllowEdit = False
			'	.Columns("ImptoPlastico").OptionsColumn.AllowFocus = False
			'	'.Columns("VrImpuesto1").Visible = False
			'	.Columns("Fecha1").Visible = CBool(GintMuestraFecha1)
			'	.Columns("Fecha2").Visible = CBool(GintMuestraFecha2)
			'	'formato de fecha corta o larga
			'	If Forma.TransaccionG.IntFormatoFecha = 1 Then
			'		.Columns("Fecha1").ColumnEdit = Cl_VariablesGlobales.RepFormatoFechaHora
			'		.Columns("Fecha2").ColumnEdit = Cl_VariablesGlobales.RepFormatoFechaHora
			'	Else
			'		.Columns("Fecha1").ColumnEdit = Nothing
			'		.Columns("Fecha2").ColumnEdit = Nothing
			'	End If

			'	.Columns("ProductoU").Visible = False
			'	.Columns("BodegaU").Visible = False
			'	.Columns("LoteU").Visible = False
			'	.Columns("TallaU").Visible = False
			'	.Columns("ColorU").Visible = False
			'	.Columns("UbicacionU").Visible = False
			'	.Columns("SerieU").Visible = False
			'	.Columns("Serie1U").Visible = False
			'	'.Columns("Id").Visible = False
			'	Forma.DgrDetalle.SetOpcionesDocumento()
			'	.Columns("Producto").Width = 100
			'	.Columns("Descripcion").Width = 200
			'	.Columns("Detalle").Width = 200
			'	'Forma.DgrDetalle.SetOpcionesDocumento()

			'	Forma.DgrDetalle.Formatogrid(False)




			'	Forma.DgrDetalle.PonerFormatoColumna("PDes", Cl_VariablesGlobales.RepFormatoPorcentaje2)

			'	Forma.DgrDetalle.PonerFormatoColumna("Factor", Cl_VariablesGlobales.RepFormatoCalculadoraC) 'Cl_VariablesGlobales.RepFormato2Decimales







			'	'.Columns("PDes").DisplayFormat.FormatString = "P2"



			'	.Columns("PDes").OptionsColumn.AllowFocus = CBool(DBytCapturaPorDescuento)
			'	.Columns("VrDes").OptionsColumn.AllowFocus = CBool(DBytCapturaDescuento)
			'	.Columns("VrIva").OptionsColumn.AllowFocus = False
			'	.Columns("VrImpuesto1").OptionsColumn.AllowFocus = False

			'	.Columns("VrCosto").OptionsColumn.AllowFocus = CBool(GintCapturaCosto1)

			'	'forma.DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.FormatoCantidad)
			'	'.Columns("VrUnitario").ColumnEdit = Cl_VariablesGlobales.FormatoCalculadoraV

			'	Forma.DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCalculadoraC)
			'	Forma.DgrDetalle.PonerFormatoColumna("CantidadInv", Cl_VariablesGlobales.RepFormatoCalculadoraC)
			'	Forma.DgrDetalle.PonerFormatoColumna("VrUnitario", Cl_VariablesGlobales.RepFormatoCalculadoraV)
			'	Forma.DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorDet)
			'	Forma.DgrDetalle.PonerFormatoColumna("Total", Cl_VariablesGlobales.RePFormatoValorDet)
			'	Forma.DgrDetalle.PonerFormatoColumna("VrDes", Cl_VariablesGlobales.RePFormatoValorDet)
			'	Forma.DgrDetalle.PonerFormatoColumna("VrIva", Cl_VariablesGlobales.RePFormatoValorDet)
			'	Forma.DgrDetalle.PonerFormatoColumna("Factor", Cl_VariablesGlobales.RepFormatoCalculadoraC)

			'	.Columns("Valor").OptionsColumn.AllowFocus = False
			'	.Columns("Total").OptionsColumn.AllowFocus = False
			'	.Columns("VrUnitario").OptionsColumn.AllowFocus = True

			'	.Columns("Factor").Caption = StrFactorTexto

			'	If GintCapturaTotal = 1 Then
			'		.Columns("Valor").OptionsColumn.AllowFocus = True
			'		.Columns("VrUnitario").OptionsColumn.AllowFocus = False
			'	End If
			'	.Columns("BienCubierto").Visible = False
			'	Cl_FuncionesDoc.HabilitaPrecioUnitario(Forma.DgrDetalle, IntValorUnitarioTr, "", obj_variables_globales)

			'	'Cambiar por TransaccionG.IntCantidadxFactor
			'	If Forma.TransaccionG.IntCalculoFactor And Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntCantidadxFactor", obj_variables_globales) Then
			'		.Columns("Cantidad").OptionsColumn.AllowFocus = False
			'	Else
			'		.Columns("Cantidad").OptionsColumn.AllowFocus = True
			'	End If

			'	'se hace una validacion para si el documento es electro
			'	If Forma.TransaccionG.IntTipoDocumentoElectronico = 6 Then
			'		.Columns("PDes").OptionsColumn.AllowFocus = False
			'		.Columns("VrDes").OptionsColumn.AllowFocus = False
			'		.Columns("Valor").OptionsColumn.AllowFocus = False
			'		.Columns("VrUnitario").OptionsColumn.AllowFocus = False
			'		.Columns("Cantidad").OptionsColumn.AllowFocus = False
			'		.Columns("CantidadInv").OptionsColumn.AllowFocus = False
			'	End If

			'	.Columns("Serie").BestFit()

			'	If Forma.TransaccionG.IntExtensionDIAN = 2 Then
			'		.Columns("Remesa").Visible = True
			'		.Columns("Remesa").OptionsColumn.AllowFocus = True
			'	Else
			'		.Columns("Remesa").Visible = False
			'		.Columns("Remesa").OptionsColumn.AllowFocus = False
			'	End If

			'End With
			'Forma.DgrDetalle.GridView1.OptionsSelection.EnableAppearanceFocusedRow = False
			'If TotalizaCantidad Then
			'	Forma.DgrDetalle.PonerTotalGrid("Cantidad", 1)
			'End If



			''With forma.DgrDetalle.GridView1.OptionsView
			''.ColumnAutoWidth = Cl_FuncionesBD.GetEmpresaCampoBoolean("IntGridAltoAnchar")
			''End With
			'If Foco = True Then
			'	Forma.DgrDetalle.GridView1.FocusedColumn = Forma.DgrDetalle.GridView1.Columns("Producto")
			'	Forma.DgrDetalle.GridView1.MoveLast()
			'	Forma.DgrDetalle.Focus()
			'	'forma.DgrDetalle.GridView1.AddNewRow()

			'End If

			''no permite ver las columnas ocultas en el Seleccionador de Columnas
			'Forma.DgrDetalle.GridView1.OptionsCustomization.AllowColumnMoving = False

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

			Dim Param(54) As Cl_VariablesGlobales.Parametro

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
			Param(51).Campo = "ActivoFijo"
			Param(52).Campo = "Remesa"
			Param(53).Campo = "ImptoPlastico"
			Param(54).Campo = "VrImpuesto2"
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
			SqlUpdate += ", StrActivoFijo =@ActivoFijo" & vbCrLf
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
			SqlUpdate += ", IntRegistroTransporte =@Remesa" & vbCrLf
			SqlUpdate += ", IntValorImpPlastico =@ImptoPlastico" & vbCrLf
			SqlUpdate += ", IntVrImpuesto2 =@VrImpuesto2" & vbCrLf

			SqlUpdate = SqlUpdate & StrCondicion
			Cmd.SqlUpdate.CommandText = SqlUpdate

			'Comando Insert
			SqlInsert = "Insert  into TblDetalleDocumentos(IntEmpresa, IntTransaccion, intDocumento, StrProducto, StrDescripcion1, IntBodega, StrLote, StrActivoFijo, StrTalla, StrColor,  StrUbicacion"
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
			SqlInsert += ", IntRegistroTransporte"
			SqlInsert += ", IntVlrBaseImpto"
			SqlInsert += ", IntBienCubierto"
			SqlInsert += ", IntValorImpPlastico"
			SqlInsert += ", IntVrImpuesto2"
			SqlInsert += ") "
			SqlInsert += " Select @Empresa" & vbCrLf
			SqlInsert += ",@Transaccion" & vbCrLf
			SqlInsert += ",@Documento" & vbCrLf
			SqlInsert += ",@Producto" & vbCrLf
			SqlInsert += ",@Detalle" & vbCrLf
			SqlInsert += ",@Bodega" & vbCrLf
			SqlInsert += ",@Lote" & vbCrLf
			SqlInsert += ",@ActivoFijo" & vbCrLf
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
			SqlInsert += ",@Remesa" & vbCrLf
			SqlInsert += ",@VrBaseImpto" & vbCrLf
			SqlInsert += ",@BienCubierto" & vbCrLf
			SqlInsert += ",@ImptoPlastico" & vbCrLf
			SqlInsert += ",@VrImpuesto2" & vbCrLf
			Cmd.SqlInsert.CommandText = SqlInsert

			'Comando Delete
			SqlDelete = "Delete From TblDetalleDocumentos " & vbCrLf
			SqlDelete += StrCondicion & vbCrLf
			Cmd.SqlDelete.CommandText = SqlDelete

		Catch ex As Exception
			Throw ex
		End Try
	End Sub



	Public Sub LeerCuotas(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Foco As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim StrSql As String = ""
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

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
			StrSql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
			StrSql += "And IntDocumento = " & Pdocumento & vbCrLf
			StrSql += "Order by intCuota" & vbCrLf
			Forma.DgrCuotas.DataSource = CmdCuotas.SelectSqlDataSet(StrSql, "TB1", True, obj_variables_globales).Tables(0)
			CmdCuotas.ds.Tables(0).Columns("Empresa").DefaultValue = EmpresaActual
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
		Dim CalculaDescuento As Boolean = False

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

				Try
					If PstrCampoAnt = "VrUnitario" Then
						.SetRowCellValue(.FocusedRowHandle, "VrBaseImpto", 0)
					End If
				Catch ex As Exception
				End Try

				Select Case LCase(PstrCampoAnt)


					Case "cantidad"
						'Se comenta este proceso y se agrega al proceso de calculos del detalle(CreaDetalleDocumentos)
						'If Cl_VariablesGlobales.IdAplicativo < 23 Then
						'	Dim ImpPlastico As Double
						'	Dim Cantidad As Double = (.GetRowCellValue(.FocusedRowHandle, "Cantidad"))
						'	Dim Peso As Double = Cl_FuncionesBD.GetProductoCampoDouble(PProducto1, "IntPeso")

						'	If Cl_FuncionesBD.GetProductoCampoByte(PProducto1, "IntImpPlastico") And Forma.TransaccionG.IntImpPlastico Then
						'		ImpPlastico = Cantidad * Peso * 0.00005 * Cl_VariablesGlobales.ValorUVT
						'	Else
						'		ImpPlastico = 0
						'	End If
						'	.SetRowCellValue(.FocusedRowHandle, "ImptoPlastico", ImpPlastico)
						'End If	
					Case "Factor"
						Forma.DgrDetalle.ActualizoColumna = True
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

						'Se valida si se maneja SaldoxLote
						If EmpresaG.IntInventarioLote Then
							'Si maneja Fecha de Vencimiento en los lotes y la TR tiene marcado LotexVencimiento asigna el lote proximo a vencer
							If EmpresaG.IntFechaLote And Forma.TransaccionG.IntLotexVencimiento Then
								Dim Lote As String = Cl_FuncionesBD.LoteProximoVencer(PProducto1, .GetRowCellValue(.FocusedRowHandle, "Bodega"), 0)
								If IsNothing(Lote) Then
									.SetRowCellValue(.FocusedRowHandle, "Lote", 0)
								Else
									.SetRowCellValue(.FocusedRowHandle, "Lote", Lote)
								End If
							End If
						Else
							.SetRowCellValue(.FocusedRowHandle, "Lote", 0)
						End If
					Case Else


				End Select

				Try
					PstrCampo = Columna.FocusedColumn.FieldName
				Catch ex As Exception

				End Try

				Select Case LCase(PstrCampo)
					Case "vrunitario"

						If Forma.TransaccionG.IntPrecioUnitario = 8 Then
							SendKeys.Send("{ENTER}")
						End If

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


						If {1, 2, 3, 4}.Contains(GintAsumeCantidadUno) And Forma.DgrDetalle.GridView1.IsNewItemRow(.FocusedRowHandle) = True Then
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

					Case "vrdes"
						'[741317]
						' Cuando la TR maneja Precio Producto Fijo o Precio Kardex Fijo, se vuelven a calcular los valores para que calcule el Vr del Descuento
						If {3, 4}.Contains(Forma.TransaccionG.IntPrecioUnitario) Then
							Forma.DgrDetalle.ActualizoColumna = True
							CalculaDescuento = True
						End If
					Case "vrimpuesto2"

						If Cl_FuncionesBD.GetTerceroCampoByte(Forma.DocumentoG.StrTercero, "IntImpuestoSaludable") Then
							SendKeys.Send("{ENTER}")
						End If
				End Select


				MuestraDatos(PstrCampo)


				If Forma.DgrDetalle.ActualizoColumna Then
					'se hace validacion si el documento es diferente a una compra electronica
					If Forma.TransaccionG.IntTipoDocumentoElectronico <> 6 Then
						'Se agrega validacion para que no haga calculos cuando aun no se tiene cantidad en el detalle
						'caso - 704583
						Dim calcula_val As Boolean = True
						If PstrCampo.ToLower().Equals("producto") Or PstrCampo.ToLowerInvariant().Equals("lote") Or (PstrCampo.ToLower().Equals("cantidad") And MValor = "0") Or PstrCampoAnt.ToLower().Equals("cantidad") Then
							If CalculaDescuento = False Then
								calcula_val = False
							End If
						End If
						'Si el porcentaje es al mismo que se tenia inicialmente se evita hacer calculos
						If PstrCampoAnt = "PDes" Then

							Try
								Dim val_desc As Double = .GetRowCellValue(.FocusedRowHandle, PstrCampo)
								Dim p_desc_N As Double = .GetRowCellValue(.FocusedRowHandle, PstrCampoAnt)
								Dim val_VrTotal As Decimal = .GetRowCellValue(.FocusedRowHandle, "Valor")
								Dim val_desc_N As Decimal = Decimal.Round(val_VrTotal * p_desc_N, 2, MidpointRounding.AwayFromZero)
								If val_desc_N = val_desc Then
									calcula_val = False
								End If

							Catch ex As Exception

							End Try

						End If
						If calcula_val = True Then
							CalculaValores()
						End If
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

			Select Case GintAsumeCantidadUno
				Case 3
					Cantidad = Cl_FuncionesBD.GetInventarioSaldo(PProducto1, PLote, PTalla, PColor, Forma.DocumentoG.IntBodega, PUbicacion, False, False, False, True)
				Case 4
					Cantidad = Cl_FuncionesBD.GetInventarioSaldo(PProducto1, PLote, PTalla, PColor, Forma.DocumentoG.IntBodega, PUbicacion, True, True, True, True)
			End Select

			If MintValidaCantidad = 1 Then
				Dim CantidadMinima As Double = Cl_FuncionesBD.GetTransaccionCampoDouble(Forma.TblTransaccion.TxtClave.Text, "IntCantidadMinima")
				If Cl_FuncionesDoc.ValidaCantidad(Forma.TblTransaccion.TxtClave.Text, GBytMensajeMaximo, GBytMensajeMinimo, MintTipoTransaccion, MintControlExistencias, MBytManejaEnsamble, PProducto1, PUnidad1, PLote, PTalla, PColor, PBodega, Respuesta, Mensaje, Cantidad, CantidadMinima, PUbicacion) < 2 Then

					Forma.DgrDetalle.SetVrDefectoGrid("Cantidad", Cantidad, True, True, True)
					Forma.DgrDetalle.GridView1.FocusedColumn = Forma.DgrDetalle.GridView1.Columns("Cantidad")
					If {1, 3, 4}.Contains(GintAsumeCantidadUno) Then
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
				If {1, 3, 4}.Contains(GintAsumeCantidadUno) Then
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



			Select Case LCase(PstrCampo1)
				Case "vendedor"
					Forma.LblExistencia.Text = Cl_FuncionesBD.GetVendedorCampoString(MValor, "StrNombre")
				Case "dependencia"

					Forma.LblExistencia.Text = Cl_FuncionesBD.GetVinculadoCampoString(Forma.TblTercero.TxtClave.Text, MValor, "StrNombre")
				Case "tercero"
					Forma.LblExistencia.Text = Cl_FuncionesBD.GetTerceroCampoString(MValor, "StrNombre")
				Case "producto", "bodega"
					Forma.LblExistencia.Text = ""
					If BytMuestraExistencias = 1 Then
						MuestraSaldo(False, False, False)
					End If
				Case "lote", "talla", "color"
					If BytMuestraExistencias = 1 Then
						MuestraSaldo(True, True, True)
					End If

				Case Else



			End Select
			MuestraCamposParametros()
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
		Dim Saldo As Double
		Dim SaldoDisponible As Double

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
					Saldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, "0", PxLote, PxTalla, PxColor, True)
					Forma.LblExistencia.Text = "Existencia: " & Saldo



					If Forma.TransaccionG.IntControlExistencias = 3 Then
						SaldoDisponible = Saldo - Cl_FuncionesBD.GetSaldoPedidoTotalXProducto(Forma.TransaccionG.IntIdTransaccion, PProducto)
						Forma.LblExistencia.Text += "  " & "Disponible:  " & SaldoDisponible
					End If
					'se valida si es traslado para agregar la existencia en la bodega destino
					If Forma.TransaccionG.IntTipoTransaccion = 4 Then
						Saldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, Forma.TblBodegaD.TxtClave.Text, "0", PxLote, PxTalla, PxColor, True)
						Forma.LblExistencia.Text += "  " & "Existencia Aux:  " & Saldo
					End If

					Select Case Cl_VariablesGlobales.Label1Doc
						Case 1, 2, 3
							Forma.LblDato1A.Text = Cl_FuncionesBD.GetProductoParametro(PProducto, Cl_VariablesGlobales.Label1Doc)
						Case 6
							Forma.LblDato1A.Text = Cl_FuncionesBD.GetProdParam1CampoString(Cl_FuncionesBD.GetProductoCampoString(PProducto, "StrPParametro1"), "StrDescripcion")
					End Select

					Select Case Cl_VariablesGlobales.Label2Doc
						Case 1, 2, 3
							Forma.LblDato2A.Text = Cl_FuncionesBD.GetProductoParametro(PProducto, Cl_VariablesGlobales.Label2Doc)
						Case 6
							Forma.LblDato2A.Text = Cl_FuncionesBD.GetProdParam1CampoString(Cl_FuncionesBD.GetProductoCampoString(PProducto, "StrPParametro1"), "StrDescripcion")
					End Select

					Select Case Cl_VariablesGlobales.Label3Doc
						Case 1, 2, 3
							Forma.LblDato3a.Text = Cl_FuncionesBD.GetProductoParametro(PProducto, Cl_VariablesGlobales.Label3Doc)
						Case 6
							Forma.LblDato3a.Text = Cl_FuncionesBD.GetProdParam1CampoString(Cl_FuncionesBD.GetProductoCampoString(PProducto, "StrPParametro1"), "StrDescripcion")
					End Select





					'If .IsNewItemRow(.FocusedRowHandle) Then
					'    SaldoI = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PBodega)
					'    .SetRowCellValue(.FocusedRowHandle, "SaldoI", SaldoI)
					'    VUSaldoI = Cl_FuncionesBD.GetInventarioCosto(PProducto, PLote, PBodega, Forma.TblTransaccion.TxtClave.Text)
					'    .SetRowCellValue(.FocusedRowHandle, "VUSaldoI", VUSaldoI)
					'End If
				End If

			End With
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub CalculaValores(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Try

			Cl_FuncionesDoc.Recalcularvalores(Forma.DgrDetalle, StrTransaccion, Forma.TblTercero.TxtClave.Text, Forma.DocumentoG, Forma.TransaccionG, ValidaDiaSinIva, GBolIvaIncluido1, True, obj_variables_globales)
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

					'Validación de la lista de chequeo
					If Cl_FuncionesBD.GetLoteCampoDouble(lote, producto, "IntDias") > 0 Then
						Forma.DatFecha1.EditValue = Cl_FuncionesFecha.SumaFecha(Forma.DatFecha.EditValue, DateInterval.Day, Cl_FuncionesBD.GetLoteCampoDouble(lote, producto, "IntDias"))
						GbytDiasProducto = 1
					Else
						GbytDiasProducto = 0
					End If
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

	Public Function Nuevo(ByVal Foco As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim VTransaccion As String
		Dim VDocumento As Long
		Dim DocumentoNuevo As Long

		Try
			VTransaccion = Forma.TblTransaccion.TxtClave.Text
			VDocumento = Forma.TxtDocumento.Text
			Forma.LectorDoc.AddNew()
			Forma.TblTransaccion.TxtClave.Text = VTransaccion
			Forma.Observaciones.Text = Cl_FuncionesBD.GetTransaccionCampoString(VTransaccion, "StrObservaciones", obj_variables_globales)


			Forma.TxtDocumento.Text = VDocumento
			Forma.TxtDocumento.Focus()
			If VDocumento <> 0 Then
				Nuevo = Cl_FuncionesBD.ValidaConsecutivoDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, DocumentoNuevo, obj_variables_globales)
			Else
				Nuevo = True
			End If

			'705549 - control de rango 
			If MBytControlRangos = 1 And GIntActualizaConsecutivo = 0 Then
				Dim PDocumento As Long = 0
				If VDocumento <> 0 Then
					PDocumento = Forma.TxtDocumento.Text
				Else
					PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion, obj_variables_globales) + 1
				End If

				If Cl_FuncionesDoc.ValidaRangoFactura1(Forma.TblTransaccion.TxtClave.Text, PDocumento, obj_variables_globales) = False Then
					If VDocumento = 0 Then
						Nuevo = False
					End If
					Return False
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

	Public Function LeerEncabezado(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Foco As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim StrSql As String
		If Forma.TblTransaccion.TxtClave.Text = "" Then
			Exit Function
		End If
		Try

			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim NroEstacion As String = Cl_VariablesGlobales.NroEstacion
			Dim FechaActualDoc As Byte = Cl_VariablesGlobales.FechaActualDoc
			Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				NroEstacion = obj_variables_globales.NroEstacion
				FechaActualDoc = obj_variables_globales.FechaActualDoc
				Usuario = obj_variables_globales.Usuario.Usuario
				IdAplicativo = obj_variables_globales.IdAplicativo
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
			StrSql += ",StrTranCostos As TranCostos" & vbCrLf
			StrSql += ",StrDocCostos As DocCostos" & vbCrLf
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
			StrSql += ",IntDependenciaAux As DepTerceroAux" & vbCrLf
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
			StrSql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
			StrSql += "And IntDocumento = " & Pdocumento & vbCrLf
			Forma.LectorDoc = New BindingSource
			Forma.CmdDoc = New Cl_EjecutarSQL(1)
			If Not IsNothing(obj_variables_globales) Then
				Forma.CmdDoc.CerrarConexionSQL()
				Forma.CmdDoc = New Cl_EjecutarSQL(obj_variables_globales)
			End If

			With Forma
				.Empresa.DataBindings.Clear()
				.TblTransaccion.TxtClave.DataBindings.Clear()
				.TxtDocumento.DataBindings.Clear()
				.Ano.DataBindings.Clear()
				.Periodo.DataBindings.Clear()
				.TblTercero.TxtClave.DataBindings.Clear()
				.TblVendedor.TxtClave.DataBindings.Clear()
				.TblBodega.TxtClave.DataBindings.Clear()
				.TblBodegaD.TxtClave.DataBindings.Clear()
				.TblTerceroAux.TxtClave.DataBindings.Clear()
				.TblDependencia1.TxtClave.DataBindings.Clear()
				.TblDependencia2.TxtClave.DataBindings.Clear()
				.TblTipoEvento.TxtClave.DataBindings.Clear()
				.TxtCampo1.DataBindings.Clear()
				.TblReferencia.TxtClave.DataBindings.Clear()
				.TxtReferencia1.DataBindings.Clear()
				.TxtReferencia2.DataBindings.Clear()
				.TxtReferencia3.DataBindings.Clear()
				.TblConceptoDocAdicional.TxtClave.DataBindings.Clear()
				.TblSucursal.TxtClave.DataBindings.Clear()
				.TblCCosto.TxtClave.DataBindings.Clear()
				.TblSubCCosto.TxtClave.DataBindings.Clear()
				.TblTransportador.TxtClave.DataBindings.Clear()
				.TblProductoP.TxtClave.DataBindings.Clear()
				.TxtCantidadProd.DataBindings.Clear()
				.TxtBaseProd.DataBindings.Clear()
				.TxtCostoProd.DataBindings.Clear()
				.TblMoneda.TxtClave.DataBindings.Clear()
				.ChkCartera.DataBindings.Clear()
				.TblClase.TxtClave.DataBindings.Clear()
				.TblLocal.TxtClave.DataBindings.Clear()
				.TblLoteP.TxtClave.DataBindings.Clear()

				.TxtPorDescuento1.DataBindings.Clear()
				.TxtDescuentoFin.DataBindings.Clear()
				.DatFecha.DataBindings.Clear()
				.DatVence.DataBindings.Clear()

				.TxtPlazo.DataBindings.Clear()
				.TblFDePagoDian.TxtClave.DataBindings.Clear()
				.TxtCuotas.DataBindings.Clear()
				.CboIntervaloCuotas.DataBindings.Clear()
				.TxtTransRef.DataBindings.Clear()
				.CboPedido.DataBindings.Clear()
				.DocRef1.DataBindings.Clear()
				.TxtTrCostos.DataBindings.Clear()
				.TxtDocCostos.DataBindings.Clear()
				.TxtValor1.DataBindings.Clear()
				.TxtDescuento.DataBindings.Clear()
				.TxtSubTotal.DataBindings.Clear()
				.TxtIva.DataBindings.Clear()
				.TxtImpuesto1.DataBindings.Clear()
				.TxtTotal.DataBindings.Clear()
				.RgTotalesManual.DataBindings.Clear()
				.TxtRetFte.DataBindings.Clear()
				.TxtRetCree.DataBindings.Clear()
				.TxtRetIva.DataBindings.Clear()

				.TxtRetIca.DataBindings.Clear()
				.TxtNeto.DataBindings.Clear()
				.TxtPago.DataBindings.Clear()
				.xTxtCambio.DataBindings.Clear()
				.Observaciones.DataBindings.Clear()
				.DatFecha1.DataBindings.Clear()
				.DatFecha2.DataBindings.Clear()
				.DatFecha3.DataBindings.Clear()
				.DatFecha4.DataBindings.Clear()
				.TxtValorPar1.DataBindings.Clear()
				.TxtValorPar2.DataBindings.Clear()
				.TxtValorPar3.DataBindings.Clear()
				.TxtValorPar4.DataBindings.Clear()
				.TxtFletes.DataBindings.Clear()
				.TxtIntereses.DataBindings.Clear()
				.TxtTasa.DataBindings.Clear()
				.TxtPuntos.DataBindings.Clear()
				.FechaVencePuntos.DataBindings.Clear()
				.TxtCostoAgregado.DataBindings.Clear()
				.TblParametro1.TxtClave.DataBindings.Clear()
				.TxtConceptosDIAN.TxtClave.DataBindings.Clear()
				.TxtAnoCartera.DataBindings.Clear()
				.TxtPeriodoCartera.DataBindings.Clear()
				.ChkExcentoIVa.DataBindings.Clear()

				.LectorDoc.DataSource = Forma.CmdDoc.SelectSqlDataSet(StrSql, "TB1", True, obj_variables_globales).Tables("TB1")
				.CmdDoc.ds.Tables("TB1").Columns("Empresa").DefaultValue = EmpresaActual
				.CmdDoc.ds.Tables("TB1").Columns("Ano").DefaultValue = AgnoActual
				.CmdDoc.ds.Tables("TB1").Columns("Periodo").DefaultValue = PeriodoActual

				.CmdDoc.ds.Tables("TB1").Columns("Referencia").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(Forma.TblReferencia.Tabla, obj_variables_globales)
				.CmdDoc.ds.Tables("TB1").Columns("Referencia1").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("Referencia2").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("Referencia3").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("ConceptoDocAdicional").DefaultValue = StrConceptoDocAdicionalDef
				.CmdDoc.ds.Tables("TB1").Columns("FormaDePagoDian").DefaultValue = StrFormaDePagoDef
				.CmdDoc.ds.Tables("TB1").Columns("Dependencia").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("Cuotas").DefaultValue = 1
				.CmdDoc.ds.Tables("TB1").Columns("IntervaloCuotas").DefaultValue = MIntIntervaloCuotas
				.CmdDoc.ds.Tables("TB1").Columns("Caja").DefaultValue = NroEstacion
				.CmdDoc.ds.Tables("TB1").Columns("Clase").DefaultValue = StrClaseDef
				.CmdDoc.ds.Tables("TB1").Columns("Local").DefaultValue = "0"
				.CmdDoc.ds.Tables("TB1").Columns("PorDescuento").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("TerceroAux").DefaultValue = StrTerceroAuxDef
				.CmdDoc.ds.Tables("TB1").Columns("DepTerceroAux").DefaultValue = 0
				If Cl_FuncionesBD.GetDefectoTabla(Forma.TblTipoEvento.Tabla, obj_variables_globales) <> "*" Then
					.CmdDoc.ds.Tables("TB1").Columns("TipoEvento").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(Forma.TblTipoEvento.Tabla, obj_variables_globales)
				Else
					.CmdDoc.ds.Tables("TB1").Columns("TipoEvento").DefaultValue = 0
				End If

				.CmdDoc.ds.Tables("TB1").Columns("Campo1").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("TranAux").DefaultValue = StrTransaccionDef
				.CmdDoc.ds.Tables("TB1").Columns("DocRef").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("Pedido").DefaultValue = 0

				'.CmdDoc.ds.Tables("TB1").Columns("Sucursal").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(forma.Sucursal.Tabla)
				'.CmdDoc.ds.Tables("TB1").Columns("CCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(forma.CCosto.Tabla)
				'.CmdDoc.ds.Tables("TB1").Columns("Subccosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(forma.TblSubCCosto.Tabla)

				.CmdDoc.ds.Tables("TB1").Columns("Sucursal").DefaultValue = StrSucursalesDef
				.CmdDoc.ds.Tables("TB1").Columns("CCosto").DefaultValue = StrCCostoDef
				.CmdDoc.ds.Tables("TB1").Columns("Subccosto").DefaultValue = StrSubCCostoDef

				.CmdDoc.ds.Tables("TB1").Columns("Transportador").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(Forma.TblTransportador.Tabla, obj_variables_globales)
				.CmdDoc.ds.Tables("TB1").Columns("ProductoP").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(Forma.TblProductoP.Tabla, obj_variables_globales)
				.CmdDoc.ds.Tables("TB1").Columns("CantidadP").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("BaseP").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("Costo1").DefaultValue = 0
				.CmdDoc.ds.Tables("TB1").Columns("LoteP").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(Forma.TblLoteP.Tabla, obj_variables_globales)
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
				.CmdDoc.ds.Tables("TB1").Columns("VencimientoPuntos").DefaultValue = Cl_FuncionesBD.GetTransaccionCampoDate(Forma.TblTransaccion.TxtClave.Text, "DatVencePuntos", obj_variables_globales)
				If FechaActualDoc = 1 Then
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
				.CmdDoc.ds.Tables("TB1").Columns("UsuarioGra").DefaultValue = Usuario
				.CmdDoc.ds.Tables("TB1").Columns("AnoCartera").DefaultValue = AgnoActual
				.CmdDoc.ds.Tables("TB1").Columns("PeriodoCartera").DefaultValue = PeriodoActual
				.CmdDoc.ds.Tables("TB1").Columns("BienCubierto").DefaultValue = 0


				'.LectorDoc.MoveFirst()


				'Enlace de datos
				.Empresa.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Empresa", True))
				.TblTransaccion.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Transaccion", True))
				.TxtDocumento.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Documento", True))
				.Ano.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Ano", True))
				.Periodo.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Periodo", True))
				.TblTercero.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Tercero", True))
				.TblVendedor.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Vendedor", True))
				.TblBodega.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Bodega", True))
				.TblBodegaD.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "BodegaT", True, 0, "0"))
				.TblTerceroAux.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "TerceroAux"))
				.TblDependencia1.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Dependencia"))
				.TblDependencia2.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "DepTerceroAux"))
				.TblReferencia.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Referencia"))
				.TxtReferencia1.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Referencia1", True))
				.TxtReferencia2.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Referencia2", True))
				.TxtReferencia3.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Referencia3", True))
				.TblConceptoDocAdicional.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ConceptoDocAdicional", True))

				.TblTipoEvento.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "TipoEvento"))
				.TxtCampo1.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Campo1"))
				.TblSucursal.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Sucursal", True))
				.TblCCosto.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "CCosto", True))
				.TblSubCCosto.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "SubCCosto", True))
				.TblTransportador.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Transportador", True))
				.TblProductoP.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ProductoP", True))
				.TxtCantidadProd.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "CantidadP", True))
				.TxtBaseProd.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "BaseP", True))
				.TxtCostoProd.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Costo1", True))
				.TblLoteP.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "LoteP", True))
				.TblMoneda.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Moneda", True))
				.ChkCartera.DataBindings.Add(New Binding("Checked", Forma.LectorDoc, "Cartera", True))

				.TblClase.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Clase", True))
				.TblLocal.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Local", True))
				.TxtPorDescuento1.DataBindings.Add(New Binding("EditValue", Forma.LectorDoc, "PorDescuento", True))
				'.TxtPorDescuentoFin.DataBindings.Add(New Binding("EditValue", Forma.LectorDoc, "PorDescuentoFin", True))
				.TxtDescuentoFin.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ValDescuentoFin", True))
				'.DatFechaDescFin.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "FechaDescuentoFin", True))
				.DatFecha.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Fecha", True))

				.DatVence.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Vence", True))
				.TxtPlazo.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Plazo", True))
				.TblFDePagoDian.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "FormaDePagoDian", True))
				.TxtCuotas.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Cuotas", True))
				With .CboIntervaloCuotas
					.DataBindings.Add("EditValue", Forma.LectorDoc, "IntervaloCuotas")
					.Properties.DisplayMember = "Descripcion"
					'.Properties.DisplayMember = "Codigo"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("IntervaloCuotas", obj_variables_globales)
					.Inicializa1()

				End With


				Try
					'Asigna el intervalo de cuotas al control combomultiple ya que con solo asignarlo al Lector no es suficiente.
					For Each codigo As Object In .LectorDoc
						.CboIntervaloCuotas.ItemIndex = codigo("IntervaloCuotas")
					Next
				Catch ex As Exception
				End Try

				.TxtTransRef.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "TranAux", True))
				.DocRef1.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "DocRef", True))
				.TxtTrCostos.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "TranCostos", True))
				.TxtDocCostos.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "DocCostos", True))
				.CboPedido.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Pedido", True))
				.TxtValor1.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Valor", True))
				.TxtDescuento.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Descuento", True))
				.TxtSubTotal.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Subtotal", True))
				.TxtIva.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Iva", True))
				.TxtImpuesto1.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Impuesto1", True))
				.TxtTotal.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Total", True))
				.RgTotalesManual.DataBindings.Add(New Binding("EditValue", Forma.LectorDoc, "TotalesManual", True))
				.TxtRetFte.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "RetFte", True))
				.TxtRetCree.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "RetCree", True))
				.TxtRetIva.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "RetIva", True))

				.TxtRetIca.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "RetIca", True))
				.TxtNeto.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Neto", True))
				.TxtPago.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Pago", True))
				.xTxtCambio.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Cambio", True))
				.Observaciones.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Observaciones", True))
				.DatFecha1.DataBindings.Add(New Binding("EditValue", Forma.LectorDoc, "Fecha1", True))
				.DatFecha2.DataBindings.Add(New Binding("EditValue", Forma.LectorDoc, "Fecha2", True))
				.DatFecha3.DataBindings.Add(New Binding("EditValue", Forma.LectorDoc, "Fecha3", True))
				.DatFecha4.DataBindings.Add(New Binding("EditValue", Forma.LectorDoc, "Fecha4", True))
				.TxtValorPar1.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ValorPar1", True))
				.TxtValorPar2.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ValorPar2", True))
				.TxtValorPar3.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ValorPar3", True))
				.TxtValorPar4.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ValorPar4", True))
				.TxtFletes.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Fletes", True))
				.TxtIntereses.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Intereses", True))
				.TxtTasa.DataBindings.Add(New Binding("EditValue", Forma.LectorDoc, "PorIntereses", True))
				.TxtPuntos.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Puntos", True))
				.FechaVencePuntos.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "VencimientoPuntos", True))
				.TxtCostoAgregado.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "CostoAgregado", True))
				.TxtConceptosDIAN.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ConceptoNotasDian", True))
				.TblParametro1.TxtClave.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "ParametroDoc", True))
				.TxtAnoCartera.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "AnoCartera", True))
				.TxtPeriodoCartera.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "PeriodoCartera", True))
				.ChkExcentoIVa.DataBindings.Add(New Binding("Checked", Forma.LectorDoc, "BienCubierto", True))
				'If Foco Then
				If Cl_FuncionesBD.ValidaDocumento(Ptransaccion, Pdocumento, obj_variables_globales) = False Then
					LeerEncabezado = Nuevo(Foco, obj_variables_globales)
					BolExiste = False
				Else
					LeerEncabezado = True
					BolExiste = True
				End If
				'se valida si se captura el valor unitario produccion de no ser asi toma el valor total dividido la cantidad.
				If Forma.TransaccionG.IntVrUnitarioProduccion = 0 Then
					If CDbl(Forma.TxtCantidadProd.EditValue) = 0 Then
						Forma.TxtCostoProd.Text = 0
					Else
						Forma.TxtCostoProd.Text = CDbl(Forma.TxtTotal.EditValue) / CDbl(Forma.TxtCantidadProd.EditValue)
					End If
				End If


				'End If
			End With

			Dim ds As DataTable = Forma.LectorDoc.DataSource
			''activa los permisos de los botones trasladar

			'boton trasladar
			Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102111", obj_variables_globales)
			If CBool(Forma.Permisos.Consultar.Tag) = True Then
				If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntManLista", obj_variables_globales) Then
					Forma.BtnTrasladar.Visible = True
					If CBool(Forma.Permisos.Gestion.Tag) = True Then
						BolBtnTrasladarGestion = True
					End If
				End If
			End If

			'boton recibir
			Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102112", obj_variables_globales)
			If CBool(Forma.Permisos.Consultar.Tag) = True Then
				If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntManLista", obj_variables_globales) Then
					Forma.BtnRecibir.Visible = True
					Forma.BtnRecibir.Enabled = False
					If CBool(Forma.Permisos.Gestion.Tag) = True Then
						BolBtnRecibirGestion = True
					End If
				End If
			End If
			'boton terminar
			Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102113", obj_variables_globales)
			If CBool(Forma.Permisos.Consultar.Tag) = True Then
				'732381 - Se agrega si maneja en produccion este boton
				If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntManLista", obj_variables_globales) Or Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntBtnTerminar", obj_variables_globales) Then
					Forma.BtnTerminar.Visible = True
					If CBool(Forma.Permisos.Gestion.Tag) = True Then
						BolBtnTerminarGestion = True
					End If
				End If
			End If

			Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102117", obj_variables_globales)

			'se valida si activa el boton de envio a la Dian
			Dim permiso As String
			If IdAplicativo = 1 Then
				permiso = "102114"
			Else
				permiso = "402111"
			End If
			Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, permiso, obj_variables_globales)
			If CBool(Forma.Permisos.Consultar.Tag) = True Then
				If Forma.TransaccionFacturaE Then
					Forma.CmdDIAN.Visible = True
				Else
					Forma.CmdDIAN.Visible = False
				End If
			End If

			Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102116", obj_variables_globales)
			If CBool(Forma.Permisos.Consultar.Tag) = True Then
				If Forma.TransaccionG.IntGestionPedidos Then
					Forma.CmdGestion.Visible = True
				End If
			Else
				Forma.CmdGestion.Visible = False
			End If


			'se valida si activa el boton de Imprimir
			Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102115", obj_variables_globales)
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
						Select Case IdAplicativo
							Case 1
								Cl_Versiones.ActivarOpcionesxTransaccion(Forma.ControlesActivar, Forma.TblTransaccion.TxtClave.Text, CInt(ds.Rows(0)("Estado")), obj_variables_globales)
						End Select
					End If
					Select Case ds.Rows(0)("Estado").ToString()
						'estado normal
						Case "0"
							Forma.BtnTrasladar.Enabled = True
							Forma.LblAnulado.Visible = False
						'estado anulado
						Case "2"
							Forma.LblAnulado.Visible = True
							Forma.LblAnulado.Text = "Documento Anulado"
						 'estado en traslado
						Case "3"
							Forma.LblAnulado.Visible = True
							Forma.LblAnulado.Text = "Documento en Proceso"
							Forma.BtnTrasladar.Enabled = False
						 'estado recibir
						Case "4"
							Forma.LblAnulado.Visible = True
							Forma.LblAnulado.Text = "Documento Listo"
							Forma.BtnTrasladar.Enabled = True
						  'esatdo Terminado
						Case "5"
							Forma.LblAnulado.Visible = True
							Forma.LblAnulado.Text = "Documento Listo"
							Forma.BtnRecibir.Enabled = True
							Forma.BtnTrasladar.Enabled = False
						Case Else
							Forma.LblAnulado.Visible = False
					End Select
					'se valida si existe el permiso de gestion sobre los botones para activarlos
					If BolBtnTrasladarGestion Then
						Forma.BtnTrasladar.Enabled = True
					End If
					If BolBtnTerminarGestion Then
						Forma.BtnTerminar.Enabled = True
					End If
					If BolBtnRecibirGestion Then
						Forma.BtnRecibir.Enabled = True
					End If
				Else
					Forma.LblAnulado.Visible = False
				End If
			Else
				Forma.LblAnulado.Visible = False
			End If

			Forma.TblLoteP.CampoClave1 = Forma.TblProductoP.TxtClave.Text

		Catch ex As Exception
			Throw ex
		End Try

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
			For Each PControl In Forma.PanelTotal.Controls
				Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
			Next
			For Each PControl In Forma.PanelTotales1.Controls
				Cl_FuncionesForms.HabilitaControl(PControl, 1, PHabilita)
			Next
			'For Each pcontrol In forma.PanelTotales.Controls
			'Cl_FuncionesForms.HabilitarControles(pcontrol, 2, False)
			'Next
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
				Cl_FuncionesForms.HabilitaControl(Forma.CmdPago, Paccion, True)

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
	Public Sub ValidaTransaccion(ByRef documento As Boolean)
		Try
			Forma.DocumentoG = New ConexionDatosHGInet.TblDocumentos
			Forma.TransaccionG = New ConexionDatosHGInet.TblTransacciones
			StrTransaccion = Forma.TblTransaccion.TxtClave.Text

			'obtiene la información de la transacción
			Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", StrTransaccion)
			If Transaccion.Rows.Count = 0 Then
				Forma.TblTransaccion.Focus()
				Cl_FuncionesForms.MensajeCritico("Transaccion invalida")
				Exit Sub
			End If
			'convierte el DataTable al objeto
			Forma.TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			Forma.LbLTituloTransaccion.Text = Forma.TblTransaccion.CboDatos.Text
			'Validar si es una causacion o un pago 
			If Forma.TransaccionG.IntCausacion <> 1 Then
				Cl_FuncionesForms.MensajeCritico("Transaccion invalida")
				Forma.TblTransaccion.Focus()
				Exit Sub
			End If

			'se valida si la transaccion es de punto de venta
			If Forma.TransaccionG.IntPuntoVenta = 1 Then
				'se valida si el aplicativo es pos 
				If Cl_VariablesGlobales.IdAplicativo = 4 Then
					Cl_FuncionesForms.MensajeCritico("La transaccion esta configurada como punto de venta, No se permite ingresar por documentos")
					Forma.TblTransaccion.Focus()
					Exit Sub
				End If

			End If

			'Para POS Electronico debe hacer desde el punto de venta
			If Forma.TransaccionG.IntTipoDocumentoElectronico = 10 Then
				Cl_FuncionesForms.MensajeCritico("La transaccion esta configurada como POS Electronico, No se permite ingresar por documentos")
				Forma.TblTransaccion.Focus()
				documento = False
				Exit Sub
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
				StrTerceroAuxDef = Cl_FuncionesBD.GetTransaccionCampoString(Forma.TransaccionG.IntIdTransaccion, "StrTerceroAuxDef")
			Catch ex As Exception
				StrTerceroAuxDef = ""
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
			MbytDependenciaAux = Forma.TransaccionG.IntDependenciaTerceroAux
			GBolIvaIncluido1 = Forma.TransaccionG.IntIvaIncluido
			GbytImpuesto1 = Forma.TransaccionG.IntManImpuesto1
			GbytImpuesto2 = Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntManImpuesto2") 'Cambiar por Forma.TransaccionG.IntManImpuesto2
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
			MbytActivoFijo = Forma.TransaccionG.IntActivoFijo
			MbytImptoPlastico = Forma.TransaccionG.IntImpPlastico 'Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntImpPlastico")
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
			GBytManejaFechas = Forma.TransaccionG.IntFechas
			GintValidaPrecioMaximo = Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo") 'forma.TransaccionG.IntValidaPrecioMaximo			GBytManejaFechas = Forma.TransaccionG.IntFechas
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
			Forma.CmdImportar.Visible = Forma.TransaccionG.IntImportar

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
			Forma.CmdGestion.Visible = Forma.TransaccionG.IntGestionPedidos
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
			Forma.TblDependencia2.Enabled = MbytDependenciaAux
			Forma.ChkIvaIncluido.Checked = GBolIvaIncluido1
			Forma.TblTransportador.Enabled = GBytFleteXCiudad
			AsignaFactor = Forma.TransaccionG.IntAsignaFactor
			GBytValidaFactor = Forma.TransaccionG.IntValidaCantidadFactor
			Forma.CmdResumen.Visible = Forma.TransaccionG.IntResumen
			Forma.BtnListaChequeo.Visible = Forma.TransaccionG.IntManLista

			If Forma.TransaccionG.IntCostoXEtapas = 2 Then
				Forma.GbLiqCostos.Enabled = True
			Else
				Forma.GbLiqCostos.Enabled = False
			End If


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
			Forma.TblVendedor.Enabled = MbytVendedor
			If MbytVendedorUsr1 = 1 Then
				Forma.TblVendedor.Enabled = False
			End If

			Forma.LblPorDescuento.Enabled = GBytDescuento
			Forma.TxtPorDescuento1.Enabled = GBytDescuento
			Forma.LblDescuento.Enabled = GBytDescuento
			Forma.TxtDescuento.Enabled = GBytDescuento
			'Forma.LblPorDescuentoFin.Enabled = MbytDescuentoFin
			'Forma.TxtPorDescuentoFin.Enabled = MbytDescuentoFin
			Forma.LblDescuentoFin.Enabled = MbytDescuentoFin
			Forma.TxtDescuentoFin.Enabled = MbytDescuentoFin
			'Forma.LblFecDescuentoFin.Enabled = MbytDescuentoFin
			'Forma.DatFechaDescFin.Enabled = MbytDescuentoFin
			Forma.DgrDescuento.Enabled = MbytDescuentoFin
			Forma.ChkIvaIncluido.Enabled = GintActualizaIvaIncluido
			Forma.TblParametro1.titulo = Cl_VariablesGlobales.DocParametro1
			Forma.TblParametro1.Enabled = MbytParametro1

			' Se elimina la data de la lista de conceptos Dian para que cada vez que se cambie de transacción busque la lista que corresponda
			Forma.TxtConceptosDIAN.CboDatos.Properties.Items.Clear()
			'Se valida si habilita o no el campo notasDIAN 
			Forma.TxtConceptosDIAN.Enabled = IIf(Forma.TransaccionG.IntTipoDocumentoElectronico = 2 Or Forma.TransaccionG.IntTipoDocumentoElectronico = 3 Or Forma.TransaccionG.IntTipoDocumentoElectronico = 8 Or Forma.TransaccionG.IntTipoDocumentoElectronico = 9 Or Forma.TransaccionG.IntTipoDocumentoElectronico = 11, True, False)

			Call VisiblePuntoDeVenta(MBytPuntodeVenta, MBytCapturaFormaPago)

			Forma.LblCuotas1.Enabled = MbytManejaCuotas
			Forma.TxtCuotas.Enabled = MbytManejaCuotas
			Forma.LblIntervaloCuotas.Enabled = MbytManejaCuotas
			Forma.CboIntervaloCuotas.Enabled = MbytManejaCuotas
			'forma.ChkRecalCuotas.Enabled = MbytManejaCuotas1

			If MintTipoTransaccion = 4 Then
				Forma.TblBodega.titulo = "De Bodega"
				Forma.TblBodegaD.titulo = "A Bodega"
			End If
			If GintBodegaAux = 1 Then
				Forma.TblBodegaD.titulo = "Bodega Aux"

			End If
			If MbytPermiteAjuste = 1 Then
				Forma.CmdAjustar.Visible = True

			Else
				Forma.CmdAjustar.Visible = False
			End If
			If MbytPermitePago = 1 And Cl_VariablesGlobales.IdAplicativo = 1 Then
				Forma.CmdPago.Visible = True
			Else
				Forma.CmdPago.Visible = False
			End If
			Forma.TblTerceroAux.Enabled = MBytTerceroRfcia
			If Forma.TblTerceroAux.Enabled Then
				Forma.TblTerceroAux.titulo = Forma.TransaccionG.StrNombreTerceroRef
			End If

			'  forma.ChkInteres.Enabled = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intPermiteInteres")
			Forma.TblProductoP.Enabled = MBytProductoP
			Forma.CmdProductoP.Enabled = MBytProductoP
			Forma.CmdProductoP.Visible = MBytProductoP
			Forma.LblBaseProd.Enabled = MBytProductoP
			Forma.TxtBaseProd.Enabled = MBytProductoP
			If MBytProductoP Then
				Forma.LblCostoProd.Enabled = Forma.TransaccionG.IntVrUnitarioProduccion
				Forma.TxtCostoProd.Enabled = Forma.TransaccionG.IntVrUnitarioProduccion
			Else
				Forma.LblCostoProd.Enabled = False
				Forma.TxtCostoProd.Enabled = False
			End If

			Forma.LblCantidadProd.Enabled = MBytProductoP
			Forma.TxtCantidadProd.Enabled = MBytProductoP

			If Forma.TransaccionG.IntVrUnitarioProduccion Then
				Forma.LblCostoProd.Text = "Vr. Unitario"
			End If
			Forma.RgTotalesManual.Enabled = GintTotalesManual
			Forma.RgTotalesManual.EditValue = 0
			If MBytProductoP Then
				Forma.TblLoteP.Enabled = Cl_VariablesGlobales.SaldoXLote
			Else
				Forma.TblLoteP.Enabled = MBytProductoP
			End If

			Forma.TblLoteP.titulo = Cl_VariablesGlobales.DesLote

			If GbytManReferencia = 1 Then
				Forma.TblReferencia.Enabled = True
			Else
				Forma.TblReferencia.Enabled = False
			End If


			If GbytManReferencia1 = 1 Then
				Forma.LblReferencia1.Enabled = True
				Forma.TxtReferencia1.Enabled = True
				Try
					Forma.LblReferencia1.Text = Forma.TransaccionG.StrTextoReferencia1
				Catch ex As Exception
					Forma.LblReferencia1.Text = ""
				End Try

				Forma.TxtReferencia1.TipoDato = HgiText.TipoDatos.Valor
				If Forma.TransaccionG.IntAlfaRef1 = 1 Then
					Forma.TxtReferencia1.TipoDato = HgiText.TipoDatos.Texto
				End If
			Else
				Forma.LblReferencia1.Enabled = False
				Forma.TxtReferencia1.Enabled = False
			End If


			If GbytManReferencia2 = 1 Then
				Forma.LblReferencia2.Enabled = True
				Forma.TxtReferencia2.Enabled = True
				Try
					Forma.LblReferencia2.Text = Forma.TransaccionG.StrTextoReferencia2
				Catch ex As Exception
					Forma.LblReferencia2.Text = ""
				End Try

				Forma.TxtReferencia2.TipoDato = HgiText.TipoDatos.Valor
				If Forma.TransaccionG.IntAlfaRef2 = 1 Then
					Forma.TxtReferencia2.TipoDato = HgiText.TipoDatos.Texto
				End If
			Else
				Forma.LblReferencia2.Enabled = False
				Forma.TxtReferencia2.Enabled = False
			End If

			If GbytManReferencia3 = 1 Then
				Forma.LblReferencia3.Enabled = True
				Forma.TxtReferencia3.Enabled = True
				Try
					Forma.LblReferencia3.Text = Forma.TransaccionG.StrTextoReferencia3
				Catch ex As Exception
					Forma.LblReferencia3.Text = ""
				End Try

				Forma.TxtReferencia3.TipoDato = HgiText.TipoDatos.Valor
				If Forma.TransaccionG.IntAlfaRef3 = 1 Then
					Forma.TxtReferencia3.TipoDato = HgiText.TipoDatos.Texto
				End If
			Else
				Forma.LblReferencia3.Enabled = False
				Forma.TxtReferencia3.Enabled = False
			End If
			Forma.TblConceptoDocAdicional.Enabled = Forma.TransaccionG.IntConceptoDocAdicional
			Forma.TblFDePagoDian.Enabled = Forma.TransaccionG.IntForPagoDIAN

			Forma.TblClase.Enabled = Forma.TransaccionG.IntManClase
			Forma.TblLocal.Enabled = Forma.TransaccionG.IntLocalEnc
			Forma.TblLocal.Visible = Forma.TransaccionG.IntLocalEnc
			Forma.TblSucursal.Enabled = Forma.TransaccionG.IntManSucursal
			Forma.TblCCosto.Enabled = Forma.TransaccionG.IntManCCosto
			Forma.TblSubCCosto.Enabled = Forma.TransaccionG.IntManSubCCosto
			Forma.LblImpuesto1.Enabled = GintImpuesto1
			Forma.TxtImpuesto1.Enabled = GintImpuesto1
			Forma.ChkCartera.Checked = GintDefaultCartera
			Forma.ChkCartera.Enabled = GintCapturaCartera1
			GIntMuestraDocumento = Cl_FuncionesBD.GetEmpresaCampoByte("IntMuestraDocumento")
			'forma.DatVence.Enabled = forma.ChkCartera.Checked

			'forma.DatVence.Enabled = True
			'forma.TxtPlazo.Enabled = True
			Dim Bolverdad As Boolean
			Bolverdad = False
			'se controla se el nombre de las fechas en el objeto de transaccion esta en blanco
			Try
				Forma.LblFecha1.Text = Forma.TransaccionG.StrFecha1
			Catch ex As Exception
				Forma.LblFecha1.Text = ""
			End Try
			Try
				Forma.LblFecha2.Text = Forma.TransaccionG.StrFecha2
			Catch ex As Exception
				Forma.LblFecha2.Text = ""
			End Try
			Try
				Forma.LblFecha3.Text = Forma.TransaccionG.StrFecha3
			Catch ex As Exception
				Forma.LblFecha3.Text = ""
			End Try
			Try
				Forma.LblFecha4.Text = Forma.TransaccionG.StrFecha4
			Catch ex As Exception
				Forma.LblFecha4.Text = ""
			End Try


			If GBytManejaFechas = 1 Then

				Bolverdad = True
			End If
			Forma.DatFecha1.Enabled = Bolverdad
			Forma.DatFecha2.Enabled = Bolverdad
			Forma.DatFecha3.Enabled = Bolverdad
			Forma.DatFecha4.Enabled = Bolverdad
			Forma.LblFecha1.Enabled = Bolverdad
			Forma.LblFecha2.Enabled = Bolverdad
			Forma.LblFecha3.Enabled = Bolverdad
			Forma.LblFecha4.Enabled = Bolverdad
			Forma.CmdCalcular.Enabled = Bolverdad
			'Forma.TblMoneda.TxtClave.Text = Cl_FuncionesBD.GetTransaccionCampoString(StrTransaccion, "StrMonedaDocAux")
			Forma.TblMoneda.TxtClave.Text = GStrMoneda
			Forma.TblMoneda.Enabled = GBytManMoneda
			Forma.TblTipoEvento.Enabled = GBytTipoEvento
			Forma.LblCampo1.Enabled = GBytTipoEvento
			Forma.TxtCampo1.Enabled = GBytTipoEvento

			'forma.LblCampo1A.Enabled = False
			'forma.TxtCampo1A.Enabled = False

			'asigna el nombre al campo autoretencion
			Forma.HgiLabel1.Text = GSAutoRetencion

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

			Forma.TxtFletes.Enabled = True
			Forma.TxtFletes.Visible = GBytFletes
			Forma.LblFletes.Visible = GBytFletes

			Forma.LblPeriodoCartera.Enabled = GintCapturaCarteraOtroPer
			Forma.TxtPeriodoCartera.Enabled = GintCapturaCarteraOtroPer
			Forma.LblAnoCartera.Enabled = GintCapturaCarteraOtroPer
			Forma.TxtAnoCartera.Enabled = GintCapturaCarteraOtroPer


			Forma.TxtIntereses.Enabled = True
			Forma.TxtIntereses.Visible = False
			Select Case GbytManejaInteres
				Case 1, 2
					Forma.TxtIntereses.Visible = True
			End Select
			Forma.LblIntereses.Visible = Forma.TxtIntereses.Visible
			Forma.TxtTasa.Visible = False
			Forma.TxtTasa.Enabled = True
			Select Case GBytOrigenTasa
				Case 2
					Forma.TxtTasa.Visible = True
			End Select
			Forma.lblTasa.Visible = Forma.TxtTasa.Visible




			Forma.TxtPuntos.Visible = GintPuntos1
			Forma.LblPuntos.Visible = Forma.TxtPuntos.Visible
			If GintPuntos1 = 3 Then
				Forma.TxtPuntos.Enabled = True
			End If


			Forma.TxtCostoAgregado.Visible = GBytCostoAgregado
			Forma.LblCostoAgregado.Visible = GBytCostoAgregado
			Forma.TxtCostoAgregado.Enabled = True

			'pestaña casos
			Forma.Group1Casos.Enabled = Forma.TransaccionG.IntCasos
			Forma.Group2Casos.Enabled = Forma.TransaccionG.IntCasos

			'Establecer formato de impresion
			If documento Then
				RedimensionarFormatosTransaccion()

				IntFormato = Forma.TransaccionG.IntFormatoFactura
				Contador = 0
				EstablecerFormato(0, IntFormato)

				EstablecerFormatosTransaccion(1)
			End If

			Cl_VariablesGlobales.CondicionTipoTercero = Forma.TransaccionG.StrTipoTerceroRef


			If Cl_VariablesGlobales.CasoAuto Then
				Forma.CmdCasos.Visible = False
			Else
				If Forma.TransaccionG.IntCasos = 1 Then
					Forma.CmdCasos.Visible = True
				Else
					Forma.CmdCasos.Visible = False
				End If

			End If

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
			'forma.LblPago.Visible = BolVisible
			'forma.TxtPago.Visible = BolVisible
			'forma.LblCambio.Visible = BolVisible
			'forma.TxtCambio1.Visible = BolVisible
			'forma.FormadePago.Visible = BolVisible
			'forma.LblDocumentoPago.Visible = BolVisible
			'forma.TxtDocumentoPago.Visible = BolVisible
			'If BytFormaPago = 1 Then
			'    forma.FormadePago.Visible = False
			'    forma.LblDocumentoPago.Visible = False
			'    forma.TxtDocumentoPago.Visible = False
			'    forma.TxtPago.Enabled = False
			'Else
			'    forma.TxtPago.Enabled = True
			'End If
			'If forma.FormadePago.Visible = False Then
			'forma.FormadePago.TxtClave.Text = 5
			'End If
			'forma.LblIntereses.Visible = Not (BolVisible)
			'forma.TxtIntereses.Visible = Not (BolVisible)
			'forma.LblFletes.Visible = Not (BolVisible)
			'forma.TxtFletes.Visible = Not (BolVisible)
			'forma.LblFecha.Enabled = BolVisible
			'forma.DatFecha.Enabled = BolVisible

			Forma.DatVence.Enabled = BolVisible
			Forma.LblVence.Enabled = BolVisible
			Forma.LblPlazo.Enabled = BolVisible
			Forma.TxtPlazo.Enabled = BolVisible
			Forma.CmdImprimirLote.Visible = GBytImpresionLote

			'forma.LblImpoconsumo.Visible = False
			'forma.TxtImpoconsumo.Visible = False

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
		Dim StrSql As String
		'Verificar que el formato este cargado si no esperar a que se carge
		Dim FormatoTmp As Integer
		Dim i As Integer = 0
		Dim NroCopias As Integer = 0
		Dim respuesta As Boolean = True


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

			If Cl_FuncionesDoc.ValidaPago(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, MBytPuntodeVenta, Forma.ChkCartera.Checked, Forma.TxtNeto.EditValue) = False Then
				Exit Sub
			End If

			'se valida si al imprimir se debe grabar el documento, cuando viene de F3 se envia en falso ya que con F3 grabo el documento
			If Grabar Then
				'Valida que el boton grabar esta activo.
				If Forma.CmdGrabar.Enabled Then
					If Cl_VariablesGlobales.GrabarAlImprimir And PImpresion = 1 Then
						Try
							LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
							'ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, "0", DocumentoG, TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, Forma))
							respuesta = ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, "0", Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE), True)
							If respuesta = False Then
								Exit Sub
							End If
						Catch ex As Exception
							Cl_FuncionesForms.MensajeCritico(ex.Message)
						End Try

					End If
				End If
			End If

			If GIntActualizaConsecutivo = 1 And PImpresion = 1 Then
				If Cl_FuncionesBD.ValidaModificarDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text) = True Then
					ActualizaconsecutivoDocumento(True)
				End If
			End If

#Region "Puntos Colombia"

			'Puntos Colombia
			'Inicialmente se valida si la factura tiene impresión
			If Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones") < 1 Then
				'Aqui se valida si la transaccioón Maneja Puntos Colombia y el tercero esta registrado en Puntos Colombia
				If TransaccionManejaPuntosColombia = ManejaPuntos.Suma.GetHashCode() And TerceroTienePuntosColombia Then
					'Aqui se debe validar si la transacción posee pago con puntos colombia para enviar el código de redención
					If Ctrl_Documentos.OperacionesPC.Redimir Then

						If RedimirPC(Forma.TxtDocumento.Text, Forma.TblTransaccion.TxtClave.Text) = False Then
							Exit Sub
						End If
					End If
					If Ctrl_Documentos.OperacionesPC.Acumular Then
						'Aqui se acumula en puntos colombia
						If AcumularPC(Forma.TxtDocumento.Text, Forma.TblTransaccion.TxtClave.Text, Forma.DocumentoG.IntTotal) = False Then
							'Aqui se debe validar si cancelamos la operacion o continuamos, Nota: Ya se hizo el proceso de redención de manera exitosa(Si pago con puntos)
							Exit Sub
						End If
					End If

					Try
						'Buscar total de la compra, pero no validar si es total de la compra en puntos, o total de la factura. 
						'alli mismo esta el total de la acumulación
						'Luego los tres campos son del balance, por lo que se debe enviar la consulta al balance
						Dim partnerCode As String
						Dim DtPC As DataTable = New DataTable()
						'Obtener Configuracion de Puntos Colombia
						DtPC = Cl_FuncionesBD.ObtenerConfigPC(Forma.TblTransaccion.TxtClave.Text)
						'para las pruebas se asigna codigo pero la verdad seria esta: DtPC.Rows(0)("StrNit").ToString()
						partnerCode = DtPC.Rows(0)("partnerCode").ToString() '"800089663"
						Dim Balance As New AccountBalanceOut()
						Dim BalanceErrorOut As New PCError
						Dim controlador As New Ctrl_PuntosColombia
						If controlador.ObtenerBalance(Ctrl_Documentos.TerceroPuntosColombia, Ctrl_Documentos.TipoDocumentoPuntosColombia, partnerCode, DtPC.Rows(0)("UrlPuntosColombia").ToString(), DtPC.Rows(0)("ClientID").ToString(), DtPC.Rows(0)("ClientSecret").ToString(), DtPC.Rows(0)("RutaCertificado").ToString(), DtPC.Rows(0)("ClaveCertificado").ToString(), Ctrl_Documentos.TokenPuntosColombia, Balance, BalanceErrorOut) Then
							Dim ValorCompra As Double = Forma.DocumentoG.IntTotal
							Dim PuntosAcumulados As Long = 0
							'Buscamos el registro en la tabla de transacciones de puntos colombia
							Dim DtTransaccionPC As DataTable = New DataTable()
							'El parametro TipoTransaccion es para que pueda buscar tanto las transacciones de redención, como las de acumulación y asi cancelar ambas, en caso de que las tenga.
							'cuando esta en cero, busca todas.
							DtTransaccionPC = Cl_FuncionesBD.ObtenerTransaccionPC(Forma.TblTransaccion.TxtClave.Text, CInt(Forma.TxtDocumento.Text), TipoTransaccion.Acumulacion.GetHashCode(), 1)

							If DtTransaccionPC.Rows.Count > 0 Then
								PuntosAcumulados = DtTransaccionPC.Rows(0)("IntPointsEarned").ToString()
							End If

							'StrResumenPC = String.Format("Valor de la compra: {0} {1}Puntos Acumulados: {2}{3}Saldo Total: {4}{5}Puntos Prox Venc: {6} {7}Fecha Venc: {8}", ValorCompra.ToString("C"), vbCrLf, PuntosAcumulados, vbCrLf, Balance.mainBalance.pointsAmount, vbCrLf, Balance.mainBalance.expiringPoints, vbCrLf, Balance.mainBalance.expirationDate)

							'actualiza el Campo StrResumenPC con el resumen actual y saldo en puntos                            
							StrSql = "UPDATE TblDocumentos Set IntPuntos = " & PuntosAcumulados & vbCrLf
							StrSql += ",DatVencimientoPuntos = '" & Balance.mainBalance.expirationDate & "'" & vbCrLf
							StrSql += ",IntSaldoPuntos = " & Balance.mainBalance.pointsAmount & vbCrLf
							StrSql += ",IntPuntosPVenc = " & Balance.mainBalance.expiringPoints & vbCrLf
							StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
							StrSql += "AND IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
							StrSql += "And IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
							Cl_Funciones.EjecutaInstruccion(StrSql, 1)
						End If
					Catch ex As Exception
						Cl_FuncionesForms.MensajeError(ex.Message)
					End Try
				Else
					If TransaccionManejaPuntosColombia = ManejaPuntos.Suma.GetHashCode() And TerceroTienePuntosColombia = False Then
						Try
							StrSql = "UPDATE TblDocumentos Set IntPuntos =  0" & vbCrLf
							StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
							StrSql += "AND IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
							StrSql += "And IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
							Cl_Funciones.EjecutaInstruccion(StrSql, 1)
						Catch ex As Exception

						End Try
					End If
				End If
			Else
				If TransaccionManejaPuntosColombia = ManejaPuntos.Suma.GetHashCode() And TerceroTienePuntosColombia = False Then
					Try
						StrSql = "UPDATE TblDocumentos Set IntPuntos =  0" & vbCrLf
						StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
						StrSql += "AND IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
						StrSql += "And IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
						Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					Catch ex As Exception

					End Try
				End If
			End If
#End Region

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

			Dim Anexos As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentosAnexos", Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text)

			If Forma.TransaccionG.IntAlertaAnexos = 1 Then
				If Anexos.Rows.Count > 0 Then
					If MsgBox("Este documento contiene Anexos." & vbLf & "Esta seguro de imprimir el documento?", vbQuestion + vbYesNo) = vbNo Then
						Exit Sub
					End If
				End If
			End If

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
						Try
							Dim request As HttpWebRequest = TryCast(WebRequest.Create(Archivo), HttpWebRequest)
							request.Method = "HEAD"
							Dim response As HttpWebResponse = TryCast(request.GetResponse(), HttpWebResponse)
							response.Close()
							If response.StatusCode <> HttpStatusCode.OK Then
								Dim FacturaE As DataTable = Cl_FuncionesBD.GetTabla("TblFacturaE", Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento)
								Ctrl_FacturaE.TransaccionG = Forma.TransaccionG
								Ctrl_FacturaE.ActualizaEstado(FacturaE, Forma.DocumentoG.IntTransaccion, True)
								Archivo = Cl_FuncionesBD.GetFacturaECampoString(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, "StrRutaPdf")
							End If
						Catch
							Try
								Dim FacturaE As DataTable = Cl_FuncionesBD.GetTabla("TblFacturaE", Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento)
								Ctrl_FacturaE.TransaccionG = Forma.TransaccionG
								Ctrl_FacturaE.ActualizaEstado(FacturaE, Forma.DocumentoG.IntTransaccion, True)
								Archivo = Cl_FuncionesBD.GetFacturaECampoString(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, "StrRutaPdf")
							Catch ex As Exception

							End Try

						End Try
						If Archivo.Contains("hgidocs.blob") Then
							System.Diagnostics.Process.Start(Archivo)
						Else
							Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
						End If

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


			'Aqui coloco en cero el numero de intentos de envio de codigo de redención
			NintentosPuntosColombia = 0


		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub ActualizaconsecutivoDocumento(ByVal Impresion)
		Dim PDocumento As Long
		Dim DocAct As Long
		Dim docTmp As String = "-1"
		Dim StrSql As String
		Dim BolInsertaDoc As Boolean = True
		Dim MensajeResp As String = String.Empty

		Cl_Funciones.IniciarBarrarProgreso("[] Procesando Documento", True, False)
		If Cl_FuncionesBD.GetPendienteDocumento(Forma.TxtDocumento.EditValue) Then
			'Almacena el documento temporal
			docTmp = Forma.TxtDocumento.Text
			'[727605]
			'Tiempo de espera aleatoria(1-5)seg para que no obtengan el mismo documento
			'Randomize()
			'Dim value As Integer = CInt(Int((5 * Rnd()) + 1)) * 1000
			'Thread.Sleep(value)
			Cl_Funciones.IniciarBarrarProgreso("[I] Procesando Documento", True, False)
			PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1
			If MBytControlRangos = 1 Then
				Cl_Funciones.IniciarBarrarProgreso("[II] Procesando Documento", True, False)

				If Cl_FuncionesDoc.ValidaRangoFactura1(Forma.TblTransaccion.TxtClave.Text, PDocumento) = False Then
					Exit Sub
				End If
			End If
			Cl_Funciones.IniciarBarrarProgreso("[III] Procesando Documento", True, False)

			If Cl_FuncionesBD.ValidaDocumento(Forma.TblTransaccion.TxtClave.Text, PDocumento) Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeCritico("Documento ya Asignado, Revisar Consecutivo")
				Forma.TxtDocumento.Focus()
				Exit Sub
			Else
				'actualiza el documento temporal con el nuevo consecutivo
				DocAct = Forma.TxtDocumento.EditValue

				Cl_Funciones.IniciarBarrarProgreso("[IV] Procesando Documento ", True, False)
				Do While BolInsertaDoc
					Dim resp As Integer = Cl_FuncionesDoc.InsertarEncabezadoDocumento(Forma.TblTransaccion.TxtClave.Text, DocAct, PDocumento, MensajeResp)

					If resp = 1 Then
						PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(StrTransaccion) + 1
					Else
						If resp = 2 AndAlso Cl_VariablesGlobales.IdAplicativo < 23 Then
							Cl_Funciones.PararBarraProgreso()
							Cl_FuncionesForms.MensajeError(MensajeResp)
						End If
						BolInsertaDoc = False
					End If
				Loop

				StrSql = "UPDATE TblDetalleDocumentos Set IntDocumento = " & PDocumento & vbCrLf
				StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "AND IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += "And IntDocumento = " & DocAct & vbCrLf

				'se valida que el documento nuevo si se haya creado correctamente
				If Cl_FuncionesBD.ValidaDocumento(Forma.TblTransaccion.TxtClave.Text, PDocumento) = False Then
					Exit Sub
				Else
					Cl_Funciones.IniciarBarrarProgreso("[V] Procesando Documento", True, False)
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)
				End If

				Forma.DocumentoG.IntDocumento = PDocumento

				'Se actualizan las formas de pago cambiando el temporal por el nuevo documento
				StrSql = "UPDATE TblDocumentosPago Set IntDocumento = " & PDocumento & vbCrLf
				StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "AND IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += "And IntDocumento = " & DocAct & vbCrLf

				Cl_Funciones.EjecutaInstruccion(StrSql, 1)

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

				If Forma.TransaccionG.IntDescuentoFin Then
					StrSql = "UPDATE TblDescuentoFin Set IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
					StrSql += "And IntDocumento = " & DocAct & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)
				End If

				'valida  si tienen interfaz en linea
				If Cl_VariablesGlobales.InterfazEnlinea And Impresion = True Then
					InterfazContable = Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.TblTransaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)
				End If

				If Impresion = True Then
					'genera elporceso de inventario  con el nuevo documento.
					Cl_FuncionesGenerales.ProcesarInventario(Forma.TblTransaccion.TxtClave.Text, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.DatFecha)
				End If

				'valida si genera documento auxiliar para cambiar el documnto
				If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "intGenDocumento") = 1 Then
					Cl_Funciones.IniciarBarrarProgreso("[VI] Procesando Documento", True, False)
					Dim TransaccionW As String
					TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "IntTransaccionGenDocumento")
					StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & TransaccionW & "'" & vbCrLf
					StrSql += "And IntDocumento = " & Forma.TxtDocumento.EditValue & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					If Impresion = True Then
						'genera el porceso de inventario  con el nuevo documento.
						Cl_FuncionesGenerales.ProcesarInventario(TransaccionW, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.DatFecha)
					End If

				End If
				Forma.TxtDocumento.Text = PDocumento
				'valida si maneja ensamble
				If MBytManejaEnsamble = 1 Then
					Cl_Funciones.IniciarBarrarProgreso("[VII] Procesando Documento", True, False)
					Forma.FuncionesBd.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "IntTrEnsamble"), DocAct, False)
					If Impresion = True Then
						LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, True)
						LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
						ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma))
					End If
				End If
				'Valida si es punto de venta para cambiar el documento de pago en el caso que lo tenga asociado
				If MBytPuntodeVenta = 1 Then
					Cl_Funciones.IniciarBarrarProgreso("[VIII] Procesando Documento", True, False)
					Dim TransaccionPago As String
					TransaccionPago = Forma.TransaccionG.IntTipoReciboPago
					Cl_FuncionesBD.ActualizaDocumentoPagoPos(TransaccionPago, PDocumento, DocAct)
				End If
				'Valida si la Empresa Genera Facturacion Electronica para que actualice la informacion con el consecutivo nuevo
				If Forma.TransaccionFacturaE = True And Impresion = True Then
					ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE))
				End If

			End If

			Cl_Funciones.IniciarBarrarProgreso("[IX] Procesando Documento", True, False)
			If Forma.TransaccionG.IntGenDocumentoCar = 1 Then
				'Elimina el documento que fue creado con el consecutivo temporal
				Forma.FuncionesBd.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "IntTransaccionGenDocumento"), DocAct, False)
				Forma.FuncionesBd.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "IntTransaccionGenDocumento"), PDocumento, False)
				Cl_FuncionesGenerales.CreaCredito(Forma.TblTransaccion.TxtClave.Text, PDocumento, Forma.TxtAnoCartera.Text, Forma.TxtPeriodoCartera.Text)
			End If
			'Se elimina el documento temporal
			Forma.FuncionesBd.EliminaDocumento(Forma.TblTransaccion.TxtClave.Text, DocAct, False)
			'se valida si la transacion maneja caso para que actualice el evento
			If Forma.TransaccionG.IntCasos = 1 And Impresion = True Then
				'Cl_Funciones.IniciarBarrarProgreso("[X] Procesando Documento", True, False)
				Cl_FuncionesBD.ActualziaConcecutivoDocumentoCaso(Forma.TblTransaccion.TxtClave.Text, PDocumento, DocAct)
			End If

			'747935 - Se agrega validacion para que genere la cartera si tiene esta parametrizacion
			If Forma.DocumentoG.IntCartera = 1 And Forma.TransaccionG.IntRevCartera = 0 And Impresion = True Then
				Forma.DocumentoG.IntDocumento = PDocumento
				If Forma.TransaccionG.IntManCuotas = 0 Then
					Forma.TransaccionG.IntManCuotas = 1
				End If

				Cl_FuncionesBD.GeneraCuotasDocumento(Forma.DocumentoG, Forma.TransaccionG)

			End If

		Else
			'Se Agrega este proceso por si es consecutivo al imprimir y tiene envio a la DIAN automatico y en el primer proceso ya se creo el documento
			If Impresion = True Then

				PDocumento = Forma.TxtDocumento.EditValue
				If Cl_VariablesGlobales.InterfazEnlinea Then
					InterfazContable = Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.TblTransaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)
				End If

				'genera elporceso de inventario  con el nuevo documento.
				Cl_FuncionesGenerales.ProcesarInventario(Forma.TblTransaccion.TxtClave.Text, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.DatFecha)

				'valida si genera documento auxiliar para cambiar el documnto
				If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "intGenDocumento") = 1 Then
					Dim TransaccionW As String
					TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "IntTransaccionGenDocumento")

					'genera el porceso de inventario  con el nuevo documento.
					Cl_FuncionesGenerales.ProcesarInventario(TransaccionW, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.DatFecha)

				End If

				'valida si maneja ensamble
				If MBytManejaEnsamble = 1 Then
					LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, True)
					ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma))
				End If

				'se valida si la transacion maneja caso para que actualice el evento
				If Forma.TransaccionG.IntCasos = 1 Then
					Cl_FuncionesBD.ActualziaConcecutivoDocumentoCaso(Forma.TblTransaccion.TxtClave.Text, PDocumento, DocAct)
				End If

				'747935 - Se agrega validacion para que genere la cartera si tiene esta parametrizacion
				If Forma.DocumentoG.IntCartera = 1 And Forma.TransaccionG.IntRevCartera = 0 Then
					Forma.DocumentoG.IntDocumento = PDocumento
					If Forma.TransaccionG.IntManCuotas = 0 Then
						Forma.TransaccionG.IntManCuotas = 1
					End If

					Cl_FuncionesBD.GeneraCuotasDocumento(Forma.DocumentoG, Forma.TransaccionG)

				End If

			End If
		End If


		'If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntPuntoVenta") = 1 And Cl_VariablesGlobales.MostrarBanco Then
		'	Cl_FuncionesBD.CrearDocPagos(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, Forma.TblTercero.TxtClave.Text, Cl_VariablesGlobales.NroEstacion, Forma.TblDependencia1.TxtClave.Text, Forma.TblMoneda.TxtClave.Text, Forma.DatFecha.Text, Forma.DatFecha.Text, Cl_FuncionesBD.GetPagoTotalBanco(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text), Forma.Observaciones.Text, Forma.TblTercero.TxtClave.Text, Cl_VariablesGlobales.Usuario.Usuario)
		'End If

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
				'Try
				'    'Si falla la acumulación, entonces elimino la forma de pago de puntos 
				'    Cl_FuncionesBD.EliminarPagoPuntos(CodigoFPPuntosColombiaEmpresa, Transaccion, Documento)
				'Catch ex As Exception
				'    Cl_FuncionesForms.MensajeError("Error intentando eliminar forma de pago Puntos, por error en Puntos Colombia: " & ex.Message)
				'End Try
				'y envio la cancelación de redención de puntos en caso de que tenga pago con puntos.
				CancelarPC(Documento, Transaccion, Documento, Transaccion, TotalFactura, TipoTransaccion.Redencion.GetHashCode(), 1)
			End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeAdvierte(String.Format("Error en el proceso de acumulacion de Puntos Colombia: {0}", ex.Message))
		End Try
	End Function
	''' <summary>
	''' Envia la Solicitud de Redención de PC.
	''' </summary>
	''' <param name="Documento">Numero del Documento o de transacción</param>
	''' <param name="Transaccion">Numero de traansacción con la que se desea redimir(25 Factura pos, 10 Factura de venta, etc)</param>
	''' <returns></returns>
	Public Function RedimirPC(Documento As String, Transaccion As String) As Boolean
		Dim DetallePago As New Cl_EjecutarSQL
		Dim dtpagos As DataTable = DetallePago.SelectSqlDataSet(Cl_FuncionesBD.GetSqlDetallePagoPC(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True), "TB1").Tables("TB1")
		Dim ListaMetodosPago As New List(Of paymentMethod)
		Dim rowFP As DataRow
		Dim TotalPuntos As Integer
		For Each rowFP In dtpagos.Rows
			'Aqui se debe validar que no se agregue a la lista de pagos, el metodo de PUNTOS.
			If rowFP("FormaPagoPColombia").ToString() = MetodoPago.Puntos.GetHashCode() Then
				'TotalPuntos =  'TotalPuntos + (rowFP("Valor").ToString() / Ctrl_Documentos.ValorPuntosColombia)
				TotalPuntos = rowFP("Puntos").ToString()
				CodigoFPPuntosColombiaEmpresa = rowFP("FormaPago").ToString()
			End If
		Next rowFP
		'Valido si No tiene el metodo de pago Puntos Colombia
		If TotalPuntos = 0 Then
			'Si no tiene el metodo de puntos colombia, valido que no se tenga una redención en las formas de pago
			'Se puede dar el caso en que la forma de pago puntos, no tenga la forma de pago Puntos Colombia 
			'y se haga el pago sin hacer la validacion de la redención en Puntos Colombia
			'If Ctrl_Documentos.PinRedimirPuntosColombia <> 0 Then
			'    'Cl_FuncionesForms.MensajeCritico("No tiene ningún metodo de pago configurado para Puntos Colombia y tiene un codigo de redención Activo")
			'    RedimirPC = False
			'    Exit Function
			'End If
			'Ahora si no tiene el metodo de pago con Puntos y tampoco creao pin, entonces retorno true para que puedan continuar con el proceso.
			RedimirPC = True
			Exit Function
		End If
		'Variables de retorno
		Dim PCError As New PCErrorResult
		Dim PCRedimir As New Outprocessredemptionwithcode
		'Variables para el envio
		Dim Datos As New Processredemptionwithcode()
		Dim Datos_transaccion As New transactionIdentifier()
		Dim DtPC As DataTable = New DataTable()
		Dim cmdPC As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

		'Obtener del detalle de la configuración de Puntos Colombia        
		DtPC = Cl_FuncionesBD.ObtenerConfigPC(Forma.TblTransaccion.TxtClave.Text)

		'LLenamos el objeto que vamos a enviar a puntos colombia
		Datos.documentNo = Ctrl_Documentos.TerceroPuntosColombia
		Datos.documentType = Ctrl_Documentos.TipoDocumentoPuntosColombia
		Datos.code = PinRedimirPuntosColombia
		Datos.partnerCode = DtPC.Rows(0)("partnerCode").ToString() '"800089663"
		Datos.mainPointsRedeemed = TotalPuntos

		Datos.totalCashRedeemed = Ctrl_Documentos.ValorPuntosColombia * CInt(TotalPuntos)
		'Objeto interno
		Datos_transaccion.locationCode = DtPC.Rows(0)("LocationCode").ToString()
		Datos_transaccion.cashierId = Cl_VariablesGlobales.Usuario.Usuario
		Datos_transaccion.terminalId = Cl_VariablesGlobales.NroEstacion
		Datos_transaccion.transactionId = Documento
		Datos_transaccion.transactionDate = Fecha.GetFecha()
		''
		Datos.transactionIdentifier = Datos_transaccion

		Dim controlador As New Ctrl_PuntosColombia

		If (controlador.Redimir(Datos, DtPC.Rows(0)("UrlPuntosColombia").ToString(), DtPC.Rows(0)("RutaCertificado").ToString(), DtPC.Rows(0)("ClaveCertificado").ToString(), Ctrl_Documentos.TokenPuntosColombia, PCError, PCRedimir)) Then
			RedimirPC = True
			Cl_Funciones.GuardarTransaccionPC(Datos, PCRedimir, Guid.NewGuid(), Cl_VariablesGlobales.EmpresaActual, Transaccion, Documento, Datos_transaccion.transactionDate, String.Format("{0}{1}{2}", Documento, Ctrl_Documentos.TerceroPuntosColombia, Datos_transaccion.transactionDate.ToString("yyyyMMddhhmmss")), "Canal", Cl_VariablesGlobales.NroEstacion, Cl_VariablesGlobales.Usuario.Usuario, TipoTransaccion.Redencion.GetHashCode(), Datos.totalCashRedeemed, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 1, "IpLocal", Cl_VariablesGlobales.NroEstacion)
		Else
			RedimirPC = False
			Try
				Cl_FuncionesForms.MensajeCritico(String.Format("{1}  {2}No fue posible la redeción de Puntos Colombia para el documento Nº {0}{3}{4}", Documento, controlador.GetDescriptionFromName(Of ErrorRedemptionPC)(PCError.resultCode), vbCrLf, vbCrLf, PCError.resultMsg))
			Catch ex As Exception
				Cl_FuncionesForms.MensajeCritico(String.Format("Error: {0} {1}Codigo: {2}No fue posible la redeción de Puntos Colombia", PCError.resultMsg, vbCrLf, PCError.resultCode))
			End Try
			Cl_Funciones.GuardarTransaccionPC(Datos, PCError, Guid.NewGuid(), Cl_VariablesGlobales.EmpresaActual, Transaccion, Documento, Datos_transaccion.transactionDate, String.Format("{0}{1}{2}", Documento, Ctrl_Documentos.TerceroPuntosColombia, Datos_transaccion.transactionDate.ToString("yyyyMMddhhmmss")), "Canal", Cl_VariablesGlobales.NroEstacion, Cl_VariablesGlobales.Usuario.Usuario, TipoTransaccion.Redencion.GetHashCode(), Datos.totalCashRedeemed, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 0, "IpLocal", Cl_VariablesGlobales.NroEstacion)
			Try
				CancelarPC(Documento, Transaccion, Documento, Transaccion, Datos.totalCashRedeemed, TipoTransaccion.Redencion.GetHashCode(), 0)
			Catch ex As Exception

			End Try
		End If
	End Function
	''' <summary>
	''' Cancela una transaccion de acumulación o redencion en puntos colombia.
	''' </summary>
	''' <param name="Documento">Numero del documento NC con el que se desea cancelar la transacción</param>
	''' <param name="Transaccion">Numero de la transacción con la que se desea cancelar la transacción</param>
	''' <param name="DocumentoOriginal">Numero del documento de factura de venta (Documento Original que se desea cancelar)</param>
	''' <param name="TransaccionOriginal">Numero de transacción con la que se creo el documento que se desea cancelar</param>
	''' <param name="TotalFactuaDoc">Total de la factura</param>
	''' <param name="TipoTransaccionPC">Tipo de Transaccion de Puntos Colombia, acumulación o redención del enumerable.(Si se deja en cero, busca ambas y las cancela)</param>
	''' <param name="Exito">Cuando se excede el tiempo en una petición, queda fallida pero no se sabe si se ejecuto, por tal motivo se envia la transaccion de anulación</param>
	Public Sub CancelarPC(Documento As String, Transaccion As String, DocumentoOriginal As String, TransaccionOriginal As String, TotalFactuaDoc As Double, TipoTransaccionPC As Integer, Exito As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		Dim NroEstacion As String = Cl_VariablesGlobales.NroEstacion
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			Usuario = obj_variables_globales.Usuario.Usuario
			NroEstacion = obj_variables_globales.NroEstacion
		End If

		'Buscamos el registro en la tabla de transacciones de puntos colombia
		Dim DtTransaccionPC As DataTable = New DataTable()
		'El parametro TipoTransaccion es para que pueda buscar tanto las transacciones de redención, como las de acumulación y asi cancelar ambas, en caso de que las tenga.
		'cuando esta en cero, busca todas.
		DtTransaccionPC = Cl_FuncionesBD.ObtenerTransaccionPC(TransaccionOriginal, CInt(DocumentoOriginal), TipoTransaccionPC, Exito, obj_variables_globales)

		'Obtener del detalle de la configuración de Puntos Colombia        
		Dim DtPC As DataTable = New DataTable()
		DtPC = Cl_FuncionesBD.ObtenerConfigPC(Transaccion, obj_variables_globales)
		'Iteramos la lista de transacciones para anular, la transaccion de redención y de acumulación
		For Each row As DataRow In DtTransaccionPC.Rows

			''Validación de la operación            
			'Anulcación de la Redención
			If OperacionesPC.AnularRedencion = False And DtTransaccionPC.Rows(0)("IntTipoTransaccion").ToString() = TipoTransaccion.Redencion.GetHashCode() Then
				Exit Sub
			End If
			'Anulcación de la Acumulación
			If OperacionesPC.AnularAcumulacion = False And DtTransaccionPC.Rows(0)("IntTipoTransaccion").ToString() = TipoTransaccion.Acumulacion.GetHashCode() Then
				Exit Sub
			End If


			Dim cmdPC As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
			If Not IsNothing(obj_variables_globales) Then
				cmdPC.CerrarConexionSQL()
				cmdPC = New Cl_EjecutarSQL(obj_variables_globales)
			End If

			Dim controlador2 As New Ctrl_PuntosColombia
			'Valida si del pago existe algun valor con pago diferente a puntos para acumular                            
			Dim PCCancel As New Cancel

			Dim PCIdentificador As New transactionIdentifier()
			PCIdentificador.cashierId = Usuario
			PCIdentificador.locationCode = DtPC.Rows(0)("LocationCode").ToString()
			PCIdentificador.terminalId = NroEstacion
			PCIdentificador.transactionId = String.Format("C{0}", row("IntDocumento").ToString())
			PCIdentificador.transactionDate = Fecha.GetFecha()
			PCIdentificador.nut = String.Empty

			Dim originalTransactionIdentifier As New originalTransactionIdentifier()
			originalTransactionIdentifier.cashierId = row("StrCajero").ToString()
			originalTransactionIdentifier.locationCode = row("StrlocationCode").ToString()
			originalTransactionIdentifier.terminalId = row("StrEstacionID").ToString()
			originalTransactionIdentifier.transactionId = row("IntDocumento").ToString()
			originalTransactionIdentifier.transactionDate = row("DatFechaHora").ToString()

			PCCancel.originalTransactionIdentifier = originalTransactionIdentifier
			PCCancel.transactionIdentifier = PCIdentificador
			PCCancel.partnerCode = DtPC.Rows(0)("partnerCode").ToString()
			'Variable de retorno del metodo
			Dim OutCancel As New OutCancel
			Dim PCError As New PCError
			Dim controlador As New Ctrl_PuntosColombia
			'Se espera unos segundos ya que si se envia la misma transaccion con la misma fecha, envia error de duplicado
			Thread.Sleep(1000)
			'Se valida si la transacción fue de acumulación, tiene puntos acumulados
			Dim PuntosEarned As Integer
			If String.IsNullOrEmpty(row("IntpointsEarned").ToString()) Then
				PuntosEarned = 0
			Else
				PuntosEarned = row("IntpointsEarned").ToString()
			End If

			If (controlador2.Cancelar(PCCancel, DtPC.Rows(0)("UrlPuntosColombia").ToString(), DtPC.Rows(0)("RutaCertificado").ToString(), DtPC.Rows(0)("ClaveCertificado").ToString(), Ctrl_Documentos.TokenPuntosColombia, PCError, OutCancel)) Then
				'Aqui debe almacenar tanto la petición como la respuesta de la operación con Puntos Colombia
				Cl_Funciones.GuardarTransaccionPC(PCCancel, OutCancel, Guid.NewGuid(), EmpresaActual, Transaccion, Documento, PCIdentificador.transactionDate, String.Format("{0}{1}{2}", Documento, Ctrl_Documentos.TerceroPuntosColombia, PCIdentificador.transactionDate.ToString("yyyyMMddhhmmss")), "Canal", NroEstacion, Usuario, TipoTransaccion.Anulacion.GetHashCode(), TotalFactuaDoc, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 1, "IpLocal", NroEstacion, Ctrl_Documentos.TerceroPuntosColombia, Ctrl_Documentos.TipoDocumentoPuntosColombia, PuntosEarned, obj_variables_globales)
			Else
				Try
					' Dim ss As String = Enumeracion.GetDescription(PCError.resultCode)
					Cl_FuncionesForms.MensajeCritico(String.Format("{1}  {2}No fue posible la Anulación de Puntos Colombia para el documento Nº {0}{3}{4}", Documento, controlador.GetDescriptionFromName(Of ErrorCancelPC)(PCError.errorCode), vbCrLf, vbCrLf, PCError.errorMsg), obj_variables_globales)
				Catch ex As Exception
					Cl_FuncionesForms.MensajeCritico(String.Format("{2} {0} {1}Codigo: No fue posible la Anulación de Puntos Colombia", PCError.errorMsg, vbCrLf, PCError.errorCode), obj_variables_globales)
				End Try

				Cl_Funciones.GuardarTransaccionPC(PCCancel, PCError, Guid.NewGuid(), EmpresaActual, Transaccion, Documento, PCIdentificador.transactionDate, String.Format("{0}{1}{2}", Documento, Ctrl_Documentos.TerceroPuntosColombia, PCIdentificador.transactionDate.ToString("yyyyMMddhhmmss")), "Canal", NroEstacion, Usuario, TipoTransaccion.Anulacion.GetHashCode(), TotalFactuaDoc, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 0, "IpLocal", NroEstacion, Ctrl_Documentos.TerceroPuntosColombia, Ctrl_Documentos.TipoDocumentoPuntosColombia, PuntosEarned, obj_variables_globales)
			End If
		Next
	End Sub
	''' <summary>
	''' Imprime Documento en lote
	''' </summary>
	''' <param name="DocInicio">Documento Inicial</param>
	''' <param name="DocFinal">Documento Final</param>
	''' <remarks></remarks>
	Public Sub ImprimirDocLote(ByVal NumRep As Byte, ByVal DocInicio As Integer, ByVal DocFinal As Integer, ByVal PCondicionDet As String, ByVal Linea As ArrayList, ByVal PNomFacturaE As Boolean, Optional ByVal EnvAnexo As Boolean = False)
		Dim Informe As New Cl_Informes(Forma)
		Dim i As Integer = 0
		Dim Ndoc As Integer = 0
		Ndoc = DocFinal - DocInicio + 1
		Dim SqlDoc(1) As String
		Dim SqlDetalleDoc(1) As String
		Dim SqlAnexoDoc(1) As String
		Dim Doc As Integer = 0
		Dim Anexos As DataTable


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

		Try
			Array.Resize(SqlDoc, Ndoc)
			Array.Resize(SqlDetalleDoc, Ndoc)
			Array.Resize(SqlAnexoDoc, Ndoc)

			For i = 0 To Ndoc - 1
				'Se llena la tabla con los anexos del documento actual
				Anexos = Cl_FuncionesBD.GetTabla("TblDocumentosAnexos", Forma.TblTransaccion.TxtClave.Text, Doc)

				' Se valida el desitno selecionado  y si se tiene activa la alerta
				If Forma.TransaccionG.IntAlertaAnexos = 1 And (Destino(NumRep) = 0 Or Destino(NumRep) = 1) Then
					' Se valida si el documento actual tiene anexos
					If Anexos.Rows.Count > 0 Then
						Cl_Funciones.PararBarraProgreso()
						'Si no se imprime el documento se pasa a la siguiete iteracion del ciclo
						If MsgBox("El documento " & Doc & " contiene Anexos." & vbLf & "Esta seguro de imprimir el documento?", vbQuestion + vbYesNo) = vbNo Then
							Doc += 1
							Continue For
						End If
					End If
				End If

				Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando impresión en lote ... " & vbCrLf & "de " & Doc & " a " & DocFinal
				Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, False, False)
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
								ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE))
							End If
							'se valida si tiene concecutivo al imprimir
							If Forma.TransaccionG.IntActualizaConsecutivo = 1 Then
								ActualizaconsecutivoDocumento(True)
								'Doc = Forma.DocumentoG.IntDocumento
							End If
							'End If
						End If



					Catch ex As Exception
					End Try

					Select Case Forma.TransaccionG.IntTipoDocumentoElectronico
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

			Cl_Funciones.PararBarraProgreso()
			Dim Envio As Integer
			Envio = Cl_FuncionesBD.GetCorreoEnvio
			Select Case Forma.TransaccionG.IntTipoDocumentoElectronico
				Case 7, 8
				Case Else
					Informe.ImprimeDocumentoLote2SubReportes(SqlDoc, SqlDetalleDoc, SqlAnexoDoc, Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), Forma.TblTransaccion.TxtClave.Text, DocInicio, DocFinal, IntFormato, Destino(NumRep), ImprimeAnexo(NumRep), Envio, Linea, "1", PNomFacturaE, EnvAnexo)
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
		Dim tab As DevExpress.XtraTab.XtraTabPage

		Try
			ValidaDocRef = True
			If MBytReversaCartera = 1 Then

				If Cl_VariablesGlobales.IdAplicativo < 23 Then
					If Forma.TransaccionG.IntTipoDocumentoElectronico = 2 Or Forma.TransaccionG.IntTipoDocumentoElectronico = 3 Or Forma.TransaccionG.IntTipoDocumentoElectronico = 8 Or Forma.TransaccionG.IntTipoDocumentoElectronico = 9 Or Forma.TransaccionG.IntTipoDocumentoElectronico = 11 Then
						If Forma.TxtTransRef.EditValue = "0" And Forma.DocRef1.EditValue <> 0 Then
							Cl_FuncionesForms.MensajeCritico("La Transacción referencia para una Nota no puede ser 0")
							For Each tab In Forma.TabEncabezado1.TabPages(0).TabControl.Controls
								If tab.Name <> "Datos1A" Then
									tab.PageEnabled = False
								End If
							Next
							Return False
						Else
							For Each tab In Forma.TabEncabezado1.TabPages(0).TabControl.Controls
								tab.PageEnabled = True
							Next
						End If
					End If
				End If

				If Cl_FuncionesBD.ValidaDocumento(Forma.TxtTransRef.EditValue, Forma.DocRef1.EditValue) = False Then
					If MsgBox("Documento no Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
						If Cl_FuncionesBD.ValidaFechaPeriodo(Forma, Forma.DatFecha.DateTime.Date, True) = True Then
							Cl_FuncionesBD.CreaDocumento(1, Msg, Forma.TxtTransRef.EditValue, Forma.DocRef1.EditValue, Forma.DatFecha.EditValue, Forma.DatFecha.EditValue, "1", "0", 0, 0, Forma.TblTercero.TxtClave.Text, 0, Forma.TblVendedor.TxtClave.Text, 0, "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTransaccionCampoString(Forma.TxtTransRef.EditValue, "StrBodegaDef"), "0", 0, 1, Forma.TxtCuotas.EditValue, Forma.CboIntervaloCuotas.EditValue, "", "0", Date.Now.Date, Date.Now.Date, Cl_FuncionesBD.GetTransaccionCampoString(Forma.TxtTransRef.EditValue, "StrClaseDef"), "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Forma.TxtAnoCartera.Text, Forma.TxtPeriodoCartera.Text, False, "0", Now.Date)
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

					'Actualizar el grupo 
					'Strsql = "UPDATE TblGrupos SET TblGrupos.StrTexto = '" & PrStrDetalle & "'" & vbCrLf
					'Strsql += "WHERE TblGrupos.StrIdGrupo= '" & PGrupo & "'"
					'cmd2.EjecutarSql(Strsql)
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

	Public Sub PagoDocumento()
		Try

			Dim FrmPago As New FrmPagoDoc(Forma.TblTransaccion.TxtClave.Text, CInt(Forma.TxtDocumento.Text), Forma.TxtNeto.EditValue, Forma.TblTercero.TxtClave.Text)
			FrmPago.ShowDialog(Forma)

			If FrmPago.Estado Then
				'Se crea esta variable para poder conocer el numero de documento y asi leer el documento en caso de que falle por algun proceso en Puntos Colombia
				Dim Documento As Long
				'Se crea esta variable para validar si el documento ya fue impreso y asi poder cancelar pagos
				Dim Docimpreso As Boolean

				'Guardar valores de pago y cambio
				Forma.TxtPago.Text = FrmPago.Pago
				Forma.xTxtCambio.Text = FrmPago.Cambio
				Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, True)
				LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)

				'[767754] Requerimiento - Envio Dian Automatico
				If Forma.TransaccionG.IntOpcionEnvioDianPos > 0 Then

					Dim error_envio As Boolean = False
					Try
						'Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102114")
						If Forma.CmdDIAN.Visible = True Then 'CBool(Forma.Permisos.Consultar.Tag) = True Then
							If Forma.TransaccionFacturaE Then
								Dim enviar_D As Boolean = False
								If Forma.TransaccionG.IntOpcionEnvioDianPos = 1 Then
									Cl_Funciones.PararBarraProgreso()
									If Cl_FuncionesForms.MensajeInterrogacion("Transacción configurada para procesos de Documento Electrónico." & vbCrLf & vbCrLf & "¿Desea sincronizar este documento con la Dian?", False) = vbYes Then
										enviar_D = True
									End If
								Else
									enviar_D = True
								End If

								If enviar_D = True Then

									'Si manejan consecutivo al imprimir, hace lo necesario para que pueda hacer el envio del documento con el consecutivo correcto
									'se valida si tiene concecutivo al imprimir
									If Forma.TransaccionG.IntActualizaConsecutivo = 1 Then
										ActualizaconsecutivoDocumento(False)
									End If
									Cl_Funciones.IniciarBarrarProgreso("...Procesando Documento...", True, False)
									Cl_FuncionesGenerales.EnvioDocumentoDian(Forma.TransaccionG, Forma.DocumentoG, error_envio)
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
				'700552 - Se valida si se pago algo a credito
				Dim IntValor_credito As Double
				Dim IntValor_pago As Double
				Dim BTienePago As Boolean = True
				Try
					IntValor_pago = Cl_VariablesGlobales.RetornaSql(Cl_FuncionesBD.GetSqlTotalDetallePagoDocumentoPos(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, True))

				Catch ex As Exception
					IntValor_pago = 0
					BTienePago = False
					'Se valida si hay un pago total a credito para que genere la cuota correspondiente
					Try
						Cl_Funciones.IniciarBarrarProgreso("[I] Procesando Movimiento", True, False)
						If Cl_VariablesGlobales.RetornaSql(Cl_FuncionesBD.GetSqlTotalDetallePagoDocumentoPos(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento)) > 0 Then
							BTienePago = True
						End If
					Catch exc As Exception

					End Try
				End Try

				IntValor_credito = Forma.DocumentoG.IntNeto - IntValor_pago

				'strsql = "UPDATE TblDocumentos Set IntPago = " & Forma.TxtPago.EditValue & vbCrLf
				'strsql += ",IntCambio = " & Forma.xTxtCambio.EditValue & vbCrLf
				'strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				'strsql += "AND IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
				'strsql += "And IntDocumento = " & Forma.DocumentoG.IntDocumento & vbCrLf
				'Cl_Funciones.EjecutaInstruccion(strsql, 1)
				'se valida si el documento tiene activo cartera para regrabar el documento segun las formas de pago
				Cl_Funciones.IniciarBarrarProgreso("[II] Procesando Movimiento", True, False)
				If (Forma.DocumentoG.IntCartera Or IntValor_credito > 0) And BTienePago = True Then
					If Forma.DocumentoG.IntCartera = 0 Then
						Forma.DocumentoG.IntCartera = 1
					End If

					If Forma.TransaccionG.IntManCuotas = 0 Then
						Forma.TransaccionG.IntManCuotas = 1
					End If

					Cl_FuncionesBD.GeneraCuotasDocumento(Forma.DocumentoG, Forma.TransaccionG)

					'graba nuebamente el documento
					ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma))

				Else
					'Se valida si el documento es el temporal
					If Forma.TransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(Forma.DocumentoG.IntDocumento) = False) Then
						If Cl_VariablesGlobales.InterfazEnlinea Then
							Cl_Funciones.PararBarraProgreso()
							'realiza el interfaz contable
							Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.TblTransaccion, Forma.DocumentoG.IntDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)

						End If


						'se procesa inventario
						Dim Proceso1 As New CL_FuncionesInv()
						Proceso1.KardexDocumento(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.DatFecha)
						Proceso1 = Nothing
					End If
				End If

				'imprimir documento 
				Cl_FuncionesBD.AbrirCajon(False)
				Try
					ImprimirDoc(0, "", FrmPago.IntCopias, 1, False)
					Documento = Forma.TxtDocumento.Text
					If Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Documento, "Impresiones") > 0 Then
						Docimpreso = True
					End If
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try
				'Cl_Funciones.IniciarBarrarProgreso("[III] Procesando Movimiento", True, False)
				'se valida si la transaccion genera documento auxiliar y es punto de venta para que grabe 
				If Forma.TransaccionG.IntGenDocumento And Forma.TransaccionG.IntPuntoVenta Then
					'Valida que el boton grabar esta activo.
					If Forma.CmdGrabar.Enabled Then
						Try
							LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
							'ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, "0", DocumentoG, TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, Forma))
							ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, "0", Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE), True)
						Catch ex As Exception
							Cl_FuncionesForms.MensajeCritico(ex.Message)
						End Try

					End If
				End If


				EstablecerFormatosTransaccion(2)

				If Cl_VariablesGlobales.MostrarBanco Then
					If Docimpreso Then
						Cl_FuncionesBD.GrabaPagoxFormaPago(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, Forma.TblTercero.TxtClave.Text, Forma.DatFecha.DateTime.Date, Forma.TblVendedor.TxtClave.Text)
					End If
				End If

				If MBytPuntodeVenta = 1 And MBytPagoF3 = 0 And Forma.ChkCartera.Checked = True And Cl_FuncionesBD.GetEmpresaCampoInteger("IntCalculaCartera") = 0 Then
					CreaDetallePagoPuntodeVenta()
				End If


				If InterfazContable Then
					CargaConsecutivo()
				End If

				'704890 - Se valida si la transaccion es FacturaE para que cree el documento y se pueda enviar
				If Forma.TransaccionFacturaE = True Then
					'valida que eldocumento no exista en TblFacturaE
					If Cl_FuncionesBD.GetFacturaECampoString(Forma.TransaccionG.IntIdTransaccion, Forma.DocumentoG.IntDocumento, "IntDocumento") = "" Then
						Cl_FuncionesGenerales.CreaDatosFacturaElectronica(Forma.DocumentoG)
					End If
				End If

				'Generar nuevo doc
				' se pone por caso 201746
				' se quita por 202691
				'Dim StrVendedorDef As String
				'StrVendedorDef = Cl_FuncionesBD.GetTerceroVendedor(StrTerceroDef)



				'Cl_FuncionesBD.CreaDocumento(0, forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, forma.DatFecha.Text, forma.DatVence.Text, 0, StrTerceroDef, "0", StrVendedorDef, 0, "0", "0", "0", "0", "0", "0", "0", "0", "0", StrBodegaDef, 0, GintDefaultCartera, 1, 1, "", "0", Date.Now.Date, Date.Now.Date, "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, forma.TxtPorDescuento.EditValue, 0, 0, 0, 0, 0, 0)

				'En caso de que falle el documento por alguna razón, no va a buscar el codigo de documento inicial, si no que va a leer el documento con el nuevo codigo
				If Docimpreso Then
					LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)
				Else
					LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Documento, True)
				End If
			Else
				If Forma.DocumentoG.IntCartera Then
					'graba nuebamente el documento
					ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma))
				End If

			End If
			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Throw ex
		End Try
	End Sub



	Public Function CreaResumen(ByVal PTransaccionP As String, ByVal PTransaccionS As String, ByVal PintDocumento As Long, ByVal PdatFecha As Date, ByVal PstrTercero As String, ByVal PIntBodega As String, ByVal PstrVendedor As String, ByVal PIntFlete As Double, ByVal PAnoCartera As String, ByVal PPeriodoCartera As String) As Boolean
		Dim PstrProducto As String
		Dim PstrSerie As String
		Dim PintCantidad As Double
		Dim Pintvalor As Double
		Dim Strsql As String
		Try
			CreaResumen = False
			Strsql = "Delete  from tbldocumentos Where Inttransaccion = '" & PTransaccionS & "'" & vbCrLf
			Strsql += "And Intdocumento = " & PintDocumento & vbCrLf
			Strsql += "And Intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "INSERT INTO TblDocumentos ( IntEmpresa, IntTransaccion, IntDocumento, IntAno, IntPeriodo, DatFecha, DatVencimiento, StrTercero, IntBodega,StrDVendedor,IntFletes, StrUsuarioGra , IntAnoCartera, IntPeriodoCartera)"
			Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ",'" & PTransaccionS & "'" & vbCrLf
			Strsql += "," & PintDocumento & vbCrLf
			Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += ",'" & PdatFecha & "'" & vbCrLf
			Strsql += ",'" & PdatFecha & "'" & vbCrLf
			Strsql += ",'" & PstrTercero & "'" & vbCrLf
			Strsql += ",'" & PIntBodega & "'" & vbCrLf
			Strsql += ",'" & PstrVendedor & "'" & vbCrLf
			Strsql += "," & PIntFlete & vbCrLf
			Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			Strsql += "," & PAnoCartera & vbCrLf
			Strsql += "," & PPeriodoCartera & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)



			Strsql = "select StrProducto as Producto" & vbCrLf
			Strsql += ",StrSerie as Serie" & vbCrLf
			Strsql += ",IntCantidadDoc as Cantidad" & vbCrLf
			Strsql += ",IntValorTotal as Valor" & vbCrLf
			Strsql += "from tbldetalledocumentos " & vbCrLf
			Strsql += "Where Inttransaccion = '" & PTransaccionP & "'" & vbCrLf
			Strsql += "And Intdocumento = " & PintDocumento & vbCrLf
			Strsql += "And Intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			Dim J As Integer
			J = 0



			For J = 0 To Lector.Rows.Count - 1
				Try

					PstrProducto = Lector.Rows(J)("Producto")

					PstrSerie = Lector.Rows(J)("Serie")
					PintCantidad = Lector.Rows(J)("Cantidad")
					Pintvalor = Lector.Rows(J)("Valor")
					Call CreaResumenDetalle(PTransaccionS, PintDocumento, PstrTercero, PstrProducto, PintCantidad, PstrSerie, Pintvalor, PIntBodega, GintIncluyeProductoEnsamble)






				Catch ex As Exception

				End Try



			Next J

			Strsql = "delete  from tbldocumentos" & vbCrLf
			Strsql += "Where Inttransaccion = '" & PTransaccionS & "'" & vbCrLf
			Strsql += "And Intdocumento = " & PintDocumento & vbCrLf
			Strsql += "And Intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntRegistros = 0" & vbCrLf
			Cl_FuncionesDoc.TotalizaDocumento(PTransaccionS, PintDocumento, 0, 1, 0, Forma.TxtAnoCartera.Text, Forma.TxtPeriodoCartera.Text)

			Dim Proceso1 As New CL_FuncionesInv()
			Proceso1.KardexDocumento(PTransaccionS, PintDocumento, PdatFecha)
			Proceso1 = Nothing
			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

		Catch ex As Exception
			Throw ex
		End Try
	End Function

	Public Sub CreaResumenDetalle(ByVal PTransaccion As String, ByVal PintDocumento As Long, ByVal PTercero As String, ByVal PstrProducto As String, ByVal PIntCantidadProducto As Double, ByVal PstrSerie As String, ByVal PintvalorT As Double, ByVal PIntBodega As String, ByVal PBytPorProducto As Byte)
		Dim PstrProductoPpal As String
		Dim PintCantidad As Double
		Dim Strsql As String
		Try
			If PBytPorProducto = 1 Then
				PstrProductoPpal = PstrProducto
				PintCantidad = 1
				Call CreaResumenDetalleProducto(PTransaccion, PintDocumento, PTercero, PstrProducto, PstrProductoPpal, PIntCantidadProducto, PintCantidad, PstrSerie, PintvalorT, PIntBodega)
			Else
				Strsql = "select StrProductoPPal as ProductoPpal" & vbCrLf
				Strsql += ",IntCantidad as Cantidad" & vbCrLf
				Strsql += "From tblensamble " & vbCrLf
				Strsql += "Where StrProductoSecundario = '" & PstrProducto & "'" & vbCrLf
				Dim Cmd As New Cl_EjecutarSQL(1)
				Dim Lector As New DataTable
				Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				Dim J As Integer
				J = 0
				For J = 0 To Lector.Rows.Count - 1

					Try
						PstrProductoPpal = Lector.Rows(J)("ProductoPpal")
						PintCantidad = Lector.Rows(J)("Cantidad")
						Call CreaResumenDetalleProducto(PTransaccion, PintDocumento, PTercero, PstrProducto, PstrProductoPpal, PIntCantidadProducto, PintCantidad, PstrSerie, PintvalorT, PIntBodega)



					Catch ex As Exception

					End Try



				Next J

			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Sub CreaResumenDetalleProducto(ByVal PTransaccion As String, ByVal PintDocumento As Long, ByVal PTercero As String, ByVal PstrProducto As String, ByVal PstrProductoSec As String, ByVal PIntCantidadProducto As Double, ByVal PintCantidad As Double, ByVal PstrSerie As String, ByVal PintvalorT As Double, ByVal PIntBodega As String)
		Dim Strsql As String
		Dim PstrLote As String
		Dim IntCosto As Double
		Dim Msg As String = ""
		Try
			PstrLote = 0
			PstrSerie = 0
			If PintCantidad = 0 Then
				'Exit Sub
			End If



			IntCosto = PintCantidad * PIntCantidadProducto * Cl_FuncionesBD.GetInventarioCosto(PstrProductoSec, PstrLote, PIntBodega, Forma.TblTransaccion.TxtClave.Text, False)


			Dim PstrUnidad As String
			Dim PIntCantidadInv As Double
			PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(PstrProductoSec, "strUnidad")
			PIntCantidadInv = PintCantidad



			Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PintDocumento, PstrProductoSec, PstrUnidad, "0", "0", "0", "0", PTercero, PintCantidad, PIntCantidadInv, 0, PstrSerie, "0", "0", "0", 1, Now.Date, Now.Date, PIntBodega, False, 0, 0, "0", "0", "0", "0", "0", 0, IntCosto, "", False, 0, Msg)
			Strsql = "UPDATE TblDetalleDocumentos" & vbCrLf
			'Strsql += "SET TblDetalleDocumentos.IntcantidadDoc = TblDetalleDocumentos.IntcantidadDoc + " & PIntCantidadProducto & vbCrLf
			Strsql += "SET TblDetalleDocumentos.IntcantidadDoc =  " & PIntCantidadProducto & vbCrLf
			Strsql += "WHERE TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntDocumento = " & PintDocumento & vbCrLf
			Strsql += "AND TblDetalleDocumentos.StrProducto = '" & PstrProductoSec & "'" & vbCrLf
			If PintCantidad = 1 Then
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			End If
			Strsql = "UPDATE TblDetalleDocumentos SET TblDetalleDocumentos.IntValorTotal = TblDetalleDocumentos.IntValorTotal + " & PintvalorT & vbCrLf
			Strsql += "WHERE TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntDocumento = " & PintDocumento & vbCrLf
			Strsql += "AND TblDetalleDocumentos.StrProducto = '" & PstrProductoSec & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "UPDATE TblDetalleDocumentos SET TblDetalleDocumentos.Intcantidad = TblDetalleDocumentos.IntcantidadDoc" & vbCrLf
			Strsql += "WHERE TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntDocumento = " & PintDocumento & vbCrLf
			Strsql += "AND TblDetalleDocumentos.StrProducto = '" & PstrProductoSec & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "UPDATE TblDetalleDocumentos " & vbCrLf
			Strsql += "SET TblDetalleDocumentos.IntValorUnitario = TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.Intcantidad" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntValorUnitarioW = TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.Intcantidad" & vbCrLf
			Strsql += "WHERE TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "AND TblDetalleDocumentos.IntDocumento = " & PintDocumento & vbCrLf
			Strsql += "AND TblDetalleDocumentos.StrProducto = '" & PstrProductoSec & "'" & vbCrLf
			Strsql += "And TblDetalleDocumentos.IntCantidadDoc > 0" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Catch ex As Exception
			Throw ex
		End Try





	End Sub
	''' <summary>
	''' Proceso para Eliminar documentos de la TblFacturaE
	''' </summary>
	''' <param name="PTransaccion">Numero de Transaccion</param>
	''' <param name="PDocumento">Numero de Documento</param>
	Public Sub EliminarDocumentoFE(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim Strsql As String

		Try

			Strsql = "delete  from TblFacturaE"
			Strsql = Strsql & " where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
			Strsql = Strsql & " And inttransaccion = '" & PTransaccion & "'"
			Strsql = Strsql & " And intdocumento = " & PDocumento
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Catch ex As Exception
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
					Cl_FuncionesDoc.ValidaCampos(Forma.DgrDetalle, StrTransaccion, Forma.TxtDocumento.Text, Forma.TblTercero.TxtClave.Text, Forma.TblDependencia1.TxtClave.Text, Forma.TblBodega.TxtClave.Text, Forma.DatFecha.EditValue, Campo, Respuesta, Mensaje, PStrValor, False, True, False, Forma.TxtPorDescuento1.EditValue, Forma.TransaccionG, Forma.DocumentoG)
					Forma.TxtReferencia1.Text = Forma.DocumentoG.StrReferencia1
					Forma.TxtReferencia2.Text = Forma.DocumentoG.StrReferencia2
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

		'se valida si el documento permite grabar
		If Forma.CmdGrabar.Enabled = False Then
			If e.KeyCode = Keys.F3 Then
				'se valida si la transaccion maneja forma  de pago  para mostras el formulario de pago pos
				If MBytPuntodeVenta = 1 Then
					If Cl_FuncionesBD.ValidaModificarDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text) = True Then
						'Proceso para modificar las formas de pago cuando el documento ya fue imprimido
						If Cl_FuncionesBD.GetEmpresaCampoByte("IntModificaFpago") = 1 Then
							If MsgBox("Desea modifcar la forma de pago ? ", vbYesNo + vbDefaultButton2) = vbYes Then
								PagoDocumento()
							End If
						End If
					Else
						Cl_FuncionesForms.MensajeInforma("El documento ya esta sincronizado a la Dian")
					End If

				End If

			End If
			Exit Sub
		End If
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
						Cl_FuncionesDoc.ValidaCampos(Forma.DgrDetalle, StrTransaccion, Forma.TxtDocumento.Text, Forma.TblTercero.TxtClave.Text, Forma.TblDependencia1.TxtClave.Text, Forma.TblBodega.TxtClave.Text, Forma.DatFecha.EditValue, Campo, Respuesta, Mensaje, PStrValor, False, True, True, Forma.TxtPorDescuento1.EditValue, Forma.TransaccionG, Forma.DocumentoG)
					End If
					Forma.TxtReferencia1.Text = Forma.DocumentoG.StrReferencia1
					Forma.TxtReferencia2.Text = Forma.DocumentoG.StrReferencia2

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
						If e.Shift = False Then
							Select Case e.KeyCode
								Case Keys.L
									'Validación de la lista de chequeo
									If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntManLista") Then

										If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntListaChequeo") Then
											Dim talla As String = "0"
											Dim color As String = "0"
											Dim bodega As String = "0"
											Dim serie As String = "0"
											Dim serie1 As String = "0"

											With Forma.DgrDetalle.GridView1
												Try
													talla = .GetRowCellValue(.FocusedRowHandle, "Talla")
													color = .GetRowCellValue(.FocusedRowHandle, "Color")
													bodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
													serie = .GetRowCellValue(.FocusedRowHandle, "Serie")
													serie1 = .GetRowCellValue(.FocusedRowHandle, "Serie1")
												Catch ex As Exception

												End Try

											End With

											Dim Frm As FrmListaChequeo = New FrmListaChequeo(CmdDet.ds.Tables("TB1").Rows(0)("Transaccion").ToString(),
										CmdDet.ds.Tables("TB1").Rows(0)("Documento"), Producto, Lote, talla, color, bodega, serie, serie1, False, Forma.CmdGestion, False, False)
											Frm.ShowDialog()
											If Cl_VariablesGlobales.ActualizoConcecutivoListaChequeo Then
												CargaConsecutivo(1)
												'Vuelve a llamar el documento para aplicar los permisos
												LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)
											End If
										End If
									End If

							End Select
						End If
						Select Case e.KeyCode
							'se valida si buscar los item de la factura en el codigo de barras
							Case Keys.F1
								Dim frm As New FrmSeleccionTextoTeclaEnter("EAN", "Leer Ticket", HgiText.TipoDatos.NumSf, "", False)
								Dim resp As DialogResult = frm.ShowDialog

								If resp = DialogResult.OK Then
									Dim NuevoText As String
									'se elimina el ultimo caracter ya que es un numero aleatorio
									NuevoText = frm.StrTexto.Substring(0, frm.StrTexto.Length - 1)
									insertarDetalleBalanza(NuevoText)
								End If
							Case Keys.F8
								Dim Permiso As String = String.Empty

								Select Case Cl_VariablesGlobales.IdAplicativo
									Case 1
										Permiso = "102118"
									Case 4
										Permiso = "402112"
								End Select

								Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, Permiso)
								If CBool(Forma.Permisos.Consultar.Tag) = False Then
									Exit Sub
								End If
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
								'721898 - se agrega permisos de opciones extras
								If Cl_VariablesGlobales.IdEdicion = 3 Then
									Dim PLineas As String = "NO"
									PLineas = Cl_Versiones.PermisosExtras(5, 0, 0)

									If PLineas <> "NO" Then
										strsql += "And TblProductos.StrLinea IN(" & PLineas & ")" & vbCrLf
									End If
								End If

								strsql += "Order By TblSaldosinv.StrProducto,TblSaldosinv.IntBodega" & vbCrLf

								Dim FrmSeleccion As Form = Nothing
								FrmSeleccion = New FrmSeleccionDocDetalle(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, strsql, True)
								FrmSeleccion.ShowDialog(Forma)
								'realiza los procesos del documento
								LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
								Cl_FuncionesGenerales.GrabarProcesosDocumento(Forma.DocumentoG, Forma.TransaccionG, 0, False, False, True, True, False, 0)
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
				ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma))
				LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)

			End If
			If e.KeyCode = Keys.F3 Then
				'se valida si en la transaccion el F3 no realzia ninguna accion
				If MBytPagoF3 <> 2 And Forma.PermitePagoPOS = True Then
					LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
					'se envia proceso en falso para que no genere interfaz mientras se esta apenas haciendo el documento pricipalmente cuando tiene concecutivo al grabar.
					ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma))

					If MBytPuntodeVenta = 1 Then
						If Forma.TxtTotal.EditValue <> 0 Then

							If MBytPagoF3 = 1 Then
								If Forma.ChkCartera.Checked = False Then
									PagoDocumento()
								Else
									'imprimir documento
									Cl_FuncionesBD.AbrirCajon(False)
									Try
										ImprimirDoc(0, "")
									Catch ex As Exception
										Throw ex
									End Try
									CargaConsecutivo()

								End If
							Else
								PagoDocumento()
							End If
							Forma.CmdGrabar.Enabled = BtnGrabar
							'Generar nuevo doc
							Dim StrVendedorDef As String = "0"
							'se valida si el vendedor es del usuario o toma el defecto de la tabla.
							If Forma.TransaccionG.IntVendedorUsuario Then
								StrVendedorDef = Cl_VariablesGlobales.Usuario.Vendedor
							Else
								StrVendedorDef = Cl_FuncionesBD.GetTerceroVendedor(StrTerceroDef)
							End If

							Dim DescuentoTerceroDef As Double = Cl_FuncionesBD.GetTerceroCampoDouble(StrTerceroDef, "IntDescuento")

							' se valida si el control consecutivo es falso es al grabar y se debe asignar siempre y cuando controle consecutivo
							If Forma.TransaccionG.IntCreaEncabezadoDoc = 1 Then

								If Forma.TransaccionG.IntActualizaConsecutivo = False Then
									If Forma.TransaccionG.IntManConsecutivo Then
										Forma.TxtDocumento.Text = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(Forma.TblTransaccion.TxtClave.Text), String) + 1
									End If

								End If

								Cl_FuncionesBD.CreaDocumento(0, 1, Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, Forma.DatFecha.Text, Forma.DatVence.Text, StrFormaDePagoDef, "0", 0, 0, StrTerceroDef, "0", StrVendedorDef, 0, "0", "0", "0", "0", "0", StrSucursalesDef, StrCCostoDef, StrSubCCostoDef, "0", "0", "0", StrBodegaDef1, StrBodegaDDef, 0, GintDefaultCartera, 1, 1, "", "0", Date.Now.Date, Date.Now.Date, StrClaseDef, "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, DescuentoTerceroDef, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Date.Now)

							End If

							LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)
							'Forma.TxtDocumento.Focus()
						Else
							'Cl_FuncionesForms.MensajeCritico("Documento Sin Valor")
							Cl_FuncionesForms.MensajeAdvertencia("Documento Sin Valor")

						End If

					Else
						CargaConsecutivo()
						Forma.TxtDocumento.Focus()
					End If
				ElseIf Forma.PermitePagoPOS = False And MBytPuntodeVenta = 1 Then
					Cl_FuncionesForms.MensajeCritico("Total del Documento supera las 5 UVT, este Documento debe ser una Factura Electrónica")
				End If

			End If
			If e.KeyCode = Keys.F9 Then
				BolCuotas = Not (BolCuotas)
				Forma.LblIntereses.Visible = True
				Forma.TxtIntereses.Visible = True
				LeerDetalle(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)
				LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
				ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma))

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
					Dim dtP As DataTable = New DataTable()
					Dim cmdP As New Cl_EjecutarSQL

					Strsql = CL_Permisos.GetPermisos("1011", 1, 1)
					dtP = cmdP.SelectSql(Strsql)

					If dtP.Rows.Count > 0 Then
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
					Else
						Cl_FuncionesForms.MensajeCritico("El Usuario no cuenta con los permisos necesarios para hacer modificaciones en el Maestro de Productos.")
					End If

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

									Cl_FuncionesDoc.CreaDetalleDocumentos(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, Producto, Cl_FuncionesBD.GetProductoCampoString(Producto, "StrUnidad"), frm.consecutivo + j, "0", "0", "0", "0", 1, 1, frm.VrlUnitario, "0", "0", "0", "0", 1, Now.Date, Now.Date, Forma.TblBodega.TxtClave.Text, False, 0, 0, Forma.TblDependencia1.TxtClave.Text, Forma.TblVendedor.TxtClave.Text, Forma.TblSucursal.TxtClave.Text, Forma.TblCCosto.TxtClave.Text, Forma.TblSubCCosto.TxtClave.Text, 0, frm.VrlUnitario, "", True, 1, "")

								Next

								LeerDetalle(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)
								Forma.ActualizaDetalleDoc()
								LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
								ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma))
							Catch ex As Exception

							End Try

					End Select
				End If



			End If

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub MuestraTexto()
		Try
			Forma.LblTexto1.Text = ""
			Select Case GintMuestraTexto
				Case 1
					Forma.LblTexto1.Text = Cl_FuncionesBD.GetTerceroCampoString(Forma.TblTercero.TxtClave.Text, "StrDireccion")
				Case 2
					Forma.LblTexto1.Text = Cl_FuncionesBD.GetCiudadCampoString(Cl_FuncionesBD.GetTerceroCampoString(Forma.TblTercero.TxtClave.Text, "StrCiudad"), "StrDescripcion")
			End Select
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' Carga las imagenes asociadas al producto
	''' </summary>
	''' <remarks></remarks>
	Public Sub GetImagenes()
		Dim Sql As String = ""
		CmdImagenes = New Cl_EjecutarSQL()
		Try
			Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton
			FormatoBtn = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
			FormatoBtn.Buttons.Add(Boton1)
			FormatoBtn.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.SpinUp
			FormatoBtn.Buttons.Item(0).ToolTip = "Cargar Archivo"
			FormatoBtn.Buttons.Item(0).Visible = True

			If Forma.TblTransaccion.TxtClave.Text <> "" Then
				Sql += "SELECT" & vbCrLf
				Sql += "IntId" & vbCrLf
				Sql += ", StrProducto as CodigoImagen" & vbCrLf
				Sql += ",IntEmpresa as Empresa" & vbCrLf
				Sql += ",StrDocumento as Descripcion" & vbCrLf
				Sql += ",StrTipoDoc as TipoDoc" & vbCrLf
				Sql += ",StrTercero as Tercero" & vbCrLf
				Sql += ",StrArchivo as Archivo" & vbCrLf
				Sql += ",DatFecha as Fecha" & vbCrLf
				Sql += "From TblGestionDocumentos" & vbCrLf
				Sql += "Where StrProducto = '" & Cl_VariablesGlobales.EmpresaActual & "-" & Forma.TblTransaccion.TxtClave.Text & "-" & Forma.TxtDocumento.Text & "'"
				With Forma.DgrImagenes
					.DataSource = Nothing
					.DataSource = CmdImagenes.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
					CmdImagenes.ds.Tables(0).Columns("CodigoImagen").DefaultValue = Cl_VariablesGlobales.EmpresaActual & "-" & Forma.TblTransaccion.TxtClave.Text & "-" & Forma.TxtDocumento.Text
					CmdImagenes.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
					CmdImagenes.ds.Tables(0).Columns("Fecha").DefaultValue = DateTime.Now()
					CmdImagenes.ds.Tables(0).Columns("TipoDoc").DefaultValue = Cl_VariablesGlobales.TipoDocGestionDocumental
					CmdImagenes.ds.Tables(0).Columns("Tercero").DefaultValue = Forma.TblTercero.TxtClave.Text
					.GridView1.Columns("IntId").Visible = False
					.GridView1.Columns("CodigoImagen").Visible = False
					.GridView1.Columns("Empresa").Visible = False
					.GridView1.Columns("TipoDoc").Visible = False
					.GridView1.Columns("Tercero").Visible = False
					.GridView1.Columns("Fecha").OptionsColumn.AllowFocus = False
					.GridView1.Columns("Fecha").DisplayFormat.FormatString = "g"
					.PonerFormatoColumna("Archivo", FormatoBtn)
					Forma.DgrImagenes.Formatogrid(False)
				End With
				Forma.DgrImagenes.GridView1.Columns("Archivo").Width = 200
				Forma.DgrImagenes.GridView1.Columns("Fecha").Width = 130
				Forma.DgrImagenes.Focus()
			End If
		Catch ex As Exception
			Throw ex
		End Try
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
			With Forma.DgrImagenes.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "Archivo")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try

		Try

			Select Case e.Button.Index
				Case 0
					Archivo = BuscarArchivo(Archivo)
					With Forma.DgrImagenes.GridView1
						.SetRowCellValue(.FocusedRowHandle, "Archivo", Archivo)
					End With
				Case 1
					Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 1)

			End Select

			Forma.HgiImagenes.PicFoto.Image = Image.FromFile(Archivo)

			'Validación de parametro para guarda imagen en BD
			If Cl_FuncionesBD.GetEmpresaCampoByte("IntImagenes") Then
				Try
					With Forma.DgrImagenes.GridView1
						.SetRowCellValue(.FocusedRowHandle, "Imagen", Imagen_Bytes(Image.FromFile(Archivo)))
					End With
				Catch ex As Exception
					Cl_FuncionesForms.MensajeInforma("El sistema solo permite almacenar archivos tipo imagen; solo se alamacenará la ruta fisica")
				End Try

			End If


		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' evento que se ejecuta cuando se presiona el boton para busrcar los archivos
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub BuscarAnexo(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtnAnexo.ButtonClick

		Dim Archivo As String
		Try
			With Forma.DgrAnexos.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "ArchivoAnexo")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try
		Try
			Select Case e.Button.Index
				Case 0

					If Cl_FuncionesArchivos.ValidarCarpeta(Cl_VariablesGlobales.RutaDocumentos, 0, "") = False Then
						Cl_FuncionesForms.MensajeCritico("La ruta de Documentos no existe o no es accesible. Revise la configuración. " & vbCrLf & vbCrLf & "Ruta: " & Cl_VariablesGlobales.RutaDocumentos)
						Exit Sub
					End If

					Archivo = BuscarArchivoAnexo(Archivo)
					With Forma.DgrAnexos.GridView1
						.SetRowCellValue(.FocusedRowHandle, "ArchivoAnexo", Archivo)
					End With
				Case 1
					Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 1)
			End Select
		Catch ex As Exception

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

	''' <summary>
	''' Obtiene las actividades del caso
	''' </summary>
	''' <param name="Foco">se ubica en la linea de la actividad</param>
	''' <remarks></remarks>
	Public Sub LeerDetEvento(ByVal Foco As Boolean, ByVal PIntCaso As Integer)
		Try
			Dim StrCondicion As String = ""

			StrCondicion = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrCondicion += "And IntEvento = " & PIntCaso & vbCrLf

			Forma.DgrDetCasos.DataSource = Cl_FuncionesBD.LeerDetEvento(StrCondicion).Tables(0)
			With Forma.DgrDetCasos.GridView1
				.Columns("Detalle").Visible = False
				Forma.DgrDetCasos.SetOpcionesDocumento()
				Forma.DgrDetCasos.Formatogrid(False)
				.Columns("Fecha").Width = 130
				.Columns("FechaF").Width = 130
				.Columns("NivD").Width = 60
				.Columns("ActD").Width = 130
				.Columns("Usuario").Width = 90
				.Columns("Tipo").Visible = False
				.Columns("Niv").Visible = False
				.Columns("Act").Visible = False
				.Columns("Est").Visible = False
				'Forma.DgrDetCasos.AltoAnchoGrid(610, 610, 9)
				.Columns("Caso").DisplayFormat.FormatString = "#"
				.Columns("Caso").Visible = False
				.Columns("Consecutivo").Visible = False
				.Columns("Fecha").DisplayFormat.FormatString = "G"
				.Columns("FechaF").DisplayFormat.FormatString = "G"
				.Columns("ActD").Caption = "Act"
				.Columns("EstD").Caption = "Est"
				.Columns("NivD").Caption = "Niv"
				.Columns("TipoD").Caption = "Tipo"
				'.BestFitColumns()
			End With

			If Foco = True Then
				Forma.DgrDetCasos.GridView1.FocusedColumn = Forma.DgrDetCasos.GridView1.Columns("Actividad")
				Forma.DgrDetCasos.GridView1.MoveLast()
				Forma.DgrDetCasos.Focus()

			End If

		Catch ex As Exception
			Throw ex
		End Try


	End Sub
	''' <summary>
	''' Obtiene el caso segun el documentos y la transacción
	''' </summary>
	''' <param name="Foco"></param>
	''' <remarks></remarks>
	Public Sub LeerEvento(ByVal Foco As Boolean)
		Try

			dtCasos = Cl_FuncionesBD.GetCasoDocumentos(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text)

			With Forma
				.CboEnvio.DataBindings.Clear()

				With .CboEnvio
					.DataBindings.Add("EditValue", dtCasos, "IntEnvioEmail")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("EnvioEmail")
					.Inicializa1()
				End With

			End With

			If dtCasos.Rows.Count > 0 Then
				PIntCaso = CInt(dtCasos.Rows(0)("IntIdEvento"))

				Forma.TblTipoC.TxtClave.Text = dtCasos.Rows(0)("StrTipoEvento")
				Cl_VariablesGlobales.CRMTipoEvento = Forma.TblTipoC.TxtClave.Text
				Forma.TblEstadoC.TxtClave.Text = dtCasos.Rows(0)("IntEstado")
				Forma.TblNivelC.TxtClave.Text = dtCasos.Rows(0)("IntNivel")
				Forma.TxtSintoma.Text = dtCasos.Rows(0)("StrDescripcion")
				If Convert.IsDBNull(dtCasos.Rows(0)("StrSolucion")) Then
					dtCasos.Rows(0)("StrSolucion") = ""
				Else
					Forma.Solucion.Text = dtCasos.Rows(0)("StrSolucion")
				End If

				Forma.CboEnvio.ItemIndex = dtCasos.Rows(0)("IntEnvioEmail")
				Forma.LblNumCaso.Text = "Caso Número: " & PIntCaso
				Forma.LblNumCaso.Visible = True

				BolCerrado = False
				If Cl_FuncionesBD.GetEstadoCampoString(Forma.TblEstadoC.TxtClave.Text, "IntEditar") = "0" Then
					BolCerrado = True
				End If

				Forma.CmdActualizaCaso.Enabled = Not BolCerrado
				Forma.CmdNuevo.Enabled = Not BolCerrado
				Forma.CmdActualizar.Enabled = Not BolCerrado

				LeerDetEvento(True, CInt(dtCasos.Rows(0)("IntIdEvento")))
			Else
				Forma.TblTipoC.TxtClave.Text = ""
				Cl_VariablesGlobales.CRMTipoEvento = Forma.TblTipoC.TxtClave.Text
				Forma.TblEstadoC.TxtClave.Text = ""
				Forma.TblNivelC.TxtClave.Text = ""
				Forma.TxtSintoma.Text = ""
				Forma.Solucion.Text = ""
				Forma.Group1Casos.Text = "Caso"
				Forma.LblNumCaso.Visible = False
				Forma.CboEnvio.ItemIndex = 0
				Forma.CmdActualizaCaso.Enabled = True
				Forma.CmdNuevo.Enabled = True
				Forma.CmdActualizar.Enabled = True
				LeerDetEvento(True, -1)
			End If


		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	''' <summary>
	''' Graba la actividad
	''' </summary>
	''' <remarks></remarks>
	Public Sub FinalizaActividad(ByVal PstrUsuarioCorreo As String)

		Dim IntConsecutivo As Integer
		Try
			With Forma.DgrDetCasos.GridView1
				IntConsecutivo = .GetRowCellDisplayText(.FocusedRowHandle, "Consecutivo")
			End With

			Cl_FuncionesBD.FinalizaActividad(PIntCaso, Forma.Detalle.Text, Forma.TblActividad.TxtClave.Text, IntConsecutivo, Forma.TblEnviar.TxtClave.Text)
			LeerDetEvento(True, PIntCaso)
			Forma.TblEnviar.TxtClave.Text = PstrUsuarioCorreo
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' crea una actividad
	''' </summary>
	''' <remarks></remarks>
	Public Sub IniciaActividad()
		Try
			Forma.Detalle.Text = ""
			If Cl_FuncionesBD.ValidaCaso(PIntCaso) = False Then
				Exit Sub
			End If

			TomaCaso(PIntCaso)

			If Cl_FuncionesBD.GetDetalleEventosSinCerrar(PIntCaso) > 0 Then
				Cl_FuncionesForms.MensajeCritico("Evento con Actividades Pendientes")
				Exit Sub
			End If
			If Cl_FuncionesBD.GetEventoSinAtender1(PIntCaso) > 0 Then
				Cl_FuncionesForms.MensajeCritico("Evento Sin Atender")
				Exit Sub
			End If

			CreaDetalleEvento(PIntCaso, False)
			LeerDetEvento(True, PIntCaso)
			Forma.TblActividad.Focus()
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' Crea el detalle de los casos
	''' </summary>
	''' <param name="PIntCaso">codigo del caso</param>
	''' <param name="PFinalizaAct">si se actualiza el caso</param>
	''' <remarks></remarks>
	Private Sub CreaDetalleEvento(ByVal PIntCaso As Integer, PFinalizaAct As Boolean)

		Try
			Cl_FuncionesBD.CreaDetalleEvento(PIntCaso, PFinalizaAct, Forma.TblNivelC.TxtClave.Text, Forma.TblEstadoC.TxtClave.Text, Forma.TblTipoC.TxtClave.Text, "")
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	''' <summary>
	''' Actualiza los casos
	''' </summary>
	''' <remarks></remarks>
	Public Sub ActualizaCaso(ByVal PEscalamiento As Byte)

		Try
			Dim IntAccion As Integer = 0
			If dtCasos.Rows(0)("IntAccion").ToString() <> "" Then
				IntAccion = CInt(dtCasos.Rows(0)("IntAccion").ToString())
			End If

			If Cl_FuncionesBD.ValidaCaso(PIntCaso) = False Then
				Exit Sub
			End If

			Cl_FuncionesBD.ValidacionesActualizaCaso(PIntCaso, PEscalamiento, Forma.TblEstadoC.TxtClave.Text, Forma.TblTercero.CboDatos.Text, Forma.TblNivelC.TxtClave.Text,
										 Forma.TblTipoC.TxtClave.Text, Forma.TxtSintoma.Text, dtCasos.Rows(0)("StrDiagnostico").ToString(), dtCasos.Rows(0)("StrArea").ToString(),
										 dtCasos.Rows(0)("StrCausa").ToString(), dtCasos.Rows(0)("StrVersion").ToString(), Forma.Solucion.Text, dtCasos.Rows(0)("DatFechaProy").ToString(), dtCasos.Rows(0)("DatFecha2").ToString(), "00:00:00", "00:00:00",
										 CInt(dtCasos.Rows(0)("IntReqAccion")), IntAccion, CInt(dtCasos.Rows(0)("IntSatisfaccion")), Forma.TblTercero.TxtClave.Text, Forma.Detalle.Text, Forma.TblEnviar.TxtClave.Text, Forma.TblActividad.TxtClave.Text,
													  "", "", "00:00:00", "0", 0, Forma.CboEnvio.EditValue, Forma.TblTransaccion.TxtClave.Text)

			LeerEvento(True)

		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	''' <summary>
	''' Actualiza el caso para que sea atendido
	''' </summary>
	''' <param name="PIntCaso">Codigo del caso</param>
	''' <remarks></remarks>
	Private Sub TomaCaso(ByVal PIntCaso As Integer)

		Try
			If Cl_FuncionesBD.GetEventoSinAtender1(PIntCaso) Then
				Cl_FuncionesBD.TomaCaso(PIntCaso)
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	''' <summary>
	''' Muestra una imagen en el visor tomando la ruta física o un Array de Byte
	''' </summary>
	''' <remarks></remarks>
	Public Sub VisualizarImagen()
		Dim Archivo As String
		Dim imagen As Byte()
		Try
			Try
				With Forma.DgrImagenes.GridView1
					Archivo = .GetRowCellValue(.FocusedRowHandle, "Archivo")
				End With
			Catch ex As Exception
				Archivo = ""
			End Try

			Try
				Forma.HgiImagenes.PicFoto.Image = Image.FromFile(Archivo)
			Catch ex As Exception
				Try
					With Forma.DgrImagenes.GridView1
						imagen = .GetRowCellValue(.FocusedRowHandle, "Imagen")
					End With
					Forma.HgiImagenes.PicFoto.Image = Bytes_Imagen(imagen)
				Catch ex1 As Exception

				End Try

			End Try
		Catch ex As Exception
			Throw ex
		End Try


	End Sub


	''' <summary>
	''' Actualiza la transacción y el documento asociado al caso
	''' </summary>
	''' <param name="NumCaso">Número de Caso</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PDocumento">Documento</param>
	''' <remarks></remarks>
	Public Sub ActualizaTransDocCaso(ByVal NumCaso As String, ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim Sql As String = ""
		Try
			Sql = "Update Tbleventos " & vbCrLf
			Sql += "Set inttransaccion = '" & PTransaccion & "'" & vbCrLf
			Sql += ",intdocumento = " & PDocumento & vbCrLf
			Sql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Sql += " and IntIdEvento = " & NumCaso & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Sql, 1)
		Catch ex As Exception
			Throw ex
		End Try


	End Sub

	Public Sub ActualizaSintomaCaso()
		Dim Strsql As String

		Strsql = "UPDATE Tbleventos SET StrDescripcion = '" & Forma.Observaciones.Text & "'" & vbCrLf
		Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "AND IntTransaccion = '" & Forma.DocumentoG.IntTransaccion & "'" & vbCrLf
		Strsql += "And IntDocumento = " & Forma.DocumentoG.IntDocumento & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
	End Sub
	Public Sub MostrarListaChequeo(ByVal Trasladar As Boolean, ByVal TerminaProceso As Boolean)
		Dim Producto As String = ""
		Try
			With Forma.DgrDetalle.GridView1
				Try
					Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
				Catch ex As Exception
					Producto = "0"
				End Try
			End With

			'Validación de la lista de chequeo
			If Cl_FuncionesBD.GetTransaccionCampoByte(Forma.TblTransaccion.TxtClave.Text, "IntManLista") Then

				If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntListaChequeo") Then
					Dim talla As String = "0"
					Dim color As String = "0"
					Dim bodega As String = "0"
					Dim serie As String = "0"
					Dim serie1 As String = "0"

					With Forma.DgrDetalle.GridView1
						Try
							talla = .GetRowCellValue(.FocusedRowHandle, "Talla")
							color = .GetRowCellValue(.FocusedRowHandle, "Color")
							bodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
							serie = .GetRowCellValue(.FocusedRowHandle, "Serie")
							serie1 = .GetRowCellValue(.FocusedRowHandle, "Serie1")
						Catch ex As Exception

						End Try

					End With

					Dim Frm As FrmListaChequeo = New FrmListaChequeo(CmdDet.ds.Tables("TB1").Rows(0)("Transaccion").ToString(),
				CmdDet.ds.Tables("TB1").Rows(0)("Documento"), Producto, lote, talla, color, bodega, serie, serie1, False, Forma.CmdGestion, Trasladar, TerminaProceso)
					Frm.ShowDialog()
					If Cl_VariablesGlobales.ActualizoConcecutivoListaChequeo Then
						CargaConsecutivo(1)
						'Vuelve a llamar el documento para aplicar los permisos
						LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True)
					End If
				End If
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub


	Public Function EliminaDetDoc(ByVal PTransaccion As String, ByVal PDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Strsql As String
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim StrClase As String = Cl_VariablesGlobales.StrClase
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			StrClase = obj_variables_globales.StrClase
		End If

		Try

			EliminaDetDoc = False
			Strsql = "delete  Top (1) from TblDetalleDocumentos" & vbCrLf
			Strsql += "where IntId in (select top 1 IntId from TblDetalleDocumentos "
			Strsql += "Inner Join TblProductos on TblProductos.StrIdProducto=TblDetalleDocumentos.StrProducto" & vbCrLf
			Strsql += "Inner Join TblClases on TblProductos.StrClase=TblClases.StrIdClase" & vbCrLf
			Strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And inttransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "And intdocumento = " & PDocumento & vbCrLf
			Strsql += "And TblClases.StrIdClase = " & StrClase & vbCrLf
			Strsql += "order by IntId desc)"
			If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) = "OK" Then
				EliminaDetDoc = True
			End If

		Catch ex As Exception
			Throw ex
		End Try
	End Function
	''' <summary>
	''' Obtiene los pagos segun la tranasacción y el documento
	''' </summary>
	''' <param name="PTransaccion">Código de la transacción</param>
	''' <param name="PDocumento">´Número documento</param>
	''' <remarks></remarks>
	Public Sub LeerPagosDoc(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim Strsql As String

		Dim CmdDet As New Cl_EjecutarSQL()
		Dim Dgr As HgiGrid = Forma.DgrPagos

		Try
			Strsql = "Select TblDocPagos.IntTipoRecibo as Transaccion "
			Strsql = Strsql & ",TblDocPagos.IntRecibo as Documento"
			Strsql = Strsql & ",TblDocPagos.DatFecha as Fecha"
			Strsql = Strsql & ",TblDetallePAgos.StrConcepto as Concepto "
			Strsql = Strsql & ",TblDetallePAgos.IntPago as Valor"
			Strsql = Strsql & " From TblDetallePagos"
			Strsql = Strsql & " INNER JOIN TBLDocPagos ON TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo  and TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo "
			Strsql = Strsql & " Where TblDetallePagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
			Strsql = Strsql & " And TblDetallePagos.IntTransaccion  = '" & PTransaccion & "'"
			Strsql = Strsql & " And TblDetallePagos.IntDocumento  = " & PDocumento
			Strsql = Strsql & " Order By TblDocPAgos.DatFecha"


			Dgr.DataSource = CmdDet.SelectSqlDataSet(Strsql, "TB1").Tables(0)
			Dgr.Formatogrid(False)
			Dgr.GridView1.Columns("Documento").DisplayFormat.FormatString = "#"
			Dgr.AltoAnchoGrid(600, 600, 5)
		Catch ex As Exception
			Throw ex
		End Try

	End Sub


	''' <summary>
	''' retorna los anexos asociados al documentos
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocumento"></param>

	Public Sub LeerAnexos(ByVal PTransaccion As String, ByVal PDocumento As Long, Optional ByVal inactivar As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton
		Dim Strsql As String
		Dim dtP As DataTable = New DataTable()
		Dim cmdP As New Cl_EjecutarSQL
		If Not IsNothing(obj_variables_globales) Then
			cmdP.CerrarConexionSQL()
			cmdP = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim PermisosExtra As Integer
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Forma.DgrAnexos.SoloLecturaW = False
		Strsql = CL_Permisos.GetPermisos("10211", 0, 1, 0, 0, 0, 0, 0, obj_variables_globales)
		dtP = cmdP.SelectSql(Strsql, obj_variables_globales)
		PermisosExtra = CL_Permisos.GetPermisosExtrasTransaccion(PTransaccion, 0, 1, 0, 0, 0, 0, 0, obj_variables_globales)


		FormatoBtnAnexo = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
		FormatoBtnAnexo.Buttons.Add(Boton1)
		FormatoBtnAnexo.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.SpinUp
		FormatoBtnAnexo.Buttons.Item(0).ToolTip = "Cargar Archivo"
		FormatoBtnAnexo.Buttons.Item(0).Visible = True
		FormatoBtnAnexo.Buttons.Item(0).Enabled = True
		FormatoBtnAnexo.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat

		FormatoBtnAnexo.Buttons.Item(1).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
		FormatoBtnAnexo.Buttons.Item(1).ToolTip = "Visualizar Archivo"
		FormatoBtnAnexo.Buttons.Item(1).Visible = True
		FormatoBtnAnexo.Buttons.Item(1).Enabled = True

		Try
			'Strsql = "Select  IntEmpresa as Empresa " & vbCrLf
			'Strsql += ", IntTransaccion as Transaccion" & vbCrLf
			'Strsql += ", IntDocumento as Documento" & vbCrLf
			'Strsql += ",StrDescripcion as Descripcion" & vbCrLf
			'Strsql += ",StrArchivo as ArchivoAnexo" & vbCrLf
			'Strsql += " From TblDocumentosAnexos" & vbCrLf
			'Strsql += " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
			'Strsql += " And IntTransaccion  = '" & PTransaccion & "'"
			'Strsql += " And IntDocumento  = " & PDocumento

			Strsql = Cl_FuncionesGenerales.SqlLeerAnexos(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, obj_variables_globales)


			With Forma.DgrAnexos
				.DataSource = Nothing
				.DataSource = CmdAnexos.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")
				CmdAnexos.ds.Tables(0).Columns("Empresa").DefaultValue = EmpresaActual
				CmdAnexos.ds.Tables(0).Columns("Transaccion").DefaultValue = Forma.TblTransaccion.TxtClave.Text
				CmdAnexos.ds.Tables(0).Columns("Documento").DefaultValue = Forma.TxtDocumento.Text
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Transaccion").Visible = False
				.GridView1.Columns("Documento").Visible = False
				.PonerFormatoColumna("ArchivoAnexo", FormatoBtnAnexo)
				.GridView1.Columns("ArchivoAnexo").OptionsColumn.ReadOnly = False
				.GridView1.Columns("Descripcion").OptionsColumn.ReadOnly = False
			End With
			Forma.DgrAnexos.GridView1.Columns("ArchivoAnexo").Width = 300
			Forma.DgrAnexos.GridView1.Columns("Descripcion").Width = 100
			FormatoBtnAnexo.Buttons.Add(Boton1)
			FormatoBtnAnexo.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.SpinUp
			FormatoBtnAnexo.Buttons.Item(0).ToolTip = "Cargar Archivo"
			FormatoBtnAnexo.Buttons.Item(0).Visible = True

			If PermisosExtra = 0 Then
				FormatoBtnAnexo.Buttons.Item(0).Enabled = False

				Forma.DgrAnexos.GridView1.Columns("ArchivoAnexo").OptionsColumn.ReadOnly = True
				Forma.DgrAnexos.GridView1.Columns("Descripcion").OptionsColumn.ReadOnly = True
				Exit Sub
			End If

			If dtP.Rows.Count < 1 And PermisosExtra < 0 Then
				FormatoBtnAnexo.Buttons.Item(0).Enabled = False

				Forma.DgrAnexos.GridView1.Columns("ArchivoAnexo").OptionsColumn.ReadOnly = True
				Forma.DgrAnexos.GridView1.Columns("Descripcion").OptionsColumn.ReadOnly = True
			End If

			If inactivar = True Then
				FormatoBtnAnexo.Buttons.Item(0).Enabled = False

				Forma.DgrAnexos.GridView1.Columns("ArchivoAnexo").OptionsColumn.ReadOnly = True
				Forma.DgrAnexos.GridView1.Columns("Descripcion").OptionsColumn.ReadOnly = True

			End If

		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Sub LeerExtencionDian(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim Strsql As String


		Try
			Strsql = "Select IntId " & vbCrLf
			Strsql += ",IntEmpresa as Empresa"
			Strsql += ", IntTransaccion as Transaccion" & vbCrLf
			Strsql += ", IntDocumento as Documento" & vbCrLf
			Strsql += ", StrCampo1 as CodPrestador" & vbCrLf
			'Strsql += ", StrCampo2 as TipoDoc" & vbCrLf
			'Strsql += ", StrCampo3 as Identificacion" & vbCrLf
			'Strsql += ", StrCampo4 as PApellido" & vbCrLf
			'Strsql += ", StrCampo5 as SApellido" & vbCrLf
			'Strsql += ", StrCampo6 as PNombre" & vbCrLf
			'Strsql += ", StrCampo7 as SNombre" & vbCrLf
			'Strsql += ", StrCampo8 as TUsuario" & vbCrLf
			Strsql += ", StrCampo2 as Modalidades" & vbCrLf
			Strsql += ", StrCampo3 as Cobertura" & vbCrLf
			'Strsql += ", StrCampo11 as Autorizacion" & vbCrLf
			'Strsql += ", StrCampo12 as MIPRES" & vbCrLf
			'Strsql += ", StrCampo13 as IDMIPRES" & vbCrLf
			Strsql += ", StrCampo4 as Contrato" & vbCrLf
			Strsql += ", StrCampo5 as Poliza " & vbCrLf
			Strsql += ", StrCampo6 as Copago" & vbCrLf
			Strsql += ", StrCampo7 as CuotaModeradora" & vbCrLf
			Strsql += ", StrCampo8 as Pagos" & vbCrLf
			Strsql += ", StrCampo9 as Anticipos" & vbCrLf
			Strsql += ", StrCampo10 as FechaI" & vbCrLf
			Strsql += ", StrCampo11 as FechaF " & vbCrLf
			Strsql += "FROM  TblExtensionesDian" & vbCrLf

			Strsql += " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
			Strsql += " And IntTransaccion  = '" & PTransaccion & "'"
			Strsql += " And IntDocumento  = " & PDocumento
			Strsql += " Order By IntId " & vbCrLf

			With Forma.DgrExtensiones
				.DataSource = Nothing
				.DataSource = CmdExtencionesDian.SelectSqlDataSet(Strsql, "TB1").Tables(0)
				CmdExtencionesDian.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				CmdExtencionesDian.ds.Tables(0).Columns("Transaccion").DefaultValue = Forma.TblTransaccion.TxtClave.Text
				CmdExtencionesDian.ds.Tables(0).Columns("Documento").DefaultValue = Forma.TxtDocumento.Text
				.GridView1.Columns("IntId").Visible = False
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Transaccion").Visible = False
				.GridView1.Columns("Documento").Visible = False
				.GridView1.Columns("FechaI").DisplayFormat.FormatString = "System.DateTime"
				.GridView1.Columns("FechaF").DisplayFormat.FormatString = "System.DateTime"
				.GridView1.Columns("Copago").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoIValor
				.GridView1.Columns("CuotaModeradora").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoIValor
				.GridView1.Columns("Anticipos").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoIValor
				.GridView1.Columns("Pagos").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValorT

			End With
			With Forma.DgrExtensiones.GridView1
				.Columns("CodPrestador").ToolTip = "Código del prestador de servicios de salud"
				'.Columns("TipoDoc").ToolTip = "Tipo de documento de identificación del usuario "
				'.Columns("Identificacion").ToolTip = "Número de documento de identificación del usuario"
				'.Columns("PApellido").ToolTip = "Primer apellido del usuario"
				'.Columns("SApellido").ToolTip = "Segundo apellido del usuario"
				'.Columns("PNombre").ToolTip = "Primer nombre del usuario "
				'.Columns("SNombre").ToolTip = "Segundo nombre del usuario"
				'.Columns("TUsuario").ToolTip = "Tipo de usuario"
				.Columns("Modalidades").ToolTip = "Modalidades de pago"
				.Columns("Cobertura").ToolTip = "Cobertura o plan de beneficios"
				'.Columns("Autorizacion").ToolTip = "Número de autorización"
				'.Columns("MIPRES").ToolTip = "Número de mi prescripción (MIPRES)"
				'.Columns("IDMIPRES").ToolTip = "Número de ID de suministro mi prescripción (MIPRES) "
				.Columns("Contrato").ToolTip = "Número de contrato"
				.Columns("Poliza").ToolTip = "Número de póliza "
				.Columns("Copago").ToolTip = "Copago"
				.Columns("CuotaModeradora").ToolTip = "Cuota moderadora"
				'.Columns("CuotaRecuperacion").ToolTip = "Cuota de recuperación"
				.Columns("Pagos").ToolTip = "Pagos compartidos en planes voluntarios de salud"
				.Columns("FechaI").ToolTip = "Fecha de inicio"
				.Columns("FechaF").ToolTip = "Fecha final "
			End With


		Catch ex As Exception
			Throw ex
		End Try

	End Sub
	''' <summary>
	''' Obtiene la lista de chequeo asociada a la transacción y al documento
	''' </summary>
	''' <param name="PTransaccion">transacción</param>
	''' <param name="PDocumento">documento</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetListaChequeo(ByVal PTransaccion As String, ByVal PDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable
		Dim Strsql As String
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(obj_variables_globales)
		Try
			Strsql = "select * from TblDetalleListaChequeo" & vbCrLf
			Strsql += "Where IntEmpresa = " & obj_variables_globales.EmpresaActual & vbCrLf
			Strsql += "And inttransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "And intdocumento = " & PDocumento & vbCrLf

			Return Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")
		Catch ex As Exception
			Return New DataTable
		End Try

	End Function

	''' <summary>
	''' Actualiza la lista de chequeo asociada a la transacción y al documento
	''' </summary>
	''' <param name="OTransaccion">transacción Origen</param>
	''' <param name="ODocumento">documento Origen</param>
	''' <param name="DTransaccion">transacción Destino</param>
	''' <param name="DDocumento">documento Destino</param>
	''' <remarks></remarks>
	Public Sub ActualizaListaChequeo(ByVal OTransaccion As String, ByVal ODocumento As Long, ByVal DTransaccion As String, ByVal DDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String

		Try
			Strsql = "Update TblDetalleListaChequeo" & vbCrLf
			Strsql += "Set inttransaccion = '" & DTransaccion & "'" & vbCrLf
			Strsql += ",intdocumento = " & DDocumento & vbCrLf
			Strsql += "Where IntEmpresa = " & obj_variables_globales.EmpresaActual & vbCrLf
			Strsql += "And inttransaccion = '" & OTransaccion & "'" & vbCrLf
			Strsql += "And intdocumento = " & ODocumento & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' Obtiene los pagos segun la tranasacción y el documento
	''' </summary>
	''' <param name="PTransaccion">Código de la transacción</param>
	''' <param name="PDocumento">´Número documento</param>
	''' <remarks></remarks>
	Public Sub LeerDescuento(ByVal PTransaccion As String, ByVal PDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String

		CmdDescuentoFin = New Cl_EjecutarSQL(obj_variables_globales)

		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			Strsql = Cl_FuncionesBD.GetTblDescuentoFin(PTransaccion, PDocumento, obj_variables_globales)


			With Forma.DgrDescuento
				.DataSource = Nothing
				.DataSource = CmdDescuentoFin.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")
				CmdDescuentoFin.ds.Tables(0).Columns("Empresa").DefaultValue = EmpresaActual
				CmdDescuentoFin.ds.Tables(0).Columns("Fecha").DefaultValue = System.DateTime.Now()
				CmdDescuentoFin.ds.Tables(0).Columns("Transaccion").DefaultValue = PTransaccion
				CmdDescuentoFin.ds.Tables(0).Columns("Documento").DefaultValue = PDocumento

				.GridView1.Columns("Documento").Visible = False
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Transaccion").Visible = False
				.GridView1.Columns("Base").Visible = False
				If Forma.TransaccionG.IntDescuentoFinProd = 0 Then
					.GridView1.Columns("Cpto").Visible = False
					CmdDescuentoFin.ds.Tables(0).Columns("Cpto").DefaultValue = Cl_FuncionesBD.GetEmpresaCampoString("TblConceptoPagoDFDef", obj_variables_globales)
				End If
				.GridView1.Columns("Cpto").Tag = "TblConceptosPago"
				.PonerFormatoColumna("DescFin", Cl_VariablesGlobales.RepFormatoPorcentaje2)
				.PonerFormatoColumna("ValorDescFin", Cl_VariablesGlobales.RePFormatoValorTot)
				.AltoAnchoGrid(400, 400, 4)

			End With

		Catch ex As Exception
			Throw ex
		End Try

	End Sub


	Public Sub CreaDetallePagoPuntodeVenta()
		Dim Concepto As String
		Dim Strsql As String
		Dim CuentaPCGA As String
		Dim CuentaNIIF As String
		Dim PrIntvalor As Double
		Dim Strcondicion As String
		Dim Tipocartera As String

		Strcondicion = "WHERE TblDocPagos.intTipoRecibo = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
		Strcondicion += " And TblDocPagos.IntRecibo = " & Forma.TxtDocumento.Text & vbCrLf

		Try
			'Se consulta si ya existe el recibo Guardado, de lo contrario se crea
			If Cl_FuncionesBD.GetCampoTablaString("TblDocPagos", "intTipoRecibo", Strcondicion) = "" Then
				Cl_FuncionesBD.GrabaCabPago(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, Forma.TblTercero.TxtClave.Text, Forma.DatFecha.DateTime.Date, Forma.TblVendedor.TxtClave.Text)
			End If

			'se  consulta el concepto por defecto
			Concepto = Cl_FuncionesBD.GetDefectoTabla("TblConceptosPago")
			'se consulta el tipocartera del documento
			Tipocartera = Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "StrTipoCarteraDef")
			'se consulta la cuanta CuentaPCGA  del concepto
			CuentaPCGA = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaPCGA")
			'se consulta la cuanta CuentaNIIF  del concepto
			CuentaNIIF = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaNIIF")
			'se captura el valor del pagado
			Try
				PrIntvalor = Cl_VariablesGlobales.RetornaSql(Cl_FuncionesBD.GetSqlTotalDetallePagoDocumentoPos(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, True), False)
			Catch ex As Exception

			End Try

			' se elimina el detalle del pago por si se ha generado antes
			Cl_FuncionesBD.EliminaDetallePago(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text)

			'se inserta el detalle del pago con el valor generado
			Strsql = "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ", '" & Forma.TblTransaccion.TxtClave.Text & "' AS Expr1" & vbCrLf
			Strsql += ", " & Forma.TxtDocumento.Text & " AS Expr2" & vbCrLf
			Strsql += ",1 AS Row" & vbCrLf
			Strsql += ", '" & Forma.TblTransaccion.TxtClave.Text & "' AS Transaccion" & vbCrLf
			Strsql += ", " & Forma.TxtDocumento.Text & " AS Documento" & vbCrLf
			Strsql += ", 1" & vbCrLf
			Strsql += ", 0" & vbCrLf
			Strsql += ", '" & Tipocartera & "' AS Tc" & vbCrLf
			Strsql += ", '" & Concepto & "' AS Expr3" & vbCrLf
			Strsql += ", " & PrIntvalor & vbCrLf
			Strsql += ", " & Forma.DocRef1.Text & " AS DocRef" & vbCrLf
			Strsql += ", '" & Forma.TblTercero.TxtClave.Text & "' AS tercero" & vbCrLf
			Strsql += ",2" & vbCrLf & vbCrLf
			Strsql += ",'" & CuentaPCGA & "'" & vbCrLf & vbCrLf
			Strsql += ",'" & CuentaNIIF & "'" & vbCrLf & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += ",''" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf


			Cl_FuncionesBD.TblDetallePagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)


		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub

	Public Sub LoadObjetos(ByRef DocumentoG As TblDocumentos, ByRef TransaccionG As TblTransacciones, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try

			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim FechaNula As Date = Cl_VariablesGlobales.FechaNula
			Dim NroEstacion As String = Cl_VariablesGlobales.NroEstacion
			Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				NroEstacion = obj_variables_globales.NroEstacion
				Usuario = obj_variables_globales.Usuario.Usuario
			End If

			'se valida el estado del usaurio para saber si se continua con el proceso
			If Cl_Versiones.VerificarEstadoUsuario(Cl_VariablesGlobales.FormaPpal, "MDocumentos", obj_variables_globales) Then


				'obtiene la información de la transacción
				Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Forma.TblTransaccion.TxtClave.Text, 0, obj_variables_globales)

				'convierte el DataTable al objeto
				TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

				DocumentoG.IntEmpresa = EmpresaActual
				DocumentoG.IntTransaccion = Forma.TblTransaccion.TxtClave.Text
				DocumentoG.IntDocumento = If(Forma.TxtDocumento.Text = "", 0, Convert.ToDouble(Forma.TxtDocumento.Text))
				DocumentoG.IntAno = AgnoActual
				DocumentoG.IntPeriodo = PeriodoActual
				If GintCapturaCarteraOtroPer Then
					DocumentoG.IntAnoCartera = Forma.TxtAnoCartera.Text
					DocumentoG.IntPeriodoCartera = Forma.TxtPeriodoCartera.Text
				Else
					DocumentoG.IntAnoCartera = AgnoActual
					DocumentoG.IntPeriodoCartera = PeriodoActual
				End If
				DocumentoG.DatFecha = Forma.DatFecha.EditValue
				'Forma.DocumentoG.Vencimiento = If(Forma.DatVence.EditValue Is Nothing, Forma.DatFecha.EditValue, Forma.DatVence.EditValue)
				'Forma.DocumentoG.Vencimiento = If(Forma.DatVence.EditValue Is Nothing, Forma.DatVence.EditValue, Date.MinValue)
				DocumentoG.DatVencimiento = If(IsDate(Forma.DatVence.EditValue), Forma.DatVence.EditValue, Date.Now)
				DocumentoG.StrTercero = Forma.TblTercero.TxtClave.Text
				DocumentoG.IntVinculado = Forma.TblDependencia1.TxtClave.Text
				DocumentoG.StrTerceroAux = Forma.TblTerceroAux.TxtClave.Text
				DocumentoG.StrDVendedor = Forma.TblVendedor.TxtClave.Text
				DocumentoG.StrTransportador = Forma.TblTransportador.TxtClave.Text
				DocumentoG.IntBodega = Forma.TblBodega.TxtClave.Text
				DocumentoG.IntBodegaDes = Forma.TblBodegaD.TxtClave.Text
				DocumentoG.StrClase = Forma.TblClase.TxtClave.Text
				DocumentoG.StrMoneda = Forma.TblMoneda.TxtClave.Text
				DocumentoG.StrSucursal = Forma.TblSucursal.TxtClave.Text
				DocumentoG.StrCCosto = Forma.TblCCosto.TxtClave.Text
				DocumentoG.IntDependenciaAux = Forma.TblDependencia2.TxtClave.Text
				DocumentoG.StrSubCCosto = Forma.TblSubCCosto.TxtClave.Text
				DocumentoG.IntDocRef = If(Forma.DocRef1.Text = "", 0, Forma.DocRef1.Text)
				DocumentoG.StrProductoP = Forma.TblProductoP.TxtClave.Text
				DocumentoG.IntCantidadP = Forma.TxtCantidadProd.EditValue
				DocumentoG.IntBaseP = Forma.TxtBaseProd.EditValue
				DocumentoG.IntCosto1 = If(Forma.TxtCostoProd.Text = "", 0, CDbl(Forma.TxtCostoProd.Text))
				DocumentoG.StrLoteP = Forma.TblLoteP.TxtClave.Text
				DocumentoG.StrTipoEvento = Forma.TblTipoEvento.TxtClave.Text
				DocumentoG.IntTranAux = Forma.TxtTransRef.Text
				DocumentoG.StrTranCostos = If(Forma.TxtTrCostos.Text = "", "0", Forma.TxtTrCostos.Text)
				DocumentoG.StrDocCostos = If(Forma.TxtDocCostos.Text = "", "0", Forma.TxtDocCostos.Text)
				DocumentoG.StrLocal = Forma.TblLocal.TxtClave.Text
				DocumentoG.StrReferencia = Forma.TblReferencia.TxtClave.Text
				DocumentoG.StrReferencia1 = Forma.TxtReferencia1.Text
				DocumentoG.StrReferencia2 = Forma.TxtReferencia2.Text
				DocumentoG.StrReferencia3 = Forma.TxtReferencia3.Text
				DocumentoG.StrConceptoDocAdicional = Forma.TblConceptoDocAdicional.TxtClave.Text
				DocumentoG.IntPedido = If(Forma.CboPedido.Text = "", 0, CDbl(Forma.CboPedido.Text))
				DocumentoG.IntPorDescuento = If(Forma.TxtPorDescuento1.EditValue Is Nothing, 0, CDbl(Forma.TxtPorDescuento1.EditValue))
				DocumentoG.StrPlazo = If(Forma.TxtPlazo.Text = "", 0, CDbl(Forma.TxtPlazo.Text))
				DocumentoG.StrFormaDePagoDian = Forma.TblFDePagoDian.TxtClave.Text
				DocumentoG.IntTipoDoc = Cl_FuncionesBD.GetDocumentoCampoDouble(Forma.TblTransaccion.TxtClave.Text, DocumentoG.IntDocumento, "IntTipoDoc", obj_variables_globales)
				DocumentoG.IntCuotas = If(Forma.TxtCuotas.EditValue Is Nothing, 1, CDbl(Forma.TxtCuotas.EditValue))
				DocumentoG.IntIntervaloCuotas = If(Forma.CboIntervaloCuotas.EditValue Is Nothing, 1, Forma.CboIntervaloCuotas.EditValue)
				DocumentoG.IntPuntos = If(Forma.TxtPuntos.Text = "", 1, CDbl(Forma.TxtPuntos.Text))
				DocumentoG.DatVencimientoPuntos = If(IsDate(TransaccionG.DatVencePuntos), TransaccionG.DatVencePuntos, FechaNula)
				DocumentoG.IntCaja = NroEstacion
				DocumentoG.IntTurno = 0
				DocumentoG.StrParametroDoc = Forma.TblParametro1.TxtClave.Text
				DocumentoG.IntConceptoNotasDian = If(Forma.TxtConceptosDIAN.TxtClave.Text = "", 0, CInt(Forma.TxtConceptosDIAN.TxtClave.Text))
				DocumentoG.DatFecha1 = If(IsDate(Forma.DatFecha1.EditValue), Forma.DatFecha1.EditValue, FechaNula)
				DocumentoG.DatFecha2 = If(IsDate(Forma.DatFecha2.EditValue), Forma.DatFecha2.EditValue, FechaNula)
				DocumentoG.DatFecha3 = If(IsDate(Forma.DatFecha3.EditValue), Forma.DatFecha3.EditValue, FechaNula)
				DocumentoG.DatFecha4 = If(IsDate(Forma.DatFecha4.EditValue), Forma.DatFecha4.EditValue, FechaNula)
				'Forma.DocumentoG.Cartera = Forma.ChkCartera.EditValue
				DocumentoG.IntCartera = If(Forma.ChkCartera.EditValue, 1, 0)
				DocumentoG.IntTotalesManual = Forma.RgTotalesManual.EditValue
				DocumentoG.IntValor = If(Forma.TxtValor1.Text = "", 0, CDbl(Forma.TxtValor1.Text))
				DocumentoG.IntDDescuento = If(Forma.TxtDescuento.Text = "", 0, CDbl(Forma.TxtDescuento.Text))
				DocumentoG.IntSubtotal = If(Forma.TxtSubTotal.Text = "", 0, CDbl(Forma.TxtSubTotal.Text))
				DocumentoG.IntIva = If(Forma.TxtIva.Text = "", 0, CDbl(Forma.TxtIva.Text))
				DocumentoG.IntVrImpuesto1 = If(Forma.TxtImpuesto1.Text = "", 0, CDbl(Forma.TxtImpuesto1.Text))
				DocumentoG.IntTotal = If(Forma.TxtTotal.Text = "", 0, CDbl(Forma.TxtTotal.Text))
				DocumentoG.IntRetFte = If(Forma.TxtRetFte.Text = "", 0, CDbl(Forma.TxtRetFte.Text))
				DocumentoG.IntRetCree = If(Forma.TxtRetCree.Text = "", 0, CDbl(Forma.TxtRetCree.Text))
				DocumentoG.IntRetIva = If(Forma.TxtRetIva.Text = "", 0, CDbl(Forma.TxtRetIva.Text))
				DocumentoG.intPorIntereses = If(Forma.TxtTasa.EditValue Is Nothing, 0, CDbl(Forma.TxtTasa.EditValue))
				DocumentoG.IntRetIca = If(Forma.TxtRetIca.Text = "", 0, CDbl(Forma.TxtRetIca.Text))
				DocumentoG.IntValorPar1 = If(Forma.TxtValorPar1.Text = "", 0, CDbl(Forma.TxtValorPar1.Text))
				DocumentoG.IntValorPar2 = If(Forma.TxtValorPar2.Text = "", 0, CDbl(Forma.TxtValorPar2.Text))
				DocumentoG.IntValorPar3 = If(Forma.TxtValorPar3.Text = "", 0, CDbl(Forma.TxtValorPar3.Text))
				DocumentoG.IntValorPar4 = If(Forma.TxtValorPar4.Text = "", 0, CDbl(Forma.TxtValorPar4.Text))
				DocumentoG.IntCostoAgregado = If(Forma.TxtCostoAgregado.Text = "", 0, CDbl(Forma.TxtCostoAgregado.Text))
				DocumentoG.IntNeto = If(Forma.TxtNeto.Text = "", 0, CDbl(Forma.TxtNeto.Text))
				DocumentoG.IntFletes = If(Forma.TxtFletes.Text = "", 0, CDbl(Forma.TxtFletes.Text))
				DocumentoG.StrObservaciones = Forma.Observaciones.Text
				DocumentoG.StrUsuarioGra = Usuario
				DocumentoG.StrTipoCartera = Forma.TransaccionG.StrTipoCarteraDef
				DocumentoG.IntBienCubierto = If(Forma.ChkExcentoIVa.EditValue, 1, 0)
			Else
				Global.System.Windows.Forms.Application.Exit()
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Function ProcesoGrabar(ByRef DocumentoG As Object, ByRef TransaccionG As Object, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Try

			If TransaccionG.IntTipoDocumentoElectronico = 2 Or TransaccionG.IntTipoDocumentoElectronico = 3 Or TransaccionG.IntTipoDocumentoElectronico = 8 Then
				If Forma.TxtTransRef.Text = "0" And Forma.DocRef1.Text <> "0" Then
					Cl_FuncionesForms.MensajeCritico("La Transacción referencia para una Nota no puede ser 0", obj_variables_globales)
					Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(0)
					Forma.TxtTransRef.Focus()
					Return False
				End If
			End If
			LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
			Forma.TxtValorPar1_TeclaEnter()
			Return ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, "0", DocumentoG, TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE, obj_variables_globales), False, obj_variables_globales)

		Catch ex As Exception
			Throw ex
		End Try
	End Function
	Public Function ValidacionGrabar(ByVal PRespuesta As Respuesta, Optional ByVal Imprimir As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim respuesta As Boolean
		Try
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim DecimalesValorAdmTot As Byte = Cl_VariablesGlobales.DecimalesValorAdmTot
			Dim NroEstacion As String = Cl_VariablesGlobales.NroEstacion

			If Not IsNothing(obj_variables_globales) Then
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				DecimalesValorAdmTot = obj_variables_globales.DecimalesValorAdmTot
				NroEstacion = obj_variables_globales.NroEstacion
			End If


			InterfazContable = True
			For Each item As String In PRespuesta.IdRespuesta
				Select Case item

					Case 1
						'realiza el calculo del Valor Descuento Financiero
						If Forma.DgrDescuento.GridView1.RowCount > 1 Then

							CmdDescuentoFin.GrabarGrid()

							'[753451] Se agrega para evitar la actualización del Descuento Financiero cuando el documento no tenga registros en el detalle
							If Cl_FuncionesBD.GetDocumentoRegistros(Forma.TransaccionG.IntIdTransaccion, Forma.DocumentoG.IntDocumento, "*", obj_variables_globales) > 0 Then
								Cl_FuncionesDoc.ActualizaDescuentoFinanciero(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, CmdDescuentoFin.ds.Tables("TB1"), obj_variables_globales)
							End If
						End If

						'Graba la grid de descuento financiero cuando graba el documento de forma exitosa.
						If Forma.TxtDocumento.Text <> 0 Then
							If Forma.TransaccionG.IntPlazoDesFinanciero = 1 Then

								If Forma.DgrDescuento.GridView1.RowCount = 1 Then
									CalculadescuentoFinancieroTercero(obj_variables_globales)
								Else

									If Forma.CambioDescuentoFinanciero = False Then
										CalculadescuentoFinancieroTercero(obj_variables_globales)
									End If

								End If


							End If

						End If
						CmdDescuentoFin.GrabarGrid()
						If Forma.TxtDocumento.Text = 0 Then
							Forma.TxtDocumento.Text = Forma.DocumentoG.IntDocumento
						End If
						Forma.TxtValor1.EditValue = Forma.DocumentoG.IntValor
						Forma.TxtDescuento.EditValue = Forma.DocumentoG.IntDDescuento
						Forma.TxtSubTotal.EditValue = Forma.DocumentoG.IntSubtotal
						Forma.TxtIva.EditValue = Forma.DocumentoG.IntIva
						Forma.TxtImpuesto1.EditValue = Forma.DocumentoG.IntVrImpuesto1
						Forma.TxtTotal.Text = Forma.DocumentoG.IntTotal
						Forma.TxtRetFte.Text = Forma.DocumentoG.IntRetFte
						Forma.TxtRetCree.Text = Forma.DocumentoG.IntRetCree
						Forma.TxtRetIva.EditValue = Forma.DocumentoG.IntRetIva
						Forma.TxtRetIca.Text = Forma.DocumentoG.IntRetIca

						'Dim InteresesDoc As Double = Cl_FuncionesGenerales.GetInteresDocumento(Forma.DocumentoG.IntEmpresa, Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text)

						Forma.TxtNeto.Text = Forma.DocumentoG.IntNeto
						Forma.TxtIntereses.Text = Forma.DocumentoG.IntIntereses
						'Forma.TxtPuntos.Text = PrIntPuntos
						Forma.TxtValorPar1.Text = Forma.DocumentoG.IntValorPar1
						Forma.TxtValorPar2.Text = Forma.DocumentoG.IntValorPar2
						Forma.TxtValorPar3.Text = Forma.DocumentoG.IntValorPar3
						Forma.TxtValorPar4.Text = Forma.DocumentoG.IntValorPar4
						Forma.TxtFletes.Text = Forma.DocumentoG.IntFletes
						Forma.Ano.Visible = True
						Forma.Periodo.Visible = True
						Forma.Ano.Text = AgnoActual
						Forma.Periodo.Text = PeriodoActual


						respuesta = True
					Case 2

						Cl_FuncionesForms.MensajeCritico("Fecha no pertenece al Periodo", obj_variables_globales)
						Forma.DatFecha.Focus()
						respuesta = False
					Case 3
						Cl_FuncionesForms.MensajeCritico("Fecha del Documento Anterior Superior a Fecha Actual", obj_variables_globales)
						Forma.TabEncabezado1.SelectedTabPage = Forma.TabEncabezado1.TabPages(0)
						Forma.DatFecha.Focus()
						respuesta = False
					Case 4
						Cl_FuncionesForms.MensajeCritico("Fecha del Documento diferente a Fecha Actual", obj_variables_globales)
						Forma.DatFecha.Focus()
						respuesta = False
					Case 5
						Call Cl_Funciones.MensajePeriodoGuardado(AgnoActual, PeriodoActual, IdAplicativo, obj_variables_globales)
						respuesta = False
					Case 6
						Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva", obj_variables_globales)
						Forma.DatFecha.Focus()
						respuesta = False
					Case 7
						Cl_FuncionesBD.ValidaDocumentoReferencia(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.StrTercero, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.IntDocRef, obj_variables_globales)
						Cl_FuncionesForms.MensajeCritico("Documento Referencia ya existe para este tercero   Nro. " & Cl_FuncionesBD.ValidaDocumentoReferencia(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.StrTercero, Forma.DocumentoG.IntDocumento, Forma.DocumentoG.IntDocRef, obj_variables_globales), obj_variables_globales)
						Forma.DocRef1.Focus()
						respuesta = False
					Case 8
						Dim Frm As FrmListaChequeo = New FrmListaChequeo(CmdDet.ds.Tables("TB1").Rows(0)("Transaccion").ToString(),
				  CmdDet.ds.Tables("TB1").Rows(0)("Documento"), producto, lote, talla, colorLista, bodega, serie, serie1, True, Forma.CmdGestion, False, False)
						Frm.ShowDialog()
						respuesta = False
					Case 9
						Cl_FuncionesForms.MensajeCritico("Para grabar este documento es requerido tener minimo una imagen", obj_variables_globales)
						'Abre la pestaña de imagenes del encabezado
						Forma.TabEncabezado1.SelectedTabPage = Forma.TbImagenes
						respuesta = False
					Case 10
						Dim ValorPar As Double
						Dim Busq As Double
						ValorPar = Cl_FuncionesBD.ValidaTerceroCupoCartera(Forma.TblTercero.TxtClave.Text, Forma.TblTransaccion.TxtClave.Text, Forma.DatFecha.EditValue, True, Forma.TblDependencia1.TxtClave.Text, True, obj_variables_globales)
						If ValorPar > Busq Then
							Busq = ValorPar
							Cl_FuncionesForms.MensajeCritico("Tercero Sobrepasa Cupo de Credito", obj_variables_globales)

							If Cl_FuncionesBD.GetTerceroCampoByte(Forma.TblTercero.TxtClave.Text, "IntNoBloqueaxCupo", obj_variables_globales) Then
								ValorPar = 1
							End If

							'Valida si se maneja Bloqueo en el parámetro Control de Cupo
							If ValorPar = 2 Then
								If Cl_FuncionesBD.RegistrosDocumento(Forma.DocumentoG.IntTransaccion, Forma.TxtDocumento.EditValue, Forma.DocumentoG.IntEmpresa, obj_variables_globales) > 0 Then
									If Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.DocumentoG.IntTransaccion, Forma.TxtDocumento.EditValue, "Impresiones", obj_variables_globales) = 0 Then
										Cl_FuncionesBD.EliminaDetalleDocumento(Forma.DocumentoG.IntTransaccion, Forma.TxtDocumento.EditValue, False, obj_variables_globales)
										LeerDetalle(Forma.DocumentoG.IntTransaccion, Forma.TxtDocumento.EditValue, False, obj_variables_globales)
										'respuesta = ProcesoGrabar(Forma.DocumentoG, Forma.TransaccionG)
										'caso - 704717
										Cl_FuncionesGenerales.Grabar(True, False, "0", Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Forma, Forma.TransaccionFacturaE, obj_variables_globales)
										Forma.CmdImprimir.Enabled = False
										Forma.CmdImprimirLote.Enabled = False
										Forma.CmdDIAN.Enabled = False
										Forma.CmdPago.Enabled = False
										respuesta = False
									End If

								End If
							Else
								'realiza el calculo del Valor Descuento Financieron
								If Forma.DgrDescuento.GridView1.RowCount > 1 Then

									Cl_FuncionesDoc.ActualizaDescuentoFinanciero(Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocumento, CmdDescuentoFin.ds.Tables("TB1"), obj_variables_globales)

								End If

								'Graba la grid de descuento financiero cuando graba el documento de forma exitosa.
								CmdDescuentoFin.GrabarGrid()
								respuesta = True
							End If
						End If

					Case 11
						Cl_FuncionesForms.MensajeCritico("Documento Sobrepasa el Presupuesto", obj_variables_globales)
						EliminaDetDoc(Forma.DocumentoG.IntTransaccion, Forma.TxtDocumento.EditValue, obj_variables_globales)
						LeerDetalle(Forma.DocumentoG.IntTransaccion, Forma.TxtDocumento.EditValue, False, obj_variables_globales)
						ProcesoGrabar(Forma.DocumentoG, Forma.TransaccionG, obj_variables_globales)
						respuesta = False
					Case 12
						If MsgBox("Documento Referencia no Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
							Cl_FuncionesBD.CreaDocumento(0, "", Forma.TxtTransRef.Text, Forma.DocRef1.Text, Forma.DatFecha.EditValue, Forma.DatFecha.EditValue, "1", "0", 0, 0, Forma.TblTercero.TxtClave.Text, 0, Cl_FuncionesBD.GetTerceroCampoString(Forma.TblTercero.TxtClave.Text, "StrVendedor", obj_variables_globales), 0, "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTransaccionCampoString(Forma.TxtTransRef.Text, "StrBodegaDef", obj_variables_globales), "0", 0, 1, Forma.TxtCuotas.EditValue, Forma.CboIntervaloCuotas.EditValue, "", "0", Now.Date, Now.Date, "0", "0", "0", "0", 0, Now.Date, 0, "0", 0, 0, 0, 0, 0, 0, NroEstacion, 0, 0, 0, 0, Forma.TxtAnoCartera.Text, Forma.TxtPeriodoCartera.Text, False, "0", Now.Date, 0, 0, 0, 0, obj_variables_globales)
							ProcesoGrabar(Forma.DocumentoG, Forma.TransaccionG, obj_variables_globales)
						End If
						respuesta = False
					Case 13
						InterfazContable = False
					Case 14
						Dim Frm As FrmListaChequeo = New FrmListaChequeo(CmdDet.ds.Tables("TB1").Rows(0)("Transaccion").ToString(),
				   CmdDet.ds.Tables("TB1").Rows(0)("Documento"), producto, lote, talla, colorLista, bodega, serie, serie1, True, Forma.CmdGestion, False, False)
						Frm.ShowDialog()

						Cl_FuncionesForms.MensajeCritico("Para grabar este documento es requerido tener minimo una imagen", obj_variables_globales)
						'Abre la pestaña de imagenes del encabezado
						Forma.TabEncabezado1.SelectedTabPage = Forma.TbImagenes
						respuesta = False
					Case 18
						Cl_FuncionesForms.MensajeCritico("Este documento ya fue sincronizado a Facturación Electrónica", obj_variables_globales)
						HabilitarBotones(2, False, False)
						respuesta = False
					Case 19

						Cl_FuncionesForms.MensajeCritico(PRespuesta.Mensaje, obj_variables_globales)
					Case 20
						Dim PorValor1 As Double = 0

						PorValor1 = Cl_FuncionesBD.GetTransaccionCampoDouble(Forma.TblTransaccion.TxtClave.Text, "IntPorValParametro1", obj_variables_globales)
						Cl_FuncionesForms.MensajeCritico("El Valor ingresado sobrepasa el " & (PorValor1 * 100) & "% como porcentaje máximo permitido", obj_variables_globales)
						Forma.TxtValorPar1.Text = Math.Round(Forma.TxtSubTotal.Text * PorValor1, DecimalesValorAdmTot)
						ProcesoGrabar(Forma.DocumentoG, Forma.TransaccionG, obj_variables_globales)
					Case 21
						Cl_FuncionesForms.MensajeCritico(PRespuesta.Mensaje, obj_variables_globales)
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
			If Forma.TransaccionG.IntActualizaConsecutivo = 0 Or (Forma.DocumentoG.IntDocumento <> NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(Forma.DocumentoG.IntDocumento, obj_variables_globales) = False) Then
				'si la factura tiene impresión entonces se puede ir a cancelar
				If Imprimir = True And Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones", obj_variables_globales) = 0 Then
					'Validación de Anulación de Puntos Colombia
					If TransaccionManejaPuntosColombia = ManejaPuntos.Resta.GetHashCode() And TerceroTienePuntosColombia Then
						CancelarPC(Forma.DocumentoG.IntDocumento, Forma.DocumentoG.IntTransaccion, Forma.DocumentoG.IntDocRef, Forma.DocumentoG.IntTranAux, Forma.DocumentoG.IntTotal, 0, 1, obj_variables_globales)
					End If
				End If
			End If
			Return respuesta
		Catch ex As Exception
			Throw ex
		End Try
	End Function

	Public Sub CalculadescuentoFinancieroTercero(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim conceptodes As String = Cl_FuncionesBD.GetEmpresaCampoString("TblConceptoPagoDFDef ", obj_variables_globales)
		Dim plazoTercero As Integer = Cl_FuncionesBD.GetTerceroCampoInteger(Forma.TblTercero.TxtClave.Text, "IntPlazo", obj_variables_globales)
		Dim fechadesfin As Date = DateAdd(DateInterval.Day, plazoTercero, Forma.DatFecha.DateTime.Date)
		Dim pordescuentoFin As Double = Cl_FuncionesBD.GetTerceroCampoDouble(Forma.TblTercero.TxtClave.Text, "IntDescuento ", obj_variables_globales)
		Dim NuevaFila As DataRow = CmdDescuentoFin.ds.Tables("TB1").NewRow

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Dim indice As Integer


		If CmdDescuentoFin.ds.Tables("TB1").Rows.Count = 0 Then
			indice = 0
		Else
			indice = CmdDescuentoFin.ds.Tables("TB1").Rows.Count
		End If
		CmdDescuentoFin.ds.Tables("TB1").Rows.Add(NuevaFila)

		CmdDescuentoFin.ds.Tables("TB1").Rows(indice)("Empresa") = EmpresaActual
		CmdDescuentoFin.ds.Tables("TB1").Rows(indice)("Fecha") = fechadesfin
		CmdDescuentoFin.ds.Tables("TB1").Rows(indice)("Transaccion") = Forma.TblTransaccion.TxtClave.Text
		CmdDescuentoFin.ds.Tables("TB1").Rows(indice)("Documento") = Forma.TxtDocumento.Text
		CmdDescuentoFin.ds.Tables("TB1").Rows(indice)("Cpto") = conceptodes
		CmdDescuentoFin.ds.Tables("TB1").Rows(indice)("DescFin") = pordescuentoFin
		CmdDescuentoFin.ds.Tables("TB1").Rows(indice)("ValorDescFin") = 0
		CmdDescuentoFin.ds.Tables("TB1").Rows(indice)("Dias") = plazoTercero

		Forma.DgrDescuento.DataSource = CmdDescuentoFin.ds.Tables("TB1")
	End Sub
	Public Sub CargarCboPedido()
		Dim StrSql As String
		Try
			StrSql = Cl_FuncionesBD.GetSqlQrySaldoPedidos(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.TblTercero.TxtClave.Text, Cl_VariablesGlobales.PedidoXBodega, Forma.TblBodega.TxtClave.Text, Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "intTransaccionPedido"))
		Catch ex As Exception
			'Si por alguna razón falla la function generica que usa ERP y happgi, entonces se usa el metodo anterior
			StrSql = "SELECT TblSaldoPedidos.IntDocumento" & vbCrLf
			StrSql += "From QrySaldoPedidos as TblSaldoPedidos" & vbCrLf
			StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			StrSql += "And StrTercero = '" & Forma.TblTercero.TxtClave.Text & "'" & vbCrLf
			If Cl_VariablesGlobales.PedidoXBodega Then
				StrSql += "And IntBodega ='" & Forma.TblBodega.TxtClave.Text & "'" & vbCrLf
			End If
			StrSql += "And IntTransaccion = '" & Cl_FuncionesBD.GetTransaccionCampoString(Forma.TblTransaccion.TxtClave.Text, "intTransaccionPedido") & "'" & vbCrLf
			StrSql += "GROUP BY TblSaldoPedidos.IntDocumento" & vbCrLf
			StrSql += "HAVING Sum(TblSaldoPedidos.IntSaldoFinal)>0" & vbCrLf
		End Try


		Cl_Funciones.CargarCombo(Forma.CboPedido, StrSql)
	End Sub

	' Proceso de enviar a la DIAN los documentos pendientes por sincronizar.

	'Public Function FacturacionE() As String
	'    Dim Strsql As String = ""
	'    Dim RespuestaProceso As String = "OK"
	'    Dim dt As DataTable = New DataTable()
	'    Dim SqlFacturacionE As Cl_EjecutarSQL = New Cl_EjecutarSQL()
	'    Dim i As Integer = 0
	'    Cl_VariablesGlobales.RutaDocumentos = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
	'    Dim RutaXml As String = Dms.ObtenerCarpeta(Cl_VariablesGlobales.RutaDocumentos, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.XmlFacturaE)
	'    Dim RutaPdf As String = Dms.ObtenerCarpeta(Cl_VariablesGlobales.RutaDocumentos, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento)
	'    Dim creacion As String = ""
	'    Dim DocTipo As Integer
	'    Dim respuesta As Object = New Object

	'    If Forma.TransaccionG.IntFactura = 1 And Forma.TransaccionG.IntRevCartera = 0 Then
	'        'Tipo Factura
	'        DocTipo = 1
	'    ElseIf Forma.TransaccionG.IntFactura = 1 And Forma.TransaccionG.IntRevCartera = 1 Then
	'        'Tipo Nota Credito
	'        DocTipo = 2
	'    End If

	'    Strsql = "select * from TblDocumentos" & vbCrLf
	'    Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
	'    Strsql += "And inttransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
	'    Strsql += "And IntFacturaEEstado < 2" & vbCrLf

	'    dt = SqlFacturacionE.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

	'    If dt.Rows.Count > 0 Then
	'        For i = 0 To dt.Rows.Count - 1
	'            Try
	'                Select Case DocTipo
	'                    Case 1
	'                        respuesta = HGInetFacturaE.FacturaXML.CrearDocumento(Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.IdAplicativo, dt.Rows(i)("inttransaccion"), dt.Rows(i)("intdocumento"), RutaXml, True)
	'                    Case 2
	'                        respuesta = HGInetFacturaE.NotaCreditoXML.CrearDocumento(Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.IdAplicativo, dt.Rows(i)("inttransaccion"), dt.Rows(i)("intdocumento"), RutaXml, True)
	'                End Select

	'                If respuesta.CUFE <> "" Or DocTipo <> 1 Then

	'                    Forma.DocumentoG.IntDocumento = dt.Rows(i)("intdocumento")

	'                    If dt.Rows(i)("StrFacturaEGuid").ToString() = "" Or dt.Rows(i)("StrFacturaEGuid").ToString() = "0" Then
	'                        Forma.DocumentoG.StrFacturaEGuid = Guid.NewGuid().ToString()
	'                    Else
	'                        Forma.DocumentoG.StrFacturaEGuid = dt.Rows(i)("StrFacturaEGuid").ToString()
	'                    End If

	'                    'Actualiza el estado de la factura electronica
	'                    Strsql = "Update TblDocumentos" & vbCrLf
	'                    Strsql += "Set IntFacturaEEstado = 1" & vbCrLf
	'                    Strsql += ", StrFacturaECufe = '" & respuesta.CUFE & "'" & vbCrLf
	'                    Strsql += ", StrFacturaEGuid = '" & Forma.DocumentoG.StrFacturaEGuid & "'" & vbCrLf
	'                    Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
	'                    Strsql += "And inttransaccion = '" & dt.Rows(i)("inttransaccion") & "'" & vbCrLf
	'                    Strsql += "And intdocumento = " & dt.Rows(i)("intdocumento") & vbCrLf
	'                    creacion = Cl_Funciones.EjecutaInstruccion(Strsql, 1)

	'                    ''Envio de PDF al tercero
	'                    'Forma.Informe.ImprimeDocumentoParaEnvio(IntFormato, Cl_FuncionesGenerales.GetSqlDoc(Forma.DocumentoG, Forma.TransaccionG, IntFormato), Cl_FuncionesGenerales.GetSqlDetalleDoc(Forma.DocumentoG, Forma.TransaccionG, "", Agrupa(0)), Cl_FuncionesGenerales.GetSqlAnexoDoc(0, IntFormato, Forma.DocumentoG, Forma.TransaccionG), Reporte(0), 1, 4, Forma.DocumentoG.StrTercero, Forma.TransaccionG.IntIdTransaccion, Forma.DocumentoG.IntDocumento)

	'                    'Genera el informe en PDF
	'                    Forma.Informe.ImprimeDocumentoSubReporte1(Cl_FuncionesGenerales.GetSqlDoc(Forma.DocumentoG, Forma.TransaccionG, IntFormato), Cl_FuncionesGenerales.GetSqlDetalleDoc(Forma.DocumentoG, Forma.TransaccionG, "", Agrupa(0)), Cl_FuncionesGenerales.GetSqlAnexoDoc(0, IntFormato, Forma.DocumentoG, Forma.TransaccionG, Forma), Reporte(0), SubReporteDetalleDoc(0), SubReporteAnexo(0), ImprimeAnexo(0), 2, dt.Rows(i)("intdocumento"), IntFormato, New ArrayList(), Forma.TblTransaccion.TxtClave.Text)

	'                    If creacion = "OK" Then

	'                        Dim objeto As HGInetFacturaE.HGInetWSFacturaE.TblFacturaE = New HGInetFacturaE.HGInetWSFacturaE.TblFacturaE()
	'                        CrearTblFacturaE(objeto, dt, i)
	'                        If DocTipo = 1 Then
	'                            objeto.StrCufe = respuesta.CUFE.ToString()
	'                        Else
	'                            objeto.StrCufe = "Sin CUFE"
	'                        End If

	'                        objeto.StrArchivoXml = respuesta.RutaXml
	'                        objeto.StrArchivoPdf = RutaPdf & "\" & dt.Rows(i)("inttransaccion") & "-" & dt.Rows(i)("intdocumento") & ".pdf"

	'                        Dim ListObjeto As List(Of HGInetFacturaE.HGInetWSFacturaE.TblFacturaE) = New List(Of HGInetFacturaE.HGInetWSFacturaE.TblFacturaE)
	'                        Dim ListResultado As List(Of HGInetFacturaE.HGInetWSFacturaE.TblFacturaE) = New List(Of HGInetFacturaE.HGInetWSFacturaE.TblFacturaE)

	'                        ListObjeto.Add(objeto)

	'                        ListResultado = HGInetFacturaE.Servicios.Ctl_WcfFacturaE.Enviar(ListObjeto)


	'                        'Actualiza el estado de la factura electronica indicando que ya esta sincronizado.
	'                        Strsql = "Update TblDocumentos" & vbCrLf
	'                        Strsql += "Set IntFacturaEEstado = 2" & vbCrLf
	'                        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
	'                        Strsql += "And inttransaccion = '" & dt.Rows(i)("inttransaccion") & "'" & vbCrLf
	'                        Strsql += "And intdocumento = " & dt.Rows(i)("intdocumento") & vbCrLf
	'                        creacion = Cl_Funciones.EjecutaInstruccion(Strsql, 1)

	'                    End If
	'                End If
	'            Catch ex As Exception
	'                MessageBox.Show(ex.Message)
	'                RespuestaProceso = "Error"
	'            End Try

	'        Next
	'    Else
	'        Return "sindatos"
	'    End If
	'    Return RespuestaProceso
	'End Function

	' Converte la información del documento en TblFacturaE

	'Private Sub CrearTblFacturaE(ByRef objeto As HGInetFacturaE.HGInetWSFacturaE.TblFacturaE, ByVal dt As DataTable, ByVal row As Integer)
	'    objeto.DatFechaDoc = dt.Rows(row)("DatFecha")
	'    objeto.DatFechaVencDoc = dt.Rows(row)("DatVencimiento")
	'    objeto.DatResolucionFechaFin = Forma.TransaccionG.DatFechaResol
	'    objeto.DatResolucionFechaIni = Forma.TransaccionG.DatFechaIniResol
	'    objeto.Guid = New Guid(Forma.DocumentoG.StrFacturaEGuid)
	'    objeto.IntAdquirienteRecibo = 0
	'    objeto.IntEmpresa = Cl_VariablesGlobales.EmpresaActual
	'    objeto.IntFacturaEEstado = 1
	'    objeto.IntNumero = dt.Rows(row)("IntDocumento")
	'    objeto.StrResolucionNum = Forma.TransaccionG.StrNumResolucion
	'    objeto.IntSubTotal = dt.Rows(row)("IntSubtotal")
	'    objeto.IntTerceroDv = Cl_FuncionesBD.GetTerceroCampoInteger(dt.Rows(row)("StrTercero"), "IntDv")
	'    objeto.IntVlrDescuento = dt.Rows(row)("IntDDescuento")
	'    objeto.IntVlrImpuesto1 = dt.Rows(row)("IntVrImpuesto1")
	'    objeto.IntVlrImpuesto2 = 0
	'    objeto.IntVlrImpuesto3 = 0
	'    objeto.IntVlrIva = dt.Rows(row)("IntIva")
	'    objeto.IntVlrTotal = dt.Rows(row)("IntTotal")
	'    objeto.StrAdquirienteMvoRechazo = ""
	'    objeto.StrCompania = Cl_VariablesGlobales.Compania
	'    objeto.StrDianClaveAmbiente = Forma.TransaccionG.StrClaveAmbienteDIAN
	'    objeto.StrDianClaveTecnica = Forma.TransaccionG.StrClaveTecnicaDIAN
	'    objeto.StrDianId = Forma.TransaccionG.StrIdentificadorDIAN
	'    objeto.StrDianPin = Forma.TransaccionG.StrPinDIAN
	'    objeto.StrDianRutaServicio = Forma.TransaccionG.StrRutaServicioDian
	'    objeto.StrEmpresaNit = Cl_VariablesGlobales.IdNitEmpresa
	'    objeto.StrImpuesto1 = "01"
	'    objeto.StrImpuesto2 = "02"
	'    objeto.StrImpuesto3 = "03"
	'    objeto.StrMensajeProceso = ""
	'    Try
	'        objeto.StrObservaciones = dt.Rows(row)("StrObservaciones")
	'    Catch ex As Exception
	'        objeto.StrObservaciones = ""
	'    End Try

	'    objeto.StrServerPdf = ""
	'    objeto.StrServerXml = ""
	'    objeto.StrTerceroIdentificacion = dt.Rows(row)("StrTercero")
	'    objeto.StrTerceroNombre = Cl_FuncionesBD.GetTerceroCampoString(dt.Rows(row)("StrTercero"), "StrNombre")
	'    objeto.StrTerceroTipoId = Cl_FuncionesBD.GetTerceroCampoString(dt.Rows(row)("StrTercero"), "StrTipoId")
	'    objeto.StrTransaccion = Forma.TransaccionG.IntIdTransaccion
	'    objeto.StrPrefijo = Forma.TransaccionG.StrPrefijo
	'    objeto.StrTerceroEmail = Cl_FuncionesBD.GetTerceroCampoString(dt.Rows(row)("StrTercero"), "StrMailFE")
	'    objeto.StrFacturadorIdentificacion = Cl_VariablesGlobales.IdNitEmpresa
	'    objeto.StrFacturadorNombre = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")
	'    objeto.StrFacturadorTelefono = Cl_FuncionesBD.GetEmpresaCampoString("StrTelefono")
	'    objeto.StrFacturadorEmail = Cl_FuncionesBD.GetEmpresaCampoString("StrMail")

	'    If Forma.TransaccionG.IntFactura = 1 And Forma.TransaccionG.IntRevCartera = 0 Then
	'        'Tipo Factura
	'        objeto.IntDocTipo = 1
	'    ElseIf Forma.TransaccionG.IntFactura = 1 And Forma.TransaccionG.IntRevCartera = 1 Then
	'        'Tipo Nota Credito
	'        objeto.IntDocTipo = 2
	'    End If

	'End Sub
	Public Sub RecalCularCostoItems()
		Dim Strsql As String = ""
		Dim Strsql2 As String = ""
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()
		Dim dt1 As DataTable = New DataTable()
		Dim j As Integer
		Dim PTransaccion As TblTransacciones = Nothing
		Dim PDocumentos As TblDocumentos = Nothing
		Dim Periodo As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim agnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoFinal As Integer
		Dim FechaFinal As Date

		Try
			''realiza el proceso de validar en que documentos tiene que cambiar el valor unitario para luego grabar el documento
			Strsql = "select TblDetalleDocumentos.IntTransaccion as Transaccion" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntDocumento as Documento" & vbCrLf
			Strsql += " FROM QryDetalleDocumentosCosto as TblDetalleDocumentos " & vbCrLf
			Strsql += " INNER Join TblDocumentos ON  TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa
                        And  TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
			Strsql += " INNER Join TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And  TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
			Strsql += " INNER Join TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto " & vbCrLf
			Strsql += " Inner Join TblDetalleDocumentos detalle On TblDetalleDocumentos.IntEmpresa = detalle.IntEmpresa And  TblDetalleDocumentos.IntTransaccion = detalle.IntTransaccion
                        And  TblDetalleDocumentos.IntDocumento = detalle.IntDocumento " & vbCrLf
			Strsql += " And TblDetalleDocumentos.StrProducto = detalle.StrProducto And TblDetalleDocumentos.StrLote = detalle.StrLote " & vbCrLf
			Strsql += " Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += " And TblProductos.IntKardex = 1 " & vbCrLf
			Strsql += " And TblProductos.StrIdProducto <> '0' " & vbCrLf
			Strsql += "And StrIdProducto " & vbCrLf
			Strsql += "In (Select StrProducto " & vbCrLf
			Strsql += "From tbldetalleDocumentos " & vbCrLf
			Strsql += "Where tbldetalleDocumentos.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblDetalleDocumentos.IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			Strsql += " And TblDetalleDocumentos.IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
			Strsql += ")" & vbCrLf
			Strsql += "And TblDocumentos.DatFecha >= '" & Forma.DatFecha.EditValue & "'" & vbCrLf
			Strsql += " And TblTransacciones.IntCambiaVrUnitario = 1 " & vbCrLf
			Strsql += "group by " & vbCrLf
			Strsql += "TblDetalleDocumentos.IntTransaccion" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntDocumento" & vbCrLf

			dt1 = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			For j = 0 To dt1.Rows.Count - 1
				Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando cambio de valor unitario ... " & vbCrLf & "de " & j + 1 & " a " & dt1.Rows.Count
				Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

				Strsql2 = " update detalle set detalle.IntValorUnitario=TblDetalleDocumentos.IntValorUnitarioW " & vbCrLf
				Strsql2 += " From QryDetalleDocumentosCosto As TblDetalleDocumentos " & vbCrLf
				Strsql2 += "Inner join TblDetalleDocumentos detalle On TblDetalleDocumentos.IntEmpresa = detalle.IntEmpresa  " & vbCrLf
				Strsql2 += "And  TblDetalleDocumentos.IntTransaccion = detalle.IntTransaccion And  TblDetalleDocumentos.IntDocumento = detalle.IntDocumento " & vbCrLf
				Strsql2 += " And TblDetalleDocumentos.StrProducto = detalle.StrProducto And TblDetalleDocumentos.StrLote = detalle.StrLote " & vbCrLf
				Strsql2 += "Where TblDetalleDocumentos.IntEmpresa = 1 " & vbCrLf
				Strsql2 += "And TblDetalleDocumentos.StrProducto <> '0' " & vbCrLf
				Strsql2 += " And TblDetalleDocumentos.IntTransaccion = '" & dt1.Rows(j)("Transaccion") & "'" & vbCrLf
				Strsql2 += "And TblDetalleDocumentos.IntDocumento = " & dt1.Rows(j)("Documento") & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql2, 0)
				'carga el detalle del documento
				LeerProductos(dt1.Rows(j)("Transaccion"), dt1.Rows(j)("Documento"), False)
				'actualiza los valores con los campos que cambiaron
				Forma.ActualizaDetalleDoc()
				'obtiene los datos de la transaccion y documentos
				Cl_FuncionesBD.GetTblTransaccion_TblDocumento(PTransaccion, PDocumentos, dt1.Rows(j)("Transaccion"), dt1.Rows(j)("Documento"))
				'se envia para el recalculo y procesos 
				Cl_FuncionesGenerales.GrabarProcesosDocumento(PDocumentos, PTransaccion, 0, 0, False, True, True, False, 0)
			Next
			''realiza el proceso de validar en que documentos debe grabar el documento
			Strsql = "select TblDetalleDocumentos.IntTransaccion as Transaccion" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntDocumento as Documento" & vbCrLf
			Strsql += " FROM QryDetalleDocumentosCosto as TblDetalleDocumentos " & vbCrLf
			Strsql += " INNER Join TblDocumentos ON  TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa
                        And  TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
			Strsql += " INNER Join TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And  TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
			Strsql += " INNER Join TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto " & vbCrLf
			Strsql += " Inner Join TblDetalleDocumentos detalle On TblDetalleDocumentos.IntEmpresa = detalle.IntEmpresa And  TblDetalleDocumentos.IntTransaccion = detalle.IntTransaccion
                        And  TblDetalleDocumentos.IntDocumento = detalle.IntDocumento " & vbCrLf
			Strsql += " And TblDetalleDocumentos.StrProducto = detalle.StrProducto And TblDetalleDocumentos.StrLote = detalle.StrLote " & vbCrLf
			Strsql += " Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += " And TblProductos.IntKardex = 1 " & vbCrLf
			Strsql += " And TblProductos.StrIdProducto <> '0' " & vbCrLf
			Strsql += "And StrIdProducto " & vbCrLf
			Strsql += "In (Select StrProducto " & vbCrLf
			Strsql += "From tbldetalleDocumentos " & vbCrLf
			Strsql += "Where tbldetalleDocumentos.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblDetalleDocumentos.IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			Strsql += " And TblDetalleDocumentos.IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
			Strsql += ")" & vbCrLf
			Strsql += "And TblDocumentos.DatFecha >= '" & Forma.DatFecha.EditValue & "'" & vbCrLf
			Strsql += " And TblTransacciones.IntRegrabaDoc = 1  " & vbCrLf
			Strsql += "group by " & vbCrLf
			Strsql += "TblDetalleDocumentos.IntTransaccion" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntDocumento" & vbCrLf

			dt1 = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			For j = 0 To dt1.Rows.Count - 1
				Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Regrabando documentos ... " & vbCrLf & "de " & j + 1 & " a " & dt1.Rows.Count
				Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

				'obtiene los datos de la transaccion y documentos
				Cl_FuncionesBD.GetTblTransaccion_TblDocumento(PTransaccion, PDocumentos, dt1.Rows(j)("Transaccion"), dt1.Rows(j)("Documento"))
				'se asigna a la variable global el perido de documento a regrabar.
				Cl_VariablesGlobales.PeriodoActual = PDocumentos.IntPeriodo
				Cl_VariablesGlobales.AgnoActual = PDocumentos.IntAno
				'se envia para el recalculo y procesos 
				Cl_FuncionesGenerales.GrabarProcesosDocumento(PDocumentos, PTransaccion, 0, 0, False, True, True, False, 0)

			Next

			Try
				Strsql = "select Max(TBlDocumentos.Intperiodo) as Periodo" & vbCrLf
				Strsql += " FROM QryDetalleDocumentosCosto as TblDetalleDocumentos " & vbCrLf
				Strsql += " INNER Join TblDocumentos ON  TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa
                        And  TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
				Strsql += " INNER Join TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And  TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
				Strsql += " INNER Join TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto " & vbCrLf
				Strsql += " Inner Join TblDetalleDocumentos detalle On TblDetalleDocumentos.IntEmpresa = detalle.IntEmpresa And  TblDetalleDocumentos.IntTransaccion = detalle.IntTransaccion
                        And  TblDetalleDocumentos.IntDocumento = detalle.IntDocumento " & vbCrLf
				Strsql += " And TblDetalleDocumentos.StrProducto = detalle.StrProducto And TblDetalleDocumentos.StrLote = detalle.StrLote " & vbCrLf
				Strsql += " Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += " And TblProductos.IntKardex = 1 " & vbCrLf
				Strsql += " And TblProductos.StrIdProducto <> '0' " & vbCrLf
				Strsql += "And StrIdProducto " & vbCrLf
				Strsql += "In (Select StrProducto " & vbCrLf
				Strsql += "From tbldetalleDocumentos " & vbCrLf
				Strsql += "Where tbldetalleDocumentos.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And TblDetalleDocumentos.IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
				Strsql += " And TblDetalleDocumentos.IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
				Strsql += ")" & vbCrLf
				Strsql += "And TblDocumentos.DatFecha >= '" & Forma.DatFecha.EditValue & "'" & vbCrLf
				Strsql += "And TblDocumentos.DatFecha >= '" & Forma.DatFecha.EditValue & "'" & vbCrLf
				PeriodoFinal = Cl_VariablesGlobales.RetornaSql(Strsql)
				For j = Periodo To PeriodoFinal
					Cl_VariablesGlobales.BarraProgresoMensaje1 = ""
					Cl_VariablesGlobales.BarraProgresoMensaje2 = "Periodo " & j & " de " & Cl_VariablesGlobales.AgnoActual
					FechaFinal = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, j, "DatFechaInicial")

					Dim procesoInv As New CL_FuncionesInv()
					procesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, j, "0", 0, 1, 1, 0, FechaFinal, "0", 0, 0, True)


				Next j
			Catch ex As Exception

			End Try
			'se asigna nuevamente a la variable global el periodo y año donde inicio el porceso
			Cl_VariablesGlobales.PeriodoActual = Periodo
			Cl_VariablesGlobales.AgnoActual = agnoActual
			'carga nuevamente el detalle del documento original.
			LeerProductos(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, False)
			Cl_FuncionesForms.MensajeInforma("Proceso terminado, recuerde realizar el proceso de interfaz.")
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub

	Public Function SqlFacturaE() As String
		Dim StrSql As String = String.Empty
		Try

			StrSql = "Select TblFacturaE.IntEmpresa as Empresa" & vbCrLf
			StrSql += ",TblFacturaE.IntEnviar as Enviar" & vbCrLf
			StrSql += ",TblFacturaE.IntTransaccion as Transaccion" & vbCrLf
			StrSql += ",TblFacturaE.IntDocumento as Documento" & vbCrLf
			StrSql += ",TblDocumentos.DatFecha as Fecha_Doc" & vbCrLf
			StrSql += ",TblTerceros.StrIdTercero as IdentificacionAdquiriente" & vbCrLf
			StrSql += ",TblTerceros.strNombre as NombreAdquiriente" & vbCrLf
			StrSql += ",TblDocumentos.IntNeto as Valor" & vbCrLf
			StrSql += ",TblFacturaE.Strmensaje as Mensaje" & vbCrLf
			StrSql += ",TblFacturaE.IdSeguridad as IdSeguridad" & vbCrLf
			StrSql += ",TblFacturaE.StrRutaPDF as RutaPDF" & vbCrLf
			StrSql += "From TblFacturaE" & vbCrLf
			StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa AND TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion AND TblDocumentos.IntDocumento = TblFacturaE.IntDocumento" & vbCrLf
			StrSql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			StrSql += "WHERE TblFacturaE.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And TblFacturaE.IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And TblFacturaE.IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
			StrSql += "And (TblFacturaE.IntProceso <= 2 or TblFacturaE.IntProceso = 92 or TblFacturaE.IntProceso = 93 or TblFacturaE.IntProceso = 94)" & vbCrLf
			StrSql += "And TblFacturaE.IntEstado = 0" & vbCrLf
			StrSql += "Order By TblFacturaE.IntDocumento Desc"

		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try

		Return StrSql

	End Function



	Public Function ErrorFacturaE() As String
		Dim StrSql As String = String.Empty
		Try

			StrSql = "Select " & vbCrLf
			StrSql += " TblFacturaE.Strmensaje as Mensaje" & vbCrLf
			StrSql += "From TblFacturaE" & vbCrLf
			StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa AND TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion AND TblDocumentos.IntDocumento = TblFacturaE.IntDocumento" & vbCrLf
			StrSql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			StrSql += "WHERE TblFacturaE.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And TblFacturaE.IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And TblFacturaE.IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf

		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try

		Return Cl_VariablesGlobales.RetornaSql(StrSql, True)

	End Function

	Public Function SqlDetalleDoc(ByVal Ptransaccion As String, ByVal Pdocumento As Long, Optional ByVal BoolColumnaAdicional As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim StrSql As String
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		StrSql = "select IntEmpresa as Empresa" & vbCrLf
		StrSql += ",IntTransaccion as Transaccion" & vbCrLf
		StrSql += ",IntDocumento as Documento" & vbCrLf
		StrSql += ",StrProducto as Producto" & vbCrLf
		StrSql += ",TblProductos.StrDescripcion as Descripcion" & vbCrLf
		Select Case Forma.TransaccionG.IntCampoProdDet
			Case 1
				StrSql += ",TblProductos.StrParam3 as CampoProd" & vbCrLf
			Case 2
				StrSql += ",TblProductos.IntPrecio1 as CampoProd" & vbCrLf
			Case Else
				StrSql += ",'0' as CampoProd" & vbCrLf

		End Select

		StrSql += ",TblDetalleDocumentos.StrDescripcion1 as Detalle" & vbCrLf
		StrSql += ",IntGratis as Gratis" & vbCrLf
		StrSql += ",IntRegistroTransporte as Remesa" & vbCrLf
		StrSql += ",IntBodega as Bodega" & vbCrLf
		StrSql += ",StrLote as Lote" & vbCrLf
		StrSql += ",StrActivoFijo as ActivoFijo" & vbCrLf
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
		StrSql += ",IntValorImpPlastico as ImptoPlastico" & vbCrLf
		StrSql += ",IntVrImpuesto2 as VrImpuesto2" & vbCrLf

		If BoolColumnaAdicional Then
			StrSql += ",0.0  as CantidadDoc" & vbCrLf
		End If
		StrSql += "From TblDetalleDocumentos " & vbCrLf
		StrSql += "INNER JOIN TblProductos On TblDetalleDocumentos.strProducto = TblProductos.StrIdProducto " & vbCrLf
		StrSql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
		StrSql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
		StrSql += "And IntDocumento = " & Pdocumento & vbCrLf
		StrSql += "order by IntId" & vbCrLf

		Return StrSql
	End Function

	Public Sub ActualizaDocumentosAnexos(ByVal Ptransaccion As String, ByVal Pdocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			Dim StrSql As String = ""
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			StrSql = "INSERT INTO [dbo].[TblDocumentosAnexos]   ([IntEmpresa] ,[IntTransaccion] ,[IntDocumento] ,[StrArchivo] ,[StrDescripcion] ) " & vbCrLf
			StrSql += "select IntEmpresa as Empresa" & vbCrLf
			StrSql += ", '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "," & Forma.TxtDocumento.Text & vbCrLf
			StrSql += ",StrArchivo , StrDescripcion " & vbCrLf
			StrSql += " From TblDocumentosAnexos " & vbCrLf
			StrSql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
			StrSql += "And IntDocumento = " & Pdocumento & vbCrLf

			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Sub ValidacionCreacionCaso(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim CasoAuto As Boolean = Cl_VariablesGlobales.CasoAuto

		If Not IsNothing(obj_variables_globales) Then
			CasoAuto = obj_variables_globales.CasoAuto
		End If

		If Forma.TransaccionG.IntCasos = 1 Then
			'se valida si la generacion del caso es automatica
			If CasoAuto Then

				Dim fechaproyec As Date
				If GbytDiasProducto Then
					fechaproyec = Forma.DatFecha1.EditValue
				Else
					fechaproyec = Nothing
				End If
				If Cl_FuncionesGenerales.CrearCasoDocumento(Forma.Observaciones.Text, Forma.TblTercero.TxtClave.Text, Forma.TblTipoEvento.TxtClave.Text, Forma.TblReferencia.TxtClave.Text, Forma.TblTercero.CboDatos.Text, Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, Forma.CboEnvio.EditValue, Forma.Solucion.Text, fechaproyec, obj_variables_globales) = "OK" Then
					LeerEvento(True)
				End If
			End If


		End If
	End Sub

	Public Sub ActualizadetalleCompraElectronica()
		Try
			Dim strSQL As String
			strSQL = "update TblDetalleDocumentos set TblDetalleDocumentos.StrProducto =  t.StrProducto 
                        from TblDetalleDocumentos
                        INNER JOIN TblProductosTercero t on  TblDetalleDocumentos.StrSerie2= t.StrRefTercero and t.StrTercero = '" & Forma.TblTercero.TxtClave.Text & "'" & vbCrLf
			strSQL += "Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			strSQL += "And TblDetalleDocumentos.IntTransaccion = '" & Forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			strSQL += "And TblDetalleDocumentos.IntDocumento = " & Forma.TxtDocumento.Text & vbCrLf
			Cl_Funciones.EjecutaInstruccion(strSQL, 1)
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Sub insertarDetalleBalanza(ByVal PstrCodigoEanDoc As String)
		Try
			Dim strSQL As String

			strSQL = "Select Count(*) FROM TblDetalleDocumentos" & vbCrLf
			strSQL += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			strSQL += "And IntBodega = '" & Forma.TblBodega.TxtClave.Text & "'" & vbCrLf
			strSQL += " And StrSerie3 = '" & PstrCodigoEanDoc & "'" & vbCrLf
			strSQL += " And DatFecha1 = '" & Date.Now.Date & "'" & vbCrLf
			Dim Registros As Integer = Cl_VariablesGlobales.RetornaSql(strSQL)


			If Registros > 0 Then
				'se valida si el ticket ya fue descargado, buscando la cantidad de registros 
				If MsgBox("Ya este Ticket fue facturado, desea Volver a facturar", vbYesNo) = vbYes Then
					Cl_FuncionesDoc.insertarDetalleBalanzaProceso(PstrCodigoEanDoc, Forma.TblBodega.TxtClave.Text, Forma.TblTransaccion.TxtClave.Text, CLng(Forma.TxtDocumento.Text), Forma.TblTercero.TxtClave.Text, Forma.TblDependencia1.TxtClave.Text, Forma.TxtDescuento.EditValue)
					ActualizaVistaDocumento()
				Else
					LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, True)
					Exit Sub
				End If
			Else
				Cl_FuncionesDoc.insertarDetalleBalanzaProceso(PstrCodigoEanDoc, Forma.TblBodega.TxtClave.Text, Forma.TblTransaccion.TxtClave.Text, CLng(Forma.TxtDocumento.Text), Forma.TblTercero.TxtClave.Text, Forma.TblDependencia1.TxtClave.Text, Forma.TxtPorDescuento1.EditValue)
				ActualizaVistaDocumento()
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Sub ActualizaVistaDocumento()
		Try
			LoadObjetos(Forma.DocumentoG, Forma.TransaccionG)
			ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, PProductoAnt, Forma.DocumentoG, Forma.TransaccionG, Forma.CambioValor, BolExiste, Forma.RgTotalesManual.EditValue, CmdDet, CmdCuotas, False, IntFormato, Me, Forma.TransaccionFacturaE))
			LeerDocumento(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.EditValue, True)
		Catch ex As Exception

		End Try
	End Sub
	Sub MuestraCamposParametros()
		Dim PProducto As String = ""

		Try
			PProducto = Forma.DgrDetalle.GridView1.GetRowCellValue(Forma.DgrDetalle.GridView1.FocusedRowHandle, "Producto")
		Catch ex As Exception

		End Try

		Forma.LblDato1A.Visible = True
		Forma.LblDato2A.Visible = True
		Forma.LblDato3a.Visible = True

		Select Case Cl_VariablesGlobales.Label1Doc
			Case 0
				Forma.LblDato1A.Visible = False
			Case 1, 2, 3
				Forma.LblDato1A.Text = Cl_FuncionesBD.GetProductoParametro(PProducto, Cl_VariablesGlobales.Label1Doc)
			Case 6
				Forma.LblDato1A.Text = Cl_FuncionesBD.GetProdParam1CampoString(Cl_FuncionesBD.GetProductoCampoString(PProducto, "StrPParametro1"), "StrDescripcion")
		End Select

		Select Case Cl_VariablesGlobales.Label2Doc
			Case 0
				Forma.LblDato2A.Visible = False
			Case 1, 2, 3
				Forma.LblDato2A.Text = Cl_FuncionesBD.GetProductoParametro(PProducto, Cl_VariablesGlobales.Label2Doc)
			Case 6
				Forma.LblDato2A.Text = Cl_FuncionesBD.GetProdParam1CampoString(Cl_FuncionesBD.GetProductoCampoString(PProducto, "StrPParametro1"), "StrDescripcion")
		End Select

		Select Case Cl_VariablesGlobales.Label3Doc
			Case 0
				Forma.LblDato3a.Visible = False
			Case 1, 2, 3
				Forma.LblDato3a.Text = Cl_FuncionesBD.GetProductoParametro(PProducto, Cl_VariablesGlobales.Label3Doc)
			Case 6
				Forma.LblDato3a.Text = Cl_FuncionesBD.GetProdParam1CampoString(Cl_FuncionesBD.GetProductoCampoString(PProducto, "StrPParametro1"), "StrDescripcion")
		End Select
	End Sub

	Public Sub ActivaDetProduccion(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Vactivar

		Forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "102117")
		If CBool(Forma.Permisos.Editar.Tag) = True Then
			Vactivar = True
		Else
			Vactivar = False
		End If

		If Cl_FuncionesBD.GetDocumentoCampoInteger(Forma.TblTransaccion.TxtClave.Text, Forma.TxtDocumento.Text, "Impresiones", obj_variables_globales) > 0 Then
			Vactivar = False
		End If

		If CBool(Forma.Permisos.Gestion.Tag) = True Then
			Vactivar = True
		End If

		Forma.DgrDetalle.Enabled = Vactivar
	End Sub
End Class
