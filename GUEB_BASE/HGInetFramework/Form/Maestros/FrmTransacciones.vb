Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports VB = Microsoft.VisualBasic
Imports LibreriaGlobalHGInet.HgiNet.Controladores
Imports LibreriaGlobalHGInet.Peticiones

Public Class FrmTransacciones
	Inherits DevExpress.XtraEditors.XtraForm
#Region "Variables Básicas"
	''' <summary>
	''' Comando con dataset
	''' </summary>
	''' <remarks></remarks>
	Public CMD As Cl_EjecutarSQL
	Public CMDParInterfaz As Cl_EjecutarSQL
	Public CMDImpuestos As Cl_EjecutarSQL
	Public CMDFormatos As Cl_EjecutarSQL
	Public CMDResTiposTercero As Cl_EjecutarSQL
	Public CMDResEstado As Cl_EjecutarSQL
	Dim tipocarteraCXC As Byte = Cl_FuncionesBD.GetEmpresaCampoByte("IntCalculaCartera")
	Dim TipoCarteraCXP As Byte = Cl_FuncionesBD.GetEmpresaCampoByte("IntFormaCarteraCXP")

	''' <summary>
	''' Sql de la Maestra
	''' </summary>
	''' <remarks></remarks>
	Dim Sql1 As String

	''' <summary>
	''' Binding Source
	''' </summary>
	''' <remarks></remarks>
	Public LECTOR As BindingSource

	''' <summary>
	''' Nombre del Informe 
	''' </summary>
	''' <remarks></remarks>

	Dim RepValor As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Dim RepNaturaleza As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Dim RepTipoRestriccion As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Dim RepDocumento As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Dim RepTercero As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Dim RepAgrupar As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Dim RepBase As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Dim RepDetalle1 As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Dim RepCCosto As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Dim LokRegimen As HgiLoockup
	Dim LokTipoPersona As New HgiLoockup
	Dim FuncionesForms As New Cl_FuncionesForms(Me)


#End Region

#Region "Eventos Básicos que se deben implementar"

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		ChkManSerie1.Text = Cl_VariablesGlobales.Serie1
		ChkManSerie2.Text = Cl_VariablesGlobales.Serie2
		ChkManSerie3.Text = Cl_VariablesGlobales.Serie3
		ChkManParametro1.Text = Cl_VariablesGlobales.DocParametro1
		ChkManParam1Pago.Text = Cl_VariablesGlobales.DocParametro1
		LokRegimen = New HgiLoockup
		LokRegimen = Cl_Funciones.GetHgiLookup("TblRegimenTrib", 2)

		LokTipoPersona = New HgiLoockup
		LokTipoPersona = Cl_Funciones.GetHgiLookup("TipoPersona", 2)
		'LokTipoPersona1.View.Columns(0).Width = 3000

		'muestra el campo de Manejo Pedido segun el aplicativo
		Select Case Cl_VariablesGlobales.IdAplicativo
			Case 1
				ChkPedido.Enabled = True
			Case 4
				ChkPedido.Enabled = False

		End Select

		If ChkCasos.Checked = True Then
			ChkEditAlertaCasos.Enabled = True
		Else
			ChkEditAlertaCasos.Enabled = False
		End If

		EnlazarDatos()
		If Cl_FuncionesBD.GetTransaccionCampoInteger(HgiText1.Text, "IntCxC") = 1 Then
			ValidaTipoCarteraCXC()
		End If
		If Cl_FuncionesBD.GetTransaccionCampoInteger(HgiText1.Text, "IntCxC") = 1 Then
			ValidaTipoCarteraCXP()
		End If
		If ChkReversaCartera.Checked Then
			TblConceptoPago.Visible = True
			TblTipoCarteraDiferencia.Visible = True
		Else
			TblConceptoPago.Visible = False
			TblTipoCarteraDiferencia.Visible = False
		End If

		If ChkPtoVenta.Checked = True Then
			ChkCreaEncabezado.Enabled = True
		Else
			ChkCreaEncabezado.Enabled = False
		End If

		'709935 - Si es edicion estandar no deberia mostrar esta informacion
		If Cl_VariablesGlobales.IdEdicion = 2 Then
			ChkUbicacion.Enabled = False
		End If

		If Cl_VariablesGlobales.IdAplicativo = 4 Then
			ChkVendedorCaja.Visible = True
		End If

		ChkLotexVencimiento.Enabled = ChkLote.Checked

		GbControlDias.Visible = Cl_FuncionesBD.GetEmpresaCampoBoolean("IntDiasPorTransaccion")

		'Activar opciones de barra
		Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
		ChkFechas_CheckedChanged(ChkFechas, Nothing)
		ChkValor1_CheckedChanged(ChkValor1, Nothing)
		ChkValor2_CheckedChanged(ChkValor2, Nothing)
		ChkValor3_CheckedChanged(ChkValor3, Nothing)
		ChkValor4_CheckedChanged(ChkValor4, Nothing)
		ChkEnsamble_CheckedChanged(ChkEnsamble, Nothing)
		HgiNavegar1.Iniciar()

	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()

		Me.Text = "Maestro de Transacciones"
		Sql1 += "SELECT" & vbCrLf

		Sql1 += "IntEmpresa as Empresa" & vbCrLf
		Sql1 += ",IntIdTransaccion as Codigo" & vbCrLf
		Sql1 += ",StrDescripcion as Descripcion" & vbCrLf
		'SQL += "IntConsecutivo as Consecutivo" & vbCrLf
		Sql1 += ",IntTipoCosteo as Costeo" & vbCrLf
		Sql1 += ",IntPrecioUnitario as PrecioUnitario" & vbCrLf
		Sql1 += ",IntOrigenPrecioUnitario as OrigenPrecioUnitario" & vbCrLf

		'
		SetGeneral(1)
		SetCartera(1)
		SetDocumentos(1)
		SetPedidos(1)
		SetProduccion(1)
		SetDIAN(1)
		SetParametros(1)
		SetInventario(1)
		SetPagos(1)
		SetContabilidad(1)
		SetImpuestos(1)
		SetMovil(1)

		'
		'Where
		'
		Sql1 += "From TblTransacciones" & vbCrLf
		Sql1 += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual

		CMD = New Cl_EjecutarSQL(1)
		LECTOR = New BindingSource

		Try
			LECTOR.DataSource = CMD.SelectSqlDataSet(Sql1, "TB1").Tables("TB1")
			LECTOR.MoveFirst()
			Dim J As Integer
			For J = 0 To CMD.ds.Tables("TB1").Columns.Count - 1
				Select Case VB.Left(CMD.ds.Tables("TB1").Columns(J).DataType.Name, 3)
					Case "Str"
					Case "Int", "Dec"
						CMD.ds.Tables("TB1").Columns(J).DefaultValue = 0
					Case Else
						'MessageBox.Show(CMD.ds.Tables("TB1").Columns(J).DataType.Name)
				End Select

			Next




			CMD.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			CMD.ds.Tables("TB1").Columns("Tipotr").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("Costeo").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("PrecioUnitario").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("TipoInv").DefaultValue = 3
			CMD.ds.Tables("TB1").Columns("ConceptoPago").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblConceptoPago.Tabla)
			CMD.ds.Tables("TB1").Columns("TipoCarteraDiferencia").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("MonedaDocAux").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblMonedaDocAux.Tabla)
			CMD.ds.Tables("TB1").Columns("BodegaDef").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblBodegaDef.Tabla)
			CMD.ds.Tables("TB1").Columns("BodegaDef").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblBodegaDDef.Tabla)
			CMD.ds.Tables("TB1").Columns("FPAnticiposDef").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblFPAnticipo")
			CMD.ds.Tables("TB1").Columns("FPAnticiposDef").DefaultValue = 0
			'CMD.ds.Tables("TB1").Columns("BodegaDef").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(TblTerceroDef.Tabla)

			CMD.ds.Tables("TB1").Columns("ManejaIva").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("CarteraPred").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("AutoincrementaSerie").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("Visible").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("Cuadre").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("OperacionDoc").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("Texto1").DefaultValue = "Valor 1"
			CMD.ds.Tables("TB1").Columns("Texto2").DefaultValue = "Valor 2"
			CMD.ds.Tables("TB1").Columns("Texto3").DefaultValue = "Valor 3"
			CMD.ds.Tables("TB1").Columns("Texto4").DefaultValue = "Valor 4"
			CMD.ds.Tables("TB1").Columns("ManEnsamble").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("IncluyeProductoEnsamble").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("TipoEnsamble").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("TerceroDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("ClaseDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("BodegaDDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("CCostoDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("SubCCostoDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("SucursalesDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("TrEnsamble").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("TrPedido").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("TrDocAux").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("TrPago").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("TipoTerceroRef").DefaultValue = "*"
			CMD.ds.Tables("TB1").Columns("TipoCarteraDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("ConceptoDocAdicionalDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("FormaDePagoDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("TransaccionDef").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("PosicionTextoFormatoMovil").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("Estado").DefaultValue = 1
			'Enlace de datos
			'-------------------------
			'Principales
			'--------------- -----------
			TxtEmpresa.DataBindings.Add(New Binding("Text", LECTOR, "IntEmpresa", True))
			HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))

			HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
			With CboTipoTr
				.DataBindings.Add("EditValue", LECTOR, "TipoTr")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoTransaccion")
				.Inicializa1()

			End With

			With CboTipoDucumentoElectronico
				.DataBindings.Add("EditValue", LECTOR, "TipoDocumentoElectronico")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoDocumentoElectronico")
				.Inicializa1()

			End With


			With CboPrecioUn
				.DataBindings.Add("EditValue", LECTOR, "PrecioUnitario")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoPrecioUnitario")
				.Inicializa1()
			End With

			With CboOrigenPrecioUn
				.DataBindings.Add("EditValue", LECTOR, "OrigenPrecioUnitario")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("OrigenPrecioUnitario")
				.Inicializa1()
			End With

			With CboAmbiente
				.DataBindings.Add("EditValue", LECTOR, "FacturacionElectronica")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("FacturacionElectronica")
				.Inicializa1()
			End With

			With CboDocRefDian
				.DataBindings.Add("EditValue", LECTOR, "DocRefDian")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("DocRefDian")
				.Inicializa1()
			End With

			With CboReferenciaDespacho
				.DataBindings.Add("EditValue", LECTOR, "ReferenciaDespacho")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("DocRefDian")
				.Inicializa1()
			End With

			With CboReferenciaRecepcion
				.DataBindings.Add("EditValue", LECTOR, "ReferenciaRecepcion")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("DocRefDian")
				.Inicializa1()
			End With

			With CboReferenciaAdicional
				.DataBindings.Add("EditValue", LECTOR, "ReferenciaAdicional")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("DocRefDian")
				.Inicializa1()
			End With

			With CboFechaReferenciaAdicional
				.DataBindings.Add("EditValue", LECTOR, "FechaReferenciaAdicional")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("DocRefDianFecha")
				.Inicializa1()
			End With

			With CboValorPagoPasarela
				.DataBindings.Add("EditValue", LECTOR, "ValorPagoPasarela")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ValorPagoPasarela")
				.Inicializa1()
			End With

			With CboExtencionDIAN
				.DataBindings.Add("EditValue", LECTOR, "ExtensionDIAN")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ExtensionDIAN")
				.Inicializa1()
			End With

			With CboFDePagoDian
				.DataBindings.Add("EditValue", LECTOR, "FormaPagoDian")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("FormaPagoDian")
				.Inicializa1()
			End With

			With CboTipoEnvioPOS
				.DataBindings.Add("EditValue", LECTOR, "OpcionEnvioDianPos")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("OpcionEnvioDianPos")
				.Inicializa1()
			End With

			Tab1.SelectedTabPage = Tab1.TabPages(3)
			With CboTipoTrInv
				.DataBindings.Add("EditValue", LECTOR, "TipoInv")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoInventario")
				.Inicializa1()

			End With

			With CboCosteo
				.DataBindings.Add("EditValue", LECTOR, "Costeo")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoCosteo")
				.Inicializa1()

			End With

			With CboAsignaFactor
				.DataBindings.Add("EditValue", LECTOR, "AsignaFactor")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("AsignaFactor")
				.Inicializa1()

			End With



			With CboCostoAgregado1
				.DataBindings.Add("EditValue", LECTOR, "CostoAgregado")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("CostoAgregado")
				.Inicializa1()

			End With


			With CboCostoAValidar
				.DataBindings.Add("EditValue", LECTOR, "CostoAValidar")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("CostoAValidar")
				.Inicializa1()

			End With


			Tab1.SelectedTabPage = Tab1.TabPages(4)
			With CboTipoPedido
				.DataBindings.Add("EditValue", LECTOR, "TipoPedido")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoPedido")
				.Inicializa1()


			End With


			With CboManejaPuntos
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ManejaPuntos")
				.Inicializa1()

			End With


			Tab1.SelectedTabPage = Tab1.TabPages(5)
			Try



				With CboCampoTexto
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("CampoTexto")
					.Inicializa1()

				End With

				With CboAplicacionValor1
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("AplicaValor1Transaccion")
					.Inicializa1()

				End With

				With CboAplicacionValor2
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("AplicaValoresTransaccion")
					.Inicializa1()

				End With

				With CboAplicacionValor3
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("AplicaValoresTransaccion")
					.Inicializa1()

				End With

				With CboAplicacionValor4
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("AplicaValoresTransaccion")
					.Inicializa1()

				End With

				Dim CmdL As New Cl_EjecutarSQL
				With CboTipoDescDian1
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = CmdL.SelectSql(Cl_Funciones.SqlTabla("TblDescuentosDian", 1, 2))
					.Inicializa1()

				End With
				Dim CmdL1 As New Cl_EjecutarSQL
				With CboTipoDescDian2
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = CmdL1.SelectSql(Cl_Funciones.SqlTabla("TblDescuentosDian", 1, 2))
					.Inicializa1()

				End With
				Dim CmdL2 As New Cl_EjecutarSQL
				With CboTipoDescDian3
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = CmdL2.SelectSql(Cl_Funciones.SqlTabla("TblDescuentosDian", 1, 2))
					.Inicializa1()

				End With
				Dim CmdL3 As New Cl_EjecutarSQL
				With CboTipoDescDian4
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = CmdL3.SelectSql(Cl_Funciones.SqlTabla("TblDescuentosDian", 1, 2))
					.Inicializa1()

				End With

			Catch ex As Exception

			End Try




			SetGeneral(0)
			SetCartera(0)
			SetDocumentos(0)
			SetPedidos(0)
			SetDIAN(0)
			SetProduccion(0)
			SetParametros(0)
			SetInventario(0)
			SetPagos(0)
			SetContabilidad(0)
			SetImpuestos(0)
			SetMovil(0)


			'Filtro por Defecto del Buscar
			'Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre
			Cl_VariablesGlobales.CampoActual = CMD.datos(2).nombre

			'Enlazar grid
			HgiGrid1.DataSource = LECTOR
			Tab1.SelectedTabPage = Tab1.TabPages(0)
			HgiNavegar1.frm = Me
			HgiNavegar1.AsignarForma()
			Cl_FuncionesForms.CentrarForma(Me)

			FormatoGrid()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try

	End Sub

	Private Sub SetGeneral(ByVal Opcion As Integer)
		'Sql
		If Opcion = 1 Then
			Sql1 += ",IntPuntoVenta as PuntoVenta" & vbCrLf
			Sql1 += ",IntPagoF3 as PagoF3" & vbCrLf
			Sql1 += ",IntCausacion as TipoTr" & vbCrLf
			Sql1 += ",IntTipoDocumentoElectronico as TipoDocumentoElectronico" & vbCrLf
			Sql1 += ",IntTipoTransaccion as TipoInv" & vbCrLf
			Sql1 += ",IntTipoPedido as TipoPedido" & vbCrLf
			Sql1 += ",IntControlUVT as ControlUVT" & vbCrLf

			'SQL += ",IntNetoMontoEscrito as NetoValorLetras" & vbCrLf
			Sql1 += ",IntFormatoFactura as FormatoImpresion" & vbCrLf
			Sql1 += ",IntFormato2 as FormatoImpresion2" & vbCrLf


			Sql1 += ",IntCapturaEncabezado as Encabezado" & vbCrLf
			Sql1 += ",StrObservaciones as Observaciones" & vbCrLf
			Sql1 += ",IntObservacionTercero as ObservacionTercero" & vbCrLf


			Sql1 += ",IntImprimeCant0 as ImprimeCant0" & vbCrLf
			Sql1 += ",IntManConsecutivo as ControlConsecutivo" & vbCrLf
			Sql1 += ",IntControlCambios as ControlCambios" & vbCrLf
			Sql1 += ",IntManLista as ManLista" & vbCrLf
			Sql1 += ",IntEstado as Estado" & vbCrLf
			Sql1 += ",IntEmailAuto as EmailAuto" & vbCrLf
			Sql1 += ",IntCreaEncabezadoDoc As CreaEncabezadoDoc" & vbCrLf
			Sql1 += ",IntNoPermite0 As NoPermite0" & vbCrLf

			'Envios
			Sql1 += ",IntManejaEnvio as ManejaEnvio" & vbCrLf
			Sql1 += ",IntEnvioGratis as EnviosGratis" & vbCrLf
			Sql1 += ",IntPaqueteTienda as RecogerTienda" & vbCrLf
			Sql1 += ",IntRecoleccionTienda as RecoleccionTienda" & vbCrLf


		Else
			Try
				CMD.ds.Tables("TB1").Columns("ImprimeCant0").DefaultValue = 1
				ChkPtoVenta.DataBindings.Add(New Binding("Checked", LECTOR, "PuntoVenta", True))
				ChkCreaEncabezado.DataBindings.Add(New Binding("Checked", LECTOR, "CreaEncabezadoDoc", True))
				'ChkManejaIva.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaIva", True))

				With CboPagoF3
					.DataBindings.Add("EditValue", LECTOR, "PagoF3")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("ValidacionF3")
					.Inicializa1()
				End With



				Dim CMDFOR As New Cl_EjecutarSQL
				Dim SQL As String
				SQL = "Select IntIdFormato as Formato,StrNombre as Nombre from TblFormatosNet where IntTipo in (1,2,3,18,20)"
				With CboFormatoCon
					.DataBindings.Add("EditValue", LECTOR, "FormatoImpresion", True)

					.Properties.DisplayMember = "Formato"
					.Properties.ValueMember = "Formato"
					.Properties.DataSource = Nothing
					.Properties.DataSource = CMDFOR.SelectSql(SQL)
					'.Properties.DropDownRows = CMDFOR.dt.Rows.Count
					'.Properties.Columns(0).Width = 100
				End With



				Dim CMDPrefactura As New Cl_EjecutarSQL

				With CboFormatoPrefactura
					.DataBindings.Add("EditValue", LECTOR, "FormatoImpresion2", True)

					.Properties.DisplayMember = "Formato"
					.Properties.ValueMember = "Formato"
					.Properties.DataSource = Nothing
					.Properties.DataSource = CMDPrefactura.SelectSql(SQL)

				End With

				With CboControlUvt
					.DataBindings.Add("EditValue", LECTOR, "ControlUvt")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("ControlUvt")
					.Inicializa1()
				End With


				HgiMemoObservaciones.DataBindings.Add(New Binding("Text", LECTOR, "Observaciones", True))
				ChkObservacionTercero.DataBindings.Add(New Binding("Checked", LECTOR, "ObservacionTercero", True))
				ChkImprimeCantidad0.DataBindings.Add(New Binding("Checked", LECTOR, "ImprimeCant0", True))
				ChkControlConsecutivo.DataBindings.Add(New Binding("Checked", LECTOR, "ControlConsecutivo", True))
				ChkControlCambios.DataBindings.Add(New Binding("Checked", LECTOR, "ControlCambios", True))
				CheckValidaLista.DataBindings.Add(New Binding("Checked", LECTOR, "ManLista", True))
				ChkEstado.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
				ChkEmailAuto.DataBindings.Add(New Binding("Checked", LECTOR, "EmailAuto", True))
				ChkNoPermite0.DataBindings.Add(New Binding("Checked", LECTOR, "NoPermite0", True))

				'Envios
				CheckManejaEnvio.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaEnvio", True))
				CheckEnviosGratis.DataBindings.Add(New Binding("Checked", LECTOR, "EnviosGratis", True))
				CheckRecogerTienda.DataBindings.Add(New Binding("Checked", LECTOR, "RecogerTienda", True))
				CheckRecoleccionTienda.DataBindings.Add(New Binding("Checked", LECTOR, "RecoleccionTienda", True))

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub
	Private Sub SetCartera(ByVal opcion As Integer)
		If opcion = 1 Then
			Sql1 += ",IntCXC as CxC" & vbCrLf
			Sql1 += ",IntCXP as CXP" & vbCrLf
			Sql1 += ",IntCapCartera as CapturaCartera" & vbCrLf
			Sql1 += ",IntCarteraOtroPeriodo as CapCarOtroPer" & vbCrLf
			Sql1 += ",IntDefaultCartera as CarteraPred" & vbCrLf
			Sql1 += ",IntPermitePago as PermitePago" & vbCrLf
			Sql1 += ",IntTipoReciboPago as TrPago" & vbCrLf
			Sql1 += ",IntSoloNeto as SoloNeto" & vbCrLf

			'SQL += ",IntBodegaXTercero as BodegaxTercero" & vbCrLf
			'SQL += ",IntBodegaTXTercero as BodegaxTxTercero" & vbCrLf
			Sql1 += ",IntDctoRef as ManejaDctoRef" & vbCrLf
			Sql1 += ",IntValidaDocRef as ValidaDctoRef" & vbCrLf

			Sql1 += ",IntContFecha as ControlFecha" & vbCrLf
			Sql1 += ",IntBloqueoFecha as BloqueoFecha" & vbCrLf
			Sql1 += ",IntControlPeriodo as ControlPeriodo" & vbCrLf
			Sql1 += ",IntCapturaTotal as CapturaValorTotal" & vbCrLf
			Sql1 += ",IntAjuste as Ajuste" & vbCrLf
			Sql1 += ",IntAjusteValor as AjusteValor" & vbCrLf
			Sql1 += ",IntManSerie as ManejaSerie" & vbCrLf
			Sql1 += ",IntIncrementaSerie as AutoincrementaSerie" & vbCrLf
			Sql1 += ",IntManCuotas as ManejaCuotas" & vbCrLf
			Sql1 += ",IntManInteres as ManInteres" & vbCrLf
			Sql1 += ",IntCapPorIntereses as OrigenInteres" & vbCrLf
			Sql1 += ",IntIntervaloCuotas as IntervaloCuotas" & vbCrLf
			'SQL += ",IntCuotasEnDocumento as CuotasEnDocumento" & vbCrLf
			Sql1 += ",IntMuestraCosto as MuestraCosto" & vbCrLf
			Sql1 += ",IntCapturaCosto as CapturaCosto" & vbCrLf
			Sql1 += ",IntCostoAgregado as CostoAgregado" & vbCrLf
			Sql1 += ",IntIvaEnCosto as IvaEnCosto" & vbCrLf
			Sql1 += ",IntImpuesto2Costo as Impuesto2Costo" & vbCrLf
			Sql1 += ",IntDescuento as ManejaDscto" & vbCrLf
			Sql1 += ",IntDescuentoFin as ManejaDsctoFin" & vbCrLf
			Sql1 += ",IntDescuentoFinProd as DsctoFinProd" & vbCrLf
			Sql1 += ",IntPlazoDesFinanciero as PlazoDsctoFin" & vbCrLf
			'SQL += ",IntDescuentoPie as DsctoPie" & vbCrLf
			'SQL += ",IntValCupo as ValidaCupoCred" & vbCrLf
			'SQL += ",IntValidaDiasCartera as ValidaDiasVenc" & vbCrLf
			Sql1 += ",IntVisible as Visible" & vbCrLf
			Sql1 += ",IntCapPorDescuento as CapturaPorDscto" & vbCrLf
			Sql1 += ",IntCapturaDescuento as CapturaDscto" & vbCrLf
			Sql1 += ",IntDescuentoPrioridad1 as DescuentoPrioridad1" & vbCrLf
			Sql1 += ",IntDescuentoPrioridad2 as DescuentoPrioridad2" & vbCrLf
			Sql1 += ",IntDescuentoPrioridad3 as DescuentoPrioridad3" & vbCrLf
			Sql1 += ",IntDescuentoAplicacion as DescuentoAplicacion" & vbCrLf
			Sql1 += ",IntDescMaxPrioridad1 as DescMaxPrioridad1" & vbCrLf
			Sql1 += ",IntDescMaxPrioridad2 as DescMaxPrioridad2" & vbCrLf
			Sql1 += ",IntDescMaxPrioridad3 as DescMaxPrioridad3" & vbCrLf
			Sql1 += ",IntDescMaxPrioridad4 as DescMaxPrioridad4" & vbCrLf
			Sql1 += ",IntTotalesManual as TotalesManual" & vbCrLf
			Sql1 += ",IntVinculado as ManejaVinculado" & vbCrLf
			Sql1 += ",IntCantidadUno as AsumeCantUno" & vbCrLf
			Sql1 += ",IntCantidadMinima as CantidadMinima" & vbCrLf
			Sql1 += ",IntMuestraCantidad as MuestraCantK" & vbCrLf

			Sql1 += ",IntFecha1 as Fecha1" & vbCrLf
			Sql1 += ",IntFecha2 as Fecha2" & vbCrLf
			Sql1 += ",IntFletes as Fletes" & vbCrLf
			Sql1 += ",IntFleteNoBases as FleteNoBases" & vbCrLf
			Sql1 += ",IntFleteXCiudad as FleteXCiudad" & vbCrLf
			Sql1 += ",IntManReferencia as ManejaReferencia" & vbCrLf
			Sql1 += ",IntValidaPrecio1 as ValidaPrecio" & vbCrLf
			Sql1 += ",IntValidaPrecioMaximo as ValidaPrecioMaximo" & vbCrLf
			Sql1 += ",IntCargarF8 as CargarF8" & vbCrLf
			Sql1 += ",IntControlDiasCartera as ControlCartera" & vbCrLf
			Sql1 += ",IntDiasBloqueoCartera	as DiasBloqueoCartera" & vbCrLf
			Sql1 += ",IntDiasXDependencia as DiasXDependencia" & vbCrLf




		Else
			Try
				ChkCxC.DataBindings.Add(New Binding("Checked", LECTOR, "CxC", True))
				CheckCXP.DataBindings.Add(New Binding("Checked", LECTOR, "CXP", True))
				CheckCapturaCartera.DataBindings.Add(New Binding("Checked", LECTOR, "CapturaCartera", True))
				CheckCapCarOtroPer.DataBindings.Add(New Binding("Checked", LECTOR, "CapCarOtroPer", True))
				ChkCartePred.DataBindings.Add(New Binding("Checked", LECTOR, "CarteraPred", True))
				ChkPermitePago.DataBindings.Add(New Binding("Checked", LECTOR, "PermitePago", True))
				TblTrPago.TxtClave.DataBindings.Add(New Binding("EditValue", LECTOR, "TrPago", True))



				RgCarteraValor.DataBindings.Add(New Binding("EditValue", LECTOR, "SoloNeto", True))

				'CheckBodxTerc.DataBindings.Add(New Binding("Checked", LECTOR, "BodegaxTercero", True))
				'CheckBodegaTXTercero.DataBindings.Add(New Binding("Checked", LECTOR, "BodegaxTxTercero", True))
				ChkManejaDocRef.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaDctoRef", True))
				CheckValidaDctoRef.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaDctoRef", True))

				ChkControlFecha.DataBindings.Add(New Binding("Checked", LECTOR, "ControlFecha", True))
				ChkBloqueoFecha.DataBindings.Add(New Binding("Checked", LECTOR, "BloqueoFecha", True))
				ChkControlPeriodo.DataBindings.Add(New Binding("Checked", LECTOR, "ControlPeriodo", True))
				ChkCapVrTotal.DataBindings.Add(New Binding("Checked", LECTOR, "CapturaValorTotal", True))
				ChkAjuste.DataBindings.Add(New Binding("Checked", LECTOR, "Ajuste", True))
				CheckManejaSerie.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaSerie", True))
				CheckAutoincrementaSerie.DataBindings.Add(New Binding("Checked", LECTOR, "AutoincrementaSerie", True))
				ChkManejaCuotas.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaCuotas", True))

				With CboIntervaloCuotas
					.DataBindings.Add("EditValue", LECTOR, "IntervaloCuotas")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("IntervaloCuotas")
					.Inicializa1()

				End With

				With CboIntCapPorIntereses
					.DataBindings.Add("EditValue", LECTOR, "OrigenInteres")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("OrigenTasaInteres")
					.Inicializa1()

				End With

				With CboIntManInteres
					.DataBindings.Add("EditValue", LECTOR, "ManInteres")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("ManejoCalculoInteres")
					.Inicializa1()

				End With

				ChkMuestraCosto.DataBindings.Add(New Binding("Checked", LECTOR, "MuestraCosto", True))
				ChkCapturaCosto.DataBindings.Add(New Binding("Checked", LECTOR, "CapturaCosto", True))
				ChkIvaEnCosto.DataBindings.Add(New Binding("Checked", LECTOR, "IvaEnCosto", True))
				ChkImp2EnCosto.DataBindings.Add(New Binding("Checked", LECTOR, "Impuesto2Costo", True))
				ChkManejaDctoFin.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaDsctoFin", True))
				ChkDesFinProducto.DataBindings.Add(New Binding("Checked", LECTOR, "DsctoFinProd", True))
				ChkPlazoDsctoFin.DataBindings.Add(New Binding("Checked", LECTOR, "PlazoDsctoFin", True))
				'CheckDctoPie.DataBindings.Add(New Binding("Checked", LECTOR, "DsctoPie", True))
				'CheckValidaCupoCr.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaCupoCred", True))
				'CheckValidaDiasVenc.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaDiasVenc", True))
				CheckVisible.DataBindings.Add(New Binding("Checked", LECTOR, "Visible", True))
				RgDiasCartera.DataBindings.Add(New Binding("EditValue", LECTOR, "ControlCartera", True))


				With CboPrioridad1A
					.DataBindings.Add("EditValue", LECTOR, "DescuentoPrioridad1")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("DescuentoPrioridad")
					.Inicializa1()

				End With
				With CboPrioridad2
					.DataBindings.Add("EditValue", LECTOR, "DescuentoPrioridad2")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("DescuentoPrioridad")
					.Inicializa1()
				End With
				With CboPrioridad3
					.DataBindings.Add("EditValue", LECTOR, "DescuentoPrioridad3")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("DescuentoPrioridad")
					.Inicializa1()
				End With
				With CboDescuentoAplicacion1
					.DataBindings.Add("EditValue", LECTOR, "DescuentoAplicacion")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("DescuentoAplicacion")
					.Inicializa1()
				End With
				With CboCapturaPorDcto1
					.DataBindings.Add("EditValue", LECTOR, "CapturaPorDscto")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("CapturaPorDscto")
					.Inicializa1()
				End With

				With CboManejaDcto
					.DataBindings.Add("EditValue", LECTOR, "ManejaDscto")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("DescuentoEncabezado")
					.Inicializa1()
				End With

				With CboDescMaxPrio1
					.DataBindings.Add("EditValue", LECTOR, "DescMaxPrioridad1")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("DescuentoMaximoPrioridad")
					.Inicializa1()

				End With
				With CboDescMaxPrio2
					.DataBindings.Add("EditValue", LECTOR, "DescMaxPrioridad2")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("DescuentoMaximoPrioridad")
					.Inicializa1()
				End With
				With CboDescMaxPrio3
					.DataBindings.Add("EditValue", LECTOR, "DescMaxPrioridad3")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("DescuentoMaximoPrioridad")
					.Inicializa1()
				End With
				With CboDescMaxPrio4
					.DataBindings.Add("EditValue", LECTOR, "DescMaxPrioridad4")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("DescuentoMaximoPrioridad")
					.Inicializa1()
				End With

				With CboAsumeCant1
					.DataBindings.Add("EditValue", LECTOR, "AsumeCantUno")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("AsumecantidadUno")
					.Inicializa1()
				End With

				With CboAjusteValor
					.DataBindings.Add("EditValue", LECTOR, "AjusteValor")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("AjusteValor")
					.Inicializa1()
				End With

				TxtCantidadMinima.DataBindings.Add(New Binding("Text", LECTOR, "CantidadMinima", True))
				CheckCapturaDcto.DataBindings.Add(New Binding("Checked", LECTOR, "CapturaDscto", True))
				CheckTotalesManual.DataBindings.Add(New Binding("Checked", LECTOR, "TotalesManual", True))
				'CheckCarteraXTipo.DataBindings.Add(New Binding("Checked", LECTOR, "CarteraxTipo", True))
				CheckManejaVinculado.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaVinculado", True))
				ChkMuestraCantK.DataBindings.Add(New Binding("Checked", LECTOR, "MuestraCantK", True))

				ChkFecha1.DataBindings.Add(New Binding("Checked", LECTOR, "Fecha1", True))
				CheckFecha2.DataBindings.Add(New Binding("Checked", LECTOR, "Fecha2", True))
				ChkFletes.DataBindings.Add(New Binding("Checked", LECTOR, "Fletes", True))
				ChkFleteNoBases.DataBindings.Add(New Binding("Checked", LECTOR, "FleteNoBases", True))
				ChkFleteXCiudad.DataBindings.Add(New Binding("Checked", LECTOR, "FleteXCiudad", True))
				CheckManejaReferencia.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaReferencia", True))
				ChkValidaPrecioMinimo.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaPrecio", True))
				ChkValidaPrecioMax.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaPrecioMaximo", True))
				CheckProductoGratis.DataBindings.Add(New Binding("Checked", LECTOR, "ProductoGratis", True))
				ChkValorBase.DataBindings.Add(New Binding("Checked", LECTOR, "BaseImptoVisible", True))
				ChkUbicacion.DataBindings.Add(New Binding("Checked", LECTOR, "ManUbicacion", True))

				ChkCargarConf8.DataBindings.Add(New Binding("Checked", LECTOR, "CargarF8", True))
				TxtDiasBloqueoCartera.DataBindings.Add(New Binding("Text", LECTOR, "DiasBloqueoCartera", True))
				ChkDiasPorDependencia.DataBindings.Add(New Binding("Checked", LECTOR, "DiasXDependencia", True))

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try

		End If
	End Sub
	''' <summary>
	''' Entrega el sql del tab parametros 2 y establece vinculos entre los controles
	''' </summary>
	''' <param name="opcion"></param>
	''' <remarks></remarks>
	Private Sub SetDocumentos(ByVal opcion As Integer)
		'Sql
		If opcion = 1 Then
			'Sql1 += ",IntDescuentoLinea as DescuentoCompuesto" & vbCrLf
			Sql1 += ",IntTipoEvento as TipoEvento" & vbCrLf
			Sql1 += ",IntBloqueaPrecioMenorCosto as BloqueaPrecioMenorCosto" & vbCrLf
			Sql1 += ",IntImportar as Importar" & vbCrLf
			Sql1 += ",IntCostoAlImportar as CostoAlImportar" & vbCrLf

			Sql1 += ",IntIva as ManejaIva" & vbCrLf
			Sql1 += ",IntIvaMonofasico as IvaMonofasico" & vbCrLf
			Sql1 += ",IntManImpuesto1 as ManImpuesto1" & vbCrLf
			Sql1 += ",IntManImpuesto2 as ManImpuesto2" & vbCrLf
			Sql1 += ",IntBasesTerceroReferencia as BasesTroRef" & vbCrLf
			Sql1 += ",IntIvaIncluido as IvaIncluido" & vbCrLf
			Sql1 += ",IntActualizaIvaIncluido as ActIvaIncluido" & vbCrLf

			Sql1 += ",IntFactura as Factura" & vbCrLf

			Sql1 += ",IntCampoProdDet as IntCampoProdDet" & vbCrLf


			Sql1 += ",IntManMoneda as ManejaMoneda" & vbCrLf
			Sql1 += ",IntMoneda as ActMoneda" & vbCrLf

			Sql1 += ",IntValidaPorDescuento as ValidaDescuento" & vbCrLf
			Sql1 += ",IntControlFechaLote as ControlFechaLote" & vbCrLf

			Sql1 += ",IntManSucursal as SucursalEnc" & vbCrLf
			Sql1 += ",IntManCCosto as CCostoEnc" & vbCrLf
			Sql1 += ",IntManSubCCosto as SubCCostoEnc" & vbCrLf
			Sql1 += ",IntVendedor as VendedorEnc" & vbCrLf
			Sql1 += ",IntVendedorUsuario as VendedorUsr" & vbCrLf
			Sql1 += ",IntBodega as Bodega" & vbCrLf
			Sql1 += ",IntBodegaDestino as BodegaDestino" & vbCrLf
			Sql1 += ",IntManClase as ClaseEnc" & vbCrLf
			Sql1 += ",IntLocalEnc as LocalEnc" & vbCrLf
			Sql1 += ",IntSucursalDet as SucursalDet" & vbCrLf
			Sql1 += ",IntCCostoDet as CCostoDet" & vbCrLf
			Sql1 += ",IntSubCCostoDet as SubCCostoDet" & vbCrLf
			Sql1 += ",IntVendedorDet as VendedorDet" & vbCrLf
			Sql1 += ",IntTerceroDet as TerceroDet" & vbCrLf
			Sql1 += ",IntVinculadoDet as VinculadoDet" & vbCrLf
			Sql1 += ",IntMuestraExistencias as MuestraExistencias" & vbCrLf
			Sql1 += ",IntBodegaDet as BodegaDet" & vbCrLf
			Sql1 += ",IntManSerie1 as ManejaSerie1" & vbCrLf
			Sql1 += ",IntManSerie2 as ManejaSerie2" & vbCrLf
			Sql1 += ",IntManSerie3 as ManejaSerie3" & vbCrLf
			Sql1 += ",IntManDocRefD as ManejaDocRefD" & vbCrLf
			Sql1 += ",IntValParametro1 as Valor1" & vbCrLf
			Sql1 += ",StrValParametro1 as Texto1" & vbCrLf
			Sql1 += ",IntPorValParametro1 as PorApli1" & vbCrLf
			Sql1 += ",IntValParametro2 as Valor2" & vbCrLf
			Sql1 += ",StrValParametro2 as Texto2" & vbCrLf
			Sql1 += ",IntPorValParametro2 as PorApli2" & vbCrLf
			Sql1 += ",IntValParametro3 as Valor3" & vbCrLf
			Sql1 += ",StrValParametro3 as Texto3" & vbCrLf
			Sql1 += ",IntPorValParametro3 as PorApli3" & vbCrLf
			Sql1 += ",IntValParametro4 as Valor4" & vbCrLf
			Sql1 += ",StrValParametro4 as Texto4" & vbCrLf
			Sql1 += ",IntPorValParametro4 as PorApli4" & vbCrLf
			Sql1 += ",IntPorOrigen1 as PorOrigen1" & vbCrLf
			Sql1 += ",IntEditableValor1 as EditableValor1" & vbCrLf
			Sql1 += ",IntEditableValor2 as EditableValor2" & vbCrLf
			Sql1 += ",IntEditableValor3 as EditableValor3" & vbCrLf
			Sql1 += ",IntEditableValor4 as EditableValor4" & vbCrLf
			Sql1 += ",IntPorMaximo as PorMaximo" & vbCrLf
			Sql1 += ",IntSumValATotal as SumValATotal" & vbCrLf
			Sql1 += ",IntAfectaCosto as AfectaCosto" & vbCrLf
			Sql1 += ",IntCargaDescripcion1 as Descripcion" & vbCrLf
			Sql1 += ",IntUtilidad as Utilidad" & vbCrLf
			Sql1 += ",IntActualizaConsecutivo as ActualizaConsecutivo" & vbCrLf
			Sql1 += ",IntPlazoDoc as PlazoDoc" & vbCrLf
			Sql1 += ",StrTerceroDef as TerceroDef" & vbCrLf
			Sql1 += ",StrTerceroAuxDef as TerceroAuxDef" & vbCrLf
			Sql1 += ",StrClaseDef as ClaseDef " & vbCrLf
			Sql1 += ",StrFPAnticiposDef as FPAnticiposDef " & vbCrLf
			Sql1 += ",StrTransaccionDef as TransaccionDef " & vbCrLf
			Sql1 += ",StrFormaDePagoDef as FormaDePagoDef " & vbCrLf
			Sql1 += ",StrConceptoDocAdicionalDef as ConceptoDocAdicionalDef " & vbCrLf
			Sql1 += ",StrTipoCarteraDef as TipoCarteraDef " & vbCrLf
			Sql1 += ",IntDecimalesDet as DecimalesDet" & vbCrLf
			Sql1 += ",IntDecimalesCartera as DecimalesCartera" & vbCrLf
			Sql1 += ",IntDecimalesTotales as DecimalesTotales" & vbCrLf
			Sql1 += ",IntImagenes as Imagenes" & vbCrLf
			Sql1 += ",IntCasos as Casos" & vbCrLf
			Sql1 += ",IntEditAlertaCasos as EditAlertaCasos" & vbCrLf
			Sql1 += ",IntParametro1 as Parametro1" & vbCrLf
			Sql1 += ",IntEdadxFechaPago as EdadxFechaPago" & vbCrLf
			Sql1 += ",IntActPosVenta as ActPosVenta" & vbCrLf
			Sql1 += ",IntManPresupuesto as ManPresupuesto" & vbCrLf
			Sql1 += ",IntVendedorPorCaja as VendedorxCaja" & vbCrLf
			Sql1 += ",IntPagos as Pagos" & vbCrLf
			Sql1 += ",IntForPagoDIAN as  ForPagoDIAN" & vbCrLf
			Sql1 += ",IntConceptoDocAdicional as  ConceptoDocAdicional" & vbCrLf
			Sql1 += ",IntTalla As Talla" & vbCrLf
			Sql1 += ",IntColor As Color" & vbCrLf
			Sql1 += ",IntLote As Lote" & vbCrLf
			Sql1 += ",IntLotexVencimiento As LotexVencimiento" & vbCrLf
			Sql1 += ",IntActivoFijo As ActivoFijo" & vbCrLf
			Sql1 += ",IntImpPlastico As ImpPlastico" & vbCrLf
			Sql1 += ",IntOpControlReferencia As OpControlReferencia" & vbCrLf
			Sql1 += ",IntControlReferencia As ControlReferencia" & vbCrLf
			Sql1 += ",IntFormatoFecha As FormatoFecha" & vbCrLf
			Sql1 += ",IntIngresoTicket As IngresoTicket" & vbCrLf
			Sql1 += ",IntImpresionLote As ImpresionLote" & vbCrLf
			Sql1 += ",IntResumen As Resumen" & vbCrLf
			Sql1 += ",IntValidaEstado As ValidaEstado" & vbCrLf
			Sql1 += ",IntGratis As ProductoGratis" & vbCrLf
			Sql1 += ",IntBaseImptoDet As BaseImptoVisible" & vbCrLf
			Sql1 += ",IntManUbicacion As ManUbicacion " & vbCrLf
			Sql1 += ",IntPermitePedidoCero As PermitePedidoCero" & vbCrLf
			Sql1 += ",IntGestionPagos As GestionPagos" & vbCrLf
		Else
			Try
				CMD.ds.Tables("TB1").Columns("ActualizaConsecutivo").DefaultValue = 0

				'ChkDescuentoCompuesto.DataBindings.Add(New Binding("Checked", LECTOR, "DescuentoCompuesto", True))
				CheckTipoEvento.DataBindings.Add(New Binding("Checked", LECTOR, "TipoEvento", True))
				ChkImportar.DataBindings.Add(New Binding("Checked", LECTOR, "Importar", True))
				ChkCostoAlImportar.DataBindings.Add(New Binding("Checked", LECTOR, "CostoAlImportar", True))



				With CboIva
					.DataBindings.Add("EditValue", LECTOR, "ManejaIva")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoIva")

				End With

				With CboFactura
					.DataBindings.Add("EditValue", LECTOR, "Factura")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("Factura")

				End With

				ChkImpuesto1.DataBindings.Add(New Binding("Checked", LECTOR, "ManImpuesto1", True))
				ChkImpuesto2.DataBindings.Add(New Binding("Checked", LECTOR, "ManImpuesto2", True))
				ChkIvaIncluido.DataBindings.Add(New Binding("Checked", LECTOR, "IvaIncluido", True))

				ChkIvaMonofasico.DataBindings.Add(New Binding("Checked", LECTOR, "IvaMonofasico", True))
				ChkActIvaIncluido.DataBindings.Add(New Binding("Checked", LECTOR, "ActIvaIncluido", True))
				ChkBasesTribTer.DataBindings.Add(New Binding("Checked", LECTOR, "BasesTroRef", True))

				With CboCampoProd
					.DataBindings.Add("EditValue", LECTOR, "IntCampoProdDet")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("CampoProdDet")

				End With

				'With CboValorBase
				' .DataBindings.Add("EditValue", LECTOR, "IntVlrBaseImpto")
				' .Properties.DisplayMember = "Descripcion"
				' .Properties.ValueMember = "Codigo"
				' .Properties.DataSource = Cl_Funciones.GetDatosFijos("ValorBase")

				'End With

				With CboControlReferencia
					.DataBindings.Add("EditValue", LECTOR, "OpControlReferencia")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("ControlReferencia")
					.Inicializa1()
				End With
				RgControlReferencia.DataBindings.Add(New Binding("EditValue", LECTOR, "ControlReferencia", True))

				ChkManMoneda.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaMoneda", True))
				ChkActMoneda.DataBindings.Add(New Binding("Checked", LECTOR, "ActMoneda", True))


				ChkValidaDescuento.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaDescuento", True))
				ChkControlFechaLote.DataBindings.Add(New Binding("Checked", LECTOR, "ControlFechaLote", True))

				ChkSucursalEnc.DataBindings.Add(New Binding("Checked", LECTOR, "SucursalEnc", True))
				CheckCCostoEnc.DataBindings.Add(New Binding("Checked", LECTOR, "CCostoEnc", True))
				CheckSubCCEnc.DataBindings.Add(New Binding("Checked", LECTOR, "SubCCostoEnc", True))
				ChkVendedorEnc.DataBindings.Add(New Binding("Checked", LECTOR, "VendedorEnc", True))
				ChkVendedorUsuario.DataBindings.Add(New Binding("Checked", LECTOR, "VendedorUsr", True))
				CheckBodegaEnc.DataBindings.Add(New Binding("Checked", LECTOR, "Bodega", True))
				CheckBodegaEncDes.DataBindings.Add(New Binding("Checked", LECTOR, "BodegaDestino", True))
				ChkClaseEnc.DataBindings.Add(New Binding("Checked", LECTOR, "ClaseEnc", True))
				ChkLocal.DataBindings.Add(New Binding("Checked", LECTOR, "LocalEnc", True))
				CheckSucursalDet.DataBindings.Add(New Binding("Checked", LECTOR, "SucursalDet", True))
				CheckCCostoDet.DataBindings.Add(New Binding("Checked", LECTOR, "CCostoDet", True))
				CheckSubCCDet.DataBindings.Add(New Binding("Checked", LECTOR, "SubCCostoDet", True))
				ChkVendedorDet.DataBindings.Add(New Binding("Checked", LECTOR, "VendedorDet", True))
				ChkTerceroDet.DataBindings.Add(New Binding("Checked", LECTOR, "TerceroDet", True))
				ChkVinculadoDet.DataBindings.Add(New Binding("Checked", LECTOR, "VinculadoDet", True))
				ChkMuestraExistencias.DataBindings.Add(New Binding("Checked", LECTOR, "MuestraExistencias", True))

				CheckBodegaDet.DataBindings.Add(New Binding("Checked", LECTOR, "BodegaDet", True))
				ChkManSerie1.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaSerie1", True))
				ChkManSerie2.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaSerie2", True))
				ChkManSerie3.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaSerie3", True))
				ChkManejaDocRefD.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaDocRefD", True))
				ChkValor1.DataBindings.Add(New Binding("Checked", LECTOR, "Valor1", True))
				ChkValor2.DataBindings.Add(New Binding("Checked", LECTOR, "Valor2", True))
				ChkValor3.DataBindings.Add(New Binding("Checked", LECTOR, "Valor3", True))
				ChkValor4.DataBindings.Add(New Binding("Checked", LECTOR, "Valor4", True))
				ChkTalla.DataBindings.Add(New Binding("Checked", LECTOR, "Talla", True))
				ChkColor.DataBindings.Add(New Binding("Checked", LECTOR, "Color", True))
				ChkLote.DataBindings.Add(New Binding("Checked", LECTOR, "Lote", True))
				ChkLotexVencimiento.DataBindings.Add(New Binding("Checked", LECTOR, "LotexVencimiento", True))
				ChkActivoFijo.DataBindings.Add(New Binding("Checked", LECTOR, "ActivoFijo", True))
				ChkImpPlastico.DataBindings.Add(New Binding("Checked", LECTOR, "ImpPlastico", True))

				HgiTextTexto1.DataBindings.Add(New Binding("Text", LECTOR, "Texto1", True))
				HgiTextTexto2.DataBindings.Add(New Binding("Text", LECTOR, "Texto2", True))
				HgiTextTexto3.DataBindings.Add(New Binding("Text", LECTOR, "Texto3", True))
				TxtVTexto4.DataBindings.Add(New Binding("Text", LECTOR, "Texto4", True))
				TxtPorApli1.DataBindings.Add(New Binding("EditValue", LECTOR, "PorApli1", True))
				TxtPorApli2.DataBindings.Add(New Binding("EditValue", LECTOR, "PorApli2", True))
				TxtPorApli3.DataBindings.Add(New Binding("EditValue", LECTOR, "PorApli3", True))
				TxtPorApli4.DataBindings.Add(New Binding("EditValue", LECTOR, "PorApli4", True))
				ChkPorOrigen1.DataBindings.Add(New Binding("Checked", LECTOR, "PorOrigen1", True))
				ChkEditableValor1.DataBindings.Add(New Binding("Checked", LECTOR, "EditableValor1", True))
				ChkEditableValor2.DataBindings.Add(New Binding("Checked", LECTOR, "EditableValor2", True))
				ChkEditableValor3.DataBindings.Add(New Binding("Checked", LECTOR, "EditableValor3", True))
				ChkEditableValor4.DataBindings.Add(New Binding("Checked", LECTOR, "EditableValor4", True))

				ChkPorMaximo.DataBindings.Add(New Binding("Checked", LECTOR, "PorMaximo", True))
				ChkSumValoresTotal.DataBindings.Add(New Binding("Checked", LECTOR, "SumValATotal", True))
				ChkAfectaCosto.DataBindings.Add(New Binding("Checked", LECTOR, "AfectaCosto", True))
				ChkDescripcion1.DataBindings.Add(New Binding("Checked", LECTOR, "Descripcion1", True))
				RgUtilidad.DataBindings.Add(New Binding("EditValue", LECTOR, "Utilidad", True))
				RgActualizaConsecutivo.DataBindings.Add(New Binding("EditValue", LECTOR, "ActualizaConsecutivo", True))
				RgPlazoDoc.DataBindings.Add(New Binding("EditValue", LECTOR, "PlazoDoc", True))
				TblTerceroDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDef", True))
				TblTerceroAuxDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAuxDef", True))
				TblClaseDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ClaseDef", True))
				TblFPAnticiposDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FPAnticiposDef", True))
				TblTransaccionDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TransaccionDef", True))
				TblFormaDePagoDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FormaDePagoDef", True))
				TblConceptoDocAdicionalDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoDocAdicionalDef", True))
				TblTipoCarteraDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TipoCarteraDef", True))
				TxtDecimalesValorD.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesDet", True))
				TxtDecimalesCartera.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesCartera", True))
				TxtDecimalesTotales.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesTotales", True))
				ChkImagenes.DataBindings.Add(New Binding("Checked", LECTOR, "Imagenes", True))
				ChkCasos.DataBindings.Add(New Binding("Checked", LECTOR, "Casos", True))
				ChkEditAlertaCasos.DataBindings.Add(New Binding("Checked", LECTOR, "EditAlertaCasos", True))
				ChkManParametro1.DataBindings.Add(New Binding("Checked", LECTOR, "Parametro1", True))
				ChkManParam1Pago.DataBindings.Add(New Binding("Checked", LECTOR, "Parametro1", True))
				ChkEdadxFechaPago.DataBindings.Add(New Binding("Checked", LECTOR, "EdadxFechaPago", True))
				ChkAcPosVenta.DataBindings.Add(New Binding("Checked", LECTOR, "ActPosVenta", True))
				ChkManPresupuesto.DataBindings.Add(New Binding("Checked", LECTOR, "ManPresupuesto", True))
				ChkVendedorCaja.DataBindings.Add(New Binding("Checked", LECTOR, "VendedorxCaja", True))
				ChkPagos.DataBindings.Add(New Binding("Checked", LECTOR, "Pagos", True))
				ChkForPagoDIAN.DataBindings.Add(New Binding("Checked", LECTOR, "ForPagoDIAN", True))
				ChkConceptoDocAdicional.DataBindings.Add(New Binding("Checked", LECTOR, "ConceptoDocAdicional", True))
				ChkFormatoFecha.DataBindings.Add(New Binding("Checked", LECTOR, "FormatoFecha", True))
				ChkIngresarTicket.DataBindings.Add(New Binding("Checked", LECTOR, "IngresoTicket", True))
				ChkImpresionLote.DataBindings.Add(New Binding("Checked", LECTOR, "ImpresionLote", True))
				ChkResumen.DataBindings.Add(New Binding("Checked", LECTOR, "Resumen", True))
				ChkValidaEstado.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaEstado", True))
				ChkPermitePedidoCero.DataBindings.Add(New Binding("Checked", LECTOR, "PermitePedidoCero", True))
				ChkGestionPagos.DataBindings.Add(New Binding("Checked", LECTOR, "GestionPagos", True))
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub

	''' <summary>
	''' Entrega el sql del tab parametros 4 y establece vinculos entre los controles
	''' </summary>
	''' <param name="opcion"></param>
	''' <remarks></remarks>
	Private Sub SetPedidos(ByVal opcion As Integer)
		'Sql
		If opcion = 1 Then
			Sql1 += ",IntPedido As ManPedido" & vbCrLf
			Sql1 += ",IntAlertaDiferenciaPrecio As AlertaDifPrecio" & vbCrLf
			Sql1 += ",IntGestionPedidos As GestionPedidos" & vbCrLf
			Sql1 += ",IntGenDocumento As GenDocumentoAux" & vbCrLf
			Sql1 += ",IntGenDocumentoCar As GenDocumentoCar" & vbCrLf
			Sql1 += ",IntTransaccionPedido As TrPedido" & vbCrLf
			Sql1 += ",IntTransaccionGenDocumento As TrDocAux" & vbCrLf
			Sql1 += ",IntPorcentajeGen As PorcentajeAux" & vbCrLf
			Sql1 += ",IntDocumentoAuxTerceroAux As TerceroAux" & vbCrLf
			'Sql += ",IntPrecioDocAux As PrecioDocAux" & vbCrLf
			'SQL += ",IntPorxTercero As PorxTercero" & vbCrLf
			Sql1 += ",IntManReferencia1 As Referencia1" & vbCrLf
			Sql1 += ",IntManReferencia2 As Referencia2" & vbCrLf
			Sql1 += ",IntManReferencia3 As Referencia3" & vbCrLf
			Sql1 += ",IntReferenciaDatosLote As ReferenciaDatosLote" & vbCrLf
			Sql1 += ",StrTextoReferencia1 As TextoReferencia1" & vbCrLf
			Sql1 += ",StrTextoReferencia2 As TextoReferencia2" & vbCrLf
			Sql1 += ",StrTextoReferencia3 As TextoReferencia3" & vbCrLf

			Sql1 += ",IntAlfaRef1 As AlfaRef1" & vbCrLf
			Sql1 += ",IntAlfaRef2 As AlfaRef2" & vbCrLf
			Sql1 += ",IntAlfaRef3 As AlfaRef3" & vbCrLf
			Sql1 += ",IntBodegaAux As BodegaAux" & vbCrLf

			Sql1 += ",IntManejaPuntos As ManejaPuntos" & vbCrLf
			Sql1 += ",DatVencePuntos As VencePuntos" & vbCrLf
			Sql1 += ",IntListaPreciosMinimo  As ListaPreciosMinimo" & vbCrLf
			Sql1 += ",IntListaPreciosMaximo  As ListaPreciosMaximo" & vbCrLf
			Sql1 += ",IntAccionGestionPedido  As AccionGestionPedido" & vbCrLf


		Else
			Try
				ChkPedido.DataBindings.Add(New Binding("Checked", LECTOR, "ManPedido", True))
				ChkAlertaDifPrecio.DataBindings.Add(New Binding("Checked", LECTOR, "AlertaDifPrecio", True))
				ChkGestionPedidos.DataBindings.Add(New Binding("Checked", LECTOR, "GestionPedidos", True))
				ChkDocAux.DataBindings.Add(New Binding("Checked", LECTOR, "GenDocumentoAux", True))
				ChkDocAuxCar.DataBindings.Add(New Binding("Checked", LECTOR, "GenDocumentoCar", True))
				TrPedido.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TrPedido", True))
				TblTrDocAux.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TrDocAux", True))
				TxtPorcentajeAux.DataBindings.Add(New Binding("EditValue", LECTOR, "PorcentajeAux", True))
				ChkTerceroAux.DataBindings.Add(New Binding("Checked", LECTOR, "TerceroAux", True))
				'ChkPrecioDocAux.DataBindings.Add(New Binding("Checked", LECTOR, "PrecioDocAux", True))
				'   ChkPorxTercero.DataBindings.Add(New Binding("Checked", LECTOR, "IntPorxTercero", True))
				ChkReferencia1.DataBindings.Add(New Binding("Checked", LECTOR, "Referencia1", True))
				ChkReferencia2.DataBindings.Add(New Binding("Checked", LECTOR, "Referencia2", True))
				ChkReferencia3.DataBindings.Add(New Binding("Checked", LECTOR, "Referencia3", True))
				ChkReferenciaDatosLote.DataBindings.Add(New Binding("Checked", LECTOR, "ReferenciaDatosLote", True))

				ChkAlfaRef1.DataBindings.Add(New Binding("Checked", LECTOR, "AlfaRef1", True))
				ChkAlfaRef2.DataBindings.Add(New Binding("Checked", LECTOR, "AlfaRef2", True))
				ChkAlfaRef3.DataBindings.Add(New Binding("Checked", LECTOR, "AlfaRef3", True))
				TxtRef1.DataBindings.Add(New Binding("Text", LECTOR, "TextoReferencia1", True))
				TxtRef2.DataBindings.Add(New Binding("Text", LECTOR, "TextoReferencia2", True))
				TxtRef3.DataBindings.Add(New Binding("Text", LECTOR, "TextoReferencia3", True))
				ChkBodegaAux.DataBindings.Add(New Binding("Checked", LECTOR, "BodegaAux", True))

				With CboGestionPedidos
					.DataBindings.Add("EditValue", LECTOR, "AccionGestionPedido")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("GestionPedidos")
					.Inicializa1()

				End With


				CboManejaPuntos.DataBindings.Add("EditValue", LECTOR, "ManejaPuntos")
				CboListaPreciosMinimo.DataBindings.Add("EditValue", LECTOR, "ListaPreciosMinimo")
				CboListaPreciosMaximo.DataBindings.Add("EditValue", LECTOR, "ListaPreciosMaximo")

				FechaVencePuntos.DataBindings.Add(New Binding("EditValue", LECTOR, "VencePuntos", True))
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub


	Private Sub SetProduccion(ByVal opcion As Integer)
		If opcion = 1 Then
			Sql1 += ",IntProductoProduccion As ProductoProduccion" & vbCrLf
			Sql1 += ",IntCantidadProduccion As CantidadProduccion" & vbCrLf
			Sql1 += ",IntVrUnitarioProduccion As VrUnitarioProduccion" & vbCrLf
			Sql1 += ",IntBtnTerminar As BtnTerminar" & vbCrLf
			Sql1 += ",IntCostoXEtapas As CostoXEtapas" & vbCrLf

		Else
			Try

				ChkProductoPccion.DataBindings.Add(New Binding("Checked", LECTOR, "ProductoProduccion", True))
				RGCantidadProduccion.DataBindings.Add(New Binding("EditValue", LECTOR, "CantidadProduccion", True))
				RGVrUnitarioProduccion.DataBindings.Add(New Binding("EditValue", LECTOR, "VrUnitarioProduccion", True))
				ChkBtnTerminar.DataBindings.Add(New Binding("Checked", LECTOR, "BtnTerminar", True))

				With CboTipoProcesoProduccion
					.DataBindings.Add("EditValue", LECTOR, "CostoXEtapas")
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Codigo"
					.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoProcesoProduccion")
					.Inicializa1()
				End With
				'ChkCostoPorEtapas.DataBindings.Add(New Binding("Checked", LECTOR, "CostoXEtapas", True))
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try

		End If
	End Sub

	Private Sub SetDIAN(ByVal opcion As Integer)
		If opcion = 1 Then
			Sql1 += ",StrNumResolucion As NumResolucion" & vbCrLf
			Sql1 += ",StrPrefijo As Prefijo" & vbCrLf
			Sql1 += ",DatFechaIniResol As FechaIniResol" & vbCrLf
			Sql1 += ",DatFechaResol As FechaResol" & vbCrLf
			Sql1 += ",DatFechaAprob As FechaAprob" & vbCrLf
			Sql1 += ",IntDocI As Desde" & vbCrLf
			Sql1 += ",IntDocF As Hasta" & vbCrLf
			Sql1 += ",StrClaveTecnicaDIAN As  ClaveTecnicaDIAN" & vbCrLf
			Sql1 += ",IntControlRangos As ControlRangos" & vbCrLf
			Sql1 += ",IntManejaAnexos As ManejaAnexos" & vbCrLf
			Sql1 += ",IntAlertaAnexos As AlertAnexos" & vbCrLf
			Sql1 += ",IntAgrupaDetalle As AgrupaDetalle" & vbCrLf
			Sql1 += ",IntEmailDependencia As EmailDependencia" & vbCrLf
			Sql1 += ",IntAvisoRango As AvisoRango" & vbCrLf
			Sql1 += ",IntAvisoRangoDias As AvisoRangoDias" & vbCrLf
			Sql1 += ",IntMandatario As Mandatario " & vbCrLf
			Sql1 += ",StrResolucion As Resolucion" & vbCrLf
			Sql1 += ",IntEstadoFacturaE As FacturacionElectronica" & vbCrLf
			Sql1 += ",IntDocRefDian As DocRefDian" & vbCrLf
			Sql1 += ",InDespatchReference As ReferenciaDespacho" & vbCrLf
			Sql1 += ",IntReceiptDocument As ReferenciaRecepcion" & vbCrLf
			Sql1 += ",IntAdditionalReference As ReferenciaAdicional" & vbCrLf
			Sql1 += ",IntFechaAdditionalReference As FechaReferenciaAdicional" & vbCrLf
			Sql1 += ",StrIdSetDian As IdSetDian" & vbCrLf
			Sql1 += ",IntValorPagoPasarela As ValorPagoPasarela" & vbCrLf
			Sql1 += ",IntExtensionDIAN As ExtensionDIAN" & vbCrLf
			Sql1 += ",IntFormaPagoDian As FormaPagoDian" & vbCrLf
			Sql1 += ",IntOpcionEnvioDianPos As OpcionEnvioDianPos" & vbCrLf
		Else
			Try
				TxtNumResolucion.DataBindings.Add(New Binding("Text", LECTOR, "NumResolucion", True))
				HgiTextPrefijo.DataBindings.Add(New Binding("Text", LECTOR, "Prefijo", True))
				DatFechaIniResol.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaIniResol", True))
				DatFechaFinResol.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaResol", True))
				DatFechaAprob.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaAprob", True))
				HgiTextDesde.DataBindings.Add(New Binding("Text", LECTOR, "Desde", True))
				TxtHasta.DataBindings.Add(New Binding("Text", LECTOR, "Hasta", True))
				TxtClaveTecnicaDIAN.DataBindings.Add(New Binding("Text", LECTOR, "ClaveTecnicaDIAN", True))
				CheckControlRangos.DataBindings.Add(New Binding("Checked", LECTOR, "ControlRangos", True))
				ChkManejaAnexos.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaAnexos", True))
				ChkAlertAnexos.DataBindings.Add(New Binding("Checked", LECTOR, "AlertAnexos", True))
				ChkAgrupaDetalle.DataBindings.Add(New Binding("Checked", LECTOR, "AgrupaDetalle", True))
				ChkEmailDependencia.DataBindings.Add(New Binding("Checked", LECTOR, "EmailDependencia", True))
				TxtAvisoRango.DataBindings.Add(New Binding("EditValue", LECTOR, "AvisoRango", True))
				TxtAvisoRangoDias.DataBindings.Add(New Binding("EditValue", LECTOR, "AvisoRangoDias", True))
				ChkMandatario.DataBindings.Add(New Binding("Checked", LECTOR, "Mandatario", True))
				ResolucionDian.DataBindings.Add(New Binding("Text", LECTOR, "Resolucion", True))
				TxtIdSetDian.DataBindings.Add(New Binding("Text", LECTOR, "IdSetDian", True))
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub

	''' <summary>
	''' Entrega el sql del tab parametros 4 y establece vinculos entre los controles
	''' </summary>
	''' <param name="opcion"></param>
	''' <remarks></remarks>
	Private Sub SetParametros(ByVal opcion As Integer)
		'Sql
		If opcion = 1 Then
			Sql1 += ",IntMuestraTexto1 As MuestraTexto1" & vbCrLf
			Sql1 += ",IntCuadre As Cuadre" & vbCrLf
			Sql1 += ",IntOperacionDoc As OperacionDoc" & vbCrLf
			Sql1 += ",IntTerceroRfcia As TerceroRef" & vbCrLf
			Sql1 += ",IntDependenciaTerceroAux As DepTerceroAux" & vbCrLf
			Sql1 += ",StrNombreTerceroRef As NombreTerceroRef" & vbCrLf
			Sql1 += ",StrTipoTerceroRef As TipoTerceroRef" & vbCrLf

			Sql1 += ",StrMonedaDocAux As MonedaDocAux" & vbCrLf
			Sql1 += ",IntFechas As Fechas" & vbCrLf
			Sql1 += ",StrFecha1 As TFecha1" & vbCrLf
			Sql1 += ",StrFecha2 As TFecha2" & vbCrLf
			Sql1 += ",StrFecha3 As TFecha3" & vbCrLf
			Sql1 += ",StrFecha4 As TFecha4" & vbCrLf
			Sql1 += ",StrFechaDif As Diff" & vbCrLf
			Sql1 += ",IntAplicaValParametro1 As AplicacionValor1" & vbCrLf
			Sql1 += ",IntAplicaValParametro2 As AplicacionValor2" & vbCrLf
			Sql1 += ",IntAplicaValParametro3 As AplicacionValor3" & vbCrLf
			Sql1 += ",IntAplicaValParametro4 As AplicacionValor4" & vbCrLf
			Sql1 += ",StrDescDianVal1 As DescDian1" & vbCrLf
			Sql1 += ",StrDescDianVal2 As DescDian2" & vbCrLf
			Sql1 += ",StrDescDianVal3 As DescDian3" & vbCrLf
			Sql1 += ",StrDescDianVal4 As DescDian4" & vbCrLf

			Sql1 += ",StrCampania As Campania" & vbCrLf
			Sql1 += ",IntSmartPdfAdjunto As PdfAdjunto" & vbCrLf




		Else
			Try
				CboCampoTexto.DataBindings.Add("EditValue", LECTOR, "MuestraTexto1")
				CboAplicacionValor1.DataBindings.Add("EditValue", LECTOR, "AplicacionValor1")
				CboAplicacionValor2.DataBindings.Add("EditValue", LECTOR, "AplicacionValor2")
				CboAplicacionValor3.DataBindings.Add("EditValue", LECTOR, "AplicacionValor3")
				CboAplicacionValor4.DataBindings.Add("EditValue", LECTOR, "AplicacionValor4")
				CboTipoDescDian1.DataBindings.Add("EditValue", LECTOR, "DescDian1")
				CboTipoDescDian2.DataBindings.Add("EditValue", LECTOR, "DescDian2")
				CboTipoDescDian3.DataBindings.Add("EditValue", LECTOR, "DescDian3")
				CboTipoDescDian4.DataBindings.Add("EditValue", LECTOR, "DescDian4")

				RgrCuadre.DataBindings.Add(New Binding("EditValue", LECTOR, "Cuadre", True))
				RgResta.DataBindings.Add(New Binding("EditValue", LECTOR, "OperacionDoc", True))

				ChkTerceroRef.DataBindings.Add(New Binding("Checked", LECTOR, "TerceroRef", True))
				ChkDepTerceroAux.DataBindings.Add(New Binding("Checked", LECTOR, "DepTerceroAux", True))
				TxtTerceroRef.DataBindings.Add(New Binding("EditValue", LECTOR, "NombreTerceroRef", True))
				TblTiposTerceroRef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TipoTerceroRef", True))

				TblMonedaDocAux.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "MonedaDocAux", True))
				ChkFechas.DataBindings.Add(New Binding("Checked", LECTOR, "Fechas", True))
				TxtFecha1.DataBindings.Add(New Binding("Text", LECTOR, "TFecha1", True))
				TxtFecha2.DataBindings.Add(New Binding("Text", LECTOR, "TFecha2", True))
				TxtFecha3.DataBindings.Add(New Binding("Text", LECTOR, "TFecha3", True))
				TxtFecha4.DataBindings.Add(New Binding("Text", LECTOR, "TFecha4", True))

				CboCampania.TxtClave.DataBindings.Add(New Binding("EditValue", LECTOR, "Campania", True))
				ChkAdjuntaPDF.DataBindings.Add(New Binding("Checked", LECTOR, "PdfAdjunto", True))

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub
	Private Sub SetInventario(ByVal opcion As Integer)
		If opcion = 1 Then
			Sql1 += ",IntManEnsamble As ManEnsamble" & vbCrLf
			Sql1 += ",IntTrEnsamble As TrEnsamble" & vbCrLf
			Sql1 += ",IntIncluyeProductoEnsamble As IncluyeProductoEnsamble" & vbCrLf
			Sql1 += ",IntTipoEnsamble As TipoEnsamble" & vbCrLf
			Sql1 += ",IntEnsamblexBodega As EnsamblexBodega" & vbCrLf
			Sql1 += ",IntControlExistencias As ControlExistencias" & vbCrLf
			Sql1 += ",IntValidaCosto As ValidaCosto" & vbCrLf
			Sql1 += ",IntCostoAValidar As CostoAValidar" & vbCrLf
			Sql1 += ",IntPermiteAjuste As PermiteAjuste" & vbCrLf
			Sql1 += ",IntMensajeMax As MensajeMaximo" & vbCrLf
			Sql1 += ",IntMensajeMin As MensajeMinimo" & vbCrLf
			Sql1 += ",IntManMenudeo As Menudeo" & vbCrLf
			Sql1 += ",IntValidaCantidad As ValidaCantidad" & vbCrLf
			Sql1 += ",IntUndMedida As UndMedida" & vbCrLf
			Sql1 += ",IntCambiaVrUnitario As CambiaVrUnitario" & vbCrLf
			Sql1 += ",IntRegrabaDoc As RegrabaDoc" & vbCrLf
			Sql1 += ",IntManFactor As ManejaFactor" & vbCrLf
			Sql1 += ",IntCalculoFactor As CalculoFactor" & vbCrLf
			Sql1 += ",StrFactorTexto As FactorTexto" & vbCrLf
			Sql1 += ",IntNoCantidadFactor As NoCantidadFactor" & vbCrLf
			Sql1 += ",IntFactorFactor As FactorFactor" & vbCrLf
			Sql1 += ",IntTotalCantidadXFactor As CantxFactor" & vbCrLf
			Sql1 += ",IntValidaCantidadFactor As ValidaCantidadFactor" & vbCrLf
			Sql1 += ",IntCantidadxFactor As CantidadxFactor" & vbCrLf
			Sql1 += ",IntAsignaFactor As AsignaFactor" & vbCrLf
			Sql1 += ",StrBodegaDef As BodegaDef" & vbCrLf
			Sql1 += ",StrBodegaDDef As BodegaDDef" & vbCrLf
			Sql1 += ",StrCCostoDef As CCostoDef" & vbCrLf
			Sql1 += ",StrSubCCostoDef As SubCCostoDef" & vbCrLf
			Sql1 += ",StrSucursalesDef As SucursalesDef" & vbCrLf


		Else
			Try
				ChkEnsamble.DataBindings.Add(New Binding("Checked", LECTOR, "ManEnsamble", True))
				TblTrEnsamble.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TrEnsamble", True))
				ChkIncluyeProductoEnsamble.DataBindings.Add(New Binding("Checked", LECTOR, "IncluyeProductoEnsamble", True))
				ChkEnsamblePorBodega.DataBindings.Add(New Binding("Checked", LECTOR, "EnsamblexBodega", True))
				TxtTipoEnsamble.DataBindings.Add(New Binding("Text", LECTOR, "TipoEnsamble", True))

				RgControlExistencias.DataBindings.Add(New Binding("EditValue", LECTOR, "ControlExistencias", True))
				RGValidaCosto.DataBindings.Add(New Binding("EditValue", LECTOR, "ValidaCosto", True))
				ChkPermiteAjuste.DataBindings.Add(New Binding("Checked", LECTOR, "PermiteAjuste", True))
				ChkMensMax.DataBindings.Add(New Binding("Checked", LECTOR, "MensajeMaximo", True))
				ChkMensMin.DataBindings.Add(New Binding("Checked", LECTOR, "MensajeMinimo", True))
				ChkMenudeo1.DataBindings.Add(New Binding("Checked", LECTOR, "Menudeo", True))
				ChkValidaCantidad.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaCantidad", True))
				ChkUndMedida.DataBindings.Add(New Binding("Checked", LECTOR, "UndMedida", True))
				ChkCambiaVrUnitario.DataBindings.Add(New Binding("Checked", LECTOR, "CambiaVrUnitario", True))
				ChkRegrabaDoc.DataBindings.Add(New Binding("Checked", LECTOR, "RegrabaDoc"))
				ChkManejaFactor.DataBindings.Add(New Binding("Checked", LECTOR, "ManejaFactor", True))
				ChkCalculoFactor.DataBindings.Add(New Binding("Checked", LECTOR, "CalculoFactor", True))
				TxtFactorTexto.DataBindings.Add(New Binding("Text", LECTOR, "FactorTexto", True))
				ChkNoCantidadFactor.DataBindings.Add(New Binding("Checked", LECTOR, "NoCantidadFactor", True))
				TxtFactorValor.DataBindings.Add(New Binding("Text", LECTOR, "FactorFactor", True))

				ChkTotalCantFactor1.DataBindings.Add(New Binding("Checked", LECTOR, "CantxFactor", True))
				ChkValidaCantFactor.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaCantidadFactor", True))
				ChkCantidadxFactor.DataBindings.Add(New Binding("Checked", LECTOR, "CantidadxFactor", True))
				TblBodegaDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "BodegaDef", True))
				TblBodegaDDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "BodegaDDef", True))
				TblCCostoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CCostoDef", True))
				TblSubCCostoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "SubCCostoDef", True))
				TblSucursalDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "SucursalesDef", True))
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try

		End If
	End Sub
	Private Sub SetPagos(ByVal opcion As Integer)
		'Sql
		If opcion = 1 Then
			Sql1 += ",IntFormaPagoCap As FormaDePago" & vbCrLf
			Sql1 += ",StrConceptoPago As ConceptoPago" & vbCrLf
			Sql1 += ",StrTipoCarteraDiferencia As TipoCarteraDiferencia" & vbCrLf
			Sql1 += ",IntRevCartera As RevCartera" & vbCrLf
			Sql1 += ",StrPagoAbr As Abreviatura" & vbCrLf
			Sql1 += ",IntTipoPago As AplicaA" & vbCrLf
			Sql1 += ",IntAccion As Accion" & vbCrLf
			'SQL += ",IntNaturaleza As Naturaleza" & vbCrLf
			Sql1 += ",IntNit As PagosTerceroDetalle" & vbCrLf
			Sql1 += ",IntTercero2Detalle As PagosTercero2Detalle" & vbCrLf
			Sql1 += ",IntCuenta As Cuenta" & vbCrLf
			Sql1 += ",IntComision As Comision" & vbCrLf
			Sql1 += ",IntMonedaPago As ManMonedaPago" & vbCrLf
			Sql1 += ",IntManCartera As ManCartera" & vbCrLf
			Sql1 += ",IntBloqueaPagoNoTercero As BloqueaPagoNoTercero" & vbCrLf
			Sql1 += ",IntBase As Base" & vbCrLf
			Sql1 += ",IntBeneficiario As Beneficiario" & vbCrLf
			Sql1 += ",IntDetalle As Detalle" & vbCrLf
			Sql1 += ",IntTipoReciboAux As TipoPagoAux" & vbCrLf
			Sql1 += ",IntOrigenConceptoPago As OrigenConceptoPago" & vbCrLf
			Sql1 += ",IntDocRefF9 As DocRefF9" & vbCrLf
			Sql1 += ",IntMuestraCxcYCxp As MuestraCxcYCxp" & vbCrLf

		Else
			Try
				CMD.ds.Tables("TB1").Columns("TipoPagoAux").DefaultValue = 0
				ChkFormaPago.DataBindings.Add(New Binding("Checked", LECTOR, "FormaDePago", True))

				TblConceptoPago.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoPago", True))
				TblTipoCarteraDiferencia.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TipoCarteraDiferencia", True))
				ChkReversaCartera.DataBindings.Add(New Binding("Checked", LECTOR, "RevCartera", True))

				TxtAbreviatura.DataBindings.Add(New Binding("Text", LECTOR, "Abreviatura"))
				RgrAplicaA.DataBindings.Add(New Binding("EditValue", LECTOR, "AplicaA", True))
				RgrOperacion.DataBindings.Add(New Binding("EditValue", LECTOR, "Accion", True))
				'RgrNaturaleza.DataBindings.Add(New Binding("EditValue", LECTOR, "Naturaleza", True))
				ChkPagosTerceroDetalle.DataBindings.Add(New Binding("Checked", LECTOR, "PagosTerceroDetalle", True))
				ChkPagosTercero2Detalle.DataBindings.Add(New Binding("Checked", LECTOR, "PagosTercero2Detalle", True))
				ChkCuenta.DataBindings.Add(New Binding("Checked", LECTOR, "Cuenta", True))
				ChkComision.DataBindings.Add(New Binding("Checked", LECTOR, "Comision", True))
				ChkManMonedaPagos.DataBindings.Add(New Binding("Checked", LECTOR, "ManMonedaPago", True))
				ChkBloqueaPagoNoTercero.DataBindings.Add(New Binding("Checked", LECTOR, "BloqueaPagoNoTercero", True))

				ChkBase.DataBindings.Add(New Binding("Checked", LECTOR, "Base", True))
				ChkBeneficiario.DataBindings.Add(New Binding("Checked", LECTOR, "Beneficiario", True))
				ChkDetalle.DataBindings.Add(New Binding("Checked", LECTOR, "Detalle", True))
				ChkMuestraCxCyCxp.DataBindings.Add(New Binding("Checked", LECTOR, "MuestraCxcYCxp", True))

				TblTipoPagoAux.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TipoPagoAux", True))
				CboOrigenConcepto.DataBindings.Add(New Binding("SelectedIndex", LECTOR, "OrigenConceptoPago", True))
				CboDocRefF9.DataBindings.Add(New Binding("SelectedIndex", LECTOR, "DocRefF9", True))
				ChkManCartera.DataBindings.Add(New Binding("Checked", LECTOR, "ManCartera", True))

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub
	Private Sub SetContabilidad(ByVal opcion As Integer)
		'Sql
		If opcion = 1 Then
			Sql1 += ",StrComprobante As Comprobante" & vbCrLf

		Else
			Try
				Comprobante.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Comprobante"))


			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub
	Private Sub SetImpuestos(ByVal opcion As Integer)
		'Sql
		If opcion = 1 Then
			Sql1 += ",IntBaseReteFteXTercero As BaseReteFteXTercero" & vbCrLf
			Sql1 += ",IntBaseReteIvaXTercero As BaseReteIvaXTercero" & vbCrLf
			Sql1 += ",IntActividadCreetercero As ActividadCreetercero" & vbCrLf
			Sql1 += ",IntBaseReteCreeAIU As BaseReteCreeAIU" & vbCrLf





		Else
			Try
				ChkBaseRetFteXTercero.DataBindings.Add(New Binding("Checked", LECTOR, "BaseReteFteXTercero", True))
				ChkBaseRetIvaXTercero.DataBindings.Add(New Binding("Checked", LECTOR, "BaseReteIvaXTercero", True))
				ChkActividadCreeTercero.DataBindings.Add(New Binding("Checked", LECTOR, "ActividadCreetercero", True))
				CHkBaseReteCreeAIU.DataBindings.Add(New Binding("Checked", LECTOR, "BaseReteCreeAIU", True))




			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub

	Private Sub SetMovil(ByVal opcion As Integer)
		'Sql
		If opcion = 1 Then
			Sql1 += ",StrTextoFormatoMovil As TextoFormatoMovil" & vbCrLf
			Sql1 += ",IntPosicionTextoFormatoMovil As PosicionTextoFormatoMovil" & vbCrLf

		Else
			Try
				TxtImpresionMovil.DataBindings.Add(New Binding("Text", LECTOR, "TextoFormatoMovil", True))
				RGPosicionTxtImpresionMovil.DataBindings.Add(New Binding("EditValue", LECTOR, "PosicionTextoFormatoMovil", True))
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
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

#Region "Métodos Propios de la forma"

	Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 2, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
		'Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
	End Sub

	Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
		Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
	End Sub



	Public Sub Editar()
		HgiNavegar1.Editar()
	End Sub
	Public Sub Nuevo()
		HgiNavegar1.Nuevo()

	End Sub
	Public Sub Posicionar()
		MostrarDatos()
	End Sub
	Public Sub Guardar()
		Dim NumTab As Integer
		NumTab = Tab1.SelectedTabPageIndex

		CMDParInterfaz.GrabarGrid()
		CMDFormatos.GrabarGrid()
		CMDImpuestos.GrabarGrid()
		CMDResTiposTercero.GrabarGrid()
		CMDResEstado.GrabarGrid()
		HgiNavegar1.Guardar()
		Tab1.SelectedTabPage = Tab1.TabPages(NumTab)

		MostrarDatos()
	End Sub

	Private Sub GetParContabilidad()
		Dim Strsql As String
		Dim TipoTr As Integer
		Dim TipoInterfaz As Integer
		CMDParInterfaz = New Cl_EjecutarSQL(1)
		Try
			TipoTr = CInt(CboTipoTr.EditValue)
		Catch ex As Exception
			TipoTr = 0
		End Try
		Try
			TipoInterfaz = CInt(RgTipoInterfaz1.EditValue)
		Catch ex As Exception
			TipoInterfaz = 0
		End Try

		Try
			RgTipoInterfaz1.Properties.Items(2).Enabled = False
		Catch ex As Exception

		End Try


		Select Case TipoTr
			Case 1
				RgTipoInterfaz1.Properties.Items(0).Description = "Encabezado"
				RgTipoInterfaz1.Properties.Items(2).Enabled = True
			Case 2
				RgTipoInterfaz1.Properties.Items(0).Description = "Banco"

			Case 3
				RgTipoInterfaz1.Properties.Items(0).Description = "Encabezado"
		End Select
		With RepValor
			.DisplayMember = "Descripcion"
			.ValueMember = "Descripcion"

			Select Case TipoTr
				Case 3
					Select Case TipoInterfaz
						Case 0
							.DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmCauDTrValor")
							.DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmTrValor")
						Case Else
							.DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmTrValor")

					End Select
				Case Else
					.DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmTrValor")
			End Select



			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try
		End With


		With RepNaturaleza
			.DisplayMember = "Descripcion"
			.ValueMember = "Codigo"
			.DataSource = Cl_Funciones.GetDatosFijos("Naturaleza")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try

		End With

		With RepTipoRestriccion
			.DisplayMember = "Descripcion"
			.ValueMember = "Codigo"
			.DataSource = Cl_Funciones.GetDatosFijos("TipoRestriccion")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try

		End With



		With RepDocumento
			.DisplayMember = "Descripcion"
			.ValueMember = "Descripcion"
			.DataSource = Cl_Funciones.GetDatosFijos("InterfazDocumento")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try
		End With

		With RepTercero
			.DisplayMember = "Descripcion"
			.ValueMember = "Descripcion"
			.DataSource = Cl_Funciones.GetDatosFijos("InterfazAdmTercero")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try
		End With

		With RepAgrupar
			.DisplayMember = "Descripcion"
			.ValueMember = "Descripcion"
			.DataSource = Cl_Funciones.GetDatosFijos("InterfazAgrupar")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try
		End With

		With RepBase
			.DisplayMember = "Descripcion"
			.ValueMember = "Descripcion"
			.DataSource = Cl_Funciones.GetDatosFijos("InterfazBase")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try
		End With

		With RepDetalle1
			.DisplayMember = "Descripcion"
			.ValueMember = "Descripcion"
			.DataSource = Cl_Funciones.GetDatosFijos("InterfazDetalle")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try
		End With

		With RepCCosto
			.DisplayMember = "Descripcion"
			.ValueMember = "Codigo"
			.DataSource = Cl_Funciones.GetDatosFijos("OrCCosto")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try
		End With





		Try
			If HgiText1.Text <> "" Then
				Strsql = "Select " & vbCrLf
				Strsql += "IntEmpresa As Empresa" & vbCrLf
				Strsql += ",IntTransaccion As Transaccion" & vbCrLf
				Strsql += ",IntCabeza As Cabeza" & vbCrLf
				Strsql += ",IntId As Id " & vbCrLf
				Strsql += ",IntTipo As Tipo " & vbCrLf
				Strsql += ",IntValor As Valor" & vbCrLf
				Strsql += ",StrCartera As Cartera" & vbCrLf
				Strsql += ",StrFPago As FPago" & vbCrLf
				Strsql += ",IntTipoTercero As TipoTercero" & vbCrLf
				Strsql += ",IntResp05 As Resp05" & vbCrLf
				Strsql += ",IntRegimenTercero As RegimenTercero" & vbCrLf
				Strsql += ",StrParametro1Tercero As Par1Tercero" & vbCrLf
				Strsql += ",StrTarActividad As TarAct" & vbCrLf


				Strsql += ",StrVendedor As Vendedor" & vbCrLf
				Strsql += ",StrLinea As Clase" & vbCrLf
				Strsql += ",StrIva As Iva" & vbCrLf
				Strsql += ",StrImpuesto1 As Impuesto1" & vbCrLf
				Strsql += ",StrImpuesto2 As Impuesto2" & vbCrLf
				Strsql += ",StrIRetFte As RetFte"
				Strsql += ",StrSucursalF As SucursalF" & vbCrLf
				Strsql += ",StrCcostoF As CCostoF" & vbCrLf
				Strsql += ",StrNaturaleza As Naturaleza" & vbCrLf
				Strsql += ",Intporcentaje As Porcentaje" & vbCrLf
				If Cl_VariablesGlobales.ModoActual = 1 Then
					Strsql += ",StrCuentaNIIF As Cuenta" & vbCrLf
					Strsql += ",StrCuentaPCGA As " & Cl_VariablesGlobales.TitCuentaAux

				Else
					Strsql += ",StrCuentaPCGA As Cuenta" & vbCrLf
					Strsql += ",StrCuentaNIIF As " & Cl_VariablesGlobales.TitCuentaAux

				End If

				Strsql += ",StrSucursal As Sucursal" & vbCrLf
				' SQL += ",IntOrCcosto As OrCCosto" & vbCrLf
				Strsql += ",StrCcosto As CCosto" & vbCrLf
				Strsql += ",StrSubCCosto As SubCCosto" & vbCrLf
				Strsql += ",StrDocumento As Documento" & vbCrLf
				Strsql += ",StrDocRef As DocRef" & vbCrLf
				Strsql += ",StrNit As Tercero" & vbCrLf
				Strsql += ",StrTercero2 As Tercero2" & vbCrLf
				Strsql += ",IntBase As Base" & vbCrLf
				Strsql += ",IntBase2 As Base2 " & vbCrLf
				Strsql += ",StrDetalle As Detalle" & vbCrLf
				Strsql += ",StrAgrupar As Agrupar" & vbCrLf
				Strsql += ",IntVigente As Grupo" & vbCrLf



				Strsql += "From tblparametroscontabilidadadm" & vbCrLf
				Strsql += "WHERE IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And IntTransaccion ='" & HgiText1.Text & "'" & vbCrLf
				'Strsql += "And IntCabeza = " & CInt(RgTipoInterfaz.EditValue) & vbCrLf
				Strsql += "And IntCabeza = " & TipoInterfaz & vbCrLf
				With CMDParInterfaz

					DgrParInterfaz.MDefecto()
					DgrParInterfaz.DataSource = Nothing
					DgrParInterfaz.DataSource = CMDParInterfaz.SelectSqlDataSet(Strsql, "TB1").Tables(0)


					.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
					.ds.Tables(0).Columns("Transaccion").DefaultValue = HgiText1.Text
					.ds.Tables(0).Columns("Cabeza").DefaultValue = RgTipoInterfaz1.EditValue
					.ds.Tables(0).Columns("Tipo").DefaultValue = CboTipoTr.EditValue
					.ds.Tables(0).Columns("Cartera").DefaultValue = "*"
					.ds.Tables(0).Columns("Naturaleza").DefaultValue = 1
					.ds.Tables(0).Columns("FPago").DefaultValue = "*"
					.ds.Tables(0).Columns("TipoTercero").DefaultValue = "*"
					.ds.Tables(0).Columns("Resp05").DefaultValue = "*"
					.ds.Tables(0).Columns("RegimenTercero").DefaultValue = "*"
					.ds.Tables(0).Columns("Par1Tercero").DefaultValue = "*"
					.ds.Tables(0).Columns("TarAct").DefaultValue = "*"
					.ds.Tables(0).Columns("Documento").DefaultValue = "Documento"
					.ds.Tables(0).Columns("Tercero").DefaultValue = "Tercero"
					.ds.Tables(0).Columns("DocRef").DefaultValue = "Dcto Ref"
					.ds.Tables(0).Columns("Agrupar").DefaultValue = "Documento"
					.ds.Tables(0).Columns("Base").DefaultValue = ""
					.ds.Tables(0).Columns("Base2").DefaultValue = ""
					.ds.Tables(0).Columns("Vendedor").DefaultValue = "*"
					.ds.Tables(0).Columns("Clase").DefaultValue = "*"
					.ds.Tables(0).Columns("Iva").DefaultValue = "*"
					.ds.Tables(0).Columns("Impuesto1").DefaultValue = "*"
					.ds.Tables(0).Columns("Impuesto2").DefaultValue = "*"
					.ds.Tables(0).Columns("RetFte").DefaultValue = "*"
					.ds.Tables(0).Columns("SucursalF").DefaultValue = "*"
					.ds.Tables(0).Columns("CCostoF").DefaultValue = "*"
					.ds.Tables(0).Columns("Sucursal").DefaultValue = "="
					.ds.Tables(0).Columns("CCosto").DefaultValue = "="
					.ds.Tables(0).Columns("SubCCosto").DefaultValue = "="
					.ds.Tables(0).Columns("Porcentaje").DefaultValue = 1
					.ds.Tables(0).Columns("Cuenta").DefaultValue = "0"
					.ds.Tables(0).Columns(Cl_VariablesGlobales.TitCuentaAux).DefaultValue = "0"
					.ds.Tables(0).Columns("Grupo").DefaultValue = 1
				End With
				With DgrParInterfaz.GridView1
					DgrParInterfaz.Formatogrid(False)
					DgrParInterfaz.AltoAnchoGrid(760, 760, 13)
					.Columns("Empresa").Visible = False
					.Columns("Transaccion").Visible = False
					.Columns("Cabeza").Visible = False
					.Columns("Id").Visible = False
					.Columns("Tipo").Visible = False


					.Columns("Valor").ColumnEdit = RepValor
					.Columns("Valor").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Valor").Width = 55

					Try
						.Columns("FPago").Tag = "TblFormasdePago"
						.Columns("FPago").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
						.Columns("FPago").Width = 40
					Catch ex As Exception

					End Try

					.Columns("TipoTercero").Tag = "TblTiposTercero"
					.Columns("TipoTercero").Width = 40
					.Columns("TipoTercero").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left

					.Columns("Resp05").Width = 40
					.Columns("Resp05").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left


					.Columns("RegimenTercero").Tag = "TblRegimenTrib"
					.Columns("RegimenTercero").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("RegimenTercero").Width = 40
					.Columns("Par1Tercero").Tag = "TblTerParametro1"
					.Columns("Par1Tercero").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Par1Tercero").Width = 40

					.Columns("TarAct").Tag = "TblTarifasCree"
					.Columns("TarAct").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("TarAct").Width = 40
					.Columns("TarAct").ToolTip = "Tarifa Actividad Económica"

					.Columns("Clase").Tag = "TblClases"
					.Columns("Clase").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Clase").Width = 40
					.Columns("Vendedor").Tag = "TblVendedores"
					.Columns("Vendedor").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Vendedor").Width = 40
					.Columns("Iva").Tag = "TblIvas"
					.Columns("Iva").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Iva").Width = 40
					.Columns("Impuesto1").Tag = "TblImpuesto1"
					.Columns("Impuesto1").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Impuesto1").Width = 40
					.Columns("Impuesto2").Tag = "TblImpuesto1"
					.Columns("Impuesto2").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Impuesto2").Width = 40
					.Columns("RetFte").Tag = "TblRetencionFte"
					.Columns("RetFte").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("RetFte").Width = 40
					.Columns("SucursalF").Tag = "TblSucursales"
					.Columns("SucursalF").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("SucursalF").Width = 40
					.Columns("CCostoF").Tag = "TblCCosto"
					.Columns("CCostoF").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("CCostoF").Width = 40

					.Columns("Cartera").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Cartera").Width = 40

					.Columns("Grupo").Width = 40
					.Columns("Grupo").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Right


					.Columns("Cuenta").Tag = Cl_VariablesGlobales.PlanContable
					.Columns(Cl_VariablesGlobales.TitCuentaAux).Tag = Cl_VariablesGlobales.PlanContableAux
					.Columns("Sucursal").Tag = "TblSucursales"
					.Columns("CCosto").Tag = "TblCCosto"
					.Columns("SubCCosto").Tag = "TblSubCCosto"





					.Columns("Naturaleza").ColumnEdit = RepNaturaleza
					.Columns("Documento").ColumnEdit = RepDocumento
					.Columns("DocRef").ColumnEdit = RepDocumento
					.Columns("Tercero").Tag = "InterfazAdmTercero"
					.Columns("Tercero2").ColumnEdit = RepTercero
					'.GridView1.Columns("OrCCosto").ColumnEdit = RepCCosto
					.Columns("Agrupar").ColumnEdit = RepAgrupar
					.Columns("Detalle").Tag = "InterfazDetalle"
					'.GridView1.Columns("Detalle").ColumnEdit = RepDetalle
					'.GridView1.Columns("Detalle").ColumnEdit = Cl_Funciones.GetDatosFijos("InterfazDetalle")
					.Columns("Base").ColumnEdit = RepBase
					.Columns("Base2").ColumnEdit = RepBase

					.Columns("FPago").Visible = False
					.Columns("Cartera").Visible = False
					.Columns("Iva").Visible = False
					.Columns("Impuesto1").Visible = False
					.Columns("Impuesto2").Visible = False
					.Columns("RetFte").Visible = False
					.Columns("Clase").Visible = False
					.Columns("Vendedor").Visible = False
					.Columns("SucursalF").Visible = False
					.Columns("CCostoF").Visible = False




					Select Case TipoTr
						Case 1
							Select Case TipoInterfaz
								Case 0
									.Columns("Iva").Visible = True
									.Columns("Impuesto1").Visible = True
									.Columns("Impuesto2").Visible = True
									.Columns("RetFte").Visible = True
									.Columns("Clase").Visible = True
									.Columns("Vendedor").Visible = True
									.Columns("SucursalF").Visible = True
									.Columns("CCostoF").Visible = True
								Case 1
									.Columns("Cartera").Visible = True
									.Columns("Clase").Visible = True
									.Columns("Vendedor").Visible = True
									.Columns("SucursalF").Visible = True
									.Columns("CCostoF").Visible = True

								Case 2
									.Columns("FPago").Visible = True



							End Select
						Case 2
						Case 3
							Select Case TipoInterfaz
								Case 0
									.Columns("Iva").Visible = True
									.Columns("RetFte").Visible = True
									.Columns("Clase").Visible = True

								Case 1
									.Columns("Clase").Visible = True
									.Columns("SucursalF").Visible = True
									.Columns("CCostoF").Visible = True

								Case 2
									.Columns("FPago").Visible = True



							End Select

					End Select


					If Cl_VariablesGlobales.ModoGral <> 2 Then
						.Columns(Cl_VariablesGlobales.TitCuentaAux).Visible = False

					End If





				End With
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try
	End Sub
	Private Sub GetImpuestos()
		Dim Strsql As String
		CMDImpuestos = New Cl_EjecutarSQL(1)
		Try

			Strsql = "select IntEmpresa as Empresa" & vbCrLf
			Strsql += ",IntTransaccion as Transaccion" & vbCrLf
			Strsql += ",IntTerceroReg as Regimen" & vbCrLf
			'Strsql += ",IntPersonaReg as Tipo" & vbCrLf
			Strsql += ",IntTerceroResp05 as Resp05" & vbCrLf
			Strsql += ",IntTerceroResp07 as Resp07" & vbCrLf
			Strsql += ",IntTerceroResp09 as Resp09" & vbCrLf
			Strsql += ",IntTerceroGranC as GC" & vbCrLf
			Strsql += ",IntTerceroAutoR as AR" & vbCrLf
			Strsql += ",IntIva as Iva" & vbCrLf
			Strsql += ",IntRetIva as RetIva" & vbCrLf
			Strsql += ",BolRetFuente as RetFte" & vbCrLf
			Strsql += ",BolRetCree as RetCree" & vbCrLf
			Strsql += ",IntRetIca as RetIca" & vbCrLf
			Strsql += ",IntRetIvaSubTotal as RIvaS" & vbCrLf

			Strsql += ",IntRestaRetFte as RRFte" & vbCrLf
			Strsql += ",IntRestaRetIva as RRIva" & vbCrLf
			Strsql += ",IntRestaRetIca as RRIca" & vbCrLf
			Strsql += "From tblretregimen" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntTransaccion = '" & HgiText1.Text & "'" & vbCrLf


			If HgiText1.Text <> "" Then
				With CMDImpuestos



					DgrImpuestos1.MDefecto()
					DgrImpuestos1.DataSource = Nothing
					DgrImpuestos1.DataSource = .SelectSqlDataSet(Strsql, "TB1").Tables(0)

					'DgrImpuestos.DataSource = CMDImpuestos.SelectSqlDataSet(Strsql, "TB1").Tables(0)
					.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
					.ds.Tables(0).Columns("Transaccion").DefaultValue = HgiText1.Text
					.ds.Tables(0).Columns("Resp05").DefaultValue = 1
					.ds.Tables(0).Columns("Resp07").DefaultValue = 1
					.ds.Tables(0).Columns("Resp09").DefaultValue = 0
					.ds.Tables(0).Columns("GC").DefaultValue = 0
					.ds.Tables(0).Columns("AR").DefaultValue = 0
					.ds.Tables(0).Columns("Iva").DefaultValue = 0
					.ds.Tables(0).Columns("RetIva").DefaultValue = 0
					.ds.Tables(0).Columns("RetFte").DefaultValue = 0
					.ds.Tables(0).Columns("RetCree").DefaultValue = 0
					.ds.Tables(0).Columns("RetIca").DefaultValue = 0
					.ds.Tables(0).Columns("RIvas").DefaultValue = 0
					.ds.Tables(0).Columns("RRFte").DefaultValue = 0
					.ds.Tables(0).Columns("RRIva").DefaultValue = 0
					.ds.Tables(0).Columns("RRIca").DefaultValue = 0
				End With




				With DgrImpuestos1.GridView1

					.Columns("Empresa").Visible = False
					.Columns("Transaccion").Visible = False
					.Columns("Resp05").Visible = False
					.Columns("Transaccion").Tag = "TblTransacciones"
					.Columns("Regimen").Tag = "TblRegimenTrib"
					.Columns("Regimen").ColumnEdit = LokRegimen
					.Columns("Regimen").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					'.Columns("Tipo").ColumnEdit = LokTipoPersona1

					DgrImpuestos1.Formatogrid(False)
					.Columns("Regimen").Width = 110
					'.Columns("TipoTr_EditValueChanged").Width = 60
					.Columns("Resp05").Width = 60

					.Columns("Resp05").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Resp07").Width = 60
					.Columns("Resp07").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("Resp09").Width = 60
					.Columns("Resp09").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("GC").Width = 35
					.Columns("GC").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
					.Columns("AR").Width = 35
					.Columns("AR").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left 'inmovilizar panel
					.Columns("Iva").Width = 40
					.Columns("RetIva").Width = 50
					.Columns("RetFte").Width = 50
					.Columns("RetCree").Width = 55
					.Columns("RetCree").Visible = False
					.Columns("RetIca").Width = 50
					.Columns("RIvaS").Width = 50
					.Columns("RRFte").Width = 45
					.Columns("RRFte").ToolTip = "Resta Retención al Valor Neto"
					.Columns("RRIva").Width = 45
					.Columns("RRIva").ToolTip = "Resta Retención de Iva al Valor Neto"
					.Columns("RRIca").Width = 45
					.Columns("RRIca").ToolTip = "Resta Retención de Ica al Valor Neto"
					DgrImpuestos1.AltoAnchoGrid(700, 700, 8)

					DgrImpuestos1.PonerFormatoColumna("RetIva", Cl_VariablesGlobales.RepFormatoPorcentaje2)
					DgrImpuestos1.PonerFormatoColumna("RIvaS", Cl_VariablesGlobales.RepFormatoPorcentaje2)




					.FocusedColumn = .Columns(3)
				End With
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try

	End Sub
	Private Sub GetRestriccionTipoTercero1(PTipo As Byte)

		Dim Strsql As String
		CMDResTiposTercero = New Cl_EjecutarSQL(1)
		Strsql = ""
		Strsql += "Select" & vbCrLf
		Strsql += "IntEmpresa as Empresa" & vbCrLf
		Strsql += ",StrTransaccion as Transaccion" & vbCrLf
		Strsql += ",IntTipo as Tipo" & vbCrLf
		Strsql += ",StrValor as TipoTercero" & vbCrLf
		Strsql += ",IntValor" & vbCrLf
		Strsql += ",IntAccion as Accion" & vbCrLf
		Strsql += ",StrMensaje as Mensaje" & vbCrLf


		Strsql += "From TblTransaccionesRestriccion" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And StrTransaccion = '" & HgiText1.Text & "'" & vbCrLf
		Strsql += "And IntTipo=" & PTipo

		DgrResTiposTercero.DataSource = Nothing
		DgrResTiposTercero.DataSource = CMDResTiposTercero.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

		CMDResTiposTercero.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CMDResTiposTercero.ds.Tables(0).Columns("Transaccion").DefaultValue = HgiText1.Text
		CMDResTiposTercero.ds.Tables(0).Columns("Tipo").DefaultValue = PTipo
		CMDResTiposTercero.ds.Tables(0).Columns("IntValor").DefaultValue = 0

		With DgrResTiposTercero
			.GridView1.Columns("Empresa").Visible = False
			.GridView1.Columns("Transaccion").Visible = False
			.GridView1.Columns("Tipo").Visible = False
			.GridView1.Columns("IntValor").Visible = False
			.GridView1.Columns("TipoTercero").Tag = "TblTiposTercero"
			.GridView1.Columns("TipoTercero").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposTercero", 2)
			.GridView1.Columns("Accion").ColumnEdit = RepTipoRestriccion
			.GridView1.Columns("TipoTercero").Width = 100
			.GridView1.Columns("Mensaje").Width = 300
		End With
		DgrResTiposTercero.AltoAnchoGrid(700, 700, 5)
		'HgiGridTiposTercero.GridView1.BestFitColumns()

	End Sub
	Private Sub GetRestriccionEstado(PTipo As Byte)

		Dim Strsql As String
		CMDResEstado = New Cl_EjecutarSQL(1)
		Strsql = ""
		Strsql += "Select" & vbCrLf
		Strsql += "IntEmpresa as Empresa" & vbCrLf
		Strsql += ",StrTransaccion as Transaccion" & vbCrLf
		Strsql += ",IntTipo as Tipo" & vbCrLf
		Strsql += ",StrValor as Estado" & vbCrLf
		Strsql += ",IntValor" & vbCrLf
		Strsql += ",IntAccion as Accion" & vbCrLf
		Strsql += ",StrMensaje as Mensaje" & vbCrLf


		Strsql += "From TblTransaccionesRestriccion" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And StrTransaccion = '" & HgiText1.Text & "'" & vbCrLf
		Strsql += "And IntTipo=" & PTipo

		DgrResEstado.DataSource = Nothing
		DgrResEstado.DataSource = CMDResEstado.SelectSqlDataSet(Strsql, "tb1").Tables("tb1")

		CMDResEstado.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CMDResEstado.ds.Tables(0).Columns("Transaccion").DefaultValue = HgiText1.Text
		CMDResEstado.ds.Tables(0).Columns("Tipo").DefaultValue = PTipo
		CMDResEstado.ds.Tables(0).Columns("IntValor").DefaultValue = 0

		With DgrResEstado
			.GridView1.Columns("Empresa").Visible = False
			.GridView1.Columns("Transaccion").Visible = False
			.GridView1.Columns("Tipo").Visible = False
			.GridView1.Columns("IntValor").Visible = False
			.GridView1.Columns("Estado").Tag = "TblEstados"
			.GridView1.Columns("Estado").ColumnEdit = Cl_Funciones.GetHgiLookup("TblEstados", 2)
			'.GridView1.Columns("Estado").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposTercero", 2)
			.GridView1.Columns("Accion").ColumnEdit = RepTipoRestriccion
			.GridView1.Columns("Estado").Width = 100
			.GridView1.Columns("Mensaje").Width = 300
		End With
		DgrResEstado.AltoAnchoGrid(700, 700, 5)
		'HgiGridTiposTercero.GridView1.BestFitColumns()

	End Sub
	Private Sub GetFormatos()
		Dim Strsql As String
		CMDFormatos = New Cl_EjecutarSQL(1)
		Try

			Strsql = "select IntEmpresa as Empresa" & vbCrLf
			Strsql += ",StrTransaccion as Transaccion" & vbCrLf
			Strsql += ",IntFormato as Formato" & vbCrLf
			Strsql += ",StrLinea as Linea" & vbCrLf
			Strsql += "from TblFormatosTransaccion" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And StrTransaccion = '" & HgiText1.Text & "'" & vbCrLf


			If HgiText1.Text <> "" Then
				With CMDFormatos



					DgrFormatos.MDefecto()
					DgrFormatos.DataSource = Nothing
					DgrFormatos.DataSource = .SelectSqlDataSet(Strsql, "TB1").Tables(0)
					.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
					.ds.Tables(0).Columns("Transaccion").DefaultValue = HgiText1.Text

				End With




				With DgrFormatos.GridView1

					.Columns("Empresa").Visible = False
					.Columns("Transaccion").Visible = False
					.Columns("Transaccion").Tag = "TblTransacciones"
					.Columns("Formato").Tag = "TblFormatosNet"
					.Columns("Linea").Tag = "TblLineas"

					DgrFormatos.Formatogrid(False)
					.Columns("Formato").Width = 50
					.Columns("Linea").Width = 50
					DgrFormatos.AltoAnchoGrid(150, 150, 4)



					.FocusedColumn = .Columns(3)
				End With
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try

	End Sub

#End Region


	Private Sub ChkPedido_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkPedido.EditValueChanged
		TrPedido.Enabled = ChkPedido.Checked
		ChkAlertaDifPrecio.Enabled = ChkPedido.Checked
	End Sub

	Private Sub ChkDocAux_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkDocAux.EditValueChanged
		'TblTrDocAux.Enabled = ChkDocAux.Checked
	End Sub



	Private Sub RgTipoInterfaz_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RgTipoInterfaz1.EditValueChanged
		GetParContabilidad()
		'GetImpuestos()
		'GetOpcionesTiposTercero1()

	End Sub




	Private Sub TipoTr_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboTipoTr.EditValueChanged
		'EstablecerFormatos()

		'Si el tipo de transacción es de pagos, no debe permitir seleccionar manejo de puntos
		If CboTipoTr.EditValue.ToString() = "2" Then
			CboManejaPuntos.EditValue = "0"
			CboManejaPuntos.Enabled = False
			FechaVencePuntos.Enabled = False
		Else
			CboManejaPuntos.Enabled = True
			FechaVencePuntos.Enabled = True
		End If

	End Sub


	''' <summary>
	''' Carga el combo de formatos con los formatos disponibles segun el tipo de documento
	''' </summary>
	''' <remarks></remarks>
	Public Sub XEstablecerFormatos()
		'Dim CMDFOR As New Cl_EjecutarSQL
		'Dim SQL As String
		'SQL = "Select IntIdFormato as Formato,StrNombre as Nombre from TblFormatosNet where IntTipo=" & CInt(CboTipoTr.EditValue)
		'With CboFormatoImp
		'    .Properties.DisplayMember = "Formato"
		'    .Properties.ValueMember = "Formato"
		'    .Properties.DataSource = Nothing
		'    .Properties.DataSource = CMDFOR.SelectSql(SQL)
		'    .Properties.DropDownRows = CMDFOR.dt.Rows.Count
		'End With


		'HgiCMFormato2.Properties.DisplayMember = "Formato"
		'HgiCMFormato2.Properties.ValueMember = "Formato"
		'HgiCMFormato2.Properties.DataSource = Nothing
		'HgiCMFormato2.Properties.DataSource = CMDFOR.dt
		'HgiCMFormato2.Properties.DropDownRows = CMDFOR.dt.Rows.Count

	End Sub

	Private Sub ChkReferencia1_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkReferencia1.CheckedChanged
		TxtRef1.Enabled = ChkReferencia1.Checked
		ChkAlfaRef1.Enabled = ChkReferencia1.Checked
	End Sub

	Private Sub ChkReferencia2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkReferencia2.CheckedChanged
		TxtRef2.Enabled = ChkReferencia2.Checked
		ChkAlfaRef2.Enabled = ChkReferencia2.Checked
	End Sub

	Private Sub ChkReferencia3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkReferencia3.CheckedChanged
		TxtRef3.Enabled = ChkReferencia3.Checked
		ChkAlfaRef3.Enabled = ChkReferencia3.Checked
	End Sub

	Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
		Dim TransaccionNew As String
		If MsgBox("Esta Seguro de Cargar la Parametrización? , Se Eliminara La parametrizacion Actual", vbYesNo) = vbYes Then
			TransaccionNew = InputBox("Transaccion")
			If TransaccionNew <> "" Then
				Cl_FuncionesBD.CargarTablaTransaccion("TblParametrosContabilidadAdm", HgiText1.Text, TransaccionNew, "IntTransaccion", True, True)
				GetParContabilidad()
			End If
		End If

	End Sub





	Private Sub ChkPermitePago_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkPermitePago.CheckedChanged
		TblTrPago.Enabled = ChkPermitePago.Checked
	End Sub


	Private Sub ChkTerceroRef_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkTerceroRef.CheckedChanged
		TxtTerceroRef.Enabled = ChkTerceroRef.Checked
		Label30.Enabled = ChkTerceroRef.Checked
		TblTiposTerceroRef.Enabled = ChkTerceroRef.Checked
	End Sub




	Private Sub ChkFechas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkFechas.CheckedChanged
		GrFechas.Enabled = ChkFechas.Checked
	End Sub


	Private Sub ChkValor1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkValor1.CheckedChanged
		GrValor1.Enabled = ChkValor1.Checked
	End Sub
	Private Sub ChkValor2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkValor2.CheckedChanged
		GrValor2.Enabled = ChkValor2.Checked
	End Sub
	Private Sub ChkValor3_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkValor3.CheckedChanged
		GrValor3.Enabled = ChkValor3.Checked
	End Sub
	Private Sub ChkValor4_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkValor4.CheckedChanged
		GrValor4.Enabled = ChkValor4.Checked
	End Sub


	Private Sub DgrParInterfaz1_Guardar(ByVal sender As Object) Handles DgrParInterfaz.Guardar
		CMDParInterfaz.GrabarGrid()
	End Sub



	Private Sub DgrImpuestos_Guardar(ByVal sender As Object) Handles DgrImpuestos1.Guardar
		CMDImpuestos.GrabarGrid()
	End Sub
	Private Sub DgrFormatos_Guardar(ByVal sender As Object) Handles DgrFormatos.Guardar
		CMDFormatos.GrabarGrid()
	End Sub
	Private Sub MostrarDatos()
		Dim Tabx As DevExpress.XtraTab.XtraTabPage
		Tabx = Tab1.SelectedTabPage
		Tab1.SelectedTabPage = Tab1.TabPages(0)
		'Tab.SelectedTabPage = Tab.TabPages(1)
		'Tab.SelectedTabPage = Tab.TabPages(2)
		'Tab.SelectedTabPage = Tab.TabPages(3)
		Tab1.SelectedTabPage = Tabx




		'If IntPoneDefaults = 1 Then
		'    If HgiNavegar1.Operacion <> HgiNavegar.Accion.Nuevo Then
		'        PonerDefaults()
		'    End If


		'End If
		RgTipoInterfaz1.EditValue = 1
		GetParContabilidad()
		GetImpuestos()
		GetFormatos()
		GetRestricciones()
	End Sub
	Private Sub GetRestricciones()
		GetRestriccionTipoTercero1(2)
		GetRestriccionEstado(4)

	End Sub

	Private Sub ChkEnsamble_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkEnsamble.CheckedChanged
		GrEnsamble.Enabled = ChkEnsamble.Checked
	End Sub




	Private Sub DgrParInterfaz_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrParInterfaz.ValidatingEditor
		Dim Respuesta As Boolean = True
		Dim PStrValor As String
		Dim PstrCampo As String
		Dim PintColumna As Integer
		Dim Mensaje As String = ""

		Try
			Respuesta = True
			PStrValor = CStr(e.Value)
			If PStrValor Is Nothing Then
				Exit Sub
			End If
			PintColumna = DgrParInterfaz.GridView1.FocusedColumn.AbsoluteIndex
			PstrCampo = LCase(DgrParInterfaz.GridView1.Columns(PintColumna).FieldName)

			Select Case PstrCampo
				Case "cuenta"

					If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, False, True) = False Then
						Respuesta = False

					Else
						Respuesta = True

						With DgrParInterfaz.GridView1
							'.SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
							.SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, "0")
							If Cl_VariablesGlobales.ModoGral = 2 Then
								.SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetPlanContableCampoString(PStrValor, "StrCuentaEQ", Cl_VariablesGlobales.ModoActual))
							End If

						End With


					End If
				Case LCase(Cl_VariablesGlobales.TitCuentaAux)
					If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, True, True) = False Then
						Respuesta = False
						With DgrParInterfaz.GridView1
							.SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
						End With
					End If



			End Select
			'ActualizaDatos()
			If Respuesta = False Then
				'e.ErrorText = " El campo " & DgrDetalle.GridView1.Columns(PintColumna).Caption & " " & PstrCondicion
				e.ErrorText = Mensaje
				e.Valid = False
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Private Sub RgResta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RgResta.SelectedIndexChanged

	End Sub

	Private Sub CboCampoTexto_EditValueChanged(sender As Object, e As EventArgs) Handles CboCampoTexto.EditValueChanged

	End Sub

	Private Sub Label39_Click(sender As Object, e As EventArgs) Handles Label39.Click

	End Sub

	Private Sub cmdDuplicar_Click(sender As Object, e As EventArgs) Handles cmdDuplicar.Click
		Dim StrSql As String
		Dim TransaccionNew As String = "03A"
		TransaccionNew = InputBox("Nueva Transacción")
		If TransaccionNew <> "" Then
			StrSql = " Drop TABLE Tmp"
			Cl_Funciones.EjecutaInstruccion(StrSql, 0)

			If Len(TransaccionNew) > 0 Then
				Duplicar(TransaccionNew)
				Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
			Else

				Cl_FuncionesForms.MensajeCritico("Proceso Cancelado")

			End If
		End If


	End Sub
	Private Sub Duplicar(PTransaccionNew As String)
		Dim StrSql As String

		StrSql = "select * into Tmp" & vbCrLf
		StrSql += "from tbltransacciones" & vbCrLf
		StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "And IntIdTransaccion = '" & HgiText1.Text & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(StrSql, 1)

		StrSql = "Update Tmp" & vbCrLf
		StrSql += "Set IntIdTransaccion = '" & PTransaccionNew & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(StrSql, 1)

		StrSql = "Insert into TblTransacciones" & vbCrLf
		StrSql += "Select * from Tmp" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(StrSql, 1)

		'CargarInterfazTransaccion(TransaccionNew)
		Cl_FuncionesBD.CargarTablaTransaccion("TblParametrosContabilidadAdm", HgiText1.Text, PTransaccionNew, "IntTransaccion", False, False)
		Cl_FuncionesBD.CargarTablaTransaccion("TblRetregimen", HgiText1.Text, PTransaccionNew, "IntTransaccion", False, False)
		Cl_FuncionesBD.CargarTablaTransaccion("TblFormatosTransaccion", HgiText1.Text, PTransaccionNew, "StrTransaccion", False, False)
		Cl_FuncionesBD.CargarTablaTransaccion("TblTransaccionesRestriccion", HgiText1.Text, PTransaccionNew, "StrTransaccion", False, False)
		Cl_FuncionesBD.CargarTablaTransaccion("TblTransaccionesCaja", HgiText1.Text, PTransaccionNew, "IntIdTransaccion", False, False)
		Cl_FuncionesBD.CargarTablaTransaccion("TblTransaccionusuario", HgiText1.Text, PTransaccionNew, "IntTransaccion", False, False)


	End Sub
	''' <summary>
	''' Valida losparametros generales el tipo de cartrera para habilitar Total o neto en cartera
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaTipoCarteraCXC()
		Select Case tipocarteraCXC
			Case 0, 1
				RgCarteraValor.Enabled = True
			Case Else
				RgCarteraValor.Enabled = False
				RgCarteraValor.EditValue = 0
		End Select

	End Sub
	Private Sub ValidaTipoCarteraCXP()
		Select Case TipoCarteraCXP
			Case 0, 1
				RgCarteraValor.Enabled = True
			Case Else
				RgCarteraValor.Enabled = False
				RgCarteraValor.EditValue = 0
		End Select

	End Sub

	Private Sub ChkCxC_CheckedChanged(sender As Object, e As EventArgs) Handles ChkCxC.CheckedChanged
		ValidaTipoCarteraCXC()
	End Sub

	Private Sub CheckCXP_CheckedChanged(sender As Object, e As EventArgs) Handles CheckCXP.CheckedChanged
		ValidaTipoCarteraCXP()
	End Sub


	Private Sub CmdCargarImpuestos_Click(sender As Object, e As EventArgs) Handles CmdCargarImpuestos.Click
		Dim TransaccionNew As String

		If MsgBox("Esta Seguro de Cargar los Impuestos? , Se Eliminará la Parametrización de los Impuestos Actuales", vbYesNo) = vbYes Then
			TransaccionNew = InputBox("Transaccion")
			If TransaccionNew <> "" Then
				Cl_FuncionesBD.CargarTablaTransaccion("tblretregimen", HgiText1.Text, TransaccionNew, "IntTransaccion", True, True)
				GetImpuestos()
			End If

		End If
	End Sub

	Private Sub cmdConsultaDatos_Click(sender As Object, e As EventArgs) Handles cmdConsultaDatos.Click
		Dim AsignoResolucion As Boolean = False
		Dim DatosResolucion As List(Of HGInetFeAPI.ServicioResolucion.Resolucion) = New List(Of HGInetFeAPI.ServicioResolucion.Resolucion)()

		Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(1, CInt(CboAmbiente.EditValue))

		If Cl_VariablesGlobales.StrUrlProvFacturaE = "" Then
			Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurada facturación electrónica")
			Exit Sub
		End If
		'se valida si el documento es de tipo factura , exportacion, contingencia, Documento Soporte o POS Electronico para consultar resolucion de factura.
		Select Case CInt(CboTipoDucumentoElectronico.EditValue)
			Case 1, 4, 5, 7, 10
			Case Else
				Cl_FuncionesForms.MensajeCritico("Este tipo Transacción no requiere proceso de Resolución")
				Exit Sub
		End Select

		If CInt(CboAmbiente.EditValue) = 1 Then
			If TxtNumResolucion.Text <> String.Empty Then
				Try
					DatosResolucion = HGInetFeAPI.Ctl_Resolucion.Obtener(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"))

					For Each item As HGInetFeAPI.ServicioResolucion.Resolucion In DatosResolucion
						If item.NumeroResolucion = TxtNumResolucion.Text And item.Prefijo = HgiTextPrefijo.Text Then
							HgiTextPrefijo.Text = item.Prefijo
							DatFechaIniResol.EditValue = item.FechaVigenciaInicial
							DatFechaFinResol.EditValue = item.FechaVigenciaFinal
							DatFechaAprob.EditValue = item.FechaResolucion
							HgiTextDesde.Text = CStr(item.RangoInicial)
							TxtHasta.Text = CStr(item.RangoFinal)
							TxtClaveTecnicaDIAN.Text = item.ClaveTecnica
							AsignoResolucion = True
						End If
					Next
				Catch ex As Exception
					Cl_FuncionesForms.MensajeCritico(ex.Message)
				End Try
			Else
				Cl_FuncionesForms.MensajeCritico("No tiene número de resolución  ")
				Exit Sub
			End If
		Else
			If TxtNumResolucion.Text <> String.Empty Then
				Try
					Dim resolucion_ing As HGInetFeAPI.ServicioResolucion.Resolucion = New HGInetFeAPI.ServicioResolucion.Resolucion
					Dim campo_vacio As Boolean = False


					If Not String.IsNullOrEmpty(TxtNumResolucion.Text) Then
						resolucion_ing.NumeroResolucion = TxtNumResolucion.Text
					Else
						campo_vacio = True
						Cl_FuncionesForms.MensajeCritico("Número de Resolución vacío")
					End If

					If Not IsDBNull(DatFechaIniResol.EditValue) Then
						resolucion_ing.FechaVigenciaInicial = Convert.ToDateTime(DatFechaIniResol.EditValue)
					Else
						campo_vacio = True
						Cl_FuncionesForms.MensajeCritico("Fecha Inicial de Resolución vacía")
					End If

					If Not IsDBNull(DatFechaFinResol.EditValue) Then
						resolucion_ing.FechaVigenciaFinal = Convert.ToDateTime(DatFechaFinResol.EditValue)
					Else
						campo_vacio = True
						Cl_FuncionesForms.MensajeCritico("Fecha Final de Resolución vacía")
					End If

					If Not IsDBNull(DatFechaAprob.EditValue) Then
						resolucion_ing.FechaResolucion = Convert.ToDateTime(DatFechaAprob.EditValue)
					Else
						campo_vacio = True
						Cl_FuncionesForms.MensajeCritico("Fecha de Resolución vacía")
					End If

					If Not String.IsNullOrEmpty(HgiTextDesde.Text) Then
						resolucion_ing.RangoInicial = CInt(HgiTextDesde.Text)
					Else
						campo_vacio = True
						Cl_FuncionesForms.MensajeCritico("Rango Inicio de Resolución vacío")
					End If

					If Not String.IsNullOrEmpty(TxtHasta.Text) Then
						resolucion_ing.RangoFinal = CInt(TxtHasta.Text)
					Else
						campo_vacio = True
						Cl_FuncionesForms.MensajeCritico("Rango Final de Resolución vacío")
					End If

					If Not String.IsNullOrEmpty(TxtClaveTecnicaDIAN.Text) Then
						resolucion_ing.ClaveTecnica = TxtClaveTecnicaDIAN.Text
					Else
						campo_vacio = True
						Cl_FuncionesForms.MensajeCritico("Clave técnica vacía")
					End If

					If Not String.IsNullOrEmpty(TxtIdSetDian.Text) Then
						resolucion_ing.SetIdDian = TxtIdSetDian.Text
					Else
						campo_vacio = True
						Cl_FuncionesForms.MensajeCritico("Id Set Dian vacío")
					End If

					If campo_vacio = True Then
						Exit Sub
					End If

					resolucion_ing.Prefijo = HgiTextPrefijo.Text
					resolucion_ing.Identificacion = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")

					DatosResolucion = HGInetFeAPI.Ctl_Resolucion.ObtenerResHab(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), resolucion_ing.Identificacion, resolucion_ing)

					For Each item As HGInetFeAPI.ServicioResolucion.Resolucion In DatosResolucion
						If item.NumeroResolucion = TxtNumResolucion.Text And item.Prefijo = HgiTextPrefijo.Text Then
							AsignoResolucion = True
						End If
					Next

				Catch ex As Exception
					Cl_FuncionesForms.MensajeCritico(ex.Message)
				End Try

			End If


		End If
		If AsignoResolucion = False Then
			Cl_FuncionesForms.MensajeCritico("No se encontraron datos asociados a la resolución ingresada. ")
		End If
	End Sub

	Private Sub CboAplicacionValor1_EditValueChanged(sender As Object, e As EventArgs) Handles CboAplicacionValor1.EditValueChanged

		If GrValor1.Enabled = True Then
			Dim opc_aplicacion As Integer
			opc_aplicacion = CInt(CboAplicacionValor1.EditValue)
			If opc_aplicacion = 3 Then
				CboTipoDescDian1.Enabled = True
			Else
				CboTipoDescDian1.Enabled = False
			End If
		End If

	End Sub

	Private Sub CboTipoDescDian1_EditValueChanged(sender As Object, e As EventArgs) Handles CboTipoDescDian1.EditValueChanged

	End Sub

	Private Sub CboAplicacionValor2_EditValueChanged(sender As Object, e As EventArgs) Handles CboAplicacionValor2.EditValueChanged
		If GrValor2.Enabled = True Then
			Dim opc_aplicacion As Integer
			opc_aplicacion = CInt(CboAplicacionValor2.EditValue)
			If opc_aplicacion = 3 Then
				CboTipoDescDian2.Enabled = True
			Else
				CboTipoDescDian2.Enabled = False
			End If
		End If
	End Sub

	Private Sub CboAplicacionValor3_EditValueChanged(sender As Object, e As EventArgs) Handles CboAplicacionValor3.EditValueChanged
		If GrValor3.Enabled = True Then
			Dim opc_aplicacion As Integer
			opc_aplicacion = CInt(CboAplicacionValor3.EditValue)
			If opc_aplicacion = 3 Then
				CboTipoDescDian3.Enabled = True
			Else
				CboTipoDescDian3.Enabled = False
			End If
		End If
	End Sub

	Private Sub CboAplicacionValor4_EditValueChanged(sender As Object, e As EventArgs) Handles CboAplicacionValor4.EditValueChanged
		If GrValor4.Enabled = True Then
			Dim opc_aplicacion As Integer
			opc_aplicacion = CInt(CboAplicacionValor4.EditValue)
			If opc_aplicacion = 3 Then
				CboTipoDescDian4.Enabled = True
			Else
				CboTipoDescDian4.Enabled = False
			End If
		End If
	End Sub

	Private Sub CboAmbiente_EditValueChanged(sender As Object, e As EventArgs) Handles CboAmbiente.EditValueChanged
		If Not IsDBNull(CboAmbiente.EditValue) Then
			If CInt(CboAmbiente.EditValue) = 2 Then
				LblIdsetDian.Visible = True
				TxtIdSetDian.Visible = True
			Else
				LblIdsetDian.Visible = False
				TxtIdSetDian.Visible = False
			End If
		End If
	End Sub

	Private Sub ChkReversaCartera_EditValueChanged(sender As Object, e As EventArgs) Handles ChkReversaCartera.EditValueChanged
		If ChkReversaCartera.Checked Then
			TblConceptoPago.Visible = True
			TblTipoCarteraDiferencia.Visible = True
		Else
			TblConceptoPago.Visible = False
			TblTipoCarteraDiferencia.Visible = False
		End If
	End Sub

	Private Sub CboPrecioUn_EditValueChanged(sender As Object, e As EventArgs) Handles CboPrecioUn.EditValueChanged
		Try

			Select Case CboPrecioUn.EditValue.ToString
				Case "1", "3", "6"
					HgiLabel41.Enabled = True
					CboOrigenPrecioUn.Enabled = True
				Case Else
					HgiLabel41.Enabled = False
					CboOrigenPrecioUn.Enabled = False
			End Select


		Catch ex As Exception

		End Try
	End Sub

	Private Sub ChkCasos_CheckedChanged(sender As Object, e As EventArgs) Handles ChkCasos.CheckedChanged
		If ChkCasos.Checked = True Then
			ChkEditAlertaCasos.Enabled = True
		Else
			ChkEditAlertaCasos.Enabled = False
		End If
	End Sub

	Private Sub ChkPtoVenta_CheckedChanged(sender As Object, e As EventArgs) Handles ChkPtoVenta.CheckedChanged
		If ChkPtoVenta.Checked = True Then
			ChkCreaEncabezado.Enabled = True
		Else
			ChkCreaEncabezado.Enabled = False
		End If

		CboTipoEnvioPOS.Enabled = ChkPtoVenta.Checked
	End Sub

	Private Sub RgControlDiasCartera_SelectedIndexChanged(sender As Object, e As EventArgs)

	End Sub

	Private Sub ChkLote_CheckedChanged(sender As Object, e As EventArgs) Handles ChkLote.CheckedChanged
		ChkLotexVencimiento.Enabled = ChkLote.Checked
	End Sub

	Private Sub ChkValidaPrecioMax_CheckedChanged(sender As Object, e As EventArgs) Handles ChkValidaPrecioMax.CheckedChanged
		CboListaPreciosMaximo.Visible = ChkValidaPrecioMax.Checked
		If ChkValidaPrecioMax.Checked = True Then
			CboListaPreciosMaximo.Select()
			CboListaPreciosMaximo.ShowPopup()
		End If
	End Sub

	Private Sub ChkValidaPrecioMinimo_CheckedChanged(sender As Object, e As EventArgs) Handles ChkValidaPrecioMinimo.CheckedChanged

		CboListaPreciosMinimo.Visible = ChkValidaPrecioMinimo.Checked
		If ChkValidaPrecioMinimo.Checked = True Then
			CboListaPreciosMinimo.Select()
			CboListaPreciosMinimo.ShowPopup()
		End If
	End Sub
End Class
