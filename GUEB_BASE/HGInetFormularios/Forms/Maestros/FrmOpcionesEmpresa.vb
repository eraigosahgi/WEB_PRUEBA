Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Drawing
Imports LibreriaGlobalHGInet
Imports LibreriaGlobalHGInet.General
Imports System.IO
Imports System.Drawing.Imaging

Public Class FrmOpcionesEmpresa
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	Dim Versiones As New Cl_Versiones(Me)
	Public CMD As Cl_EjecutarSQL
	Public CMDContraseñas As Cl_EjecutarSQL
	Public CMDImp As New Cl_EjecutarSQL
	Public CmdImagenes As Cl_EjecutarSQL
	Public CmdCorreos As Cl_EjecutarSQL
	Public CmdCorreosPos As Cl_EjecutarSQL
	Public CmdSMS As Cl_EjecutarSQL
	Public CmdPlantillas As Cl_EjecutarSQL
	Public CMD_Imagenes As Cl_EjecutarSQL
	Dim RepositoryItemTextEdit3 As New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
	Public RepTiposCorreos As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Public RepTipoPlantillaCorreo As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Private CtrlForma As Ctrl_OpcionesEmpresa
	''' <summary>
	''' Sql de la Maestra
	''' </summary>
	''' <remarks></remarks>
	Dim SQL As String

	''' <summary>
	''' Binding Source
	''' </summary>
	''' <remarks></remarks>
	Public LECTOR As BindingSource

	''' <summary>
	''' Variable para validar todos los campos
	''' </summary>
	''' <remarks></remarks>
	Public BolValidar As Boolean
	Public LokRegimen As New HgiLoockup
	Public LokTipoPersona As New HgiLoockup
	Public CMDTemporales1 As Cl_EjecutarSQL
	Public CMDDispositivos As Cl_EjecutarSQL
	Dim Colores As New DevExpress.XtraEditors.Repository.RepositoryItemColorEdit
	Dim EstadoSegCampos As Boolean



#End Region

#Region "Eventos Básicos que se deben implementar"

	Private Sub FrmOpcionesEmpresa_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
		Versiones.SetParametrosApliacion()

		Cl_FuncionesBD.TrCreaQryBd(False)
	End Sub

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		'RepositoryItemTextEdit3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
		'TxtPwdM.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
		'TxtPwdR1.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
		CtrlForma = New Ctrl_OpcionesEmpresa(Me)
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

		Cl_FuncionesBD.CreaActivo("0", "General")
		LokRegimen = Cl_Funciones.GetHgiLookup("TblRegimenTrib", 2)
		LokTipoPersona = Cl_Funciones.GetHgiLookup("TipoPersona", 2)
		EnlazarDatos()
		If CMD.ds.Tables("TB1").Rows.Count > 0 Then
			DgrEnvioUsuarios.Enabled = CBool(CMD.ds.Tables("TB1").Rows(0)("CorreoPos"))
		End If
		HgiNavegar1.CmdAnterior.Visible = False
		HgiNavegar1.CmdNuevo.Visible = False
		HgiNavegar1.CmdBuscar.Visible = False
		HgiNavegar1.CmdEliminar.Visible = False
		HgiNavegar1.CmdImprimir.Visible = False
		HgiNavegar1.CmdPrimero.Visible = False
		HgiNavegar1.CmdUltimo.Visible = False
		HgiNavegar1.CmdCancelar.Visible = False
		HgiNavegar1.CmdSiguiente.Visible = False
		HgiNavegar1.TxtNroRegistro.Visible = False
		HgiNavegar1.LblRegistro.Visible = False
		HgiNavegar1.DatFechaAct.Visible = False
		TxtFuenteInfNom1.Text = "Arial"
		TxtFuenteInfTam.Text = "6.75"
		TxtFuenteDocNom.Text = "Tahoma"
		TxtFuenteDocTam.Text = "8.25"
		TxtFuenteInfNomPOS.Text = "Tahoma"
		TxtFuenteInfTamPOS.Text = "28"
		DatFecha.EditValue = Date.Now.Date
		With Colores
			.StoreColorAsInteger = True
		End With
		With CboF6Campo1
			.Properties.Items.Clear()
			.Properties.Items.Add("Costo")
			.Properties.Items.Add("Parametro1")
			.Properties.Items.Add("Ubicacion")
			.Properties.Items.Add("Dato1")
			.Properties.Items.Add("Dato2")
			.Properties.Items.Add("Utilidad Ponderada")
			.Properties.Items.Add("")
		End With

		With CboF6Campo2
			.Properties.Items.Clear()
			.Properties.Items.Add("Dato1")
			.Properties.Items.Add("Dato2")
			.Properties.Items.Add("Dato3")
			.Properties.Items.Add("Dato4")
			.Properties.Items.Add("Utilidad")
			.Properties.Items.Add("Ubicacion")
			.Properties.Items.Add("")
		End With

		ImagenSmart.CmdCargarImagen.Visible = False
		ImagenSmart.CmdEliminarImagen.Visible = False
		HgiImagenes.CmdEliminarImagen.Visible = False
		HgiImagenes.CmdCargarImagen.Visible = False

		ImagenEcomerce.CmdCargarImagen.Visible = False
		ImagenEcomerce.CmdEliminarImagen.Visible = False

		'Imagenes E-commerce
		Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
		Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
		Intervalo.OptIntervalo.SelectedIndex = 0

		'Gestion Contraseñas
		gbConfiguracionPwd.Enabled = ChkSeguridadContraseñas.Checked

		'Consulta de precios con F4
		CboConsultaConF4.Enabled = ChkPreciosConF4.Checked
		CboF4Campo1.Enabled = Not ChkF4TodasListas.Checked
		CboF4Campo2.Enabled = Not ChkF4TodasListas.Checked

		With CboF4Campo1
			.Properties.Items.Clear()
			.Properties.Items.Add("Precio 1")
			.Properties.Items.Add("Precio 2")
			.Properties.Items.Add("Precio 3")
			.Properties.Items.Add("Precio 4")
			.Properties.Items.Add("Precio 5")
			.Properties.Items.Add("Precio 6")
			.Properties.Items.Add("Precio 7")
			.Properties.Items.Add("Precio 8")
			'.Properties.Items.Add("")
		End With

		With CboF4Campo2
			.Properties.Items.Clear()
			.Properties.Items.Add("Precio 1")
			.Properties.Items.Add("Precio 2")
			.Properties.Items.Add("Precio 3")
			.Properties.Items.Add("Precio 4")
			.Properties.Items.Add("Precio 5")
			.Properties.Items.Add("Precio 6")
			.Properties.Items.Add("Precio 7")
			.Properties.Items.Add("Precio 8")
			'.Properties.Items.Add("")
		End With

		If Cl_VariablesGlobales.IdAplicativo = 4 Then
			ChkTempXUsuario.Visible = True
		End If

		'Se valida si esta activa la auditoria para activar la opcion de eliminar la auditoria
		If Cl_FuncionesBD.GetCampoTablaString("TblOpciones", "idOpcion", "WHERE idOpcion <> 0 and auditoria = 1") = Nothing Then
			GbAuditoria.Enabled = False
			LblAuditoria.ToolTip = "Para esta funcionalidad debe tener activa la auditoria"

			If ChkEliminaAu.Checked = True Then
				Cl_FuncionesBD.actualizaCampoEmpresa("bitEliminaAuditoria", "0")
			End If

			LblAuditoria.Cursor = Cursors.Help
		Else

			GbAuditoria.Enabled = True
			LblAuditoria.ToolTip = ""
			LblAuditoria.Cursor = Cursors.Arrow
		End If

		If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then

		End If

		'Activar opciones de barra
		'Cl_GeneralNomina.ActivarOperacionesBarra(Me.HgiNavegar1, "4")
	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Try
			Me.Text = "Parametros Generales"

			CMD = New Cl_EjecutarSQL(1)
			LECTOR = New BindingSource
			LECTOR.DataSource = CMD.SelectSqlDataSet(CtrlForma.SqlDatos, "TB1").Tables("TB1")
			LECTOR.MoveFirst()

			CMD.ds.Tables("TB1").Columns("DecimalesCon").DefaultValue = 0
			CMD.ds.Tables("TB1").Columns("FechaActualDoc").DefaultValue = 1
			CMD.ds.Tables("TB1").Columns("FechaAct").DefaultValue = Date.Now


			'Enlace de datos
			HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Empresa", True))
			HgiLogo.PicFoto.DataBindings.Add(New Binding("Image", LECTOR, "Logo", True))
			Imagen1.PicFoto.DataBindings.Add(New Binding("Image", LECTOR, "Logo1", True))
			MargenSup.DataBindings.Add(New Binding("Text", LECTOR, "MargenSup", True))
			MargenInf.DataBindings.Add(New Binding("Text", LECTOR, "MargenInf", True))
			MargenIzq.DataBindings.Add(New Binding("Text", LECTOR, "MargenIzq", True))
			MargenDer.DataBindings.Add(New Binding("Text", LECTOR, "MargenDer", True))
			ChkAgrupaSeccion.DataBindings.Add(New Binding("Checked", LECTOR, "AgrupaSeccion", True))
			TxtFormatoIValor.DataBindings.Add(New Binding("Text", LECTOR, "FormatoIValor", True))
			TxtFormatoICantidad.DataBindings.Add(New Binding("Text", LECTOR, "FormatoICantidad", True))
			TxtFormatoIPrecio.DataBindings.Add(New Binding("Text", LECTOR, "FormatoIPrecio", True))
			TxtFuenteInfNom1.DataBindings.Add(New Binding("Text", LECTOR, "FuenteInfNom", True))
			TxtFuenteInfTam.DataBindings.Add(New Binding("Text", LECTOR, "FuenteInfTam", True))
			TxtFuenteDocNom.DataBindings.Add(New Binding("Text", LECTOR, "FuenteDocNom", True))
			TxtFuenteDocTam.DataBindings.Add(New Binding("Text", LECTOR, "FuenteDocTam", True))
			TxtFuenteInfNomPOS.DataBindings.Add(New Binding("Text", LECTOR, "FuenteInfNomPOS", True))
			TxtFuenteInfTamPOS.DataBindings.Add(New Binding("Text", LECTOR, "FuenteInfTamPOS", True))
			TxtRutaTemp.DataBindings.Add(New Binding("Text", LECTOR, "RutaTempo", True))
			TxtRutaCopias.DataBindings.Add(New Binding("Text", LECTOR, "RutaCopias", True))
			TxtRutaCDR.DataBindings.Add(New Binding("Text", LECTOR, "RutaCdr", True))
			TxtRutaImagenes.DataBindings.Add(New Binding("Text", LECTOR, "RutaImagenes", True))
			TxtRutaDocumentos.DataBindings.Add(New Binding("Text", LECTOR, "RutaDocumentos", True))
			TxtTiempoTareas.DataBindings.Add(New Binding("Text", LECTOR, "TiempoTareas", True))
			TxtDiasCopia.DataBindings.Add(New Binding("Text", LECTOR, "DiasCopia", True))
			ChkProcesosAdm.DataBindings.Add(New Binding("Checked", LECTOR, "ProcesosAdm", True))
			ChkImagenes.DataBindings.Add(New Binding("Checked", LECTOR, "Imagenes", True))
			ChkEliminaAu.DataBindings.Add(New Binding("Checked", LECTOR, "EliminaAu", True))
			TxtEliminaAu.DataBindings.Add(New Binding("Text", LECTOR, "MesesEliminaAu", True))

			With CboListaPuntos
				.DataBindings.Add("EditValue", LECTOR, "TipoPuntos")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoPuntos")
				.Inicializa1()
			End With

			'Grilla
			TxtGridAltoTit.DataBindings.Add(New Binding("Text", LECTOR, "GridAltoTit", True))
			TxtGridAltoFila.DataBindings.Add(New Binding("Text", LECTOR, "GridAltoFila", True))
			ChkAutoAncho.DataBindings.Add(New Binding("Checked", LECTOR, "GridAltoAnchar", True))
			CboColorPar.DataBindings.Add(New Binding("EditValue", LECTOR, "GridColorPar", True))
			CboColorImpar.DataBindings.Add(New Binding("EditValue", LECTOR, "GridColorImPar", True))


			'Reglas Generales
			ChkLogoEnInformes.DataBindings.Add(New Binding("Checked", LECTOR, "LogoEnInformes", True))
			ChkPlantillaDefault.DataBindings.Add(New Binding("Checked", LECTOR, "PlantillaDefault", True))
			ChkAutoGuardar.DataBindings.Add(New Binding("Checked", LECTOR, "AutoGuardar", True))
			ChkPermiteDatoCeroDoc.DataBindings.Add(New Binding("Checked", LECTOR, "PermiteDatoCero", True))
			ChkPermiteDatoCeroTbl.DataBindings.Add(New Binding("Checked", LECTOR, "PermiteDatoCeroTbl", True))
			ChkMaximizaConsulta.DataBindings.Add(New Binding("Checked", LECTOR, "MaximizaConsulta", True))
			RGModoGral1.DataBindings.Add(New Binding("EditValue", LECTOR, "ModoGral", True))


			'Maestros
			ChkConcatenaNombre.DataBindings.Add(New Binding("Checked", LECTOR, "ConcatenaNombreTercero", True))
			ChkSeguridadEnCampos.DataBindings.Add(New Binding("Checked", LECTOR, "SeguridadEnCampos", True))
			'Documentos
			TxtSerie.DataBindings.Add(New Binding("Text", LECTOR, "DescSerie", True))
			TxtSerie1.DataBindings.Add(New Binding("Text", LECTOR, "DescSerie1", True))
			TxtSerie2.DataBindings.Add(New Binding("Text", LECTOR, "DescSerie2", True))
			TxtSerie3.DataBindings.Add(New Binding("Text", LECTOR, "DescSerie3", True))
			TxtAutoRetencion.DataBindings.Add(New Binding("Text", LECTOR, "AutoRetencion", True))

			CboFormatoChequeo.DataBindings.Add(New Binding("EditValue", LECTOR, "FormatoChequeo", True))
			CboFormatoTraslado.DataBindings.Add(New Binding("EditValue", LECTOR, "FormatoTraslado", True))

			TxtValidaSerie.DataBindings.Add(New Binding("Text", LECTOR, "ValidaSerie", True))
			TxtValidaSerie1.DataBindings.Add(New Binding("Text", LECTOR, "ValidaSerie1", True))
			TxtValidaSerie2.DataBindings.Add(New Binding("Text", LECTOR, "ValidaSerie2", True))
			TxtValidaSerie3.DataBindings.Add(New Binding("Text", LECTOR, "ValidaSerie3", True))
			ChkReimprimir.DataBindings.Add(New Binding("Checked", LECTOR, "Reimprimir", True))
			ChkDocControlUbicacion.DataBindings.Add(New Binding("Checked", LECTOR, "DocControlUbicacion", True))
			ChkDocConsultaxUsuario.DataBindings.Add(New Binding("Checked", LECTOR, "DocConsultaxUsuario", True))
			TxtDocParametro1.DataBindings.Add(New Binding("Text", LECTOR, "DocumentoParametro1", True))

			ChkGuardarAlImprimir.DataBindings.Add(New Binding("Checked", LECTOR, "GrabaralImprimir", True))
			ChkInteresesEnTotal.DataBindings.Add(New Binding("Checked", LECTOR, "InteresesEnTotal", True))
			ChkFechaActualDoc1.DataBindings.Add(New Binding("Checked", LECTOR, "FechaActualDoc", True))
			ChkTotalizaCantidad.DataBindings.Add(New Binding("Checked", LECTOR, "TotalizaCantidad", True))
			ChkExportarAlImprimir.DataBindings.Add(New Binding("Checked", LECTOR, "ExportarAlImprimir", True))
			ChkCasoAuto.DataBindings.Add(New Binding("Checked", LECTOR, "CasoAuto", True))
			ChkDescLista.DataBindings.Add(New Binding("Checked", LECTOR, "DescLista", True))
			ChkCreaMaestroDoc.DataBindings.Add(New Binding("Checked", LECTOR, "CreaMaestroDoc", True))
			TblIvaGeneral.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "IvaGeneral", True))

			'Inventario
			ChkKardexDefecto.DataBindings.Add(New Binding("Checked", LECTOR, "KardexDef", True))
			RgrKardex.DataBindings.Add(New Binding("EditValue", LECTOR, "KardexAut", True))
			RgInventarioValuacion.DataBindings.Add(New Binding("EditValue", LECTOR, "ValuacionInventario", True))
			ChkPrimeroEntradas.DataBindings.Add(New Binding("Checked", LECTOR, "PEntradas", True))
			ChkInvLote.DataBindings.Add(New Binding("Checked", LECTOR, "ILote", True))
			TxtInvDesLote.DataBindings.Add(New Binding("Text", LECTOR, "NLote", True))
			ChkLoteFechaVence1.DataBindings.Add(New Binding("Checked", LECTOR, "FechaLote", True))
			ChkCostoLote.DataBindings.Add(New Binding("Checked", LECTOR, "CostoLote", True))
			ChkInvTalla.DataBindings.Add(New Binding("Checked", LECTOR, "ITalla", True))
			TxtInvDesTalla.DataBindings.Add(New Binding("Text", LECTOR, "IDTalla", True))
			ChkInvColor.DataBindings.Add(New Binding("Checked", LECTOR, "IColor", True))
			TxtInvDesColor.DataBindings.Add(New Binding("Text", LECTOR, "IDColor", True))
			ChkSaldoUbicacion.DataBindings.Add(New Binding("Checked", LECTOR, "SaldoUbicacion", True))
			ChkPasaSaldoCero.DataBindings.Add(New Binding("Checked", LECTOR, "SaldoCero", True))
			ChkValidaCosteoSalidas.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaCosteoSalidas", True))
			ChkCostoSaldoNegativo.DataBindings.Add(New Binding("Checked", LECTOR, "CostoSaldoNegativo", True))
			ChkInvFactor.DataBindings.Add(New Binding("Checked", LECTOR, "IFactor", True))
			ChkInvUbicacion.DataBindings.Add(New Binding("Checked", LECTOR, "IUbicacion", True))
			ChkInvPeso.DataBindings.Add(New Binding("Checked", LECTOR, "InvPeso", True))
			ChkEanLoteAuto.DataBindings.Add(New Binding("Checked", LECTOR, "EanLoteAuto", True))
			ChkDiasLote.DataBindings.Add(New Binding("Checked", LECTOR, "DiasLote", True))
			ChkInvUltUbicacion.DataBindings.Add(New Binding("Checked", LECTOR, "InvUltUbicacion", True))
			ChkInvUsuario.DataBindings.Add(New Binding("Checked", LECTOR, "InvUsuario", True))
			ChkCostoXBodega.DataBindings.Add(New Binding("Checked", LECTOR, "CostoBodega", True))

			'Pedidos
			ChkPedidosPorBodega.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosXBodega", True))
			ChkPedidosPorLote.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosXLote", True))
			ChkPedidosPorTalla.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosXTalla", True))
			ChkPedidosPorColor.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosXColor", True))
			ChkPedidosPorSerie.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosXSerie", True))
			ChkPedidosPorSerie1.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosXSerie1", True))
			ChkPedidosPorDocumento.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosXDctoRef", True))
			ChkPedidosPorVinculado.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosXVinculado", True))
			ChkPedidosSoloSaldos.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosSoloSaldo", True))
			ChkPedidosParciales.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosParcial", True))
			ChkPedidosIniciaEnPeriodo.DataBindings.Add(New Binding("Checked", LECTOR, "PedidoIniciaEnPeriodo", True))
			ChkPedidosIgnoraNegativos.DataBindings.Add(New Binding("Checked", LECTOR, "PedidoIgnoraNegativos", True))
			ChkPedidosSolotercero.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosSolotercero", True))
			ChkPedidosCargaCeros.DataBindings.Add(New Binding("Checked", LECTOR, "PedidoCargaCeros", True))
			RgCtlExistenciasPedidos.DataBindings.Add(New Binding("EditValue", LECTOR, "CtlExistenciasPedidos", True))


			'Impuestos
			ChkRetencionProducto.DataBindings.Add(New Binding("Checked", LECTOR, "RetencionPorProducto", True))
			ChkNoManejaBasesReteFte.DataBindings.Add(New Binding("Checked", LECTOR, "NoManejaBasesReteFte", True))
			ChkNoManejaBasesReteIva1.DataBindings.Add(New Binding("Checked", LECTOR, "NoManejaBasesReteIva", True))

			'cartera
			With RGCarteraFormaCxC
				.DataBindings.Add(New Binding("EditValue", LECTOR, "FormaCarteraCxC", True))
				If Cl_VariablesGlobales.IdEdicion <= 1 Then
					.Properties.Items(1).Enabled = False
				End If
				If Cl_VariablesGlobales.IdEdicion <= 2 Then
					.Properties.Items(2).Enabled = False
					.Properties.Items(3).Enabled = False
				End If

			End With

			With RGCarteraFormaCxP
				.DataBindings.Add(New Binding("EditValue", LECTOR, "FormaCarteraCxP", True))
				If Cl_VariablesGlobales.IdEdicion <= 1 Then
					.Properties.Items(1).Enabled = False
				End If
				If Cl_VariablesGlobales.IdEdicion <= 2 Then
					.Properties.Items(2).Enabled = False
					.Properties.Items(3).Enabled = False
				End If
			End With


			ChkIniciaPeriodo.DataBindings.Add(New Binding("Checked", LECTOR, "IniciaCarteraPeriodo", True))


			'ChkGeneracionAutomatica1.DataBindings.Add(New Binding("Checked", LECTOR, "CarteraGeneracionAutomatica", True))
			RgControlCupoCr.DataBindings.Add(New Binding("EditValue", LECTOR, "ControlCupoCartera", True))
			ChkCupoPorDependencia.DataBindings.Add(New Binding("Checked", LECTOR, "CupoXDependencia", True))
			ChkPedidosEnCupoCartera.DataBindings.Add(New Binding("Checked", LECTOR, "PedidosEnCupoCartera", True))
			RgControlDiasCartera.DataBindings.Add(New Binding("EditValue", LECTOR, "ControlDiasCartera", True))
			TxtDiasBloqueoCartera.DataBindings.Add(New Binding("Text", LECTOR, "DiasBloqueoCartera", True))
			ChkDiasPorDependencia.DataBindings.Add(New Binding("Checked", LECTOR, "DiasXDependencia", True))
			ChkDiasPorTr.DataBindings.Add(New Binding("Checked", LECTOR, "DiasXTransaccion", True))
			ChkCarInteresesPorFraccion.DataBindings.Add(New Binding("Checked", LECTOR, "InteresesXFraccion", True))
			ChkCarInteresesEnPago.DataBindings.Add(New Binding("Checked", LECTOR, "InteresesPago", True))
			TxtCarETexto1.DataBindings.Add(New Binding("Text", LECTOR, "ExtractoTexto1", True))
			TxtCarETexto2.DataBindings.Add(New Binding("Text", LECTOR, "ExtractoTexto2", True))
			ChkCarteraEdadXFDo.DataBindings.Add(New Binding("Checked", LECTOR, "EdadXFDoc", True))
			TxtCodProcredito.DataBindings.Add(New Binding("Text", LECTOR, "CodProcredito", True))
			CboCargoCartera.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CargoCartera", True))
			ChkNetearInforme.DataBindings.Add(New Binding("Checked", LECTOR, "NetearInforme", True))
			TxtCodDataCredito.DataBindings.Add(New Binding("Text", LECTOR, "CodDatacredito", True))
			TxtTipoCuenta.DataBindings.Add(New Binding("Text", LECTOR, "TipoCuenta", True))
			TxtTipoEntidad.DataBindings.Add(New Binding("Text", LECTOR, "TipoEntidad", True))
			TxtCodEntidad.DataBindings.Add(New Binding("Text", LECTOR, "CodigoEntidad", True))
			ChkCodeudor.DataBindings.Add(New Binding("Checked", LECTOR, "Codeudor", True))
			ChkPagosSinCartera.DataBindings.Add(New Binding("Checked", LECTOR, "PagosSinCartera", True))
			ChkCarteraPlazoMayor0.DataBindings.Add(New Binding("Checked", LECTOR, "CarteraPlazoMayor0", True))
			ChkTipoCartera.DataBindings.Add(New Binding("Checked", LECTOR, "TipoCartera", True))
			TxtCol1.DataBindings.Add(New Binding("Text", LECTOR, "Col1", True))
			TxtCol1_1.DataBindings.Add(New Binding("Text", LECTOR, "Col1_1", True))
			TxtCol2.DataBindings.Add(New Binding("Text", LECTOR, "Col2", True))
			TxtCol2_1.DataBindings.Add(New Binding("Text", LECTOR, "Col2_1", True))
			TxtCol3.DataBindings.Add(New Binding("Text", LECTOR, "Col3", True))
			TxtCol3_1.DataBindings.Add(New Binding("Text", LECTOR, "Col3_1", True))
			TxtCol4.DataBindings.Add(New Binding("Text", LECTOR, "Col4", True))
			TxtCol4_1.DataBindings.Add(New Binding("Text", LECTOR, "Col4_1", True))
			TxtCol5.DataBindings.Add(New Binding("Text", LECTOR, "Col5", True))
			TxtCol5_1.DataBindings.Add(New Binding("Text", LECTOR, "Col5_1", True))
			TxtCol6.DataBindings.Add(New Binding("Text", LECTOR, "Col6", True))
			ChkInfoColumnas.DataBindings.Add(New Binding("Checked", LECTOR, "NumeroColumnas", True))

			'Causaciones
			ChkCausacionImpuestosDet.DataBindings.Add(New Binding("Checked", LECTOR, "CausacionImpuestos", True))
			ChkCausacionClaseDet.DataBindings.Add(New Binding("Checked", LECTOR, "CausacionClaseEnDetalle", True))
			ChkRteIcaDet.DataBindings.Add(New Binding("Checked", LECTOR, "ReteIcaDetalle", True))

			'ensamble
			ChkEnsambleRecalculaPrecio.DataBindings.Add(New Binding("Checked", LECTOR, "EnsambleRecalculaPrecio", True))
			ChkEnsambleRecalculaCosto.DataBindings.Add(New Binding("Checked", LECTOR, "EnsambleRecalculaCosto", True))


			' Comisiones
			ChkComisionRecProcedimiento.DataBindings.Add(New Binding("Checked", LECTOR, "ComisionRecProC", True))
			ChkcomisionesFechaVence.DataBindings.Add(New Binding("Checked", LECTOR, "ComisionFechaVence", True))
			ChkComisionesRestaNotas.DataBindings.Add(New Binding("Checked", LECTOR, "RestaNotasComisiones", True))
			ChkComisionesImpRecaudoCero.DataBindings.Add(New Binding("Checked", LECTOR, "ImprimeComisionCero", True))

			'Reliquida precios
			RgReliquidaPrecio.DataBindings.Add(New Binding("EditValue", LECTOR, "FormaReliquida", True))
			ChkUsarValorDoc.DataBindings.Add(New Binding("Checked", LECTOR, "UsarValorDoc", True))
			ChkIncluyeIvaF12.DataBindings.Add(New Binding("Checked", LECTOR, "IncluyeIvaF12", True))

			'Manejo de Presupuesto
			RgManPresupuesto.DataBindings.Add(New Binding("EditValue", LECTOR, "ManPresupuesto", True))

			'Edi
			RgEdiDocPedido.DataBindings.Add(New Binding("EditValue", LECTOR, "EdiDocPedido", True))
			ChkEdiCambiaPrecio.DataBindings.Add(New Binding("Checked", LECTOR, "EdiCambiaPrecio", True))
			CboEdiCantidadPedidos.DataBindings.Add(New Binding("EditValue", LECTOR, "EdiCantidadPedido", True))

			'Wap
			CboFormatoWap.DataBindings.Add(New Binding("EditValue", LECTOR, "WapFormato", True))



			With CboValDoc1
				.DataBindings.Add("EditValue", LECTOR, "DocVal1")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("DocVal")
				.Inicializa1()

			End With

			With CboValDoc2
				.DataBindings.Add("EditValue", LECTOR, "DocVal2")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("DocVal")
				.Inicializa1()

			End With

			With CboValDoc3
				.DataBindings.Add("EditValue", LECTOR, "DocVal3")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("DocVal")
				.Inicializa1()

			End With

			With CboValDoc4
				.DataBindings.Add("EditValue", LECTOR, "DocVal4")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("DocVal")
				.Inicializa1()

			End With

			ChkDocValSt.DataBindings.Add(New Binding("Checked", LECTOR, "DocValSt", True))

			'Propiedad horizontal
			With CbmPhTerceroAux
				.DataBindings.Add("EditValue", LECTOR, "PhTerceroAux")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoTercerosLocal")
				.Inicializa1()
			End With
			ChkPhFacturaxInmueble.DataBindings.Add(New Binding("Checked", LECTOR, "PhFacturaxInmueble", True))
			CboFormatoVotosPH1.DataBindings.Add("EditValue", LECTOR, "FormatoVotosPh", True)
			TxtTiempoAsamblea.DataBindings.Add("EditValue", LECTOR, "TiempoAsamblea", True)
			ChkSepararIntereses.DataBindings.Add(New Binding("Checked", LECTOR, "SepararIntereses", True))

			With CboIncentivoModo
				.DataBindings.Add("EditValue", LECTOR, "IncentivoModo")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ModoIncentivo")
				.Inicializa1()
			End With
			TxtIntIncentivoPorDia.DataBindings.Add("EditValue", LECTOR, "IncentivoPorDia", True)
			TxTIntIncentivoPorFestivo.DataBindings.Add("EditValue", LECTOR, "IncentivoPorFestivo", True)
			TblIncentivoProducto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "IncentivoProducto", True))
			'ChkPh.DataBindings.Add(New Binding("Checked", LECTOR, "Ph", True))
			ChkOperacionIncentivo.DataBindings.Add(New Binding("Checked", LECTOR, "OperacionIncentivo", True))

			' Personalizacion
			With CboPersonalizacion
				.DataBindings.Add("EditValue", LECTOR, "Ph")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("Personalizacion")
				.Inicializa1()
			End With

			' Facturacion Elactronica
			'With CboURLProvFacturaE
			'    .DataBindings.Add("EditValue", LECTOR, "EstadoFacturaE")
			'    .Properties.DisplayMember = "Descripcion"
			'    .Properties.ValueMember = "Codigo"
			'    .Properties.DataSource = Cl_Funciones.GetDatosFijos("FacturacionElectronica")
			'    .Inicializa1()
			'End With

			'Terceros
			TerDato0.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDato0", True))
			TxtTerDato1.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDato1", True))

			TerDato2.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDato2", True))
			TerDato3.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDato3", True))
			TerDato4.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDato4", True))
			TerDato5.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDato5", True))
			TerDato6.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDato6", True))
			TerDato7.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDato7", True))
			TxtTerDatoN1.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDaton1", True))
			TxtTerDatoN2.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDaton2", True))
			ChkTerceroConsultaDato1.DataBindings.Add(New Binding("Checked", LECTOR, "TerceroConsultaDato1", True))
			HgiChkMaestrosMemoria.DataBindings.Add(New Binding("Checked", LECTOR, "MaestrosMemoria", True))
			ChkConsultaInactivos.DataBindings.Add(New Binding("Checked", LECTOR, "ConsultaInactivos", True))


			TerADato0.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDato0", True))
			TerADato1.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDato1", True))
			TerADato2.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDato2", True))
			TerADato3.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDato3", True))
			TerADato4.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDato4", True))
			TerADato5.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDato5", True))
			TerADato6.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDato6", True))
			TerADato7.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDato7", True))
			TerADatoN1.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDatoN1", True))
			TerADatoN2.DataBindings.Add(New Binding("Text", LECTOR, "TerceroAnchoDatoN2", True))
			TerContacto1.DataBindings.Add(New Binding("Text", LECTOR, "TerceroContacto1", True))
			TerContacto2.DataBindings.Add(New Binding("Text", LECTOR, "TerceroContacto2", True))
			TerContacto3.DataBindings.Add(New Binding("Text", LECTOR, "TerceroContacto3", True))
			TerContacto4.DataBindings.Add(New Binding("Text", LECTOR, "TerceroContacto4", True))
			TerContacto5.DataBindings.Add(New Binding("Text", LECTOR, "TerceroContacto5", True))
			TxtTerParametro1.DataBindings.Add(New Binding("Text", LECTOR, "Terceroparametro1", True))
			TxtTerParametro2.DataBindings.Add(New Binding("Text", LECTOR, "Terceroparametro2", True))
			TxtTerParametro3.DataBindings.Add(New Binding("Text", LECTOR, "Terceroparametro3", True))
			TxtTerParametro4.DataBindings.Add(New Binding("Text", LECTOR, "Terceroparametro4", True))
			TxtTerParametro5.DataBindings.Add(New Binding("Text", LECTOR, "Terceroparametro5", True))


			TxtProdDato1a.DataBindings.Add(New Binding("Text", LECTOR, "ProductoDato1", True))
			TxtProdDato2.DataBindings.Add(New Binding("Text", LECTOR, "ProductoDato2", True))
			TxtProdDato3.DataBindings.Add(New Binding("Text", LECTOR, "ProductoDato3", True))
			TxtProdDato4.DataBindings.Add(New Binding("Text", LECTOR, "ProductoDato4", True))
			TxtProdDato5.DataBindings.Add(New Binding("Text", LECTOR, "ProductoDato5", True))
			TxtProdDato6.DataBindings.Add(New Binding("Text", LECTOR, "ProductoDato6", True))
			TxtProdDato7.DataBindings.Add(New Binding("Text", LECTOR, "ProductoDato7", True))
			TxtProdDato8.DataBindings.Add(New Binding("Text", LECTOR, "ProductoDato8", True))
			TxtProdDato9.DataBindings.Add(New Binding("Text", LECTOR, "ProductoDato9", True))
			TxtProdADato1.DataBindings.Add(New Binding("Text", LECTOR, "ProductoAnchoDato1", True))
			TxtProdADato2.DataBindings.Add(New Binding("Text", LECTOR, "ProductoAnchoDato2", True))
			TxtProdADato3.DataBindings.Add(New Binding("Text", LECTOR, "ProductoAnchoDato3", True))
			TxtProdADato4.DataBindings.Add(New Binding("Text", LECTOR, "ProductoAnchoDato4", True))
			TxtProdADato5.DataBindings.Add(New Binding("Text", LECTOR, "ProductoAnchoDato5", True))
			TxtProdADato6.DataBindings.Add(New Binding("Text", LECTOR, "ProductoAnchoDato6", True))
			TxtProdADato7.DataBindings.Add(New Binding("Text", LECTOR, "ProductoAnchoDato7", True))
			TxtProdADato8.DataBindings.Add(New Binding("Text", LECTOR, "ProductoAnchoDato8", True))
			TxtProdADato9.DataBindings.Add(New Binding("Text", LECTOR, "ProductoAnchoDato9", True))
			TxtProdParametro1a.DataBindings.Add(New Binding("Text", LECTOR, "ProductoParametro1", True))
			TxtProdParametro2.DataBindings.Add(New Binding("Text", LECTOR, "ProductoParametro2", True))
			TxtProdParametro3.DataBindings.Add(New Binding("Text", LECTOR, "ProductoParametro3", True))
			TxtProdParametro4.DataBindings.Add(New Binding("Text", LECTOR, "ProductoParametro4", True))
			TxtProdParametro5.DataBindings.Add(New Binding("Text", LECTOR, "ProductoParametro5", True))
			TxtProdParametro6.DataBindings.Add(New Binding("Text", LECTOR, "ProductoParametro6", True))
			TxtEmplParametro1.DataBindings.Add(New Binding("Text", LECTOR, "EmpleadoParametro1", True))
			ChkProductoConsultaCodAlt.DataBindings.Add(New Binding("Checked", LECTOR, "ProductoConsultaCodAlt", True))
			CboProductoFormatoI.DataBindings.Add("EditValue", LECTOR, "FormatoProducto", True)
			CboTerceroFormato.DataBindings.Add("EditValue", LECTOR, "FormatoTercero", True)
			CboTerceroFormatoPuntos.DataBindings.Add("EditValue", LECTOR, "FormatoTerceroPuntos", True)
			With CboLabel1Doc1
				.DataBindings.Add("EditValue", LECTOR, "Label1Doc")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("MuestraLabelDoc")
				.Inicializa1()

			End With

			With CboLabel2Doc1
				.DataBindings.Add("EditValue", LECTOR, "Label2Doc")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("MuestraLabelDoc")
				.Inicializa1()

			End With
			With CboLabel3Doc
				.DataBindings.Add("EditValue", LECTOR, "Label3Doc")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("MuestraLabelDoc")
				.Inicializa1()

			End With

			CboF4Campo1.DataBindings.Add(New Binding("Text", LECTOR, "F4Dato1", True))
			CboF4Campo2.DataBindings.Add(New Binding("Text", LECTOR, "F4Dato2", True))
			ChkPreciosConF4.DataBindings.Add(New Binding("Checked", LECTOR, "F4ListasDePrecio", True))
			ChkF4TodasListas.DataBindings.Add(New Binding("Checked", LECTOR, "F4TodasLasListas", True))

			'CboMuestraDato.DataBindings.Add(New Binding("Text", LECTOR, "MostrarParamDoc", True))
			CboF6Campo1.DataBindings.Add(New Binding("Text", LECTOR, "F8Dato1", True))
			CboF6Campo2.DataBindings.Add(New Binding("Text", LECTOR, "F8Dato2", True))

			ChkF6SoloBodega.DataBindings.Add(New Binding("Checked", LECTOR, "F8SoloBodega", True))
			ChkF6TodasListas.DataBindings.Add(New Binding("Checked", LECTOR, "F6TodasListas", True))
			ChkProductosSinSaldoF6.DataBindings.Add(New Binding("Checked", LECTOR, "F6ProductosSinSaldo", True))
			TxtFormatoCantidadA.DataBindings.Add(New Binding("Text", LECTOR, "FormatoCantidadA", True))
			TxtFormatoValorA.DataBindings.Add(New Binding("Text", LECTOR, "FormatoValorA", True))
			TxtFormatoValorAD.DataBindings.Add(New Binding("Text", LECTOR, "FormatoValorAD", True))
			TxtFormatoPrecioA.DataBindings.Add(New Binding("Text", LECTOR, "FormatoPrecio", True))
			TxtDecimalesValorA.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesAdm", True))
			TxtDecimalesValorAD.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesAdmD", True))
			TxtDecimalesCan.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesCan", True))
			TxtDecimalesPrecio.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesPrecio", True))
			TxtDecimalesPorcentaje.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesPorcentaje", True))
			TxtFormatoPorcentaje.DataBindings.Add(New Binding("EditValue", LECTOR, "FormatoPorcentaje", True))
			TxtDecimalesVotos.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesVotos", True))


			'Contabilidad
			ChkCEnLinea.DataBindings.Add(New Binding("Checked", LECTOR, "InterfazLinea", True))
			'ChkActualizaDescuadrado.DataBindings.Add(New Binding("Checked", LECTOR, "ActualizaDescuadrado", True))
			'ChkMensajeDescuadrado.DataBindings.Add(New Binding("Checked", LECTOR, "MensajeDescuadrado", True))
			ChkCuadraDocumentos.DataBindings.Add(New Binding("Checked", LECTOR, "CuadraDoc", True))
			ChkDescuadreInterfaz.DataBindings.Add(New Binding("Checked", LECTOR, "DescuadreInterfaz", True))
			ChkMaestrosXEmpresa.DataBindings.Add(New Binding("Checked", LECTOR, "MaestrosXEmpresa", True))
			ChkPasaValorCero.DataBindings.Add(New Binding("Checked", LECTOR, "PasaValorCero", True))
			TblRepLegal.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "RepLegal", True))
			TblContador.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Contador", True))
			TblTerceroDian.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDian", True))
			TblRevisorFiscal.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "RevisorFiscal", True))
			TblDetCarteraCuentaGasto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "DetCarteraCtaGasto", True))
			TblDetCarteraCuentaDeterioro.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "DetCarteraCtaDeterioro", True))

			TxtFormatoValorC.DataBindings.Add(New Binding("Text", LECTOR, "FormatoValorC", True))

			CboFormatoCon.DataBindings.Add("EditValue", LECTOR, "FormatoCon", True)
			SpnDecimalesValorC.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesCon", True))
			ChkIndirectosXTercero1.DataBindings.Add(New Binding("Checked", LECTOR, "IndirectosXtercero", True))
			'ChkDiferidosCuentaControl.DataBindings.Add(New Binding("Checked", LECTOR, "DiferidosCuentaControl", True))
			ChkConTercero2.DataBindings.Add(New Binding("Checked", LECTOR, "Tercero2", True))
			ChkActualizaValorConBase.DataBindings.Add(New Binding("Checked", LECTOR, "ActualizaValorConBase", True))
			TxtDesActParametro1.DataBindings.Add(New Binding("Text", LECTOR, "NombreActParametro1", True))
			' TipoArchivoPlana
			With CboTipoArchivoPlano
				.DataBindings.Add("EditValue", LECTOR, "TipoArchivoPlano")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoArchivoPlano")
				.Inicializa1()
			End With

			' bloqueo de documentos
			With CboBloqueoDocumentoInterfaz
				.DataBindings.Add("EditValue", LECTOR, "BloqueoDocumentoInterfaz")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("BloqueoDocumentoInterfaz")
				.Inicializa1()
			End With

			'nomina
			TxtPeriodosNom.DataBindings.Add(New Binding("Text", LECTOR, "PeriodosNom", True))
			RGIntervalo.DataBindings.Add(New Binding("EditValue", LECTOR, "Intervalo", True))
			ChkTiempoLaboradoPeriodo.DataBindings.Add(New Binding("Checked", LECTOR, "NovedadesPeriodo", True))
			ChkLiqPorFecha.DataBindings.Add(New Binding("Checked", LECTOR, "LiqPorFecha", True))
			ChkCuentaDia31Vac.DataBindings.Add(New Binding("Checked", LECTOR, "CuentaDia31Vac", True))
			ChkPagaDia31Vac.DataBindings.Add(New Binding("Checked", LECTOR, "PagaDia31Vac", True))
			RGCargaVac.DataBindings.Add(New Binding("EditValue", LECTOR, "CargaVac", True))
			RGCargaVacNominaE.DataBindings.Add(New Binding("EditValue", LECTOR, "CargaVacNominaE", True))
			ChkPrimaAuxTte.DataBindings.Add(New Binding("Checked", LECTOR, "PrimaAuxTte", True))
			ChkCesantiasAuxTte.DataBindings.Add(New Binding("Checked", LECTOR, "CesantiasAuxTte", True))
			ChkRecargoNovedad.DataBindings.Add(New Binding("Checked", LECTOR, "RecargoNovedad", True))
			ChkFestivosVacComp1.DataBindings.Add(New Binding("Checked", LECTOR, "FestivosVacComp", True))
			ChkVacAnticipadas.DataBindings.Add(New Binding("Checked", LECTOR, "VacAnticipadas", True))
			ChkFestivoVacaciones.DataBindings.Add(New Binding("Checked", LECTOR, "FestivoVacaciones", True))
			ChkVacOtroPeriodo.DataBindings.Add(New Binding("Checked", LECTOR, "VacOtroPeriodo", True))
			ChkVacPromBasico.DataBindings.Add(New Binding("Checked", LECTOR, "VacPromBasico", True))
			ChkVacacionesNomina.DataBindings.Add(New Binding("Checked", LECTOR, "VacacionesNomina", True))
			ChkVacacionesIBCParafiscales.DataBindings.Add(New Binding("Checked", LECTOR, "VacacionesIBCParafiscales", True))
			ChkDeduccionVacSeg.DataBindings.Add(New Binding("Checked", LECTOR, "DedVacacionesIBC", True))
			ChkRegimenEspPlanU.DataBindings.Add(New Binding("Checked", LECTOR, "RegimenEspecialIBC", True))
			ChkDestajo.DataBindings.Add(New Binding("Checked", LECTOR, "Destajo", True))
			'ChkExoneracionParaf.DataBindings.Add(New Binding("Checked", LECTOR, "ExoneracionParaf", True))
			ChkLey1429.DataBindings.Add(New Binding("Checked", LECTOR, "Ley1429", True))
			ChkLey1607.DataBindings.Add(New Binding("Checked", LECTOR, "Ley1604", True))
			ChkAjustaDias.DataBindings.Add(New Binding("Checked", LECTOR, "AjustaDias", True))
			ChkVacacionesIBCMes.DataBindings.Add(New Binding("Checked", LECTOR, "VacacionesMes", True))
			DatFecha.DataBindings.Add("EditValue", LECTOR, "FechaExoneracion", True)
			ChkEmpleadoIdAlt.DataBindings.Add(New Binding("Checked", LECTOR, "IdentificacionAlt", True))
			ChkFondo.DataBindings.Add(New Binding("Checked", LECTOR, "VlrFondoSolidaridad", True))
			ChkFormulasLiqDef.DataBindings.Add(New Binding("Checked", LECTOR, "FormulasLiqDef", True))
			ChkDeduccionRteFte.DataBindings.Add(New Binding("Checked", LECTOR, "DeduccionRteFte", True))

			TblArp.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Arp", True))
			TblNovedadProducto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "NovedadProducto", True))
			TblProductoSeguridadSocial.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ProductoSeguridadSocial", True))
			TblProdutoPrestacionesSociales.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ProdutoPrestacionesSociales", True))
			TblBasico.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoBasico", True))
			TblBasicoTurno.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoBasicoTurno", True))
			TblCesantias.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoCesantias", True))
			TblIntCesantias.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoIntCesantias", True))
			TblEGInicial.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoEG", True))
			TxtDiasEGInicial.DataBindings.Add(New Binding("Text", LECTOR, "DiasEGInicial", True))
			TblEGFinal.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoEGFinal", True))
			TblLM.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoLM", True))
			TblLNR.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoLNR", True))
			TblAUS.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoAUS", True))
			TblAT.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoAT", True))
			TblVacaciones.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoVacaciones", True))
			TblVacacionesCom.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoVacacionesCom", True))
			TblVacacionesComDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoVacacionesComDef", True))
			TblVacacionesAnt.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoVacacionesAnt", True))
			TblVacAnticipadas.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoVacaAnticipada", True))
			TblPriVacaciones.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoPriVac", True))
			TblApoyoSostenimiento.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoApoyoSostenimiento", True))
			TblPrima.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoPrima", True))
			TblIndemnizacion.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoIndemnizacion", True))
			TblHorasOD.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoHorasOD", True))
			TblHorasON.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoHorasON", True))
			TblHorasFD.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoHorasFD", True))
			TblHorasFN.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoHorasFN", True))
			TblHorasED.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoHorasED", True))
			TblHorasEN.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoHorasEN", True))
			TblHorasEFD.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoHorasEFD", True))
			TblHorasEFN.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoHorasEFN", True))
			CboFormatoPlanillaPago.DataBindings.Add("EditValue", LECTOR, "FormatoPlanillaPago", True)
			CboFormatoCesantias1.DataBindings.Add("EditValue", LECTOR, "FormatoCesantias", True)
			CboFormatoCesantiasAnt.DataBindings.Add("EditValue", LECTOR, "FormatoCesantiasAnt", True)
			CboFormatoPrima.DataBindings.Add("EditValue", LECTOR, "FormatoPrima", True)
			CboFormatoCaso.DataBindings.Add("EditValue", LECTOR, "FormatoCaso", True)
			CboFormatoLiqDef.DataBindings.Add("EditValue", LECTOR, "FormatoLiquidacionDef", True)
			CboFormatoCerLab.DataBindings.Add("EditValue", LECTOR, "FormatoCertificadoLab", True)
			CboFormatoSalCon.DataBindings.Add("EditValue", LECTOR, "FormatoSaldoContable", True)
			ChkCasoValidaContrato.DataBindings.Add(New Binding("Checked", LECTOR, "CasoValidaContrato", True))
			ChkInformacionXEmpresa.DataBindings.Add(New Binding("Checked", LECTOR, "InformacionXEmpresa", True))

			TxtFormatoCantidadN.DataBindings.Add(New Binding("Text", LECTOR, "FormatoCantidadN", True))
			TxtFormatoValorN.DataBindings.Add(New Binding("Text", LECTOR, "FormatoValorN", True))
			SpnDecimalesValorN.DataBindings.Add(New Binding("EditValue", LECTOR, "DecimalesNom", True))
			TxtCondicionEspecial.DataBindings.Add(New Binding("Text", LECTOR, "CondicionEspecial", True))

			With CboTipoAportante
				.DataBindings.Add("EditValue", LECTOR, "TipoAportante")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoAportante")
				.Inicializa1()
			End With

			With CboAportesSLN
				.DataBindings.Add("EditValue", LECTOR, "AportesSLN")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("AporteEnSLN")
				.Inicializa1()
			End With


			With CboNaturalezaJuridica
				.DataBindings.Add("EditValue", LECTOR, "NaturalezaJuridica")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("NaturalezaJuridica")
				.Inicializa1()
			End With

			'Pos
			RgCajonMonedero.DataBindings.Add(New Binding("EditValue", LECTOR, "InterfazCajon", True))
			With CboCajonPuerto
				.DataBindings.Add("EditValue", LECTOR, "CajonPuerto")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerial")
				.Inicializa1()
			End With

			With CboCajonBitsSeg
				.DataBindings.Add("EditValue", LECTOR, "CajonBs")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Descripcion"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialBs")
				.Inicializa1()
			End With

			With CboCajonBitsDatos
				.DataBindings.Add("EditValue", LECTOR, "CajonBDatos")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Descripcion"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialBDatos")
				.Inicializa1()
			End With

			With CboCajonParidad
				.DataBindings.Add("EditValue", LECTOR, "CajonParidad")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialParidad")
				.Inicializa1()
			End With
			With CboCajonBitsParada
				.DataBindings.Add("EditValue", LECTOR, "CajonBParada")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Descripcion"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialBParada")
				.Inicializa1()
			End With


			With CboBalanzaPuerto
				.DataBindings.Add("EditValue", LECTOR, "BalanzaPuerto")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerial")
				.Inicializa1()
			End With

			With CboBalanzaBitsSeg
				.DataBindings.Add("EditValue", LECTOR, "BalanzaBs")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Descripcion"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialBs")
				.Inicializa1()
			End With

			With CboBalanzaBitsDatos
				.DataBindings.Add("EditValue", LECTOR, "BalanzaBDatos")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Descripcion"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialBDatos")
				.Inicializa1()
			End With

			With CboBalanzaParidad1
				.DataBindings.Add("EditValue", LECTOR, "BalanzaParidad")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialParidad")
				.Inicializa1()
			End With
			With CboBalanzaBitsParada
				.DataBindings.Add("EditValue", LECTOR, "BalanzaBParada")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Descripcion"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialBParada")
				.Inicializa1()
			End With

			With CboBalanzaTipo
				.DataBindings.Add("EditValue", LECTOR, "BalanzaTipo")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialTipo")
				.Inicializa1()
			End With

			With CboBalanzaFactor
				.DataBindings.Add("EditValue", LECTOR, "BalanzaFactor")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PuertoSerialFactor")
				.Inicializa1()
			End With
			With CboDestinoPar1
				.DataBindings.Add("EditValue", LECTOR, "POSParametro1Destino")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("POSDestinoParametro1")
				.Inicializa1()
			End With
			With CboDestinoPar2
				.DataBindings.Add("EditValue", LECTOR, "POSParametro2Destino")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("POSDestinoParametro2")
				.Inicializa1()
			End With

			TxtComandoPesa.DataBindings.Add(New Binding("Text", LECTOR, "BalanzaComPesa", True))
			TxtComandoLector.DataBindings.Add(New Binding("Text", LECTOR, "BalanzaComLector", True))
			ChkMostrarBanco.DataBindings.Add(New Binding("Checked", LECTOR, "MostrarBanco", True))
			ChkEnviarCorreoPos.DataBindings.Add(New Binding("Checked", LECTOR, "CorreoPos", True))
			ChkManMesas.DataBindings.Add(New Binding("Checked", LECTOR, "ManMesas", True))
			ChkModificaFPago.DataBindings.Add(New Binding("Checked", LECTOR, "ModificaFpago", True))
			ChkSeparaCuenta.DataBindings.Add(New Binding("Checked", LECTOR, "SeparaCuenta", True))
			ChkCreaMaestroPV.DataBindings.Add(New Binding("Checked", LECTOR, "CreaMaestroPV", True))
			CboFormatoPos.DataBindings.Add("EditValue", LECTOR, "FormatoPos", True)
			TxtPOSParametro1.DataBindings.Add(New Binding("Text", LECTOR, "POSParametro1", True))
			TxtPOSParametro2.DataBindings.Add(New Binding("Text", LECTOR, "POSParametro2", True))
			TxtAnchoImagenTactil.DataBindings.Add(New Binding("Text", LECTOR, "AnchoImagenTactil", True))
			TxtAltoImagenTactil.DataBindings.Add(New Binding("Text", LECTOR, "AltoImagenTactil", True))
			ChkAutoGuardarPos.DataBindings.Add(New Binding("Checked", LECTOR, "AutoGuardarPos", True))
			ChkTempXUsuario.DataBindings.Add(New Binding("Checked", LECTOR, "TempXUsuario", True))
			'Crm
			TxtCrmParametro1.DataBindings.Add(New Binding("Text", LECTOR, "CRMParametro1", True))
			TxtCrmParametro2.DataBindings.Add(New Binding("Text", LECTOR, "CRMParametro2", True))
			TxtAgendaParametro1.DataBindings.Add(New Binding("Text", LECTOR, "CrmParametro3", True))
			ChkMostrarTransDoc.DataBindings.Add(New Binding("Checked", LECTOR, "MostrarTransDoc", True))
			ChkMostrarFecVen.DataBindings.Add(New Binding("Checked", LECTOR, "MostrarFecVen", True))
			ChkModFechas.DataBindings.Add(New Binding("Checked", LECTOR, "ModFechas", True))
			ChkFecha1.DataBindings.Add(New Binding("Checked", LECTOR, "Fecha1", True))
			ChkFecha2.DataBindings.Add(New Binding("Checked", LECTOR, "Fecha2", True))
			ChkFecha3.DataBindings.Add(New Binding("Checked", LECTOR, "Fecha3", True))
			ChkFecha4.DataBindings.Add(New Binding("Checked", LECTOR, "Fecha4", True))
			TxtDesFecha1.DataBindings.Add(New Binding("Text", LECTOR, "DesFecha1", True))
			TxtDesFecha2.DataBindings.Add(New Binding("Text", LECTOR, "DesFecha2", True))
			TxtDesFecha3.DataBindings.Add(New Binding("Text", LECTOR, "DesFecha3", True))
			TxtDesFecha4.DataBindings.Add(New Binding("Text", LECTOR, "DesFecha4", True))
			TxtParametro4.DataBindings.Add(New Binding("Text", LECTOR, "CrmParametro4", True))

			With CboColorEstado
				.DataBindings.Add("EditValue", LECTOR, "ColorEstado")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ColorEstadoCrm")
				.Inicializa1()
			End With
			'ChkFotoAgenda.DataBindings.Add(New Binding("Checked", LECTOR, "FotoAgenda", True))
			'Costo
			'RGValidaCosto.DataBindings.Add(New Binding("EditValue", LECTOR, "ValidaCosto", True))
			ChkPrecioPorCosto.DataBindings.Add(New Binding("Checked", LECTOR, "PrecioPorCosto", True))
			ChkActualizaConPrecio.DataBindings.Add(New Binding("Checked", LECTOR, "ActualizaConPrecio1", True))
			ChkPrecioAuto.DataBindings.Add(New Binding("Checked", LECTOR, "PrecioAuto", True))
			TxtPorPrecio2.DataBindings.Add(New Binding("EditValue", LECTOR, "PorPrecio2", True))
			TxtPorPrecio3.DataBindings.Add(New Binding("EditValue", LECTOR, "PorPrecio3", True))
			TxtPorPrecio4.DataBindings.Add(New Binding("EditValue", LECTOR, "PorPrecio4", True))
			TxtPorPrecio5.DataBindings.Add(New Binding("EditValue", LECTOR, "PorPrecio5", True))
			TxtPorPrecio6.DataBindings.Add(New Binding("EditValue", LECTOR, "PorPrecio6", True))
			TxtPorPrecio7.DataBindings.Add(New Binding("EditValue", LECTOR, "PorPrecio7", True))
			TxtPorPrecio8.DataBindings.Add(New Binding("EditValue", LECTOR, "PorPrecio8", True))
			'ChkIvaEnCosto.DataBindings.Add(New Binding("Checked", LECTOR, "CostoConIva", True))
			ChkIncluyeDescuento.DataBindings.Add(New Binding("Checked", LECTOR, "IncluyeDescuentoEnCosto", True))
			ChkPorDivision.DataBindings.Add(New Binding("Checked", LECTOR, "PorDivision", True))
			ChkPorUtilidadVenta.DataBindings.Add(New Binding("Checked", LECTOR, "PorUtilidadVenta", True))

			'defecto
			ChkDefaultRegAnt.DataBindings.Add(New Binding("Checked", LECTOR, "DefaultReg", True))
			CiudadDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CiudadesDef", True))
			SectorDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "SectoresDef", True))
			TblBancoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "BancosDef", True))
			BarrioDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "BarriosDef", True))
			VendedorDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "VendedoresDef", True))
			TblBodegaDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "BodegasDef", True))
			TipoTerceroDefecto1.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TiposTerceroDef", True))
			EntidadDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "EntidadesDef", True))
			TblFormaPagoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FormasDePagoDef", True))
			TblFormaPagoPSE.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FormaDefPagoPSE", True))
			TblFormaPagoTarjetaCredito.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FormaDefPagoTaCredito", True))
			TblFPAnticipos.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FPAnticipoDef", True))
			TerParametro1Defecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TerParametro1Def", True))
			TerParametro2Defecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TerParametro2Def", True))
			TblTerceroDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TercerosDef", True))
			TblReferenciaDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ReferenciasDef", True))
			TblClaseDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ClasesDef", True))
			TblSucursalDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "SucursalesDef", True))
			TblCCostoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CCostoDef", True))
			TblSubCCostoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "SubCCostoDef", True))
			TblMonedaDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "MonedasDef", True))
			TblProductoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ProductosDef", True))
			TblTiposEventoDef1.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TiposEventoDef", True))
			TblNivelEventoDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "NivelEventoDef", True))
			TblEstadoDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "EstadoDef", True))
			TblEstadoCierre.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "EstadosCierre", True))
			TblTransportadorDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TransportadorDef", True))
			TblLineaDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "LineasDef", True))
			TblGrupoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "GruposDef", True))
			TblUnidadDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "UnidadesDef", True))
			TblTipoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TiposDef", True))
			TblIvaDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "IvasDef", True))
			TblImpuesto1Defecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Impuesto1Def", True))
			TblRetencionFteDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "RetencionFteDef", True))
			TblProdParametro1Defecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TblProdParametro1Def", True))
			TblConceptosPagoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptosPagoDef", True))
			TblConceptoDFDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoPagoDFDef", True))
			TblConceptoMVPDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoPagoMVPDef", True))
			TblActividadDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ActividadDef", True))
			TblCausaDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CausasDef", True))
			TblDiagnosticoDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "DiagnosticosDef", True))
			TblTiposDocDefecto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TiposDocDef", True))
			TblCptoCambioMoneda.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CambioMoneda", True))
			TblCptoCambioMonedaCred.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CambioMonedaCred", True))
			TblCajaDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CajaDef", True))
			TblTrTactilDef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TrTactilDef", True))

			With CboTipoPersona
				.DataBindings.Add("EditValue", LECTOR, "TipoPersonaDef")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoPersona")
				.Inicializa1()

			End With

			Dim CmdL As New Cl_EjecutarSQL
			With CboRegimen
				.DataBindings.Add("EditValue", LECTOR, "RegimenDef")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = CmdL.SelectSql(Cl_Funciones.SqlTabla("TblRegimenTrib", 1, 2))
				.Inicializa1()

			End With

			With CboRedondear
				.DataBindings.Add("EditValue", LECTOR, "Reordenar")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("Redondear")
				.Inicializa1()

			End With

			With CboTipoIdDef
				.DataBindings.Add("EditValue", LECTOR, "TerTipoIdDef")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoId")
				.Inicializa1()

			End With

			TxtTerDireccionDef.DataBindings.Add(New Binding("Text", LECTOR, "TerDireccionDef", True))
			TxtTerEmailDef.DataBindings.Add(New Binding("Text", LECTOR, "TerEmailDef", True))
			TxtTerTelefonoDef.DataBindings.Add(New Binding("Text", LECTOR, "TerTelefonoDef", True))
			TxtTerCodPostalDef.DataBindings.Add(New Binding("Text", LECTOR, "TerCodPostalDef", True))
			ChkReqDireccion.DataBindings.Add(New Binding("Checked", LECTOR, "ReqDireccion", True))
			ChkReqEmail.DataBindings.Add(New Binding("Checked", LECTOR, "ReqEmail", True))
			ChkReqTelefono.DataBindings.Add(New Binding("Checked", LECTOR, "ReqTelefono", True))
			ChkReqCodPostal.DataBindings.Add(New Binding("Checked", LECTOR, "ReqCodPostal", True))

			'Servidor Remoto
			TxtServidorR.DataBindings.Add(New Binding("Text", LECTOR, "ServidorR", True))
			TxtBdR.DataBindings.Add(New Binding("Text", LECTOR, "BdR", True))
			ChkModoAutR.DataBindings.Add(New Binding("Checked", LECTOR, "ModoAutR", True))
			TxtUsuarioR.DataBindings.Add(New Binding("Text", LECTOR, "UsuarioR", True))
			TxtPwdR.DataBindings.Add(New Binding("Text", LECTOR, "PwdR", True))


			'Estructurales
			'ChkVinculadoUnico.DataBindings.Add(New Binding("Checked", LECTOR, "VinculadoUnico", True))

			'CRM

			txtTituloSmart.DataBindings.Add(New Binding("Text", LECTOR, "TituloSmart", True))
			TxtBotonSmart.DataBindings.Add(New Binding("Text", LECTOR, "Boton", True))
			ChkDocTerceroSmart.DataBindings.Add(New Binding("Checked", LECTOR, "VisibleDocTer", True))
			ChkCodEmpresaSmart.DataBindings.Add(New Binding("Checked", LECTOR, "VisibleCodEmp", True))
			ChkCodCompaniaSmart.DataBindings.Add(New Binding("Checked", LECTOR, "VisibleCodCom", True))
			CboColorSmart.DataBindings.Add(New Binding("EditValue", LECTOR, "ColorSmart", True))
			RGCargaVisible.DataBindings.Add(New Binding("EditValue", LECTOR, "CargaVisible", True))
			TxtTiempo.DataBindings.Add(New Binding("Text", LECTOR, "Tiempo", True))
			LogoSmart.PicFoto.DataBindings.Add(New Binding("Image", LECTOR, "LogoSmart", True))
			TxtRutaTerminos.DataBindings.Add(New Binding("Text", LECTOR, "RutaTerminos", True))
			TxtRutaManual.DataBindings.Add(New Binding("Text", LECTOR, "RutaManual", True))
			TxtRutaOtrosTerminos.DataBindings.Add(New Binding("Text", LECTOR, "RutaOtrosTerminos", True))
			TxtOtrosTerminos.DataBindings.Add(New Binding("Text", LECTOR, "OtrosTerminos", True))
			TblTransaccionDocCRM.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TransaccionDocCRM", True))
			TblPerfilCrmUsuarioExterno.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "PerfilCrmUsuarioExterno", True))
			TxtUrlCrm.DataBindings.Add(New Binding("Text", LECTOR, "UrlCrm", True))
			'Movil/Servicios
			TxtTiempoToken.DataBindings.Add(New Binding("Text", LECTOR, "TiempoToken", True))
			ChkMostrarSaldoCero.DataBindings.Add(New Binding("Checked", LECTOR, "MostrarSaldoCero", True))
			ChkEstadoPedidoMovil.DataBindings.Add(New Binding("Checked", LECTOR, "EstadoPedidoMovil", True))
			ChkNotifComprasVendedor.DataBindings.Add(New Binding("Checked", LECTOR, "NotifComprasVendedor", True))
			ChkCargarResumCompras.DataBindings.Add(New Binding("Checked", LECTOR, "CargarResumCompras", True))

			With CboLabelParametro1
				.DataBindings.Add("EditValue", LECTOR, "MovilCampo1")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ParametrosProductoMovil")
				.Inicializa1()
			End With

			With CboLabelParametro2
				.DataBindings.Add("EditValue", LECTOR, "MovilCampo2")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ParametrosProductoMovil")
				.Inicializa1()
			End With

			With CboLabelParametro3
				.DataBindings.Add("EditValue", LECTOR, "MovilCampo3")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ParametrosProductoMovil")
				.Inicializa1()
			End With

			With CboLabelParametro4
				.DataBindings.Add("EditValue", LECTOR, "MovilCampo4")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ParametrosProductoMovil")
				.Inicializa1()
			End With
			With CboTiempoSincronizacion
				.DataBindings.Add("EditValue", LECTOR, "TiempoSincronizacion")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TiempoSincronizacionGps")
				.Inicializa1()
			End With

			With CboPlantilla
				.DataBindings.Add("EditValue", LECTOR, "Plantilla")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PlatillaSmart")
				.Inicializa1()

			End With


			With CboPlantillaEcomerce
				.DataBindings.Add("EditValue", LECTOR, "PlantillaEcomerce")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PlatillaEcomerce")
				.Inicializa1()

			End With

			Dim CMDOpcionesInicio As New Cl_EjecutarSQL
			Dim dt As DataTable = New DataTable()
			Dim i As Integer

			SQL = "Select IdOpcion As Codigo, Descripcion As Descripcion, OpcionPadre as Padre" & vbCrLf
			SQL += "from TblOpciones where IdOpcion Like '12-%' and Menu='SubItem'"
			dt = CMDOpcionesInicio.SelectSql(SQL)

			For i = 0 To dt.Rows.Count - 1
				dt.Rows(i)("Descripcion") = Cl_FuncionesBD.GetOpcionesCampoString(dt.Rows(i)("Padre").ToString(), "Descripcion") & "-" & dt.Rows(i)("Descripcion").ToString()
			Next

			With CboUsuarioInterno
				.DataBindings.Add("EditValue", LECTOR, "UsuarioInterno")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Nothing
				.Properties.DataSource = dt
				.Inicializa1()
			End With

			With CboUsuarioExterno
				.DataBindings.Add("EditValue", LECTOR, "UsuarioExterno")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Nothing
				.Properties.DataSource = dt
				.Inicializa1()
			End With

			HgiNavegar1.DatFechaAct.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaAct", True))

			'E-Commerce
			TblTransaccion.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TransaccionDoc", True))
			TblTercero.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TerceroDoc", True))
			TblVendedor.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "VendedorDoc", True))
			TblBodega.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "BodegaDoc", True))
			TxtRutaFisicaImagenes.DataBindings.Add(New Binding("Text", LECTOR, "RutaFisica", True))
			TxtWhatsapp.DataBindings.Add(New Binding("Text", LECTOR, "Whatsapp", True))

			With HgiProductoEcommerce
				.DataBindings.Add("EditValue", LECTOR, "CodigoProductoEcommerce")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ProductoEcommerce")
				.Inicializa1()
			End With

			With HgiPreferenciaTransportadora
				.DataBindings.Add("EditValue", LECTOR, "PreferenciaTransportadora")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PreferenciaTransportadora")
				.Inicializa1()
			End With


			If Cl_VariablesGlobales.IdEdicion < 3 Then
				GrEnsamble.Enabled = False
			End If


			CtrlForma.EstablecerFormatos()

			'Gestion Contraseñas
			ChkSeguridadContraseñas.DataBindings.Add(New Binding("Checked", LECTOR, "SeguridadContraseñas", True))

			'Filtro por Defecto del Buscar
			Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

			'Enlazar grid
			HgiGrid1.DataSource = LECTOR
			'HgiGrid1.GridView1.Columns("PwdmailEnvio").ColumnEdit = RepositoryItemTextEdit3


			FormatoGrid()
			Try
				CtrlForma.GetImagenes()
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
				Me.Close()
			End Try
			Try
				CtrlForma.GetCorreos()
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
				Me.Close()
			End Try
			Try
				CtrlForma.GetSms()
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
				Me.Close()
			End Try

			Try
				CtrlForma.GetPlantillas()
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
				Me.Close()
			End Try

			Try
				CtrlForma.GetCorreosPos()
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
				Me.Close()
			End Try

			Try
				CtrlForma.GetTemporales()
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
				Me.Close()
			End Try

			Try
				CtrlForma.GetDispositivos1()
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
				Me.Close()
			End Try

			Try
				CtrlForma.GetParametrosContraseña()
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
				Me.Close()
			End Try

			CtrlForma.ToolTip()

			'Enlazar el HgiNavegar
			HgiNavegar1.frm = Me
			HgiNavegar1.AsignarForma()
			Cl_FuncionesForms.CentrarForma(Me)



			'
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub


	''' <summary>
	''' Función que da formato al grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGrid()
		Try
			With HgiGrid1.GridView1
				HgiGrid1.Formatogrid(True)
				HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
			End With
		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' Ordenar
	''' </summary>
	''' <param name="Campo"></param>
	''' <param name="Asc"></param>
	''' <remarks></remarks>
	Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte)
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
	Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
	End Sub
	Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, BolValidar)
	End Sub
#End Region

	Private Sub Fuente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdFuenteInf.Click
		Cl_FuncionesForms.AplicarFuente(TxtFuenteInfNom1.Text, TxtFuenteInfTam.Text)
	End Sub


	Private Sub FuenteDoc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdFuenteDoc.Click
		Cl_FuncionesForms.AplicarFuente(TxtFuenteDocNom.Text, TxtFuenteDocTam.Text)

	End Sub

	Public Sub Posicionar()
		MostrarDatos()
	End Sub


	Public Sub Guardar()
		'TxtPwdM.Text = Cl_FuncionesTexto.Encripta(TxtPwdM.Text)
		'TxtPwdR1.Text = Cl_FuncionesTexto.Encripta(TxtPwdR1.Text)
		If ValidaDatos() Then

			If ChkSeguridadContraseñas.Checked Then
				If Cl_FuncionesBD.GetCampoTablaString("TblParametrosContraseña", "IntIdEmpresa", "where intidEmpresa = 1") = Nothing Then
					CtrlForma.GuardarParametrosContraseñas()
				Else
					CtrlForma.UpdateParametrosContraseña()
				End If
			End If

			HgiNavegar1.Guardar()
			Cl_Funciones.IniciarBarrarProgreso("...Guardando Cambios...", False, False)
			CMDTemporales1.GrabarGrid()
			CMDDispositivos.GrabarGrid()
			If CmdImagenes.ds.Tables("TB1").Rows.Count > 5 Then
				Cl_FuncionesForms.MensajeCritico("No se pueden almacenar mas de 5 imagenes")
			Else
				CmdImagenes.GrabarGrid()
			End If
			CmdCorreos.GrabarGrid()
			CmdSMS.GrabarGrid()
			CmdCorreosPos.GrabarGrid()
			CmdPlantillas.GrabarGrid()
			MostrarDatos()
			Cl_FuncionesBD.actualizaCampoEmpresa("IntSeguridadContraseñas", (Cl_FuncionesBD.GetEmpresaCampoInteger("IntSeguridadContraseñas")).ToString)
			Cl_VariablesGlobales.TipoPuntos = CInt(CboListaPuntos.EditValue.ToString())

			'EstadoSegCampos = Convert.ToBoolean(Cl_FuncionesBD.GetEmpresaCampoByte("IntSeguridadEnCampos"))

			If Not Equals(EstadoSegCampos, ChkSeguridadEnCampos.EditValue) Then

				Dim opcionseg As Integer = 0
				If Equals(ChkSeguridadEnCampos.EditValue, True) Then
					opcionseg = 1
				End If
				CtrlForma.ActualizaSeguridadEnCampos(opcionseg)
			End If
			Cl_Funciones.PararBarraProgreso()

		End If
	End Sub
	Public Sub Editar()
		'Dim a As String
		'a = Cl_FuncionesTexto.DesEncripta(TxtPwdM1.Text)
		'TxtPwdM1.Text = a

		'TxtPwdM1.EditValue = Cl_FuncionesTexto.DesEncripta(CStr(TxtPwdM1.EditValue))
		'TxtPwdR1.Text = Cl_FuncionesTexto.DesEncripta(TxtPwdR1.Text)

		HgiNavegar1.Editar()

		EstadoSegCampos = Convert.ToBoolean(Cl_FuncionesBD.GetEmpresaCampoByte("IntSeguridadEnCampos"))

	End Sub
	Private Sub BtnRutaExport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRutaTempo.Click
		With FolderBrowserDialog1
			.Description = "Carpeta para los Archivos Temporales"
			.SelectedPath = TxtRutaTemp.Text
			.ShowDialog()
			TxtRutaTemp.Text = .SelectedPath

		End With

	End Sub
	Private Sub BtnRutaCopias_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRutaCopias.Click
		With FolderBrowserDialog1
			.Description = "Carpeta para las Copias de Seguridad"
			.SelectedPath = TxtRutaCopias.Text
			.ShowDialog()
			TxtRutaCopias.Text = .SelectedPath

		End With

	End Sub
	Private Sub BtnRutaCdr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRutaCDR.Click
		With FolderBrowserDialog1
			.Description = "Carpeta para los Archivos CDR"
			.SelectedPath = TxtRutaCDR.Text
			.ShowDialog()
			TxtRutaCDR.Text = .SelectedPath

		End With

	End Sub
	Private Sub BtnRutaTerminos_Click(sender As Object, e As EventArgs) Handles BtnRutaTerminos.Click
		Dim ArchivoPdf() As String
		Try
			With OpenFileDialog1

				.DefaultExt = "*.Pdf"
				.Multiselect = False
				.FileName = ""
				.Filter = "Ruta términos y condiciones Pdf (*.Pdf) Then|*.Pdf"

				If .ShowDialog() = DialogResult.OK Then
					ArchivoPdf = .FileNames
					TxtRutaTerminos.Text = ArchivoPdf(0)
				Else
					Exit Sub
				End If
			End With
		Catch ex As Exception

		End Try
	End Sub

	Private Sub BtnRutaDocumentos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRutaDocumentos.Click
		With FolderBrowserDialog1
			.Description = "Carpeta para los Archivos Documentos "
			.SelectedPath = TxtRutaDocumentos.Text
			.ShowDialog()
			TxtRutaDocumentos.Text = .SelectedPath

		End With

	End Sub
	Private Sub DgrImpuestos_Guardar(ByVal sender As Object)
		CMDImp.GrabarGrid()
	End Sub
	Private Function ValidaDatos() As Boolean
		Dim Msg As String = "Dato no Permitido"
		Dim ListaTerceros As String() = {"tercero", "actividad", "sector", "barrio"}
		Dim ListaProductos As String() = {"tercero", "ubicacion"}
		Dim ListaEmpresa As String() = {"sucursal"}
		Dim ListaSeries As String() = {"codigo"}
		Dim ListaC As String() = {" ", ".", ","}
		Dim Posicion As Integer
		'Dim j As Integer
		ValidaDatos = True


		Posicion = Array.IndexOf(ListaTerceros, LCase(TxtTerParametro1.Text))
		If Posicion >= 0 Then
			Tab.SelectedTabPageIndex = 1
			TxtTerParametro1.ErrorText = Msg
			TxtTerParametro1.Focus()
			Return False
		End If


		For Each Caracter As String In ListaC
			Posicion = InStr(LCase(TxtTerParametro1.Text), Caracter)
			If Posicion > 0 Then
				Tab.SelectedTabPageIndex = 1
				TxtTerParametro1.ErrorText = Msg
				TxtTerParametro1.Focus()
				Return False
			End If
		Next

		Posicion = Array.IndexOf(ListaTerceros, LCase(TxtTerParametro2.Text))
		If Posicion >= 0 Then
			Tab.SelectedTabPageIndex = 1
			TxtTerParametro2.ErrorText = Msg
			TxtTerParametro2.Focus()
			ValidaDatos = False
		End If
		For Each Caracter As String In ListaC
			Posicion = InStr(LCase(TxtTerParametro2.Text), Caracter)
			If Posicion > 0 Then
				Tab.SelectedTabPageIndex = 1
				TxtTerParametro2.ErrorText = Msg
				TxtTerParametro2.Focus()
				Return False
			End If
		Next

		Posicion = Array.IndexOf(ListaProductos, LCase(TxtProdParametro1a.Text))
		If Posicion >= 0 Then
			Tab.SelectedTabPageIndex = 1
			TxtProdParametro1a.ErrorText = Msg
			TxtProdParametro1a.Focus()
			ValidaDatos = False
		End If


		For Each Caracter As String In ListaC
			Posicion = InStr(LCase(TxtProdParametro1a.Text), Caracter)
			If Posicion > 0 Then
				Tab.SelectedTabPageIndex = 1
				TxtProdParametro1a.ErrorText = Msg
				TxtProdParametro1a.Focus()
				Return False
			End If
		Next

		Posicion = Array.IndexOf(ListaEmpresa, LCase(TxtEmplParametro1.Text))
		If Posicion >= 0 Then
			Tab.SelectedTabPageIndex = 1
			TxtEmplParametro1.ErrorText = Msg
			TxtEmplParametro1.Focus()
			ValidaDatos = False
		End If


		For Each Caracter As String In ListaC
			Posicion = InStr(LCase(TxtEmplParametro1.Text), Caracter)
			If Posicion > 0 Then
				Tab.SelectedTabPageIndex = 1
				TxtEmplParametro1.ErrorText = Msg
				TxtEmplParametro1.Focus()
				Return False
			End If
		Next

		Posicion = Array.IndexOf(ListaSeries, LCase(TxtSerie.Text))
		If Posicion >= 0 Then
			Tab.SelectedTabPageIndex = 2
			TabAdministrativo.SelectedTabPageIndex = 3
			TxtSerie.ErrorText = Msg
			TxtSerie.Focus()
			ValidaDatos = False
		End If


		For Each Caracter As String In ListaC
			Posicion = InStr(LCase(TxtSerie.Text), Caracter)
			If Posicion > 0 Then
				Tab.SelectedTabPageIndex = 2
				TabAdministrativo.SelectedTabPageIndex = 3
				TxtSerie.ErrorText = Msg
				TxtSerie.Focus()
				Return False
			End If
		Next

		Posicion = Array.IndexOf(ListaSeries, LCase(TxtSerie1.Text))
		If Posicion >= 0 Then
			Tab.SelectedTabPageIndex = 2
			TabAdministrativo.SelectedTabPageIndex = 3
			TxtSerie1.ErrorText = Msg
			TxtSerie1.Focus()
			ValidaDatos = False
		End If


		For Each Caracter As String In ListaC
			Posicion = InStr(LCase(TxtSerie1.Text), Caracter)
			If Posicion > 0 Then
				Tab.SelectedTabPageIndex = 2
				TabAdministrativo.SelectedTabPageIndex = 3

				TxtSerie1.ErrorText = Msg
				TxtSerie1.Focus()
				Return False
			End If
		Next

		Posicion = Array.IndexOf(ListaSeries, LCase(TxtSerie2.Text))
		If Posicion >= 0 Then
			Tab.SelectedTabPageIndex = 2
			TabAdministrativo.SelectedTabPageIndex = 3
			TxtSerie2.ErrorText = Msg
			TxtSerie2.Focus()
			ValidaDatos = False
		End If


		For Each Caracter As String In ListaC
			Posicion = InStr(LCase(TxtSerie2.Text), Caracter)
			If Posicion > 0 Then
				Tab.SelectedTabPageIndex = 2
				TabAdministrativo.SelectedTabPageIndex = 3

				TxtSerie2.ErrorText = Msg
				TxtSerie2.Focus()
				Return False
			End If
		Next

		Posicion = Array.IndexOf(ListaSeries, LCase(TxtSerie3.Text))
		If Posicion >= 0 Then
			Tab.SelectedTabPageIndex = 3
			TabAdministrativo.SelectedTabPageIndex = 3
			TxtSerie3.ErrorText = Msg
			TxtSerie3.Focus()
			ValidaDatos = False
		End If


		For Each Caracter As String In ListaC
			Posicion = InStr(LCase(TxtSerie3.Text), Caracter)
			If Posicion > 0 Then
				Tab.SelectedTabPageIndex = 3
				TabAdministrativo.SelectedTabPageIndex = 3

				TxtSerie3.ErrorText = Msg
				TxtSerie3.Focus()
				Return False
			End If
		Next
	End Function

	Private Sub MostrarDatos()
		Dim Tabx As DevExpress.XtraTab.XtraTabPage
		Tabx = Tab.SelectedTabPage
		Tab.SelectedTabPage = Tab.TabPages(0)
		Tab.SelectedTabPage = Tabx

	End Sub

	Private Sub ChkActualizaConPrecio1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkActualizaConPrecio.CheckedChanged
		GrPorPrecios.Enabled = ChkActualizaConPrecio.Checked
	End Sub
	Private Sub DgrTemporales_Guardar(ByVal sender As Object) Handles DgrDocTemporales.Guardar
		CMDTemporales1.GrabarGrid()
	End Sub

	Private Sub ChkLey1429_CheckedChanged(sender As Object, e As EventArgs) Handles ChkLey1429.CheckedChanged
		If ChkLey1429.Checked Then
			DatFecha.Enabled = True
		Else
			DatFecha.Enabled = False
		End If
	End Sub

	Private Sub ChkInfoColumnas_CheckedChanged(sender As Object, e As EventArgs) Handles ChkInfoColumnas.CheckedChanged
		If ChkInfoColumnas.Checked = True Then
			LblCol5.Text = "Columna 5"
			LblCol5.Visible = True
			TxtCol5.Visible = True
			HgiLabel94.Visible = True
			TxtCol5_1.Visible = True
			LblCol6.Text = "Columna 6"
		Else
			LblCol5.Visible = False
			TxtCol5.Visible = False
			HgiLabel94.Visible = False
			TxtCol5_1.Visible = False
			LblCol6.Text = "Columna 5"
		End If
	End Sub


	Private Sub RgCajonMonedero_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RgCajonMonedero.SelectedIndexChanged
		GrPuertoCajon.Enabled = CBool(RgCajonMonedero.SelectedIndex)
	End Sub


	Private Sub DgrDispositivos_Guardar(sender As Object)
		CMDDispositivos.GrabarGrid()
	End Sub


	Private Sub BtnRutaImagenes_Click(sender As Object, e As EventArgs) Handles BtnRutaImagenes.Click
		With FolderBrowserDialog1
			.Description = "Carpeta para las Imagenes"
			.SelectedPath = TxtRutaImagenes.Text
			.ShowDialog()
			TxtRutaImagenes.Text = .SelectedPath

		End With
	End Sub

	Private Sub CboPlantilla_EditValueChanged(sender As Object, e As EventArgs) Handles CboPlantilla.EditValueChanged

		Select Case CboPlantilla.EditValue.ToString()
			Case "Plantilla1"
				ImagenSmart.PicFoto.Image = Global.FworkHgi.My.Resources.Resources.Plantilla1
			Case "Plantilla2"
				ImagenSmart.PicFoto.Image = Global.FworkHgi.My.Resources.Resources.Plantilla2
			Case "Plantilla3"
				ImagenSmart.PicFoto.Image = Global.FworkHgi.My.Resources.Resources.Plantilla3
		End Select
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
				Archivo = .GetRowCellValue(.FocusedRowHandle, "Archivo").ToString()
			End With
		Catch ex As Exception
			Archivo = ""
		End Try

		Try

			Select Case e.Button.Index
				Case 0
					Archivo = CtrlForma.BuscarArchivo(Archivo)
					With DgrImagenes.GridView1
						.SetRowCellValue(.FocusedRowHandle, "Archivo", Archivo)
					End With
				Case 1
					Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 1)

			End Select

			HgiImagenes.PicFoto.Image = Image.FromFile(Archivo)

			With DgrImagenes.GridView1
				.SetRowCellValue(.FocusedRowHandle, "Imagen", CtrlForma.Imagen_Bytes(HgiImagenes.PicFoto.Image))

			End With

		Catch ex As Exception

		End Try
	End Sub
	Private Sub DgrImagenes_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrImagenes.CambiaFila
		CtrlForma.VisualizarImagen()
	End Sub

	Private Sub DgrImagenes_Click(sender As Object, e As EventArgs) Handles DgrImagenes.Click
		CtrlForma.VisualizarImagen()
	End Sub
	Private Sub ChkInvLote_CheckedChanged(sender As Object, e As EventArgs) Handles ChkInvLote.CheckedChanged
		ActivarUbicacion_Factor()
	End Sub

	Private Sub ChkInvTalla_CheckedChanged(sender As Object, e As EventArgs) Handles ChkInvTalla.CheckedChanged
		ActivarUbicacion_Factor()
	End Sub

	Private Sub ChkInvColor_CheckedChanged(sender As Object, e As EventArgs) Handles ChkInvColor.CheckedChanged
		ActivarUbicacion_Factor()
	End Sub
	''' <summary>
	''' Activa los campos de Ubicación y Factor 
	''' </summary>
	''' <remarks></remarks>
	Private Sub ActivarUbicacion_Factor()
		If ChkInvLote.Checked = False And ChkInvTalla.Checked = False And ChkInvColor.Checked = False Then
			ChkInvUbicacion.Enabled = False
			ChkInvFactor.Enabled = False
		Else
			ChkInvUbicacion.Enabled = True
			ChkInvFactor.Enabled = True
		End If
	End Sub

	Private Sub BtnRutaManual_Click(sender As Object, e As EventArgs) Handles BtnRutaManual.Click
		Dim ArchivoPdf() As String
		Try
			With OpenFileDialog1

				.DefaultExt = "*.Pdf"
				.Multiselect = False
				.FileName = ""
				.Filter = "Ruta términos y condiciones Pdf (*.Pdf)|*.Pdf"

				If .ShowDialog() = DialogResult.OK Then
					ArchivoPdf = .FileNames
					TxtRutaManual.Text = ArchivoPdf(0)
				Else
					Exit Sub
				End If
			End With
		Catch ex As Exception

		End Try
	End Sub

	Private Sub BtnRutaOtrosTerminos_Click(sender As Object, e As EventArgs) Handles BtnRutaOtrosTerminos.Click
		Dim ArchivoPdf() As String
		Try
			With OpenFileDialog1

				.DefaultExt = "*.Pdf"
				.Multiselect = False
				.FileName = ""
				.Filter = "Ruta términos y condiciones Pdf (*.Pdf)|*.Pdf"

				If .ShowDialog() = DialogResult.OK Then
					ArchivoPdf = .FileNames
					TxtRutaOtrosTerminos.Text = ArchivoPdf(0)
				Else
					Exit Sub
				End If
			End With
		Catch ex As Exception

		End Try
	End Sub

	Private Sub ChkEnviarCorreoPos_CheckedChanged(sender As Object, e As EventArgs) Handles ChkEnviarCorreoPos.CheckedChanged
		If ChkEnviarCorreoPos.Checked Then
			DgrEnvioUsuarios.Enabled = True
		Else
			DgrEnvioUsuarios.Enabled = False
		End If
	End Sub


	Private Sub CboPlantillaEcomerce_EditValueChanged(sender As Object, e As EventArgs) Handles CboPlantillaEcomerce.EditValueChanged
		Select Case CboPlantillaEcomerce.EditValue.ToString()
			Case "1"
				ImagenEcomerce.PicFoto.Image = Global.FworkHgi.My.Resources.Resources.Ecomerce1
			Case "2"
				ImagenEcomerce.PicFoto.Image = Global.FworkHgi.My.Resources.Resources.Ecomerce2
		End Select
	End Sub

	Private Sub btnsincronizar_Click(sender As Object, e As EventArgs) Handles btnsincronizar.Click
		Try
			If String.IsNullOrEmpty(TxtRutaFisicaImagenes.Text) Then
				Cl_FuncionesForms.MensajeAdvierte("El campo ruta fisica debe estar lleno")
			Else

				Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Sincronizando imagenes"
				Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

				SQL = "Select idSeguridad,imagen" & vbCrLf
				SQL += " FROM TblImagenes" & vbCrLf
				SQL += " Where  StrTabla = 'TblProductos'" & vbCrLf
				SQL += " And Imagen IS NOT NULL" & vbCrLf

				Select Case Intervalo.OptIntervalo.SelectedIndex
					Case 0
						SQL += " AND YEAR(DatFechaAct) = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
						SQL += " And MONTH(DatFechaAct) = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
					Case 1, 2
						SQL += " And cast(left(TblImagenes.DatFechaAct,11) as datetime) BETWEEN '" & Intervalo.FechaI.EditValue.ToString & "' AND '" & Intervalo.FechaF.EditValue.ToString & "'" & vbCrLf
				End Select

				CMD_Imagenes = New Cl_EjecutarSQL(1)

				Dim listaImagenes As New DataTable
				listaImagenes = CMD_Imagenes.SelectSql(SQL)

				Dim ruta_dms_imagen As String
				ruta_dms_imagen = Dms.ObtenerCarpeta(TxtRutaFisicaImagenes.Text, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania.ToString, 1, Dms.DmsTipo.ProductoImagen)

				For Each row As DataRow In listaImagenes.Rows
					Try

						Dim imagen As Byte() = CType(row.Item("imagen"), Byte())
						GuardarImagenesFisicas(imagen, row.Item("idSeguridad").ToString, ruta_dms_imagen, ImageFormat.Png)
					Catch ex As Exception
						Cl_Funciones.DesplegarError(ex)
					End Try
				Next row
				Cl_Funciones.PararBarraProgreso()
			End If
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try

		Try


			Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Sincronizando imagenes"
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			SQL = "select StrIdProducto,StrDescripcion from TblProductos where 1=1 "

			Select Case Intervalo.OptIntervalo.SelectedIndex
				Case 0
					SQL += " AND YEAR(DatFechaAct) = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
					SQL += " And MONTH(DatFechaAct) = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				Case 1, 2
					SQL += " And cast(left(DatFechaAct,11) as datetime) BETWEEN '" & Intervalo.FechaI.EditValue.ToString & "' AND '" & Intervalo.FechaF.EditValue.ToString & "'" & vbCrLf
			End Select

			CMD_Imagenes = New Cl_EjecutarSQL(1)

			Dim listaProductos As New DataTable
			listaProductos = CMD_Imagenes.SelectSql(SQL)


			For Each row As DataRow In listaProductos.Rows
				Try

					Dim sql_actualiza As String

					Dim producto_codigo_url As String = row.Item("StrIdProducto").ToString().Replace(" ", "-").Replace("%", "-").Replace("(", "").Replace(")", "")
					Dim producto_descripcion_url As String = row.Item("StrDescripcion").ToString().Replace(" ", "-").Replace("%", "-").Replace("(", "").Replace(")", "")

					Dim descipcion_completa As String = producto_codigo_url + "-" + producto_descripcion_url

					Do While descipcion_completa.Contains("--")
						descipcion_completa = descipcion_completa.Replace("--", "-")
					Loop

					sql_actualiza = String.Format("UPDATE TblProductos SET StrDescripcionUrlEcomerce='{0}' WHERE StrIdProducto ='{1}' ", descipcion_completa, row.Item("StrIdProducto"))

					Dim nuevo As String
					nuevo = sql_actualiza


					CMD_Imagenes.EjecutarSql(sql_actualiza)

				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try
			Next row
			Cl_Funciones.PararBarraProgreso()

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	''' <summary>
	''' almacena las imagenes en una ruta y un formato especifico
	''' </summary>
	''' <param name="datos_imagen"></param>
	''' <param name="nombre_imagen"></param>
	''' <param name="direct"></param>
	''' <param name="formato"></param>
	''' <returns></returns>
	Public Function GuardarImagenesFisicas(ByVal datos_imagen As Byte(), ByVal nombre_imagen As String, ByVal direct As String, ByVal formato As ImageFormat) As Boolean
		Try
			Dim ruta As String = Directorio.CrearDirectorio(direct)
			ruta = String.Format("{0}{1}.{2}", ruta, nombre_imagen, formato.ToString().ToLower())
			Dim ms As MemoryStream = New MemoryStream(datos_imagen)
			Dim img As Bitmap = New Bitmap(ms)

			' borrar imagen si existe
			Archivo.Borrar(ruta)

			' guardar la imagen
			img.Save(ruta, formato)
			img.Dispose()
			Return True
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function

	Private Sub ChkSeguridadContraseñas_EditValueChanged(sender As Object, e As EventArgs) Handles ChkSeguridadContraseñas.EditValueChanged
		gbConfiguracionPwd.Enabled = ChkSeguridadContraseñas.Checked
		gbConfiguracionPwd.BackColor = Color.FromArgb(230, 230, 230)

		If ChkSeguridadContraseñas.Checked = True Then
			gbConfiguracionPwd.BackColor = Color.FromArgb(200, 200, 200)
		End If

		If TxtDiasAlertaPwd.Text = String.Empty Then
			TxtDiasAlertaPwd.Text = "1"
		End If

		If TxtDiasVigenciaPwd.Text = String.Empty Then
			TxtDiasVigenciaPwd.Text = "1"
		End If

		If TxtNumContraseñas.Text = String.Empty Then
			TxtNumContraseñas.Text = "1"
		End If

		If TxtLongitud.Text = String.Empty Then
			TxtLongitud.Text = "3"
		End If
	End Sub

	Private Sub ChkComplejidadPwd_CheckedChanged(sender As Object, e As EventArgs) Handles ChkComplejidadPwd.CheckedChanged
		GbRequsitosPwd.Enabled = ChkComplejidadPwd.Checked
	End Sub

	Private Sub ChkHistorialPwd_CheckedChanged(sender As Object, e As EventArgs) Handles ChkHistorialPwd.CheckedChanged
		TxtNumContraseñas.Enabled = ChkHistorialPwd.Checked
		TxtNumContraseñas.Focus()
	End Sub

	Private Sub ChkVigenciaPwd_CheckedChanged(sender As Object, e As EventArgs) Handles ChkVigenciaPwd.CheckedChanged
		GbVigencia.Enabled = ChkVigenciaPwd.Checked
		TxtDiasAlertaPwd.Enabled = ChkAlertaVigenciaPwd.Checked
		TxtDiasVigenciaPwd.Focus()
	End Sub

	Private Sub ChkLongitudPwd_CheckedChanged(sender As Object, e As EventArgs) Handles ChkLongitudPwd.CheckedChanged
		TxtLongitud.Enabled = ChkLongitudPwd.Checked
		TxtLongitud.Focus()
	End Sub


	Private Sub validaCamposTexto(ByVal campo As HgiText, ByVal valorDefecto As String, ByVal fondo As Label)
		If campo.Text < valorDefecto Then
			fondo.BackColor = Color.Red
			campo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
			Cl_FuncionesForms.MensajeCritico("El valor minimo del campo " & campo.Tag.ToString() & " es " & valorDefecto)
			fondo.BackColor = Color.Transparent
			campo.Text = valorDefecto
			campo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
			campo.Focus()
		End If
	End Sub
	Private Sub TxtDiasVigenciaPwd_Leave(sender As Object, e As EventArgs) Handles TxtDiasVigenciaPwd.Leave
		validaCamposTexto(TxtDiasVigenciaPwd, "1", lblDVigencia)
	End Sub
	Private Sub TxtNumContraseñas_Leave(sender As Object, e As EventArgs) Handles TxtNumContraseñas.Leave
		validaCamposTexto(TxtNumContraseñas, "1", lblNumContraseñas)
	End Sub

	Private Sub TxtLongitud_Leave(sender As Object, e As EventArgs) Handles TxtLongitud.Leave
		validaCamposTexto(TxtLongitud, "3", lblLongitud)
	End Sub

	Private Sub ChkAlertaVigenciaPwd_CheckedChanged(sender As Object, e As EventArgs) Handles ChkAlertaVigenciaPwd.CheckedChanged
		TxtDiasAlertaPwd.Enabled = ChkAlertaVigenciaPwd.Checked
		TxtDiasAlertaPwd.Focus()
	End Sub

	Private Sub TxtDiasAlertaPwd_Leave(sender As Object, e As EventArgs) Handles TxtDiasAlertaPwd.Leave
		validaCamposTexto(TxtDiasAlertaPwd, "1", lblDAlerta)
	End Sub

	Private Sub Tab_Click(sender As Object, e As EventArgs) Handles Tab.Click
		If Tab.SelectedTabPage.Name = "GestionContraseñas" Then
			ChkSeguridadContraseñas.Focus()
		End If

	End Sub

	Private Sub TxtTerEmailDef_Leave(sender As Object, e As EventArgs) Handles TxtTerEmailDef.Leave
		If Len(TxtTerEmailDef.EditValue) > 0 And Cl_FuncionesTexto.ValidaEmail(TxtTerEmailDef.Text) = False Then
			Tab.SelectedTabPage = Me.DefectoTercero
			Me.TxtTerEmailDef.Focus()
			Cl_FuncionesForms.MensajeCritico("Dirección de correo no valida")
		End If
	End Sub

	Private Sub ChkPreciosConF4_CheckedChanged(sender As Object, e As EventArgs) Handles ChkPreciosConF4.CheckedChanged
		CboConsultaConF4.Enabled = ChkPreciosConF4.Checked
	End Sub

	Private Sub ChkF4TodasListas_CheckedChanged(sender As Object, e As EventArgs) Handles ChkF4TodasListas.CheckedChanged
		CboF4Campo1.Enabled = Not ChkF4TodasListas.Checked
		CboF4Campo2.Enabled = Not ChkF4TodasListas.Checked
	End Sub

	Private Sub ChkDiasPorTr_CheckedChanged(sender As Object, e As EventArgs) Handles ChkDiasPorTr.CheckedChanged
		HgiGroup11.Enabled = Not ChkDiasPorTr.Checked
	End Sub

	Private Sub ChkEliminaAuditoria_CheckedChanged(sender As Object, e As EventArgs) Handles ChkEliminaAu.CheckedChanged
		TxtEliminaAu.Visible = ChkEliminaAu.Checked
		LblEliminaAu.Visible = ChkEliminaAu.Checked
		LblEliminaAu2.Visible = ChkEliminaAu.Checked
		TxtEliminaAu.Focus()
	End Sub

	Private Sub TxtEliminaAu_Leave(sender As Object, e As EventArgs) Handles TxtEliminaAu.Leave
		Try
			If CInt(TxtEliminaAu.Text) <= 0 Then
				TxtEliminaAu.Focus()
				Cl_FuncionesForms.MensajeCritico("Este proceso requiere que se conserve el historial de la auditoría durante al menos un mes.")
				TxtEliminaAu.Text = "1"
				TxtEliminaAu.SelectAll()
			End If
		Catch ex As Exception
		End Try
	End Sub

	Private Sub TxtEliminaAu_EditValueChanged(sender As Object, e As EventArgs) Handles TxtEliminaAu.EditValueChanged
		Try
			If CInt(TxtEliminaAu.Text) = 1 Then
				LblEliminaAu2.Text = "Mes"
			Else
				LblEliminaAu2.Text = "Meses"
			End If
		Catch ex As Exception
		End Try
	End Sub
	Private Sub ChkEliminaAu_Click(sender As Object, e As EventArgs) Handles ChkEliminaAu.Click
		If ChkEliminaAu.Checked = False Then
			If Cl_FuncionesForms.MensajeInterrogacion("PRECAUCIÓN" & vbCrLf & vbCrLf & "Se sugiere realizar un respaldo de la información almacenada en la auditoría antes de habilitar esta opción, ya que dicha información será eliminada de manera definitiva." & vbCrLf & vbCrLf & "¿Desea activar esta opción?", False) = vbNo Then
				ChkEliminaAu.Checked = False
				Exit Sub
			Else
				ChkEliminaAu.Checked = True
			End If
		End If
	End Sub
End Class