Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDocumentos

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDocumentos))
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem3 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim SuperToolTip4 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem4 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim SuperToolTip5 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem5 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim SuperToolTip6 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem6 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Me.TblTransaccion = New FworkHgi.HgiComboTabla()
		Me.CmdEliminar = New FworkHgi.HgiBoton()
		Me.CmdGrabar = New FworkHgi.HgiBoton()
		Me.Observaciones = New FworkHgi.HgiMemoText()
		Me.CmdImprimir = New FworkHgi.HgiBoton()
		Me.HgiLabel6 = New FworkHgi.HgiLabel()
		Me.TxtTotal = New FworkHgi.HgiText()
		Me.LblIva = New FworkHgi.HgiLabel()
		Me.TxtIva = New FworkHgi.HgiText()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.LblValorPar1 = New FworkHgi.HgiLabel()
		Me.TxtValorPar1 = New FworkHgi.HgiText()
		Me.CmdPago = New FworkHgi.HgiBoton()
		Me.CmdAjustar = New FworkHgi.HgiBoton()
		Me.LblDescuento = New FworkHgi.HgiLabel()
		Me.TxtDescuento = New FworkHgi.HgiText()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.TxtSubTotal = New FworkHgi.HgiText()
		Me.TabEncabezado1 = New FworkHgi.HgiTab()
		Me.Datos1A = New DevExpress.XtraTab.XtraTabPage()
		Me.TblDependencia2 = New FworkHgi.HgiComboTabla()
		Me.TblFDePagoDian = New FworkHgi.HgiComboTabla()
		Me.BtnListaChequeo = New FworkHgi.HgiBoton()
		Me.TxtPeriodoCartera = New FworkHgi.HgiText()
		Me.LblAnoCartera = New FworkHgi.HgiLabel()
		Me.TxtAnoCartera = New FworkHgi.HgiText()
		Me.LblPeriodoCartera = New FworkHgi.HgiLabel()
		Me.LblTexto1 = New FworkHgi.HgiLabel()
		Me.TblLocal = New FworkHgi.HgiComboTabla()
		Me.TblDependencia1 = New FworkHgi.HgiComboTabla()
		Me.TxtPorDescuento1 = New FworkHgi.HgiText()
		Me.TxtTransRef = New FworkHgi.HgiText()
		Me.DocRef1 = New FworkHgi.HgiText()
		Me.CboPedido = New FworkHgi.HgiCombo()
		Me.TblClase = New FworkHgi.HgiComboTabla()
		Me.TblReferencia = New FworkHgi.HgiComboTabla()
		Me.TblTerceroAux = New FworkHgi.HgiComboTabla()
		Me.DatVence = New FworkHgi.HgiFecha()
		Me.DatFecha = New FworkHgi.HgiFecha()
		Me.ChkCartera = New FworkHgi.HgiCheck()
		Me.LblPlazo = New FworkHgi.HgiLabel()
		Me.TxtPlazo = New FworkHgi.HgiText()
		Me.LblVence = New FworkHgi.HgiLabel()
		Me.LblFecha = New FworkHgi.HgiLabel()
		Me.ChkIvaIncluido = New FworkHgi.HgiCheck()
		Me.LblPedido = New FworkHgi.HgiLabel()
		Me.LblDocRef = New FworkHgi.HgiLabel()
		Me.TblBodegaD = New FworkHgi.HgiComboTabla()
		Me.TblBodega = New FworkHgi.HgiComboTabla()
		Me.TblVendedor = New FworkHgi.HgiComboTabla()
		Me.TblTercero = New FworkHgi.HgiComboTabla()
		Me.LblPorDescuento = New FworkHgi.HgiLabel()
		Me.Datos2A = New DevExpress.XtraTab.XtraTabPage()
		Me.TblConceptoDocAdicional = New FworkHgi.HgiComboTabla()
		Me.TxtConceptosDIAN = New FworkHgi.HgiComboTabla()
		Me.DgrDescuento = New FworkHgi.HgiGrid()
		Me.TblParametro1 = New FworkHgi.HgiComboTabla()
		Me.CboIntervaloCuotas = New FworkHgi.HgiComboMultiple()
		Me.LblIntervaloCuotas = New FworkHgi.HgiLabel()
		Me.TxtCuotas = New FworkHgi.HgiText()
		Me.LblCuotas1 = New FworkHgi.HgiLabel()
		Me.TblTipoEvento = New FworkHgi.HgiComboTabla()
		Me.DatFecha1 = New FworkHgi.HgiFecha()
		Me.TxtCampo1 = New FworkHgi.HgiText()
		Me.TxtReferencia3 = New FworkHgi.HgiText()
		Me.TxtReferencia2 = New FworkHgi.HgiText()
		Me.DatFecha4 = New FworkHgi.HgiFecha()
		Me.TxtReferencia1 = New FworkHgi.HgiText()
		Me.DatFecha3 = New FworkHgi.HgiFecha()
		Me.DatFecha2 = New FworkHgi.HgiFecha()
		Me.TblTransportador = New FworkHgi.HgiComboTabla()
		Me.TblMoneda = New FworkHgi.HgiComboTabla()
		Me.LblReferencia3 = New FworkHgi.HgiLabel()
		Me.LblReferencia2 = New FworkHgi.HgiLabel()
		Me.LblReferencia1 = New FworkHgi.HgiLabel()
		Me.LblFecha4 = New FworkHgi.HgiLabel()
		Me.LblFecha3 = New FworkHgi.HgiLabel()
		Me.LblFecha2 = New FworkHgi.HgiLabel()
		Me.LblFecha1 = New FworkHgi.HgiLabel()
		Me.CmdCalcular = New FworkHgi.HgiBoton()
		Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
		Me.TblCCosto = New FworkHgi.HgiComboTabla()
		Me.TblSucursal = New FworkHgi.HgiComboTabla()
		Me.LblCampo1 = New FworkHgi.HgiLabel()
		Me.Datos3 = New DevExpress.XtraTab.XtraTabPage()
		Me.GbLiqCostos = New FworkHgi.HgiGroup()
		Me.HgiLabel13 = New FworkHgi.HgiLabel()
		Me.HgiLabel11 = New FworkHgi.HgiLabel()
		Me.TxtTrCostos = New FworkHgi.HgiText()
		Me.TxtDocCostos = New FworkHgi.HgiText()
		Me.TbImagenes = New DevExpress.XtraTab.XtraTabPage()
		Me.btnMostrar = New FworkHgi.HgiBoton()
		Me.HgiImagenes = New FworkHgi.CtrHgiImagen()
		Me.DgrImagenes = New FworkHgi.HgiGrid()
		Me.TbCasos = New DevExpress.XtraTab.XtraTabPage()
		Me.LblNumCaso = New FworkHgi.HgiLabel()
		Me.Group2Casos = New System.Windows.Forms.GroupBox()
		Me.TblEnviar = New FworkHgi.HgiComboTabla()
		Me.Detalle = New FworkHgi.HgiMemoText()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.TblActividad = New FworkHgi.HgiComboTabla()
		Me.CmdActualizar = New DevExpress.XtraEditors.SimpleButton()
		Me.CmdNuevo = New DevExpress.XtraEditors.SimpleButton()
		Me.Group1Casos = New System.Windows.Forms.GroupBox()
		Me.HgiLabel5 = New FworkHgi.HgiLabel()
		Me.CboEnvio = New FworkHgi.HgiComboMultiple()
		Me.CmdActualizaCaso = New DevExpress.XtraEditors.SimpleButton()
		Me.TblTipoC = New FworkHgi.HgiComboTabla()
		Me.TblNivelC = New FworkHgi.HgiComboTabla()
		Me.TblEstadoC = New FworkHgi.HgiComboTabla()
		Me.TbPagos = New DevExpress.XtraTab.XtraTabPage()
		Me.DgrPagos = New FworkHgi.HgiGrid()
		Me.TbAnexos = New DevExpress.XtraTab.XtraTabPage()
		Me.DgrAnexos = New FworkHgi.HgiGrid()
		Me.TbExtenciones = New DevExpress.XtraTab.XtraTabPage()
		Me.BtnImportarExtenciones = New FworkHgi.HgiBoton()
		Me.DgrExtensiones = New FworkHgi.HgiGrid()
		Me.DgrDetCasos = New FworkHgi.HgiGrid()
		Me.ChkInteres = New FworkHgi.HgiCheck()
		Me.TxtDocumento = New FworkHgi.HgiText()
		Me.PanelTitulo = New DevExpress.XtraEditors.PanelControl()
		Me.LbLTituloTransaccion = New FworkHgi.HgiLabel()
		Me.PanelDocumento = New DevExpress.XtraEditors.PanelControl()
		Me.ChkExcentoIVa = New FworkHgi.HgiCheck()
		Me.LblAnulado = New FworkHgi.HgiLabel()
		Me.LblNumDoc = New FworkHgi.HgiLabel()
		Me.HgiLabel12 = New FworkHgi.HgiLabel()
		Me.PanelTotal = New DevExpress.XtraEditors.PanelControl()
		Me.TxtTasa = New FworkHgi.HgiText()
		Me.lblTasa = New FworkHgi.HgiLabel()
		Me.LblDato4a = New FworkHgi.HgiLabel()
		Me.LblDato2A = New FworkHgi.HgiLabel()
		Me.LblDato3a = New FworkHgi.HgiLabel()
		Me.LblDato1A = New FworkHgi.HgiLabel()
		Me.TxtIntereses = New FworkHgi.HgiText()
		Me.LblIntereses = New FworkHgi.HgiLabel()
		Me.TxtCostoAgregado = New FworkHgi.HgiText()
		Me.TxtValorPar4 = New FworkHgi.HgiText()
		Me.LblValorPar4 = New FworkHgi.HgiLabel()
		Me.TxtValorPar3 = New FworkHgi.HgiText()
		Me.LblValorPar3 = New FworkHgi.HgiLabel()
		Me.TxtValorPar2 = New FworkHgi.HgiText()
		Me.LblValorPar2 = New FworkHgi.HgiLabel()
		Me.LblCostoAgregado = New FworkHgi.HgiLabel()
		Me.LblExistencia = New FworkHgi.HgiLabel()
		Me.PanelTotales1 = New DevExpress.XtraEditors.PanelControl()
		Me.TxtFletes = New FworkHgi.HgiText()
		Me.RgTotalesManual = New FworkHgi.HgiRadioGrupo()
		Me.TxtRetCree = New FworkHgi.HgiText()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.LblImpuesto1 = New FworkHgi.HgiLabel()
		Me.TxtImpuesto1 = New FworkHgi.HgiText()
		Me.LblPuntos = New FworkHgi.HgiLabel()
		Me.TxtPuntos = New FworkHgi.HgiText()
		Me.LblFletes = New FworkHgi.HgiLabel()
		Me.TxtValor1 = New FworkHgi.HgiText()
		Me.TxtRetIva = New FworkHgi.HgiText()
		Me.TxtDescuentoFin = New FworkHgi.HgiText()
		Me.LblDescuentoFin = New FworkHgi.HgiLabel()
		Me.TxtNeto = New FworkHgi.HgiText()
		Me.TxtRetIca = New FworkHgi.HgiText()
		Me.HgiLabel10 = New FworkHgi.HgiLabel()
		Me.HgiLabel9 = New FworkHgi.HgiLabel()
		Me.HgiLabel8 = New FworkHgi.HgiLabel()
		Me.TxtRetFte = New FworkHgi.HgiText()
		Me.HgiLabel7 = New FworkHgi.HgiLabel()
		Me.GroupCasos = New System.Windows.Forms.GroupBox()
		Me.HgiLabel14 = New FworkHgi.HgiLabel()
		Me.TxtSintoma = New FworkHgi.HgiMemoText()
		Me.HgiLabel15 = New FworkHgi.HgiLabel()
		Me.Solucion = New FworkHgi.HgiMemoText()
		Me.PanelBotones = New DevExpress.XtraEditors.PanelControl()
		Me.BtnConvertirDoc = New FworkHgi.HgiBoton()
		Me.CmdDIAN = New FworkHgi.HgiBoton()
		Me.BtnTerminar = New FworkHgi.HgiBoton()
		Me.BtnRecibir = New FworkHgi.HgiBoton()
		Me.BtnTrasladar = New FworkHgi.HgiBoton()
		Me.CmdCasos = New FworkHgi.HgiBoton()
		Me.CmdImportar = New FworkHgi.HgiBoton()
		Me.CmdGestion = New FworkHgi.HgiBoton()
		Me.CmdResumen = New FworkHgi.HgiBoton()
		Me.CmdImprimirLote = New FworkHgi.HgiBoton()
		Me.CmdAnular = New FworkHgi.HgiBoton()
		Me.PanelEncabezado = New DevExpress.XtraEditors.PanelControl()
		Me.XTxtDocumentoPago = New FworkHgi.HgiText()
		Me.Empresa = New FworkHgi.HgiText()
		Me.Ano = New FworkHgi.HgiText()
		Me.Usuario = New FworkHgi.HgiText()
		Me.Periodo = New FworkHgi.HgiText()
		Me.XLblDocumentoPago = New FworkHgi.HgiLabel()
		Me.XLblPago = New FworkHgi.HgiLabel()
		Me.XLblCambio = New FworkHgi.HgiLabel()
		Me.DgrCuotas = New FworkHgi.HgiGrid()
		Me.ChkRecalculaCuotas = New FworkHgi.HgiCheck()
		Me.PanelDetalle = New DevExpress.XtraEditors.PanelControl()
		Me.DgrDetalle = New FworkHgi.HgiGrid()
		Me.FechaVencePuntos = New FworkHgi.HgiFecha()
		Me.xTxtCambio = New FworkHgi.HgiText()
		Me.TxtPago = New FworkHgi.HgiText()
		Me.DxErrorProvider = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
		Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
		Me.SaldosPorBodegaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
		Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
		Me.VerDocumentoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
		Me.TxtCantidadProd = New FworkHgi.HgiText()
		Me.LblBaseProd = New FworkHgi.HgiLabel()
		Me.LblCantidadProd = New FworkHgi.HgiLabel()
		Me.TxtBaseProd = New FworkHgi.HgiText()
		Me.TblLoteP = New FworkHgi.HgiComboTabla()
		Me.LblCostoProd = New FworkHgi.HgiLabel()
		Me.CmdProductoP = New FworkHgi.HgiBoton()
		Me.TxtCostoProd = New FworkHgi.HgiText()
		Me.TblProductoP = New FworkHgi.HgiComboTabla()
		CType(Me.Observaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtIva.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValorPar1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtSubTotal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TabEncabezado1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.TabEncabezado1.SuspendLayout()
		Me.Datos1A.SuspendLayout()
		CType(Me.TxtPeriodoCartera.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtAnoCartera.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtPorDescuento1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTransRef.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DocRef1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboPedido.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatVence.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatVence.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkCartera.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtPlazo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkIvaIncluido.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Datos2A.SuspendLayout()
		CType(Me.DgrDescuento, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboIntervaloCuotas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtCuotas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha1.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtCampo1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtReferencia3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtReferencia2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha4.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtReferencia1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha3.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha2.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Datos3.SuspendLayout()
		Me.GbLiqCostos.SuspendLayout()
		CType(Me.TxtTrCostos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtDocCostos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.TbImagenes.SuspendLayout()
		CType(Me.DgrImagenes, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.TbCasos.SuspendLayout()
		Me.Group2Casos.SuspendLayout()
		CType(Me.Detalle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Group1Casos.SuspendLayout()
		CType(Me.CboEnvio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.TbPagos.SuspendLayout()
		CType(Me.DgrPagos, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.TbAnexos.SuspendLayout()
		CType(Me.DgrAnexos, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.TbExtenciones.SuspendLayout()
		CType(Me.DgrExtensiones, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DgrDetCasos, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkInteres.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelTitulo.SuspendLayout()
		CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelDocumento.SuspendLayout()
		CType(Me.ChkExcentoIVa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelTotal, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelTotal.SuspendLayout()
		CType(Me.TxtTasa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtIntereses.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtCostoAgregado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValorPar4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValorPar3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValorPar2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelTotales1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelTotales1.SuspendLayout()
		CType(Me.TxtFletes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RgTotalesManual.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtRetCree.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtImpuesto1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtPuntos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValor1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtRetIva.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtDescuentoFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtNeto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtRetIca.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtRetFte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GroupCasos.SuspendLayout()
		CType(Me.TxtSintoma.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Solucion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelBotones.SuspendLayout()
		CType(Me.PanelEncabezado, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelEncabezado.SuspendLayout()
		CType(Me.XTxtDocumentoPago.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Empresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Ano.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Usuario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Periodo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DgrCuotas, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkRecalculaCuotas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelDetalle.SuspendLayout()
		CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.FechaVencePuntos.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.FechaVencePuntos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.xTxtCambio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtPago.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DxErrorProvider, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.ContextMenuStrip1.SuspendLayout()
		Me.ContextMenuStrip2.SuspendLayout()
		CType(Me.TxtCantidadProd.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtBaseProd.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtCostoProd.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'TblTransaccion
		'
		Me.TblTransaccion._EsConsulta = False
		Me.TblTransaccion._EsGrid = False
		Me.TblTransaccion._EsPersonaliza = False
		Me.TblTransaccion._EsTactil = False
		Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
		Me.TblTransaccion.CampoClave1 = Nothing
		Me.TblTransaccion.CampoDes = Nothing
		Me.TblTransaccion.Location = New System.Drawing.Point(3, 8)
		Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblTransaccion.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblTransaccion.Name = "TblTransaccion"
		Me.TblTransaccion.P_Edicion = -1
		Me.TblTransaccion.P_STT = Nothing
		Me.TblTransaccion.P_Tooltip = Nothing
		Me.TblTransaccion.PReadOnly = False
		Me.TblTransaccion.Size = New System.Drawing.Size(381, 24)
		Me.TblTransaccion.TabIndex = 0
		Me.TblTransaccion.Tabla = "TblTransacciones"
		Me.TblTransaccion.titulo = "&Transacción"
		'
		'CmdEliminar
		'
		Me.CmdEliminar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdEliminar.Appearance.Options.UseFont = True
		Me.CmdEliminar.DeshabilitaM = True
		Me.CmdEliminar.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdEliminar.Enabled = False
		Me.CmdEliminar.ImageOptions.Image = CType(resources.GetObject("CmdEliminar.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdEliminar.Location = New System.Drawing.Point(0, 96)
		Me.CmdEliminar.Name = "CmdEliminar"
		Me.CmdEliminar.Oculta = False
		Me.CmdEliminar.P_Edicion = -1
		Me.CmdEliminar.Size = New System.Drawing.Size(48, 48)
		Me.CmdEliminar.TabIndex = 6
		Me.CmdEliminar.TabStop = False
		Me.CmdEliminar.Text = "&Eliminar"
		'
		'CmdGrabar
		'
		Me.CmdGrabar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdGrabar.Appearance.Options.UseFont = True
		Me.CmdGrabar.DeshabilitaM = True
		Me.CmdGrabar.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdGrabar.Enabled = False
		Me.CmdGrabar.ImageOptions.Image = CType(resources.GetObject("CmdGrabar.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdGrabar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdGrabar.Location = New System.Drawing.Point(0, 0)
		Me.CmdGrabar.Name = "CmdGrabar"
		Me.CmdGrabar.Oculta = False
		Me.CmdGrabar.P_Edicion = -1
		Me.CmdGrabar.Size = New System.Drawing.Size(48, 48)
		Me.CmdGrabar.TabIndex = 52
		Me.CmdGrabar.Text = "&Grabar"
		'
		'Observaciones
		'
		Me.Observaciones.Location = New System.Drawing.Point(3, 57)
		Me.Observaciones.Name = "Observaciones"
		Me.Observaciones.P_Defecto = CType(1, Byte)
		Me.Observaciones.P_HgiNavegar = Nothing
		Me.Observaciones.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.Observaciones.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.Observaciones.Properties.Appearance.Options.UseBackColor = True
		Me.Observaciones.Properties.Appearance.Options.UseForeColor = True
		Me.Observaciones.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.Observaciones.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.Observaciones.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.Observaciones.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.Observaciones.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.Observaciones.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.Observaciones.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.Observaciones.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.Observaciones.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.Observaciones.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.Observaciones.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.Observaciones.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.Observaciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Observaciones.Properties.LinesCount = 6
		Me.Observaciones.Properties.MaxLength = 500
		Me.Observaciones.Size = New System.Drawing.Size(374, 64)
		Me.Observaciones.TabIndex = 176
		'
		'CmdImprimir
		'
		Me.CmdImprimir.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdImprimir.Appearance.Options.UseFont = True
		Me.CmdImprimir.DeshabilitaM = True
		Me.CmdImprimir.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdImprimir.Enabled = False
		Me.CmdImprimir.ImageOptions.Image = CType(resources.GetObject("CmdImprimir.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdImprimir.Location = New System.Drawing.Point(0, 144)
		Me.CmdImprimir.Name = "CmdImprimir"
		Me.CmdImprimir.Oculta = False
		Me.CmdImprimir.P_Edicion = -1
		Me.CmdImprimir.Size = New System.Drawing.Size(48, 59)
		Me.CmdImprimir.TabIndex = 175
		Me.CmdImprimir.Text = "&Imprimir" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Finalizar"
		'
		'HgiLabel6
		'
		Me.HgiLabel6.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel6.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel6.Appearance.Options.UseBackColor = True
		Me.HgiLabel6.Appearance.Options.UseFont = True
		Me.HgiLabel6.Appearance.Options.UseForeColor = True
		Me.HgiLabel6.Location = New System.Drawing.Point(264, 107)
		Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel6.Name = "HgiLabel6"
		Me.HgiLabel6.P_Defecto = CType(0, Byte)
		Me.HgiLabel6.P_Edicion = 1
		Me.HgiLabel6.Size = New System.Drawing.Size(24, 20)
		Me.HgiLabel6.TabIndex = 159
		Me.HgiLabel6.Text = "Total"
		Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtTotal
		'
		Me.TxtTotal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTotal.Enabled = False
		Me.TxtTotal.EnterMoveNextControl = True
		Me.TxtTotal.Location = New System.Drawing.Point(323, 107)
		Me.TxtTotal.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtTotal.Name = "TxtTotal"
		Me.TxtTotal.P_Defecto = CType(1, Byte)
		Me.TxtTotal.P_Edicion = 1
		Me.TxtTotal.P_HgiNavegar = Nothing
		Me.TxtTotal.P_Muestra = False
		Me.TxtTotal.P_Tabla = ""
		Me.TxtTotal.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtTotal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtTotal.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtTotal.Properties.Appearance.Options.UseBackColor = True
		Me.TxtTotal.Properties.Appearance.Options.UseFont = True
		Me.TxtTotal.Properties.Appearance.Options.UseForeColor = True
		Me.TxtTotal.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTotal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtTotal.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtTotal.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtTotal.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtTotal.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtTotal.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtTotal.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtTotal.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtTotal.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtTotal.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtTotal.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtTotal.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtTotal.Properties.AutoHeight = False
		Me.TxtTotal.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTotal.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtTotal.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtTotal.Properties.Mask.EditMask = "n"
		Me.TxtTotal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtTotal.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtTotal.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtTotal.Size = New System.Drawing.Size(95, 20)
		Me.TxtTotal.TabIndex = 158
		Me.TxtTotal.TabStop = False
		Me.TxtTotal.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblIva
		'
		Me.LblIva.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblIva.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblIva.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblIva.Appearance.Options.UseBackColor = True
		Me.LblIva.Appearance.Options.UseFont = True
		Me.LblIva.Appearance.Options.UseForeColor = True
		Me.LblIva.Location = New System.Drawing.Point(264, 65)
		Me.LblIva.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblIva.Name = "LblIva"
		Me.LblIva.P_Defecto = CType(0, Byte)
		Me.LblIva.P_Edicion = 1
		Me.LblIva.Size = New System.Drawing.Size(16, 20)
		Me.LblIva.TabIndex = 157
		Me.LblIva.Text = "Iva"
		Me.LblIva.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtIva
		'
		Me.TxtIva.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtIva.Enabled = False
		Me.TxtIva.EnterMoveNextControl = True
		Me.TxtIva.Location = New System.Drawing.Point(323, 65)
		Me.TxtIva.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtIva.Name = "TxtIva"
		Me.TxtIva.P_Defecto = CType(1, Byte)
		Me.TxtIva.P_Edicion = 1
		Me.TxtIva.P_HgiNavegar = Nothing
		Me.TxtIva.P_Muestra = False
		Me.TxtIva.P_Tabla = ""
		Me.TxtIva.Properties.AllowFocused = False
		Me.TxtIva.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtIva.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtIva.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtIva.Properties.Appearance.Options.UseBackColor = True
		Me.TxtIva.Properties.Appearance.Options.UseFont = True
		Me.TxtIva.Properties.Appearance.Options.UseForeColor = True
		Me.TxtIva.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtIva.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtIva.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtIva.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtIva.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtIva.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtIva.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtIva.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtIva.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtIva.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtIva.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtIva.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtIva.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtIva.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtIva.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtIva.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtIva.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtIva.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtIva.Properties.AutoHeight = False
		Me.TxtIva.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtIva.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtIva.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtIva.Properties.Mask.EditMask = "n"
		Me.TxtIva.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtIva.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtIva.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtIva.Size = New System.Drawing.Size(95, 20)
		Me.TxtIva.TabIndex = 156
		Me.TxtIva.TabStop = False
		Me.TxtIva.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel4.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel4.Appearance.Options.UseBackColor = True
		Me.HgiLabel4.Appearance.Options.UseFont = True
		Me.HgiLabel4.Appearance.Options.UseForeColor = True
		Me.HgiLabel4.Location = New System.Drawing.Point(264, 2)
		Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0, Byte)
		Me.HgiLabel4.P_Edicion = 1
		Me.HgiLabel4.Size = New System.Drawing.Size(24, 20)
		Me.HgiLabel4.TabIndex = 155
		Me.HgiLabel4.Text = "Valor"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblValorPar1
		'
		Me.LblValorPar1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblValorPar1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblValorPar1.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblValorPar1.Appearance.Options.UseBackColor = True
		Me.LblValorPar1.Appearance.Options.UseFont = True
		Me.LblValorPar1.Appearance.Options.UseForeColor = True
		Me.LblValorPar1.Location = New System.Drawing.Point(383, 23)
		Me.LblValorPar1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblValorPar1.Name = "LblValorPar1"
		Me.LblValorPar1.P_Defecto = CType(0, Byte)
		Me.LblValorPar1.P_Edicion = 3
		Me.LblValorPar1.Size = New System.Drawing.Size(49, 20)
		Me.LblValorPar1.TabIndex = 132
		Me.LblValorPar1.Text = "Valor Par1"
		Me.LblValorPar1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtValorPar1
		'
		Me.TxtValorPar1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValorPar1.EnterMoveNextControl = True
		Me.TxtValorPar1.Location = New System.Drawing.Point(448, 23)
		Me.TxtValorPar1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValorPar1.Name = "TxtValorPar1"
		Me.TxtValorPar1.P_Defecto = CType(0, Byte)
		Me.TxtValorPar1.P_Edicion = 3
		Me.TxtValorPar1.P_HgiNavegar = Nothing
		Me.TxtValorPar1.P_Muestra = False
		Me.TxtValorPar1.P_Tabla = Nothing
		Me.TxtValorPar1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValorPar1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValorPar1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar1.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.Appearance.Options.UseFont = True
		Me.TxtValorPar1.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValorPar1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValorPar1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtValorPar1.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtValorPar1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValorPar1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtValorPar1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValorPar1.Properties.Mask.EditMask = "n"
		Me.TxtValorPar1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValorPar1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValorPar1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValorPar1.Size = New System.Drawing.Size(85, 20)
		Me.TxtValorPar1.TabIndex = 131
		Me.TxtValorPar1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'CmdPago
		'
		Me.CmdPago.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdPago.Appearance.Options.UseFont = True
		Me.CmdPago.DeshabilitaM = True
		Me.CmdPago.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdPago.Enabled = False
		Me.CmdPago.ImageOptions.Image = CType(resources.GetObject("CmdPago.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdPago.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdPago.Location = New System.Drawing.Point(0, 251)
		Me.CmdPago.Name = "CmdPago"
		Me.CmdPago.Oculta = False
		Me.CmdPago.P_Edicion = 1
		Me.CmdPago.Size = New System.Drawing.Size(48, 48)
		Me.CmdPago.TabIndex = 125
		Me.CmdPago.TabStop = False
		Me.CmdPago.Text = "&Pago"
		Me.CmdPago.Visible = False
		'
		'CmdAjustar
		'
		Me.CmdAjustar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdAjustar.Appearance.Options.UseFont = True
		Me.CmdAjustar.DeshabilitaM = True
		Me.CmdAjustar.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdAjustar.Enabled = False
		Me.CmdAjustar.ImageOptions.Image = CType(resources.GetObject("CmdAjustar.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdAjustar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdAjustar.Location = New System.Drawing.Point(0, 299)
		Me.CmdAjustar.Name = "CmdAjustar"
		Me.CmdAjustar.Oculta = False
		Me.CmdAjustar.P_Edicion = 1
		Me.CmdAjustar.Size = New System.Drawing.Size(48, 48)
		Me.CmdAjustar.TabIndex = 124
		Me.CmdAjustar.TabStop = False
		Me.CmdAjustar.Text = "A&justar"
		Me.CmdAjustar.Visible = False
		'
		'LblDescuento
		'
		Me.LblDescuento.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblDescuento.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblDescuento.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblDescuento.Appearance.Options.UseBackColor = True
		Me.LblDescuento.Appearance.Options.UseFont = True
		Me.LblDescuento.Appearance.Options.UseForeColor = True
		Me.LblDescuento.Location = New System.Drawing.Point(264, 23)
		Me.LblDescuento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblDescuento.Name = "LblDescuento"
		Me.LblDescuento.P_Defecto = CType(0, Byte)
		Me.LblDescuento.P_Edicion = 1
		Me.LblDescuento.Size = New System.Drawing.Size(51, 20)
		Me.LblDescuento.TabIndex = 16
		Me.LblDescuento.Text = "Descuento"
		Me.LblDescuento.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtDescuento
		'
		Me.TxtDescuento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDescuento.Enabled = False
		Me.TxtDescuento.EnterMoveNextControl = True
		Me.TxtDescuento.Location = New System.Drawing.Point(323, 23)
		Me.TxtDescuento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDescuento.Name = "TxtDescuento"
		Me.TxtDescuento.P_Defecto = CType(1, Byte)
		Me.TxtDescuento.P_Edicion = 1
		Me.TxtDescuento.P_HgiNavegar = Nothing
		Me.TxtDescuento.P_Muestra = False
		Me.TxtDescuento.P_Tabla = Nothing
		Me.TxtDescuento.Properties.AllowFocused = False
		Me.TxtDescuento.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDescuento.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtDescuento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtDescuento.Properties.Appearance.Options.UseBackColor = True
		Me.TxtDescuento.Properties.Appearance.Options.UseFont = True
		Me.TxtDescuento.Properties.Appearance.Options.UseForeColor = True
		Me.TxtDescuento.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtDescuento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDescuento.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtDescuento.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtDescuento.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtDescuento.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtDescuento.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtDescuento.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDescuento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtDescuento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtDescuento.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtDescuento.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtDescuento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtDescuento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtDescuento.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtDescuento.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtDescuento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtDescuento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDescuento.Properties.AutoHeight = False
		Me.TxtDescuento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDescuento.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtDescuento.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtDescuento.Properties.Mask.EditMask = "n"
		Me.TxtDescuento.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtDescuento.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtDescuento.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtDescuento.Size = New System.Drawing.Size(95, 20)
		Me.TxtDescuento.TabIndex = 15
		Me.TxtDescuento.TabStop = False
		Me.TxtDescuento.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel2.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel2.Appearance.Options.UseBackColor = True
		Me.HgiLabel2.Appearance.Options.UseFont = True
		Me.HgiLabel2.Appearance.Options.UseForeColor = True
		Me.HgiLabel2.Location = New System.Drawing.Point(264, 44)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0, Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(42, 20)
		Me.HgiLabel2.TabIndex = 14
		Me.HgiLabel2.Text = "SubTotal"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtSubTotal
		'
		Me.TxtSubTotal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtSubTotal.Enabled = False
		Me.TxtSubTotal.EnterMoveNextControl = True
		Me.TxtSubTotal.Location = New System.Drawing.Point(323, 44)
		Me.TxtSubTotal.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtSubTotal.Name = "TxtSubTotal"
		Me.TxtSubTotal.P_Defecto = CType(1, Byte)
		Me.TxtSubTotal.P_Edicion = 1
		Me.TxtSubTotal.P_HgiNavegar = Nothing
		Me.TxtSubTotal.P_Muestra = False
		Me.TxtSubTotal.P_Tabla = ""
		Me.TxtSubTotal.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtSubTotal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtSubTotal.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtSubTotal.Properties.Appearance.Options.UseBackColor = True
		Me.TxtSubTotal.Properties.Appearance.Options.UseFont = True
		Me.TxtSubTotal.Properties.Appearance.Options.UseForeColor = True
		Me.TxtSubTotal.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtSubTotal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtSubTotal.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtSubTotal.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtSubTotal.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtSubTotal.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtSubTotal.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtSubTotal.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtSubTotal.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtSubTotal.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtSubTotal.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtSubTotal.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtSubTotal.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtSubTotal.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtSubTotal.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtSubTotal.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtSubTotal.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtSubTotal.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtSubTotal.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtSubTotal.Properties.Mask.EditMask = "n"
		Me.TxtSubTotal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtSubTotal.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtSubTotal.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtSubTotal.Size = New System.Drawing.Size(95, 20)
		Me.TxtSubTotal.TabIndex = 7
		Me.TxtSubTotal.TabStop = False
		Me.TxtSubTotal.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TabEncabezado1
		'
		Me.TabEncabezado1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.TabEncabezado1.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
		Me.TabEncabezado1.Appearance.Options.UseBackColor = True
		Me.TabEncabezado1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.TabEncabezado1.Dock = System.Windows.Forms.DockStyle.Top
		Me.TabEncabezado1.Location = New System.Drawing.Point(0, 0)
		Me.TabEncabezado1.LookAndFeel.SkinName = "Black"
		Me.TabEncabezado1.LookAndFeel.UseDefaultLookAndFeel = False
		Me.TabEncabezado1.Name = "TabEncabezado1"
		Me.TabEncabezado1.PaintStyleName = "Skin"
		Me.TabEncabezado1.SelectedTabPage = Me.Datos1A
		Me.TabEncabezado1.ShowHeaderFocus = DevExpress.Utils.DefaultBoolean.[True]
		Me.TabEncabezado1.ShowTabHeader = DevExpress.Utils.DefaultBoolean.[True]
		Me.TabEncabezado1.Size = New System.Drawing.Size(1133, 162)
		Me.TabEncabezado1.TabIndex = 1
		Me.TabEncabezado1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Datos1A, Me.Datos2A, Me.Datos3, Me.TbImagenes, Me.TbCasos, Me.TbPagos, Me.TbAnexos, Me.TbExtenciones})
		Me.TabEncabezado1.TabStop = False
		'
		'Datos1A
		'
		Me.Datos1A.Appearance.Header.BackColor = System.Drawing.Color.Transparent
		Me.Datos1A.Appearance.Header.BackColor2 = System.Drawing.Color.Transparent
		Me.Datos1A.Appearance.Header.Options.UseBackColor = True
		Me.Datos1A.Appearance.HeaderActive.BackColor = System.Drawing.Color.White
		Me.Datos1A.Appearance.HeaderActive.Options.UseBackColor = True
		Me.Datos1A.Appearance.PageClient.BackColor = System.Drawing.Color.DarkRed
		Me.Datos1A.Appearance.PageClient.Options.UseBackColor = True
		Me.Datos1A.AutoScroll = True
		Me.Datos1A.Controls.Add(Me.TblDependencia2)
		Me.Datos1A.Controls.Add(Me.TblFDePagoDian)
		Me.Datos1A.Controls.Add(Me.BtnListaChequeo)
		Me.Datos1A.Controls.Add(Me.TxtPeriodoCartera)
		Me.Datos1A.Controls.Add(Me.LblAnoCartera)
		Me.Datos1A.Controls.Add(Me.TxtAnoCartera)
		Me.Datos1A.Controls.Add(Me.LblPeriodoCartera)
		Me.Datos1A.Controls.Add(Me.LblTexto1)
		Me.Datos1A.Controls.Add(Me.TblLocal)
		Me.Datos1A.Controls.Add(Me.TblDependencia1)
		Me.Datos1A.Controls.Add(Me.TxtPorDescuento1)
		Me.Datos1A.Controls.Add(Me.TxtTransRef)
		Me.Datos1A.Controls.Add(Me.DocRef1)
		Me.Datos1A.Controls.Add(Me.CboPedido)
		Me.Datos1A.Controls.Add(Me.TblClase)
		Me.Datos1A.Controls.Add(Me.TblReferencia)
		Me.Datos1A.Controls.Add(Me.TblTerceroAux)
		Me.Datos1A.Controls.Add(Me.DatVence)
		Me.Datos1A.Controls.Add(Me.DatFecha)
		Me.Datos1A.Controls.Add(Me.ChkCartera)
		Me.Datos1A.Controls.Add(Me.LblPlazo)
		Me.Datos1A.Controls.Add(Me.TxtPlazo)
		Me.Datos1A.Controls.Add(Me.LblVence)
		Me.Datos1A.Controls.Add(Me.LblFecha)
		Me.Datos1A.Controls.Add(Me.ChkIvaIncluido)
		Me.Datos1A.Controls.Add(Me.LblPedido)
		Me.Datos1A.Controls.Add(Me.LblDocRef)
		Me.Datos1A.Controls.Add(Me.TblBodegaD)
		Me.Datos1A.Controls.Add(Me.TblBodega)
		Me.Datos1A.Controls.Add(Me.TblVendedor)
		Me.Datos1A.Controls.Add(Me.TblTercero)
		Me.Datos1A.Controls.Add(Me.LblPorDescuento)
		Me.Datos1A.Name = "Datos1A"
		Me.Datos1A.Size = New System.Drawing.Size(1128, 136)
		Me.Datos1A.Tag = -1
		Me.Datos1A.Text = "General"
		'
		'TblDependencia2
		'
		Me.TblDependencia2._EsConsulta = False
		Me.TblDependencia2._EsGrid = False
		Me.TblDependencia2._EsPersonaliza = False
		Me.TblDependencia2._EsTactil = False
		Me.TblDependencia2.BackColor = System.Drawing.Color.Transparent
		Me.TblDependencia2.CampoClave1 = Nothing
		Me.TblDependencia2.CampoDes = Nothing
		Me.TblDependencia2.Location = New System.Drawing.Point(2, 87)
		Me.TblDependencia2.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblDependencia2.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblDependencia2.Name = "TblDependencia2"
		Me.TblDependencia2.P_Edicion = 1
		Me.TblDependencia2.P_STT = Nothing
		Me.TblDependencia2.P_Tooltip = Nothing
		Me.TblDependencia2.PReadOnly = False
		Me.TblDependencia2.Size = New System.Drawing.Size(362, 20)
		Me.TblDependencia2.TabIndex = 6
		Me.TblDependencia2.Tabla = "TblVinculados"
		Me.TblDependencia2.titulo = "&Dep. Auxiliar"
		'
		'TblFDePagoDian
		'
		Me.TblFDePagoDian._EsConsulta = False
		Me.TblFDePagoDian._EsGrid = False
		Me.TblFDePagoDian._EsPersonaliza = False
		Me.TblFDePagoDian._EsTactil = False
		Me.TblFDePagoDian.BackColor = System.Drawing.Color.Transparent
		Me.TblFDePagoDian.CampoClave1 = Nothing
		Me.TblFDePagoDian.CampoDes = Nothing
		Me.TblFDePagoDian.Location = New System.Drawing.Point(710, 88)
		Me.TblFDePagoDian.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblFDePagoDian.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblFDePagoDian.Name = "TblFDePagoDian"
		Me.TblFDePagoDian.P_Edicion = 1
		Me.TblFDePagoDian.P_STT = Nothing
		Me.TblFDePagoDian.P_Tooltip = Nothing
		Me.TblFDePagoDian.PReadOnly = False
		Me.TblFDePagoDian.Size = New System.Drawing.Size(242, 20)
		Me.TblFDePagoDian.TabIndex = 76
		Me.TblFDePagoDian.Tabla = "TblFormasDePagoDian"
		Me.TblFDePagoDian.titulo = "F. Pago"
		'
		'BtnListaChequeo
		'
		Me.BtnListaChequeo.DeshabilitaM = True
		Me.BtnListaChequeo.Location = New System.Drawing.Point(296, 111)
		Me.BtnListaChequeo.Name = "BtnListaChequeo"
		Me.BtnListaChequeo.Oculta = False
		Me.BtnListaChequeo.P_Edicion = 1
		Me.BtnListaChequeo.Size = New System.Drawing.Size(80, 23)
		Me.BtnListaChequeo.TabIndex = 75
		Me.BtnListaChequeo.TabStop = False
		Me.BtnListaChequeo.Text = "Lista Chequeo"
		Me.BtnListaChequeo.Visible = False
		'
		'TxtPeriodoCartera
		'
		Me.TxtPeriodoCartera.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPeriodoCartera.EnterMoveNextControl = True
		Me.TxtPeriodoCartera.Location = New System.Drawing.Point(824, 66)
		Me.TxtPeriodoCartera.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtPeriodoCartera.Name = "TxtPeriodoCartera"
		Me.TxtPeriodoCartera.P_Defecto = CType(1, Byte)
		Me.TxtPeriodoCartera.P_Edicion = 1
		Me.TxtPeriodoCartera.P_HgiNavegar = Nothing
		Me.TxtPeriodoCartera.P_Muestra = False
		Me.TxtPeriodoCartera.P_Tabla = Nothing
		Me.TxtPeriodoCartera.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtPeriodoCartera.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtPeriodoCartera.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtPeriodoCartera.Properties.Appearance.Options.UseBackColor = True
		Me.TxtPeriodoCartera.Properties.Appearance.Options.UseFont = True
		Me.TxtPeriodoCartera.Properties.Appearance.Options.UseForeColor = True
		Me.TxtPeriodoCartera.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPeriodoCartera.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPeriodoCartera.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtPeriodoCartera.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtPeriodoCartera.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtPeriodoCartera.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtPeriodoCartera.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtPeriodoCartera.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtPeriodoCartera.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtPeriodoCartera.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPeriodoCartera.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtPeriodoCartera.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtPeriodoCartera.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtPeriodoCartera.Size = New System.Drawing.Size(43, 20)
		Me.TxtPeriodoCartera.TabIndex = 29
		Me.TxtPeriodoCartera.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'LblAnoCartera
		'
		Me.LblAnoCartera.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblAnoCartera.Appearance.Options.UseFont = True
		Me.LblAnoCartera.Location = New System.Drawing.Point(788, 45)
		Me.LblAnoCartera.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblAnoCartera.Name = "LblAnoCartera"
		Me.LblAnoCartera.P_Defecto = CType(0, Byte)
		Me.LblAnoCartera.P_Edicion = 1
		Me.LblAnoCartera.Size = New System.Drawing.Size(19, 20)
		Me.LblAnoCartera.TabIndex = 26
		Me.LblAnoCartera.Text = "Año"
		Me.LblAnoCartera.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtAnoCartera
		'
		Me.TxtAnoCartera.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtAnoCartera.EnterMoveNextControl = True
		Me.TxtAnoCartera.Location = New System.Drawing.Point(824, 45)
		Me.TxtAnoCartera.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtAnoCartera.Name = "TxtAnoCartera"
		Me.TxtAnoCartera.P_Defecto = CType(1, Byte)
		Me.TxtAnoCartera.P_Edicion = 1
		Me.TxtAnoCartera.P_HgiNavegar = Nothing
		Me.TxtAnoCartera.P_Muestra = False
		Me.TxtAnoCartera.P_Tabla = Nothing
		Me.TxtAnoCartera.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtAnoCartera.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtAnoCartera.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtAnoCartera.Properties.Appearance.Options.UseBackColor = True
		Me.TxtAnoCartera.Properties.Appearance.Options.UseFont = True
		Me.TxtAnoCartera.Properties.Appearance.Options.UseForeColor = True
		Me.TxtAnoCartera.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtAnoCartera.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtAnoCartera.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtAnoCartera.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtAnoCartera.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtAnoCartera.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtAnoCartera.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtAnoCartera.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtAnoCartera.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtAnoCartera.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtAnoCartera.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtAnoCartera.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtAnoCartera.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtAnoCartera.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtAnoCartera.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtAnoCartera.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtAnoCartera.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtAnoCartera.Size = New System.Drawing.Size(43, 20)
		Me.TxtAnoCartera.TabIndex = 27
		Me.TxtAnoCartera.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'LblPeriodoCartera
		'
		Me.LblPeriodoCartera.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblPeriodoCartera.Appearance.Options.UseFont = True
		Me.LblPeriodoCartera.Location = New System.Drawing.Point(786, 69)
		Me.LblPeriodoCartera.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblPeriodoCartera.Name = "LblPeriodoCartera"
		Me.LblPeriodoCartera.P_Defecto = CType(0, Byte)
		Me.LblPeriodoCartera.P_Edicion = 1
		Me.LblPeriodoCartera.Size = New System.Drawing.Size(36, 20)
		Me.LblPeriodoCartera.TabIndex = 28
		Me.LblPeriodoCartera.Text = "Periodo"
		Me.LblPeriodoCartera.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblTexto1
		'
		Me.LblTexto1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblTexto1.Appearance.Options.UseFont = True
		Me.LblTexto1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LblTexto1.Location = New System.Drawing.Point(2, 112)
		Me.LblTexto1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblTexto1.Name = "LblTexto1"
		Me.LblTexto1.P_Defecto = CType(0, Byte)
		Me.LblTexto1.P_Edicion = 1
		Me.LblTexto1.Size = New System.Drawing.Size(290, 20)
		Me.LblTexto1.TabIndex = 5
		Me.LblTexto1.Text = "Texto"
		Me.LblTexto1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TblLocal
		'
		Me.TblLocal._EsConsulta = False
		Me.TblLocal._EsGrid = False
		Me.TblLocal._EsPersonaliza = False
		Me.TblLocal._EsTactil = False
		Me.TblLocal.BackColor = System.Drawing.Color.Transparent
		Me.TblLocal.CampoClave1 = Nothing
		Me.TblLocal.CampoDes = Nothing
		Me.TblLocal.Location = New System.Drawing.Point(373, 87)
		Me.TblLocal.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblLocal.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblLocal.Name = "TblLocal"
		Me.TblLocal.P_Edicion = 1
		Me.TblLocal.P_STT = Nothing
		Me.TblLocal.P_Tooltip = Nothing
		Me.TblLocal.PReadOnly = False
		Me.TblLocal.Size = New System.Drawing.Size(334, 22)
		Me.TblLocal.TabIndex = 11
		Me.TblLocal.Tabla = "TblLocales"
		Me.TblLocal.titulo = "&Inmueble"
		'
		'TblDependencia1
		'
		Me.TblDependencia1._EsConsulta = False
		Me.TblDependencia1._EsGrid = False
		Me.TblDependencia1._EsPersonaliza = False
		Me.TblDependencia1._EsTactil = False
		Me.TblDependencia1.BackColor = System.Drawing.Color.Transparent
		Me.TblDependencia1.CampoClave1 = Nothing
		Me.TblDependencia1.CampoDes = Nothing
		Me.TblDependencia1.Location = New System.Drawing.Point(2, 24)
		Me.TblDependencia1.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblDependencia1.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblDependencia1.Name = "TblDependencia1"
		Me.TblDependencia1.P_Edicion = 1
		Me.TblDependencia1.P_STT = Nothing
		Me.TblDependencia1.P_Tooltip = Nothing
		Me.TblDependencia1.PReadOnly = False
		Me.TblDependencia1.Size = New System.Drawing.Size(362, 20)
		Me.TblDependencia1.TabIndex = 3
		Me.TblDependencia1.Tabla = "TblVinculados"
		Me.TblDependencia1.titulo = "&Dependencia"
		'
		'TxtPorDescuento1
		'
		Me.TxtPorDescuento1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPorDescuento1.EnterMoveNextControl = True
		Me.TxtPorDescuento1.Location = New System.Drawing.Point(909, 66)
		Me.TxtPorDescuento1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtPorDescuento1.Name = "TxtPorDescuento1"
		Me.TxtPorDescuento1.P_Defecto = CType(1, Byte)
		Me.TxtPorDescuento1.P_Edicion = 1
		Me.TxtPorDescuento1.P_HgiNavegar = Nothing
		Me.TxtPorDescuento1.P_Muestra = False
		Me.TxtPorDescuento1.P_Tabla = Nothing
		Me.TxtPorDescuento1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtPorDescuento1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtPorDescuento1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtPorDescuento1.Properties.Appearance.Options.UseBackColor = True
		Me.TxtPorDescuento1.Properties.Appearance.Options.UseFont = True
		Me.TxtPorDescuento1.Properties.Appearance.Options.UseForeColor = True
		Me.TxtPorDescuento1.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPorDescuento1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtPorDescuento1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtPorDescuento1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtPorDescuento1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtPorDescuento1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtPorDescuento1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtPorDescuento1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtPorDescuento1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtPorDescuento1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtPorDescuento1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtPorDescuento1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtPorDescuento1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtPorDescuento1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtPorDescuento1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPorDescuento1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtPorDescuento1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtPorDescuento1.Properties.Mask.EditMask = "p2"
		Me.TxtPorDescuento1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtPorDescuento1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtPorDescuento1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtPorDescuento1.Size = New System.Drawing.Size(42, 20)
		Me.TxtPorDescuento1.TabIndex = 25
		Me.TxtPorDescuento1.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
		'
		'TxtTransRef
		'
		Me.TxtTransRef.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTransRef.EnterMoveNextControl = True
		Me.TxtTransRef.Location = New System.Drawing.Point(803, 24)
		Me.TxtTransRef.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtTransRef.Name = "TxtTransRef"
		Me.TxtTransRef.P_Defecto = CType(1, Byte)
		Me.TxtTransRef.P_Edicion = 1
		Me.TxtTransRef.P_HgiNavegar = Nothing
		Me.TxtTransRef.P_Muestra = False
		Me.TxtTransRef.P_Tabla = Nothing
		Me.TxtTransRef.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtTransRef.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtTransRef.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtTransRef.Properties.Appearance.Options.UseBackColor = True
		Me.TxtTransRef.Properties.Appearance.Options.UseFont = True
		Me.TxtTransRef.Properties.Appearance.Options.UseForeColor = True
		Me.TxtTransRef.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTransRef.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTransRef.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtTransRef.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtTransRef.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtTransRef.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtTransRef.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtTransRef.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtTransRef.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtTransRef.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtTransRef.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtTransRef.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtTransRef.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtTransRef.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtTransRef.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtTransRef.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTransRef.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTransRef.Size = New System.Drawing.Size(25, 20)
		ToolTipTitleItem1.Text = "Transacción Referencia"
		SuperToolTip1.Items.Add(ToolTipTitleItem1)
		Me.TxtTransRef.SuperTip = SuperToolTip1
		Me.TxtTransRef.TabIndex = 20
		Me.TxtTransRef.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtTransRef.ToolTip = "Transacción Referencia"
		'
		'DocRef1
		'
		Me.DocRef1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.DocRef1.EnterMoveNextControl = True
		Me.DocRef1.Location = New System.Drawing.Point(759, 24)
		Me.DocRef1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.DocRef1.Name = "DocRef1"
		Me.DocRef1.P_Defecto = CType(1, Byte)
		Me.DocRef1.P_Edicion = -1
		Me.DocRef1.P_HgiNavegar = Nothing
		Me.DocRef1.P_Muestra = False
		Me.DocRef1.P_Tabla = Nothing
		Me.DocRef1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.DocRef1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DocRef1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.DocRef1.Properties.Appearance.Options.UseBackColor = True
		Me.DocRef1.Properties.Appearance.Options.UseFont = True
		Me.DocRef1.Properties.Appearance.Options.UseForeColor = True
		Me.DocRef1.Properties.Appearance.Options.UseTextOptions = True
		Me.DocRef1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.DocRef1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.DocRef1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.DocRef1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.DocRef1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.DocRef1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.DocRef1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.DocRef1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.DocRef1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.DocRef1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.DocRef1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.DocRef1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.DocRef1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.DocRef1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.DocRef1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.DocRef1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DocRef1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.DocRef1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.DocRef1.Size = New System.Drawing.Size(43, 20)
		ToolTipTitleItem2.Text = "Documento Referencia"
		SuperToolTip2.Items.Add(ToolTipTitleItem2)
		Me.DocRef1.SuperTip = SuperToolTip2
		Me.DocRef1.TabIndex = 21
		Me.DocRef1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.DocRef1.ToolTip = "Documento Referencia"
		'
		'CboPedido
		'
		Me.CboPedido.EnterMoveNextControl = True
		Me.CboPedido.Location = New System.Drawing.Point(759, 3)
		Me.CboPedido.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboPedido.Name = "CboPedido"
		Me.CboPedido.P_Defecto = CType(1, Byte)
		Me.CboPedido.P_Edicion = 1
		Me.CboPedido.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboPedido.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboPedido.Properties.Appearance.Options.UseBackColor = True
		Me.CboPedido.Properties.Appearance.Options.UseFont = True
		Me.CboPedido.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.CboPedido.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.CboPedido.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboPedido.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboPedido.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.CboPedido.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboPedido.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboPedido.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboPedido.Size = New System.Drawing.Size(69, 20)
		Me.CboPedido.TabIndex = 18
		Me.CboPedido.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'TblClase
		'
		Me.TblClase._EsConsulta = False
		Me.TblClase._EsGrid = False
		Me.TblClase._EsPersonaliza = False
		Me.TblClase._EsTactil = False
		Me.TblClase.BackColor = System.Drawing.Color.Transparent
		Me.TblClase.CampoClave1 = Nothing
		Me.TblClase.CampoDes = Nothing
		Me.TblClase.Location = New System.Drawing.Point(373, 66)
		Me.TblClase.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblClase.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblClase.Name = "TblClase"
		Me.TblClase.P_Edicion = 1
		Me.TblClase.P_STT = Nothing
		Me.TblClase.P_Tooltip = Nothing
		Me.TblClase.PReadOnly = False
		Me.TblClase.Size = New System.Drawing.Size(334, 22)
		Me.TblClase.TabIndex = 10
		Me.TblClase.Tabla = "TblClases"
		Me.TblClase.titulo = "&Clase"
		'
		'TblReferencia
		'
		Me.TblReferencia._EsConsulta = False
		Me.TblReferencia._EsGrid = False
		Me.TblReferencia._EsPersonaliza = False
		Me.TblReferencia._EsTactil = False
		Me.TblReferencia.BackColor = System.Drawing.Color.Transparent
		Me.TblReferencia.CampoClave1 = Nothing
		Me.TblReferencia.CampoDes = Nothing
		Me.TblReferencia.Location = New System.Drawing.Point(373, 45)
		Me.TblReferencia.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblReferencia.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblReferencia.Name = "TblReferencia"
		Me.TblReferencia.P_Edicion = 1
		Me.TblReferencia.P_STT = Nothing
		Me.TblReferencia.P_Tooltip = Nothing
		Me.TblReferencia.PReadOnly = False
		Me.TblReferencia.Size = New System.Drawing.Size(334, 22)
		Me.TblReferencia.TabIndex = 9
		Me.TblReferencia.Tabla = "TblReferencias"
		Me.TblReferencia.titulo = "&Referencia"
		'
		'TblTerceroAux
		'
		Me.TblTerceroAux._EsConsulta = False
		Me.TblTerceroAux._EsGrid = False
		Me.TblTerceroAux._EsPersonaliza = False
		Me.TblTerceroAux._EsTactil = False
		Me.TblTerceroAux.BackColor = System.Drawing.Color.Transparent
		Me.TblTerceroAux.CampoClave1 = Nothing
		Me.TblTerceroAux.CampoDes = Nothing
		Me.TblTerceroAux.Location = New System.Drawing.Point(2, 66)
		Me.TblTerceroAux.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblTerceroAux.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblTerceroAux.Name = "TblTerceroAux"
		Me.TblTerceroAux.P_Edicion = 1
		Me.TblTerceroAux.P_STT = Nothing
		Me.TblTerceroAux.P_Tooltip = Nothing
		Me.TblTerceroAux.PReadOnly = False
		Me.TblTerceroAux.Size = New System.Drawing.Size(362, 22)
		Me.TblTerceroAux.TabIndex = 5
		Me.TblTerceroAux.Tabla = "TblTercerosAux"
		Me.TblTerceroAux.titulo = "&Tercero Aux"
		'
		'DatVence
		'
		Me.DatVence.EditValue = Nothing
		Me.DatVence.EnterMoveNextControl = True
		Me.DatVence.Location = New System.Drawing.Point(876, 24)
		Me.DatVence.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatVence.Name = "DatVence"
		Me.DatVence.P_Defecto = CType(0, Byte)
		Me.DatVence.P_HgiNavegar = Nothing
		Me.DatVence.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatVence.Properties.Appearance.Options.UseFont = True
		Me.DatVence.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatVence.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatVence.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatVence.Properties.ValidateOnEnterKey = True
		Me.DatVence.Size = New System.Drawing.Size(76, 20)
		Me.DatVence.TabIndex = 16
		'
		'DatFecha
		'
		Me.DatFecha.EditValue = Nothing
		Me.DatFecha.EnterMoveNextControl = True
		Me.DatFecha.Location = New System.Drawing.Point(876, 3)
		Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFecha.Name = "DatFecha"
		Me.DatFecha.P_Defecto = CType(0, Byte)
		Me.DatFecha.P_HgiNavegar = Nothing
		Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFecha.Properties.Appearance.Options.UseFont = True
		Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFecha.Properties.ValidateOnEnterKey = True
		Me.DatFecha.Size = New System.Drawing.Size(76, 20)
		Me.DatFecha.TabIndex = 14
		'
		'ChkCartera
		'
		Me.ChkCartera.DeshabilitaM = True
		Me.ChkCartera.Location = New System.Drawing.Point(711, 45)
		Me.ChkCartera.Name = "ChkCartera"
		Me.ChkCartera.P_Edicion = 1
		Me.ChkCartera.Properties.AutoHeight = False
		Me.ChkCartera.Properties.AutoWidth = True
		Me.ChkCartera.Properties.Caption = "Cartera"
		Me.ChkCartera.Size = New System.Drawing.Size(59, 19)
		Me.ChkCartera.TabIndex = 12
		'
		'LblPlazo
		'
		Me.LblPlazo.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblPlazo.Appearance.Options.UseFont = True
		Me.LblPlazo.Location = New System.Drawing.Point(873, 45)
		Me.LblPlazo.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblPlazo.Name = "LblPlazo"
		Me.LblPlazo.P_Defecto = CType(0, Byte)
		Me.LblPlazo.P_Edicion = 1
		Me.LblPlazo.Size = New System.Drawing.Size(25, 20)
		Me.LblPlazo.TabIndex = 22
		Me.LblPlazo.Text = "Plazo"
		Me.LblPlazo.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtPlazo
		'
		Me.TxtPlazo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPlazo.EnterMoveNextControl = True
		Me.TxtPlazo.Location = New System.Drawing.Point(909, 45)
		Me.TxtPlazo.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtPlazo.Name = "TxtPlazo"
		Me.TxtPlazo.P_Defecto = CType(1, Byte)
		Me.TxtPlazo.P_Edicion = 1
		Me.TxtPlazo.P_HgiNavegar = Nothing
		Me.TxtPlazo.P_Muestra = False
		Me.TxtPlazo.P_Tabla = Nothing
		Me.TxtPlazo.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtPlazo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtPlazo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtPlazo.Properties.Appearance.Options.UseBackColor = True
		Me.TxtPlazo.Properties.Appearance.Options.UseFont = True
		Me.TxtPlazo.Properties.Appearance.Options.UseForeColor = True
		Me.TxtPlazo.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPlazo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPlazo.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtPlazo.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtPlazo.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtPlazo.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtPlazo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtPlazo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtPlazo.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtPlazo.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtPlazo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtPlazo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtPlazo.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtPlazo.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtPlazo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPlazo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPlazo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtPlazo.Size = New System.Drawing.Size(43, 20)
		Me.TxtPlazo.TabIndex = 23
		Me.TxtPlazo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'LblVence
		'
		Me.LblVence.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblVence.Appearance.Options.UseFont = True
		Me.LblVence.Location = New System.Drawing.Point(832, 24)
		Me.LblVence.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblVence.Name = "LblVence"
		Me.LblVence.P_Defecto = CType(0, Byte)
		Me.LblVence.P_Edicion = 1
		Me.LblVence.Size = New System.Drawing.Size(29, 20)
		Me.LblVence.TabIndex = 15
		Me.LblVence.Text = "Vence"
		Me.LblVence.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblFecha
		'
		Me.LblFecha.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblFecha.Appearance.Options.UseFont = True
		Me.LblFecha.Location = New System.Drawing.Point(832, 3)
		Me.LblFecha.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblFecha.Name = "LblFecha"
		Me.LblFecha.P_Defecto = CType(0, Byte)
		Me.LblFecha.P_Edicion = 1
		Me.LblFecha.Size = New System.Drawing.Size(29, 20)
		Me.LblFecha.TabIndex = 13
		Me.LblFecha.Text = "Fecha"
		Me.LblFecha.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'ChkIvaIncluido
		'
		Me.ChkIvaIncluido.DeshabilitaM = True
		Me.ChkIvaIncluido.Location = New System.Drawing.Point(711, 66)
		Me.ChkIvaIncluido.Name = "ChkIvaIncluido"
		Me.ChkIvaIncluido.P_Edicion = 1
		Me.ChkIvaIncluido.Properties.AutoHeight = False
		Me.ChkIvaIncluido.Properties.AutoWidth = True
		Me.ChkIvaIncluido.Properties.Caption = "Iva Inc"
		Me.ChkIvaIncluido.Size = New System.Drawing.Size(56, 19)
		Me.ChkIvaIncluido.TabIndex = 13
		Me.ChkIvaIncluido.TabStop = False
		'
		'LblPedido
		'
		Me.LblPedido.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblPedido.Appearance.Options.UseFont = True
		Me.LblPedido.Location = New System.Drawing.Point(710, 3)
		Me.LblPedido.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblPedido.Name = "LblPedido"
		Me.LblPedido.P_Defecto = CType(0, Byte)
		Me.LblPedido.P_Edicion = 1
		Me.LblPedido.Size = New System.Drawing.Size(32, 20)
		Me.LblPedido.TabIndex = 17
		Me.LblPedido.Text = "Pedido"
		Me.LblPedido.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblDocRef
		'
		Me.LblDocRef.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblDocRef.Appearance.Options.UseFont = True
		Me.LblDocRef.Location = New System.Drawing.Point(710, 24)
		Me.LblDocRef.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblDocRef.Name = "LblDocRef"
		Me.LblDocRef.P_Defecto = CType(0, Byte)
		Me.LblDocRef.P_Edicion = -1
		Me.LblDocRef.Size = New System.Drawing.Size(39, 20)
		Me.LblDocRef.TabIndex = 19
		Me.LblDocRef.Text = "Doc Ref"
		Me.LblDocRef.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TblBodegaD
		'
		Me.TblBodegaD._EsConsulta = False
		Me.TblBodegaD._EsGrid = False
		Me.TblBodegaD._EsPersonaliza = False
		Me.TblBodegaD._EsTactil = False
		Me.TblBodegaD.BackColor = System.Drawing.Color.Transparent
		Me.TblBodegaD.CampoClave1 = Nothing
		Me.TblBodegaD.CampoDes = Nothing
		Me.TblBodegaD.Enabled = False
		Me.TblBodegaD.Location = New System.Drawing.Point(373, 24)
		Me.TblBodegaD.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblBodegaD.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblBodegaD.Name = "TblBodegaD"
		Me.TblBodegaD.P_Edicion = 1
		Me.TblBodegaD.P_STT = Nothing
		Me.TblBodegaD.P_Tooltip = Nothing
		Me.TblBodegaD.PReadOnly = False
		Me.TblBodegaD.Size = New System.Drawing.Size(334, 22)
		Me.TblBodegaD.TabIndex = 8
		Me.TblBodegaD.Tabla = "TblBodegas"
		Me.TblBodegaD.titulo = "&Bodega D"
		'
		'TblBodega
		'
		Me.TblBodega._EsConsulta = False
		Me.TblBodega._EsGrid = False
		Me.TblBodega._EsPersonaliza = False
		Me.TblBodega._EsTactil = False
		Me.TblBodega.BackColor = System.Drawing.Color.Transparent
		Me.TblBodega.CampoClave1 = Nothing
		Me.TblBodega.CampoDes = Nothing
		Me.TblBodega.Enabled = False
		Me.TblBodega.Location = New System.Drawing.Point(373, 3)
		Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblBodega.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblBodega.Name = "TblBodega"
		Me.TblBodega.P_Edicion = 1
		Me.TblBodega.P_STT = Nothing
		Me.TblBodega.P_Tooltip = Nothing
		Me.TblBodega.PReadOnly = False
		Me.TblBodega.Size = New System.Drawing.Size(334, 22)
		Me.TblBodega.TabIndex = 7
		Me.TblBodega.Tabla = "TblBodegas"
		Me.TblBodega.titulo = "&Bodega"
		'
		'TblVendedor
		'
		Me.TblVendedor._EsConsulta = False
		Me.TblVendedor._EsGrid = False
		Me.TblVendedor._EsPersonaliza = False
		Me.TblVendedor._EsTactil = False
		Me.TblVendedor.BackColor = System.Drawing.Color.Transparent
		Me.TblVendedor.CampoClave1 = Nothing
		Me.TblVendedor.CampoDes = Nothing
		Me.TblVendedor.Enabled = False
		Me.TblVendedor.Location = New System.Drawing.Point(2, 45)
		Me.TblVendedor.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblVendedor.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblVendedor.Name = "TblVendedor"
		Me.TblVendedor.P_Edicion = 1
		Me.TblVendedor.P_STT = Nothing
		Me.TblVendedor.P_Tooltip = Nothing
		Me.TblVendedor.PReadOnly = False
		Me.TblVendedor.Size = New System.Drawing.Size(362, 22)
		Me.TblVendedor.TabIndex = 4
		Me.TblVendedor.Tabla = "TblVendedores"
		Me.TblVendedor.titulo = "&Vendedor"
		'
		'TblTercero
		'
		Me.TblTercero._EsConsulta = False
		Me.TblTercero._EsGrid = False
		Me.TblTercero._EsPersonaliza = False
		Me.TblTercero._EsTactil = False
		Me.TblTercero.BackColor = System.Drawing.Color.Transparent
		Me.TblTercero.CampoClave1 = Nothing
		Me.TblTercero.CampoDes = Nothing
		Me.TblTercero.Location = New System.Drawing.Point(2, 3)
		Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblTercero.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblTercero.Name = "TblTercero"
		Me.TblTercero.P_Edicion = -1
		Me.TblTercero.P_STT = Nothing
		Me.TblTercero.P_Tooltip = Nothing
		Me.TblTercero.PReadOnly = False
		Me.TblTercero.Size = New System.Drawing.Size(362, 22)
		Me.TblTercero.TabIndex = 2
		Me.TblTercero.Tabla = "TblTerceros"
		Me.TblTercero.titulo = "&Tercero"
		'
		'LblPorDescuento
		'
		Me.LblPorDescuento.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblPorDescuento.Appearance.Options.UseFont = True
		Me.LblPorDescuento.Location = New System.Drawing.Point(873, 70)
		Me.LblPorDescuento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblPorDescuento.Name = "LblPorDescuento"
		Me.LblPorDescuento.P_Defecto = CType(0, Byte)
		Me.LblPorDescuento.P_Edicion = 1
		Me.LblPorDescuento.Size = New System.Drawing.Size(27, 20)
		Me.LblPorDescuento.TabIndex = 24
		Me.LblPorDescuento.Text = "Desc."
		Me.LblPorDescuento.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Datos2A
		'
		Me.Datos2A.Appearance.Header.BackColor = System.Drawing.Color.Transparent
		Me.Datos2A.Appearance.Header.Options.UseBackColor = True
		Me.Datos2A.Appearance.HeaderActive.BackColor = System.Drawing.Color.Transparent
		Me.Datos2A.Appearance.HeaderActive.Options.UseBackColor = True
		Me.Datos2A.Controls.Add(Me.TblConceptoDocAdicional)
		Me.Datos2A.Controls.Add(Me.TxtConceptosDIAN)
		Me.Datos2A.Controls.Add(Me.DgrDescuento)
		Me.Datos2A.Controls.Add(Me.TblParametro1)
		Me.Datos2A.Controls.Add(Me.CboIntervaloCuotas)
		Me.Datos2A.Controls.Add(Me.LblIntervaloCuotas)
		Me.Datos2A.Controls.Add(Me.TxtCuotas)
		Me.Datos2A.Controls.Add(Me.LblCuotas1)
		Me.Datos2A.Controls.Add(Me.TblTipoEvento)
		Me.Datos2A.Controls.Add(Me.DatFecha1)
		Me.Datos2A.Controls.Add(Me.TxtCampo1)
		Me.Datos2A.Controls.Add(Me.TxtReferencia3)
		Me.Datos2A.Controls.Add(Me.TxtReferencia2)
		Me.Datos2A.Controls.Add(Me.DatFecha4)
		Me.Datos2A.Controls.Add(Me.TxtReferencia1)
		Me.Datos2A.Controls.Add(Me.DatFecha3)
		Me.Datos2A.Controls.Add(Me.DatFecha2)
		Me.Datos2A.Controls.Add(Me.TblTransportador)
		Me.Datos2A.Controls.Add(Me.TblMoneda)
		Me.Datos2A.Controls.Add(Me.LblReferencia3)
		Me.Datos2A.Controls.Add(Me.LblReferencia2)
		Me.Datos2A.Controls.Add(Me.LblReferencia1)
		Me.Datos2A.Controls.Add(Me.LblFecha4)
		Me.Datos2A.Controls.Add(Me.LblFecha3)
		Me.Datos2A.Controls.Add(Me.LblFecha2)
		Me.Datos2A.Controls.Add(Me.LblFecha1)
		Me.Datos2A.Controls.Add(Me.CmdCalcular)
		Me.Datos2A.Controls.Add(Me.TblSubCCosto)
		Me.Datos2A.Controls.Add(Me.TblCCosto)
		Me.Datos2A.Controls.Add(Me.TblSucursal)
		Me.Datos2A.Controls.Add(Me.LblCampo1)
		Me.Datos2A.Name = "Datos2A"
		Me.Datos2A.Size = New System.Drawing.Size(1128, 136)
		Me.Datos2A.Tag = "-1"
		Me.Datos2A.Text = "Ubicacion"
		'
		'TblConceptoDocAdicional
		'
		Me.TblConceptoDocAdicional._EsConsulta = False
		Me.TblConceptoDocAdicional._EsGrid = False
		Me.TblConceptoDocAdicional._EsPersonaliza = False
		Me.TblConceptoDocAdicional._EsTactil = False
		Me.TblConceptoDocAdicional.BackColor = System.Drawing.Color.Transparent
		Me.TblConceptoDocAdicional.CampoClave1 = Nothing
		Me.TblConceptoDocAdicional.CampoDes = Nothing
		Me.TblConceptoDocAdicional.Location = New System.Drawing.Point(298, 108)
		Me.TblConceptoDocAdicional.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblConceptoDocAdicional.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblConceptoDocAdicional.Name = "TblConceptoDocAdicional"
		Me.TblConceptoDocAdicional.P_Edicion = 1
		Me.TblConceptoDocAdicional.P_STT = Nothing
		Me.TblConceptoDocAdicional.P_Tooltip = Nothing
		Me.TblConceptoDocAdicional.PReadOnly = False
		Me.TblConceptoDocAdicional.Size = New System.Drawing.Size(285, 20)
		Me.TblConceptoDocAdicional.TabIndex = 774
		Me.TblConceptoDocAdicional.Tabla = "TblConceptosDocAdicionalDIAN"
		Me.TblConceptoDocAdicional.titulo = "Cpto.Doc.Adicional"
		'
		'TxtConceptosDIAN
		'
		Me.TxtConceptosDIAN._EsConsulta = False
		Me.TxtConceptosDIAN._EsGrid = False
		Me.TxtConceptosDIAN._EsPersonaliza = False
		Me.TxtConceptosDIAN._EsTactil = False
		Me.TxtConceptosDIAN.BackColor = System.Drawing.Color.Transparent
		Me.TxtConceptosDIAN.CampoClave1 = Nothing
		Me.TxtConceptosDIAN.CampoDes = Nothing
		Me.TxtConceptosDIAN.Location = New System.Drawing.Point(299, 45)
		Me.TxtConceptosDIAN.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TxtConceptosDIAN.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TxtConceptosDIAN.Name = "TxtConceptosDIAN"
		Me.TxtConceptosDIAN.P_Edicion = -1
		Me.TxtConceptosDIAN.P_STT = Nothing
		Me.TxtConceptosDIAN.P_Tooltip = Nothing
		Me.TxtConceptosDIAN.PReadOnly = False
		Me.TxtConceptosDIAN.Size = New System.Drawing.Size(292, 20)
		Me.TxtConceptosDIAN.TabIndex = 773
		Me.TxtConceptosDIAN.Tabla = "TblConceptosNotasDIAN"
		Me.TxtConceptosDIAN.titulo = "&Notas DIAN"
		'
		'DgrDescuento
		'
		Me.DgrDescuento.Adicionar = True
		Me.DgrDescuento.AutoGuardar = False
		Me.DgrDescuento.CamposAnt = True
		Me.DgrDescuento.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrDescuento.Defecto = True
		Me.DgrDescuento.DesactivarEvento = False
		Me.DgrDescuento.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrDescuento.Location = New System.Drawing.Point(747, 4)
		Me.DgrDescuento.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrDescuento.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrDescuento.MuestraGrupo = False
		Me.DgrDescuento.MuestraTitulo = True
		Me.DgrDescuento.Name = "DgrDescuento"
		Me.DgrDescuento.P_Edicion = 1
		Me.DgrDescuento.Size = New System.Drawing.Size(204, 126)
		Me.DgrDescuento.SoloLectura = False
		Me.DgrDescuento.SoloLecturaW = False
		Me.DgrDescuento.TabIndex = 772
		Me.DgrDescuento.TeclaMaestro = False
		Me.DgrDescuento.Titulo = "Descuento Financiero"
		Me.DgrDescuento.ValidaCeros = True
		'
		'TblParametro1
		'
		Me.TblParametro1._EsConsulta = False
		Me.TblParametro1._EsGrid = False
		Me.TblParametro1._EsPersonaliza = False
		Me.TblParametro1._EsTactil = False
		Me.TblParametro1.BackColor = System.Drawing.Color.Transparent
		Me.TblParametro1.CampoClave1 = Nothing
		Me.TblParametro1.CampoDes = Nothing
		Me.TblParametro1.Location = New System.Drawing.Point(299, 3)
		Me.TblParametro1.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblParametro1.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblParametro1.Name = "TblParametro1"
		Me.TblParametro1.P_Edicion = 1
		Me.TblParametro1.P_STT = Nothing
		Me.TblParametro1.P_Tooltip = Nothing
		Me.TblParametro1.PReadOnly = False
		Me.TblParametro1.Size = New System.Drawing.Size(292, 20)
		Me.TblParametro1.TabIndex = 36
		Me.TblParametro1.Tabla = "TblDocParametro1"
		Me.TblParametro1.titulo = "&Parametro1"
		'
		'CboIntervaloCuotas
		'
		Me.CboIntervaloCuotas.EnterMoveNextControl = True
		Me.CboIntervaloCuotas.Location = New System.Drawing.Point(474, 24)
		Me.CboIntervaloCuotas.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboIntervaloCuotas.Name = "CboIntervaloCuotas"
		Me.CboIntervaloCuotas.P_Defecto = CType(0, Byte)
		Me.CboIntervaloCuotas.P_Edicion = 1
		Me.CboIntervaloCuotas.P_HgiNavegar = Nothing
		Me.CboIntervaloCuotas.P_OcultarColumna0 = True
		Me.CboIntervaloCuotas.P_OcultarColumna2 = True
		Me.CboIntervaloCuotas.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboIntervaloCuotas.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboIntervaloCuotas.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboIntervaloCuotas.Properties.Appearance.Options.UseBackColor = True
		Me.CboIntervaloCuotas.Properties.Appearance.Options.UseFont = True
		Me.CboIntervaloCuotas.Properties.Appearance.Options.UseForeColor = True
		Me.CboIntervaloCuotas.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboIntervaloCuotas.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboIntervaloCuotas.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboIntervaloCuotas.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CboIntervaloCuotas.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboIntervaloCuotas.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboIntervaloCuotas.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboIntervaloCuotas.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CboIntervaloCuotas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.CboIntervaloCuotas.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboIntervaloCuotas.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboIntervaloCuotas.Size = New System.Drawing.Size(116, 20)
		Me.CboIntervaloCuotas.TabIndex = 41
		'
		'LblIntervaloCuotas
		'
		Me.LblIntervaloCuotas.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblIntervaloCuotas.Appearance.Options.UseFont = True
		Me.LblIntervaloCuotas.Location = New System.Drawing.Point(416, 24)
		Me.LblIntervaloCuotas.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblIntervaloCuotas.Name = "LblIntervaloCuotas"
		Me.LblIntervaloCuotas.P_Defecto = CType(0, Byte)
		Me.LblIntervaloCuotas.P_Edicion = 1
		Me.LblIntervaloCuotas.Size = New System.Drawing.Size(44, 20)
		Me.LblIntervaloCuotas.TabIndex = 41
		Me.LblIntervaloCuotas.Text = "Intervalo"
		Me.LblIntervaloCuotas.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtCuotas
		'
		Me.TxtCuotas.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCuotas.EnterMoveNextControl = True
		Me.TxtCuotas.Location = New System.Drawing.Point(371, 24)
		Me.TxtCuotas.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtCuotas.Name = "TxtCuotas"
		Me.TxtCuotas.P_Defecto = CType(1, Byte)
		Me.TxtCuotas.P_Edicion = 1
		Me.TxtCuotas.P_HgiNavegar = Nothing
		Me.TxtCuotas.P_Muestra = False
		Me.TxtCuotas.P_Tabla = Nothing
		Me.TxtCuotas.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtCuotas.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtCuotas.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtCuotas.Properties.Appearance.Options.UseBackColor = True
		Me.TxtCuotas.Properties.Appearance.Options.UseFont = True
		Me.TxtCuotas.Properties.Appearance.Options.UseForeColor = True
		Me.TxtCuotas.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCuotas.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCuotas.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtCuotas.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtCuotas.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtCuotas.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtCuotas.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtCuotas.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtCuotas.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtCuotas.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtCuotas.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtCuotas.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtCuotas.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtCuotas.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtCuotas.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCuotas.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCuotas.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCuotas.Size = New System.Drawing.Size(39, 20)
		Me.TxtCuotas.TabIndex = 38
		Me.TxtCuotas.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'LblCuotas1
		'
		Me.LblCuotas1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblCuotas1.Appearance.Options.UseFont = True
		Me.LblCuotas1.Location = New System.Drawing.Point(299, 27)
		Me.LblCuotas1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblCuotas1.Name = "LblCuotas1"
		Me.LblCuotas1.P_Defecto = CType(0, Byte)
		Me.LblCuotas1.P_Edicion = 1
		Me.LblCuotas1.Size = New System.Drawing.Size(34, 20)
		Me.LblCuotas1.TabIndex = 37
		Me.LblCuotas1.Text = "Cuotas"
		Me.LblCuotas1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TblTipoEvento
		'
		Me.TblTipoEvento._EsConsulta = False
		Me.TblTipoEvento._EsGrid = False
		Me.TblTipoEvento._EsPersonaliza = False
		Me.TblTipoEvento._EsTactil = False
		Me.TblTipoEvento.BackColor = System.Drawing.Color.Transparent
		Me.TblTipoEvento.CampoClave1 = Nothing
		Me.TblTipoEvento.CampoDes = Nothing
		Me.TblTipoEvento.Location = New System.Drawing.Point(0, 66)
		Me.TblTipoEvento.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblTipoEvento.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblTipoEvento.Name = "TblTipoEvento"
		Me.TblTipoEvento.P_Edicion = 1
		Me.TblTipoEvento.P_STT = Nothing
		Me.TblTipoEvento.P_Tooltip = Nothing
		Me.TblTipoEvento.PReadOnly = False
		Me.TblTipoEvento.Size = New System.Drawing.Size(292, 20)
		Me.TblTipoEvento.TabIndex = 33
		Me.TblTipoEvento.Tabla = "TblTiposEvento"
		Me.TblTipoEvento.titulo = "&TipoEvento"
		'
		'DatFecha1
		'
		Me.DatFecha1.EditValue = Nothing
		Me.DatFecha1.EnterMoveNextControl = True
		Me.DatFecha1.Location = New System.Drawing.Point(646, 3)
		Me.DatFecha1.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFecha1.Name = "DatFecha1"
		Me.DatFecha1.P_Defecto = CType(0, Byte)
		Me.DatFecha1.P_HgiNavegar = Nothing
		Me.DatFecha1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFecha1.Properties.Appearance.Options.UseFont = True
		Me.DatFecha1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFecha1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFecha1.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFecha1.Properties.ValidateOnEnterKey = True
		Me.DatFecha1.Size = New System.Drawing.Size(95, 20)
		Me.DatFecha1.TabIndex = 49
		'
		'TxtCampo1
		'
		Me.TxtCampo1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCampo1.EnterMoveNextControl = True
		Me.TxtCampo1.Location = New System.Drawing.Point(669, 105)
		Me.TxtCampo1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtCampo1.Name = "TxtCampo1"
		Me.TxtCampo1.P_Defecto = CType(0, Byte)
		Me.TxtCampo1.P_Edicion = 1
		Me.TxtCampo1.P_HgiNavegar = Nothing
		Me.TxtCampo1.P_Muestra = False
		Me.TxtCampo1.P_Tabla = Nothing
		Me.TxtCampo1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtCampo1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtCampo1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtCampo1.Properties.Appearance.Options.UseBackColor = True
		Me.TxtCampo1.Properties.Appearance.Options.UseFont = True
		Me.TxtCampo1.Properties.Appearance.Options.UseForeColor = True
		Me.TxtCampo1.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCampo1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCampo1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtCampo1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtCampo1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtCampo1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtCampo1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtCampo1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtCampo1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtCampo1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtCampo1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Silver
		Me.TxtCampo1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtCampo1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtCampo1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtCampo1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCampo1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCampo1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCampo1.Size = New System.Drawing.Size(27, 20)
		Me.TxtCampo1.TabIndex = 40
		Me.TxtCampo1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'TxtReferencia3
		'
		Me.TxtReferencia3.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtReferencia3.EnterMoveNextControl = True
		Me.TxtReferencia3.Location = New System.Drawing.Point(371, 87)
		Me.TxtReferencia3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtReferencia3.Name = "TxtReferencia3"
		Me.TxtReferencia3.P_Defecto = CType(0, Byte)
		Me.TxtReferencia3.P_Edicion = 1
		Me.TxtReferencia3.P_HgiNavegar = Nothing
		Me.TxtReferencia3.P_Muestra = False
		Me.TxtReferencia3.P_Tabla = Nothing
		Me.TxtReferencia3.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtReferencia3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtReferencia3.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtReferencia3.Properties.Appearance.Options.UseBackColor = True
		Me.TxtReferencia3.Properties.Appearance.Options.UseFont = True
		Me.TxtReferencia3.Properties.Appearance.Options.UseForeColor = True
		Me.TxtReferencia3.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtReferencia3.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtReferencia3.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtReferencia3.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtReferencia3.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtReferencia3.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtReferencia3.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtReferencia3.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtReferencia3.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtReferencia3.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtReferencia3.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Silver
		Me.TxtReferencia3.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtReferencia3.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtReferencia3.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtReferencia3.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtReferencia3.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtReferencia3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtReferencia3.Size = New System.Drawing.Size(59, 20)
		Me.TxtReferencia3.TabIndex = 46
		Me.TxtReferencia3.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'TxtReferencia2
		'
		Me.TxtReferencia2.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtReferencia2.EnterMoveNextControl = True
		Me.TxtReferencia2.Location = New System.Drawing.Point(528, 66)
		Me.TxtReferencia2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtReferencia2.Name = "TxtReferencia2"
		Me.TxtReferencia2.P_Defecto = CType(0, Byte)
		Me.TxtReferencia2.P_Edicion = 1
		Me.TxtReferencia2.P_HgiNavegar = Nothing
		Me.TxtReferencia2.P_Muestra = False
		Me.TxtReferencia2.P_Tabla = Nothing
		Me.TxtReferencia2.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtReferencia2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtReferencia2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtReferencia2.Properties.Appearance.Options.UseBackColor = True
		Me.TxtReferencia2.Properties.Appearance.Options.UseFont = True
		Me.TxtReferencia2.Properties.Appearance.Options.UseForeColor = True
		Me.TxtReferencia2.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtReferencia2.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtReferencia2.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtReferencia2.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtReferencia2.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtReferencia2.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtReferencia2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtReferencia2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtReferencia2.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtReferencia2.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtReferencia2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Silver
		Me.TxtReferencia2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtReferencia2.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtReferencia2.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtReferencia2.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtReferencia2.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtReferencia2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtReferencia2.Size = New System.Drawing.Size(59, 20)
		Me.TxtReferencia2.TabIndex = 44
		Me.TxtReferencia2.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'DatFecha4
		'
		Me.DatFecha4.EditValue = Nothing
		Me.DatFecha4.EnterMoveNextControl = True
		Me.DatFecha4.Location = New System.Drawing.Point(646, 66)
		Me.DatFecha4.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFecha4.Name = "DatFecha4"
		Me.DatFecha4.P_Defecto = CType(0, Byte)
		Me.DatFecha4.P_HgiNavegar = Nothing
		Me.DatFecha4.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFecha4.Properties.Appearance.Options.UseFont = True
		Me.DatFecha4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFecha4.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFecha4.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFecha4.Properties.ValidateOnEnterKey = True
		Me.DatFecha4.Size = New System.Drawing.Size(96, 20)
		Me.DatFecha4.TabIndex = 55
		'
		'TxtReferencia1
		'
		Me.TxtReferencia1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtReferencia1.EnterMoveNextControl = True
		Me.TxtReferencia1.Location = New System.Drawing.Point(371, 66)
		Me.TxtReferencia1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtReferencia1.Name = "TxtReferencia1"
		Me.TxtReferencia1.P_Defecto = CType(0, Byte)
		Me.TxtReferencia1.P_Edicion = 1
		Me.TxtReferencia1.P_HgiNavegar = Nothing
		Me.TxtReferencia1.P_Muestra = False
		Me.TxtReferencia1.P_Tabla = Nothing
		Me.TxtReferencia1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtReferencia1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtReferencia1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtReferencia1.Properties.Appearance.Options.UseBackColor = True
		Me.TxtReferencia1.Properties.Appearance.Options.UseFont = True
		Me.TxtReferencia1.Properties.Appearance.Options.UseForeColor = True
		Me.TxtReferencia1.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtReferencia1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtReferencia1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtReferencia1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtReferencia1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtReferencia1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtReferencia1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtReferencia1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtReferencia1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtReferencia1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtReferencia1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Silver
		Me.TxtReferencia1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtReferencia1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtReferencia1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtReferencia1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtReferencia1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtReferencia1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtReferencia1.Size = New System.Drawing.Size(59, 20)
		Me.TxtReferencia1.TabIndex = 42
		Me.TxtReferencia1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'DatFecha3
		'
		Me.DatFecha3.EditValue = Nothing
		Me.DatFecha3.EnterMoveNextControl = True
		Me.DatFecha3.Location = New System.Drawing.Point(646, 45)
		Me.DatFecha3.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFecha3.Name = "DatFecha3"
		Me.DatFecha3.P_Defecto = CType(0, Byte)
		Me.DatFecha3.P_HgiNavegar = Nothing
		Me.DatFecha3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFecha3.Properties.Appearance.Options.UseFont = True
		Me.DatFecha3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFecha3.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFecha3.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFecha3.Properties.ValidateOnEnterKey = True
		Me.DatFecha3.Size = New System.Drawing.Size(96, 20)
		Me.DatFecha3.TabIndex = 53
		'
		'DatFecha2
		'
		Me.DatFecha2.EditValue = Nothing
		Me.DatFecha2.EnterMoveNextControl = True
		Me.DatFecha2.Location = New System.Drawing.Point(646, 24)
		Me.DatFecha2.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFecha2.Name = "DatFecha2"
		Me.DatFecha2.P_Defecto = CType(0, Byte)
		Me.DatFecha2.P_HgiNavegar = Nothing
		Me.DatFecha2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFecha2.Properties.Appearance.Options.UseFont = True
		Me.DatFecha2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFecha2.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFecha2.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFecha2.Properties.ValidateOnEnterKey = True
		Me.DatFecha2.Size = New System.Drawing.Size(96, 20)
		Me.DatFecha2.TabIndex = 51
		'
		'TblTransportador
		'
		Me.TblTransportador._EsConsulta = False
		Me.TblTransportador._EsGrid = False
		Me.TblTransportador._EsPersonaliza = False
		Me.TblTransportador._EsTactil = False
		Me.TblTransportador.BackColor = System.Drawing.Color.Transparent
		Me.TblTransportador.CampoClave1 = Nothing
		Me.TblTransportador.CampoDes = Nothing
		Me.TblTransportador.Location = New System.Drawing.Point(0, 108)
		Me.TblTransportador.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblTransportador.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblTransportador.Name = "TblTransportador"
		Me.TblTransportador.P_Edicion = 1
		Me.TblTransportador.P_STT = Nothing
		Me.TblTransportador.P_Tooltip = Nothing
		Me.TblTransportador.PReadOnly = False
		Me.TblTransportador.Size = New System.Drawing.Size(292, 20)
		Me.TblTransportador.TabIndex = 35
		Me.TblTransportador.Tabla = "TblTransportadores"
		Me.TblTransportador.titulo = "&Transportador"
		'
		'TblMoneda
		'
		Me.TblMoneda._EsConsulta = False
		Me.TblMoneda._EsGrid = False
		Me.TblMoneda._EsPersonaliza = False
		Me.TblMoneda._EsTactil = False
		Me.TblMoneda.BackColor = System.Drawing.Color.Transparent
		Me.TblMoneda.CampoClave1 = Nothing
		Me.TblMoneda.CampoDes = Nothing
		Me.TblMoneda.Location = New System.Drawing.Point(0, 87)
		Me.TblMoneda.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblMoneda.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblMoneda.Name = "TblMoneda"
		Me.TblMoneda.P_Edicion = 1
		Me.TblMoneda.P_STT = Nothing
		Me.TblMoneda.P_Tooltip = Nothing
		Me.TblMoneda.PReadOnly = False
		Me.TblMoneda.Size = New System.Drawing.Size(292, 20)
		Me.TblMoneda.TabIndex = 34
		Me.TblMoneda.Tabla = "TblMonedas"
		Me.TblMoneda.titulo = "&Moneda"
		'
		'LblReferencia3
		'
		Me.LblReferencia3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblReferencia3.Appearance.Options.UseFont = True
		Me.LblReferencia3.Location = New System.Drawing.Point(298, 90)
		Me.LblReferencia3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblReferencia3.Name = "LblReferencia3"
		Me.LblReferencia3.P_Defecto = CType(0, Byte)
		Me.LblReferencia3.P_Edicion = 1
		Me.LblReferencia3.Size = New System.Drawing.Size(26, 20)
		Me.LblReferencia3.TabIndex = 45
		Me.LblReferencia3.Text = "Ref 3"
		Me.LblReferencia3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblReferencia2
		'
		Me.LblReferencia2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblReferencia2.Appearance.Options.UseFont = True
		Me.LblReferencia2.Location = New System.Drawing.Point(456, 66)
		Me.LblReferencia2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblReferencia2.Name = "LblReferencia2"
		Me.LblReferencia2.P_Defecto = CType(0, Byte)
		Me.LblReferencia2.P_Edicion = 1
		Me.LblReferencia2.Size = New System.Drawing.Size(26, 20)
		Me.LblReferencia2.TabIndex = 43
		Me.LblReferencia2.Text = "Ref 2"
		Me.LblReferencia2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblReferencia1
		'
		Me.LblReferencia1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblReferencia1.Appearance.Options.UseFont = True
		Me.LblReferencia1.Location = New System.Drawing.Point(299, 69)
		Me.LblReferencia1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblReferencia1.Name = "LblReferencia1"
		Me.LblReferencia1.P_Defecto = CType(0, Byte)
		Me.LblReferencia1.P_Edicion = 1
		Me.LblReferencia1.Size = New System.Drawing.Size(26, 20)
		Me.LblReferencia1.TabIndex = 41
		Me.LblReferencia1.Text = "Ref 1"
		Me.LblReferencia1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblFecha4
		'
		Me.LblFecha4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblFecha4.Appearance.Options.UseFont = True
		Me.LblFecha4.Location = New System.Drawing.Point(597, 66)
		Me.LblFecha4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblFecha4.Name = "LblFecha4"
		Me.LblFecha4.P_Defecto = CType(0, Byte)
		Me.LblFecha4.P_Edicion = 1
		Me.LblFecha4.Size = New System.Drawing.Size(29, 20)
		Me.LblFecha4.TabIndex = 54
		Me.LblFecha4.Text = "Fecha"
		Me.LblFecha4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblFecha3
		'
		Me.LblFecha3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblFecha3.Appearance.Options.UseFont = True
		Me.LblFecha3.Location = New System.Drawing.Point(597, 45)
		Me.LblFecha3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblFecha3.Name = "LblFecha3"
		Me.LblFecha3.P_Defecto = CType(0, Byte)
		Me.LblFecha3.P_Edicion = 1
		Me.LblFecha3.Size = New System.Drawing.Size(29, 20)
		Me.LblFecha3.TabIndex = 52
		Me.LblFecha3.Text = "Fecha"
		Me.LblFecha3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblFecha2
		'
		Me.LblFecha2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblFecha2.Appearance.Options.UseFont = True
		Me.LblFecha2.Location = New System.Drawing.Point(597, 24)
		Me.LblFecha2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblFecha2.Name = "LblFecha2"
		Me.LblFecha2.P_Defecto = CType(0, Byte)
		Me.LblFecha2.P_Edicion = 1
		Me.LblFecha2.Size = New System.Drawing.Size(29, 20)
		Me.LblFecha2.TabIndex = 50
		Me.LblFecha2.Text = "Fecha"
		Me.LblFecha2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblFecha1
		'
		Me.LblFecha1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblFecha1.Appearance.Options.UseFont = True
		Me.LblFecha1.Location = New System.Drawing.Point(597, 3)
		Me.LblFecha1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblFecha1.Name = "LblFecha1"
		Me.LblFecha1.P_Defecto = CType(0, Byte)
		Me.LblFecha1.P_Edicion = 1
		Me.LblFecha1.Size = New System.Drawing.Size(29, 20)
		Me.LblFecha1.TabIndex = 48
		Me.LblFecha1.Text = "Fecha"
		Me.LblFecha1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CmdCalcular
		'
		Me.CmdCalcular.DeshabilitaM = True
		Me.CmdCalcular.Location = New System.Drawing.Point(549, 64)
		Me.CmdCalcular.Name = "CmdCalcular"
		Me.CmdCalcular.Oculta = False
		Me.CmdCalcular.P_Edicion = 1
		Me.CmdCalcular.Size = New System.Drawing.Size(34, 23)
		Me.CmdCalcular.TabIndex = 47
		Me.CmdCalcular.Text = "..."
		Me.CmdCalcular.Visible = False
		'
		'TblSubCCosto
		'
		Me.TblSubCCosto._EsConsulta = False
		Me.TblSubCCosto._EsGrid = False
		Me.TblSubCCosto._EsPersonaliza = False
		Me.TblSubCCosto._EsTactil = False
		Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
		Me.TblSubCCosto.CampoClave1 = Nothing
		Me.TblSubCCosto.CampoDes = Nothing
		Me.TblSubCCosto.Location = New System.Drawing.Point(0, 45)
		Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblSubCCosto.Name = "TblSubCCosto"
		Me.TblSubCCosto.P_Edicion = 1
		Me.TblSubCCosto.P_STT = Nothing
		Me.TblSubCCosto.P_Tooltip = Nothing
		Me.TblSubCCosto.PReadOnly = False
		Me.TblSubCCosto.Size = New System.Drawing.Size(292, 20)
		Me.TblSubCCosto.TabIndex = 32
		Me.TblSubCCosto.Tabla = "TblSubCCosto"
		Me.TblSubCCosto.titulo = "&Sub. CCosto"
		'
		'TblCCosto
		'
		Me.TblCCosto._EsConsulta = False
		Me.TblCCosto._EsGrid = False
		Me.TblCCosto._EsPersonaliza = False
		Me.TblCCosto._EsTactil = False
		Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
		Me.TblCCosto.CampoClave1 = Nothing
		Me.TblCCosto.CampoDes = Nothing
		Me.TblCCosto.Location = New System.Drawing.Point(0, 24)
		Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCCosto.Name = "TblCCosto"
		Me.TblCCosto.P_Edicion = 1
		Me.TblCCosto.P_STT = Nothing
		Me.TblCCosto.P_Tooltip = Nothing
		Me.TblCCosto.PReadOnly = False
		Me.TblCCosto.Size = New System.Drawing.Size(292, 20)
		Me.TblCCosto.TabIndex = 31
		Me.TblCCosto.Tabla = "TblCCosto"
		Me.TblCCosto.titulo = "&C.Costo"
		'
		'TblSucursal
		'
		Me.TblSucursal._EsConsulta = False
		Me.TblSucursal._EsGrid = False
		Me.TblSucursal._EsPersonaliza = False
		Me.TblSucursal._EsTactil = False
		Me.TblSucursal.BackColor = System.Drawing.Color.Transparent
		Me.TblSucursal.CampoClave1 = Nothing
		Me.TblSucursal.CampoDes = Nothing
		Me.TblSucursal.Location = New System.Drawing.Point(0, 3)
		Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblSucursal.Name = "TblSucursal"
		Me.TblSucursal.P_Edicion = 1
		Me.TblSucursal.P_STT = Nothing
		Me.TblSucursal.P_Tooltip = Nothing
		Me.TblSucursal.PReadOnly = False
		Me.TblSucursal.Size = New System.Drawing.Size(292, 20)
		Me.TblSucursal.TabIndex = 30
		Me.TblSucursal.Tabla = "TblSucursales"
		Me.TblSucursal.titulo = "&Sucursal"
		'
		'LblCampo1
		'
		Me.LblCampo1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblCampo1.Appearance.Options.UseFont = True
		Me.LblCampo1.Location = New System.Drawing.Point(597, 105)
		Me.LblCampo1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblCampo1.Name = "LblCampo1"
		Me.LblCampo1.P_Defecto = CType(0, Byte)
		Me.LblCampo1.P_Edicion = 1
		Me.LblCampo1.Size = New System.Drawing.Size(32, 20)
		Me.LblCampo1.TabIndex = 39
		Me.LblCampo1.Text = "Motivo"
		Me.LblCampo1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Datos3
		'
		Me.Datos3.Controls.Add(Me.TblProductoP)
		Me.Datos3.Controls.Add(Me.TxtCostoProd)
		Me.Datos3.Controls.Add(Me.GbLiqCostos)
		Me.Datos3.Controls.Add(Me.CmdProductoP)
		Me.Datos3.Controls.Add(Me.LblCostoProd)
		Me.Datos3.Controls.Add(Me.TxtCantidadProd)
		Me.Datos3.Controls.Add(Me.TblLoteP)
		Me.Datos3.Controls.Add(Me.LblBaseProd)
		Me.Datos3.Controls.Add(Me.TxtBaseProd)
		Me.Datos3.Controls.Add(Me.LblCantidadProd)
		Me.Datos3.Name = "Datos3"
		Me.Datos3.Size = New System.Drawing.Size(1128, 136)
		Me.Datos3.Tag = "1"
		Me.Datos3.Text = "Produccion"
		'
		'GbLiqCostos
		'
		Me.GbLiqCostos.BackColor = System.Drawing.Color.Transparent
		Me.GbLiqCostos.Controls.Add(Me.HgiLabel13)
		Me.GbLiqCostos.Controls.Add(Me.HgiLabel11)
		Me.GbLiqCostos.Controls.Add(Me.TxtTrCostos)
		Me.GbLiqCostos.Controls.Add(Me.TxtDocCostos)
		Me.GbLiqCostos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.GbLiqCostos.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.GbLiqCostos.Location = New System.Drawing.Point(372, 3)
		Me.GbLiqCostos.Name = "GbLiqCostos"
		Me.GbLiqCostos.P_Edicion = 1
		Me.GbLiqCostos.Size = New System.Drawing.Size(148, 79)
		Me.GbLiqCostos.TabIndex = 72
		Me.GbLiqCostos.TabStop = False
		Me.GbLiqCostos.Text = "Liquidación de Costos"
		'
		'HgiLabel13
		'
		Me.HgiLabel13.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel13.Appearance.Options.UseFont = True
		Me.HgiLabel13.Location = New System.Drawing.Point(6, 48)
		Me.HgiLabel13.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel13.Name = "HgiLabel13"
		Me.HgiLabel13.P_Defecto = CType(0, Byte)
		Me.HgiLabel13.P_Edicion = 1
		Me.HgiLabel13.Size = New System.Drawing.Size(54, 20)
		Me.HgiLabel13.TabIndex = 69
		Me.HgiLabel13.Text = "Documento"
		Me.HgiLabel13.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel11
		'
		Me.HgiLabel11.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel11.Appearance.Options.UseFont = True
		Me.HgiLabel11.Location = New System.Drawing.Point(6, 20)
		Me.HgiLabel11.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel11.Name = "HgiLabel11"
		Me.HgiLabel11.P_Defecto = CType(0, Byte)
		Me.HgiLabel11.P_Edicion = 1
		Me.HgiLabel11.Size = New System.Drawing.Size(57, 20)
		Me.HgiLabel11.TabIndex = 68
		Me.HgiLabel11.Text = "Transacción"
		Me.HgiLabel11.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtTrCostos
		'
		Me.TxtTrCostos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTrCostos.EnterMoveNextControl = True
		Me.TxtTrCostos.Location = New System.Drawing.Point(75, 20)
		Me.TxtTrCostos.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtTrCostos.Name = "TxtTrCostos"
		Me.TxtTrCostos.P_Defecto = CType(1, Byte)
		Me.TxtTrCostos.P_Edicion = 1
		Me.TxtTrCostos.P_HgiNavegar = Nothing
		Me.TxtTrCostos.P_Muestra = False
		Me.TxtTrCostos.P_Tabla = Nothing
		Me.TxtTrCostos.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtTrCostos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtTrCostos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtTrCostos.Properties.Appearance.Options.UseBackColor = True
		Me.TxtTrCostos.Properties.Appearance.Options.UseFont = True
		Me.TxtTrCostos.Properties.Appearance.Options.UseForeColor = True
		Me.TxtTrCostos.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTrCostos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTrCostos.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.TxtTrCostos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtTrCostos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtTrCostos.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtTrCostos.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtTrCostos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtTrCostos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtTrCostos.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtTrCostos.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtTrCostos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtTrCostos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtTrCostos.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtTrCostos.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtTrCostos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtTrCostos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTrCostos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTrCostos.Size = New System.Drawing.Size(43, 20)
		ToolTipTitleItem3.Text = "Transacción Referencia"
		SuperToolTip3.Items.Add(ToolTipTitleItem3)
		Me.TxtTrCostos.SuperTip = SuperToolTip3
		Me.TxtTrCostos.TabIndex = 22
		Me.TxtTrCostos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtTrCostos.ToolTip = "Transacción para liquidación de costos"
		'
		'TxtDocCostos
		'
		Me.TxtDocCostos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDocCostos.EnterMoveNextControl = True
		Me.TxtDocCostos.Location = New System.Drawing.Point(75, 48)
		Me.TxtDocCostos.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDocCostos.Name = "TxtDocCostos"
		Me.TxtDocCostos.P_Defecto = CType(1, Byte)
		Me.TxtDocCostos.P_Edicion = -1
		Me.TxtDocCostos.P_HgiNavegar = Nothing
		Me.TxtDocCostos.P_Muestra = False
		Me.TxtDocCostos.P_Tabla = Nothing
		Me.TxtDocCostos.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDocCostos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtDocCostos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtDocCostos.Properties.Appearance.Options.UseBackColor = True
		Me.TxtDocCostos.Properties.Appearance.Options.UseFont = True
		Me.TxtDocCostos.Properties.Appearance.Options.UseForeColor = True
		Me.TxtDocCostos.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtDocCostos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDocCostos.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.TxtDocCostos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtDocCostos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtDocCostos.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtDocCostos.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtDocCostos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtDocCostos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtDocCostos.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtDocCostos.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtDocCostos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtDocCostos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtDocCostos.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtDocCostos.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtDocCostos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtDocCostos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDocCostos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDocCostos.Properties.Mask.EditMask = "d"
		Me.TxtDocCostos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtDocCostos.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtDocCostos.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtDocCostos.Size = New System.Drawing.Size(43, 20)
		ToolTipTitleItem4.Text = "Documento Referencia"
		SuperToolTip4.Items.Add(ToolTipTitleItem4)
		Me.TxtDocCostos.SuperTip = SuperToolTip4
		Me.TxtDocCostos.TabIndex = 23
		Me.TxtDocCostos.TipoDato = FworkHgi.HgiText.TipoDatos.NumSf
		Me.TxtDocCostos.ToolTip = "Documento para liquidación de costos"
		'
		'TbImagenes
		'
		Me.TbImagenes.Controls.Add(Me.btnMostrar)
		Me.TbImagenes.Controls.Add(Me.HgiImagenes)
		Me.TbImagenes.Controls.Add(Me.DgrImagenes)
		Me.TbImagenes.Name = "TbImagenes"
		Me.TbImagenes.PageVisible = False
		Me.TbImagenes.Size = New System.Drawing.Size(1128, 136)
		Me.TbImagenes.Tag = -1
		Me.TbImagenes.Text = "Imagenes"
		'
		'btnMostrar
		'
		Me.btnMostrar.DeshabilitaM = True
		Me.btnMostrar.Location = New System.Drawing.Point(683, 70)
		Me.btnMostrar.Name = "btnMostrar"
		Me.btnMostrar.Oculta = False
		Me.btnMostrar.P_Edicion = 1
		Me.btnMostrar.Size = New System.Drawing.Size(60, 23)
		Me.btnMostrar.TabIndex = 73
		Me.btnMostrar.TabStop = False
		Me.btnMostrar.Text = "Visualizar"
		'
		'HgiImagenes
		'
		Me.HgiImagenes.Location = New System.Drawing.Point(503, 3)
		Me.HgiImagenes.Margin = New System.Windows.Forms.Padding(4)
		Me.HgiImagenes.Name = "HgiImagenes"
		Me.HgiImagenes.Size = New System.Drawing.Size(174, 122)
		Me.HgiImagenes.TabIndex = 72
		'
		'DgrImagenes
		'
		Me.DgrImagenes.Adicionar = True
		Me.DgrImagenes.AutoGuardar = True
		Me.DgrImagenes.CamposAnt = True
		Me.DgrImagenes.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrImagenes.Defecto = True
		Me.DgrImagenes.DesactivarEvento = False
		Me.DgrImagenes.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrImagenes.Location = New System.Drawing.Point(11, 3)
		Me.DgrImagenes.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrImagenes.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrImagenes.MuestraGrupo = False
		Me.DgrImagenes.MuestraTitulo = False
		Me.DgrImagenes.Name = "DgrImagenes"
		Me.DgrImagenes.P_Edicion = 1
		Me.DgrImagenes.Size = New System.Drawing.Size(464, 90)
		Me.DgrImagenes.SoloLectura = False
		Me.DgrImagenes.SoloLecturaW = False
		Me.DgrImagenes.TabIndex = 5
		Me.DgrImagenes.TeclaMaestro = False
		Me.DgrImagenes.Titulo = Nothing
		Me.DgrImagenes.ValidaCeros = True
		'
		'TbCasos
		'
		Me.TbCasos.Controls.Add(Me.LblNumCaso)
		Me.TbCasos.Controls.Add(Me.Group2Casos)
		Me.TbCasos.Controls.Add(Me.Group1Casos)
		Me.TbCasos.Name = "TbCasos"
		Me.TbCasos.PageVisible = False
		Me.TbCasos.Size = New System.Drawing.Size(1128, 136)
		Me.TbCasos.Tag = "1"
		Me.TbCasos.Text = "Casos"
		'
		'LblNumCaso
		'
		Me.LblNumCaso.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblNumCaso.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblNumCaso.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblNumCaso.Appearance.Options.UseBackColor = True
		Me.LblNumCaso.Appearance.Options.UseFont = True
		Me.LblNumCaso.Appearance.Options.UseForeColor = True
		Me.LblNumCaso.Appearance.Options.UseTextOptions = True
		Me.LblNumCaso.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.LblNumCaso.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.LblNumCaso.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
		Me.LblNumCaso.Location = New System.Drawing.Point(155, -7)
		Me.LblNumCaso.Margin = New System.Windows.Forms.Padding(0)
		Me.LblNumCaso.MaximumSize = New System.Drawing.Size(0, 80)
		Me.LblNumCaso.MinimumSize = New System.Drawing.Size(0, 38)
		Me.LblNumCaso.Name = "LblNumCaso"
		Me.LblNumCaso.P_Defecto = CType(0, Byte)
		Me.LblNumCaso.P_Edicion = 1
		Me.LblNumCaso.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
		Me.LblNumCaso.Size = New System.Drawing.Size(129, 38)
		Me.LblNumCaso.TabIndex = 201
		Me.LblNumCaso.Text = "Caso Número: "
		Me.LblNumCaso.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblNumCaso.Visible = False
		'
		'Group2Casos
		'
		Me.Group2Casos.Controls.Add(Me.TblEnviar)
		Me.Group2Casos.Controls.Add(Me.Detalle)
		Me.Group2Casos.Controls.Add(Me.HgiLabel3)
		Me.Group2Casos.Controls.Add(Me.TblActividad)
		Me.Group2Casos.Controls.Add(Me.CmdActualizar)
		Me.Group2Casos.Controls.Add(Me.CmdNuevo)
		Me.Group2Casos.Enabled = False
		Me.Group2Casos.Location = New System.Drawing.Point(323, 22)
		Me.Group2Casos.Name = "Group2Casos"
		Me.Group2Casos.Size = New System.Drawing.Size(332, 112)
		Me.Group2Casos.TabIndex = 14
		Me.Group2Casos.TabStop = False
		Me.Group2Casos.Text = "Actividades"
		'
		'TblEnviar
		'
		Me.TblEnviar._EsConsulta = False
		Me.TblEnviar._EsGrid = False
		Me.TblEnviar._EsPersonaliza = False
		Me.TblEnviar._EsTactil = False
		Me.TblEnviar.BackColor = System.Drawing.Color.Transparent
		Me.TblEnviar.CampoClave1 = Nothing
		Me.TblEnviar.CampoDes = Nothing
		Me.TblEnviar.Location = New System.Drawing.Point(9, 87)
		Me.TblEnviar.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblEnviar.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblEnviar.Name = "TblEnviar"
		Me.TblEnviar.P_Edicion = 1
		Me.TblEnviar.P_STT = Nothing
		Me.TblEnviar.P_Tooltip = Nothing
		Me.TblEnviar.PReadOnly = False
		Me.TblEnviar.Size = New System.Drawing.Size(261, 20)
		Me.TblEnviar.TabIndex = 25
		Me.TblEnviar.Tabla = "TblUsuarios"
		Me.TblEnviar.titulo = "Enviar/Mail"
		'
		'Detalle
		'
		Me.Detalle.Location = New System.Drawing.Point(81, 39)
		Me.Detalle.Name = "Detalle"
		Me.Detalle.P_Defecto = CType(0, Byte)
		Me.Detalle.P_HgiNavegar = Nothing
		Me.Detalle.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Detalle.Properties.LinesCount = 6
		Me.Detalle.Size = New System.Drawing.Size(189, 46)
		Me.Detalle.TabIndex = 9
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Location = New System.Drawing.Point(9, 37)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0, Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(33, 20)
		Me.HgiLabel3.TabIndex = 6
		Me.HgiLabel3.Text = "Detalle"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TblActividad
		'
		Me.TblActividad._EsConsulta = False
		Me.TblActividad._EsGrid = False
		Me.TblActividad._EsPersonaliza = False
		Me.TblActividad._EsTactil = False
		Me.TblActividad.BackColor = System.Drawing.Color.Transparent
		Me.TblActividad.CampoClave1 = Nothing
		Me.TblActividad.CampoDes = Nothing
		Me.TblActividad.Location = New System.Drawing.Point(9, 15)
		Me.TblActividad.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblActividad.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblActividad.Name = "TblActividad"
		Me.TblActividad.P_Edicion = 1
		Me.TblActividad.P_STT = Nothing
		Me.TblActividad.P_Tooltip = Nothing
		Me.TblActividad.PReadOnly = False
		Me.TblActividad.Size = New System.Drawing.Size(261, 20)
		Me.TblActividad.TabIndex = 8
		Me.TblActividad.Tabla = "TblActividadesCaso"
		Me.TblActividad.titulo = "Actividad"
		'
		'CmdActualizar
		'
		Me.CmdActualizar.Location = New System.Drawing.Point(274, 86)
		Me.CmdActualizar.Name = "CmdActualizar"
		Me.CmdActualizar.Size = New System.Drawing.Size(52, 24)
		Me.CmdActualizar.TabIndex = 10
		Me.CmdActualizar.Text = "Finalizar"
		'
		'CmdNuevo
		'
		Me.CmdNuevo.Location = New System.Drawing.Point(9, 62)
		Me.CmdNuevo.Name = "CmdNuevo"
		Me.CmdNuevo.Size = New System.Drawing.Size(47, 24)
		Me.CmdNuevo.TabIndex = 7
		Me.CmdNuevo.Tag = ""
		Me.CmdNuevo.Text = "Iniciar"
		'
		'Group1Casos
		'
		Me.Group1Casos.Controls.Add(Me.HgiLabel5)
		Me.Group1Casos.Controls.Add(Me.CboEnvio)
		Me.Group1Casos.Controls.Add(Me.CmdActualizaCaso)
		Me.Group1Casos.Controls.Add(Me.TblTipoC)
		Me.Group1Casos.Controls.Add(Me.TblNivelC)
		Me.Group1Casos.Controls.Add(Me.TblEstadoC)
		Me.Group1Casos.Enabled = False
		Me.Group1Casos.Location = New System.Drawing.Point(6, 30)
		Me.Group1Casos.Name = "Group1Casos"
		Me.Group1Casos.Size = New System.Drawing.Size(311, 100)
		Me.Group1Casos.TabIndex = 0
		Me.Group1Casos.TabStop = False
		Me.Group1Casos.Text = "Caso"
		'
		'HgiLabel5
		'
		Me.HgiLabel5.Location = New System.Drawing.Point(7, 78)
		Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel5.Name = "HgiLabel5"
		Me.HgiLabel5.P_Defecto = CType(0, Byte)
		Me.HgiLabel5.P_Edicion = 1
		Me.HgiLabel5.Size = New System.Drawing.Size(53, 20)
		Me.HgiLabel5.TabIndex = 15
		Me.HgiLabel5.Text = "Envió Email"
		Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CboEnvio
		'
		Me.CboEnvio.EnterMoveNextControl = True
		Me.CboEnvio.Location = New System.Drawing.Point(79, 76)
		Me.CboEnvio.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboEnvio.Name = "CboEnvio"
		Me.CboEnvio.P_Defecto = CType(0, Byte)
		Me.CboEnvio.P_Edicion = 1
		Me.CboEnvio.P_HgiNavegar = Nothing
		Me.CboEnvio.P_OcultarColumna0 = False
		Me.CboEnvio.P_OcultarColumna2 = True
		Me.CboEnvio.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboEnvio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboEnvio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboEnvio.Properties.Appearance.Options.UseBackColor = True
		Me.CboEnvio.Properties.Appearance.Options.UseFont = True
		Me.CboEnvio.Properties.Appearance.Options.UseForeColor = True
		Me.CboEnvio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboEnvio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboEnvio.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboEnvio.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CboEnvio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboEnvio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboEnvio.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboEnvio.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CboEnvio.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.CboEnvio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboEnvio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboEnvio.Properties.DropDownRows = 3
		Me.CboEnvio.Size = New System.Drawing.Size(137, 20)
		Me.CboEnvio.TabIndex = 3
		Me.CboEnvio.TabStop = False
		'
		'CmdActualizaCaso
		'
		Me.CmdActualizaCaso.Location = New System.Drawing.Point(232, 70)
		Me.CmdActualizaCaso.Name = "CmdActualizaCaso"
		Me.CmdActualizaCaso.Size = New System.Drawing.Size(58, 24)
		Me.CmdActualizaCaso.TabIndex = 4
		Me.CmdActualizaCaso.Text = "Actualizar"
		Me.CmdActualizaCaso.Visible = False
		'
		'TblTipoC
		'
		Me.TblTipoC._EsConsulta = False
		Me.TblTipoC._EsGrid = False
		Me.TblTipoC._EsPersonaliza = False
		Me.TblTipoC._EsTactil = False
		Me.TblTipoC.BackColor = System.Drawing.Color.Transparent
		Me.TblTipoC.CampoClave1 = Nothing
		Me.TblTipoC.CampoDes = Nothing
		Me.TblTipoC.Location = New System.Drawing.Point(7, 12)
		Me.TblTipoC.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblTipoC.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblTipoC.Name = "TblTipoC"
		Me.TblTipoC.P_Edicion = 1
		Me.TblTipoC.P_STT = Nothing
		Me.TblTipoC.P_Tooltip = Nothing
		Me.TblTipoC.PReadOnly = False
		Me.TblTipoC.Size = New System.Drawing.Size(298, 20)
		Me.TblTipoC.TabIndex = 0
		Me.TblTipoC.Tabla = "TblTiposEvento"
		Me.TblTipoC.titulo = "Tipo"
		'
		'TblNivelC
		'
		Me.TblNivelC._EsConsulta = False
		Me.TblNivelC._EsGrid = False
		Me.TblNivelC._EsPersonaliza = False
		Me.TblNivelC._EsTactil = False
		Me.TblNivelC.BackColor = System.Drawing.Color.Transparent
		Me.TblNivelC.CampoClave1 = Nothing
		Me.TblNivelC.CampoDes = Nothing
		Me.TblNivelC.Location = New System.Drawing.Point(7, 33)
		Me.TblNivelC.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblNivelC.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblNivelC.Name = "TblNivelC"
		Me.TblNivelC.P_Edicion = 1
		Me.TblNivelC.P_STT = Nothing
		Me.TblNivelC.P_Tooltip = Nothing
		Me.TblNivelC.PReadOnly = False
		Me.TblNivelC.Size = New System.Drawing.Size(298, 20)
		Me.TblNivelC.TabIndex = 1
		Me.TblNivelC.Tabla = "TblNivelEvento"
		Me.TblNivelC.titulo = "Nivel"
		'
		'TblEstadoC
		'
		Me.TblEstadoC._EsConsulta = False
		Me.TblEstadoC._EsGrid = False
		Me.TblEstadoC._EsPersonaliza = False
		Me.TblEstadoC._EsTactil = False
		Me.TblEstadoC.BackColor = System.Drawing.Color.Transparent
		Me.TblEstadoC.CampoClave1 = Nothing
		Me.TblEstadoC.CampoDes = Nothing
		Me.TblEstadoC.Location = New System.Drawing.Point(7, 54)
		Me.TblEstadoC.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblEstadoC.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblEstadoC.Name = "TblEstadoC"
		Me.TblEstadoC.P_Edicion = 1
		Me.TblEstadoC.P_STT = Nothing
		Me.TblEstadoC.P_Tooltip = Nothing
		Me.TblEstadoC.PReadOnly = False
		Me.TblEstadoC.Size = New System.Drawing.Size(298, 20)
		Me.TblEstadoC.TabIndex = 2
		Me.TblEstadoC.Tabla = "TblEstado"
		Me.TblEstadoC.titulo = "Estado"
		'
		'TbPagos
		'
		Me.TbPagos.Controls.Add(Me.DgrPagos)
		Me.TbPagos.Name = "TbPagos"
		Me.TbPagos.PageVisible = False
		Me.TbPagos.Size = New System.Drawing.Size(1128, 136)
		Me.TbPagos.Tag = "1"
		Me.TbPagos.Text = "Pagos"
		'
		'DgrPagos
		'
		Me.DgrPagos.Adicionar = True
		Me.DgrPagos.AutoGuardar = False
		Me.DgrPagos.CamposAnt = True
		Me.DgrPagos.Defecto = True
		Me.DgrPagos.DesactivarEvento = True
		Me.DgrPagos.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrPagos.Location = New System.Drawing.Point(11, 3)
		Me.DgrPagos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrPagos.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrPagos.MuestraGrupo = False
		Me.DgrPagos.MuestraTitulo = False
		Me.DgrPagos.Name = "DgrPagos"
		Me.DgrPagos.P_Edicion = 1
		Me.DgrPagos.Size = New System.Drawing.Size(135, 59)
		Me.DgrPagos.SoloLectura = True
		Me.DgrPagos.SoloLecturaW = True
		Me.DgrPagos.TabIndex = 2
		Me.DgrPagos.TeclaMaestro = True
		Me.DgrPagos.Titulo = Nothing
		Me.DgrPagos.ValidaCeros = True
		'
		'TbAnexos
		'
		Me.TbAnexos.Controls.Add(Me.DgrAnexos)
		Me.TbAnexos.Name = "TbAnexos"
		Me.TbAnexos.PageVisible = False
		Me.TbAnexos.Size = New System.Drawing.Size(1128, 136)
		Me.TbAnexos.Tag = "1"
		Me.TbAnexos.Text = "Anexos"
		'
		'DgrAnexos
		'
		Me.DgrAnexos.Adicionar = True
		Me.DgrAnexos.AutoGuardar = True
		Me.DgrAnexos.CamposAnt = True
		Me.DgrAnexos.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrAnexos.Defecto = True
		Me.DgrAnexos.DesactivarEvento = False
		Me.DgrAnexos.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrAnexos.Location = New System.Drawing.Point(2, 3)
		Me.DgrAnexos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrAnexos.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrAnexos.MuestraGrupo = False
		Me.DgrAnexos.MuestraTitulo = False
		Me.DgrAnexos.Name = "DgrAnexos"
		Me.DgrAnexos.P_Edicion = 1
		Me.DgrAnexos.Size = New System.Drawing.Size(448, 127)
		Me.DgrAnexos.SoloLectura = False
		Me.DgrAnexos.SoloLecturaW = False
		Me.DgrAnexos.TabIndex = 6
		Me.DgrAnexos.TeclaMaestro = False
		Me.DgrAnexos.Titulo = Nothing
		Me.DgrAnexos.ValidaCeros = True
		'
		'TbExtenciones
		'
		Me.TbExtenciones.Controls.Add(Me.BtnImportarExtenciones)
		Me.TbExtenciones.Controls.Add(Me.DgrExtensiones)
		Me.TbExtenciones.Name = "TbExtenciones"
		Me.TbExtenciones.PageEnabled = False
		Me.TbExtenciones.PageVisible = False
		Me.TbExtenciones.Size = New System.Drawing.Size(1128, 136)
		Me.TbExtenciones.Tag = "3"
		Me.TbExtenciones.Text = "Extension"
		'
		'BtnImportarExtenciones
		'
		Me.BtnImportarExtenciones.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.BtnImportarExtenciones.Appearance.Options.UseFont = True
		Me.BtnImportarExtenciones.DeshabilitaM = True
		Me.BtnImportarExtenciones.Enabled = False
		Me.BtnImportarExtenciones.ImageOptions.Image = Global.HGInetFormularios.My.Resources.Resources.importmap_32x32
		Me.BtnImportarExtenciones.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnImportarExtenciones.Location = New System.Drawing.Point(1064, 3)
		Me.BtnImportarExtenciones.Name = "BtnImportarExtenciones"
		Me.BtnImportarExtenciones.Oculta = False
		Me.BtnImportarExtenciones.P_Edicion = 2
		Me.BtnImportarExtenciones.Size = New System.Drawing.Size(48, 48)
		Me.BtnImportarExtenciones.TabIndex = 182
		Me.BtnImportarExtenciones.Text = "I&mportar"
		'
		'DgrExtensiones
		'
		Me.DgrExtensiones.Adicionar = True
		Me.DgrExtensiones.AutoGuardar = True
		Me.DgrExtensiones.CamposAnt = True
		Me.DgrExtensiones.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrExtensiones.Defecto = True
		Me.DgrExtensiones.DesactivarEvento = False
		Me.DgrExtensiones.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrExtensiones.Location = New System.Drawing.Point(3, 0)
		Me.DgrExtensiones.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrExtensiones.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrExtensiones.MuestraGrupo = False
		Me.DgrExtensiones.MuestraTitulo = False
		Me.DgrExtensiones.Name = "DgrExtensiones"
		Me.DgrExtensiones.P_Edicion = 1
		Me.DgrExtensiones.Size = New System.Drawing.Size(1047, 127)
		Me.DgrExtensiones.SoloLectura = False
		Me.DgrExtensiones.SoloLecturaW = False
		Me.DgrExtensiones.TabIndex = 7
		Me.DgrExtensiones.TeclaMaestro = False
		Me.DgrExtensiones.Titulo = Nothing
		Me.DgrExtensiones.ValidaCeros = True
		'
		'DgrDetCasos
		'
		Me.DgrDetCasos.Adicionar = True
		Me.DgrDetCasos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.DgrDetCasos.AutoGuardar = False
		Me.DgrDetCasos.CamposAnt = True
		Me.DgrDetCasos.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrDetCasos.Defecto = True
		Me.DgrDetCasos.DesactivarEvento = True
		Me.DgrDetCasos.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrDetCasos.Location = New System.Drawing.Point(0, 0)
		Me.DgrDetCasos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrDetCasos.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrDetCasos.MuestraGrupo = False
		Me.DgrDetCasos.MuestraTitulo = False
		Me.DgrDetCasos.Name = "DgrDetCasos"
		Me.DgrDetCasos.P_Edicion = 1
		Me.DgrDetCasos.Size = New System.Drawing.Size(1213, 334)
		Me.DgrDetCasos.SoloLectura = True
		Me.DgrDetCasos.SoloLecturaW = False
		Me.DgrDetCasos.TabIndex = 12
		Me.DgrDetCasos.TeclaMaestro = False
		Me.DgrDetCasos.Titulo = Nothing
		Me.DgrDetCasos.ValidaCeros = True
		Me.DgrDetCasos.Visible = False
		'
		'ChkInteres
		'
		Me.ChkInteres.DeshabilitaM = True
		Me.ChkInteres.Location = New System.Drawing.Point(676, 160)
		Me.ChkInteres.Name = "ChkInteres"
		Me.ChkInteres.P_Edicion = 1
		Me.ChkInteres.Properties.AutoHeight = False
		Me.ChkInteres.Properties.AutoWidth = True
		Me.ChkInteres.Properties.Caption = "Intereses"
		Me.ChkInteres.Size = New System.Drawing.Size(68, 19)
		Me.ChkInteres.TabIndex = 37
		Me.ChkInteres.Visible = False
		'
		'TxtDocumento
		'
		Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
		Me.TxtDocumento.Dock = System.Windows.Forms.DockStyle.Right
		Me.TxtDocumento.EnterMoveNextControl = True
		Me.TxtDocumento.Location = New System.Drawing.Point(1011, 0)
		Me.TxtDocumento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDocumento.Name = "TxtDocumento"
		Me.TxtDocumento.P_Defecto = CType(0, Byte)
		Me.TxtDocumento.P_Edicion = -1
		Me.TxtDocumento.P_HgiNavegar = Nothing
		Me.TxtDocumento.P_Muestra = False
		Me.TxtDocumento.P_Tabla = Nothing
		Me.TxtDocumento.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDocumento.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtDocumento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtDocumento.Properties.Appearance.Options.UseBackColor = True
		Me.TxtDocumento.Properties.Appearance.Options.UseFont = True
		Me.TxtDocumento.Properties.Appearance.Options.UseForeColor = True
		Me.TxtDocumento.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtDocumento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDocumento.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtDocumento.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtDocumento.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtDocumento.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtDocumento.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtDocumento.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDocumento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtDocumento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtDocumento.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtDocumento.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtDocumento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtDocumento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtDocumento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDocumento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDocumento.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtDocumento.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtDocumento.Size = New System.Drawing.Size(170, 40)
		Me.TxtDocumento.TabIndex = 2
		Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'PanelTitulo
		'
		Me.PanelTitulo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelTitulo.Controls.Add(Me.LbLTituloTransaccion)
		Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Size = New System.Drawing.Size(1181, 38)
		Me.PanelTitulo.TabIndex = 26
		Me.PanelTitulo.Visible = False
		'
		'LbLTituloTransaccion
		'
		Me.LbLTituloTransaccion.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LbLTituloTransaccion.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LbLTituloTransaccion.Appearance.Options.UseBackColor = True
		Me.LbLTituloTransaccion.Appearance.Options.UseFont = True
		Me.LbLTituloTransaccion.Dock = System.Windows.Forms.DockStyle.Fill
		Me.LbLTituloTransaccion.Location = New System.Drawing.Point(0, 0)
		Me.LbLTituloTransaccion.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LbLTituloTransaccion.Name = "LbLTituloTransaccion"
		Me.LbLTituloTransaccion.P_Defecto = CType(0, Byte)
		Me.LbLTituloTransaccion.P_Edicion = 1
		Me.LbLTituloTransaccion.Size = New System.Drawing.Size(59, 20)
		Me.LbLTituloTransaccion.TabIndex = 0
		Me.LbLTituloTransaccion.Text = "Documentos"
		Me.LbLTituloTransaccion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'PanelDocumento
		'
		Me.PanelDocumento.Appearance.BackColor = System.Drawing.Color.SlateGray
		Me.PanelDocumento.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.PanelDocumento.Appearance.BorderColor = System.Drawing.Color.Transparent
		Me.PanelDocumento.Appearance.ForeColor = System.Drawing.Color.Black
		Me.PanelDocumento.Appearance.Options.UseBackColor = True
		Me.PanelDocumento.Appearance.Options.UseBorderColor = True
		Me.PanelDocumento.Appearance.Options.UseForeColor = True
		Me.PanelDocumento.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelDocumento.Controls.Add(Me.ChkExcentoIVa)
		Me.PanelDocumento.Controls.Add(Me.LblAnulado)
		Me.PanelDocumento.Controls.Add(Me.LblNumDoc)
		Me.PanelDocumento.Controls.Add(Me.HgiLabel12)
		Me.PanelDocumento.Controls.Add(Me.TxtDocumento)
		Me.PanelDocumento.Controls.Add(Me.TblTransaccion)
		Me.PanelDocumento.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelDocumento.Location = New System.Drawing.Point(0, 38)
		Me.PanelDocumento.Name = "PanelDocumento"
		Me.PanelDocumento.Size = New System.Drawing.Size(1181, 57)
		Me.PanelDocumento.TabIndex = 0
		'
		'ChkExcentoIVa
		'
		Me.ChkExcentoIVa.DeshabilitaM = True
		Me.ChkExcentoIVa.Location = New System.Drawing.Point(3, 35)
		Me.ChkExcentoIVa.Name = "ChkExcentoIVa"
		Me.ChkExcentoIVa.P_Edicion = 1
		Me.ChkExcentoIVa.Properties.AutoHeight = False
		Me.ChkExcentoIVa.Properties.AutoWidth = True
		Me.ChkExcentoIVa.Properties.Caption = "Exento  De IVA"
		Me.ChkExcentoIVa.Size = New System.Drawing.Size(95, 19)
		Me.ChkExcentoIVa.TabIndex = 14
		Me.ChkExcentoIVa.TabStop = False
		'
		'LblAnulado
		'
		Me.LblAnulado.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblAnulado.Appearance.Font = New System.Drawing.Font("Tahoma", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblAnulado.Appearance.ForeColor = System.Drawing.Color.Red
		Me.LblAnulado.Appearance.Options.UseBackColor = True
		Me.LblAnulado.Appearance.Options.UseFont = True
		Me.LblAnulado.Appearance.Options.UseForeColor = True
		Me.LblAnulado.Appearance.Options.UseTextOptions = True
		Me.LblAnulado.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.LblAnulado.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.LblAnulado.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
		Me.LblAnulado.Dock = System.Windows.Forms.DockStyle.Right
		Me.LblAnulado.Location = New System.Drawing.Point(344, 0)
		Me.LblAnulado.Margin = New System.Windows.Forms.Padding(0)
		Me.LblAnulado.MaximumSize = New System.Drawing.Size(0, 80)
		Me.LblAnulado.MinimumSize = New System.Drawing.Size(0, 38)
		Me.LblAnulado.Name = "LblAnulado"
		Me.LblAnulado.P_Defecto = CType(0, Byte)
		Me.LblAnulado.P_Edicion = 1
		Me.LblAnulado.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
		Me.LblAnulado.Size = New System.Drawing.Size(439, 58)
		Me.LblAnulado.TabIndex = 5
		Me.LblAnulado.Text = "Documento Anulado"
		Me.LblAnulado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.LblAnulado.Visible = False
		'
		'LblNumDoc
		'
		Me.LblNumDoc.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblNumDoc.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblNumDoc.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblNumDoc.Appearance.Options.UseBackColor = True
		Me.LblNumDoc.Appearance.Options.UseFont = True
		Me.LblNumDoc.Appearance.Options.UseForeColor = True
		Me.LblNumDoc.Appearance.Options.UseTextOptions = True
		Me.LblNumDoc.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.LblNumDoc.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.LblNumDoc.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
		Me.LblNumDoc.Dock = System.Windows.Forms.DockStyle.Right
		Me.LblNumDoc.Location = New System.Drawing.Point(783, 0)
		Me.LblNumDoc.Margin = New System.Windows.Forms.Padding(0)
		Me.LblNumDoc.MaximumSize = New System.Drawing.Size(0, 38)
		Me.LblNumDoc.MinimumSize = New System.Drawing.Size(0, 38)
		Me.LblNumDoc.Name = "LblNumDoc"
		Me.LblNumDoc.P_Defecto = CType(0, Byte)
		Me.LblNumDoc.P_Edicion = 1
		Me.LblNumDoc.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
		Me.LblNumDoc.Size = New System.Drawing.Size(98, 38)
		Me.LblNumDoc.TabIndex = 3
		Me.LblNumDoc.Text = "00000000"
		Me.LblNumDoc.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblNumDoc.Visible = False
		'
		'HgiLabel12
		'
		Me.HgiLabel12.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel12.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel12.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel12.Appearance.Options.UseBackColor = True
		Me.HgiLabel12.Appearance.Options.UseFont = True
		Me.HgiLabel12.Appearance.Options.UseForeColor = True
		Me.HgiLabel12.Appearance.Options.UseTextOptions = True
		Me.HgiLabel12.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiLabel12.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.HgiLabel12.Dock = System.Windows.Forms.DockStyle.Right
		Me.HgiLabel12.Location = New System.Drawing.Point(881, 0)
		Me.HgiLabel12.Margin = New System.Windows.Forms.Padding(0)
		Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 38)
		Me.HgiLabel12.Name = "HgiLabel12"
		Me.HgiLabel12.P_Defecto = CType(0, Byte)
		Me.HgiLabel12.P_Edicion = 1
		Me.HgiLabel12.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
		Me.HgiLabel12.Size = New System.Drawing.Size(130, 38)
		Me.HgiLabel12.TabIndex = 1
		Me.HgiLabel12.Text = "Documento"
		Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'PanelTotal
		'
		Me.PanelTotal.Appearance.BackColor = System.Drawing.Color.SlateGray
		Me.PanelTotal.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.PanelTotal.Appearance.Options.UseBackColor = True
		Me.PanelTotal.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelTotal.ContentImageAlignment = System.Drawing.ContentAlignment.BottomCenter
		Me.PanelTotal.Controls.Add(Me.TxtTasa)
		Me.PanelTotal.Controls.Add(Me.lblTasa)
		Me.PanelTotal.Controls.Add(Me.LblDato4a)
		Me.PanelTotal.Controls.Add(Me.LblDato2A)
		Me.PanelTotal.Controls.Add(Me.LblDato3a)
		Me.PanelTotal.Controls.Add(Me.LblDato1A)
		Me.PanelTotal.Controls.Add(Me.TxtIntereses)
		Me.PanelTotal.Controls.Add(Me.LblIntereses)
		Me.PanelTotal.Controls.Add(Me.TxtCostoAgregado)
		Me.PanelTotal.Controls.Add(Me.TxtValorPar4)
		Me.PanelTotal.Controls.Add(Me.LblValorPar4)
		Me.PanelTotal.Controls.Add(Me.TxtValorPar3)
		Me.PanelTotal.Controls.Add(Me.LblValorPar3)
		Me.PanelTotal.Controls.Add(Me.TxtValorPar2)
		Me.PanelTotal.Controls.Add(Me.LblValorPar2)
		Me.PanelTotal.Controls.Add(Me.LblCostoAgregado)
		Me.PanelTotal.Controls.Add(Me.LblExistencia)
		Me.PanelTotal.Controls.Add(Me.PanelTotales1)
		Me.PanelTotal.Controls.Add(Me.Observaciones)
		Me.PanelTotal.Controls.Add(Me.TxtValorPar1)
		Me.PanelTotal.Controls.Add(Me.LblValorPar1)
		Me.PanelTotal.Controls.Add(Me.GroupCasos)
		Me.PanelTotal.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.PanelTotal.Location = New System.Drawing.Point(0, 590)
		Me.PanelTotal.Name = "PanelTotal"
		Me.PanelTotal.Size = New System.Drawing.Size(1133, 125)
		Me.PanelTotal.TabIndex = 28
		'
		'TxtTasa
		'
		Me.TxtTasa.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTasa.EnterMoveNextControl = True
		Me.TxtTasa.Location = New System.Drawing.Point(323, 34)
		Me.TxtTasa.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtTasa.Name = "TxtTasa"
		Me.TxtTasa.P_Defecto = CType(0, Byte)
		Me.TxtTasa.P_Edicion = 3
		Me.TxtTasa.P_HgiNavegar = Nothing
		Me.TxtTasa.P_Muestra = False
		Me.TxtTasa.P_Tabla = Nothing
		Me.TxtTasa.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtTasa.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtTasa.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtTasa.Properties.Appearance.Options.UseBackColor = True
		Me.TxtTasa.Properties.Appearance.Options.UseFont = True
		Me.TxtTasa.Properties.Appearance.Options.UseForeColor = True
		Me.TxtTasa.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTasa.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtTasa.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtTasa.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtTasa.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtTasa.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtTasa.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtTasa.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTasa.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtTasa.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtTasa.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtTasa.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtTasa.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtTasa.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtTasa.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtTasa.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtTasa.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtTasa.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtTasa.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTasa.Properties.Mask.EditMask = "p2"
		Me.TxtTasa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtTasa.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtTasa.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtTasa.Size = New System.Drawing.Size(42, 20)
		Me.TxtTasa.TabIndex = 217
		Me.TxtTasa.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
		'
		'lblTasa
		'
		Me.lblTasa.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.lblTasa.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lblTasa.Appearance.ForeColor = System.Drawing.Color.Black
		Me.lblTasa.Appearance.Options.UseBackColor = True
		Me.lblTasa.Appearance.Options.UseFont = True
		Me.lblTasa.Appearance.Options.UseForeColor = True
		Me.lblTasa.Location = New System.Drawing.Point(258, 34)
		Me.lblTasa.MinimumSize = New System.Drawing.Size(0, 20)
		Me.lblTasa.Name = "lblTasa"
		Me.lblTasa.P_Defecto = CType(0, Byte)
		Me.lblTasa.P_Edicion = 3
		Me.lblTasa.Size = New System.Drawing.Size(61, 20)
		Me.lblTasa.TabIndex = 218
		Me.lblTasa.Text = "Tasa Interes"
		Me.lblTasa.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblDato4a
		'
		Me.LblDato4a.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblDato4a.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblDato4a.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblDato4a.Appearance.Options.UseBackColor = True
		Me.LblDato4a.Appearance.Options.UseFont = True
		Me.LblDato4a.Appearance.Options.UseForeColor = True
		Me.LblDato4a.Location = New System.Drawing.Point(189, 37)
		Me.LblDato4a.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblDato4a.Name = "LblDato4a"
		Me.LblDato4a.P_Defecto = CType(0, Byte)
		Me.LblDato4a.P_Edicion = 1
		Me.LblDato4a.Size = New System.Drawing.Size(32, 20)
		Me.LblDato4a.TabIndex = 216
		Me.LblDato4a.Text = "Dato 4"
		Me.LblDato4a.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblDato2A
		'
		Me.LblDato2A.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblDato2A.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblDato2A.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblDato2A.Appearance.Options.UseBackColor = True
		Me.LblDato2A.Appearance.Options.UseFont = True
		Me.LblDato2A.Appearance.Options.UseForeColor = True
		Me.LblDato2A.Location = New System.Drawing.Point(189, 22)
		Me.LblDato2A.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblDato2A.Name = "LblDato2A"
		Me.LblDato2A.P_Defecto = CType(0, Byte)
		Me.LblDato2A.P_Edicion = 1
		Me.LblDato2A.Size = New System.Drawing.Size(32, 20)
		Me.LblDato2A.TabIndex = 215
		Me.LblDato2A.Text = "Dato 2"
		Me.LblDato2A.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblDato3a
		'
		Me.LblDato3a.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblDato3a.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblDato3a.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblDato3a.Appearance.Options.UseBackColor = True
		Me.LblDato3a.Appearance.Options.UseFont = True
		Me.LblDato3a.Appearance.Options.UseForeColor = True
		Me.LblDato3a.Location = New System.Drawing.Point(6, 37)
		Me.LblDato3a.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblDato3a.Name = "LblDato3a"
		Me.LblDato3a.P_Defecto = CType(0, Byte)
		Me.LblDato3a.P_Edicion = 1
		Me.LblDato3a.Size = New System.Drawing.Size(32, 20)
		Me.LblDato3a.TabIndex = 214
		Me.LblDato3a.Text = "Dato 3"
		Me.LblDato3a.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblDato1A
		'
		Me.LblDato1A.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblDato1A.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblDato1A.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblDato1A.Appearance.Options.UseBackColor = True
		Me.LblDato1A.Appearance.Options.UseFont = True
		Me.LblDato1A.Appearance.Options.UseForeColor = True
		Me.LblDato1A.Location = New System.Drawing.Point(6, 22)
		Me.LblDato1A.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblDato1A.Name = "LblDato1A"
		Me.LblDato1A.P_Defecto = CType(0, Byte)
		Me.LblDato1A.P_Edicion = 1
		Me.LblDato1A.Size = New System.Drawing.Size(32, 20)
		Me.LblDato1A.TabIndex = 213
		Me.LblDato1A.Text = "Dato 1"
		Me.LblDato1A.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtIntereses
		'
		Me.TxtIntereses.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtIntereses.EnterMoveNextControl = True
		Me.TxtIntereses.Location = New System.Drawing.Point(448, 107)
		Me.TxtIntereses.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtIntereses.Name = "TxtIntereses"
		Me.TxtIntereses.P_Defecto = CType(0, Byte)
		Me.TxtIntereses.P_Edicion = 1
		Me.TxtIntereses.P_HgiNavegar = Nothing
		Me.TxtIntereses.P_Muestra = False
		Me.TxtIntereses.P_Tabla = Nothing
		Me.TxtIntereses.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtIntereses.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtIntereses.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtIntereses.Properties.Appearance.Options.UseBackColor = True
		Me.TxtIntereses.Properties.Appearance.Options.UseFont = True
		Me.TxtIntereses.Properties.Appearance.Options.UseForeColor = True
		Me.TxtIntereses.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtIntereses.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtIntereses.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtIntereses.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtIntereses.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtIntereses.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtIntereses.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtIntereses.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtIntereses.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtIntereses.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtIntereses.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtIntereses.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtIntereses.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtIntereses.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtIntereses.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtIntereses.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtIntereses.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtIntereses.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtIntereses.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtIntereses.Properties.Mask.EditMask = "n"
		Me.TxtIntereses.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtIntereses.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtIntereses.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtIntereses.Size = New System.Drawing.Size(85, 20)
		Me.TxtIntereses.TabIndex = 211
		Me.TxtIntereses.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblIntereses
		'
		Me.LblIntereses.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblIntereses.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblIntereses.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblIntereses.Appearance.Options.UseBackColor = True
		Me.LblIntereses.Appearance.Options.UseFont = True
		Me.LblIntereses.Appearance.Options.UseForeColor = True
		Me.LblIntereses.Location = New System.Drawing.Point(383, 107)
		Me.LblIntereses.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblIntereses.Name = "LblIntereses"
		Me.LblIntereses.P_Defecto = CType(0, Byte)
		Me.LblIntereses.P_Edicion = 1
		Me.LblIntereses.Size = New System.Drawing.Size(46, 20)
		Me.LblIntereses.TabIndex = 212
		Me.LblIntereses.Text = "Intereses"
		Me.LblIntereses.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtCostoAgregado
		'
		Me.TxtCostoAgregado.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCostoAgregado.EnterMoveNextControl = True
		Me.TxtCostoAgregado.Location = New System.Drawing.Point(448, 2)
		Me.TxtCostoAgregado.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtCostoAgregado.Name = "TxtCostoAgregado"
		Me.TxtCostoAgregado.P_Defecto = CType(1, Byte)
		Me.TxtCostoAgregado.P_Edicion = 1
		Me.TxtCostoAgregado.P_HgiNavegar = Nothing
		Me.TxtCostoAgregado.P_Muestra = False
		Me.TxtCostoAgregado.P_Tabla = Nothing
		Me.TxtCostoAgregado.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtCostoAgregado.Properties.Appearance.Options.UseFont = True
		Me.TxtCostoAgregado.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCostoAgregado.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCostoAgregado.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtCostoAgregado.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCostoAgregado.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCostoAgregado.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCostoAgregado.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCostoAgregado.Properties.Mask.EditMask = "n"
		Me.TxtCostoAgregado.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtCostoAgregado.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtCostoAgregado.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtCostoAgregado.Size = New System.Drawing.Size(85, 20)
		Me.TxtCostoAgregado.TabIndex = 210
		Me.TxtCostoAgregado.TabStop = False
		Me.TxtCostoAgregado.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtValorPar4
		'
		Me.TxtValorPar4.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValorPar4.EnterMoveNextControl = True
		Me.TxtValorPar4.Location = New System.Drawing.Point(448, 86)
		Me.TxtValorPar4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValorPar4.Name = "TxtValorPar4"
		Me.TxtValorPar4.P_Defecto = CType(0, Byte)
		Me.TxtValorPar4.P_Edicion = 3
		Me.TxtValorPar4.P_HgiNavegar = Nothing
		Me.TxtValorPar4.P_Muestra = False
		Me.TxtValorPar4.P_Tabla = ""
		Me.TxtValorPar4.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValorPar4.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValorPar4.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar4.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValorPar4.Properties.Appearance.Options.UseFont = True
		Me.TxtValorPar4.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValorPar4.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValorPar4.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar4.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValorPar4.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar4.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValorPar4.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValorPar4.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtValorPar4.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtValorPar4.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValorPar4.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar4.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValorPar4.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValorPar4.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtValorPar4.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar4.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValorPar4.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValorPar4.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValorPar4.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValorPar4.Properties.Mask.EditMask = "n"
		Me.TxtValorPar4.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValorPar4.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValorPar4.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValorPar4.Size = New System.Drawing.Size(85, 20)
		Me.TxtValorPar4.TabIndex = 208
		Me.TxtValorPar4.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblValorPar4
		'
		Me.LblValorPar4.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblValorPar4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblValorPar4.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblValorPar4.Appearance.Options.UseBackColor = True
		Me.LblValorPar4.Appearance.Options.UseFont = True
		Me.LblValorPar4.Appearance.Options.UseForeColor = True
		Me.LblValorPar4.Location = New System.Drawing.Point(383, 86)
		Me.LblValorPar4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblValorPar4.Name = "LblValorPar4"
		Me.LblValorPar4.P_Defecto = CType(0, Byte)
		Me.LblValorPar4.P_Edicion = 3
		Me.LblValorPar4.Size = New System.Drawing.Size(49, 20)
		Me.LblValorPar4.TabIndex = 209
		Me.LblValorPar4.Text = "Valor Par4"
		Me.LblValorPar4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtValorPar3
		'
		Me.TxtValorPar3.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValorPar3.EnterMoveNextControl = True
		Me.TxtValorPar3.Location = New System.Drawing.Point(448, 65)
		Me.TxtValorPar3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValorPar3.Name = "TxtValorPar3"
		Me.TxtValorPar3.P_Defecto = CType(0, Byte)
		Me.TxtValorPar3.P_Edicion = 3
		Me.TxtValorPar3.P_HgiNavegar = Nothing
		Me.TxtValorPar3.P_Muestra = False
		Me.TxtValorPar3.P_Tabla = Nothing
		Me.TxtValorPar3.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValorPar3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValorPar3.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar3.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValorPar3.Properties.Appearance.Options.UseFont = True
		Me.TxtValorPar3.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValorPar3.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValorPar3.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar3.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValorPar3.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar3.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValorPar3.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValorPar3.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtValorPar3.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtValorPar3.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValorPar3.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar3.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValorPar3.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValorPar3.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtValorPar3.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar3.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValorPar3.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValorPar3.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValorPar3.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValorPar3.Properties.Mask.EditMask = "n"
		Me.TxtValorPar3.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValorPar3.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValorPar3.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValorPar3.Size = New System.Drawing.Size(85, 20)
		Me.TxtValorPar3.TabIndex = 206
		Me.TxtValorPar3.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblValorPar3
		'
		Me.LblValorPar3.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblValorPar3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblValorPar3.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblValorPar3.Appearance.Options.UseBackColor = True
		Me.LblValorPar3.Appearance.Options.UseFont = True
		Me.LblValorPar3.Appearance.Options.UseForeColor = True
		Me.LblValorPar3.Location = New System.Drawing.Point(383, 65)
		Me.LblValorPar3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblValorPar3.Name = "LblValorPar3"
		Me.LblValorPar3.P_Defecto = CType(0, Byte)
		Me.LblValorPar3.P_Edicion = 3
		Me.LblValorPar3.Size = New System.Drawing.Size(49, 20)
		Me.LblValorPar3.TabIndex = 207
		Me.LblValorPar3.Text = "Valor Par3"
		Me.LblValorPar3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtValorPar2
		'
		Me.TxtValorPar2.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValorPar2.EnterMoveNextControl = True
		Me.TxtValorPar2.Location = New System.Drawing.Point(448, 44)
		Me.TxtValorPar2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValorPar2.Name = "TxtValorPar2"
		Me.TxtValorPar2.P_Defecto = CType(0, Byte)
		Me.TxtValorPar2.P_Edicion = 3
		Me.TxtValorPar2.P_HgiNavegar = Nothing
		Me.TxtValorPar2.P_Muestra = False
		Me.TxtValorPar2.P_Tabla = Nothing
		Me.TxtValorPar2.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValorPar2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValorPar2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar2.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValorPar2.Properties.Appearance.Options.UseFont = True
		Me.TxtValorPar2.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValorPar2.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValorPar2.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar2.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValorPar2.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar2.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValorPar2.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValorPar2.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtValorPar2.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtValorPar2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValorPar2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar2.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValorPar2.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValorPar2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtValorPar2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar2.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValorPar2.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValorPar2.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValorPar2.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValorPar2.Properties.Mask.EditMask = "n"
		Me.TxtValorPar2.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValorPar2.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValorPar2.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValorPar2.Size = New System.Drawing.Size(85, 20)
		Me.TxtValorPar2.TabIndex = 204
		Me.TxtValorPar2.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblValorPar2
		'
		Me.LblValorPar2.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblValorPar2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblValorPar2.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblValorPar2.Appearance.Options.UseBackColor = True
		Me.LblValorPar2.Appearance.Options.UseFont = True
		Me.LblValorPar2.Appearance.Options.UseForeColor = True
		Me.LblValorPar2.Location = New System.Drawing.Point(383, 44)
		Me.LblValorPar2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblValorPar2.Name = "LblValorPar2"
		Me.LblValorPar2.P_Defecto = CType(0, Byte)
		Me.LblValorPar2.P_Edicion = 3
		Me.LblValorPar2.Size = New System.Drawing.Size(49, 20)
		Me.LblValorPar2.TabIndex = 205
		Me.LblValorPar2.Text = "Valor Par2"
		Me.LblValorPar2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblCostoAgregado
		'
		Me.LblCostoAgregado.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblCostoAgregado.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblCostoAgregado.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblCostoAgregado.Appearance.Options.UseBackColor = True
		Me.LblCostoAgregado.Appearance.Options.UseFont = True
		Me.LblCostoAgregado.Appearance.Options.UseForeColor = True
		Me.LblCostoAgregado.Location = New System.Drawing.Point(383, 2)
		Me.LblCostoAgregado.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblCostoAgregado.Name = "LblCostoAgregado"
		Me.LblCostoAgregado.P_Defecto = CType(0, Byte)
		Me.LblCostoAgregado.P_Edicion = 1
		Me.LblCostoAgregado.Size = New System.Drawing.Size(52, 20)
		Me.LblCostoAgregado.TabIndex = 203
		Me.LblCostoAgregado.Text = "Costo Agr."
		Me.LblCostoAgregado.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblExistencia
		'
		Me.LblExistencia.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblExistencia.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblExistencia.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblExistencia.Appearance.Options.UseBackColor = True
		Me.LblExistencia.Appearance.Options.UseFont = True
		Me.LblExistencia.Appearance.Options.UseForeColor = True
		Me.LblExistencia.Location = New System.Drawing.Point(6, 3)
		Me.LblExistencia.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblExistencia.Name = "LblExistencia"
		Me.LblExistencia.P_Defecto = CType(0, Byte)
		Me.LblExistencia.P_Edicion = 1
		Me.LblExistencia.Size = New System.Drawing.Size(48, 20)
		Me.LblExistencia.TabIndex = 201
		Me.LblExistencia.Text = "Existencia"
		Me.LblExistencia.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'PanelTotales1
		'
		Me.PanelTotales1.Appearance.BackColor = System.Drawing.Color.SlateGray
		Me.PanelTotales1.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.PanelTotales1.Appearance.Options.UseBackColor = True
		Me.PanelTotales1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelTotales1.Controls.Add(Me.TxtFletes)
		Me.PanelTotales1.Controls.Add(Me.RgTotalesManual)
		Me.PanelTotales1.Controls.Add(Me.TxtRetCree)
		Me.PanelTotales1.Controls.Add(Me.HgiLabel1)
		Me.PanelTotales1.Controls.Add(Me.LblImpuesto1)
		Me.PanelTotales1.Controls.Add(Me.TxtImpuesto1)
		Me.PanelTotales1.Controls.Add(Me.LblPuntos)
		Me.PanelTotales1.Controls.Add(Me.TxtPuntos)
		Me.PanelTotales1.Controls.Add(Me.LblFletes)
		Me.PanelTotales1.Controls.Add(Me.TxtValor1)
		Me.PanelTotales1.Controls.Add(Me.TxtRetIva)
		Me.PanelTotales1.Controls.Add(Me.TxtDescuentoFin)
		Me.PanelTotales1.Controls.Add(Me.LblDescuentoFin)
		Me.PanelTotales1.Controls.Add(Me.TxtNeto)
		Me.PanelTotales1.Controls.Add(Me.TxtRetIca)
		Me.PanelTotales1.Controls.Add(Me.HgiLabel10)
		Me.PanelTotales1.Controls.Add(Me.HgiLabel9)
		Me.PanelTotales1.Controls.Add(Me.HgiLabel8)
		Me.PanelTotales1.Controls.Add(Me.TxtRetFte)
		Me.PanelTotales1.Controls.Add(Me.HgiLabel7)
		Me.PanelTotales1.Controls.Add(Me.HgiLabel6)
		Me.PanelTotales1.Controls.Add(Me.TxtTotal)
		Me.PanelTotales1.Controls.Add(Me.LblIva)
		Me.PanelTotales1.Controls.Add(Me.TxtIva)
		Me.PanelTotales1.Controls.Add(Me.HgiLabel4)
		Me.PanelTotales1.Controls.Add(Me.LblDescuento)
		Me.PanelTotales1.Controls.Add(Me.TxtDescuento)
		Me.PanelTotales1.Controls.Add(Me.HgiLabel2)
		Me.PanelTotales1.Controls.Add(Me.TxtSubTotal)
		Me.PanelTotales1.Location = New System.Drawing.Point(537, 0)
		Me.PanelTotales1.Name = "PanelTotales1"
		Me.PanelTotales1.Size = New System.Drawing.Size(428, 125)
		Me.PanelTotales1.TabIndex = 0
		'
		'TxtFletes
		'
		Me.TxtFletes.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtFletes.EnterMoveNextControl = True
		Me.TxtFletes.Location = New System.Drawing.Point(3, 72)
		Me.TxtFletes.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtFletes.Name = "TxtFletes"
		Me.TxtFletes.P_Defecto = CType(0, Byte)
		Me.TxtFletes.P_Edicion = 1
		Me.TxtFletes.P_HgiNavegar = Nothing
		Me.TxtFletes.P_Muestra = False
		Me.TxtFletes.P_Tabla = Nothing
		Me.TxtFletes.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtFletes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtFletes.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtFletes.Properties.Appearance.Options.UseBackColor = True
		Me.TxtFletes.Properties.Appearance.Options.UseFont = True
		Me.TxtFletes.Properties.Appearance.Options.UseForeColor = True
		Me.TxtFletes.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtFletes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtFletes.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtFletes.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtFletes.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtFletes.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtFletes.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtFletes.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtFletes.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtFletes.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtFletes.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtFletes.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtFletes.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtFletes.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtFletes.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtFletes.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtFletes.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtFletes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtFletes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtFletes.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtFletes.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtFletes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtFletes.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtFletes.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtFletes.Size = New System.Drawing.Size(95, 20)
		Me.TxtFletes.TabIndex = 150
		Me.TxtFletes.TabStop = False
		Me.TxtFletes.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'RgTotalesManual
		'
		Me.RgTotalesManual.DeshabilitaM = True
		Me.RgTotalesManual.Location = New System.Drawing.Point(0, 2)
		Me.RgTotalesManual.Name = "RgTotalesManual"
		Me.RgTotalesManual.P_Edicion = 1
		Me.RgTotalesManual.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgTotalesManual.Properties.Appearance.Options.UseBackColor = True
		Me.RgTotalesManual.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(0, Short), "A"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(1, Short), "M"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(2, Short), "NB")})
		Me.RgTotalesManual.Size = New System.Drawing.Size(101, 20)
		ToolTipTitleItem5.Text = "Retenciones"
		ToolTipItem1.LeftIndent = 6
		SuperToolTip5.Items.Add(ToolTipTitleItem5)
		SuperToolTip5.Items.Add(ToolTipItem1)
		Me.RgTotalesManual.SuperTip = SuperToolTip5
		Me.RgTotalesManual.TabIndex = 0
		'
		'TxtRetCree
		'
		Me.TxtRetCree.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtRetCree.Enabled = False
		Me.TxtRetCree.EnterMoveNextControl = True
		Me.TxtRetCree.Location = New System.Drawing.Point(163, 44)
		Me.TxtRetCree.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtRetCree.Name = "TxtRetCree"
		Me.TxtRetCree.P_Defecto = CType(1, Byte)
		Me.TxtRetCree.P_Edicion = 1
		Me.TxtRetCree.P_HgiNavegar = Nothing
		Me.TxtRetCree.P_Muestra = False
		Me.TxtRetCree.P_Tabla = Nothing
		Me.TxtRetCree.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtRetCree.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtRetCree.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtRetCree.Properties.Appearance.Options.UseBackColor = True
		Me.TxtRetCree.Properties.Appearance.Options.UseFont = True
		Me.TxtRetCree.Properties.Appearance.Options.UseForeColor = True
		Me.TxtRetCree.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtRetCree.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetCree.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtRetCree.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtRetCree.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtRetCree.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtRetCree.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtRetCree.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetCree.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtRetCree.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtRetCree.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtRetCree.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtRetCree.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtRetCree.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtRetCree.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtRetCree.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtRetCree.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtRetCree.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetCree.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtRetCree.Properties.Mask.EditMask = "n"
		Me.TxtRetCree.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtRetCree.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtRetCree.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtRetCree.Size = New System.Drawing.Size(95, 20)
		Me.TxtRetCree.TabIndex = 210
		Me.TxtRetCree.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel1.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel1.Appearance.Options.UseBackColor = True
		Me.HgiLabel1.Appearance.Options.UseFont = True
		Me.HgiLabel1.Appearance.Options.UseForeColor = True
		Me.HgiLabel1.Location = New System.Drawing.Point(106, 44)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(43, 20)
		Me.HgiLabel1.TabIndex = 209
		Me.HgiLabel1.Text = "Ret Cree"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblImpuesto1
		'
		Me.LblImpuesto1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblImpuesto1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblImpuesto1.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblImpuesto1.Appearance.Options.UseBackColor = True
		Me.LblImpuesto1.Appearance.Options.UseFont = True
		Me.LblImpuesto1.Appearance.Options.UseForeColor = True
		Me.LblImpuesto1.Location = New System.Drawing.Point(264, 86)
		Me.LblImpuesto1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblImpuesto1.Name = "LblImpuesto1"
		Me.LblImpuesto1.P_Defecto = CType(0, Byte)
		Me.LblImpuesto1.P_Edicion = 1
		Me.LblImpuesto1.Size = New System.Drawing.Size(40, 20)
		Me.LblImpuesto1.TabIndex = 208
		Me.LblImpuesto1.Text = "Imp Con"
		Me.LblImpuesto1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtImpuesto1
		'
		Me.TxtImpuesto1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtImpuesto1.Enabled = False
		Me.TxtImpuesto1.EnterMoveNextControl = True
		Me.TxtImpuesto1.Location = New System.Drawing.Point(323, 86)
		Me.TxtImpuesto1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtImpuesto1.Name = "TxtImpuesto1"
		Me.TxtImpuesto1.P_Defecto = CType(1, Byte)
		Me.TxtImpuesto1.P_Edicion = 1
		Me.TxtImpuesto1.P_HgiNavegar = Nothing
		Me.TxtImpuesto1.P_Muestra = False
		Me.TxtImpuesto1.P_Tabla = Nothing
		Me.TxtImpuesto1.Properties.AllowFocused = False
		Me.TxtImpuesto1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtImpuesto1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtImpuesto1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtImpuesto1.Properties.Appearance.Options.UseBackColor = True
		Me.TxtImpuesto1.Properties.Appearance.Options.UseFont = True
		Me.TxtImpuesto1.Properties.Appearance.Options.UseForeColor = True
		Me.TxtImpuesto1.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtImpuesto1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtImpuesto1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtImpuesto1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtImpuesto1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtImpuesto1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtImpuesto1.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtImpuesto1.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtImpuesto1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtImpuesto1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtImpuesto1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtImpuesto1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtImpuesto1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtImpuesto1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtImpuesto1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtImpuesto1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtImpuesto1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtImpuesto1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtImpuesto1.Properties.AutoHeight = False
		Me.TxtImpuesto1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtImpuesto1.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtImpuesto1.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtImpuesto1.Properties.Mask.EditMask = "n"
		Me.TxtImpuesto1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtImpuesto1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtImpuesto1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtImpuesto1.Size = New System.Drawing.Size(95, 20)
		Me.TxtImpuesto1.TabIndex = 207
		Me.TxtImpuesto1.TabStop = False
		Me.TxtImpuesto1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblPuntos
		'
		Me.LblPuntos.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblPuntos.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblPuntos.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblPuntos.Appearance.Options.UseBackColor = True
		Me.LblPuntos.Appearance.Options.UseFont = True
		Me.LblPuntos.Appearance.Options.UseForeColor = True
		Me.LblPuntos.Location = New System.Drawing.Point(3, 22)
		Me.LblPuntos.MinimumSize = New System.Drawing.Size(0, 14)
		Me.LblPuntos.Name = "LblPuntos"
		Me.LblPuntos.P_Defecto = CType(0, Byte)
		Me.LblPuntos.P_Edicion = 3
		Me.LblPuntos.Size = New System.Drawing.Size(33, 14)
		Me.LblPuntos.TabIndex = 206
		Me.LblPuntos.Text = "Puntos"
		Me.LblPuntos.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtPuntos
		'
		Me.TxtPuntos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPuntos.Enabled = False
		Me.TxtPuntos.EnterMoveNextControl = True
		Me.TxtPuntos.Location = New System.Drawing.Point(3, 36)
		Me.TxtPuntos.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtPuntos.Name = "TxtPuntos"
		Me.TxtPuntos.P_Defecto = CType(0, Byte)
		Me.TxtPuntos.P_Edicion = 3
		Me.TxtPuntos.P_HgiNavegar = Nothing
		Me.TxtPuntos.P_Muestra = False
		Me.TxtPuntos.P_Tabla = Nothing
		Me.TxtPuntos.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtPuntos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtPuntos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtPuntos.Properties.Appearance.Options.UseBackColor = True
		Me.TxtPuntos.Properties.Appearance.Options.UseFont = True
		Me.TxtPuntos.Properties.Appearance.Options.UseForeColor = True
		Me.TxtPuntos.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPuntos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtPuntos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtPuntos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtPuntos.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtPuntos.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtPuntos.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtPuntos.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPuntos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtPuntos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtPuntos.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtPuntos.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtPuntos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtPuntos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtPuntos.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtPuntos.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtPuntos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPuntos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtPuntos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtPuntos.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtPuntos.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtPuntos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtPuntos.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtPuntos.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtPuntos.Size = New System.Drawing.Size(64, 20)
		Me.TxtPuntos.TabIndex = 205
		Me.TxtPuntos.TabStop = False
		Me.TxtPuntos.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblFletes
		'
		Me.LblFletes.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblFletes.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblFletes.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblFletes.Appearance.Options.UseBackColor = True
		Me.LblFletes.Appearance.Options.UseFont = True
		Me.LblFletes.Appearance.Options.UseForeColor = True
		Me.LblFletes.Location = New System.Drawing.Point(3, 58)
		Me.LblFletes.MinimumSize = New System.Drawing.Size(0, 14)
		Me.LblFletes.Name = "LblFletes"
		Me.LblFletes.P_Defecto = CType(0, Byte)
		Me.LblFletes.P_Edicion = 1
		Me.LblFletes.Size = New System.Drawing.Size(29, 14)
		Me.LblFletes.TabIndex = 204
		Me.LblFletes.Text = "Fletes"
		Me.LblFletes.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtValor1
		'
		Me.TxtValor1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValor1.Enabled = False
		Me.TxtValor1.EnterMoveNextControl = True
		Me.TxtValor1.Location = New System.Drawing.Point(323, 2)
		Me.TxtValor1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValor1.Name = "TxtValor1"
		Me.TxtValor1.P_Defecto = CType(1, Byte)
		Me.TxtValor1.P_Edicion = 1
		Me.TxtValor1.P_HgiNavegar = Nothing
		Me.TxtValor1.P_Muestra = False
		Me.TxtValor1.P_Tabla = Nothing
		Me.TxtValor1.Properties.AllowFocused = False
		Me.TxtValor1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValor1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValor1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValor1.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValor1.Properties.Appearance.Options.UseFont = True
		Me.TxtValor1.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValor1.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValor1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValor1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValor1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValor1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValor1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValor1.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtValor1.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValor1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValor1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtValor1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValor1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValor1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtValor1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValor1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValor1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValor1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValor1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValor1.Properties.AutoHeight = False
		Me.TxtValor1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValor1.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtValor1.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtValor1.Properties.Mask.EditMask = "n"
		Me.TxtValor1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValor1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValor1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValor1.Size = New System.Drawing.Size(95, 20)
		Me.TxtValor1.TabIndex = 202
		Me.TxtValor1.TabStop = False
		Me.TxtValor1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtRetIva
		'
		Me.TxtRetIva.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtRetIva.Enabled = False
		Me.TxtRetIva.EnterMoveNextControl = True
		Me.TxtRetIva.Location = New System.Drawing.Point(163, 23)
		Me.TxtRetIva.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtRetIva.Name = "TxtRetIva"
		Me.TxtRetIva.P_Defecto = CType(1, Byte)
		Me.TxtRetIva.P_Edicion = 1
		Me.TxtRetIva.P_HgiNavegar = Nothing
		Me.TxtRetIva.P_Muestra = False
		Me.TxtRetIva.P_Tabla = Nothing
		Me.TxtRetIva.Properties.AllowFocused = False
		Me.TxtRetIva.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtRetIva.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtRetIva.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtRetIva.Properties.Appearance.Options.UseBackColor = True
		Me.TxtRetIva.Properties.Appearance.Options.UseFont = True
		Me.TxtRetIva.Properties.Appearance.Options.UseForeColor = True
		Me.TxtRetIva.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtRetIva.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetIva.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtRetIva.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtRetIva.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtRetIva.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtRetIva.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtRetIva.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetIva.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtRetIva.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtRetIva.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtRetIva.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtRetIva.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtRetIva.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtRetIva.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtRetIva.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtRetIva.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtRetIva.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetIva.Properties.AutoHeight = False
		Me.TxtRetIva.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtRetIva.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtRetIva.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtRetIva.Properties.Mask.EditMask = "n"
		Me.TxtRetIva.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtRetIva.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtRetIva.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtRetIva.Size = New System.Drawing.Size(95, 20)
		Me.TxtRetIva.TabIndex = 201
		Me.TxtRetIva.TabStop = False
		Me.TxtRetIva.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtDescuentoFin
		'
		Me.TxtDescuentoFin.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDescuentoFin.Enabled = False
		Me.TxtDescuentoFin.EnterMoveNextControl = True
		Me.TxtDescuentoFin.Location = New System.Drawing.Point(3, 107)
		Me.TxtDescuentoFin.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDescuentoFin.Name = "TxtDescuentoFin"
		Me.TxtDescuentoFin.P_Defecto = CType(1, Byte)
		Me.TxtDescuentoFin.P_Edicion = 1
		Me.TxtDescuentoFin.P_HgiNavegar = Nothing
		Me.TxtDescuentoFin.P_Muestra = False
		Me.TxtDescuentoFin.P_Tabla = Nothing
		Me.TxtDescuentoFin.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDescuentoFin.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtDescuentoFin.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtDescuentoFin.Properties.Appearance.Options.UseBackColor = True
		Me.TxtDescuentoFin.Properties.Appearance.Options.UseFont = True
		Me.TxtDescuentoFin.Properties.Appearance.Options.UseForeColor = True
		Me.TxtDescuentoFin.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtDescuentoFin.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDescuentoFin.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtDescuentoFin.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtDescuentoFin.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtDescuentoFin.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtDescuentoFin.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtDescuentoFin.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDescuentoFin.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtDescuentoFin.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtDescuentoFin.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtDescuentoFin.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtDescuentoFin.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtDescuentoFin.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtDescuentoFin.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtDescuentoFin.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtDescuentoFin.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtDescuentoFin.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDescuentoFin.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDescuentoFin.Properties.Mask.EditMask = "n"
		Me.TxtDescuentoFin.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtDescuentoFin.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtDescuentoFin.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtDescuentoFin.Size = New System.Drawing.Size(95, 20)
		Me.TxtDescuentoFin.TabIndex = 200
		Me.TxtDescuentoFin.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		Me.TxtDescuentoFin.Visible = False
		'
		'LblDescuentoFin
		'
		Me.LblDescuentoFin.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblDescuentoFin.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblDescuentoFin.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblDescuentoFin.Appearance.Options.UseBackColor = True
		Me.LblDescuentoFin.Appearance.Options.UseFont = True
		Me.LblDescuentoFin.Appearance.Options.UseForeColor = True
		Me.LblDescuentoFin.Location = New System.Drawing.Point(3, 93)
		Me.LblDescuentoFin.MinimumSize = New System.Drawing.Size(0, 14)
		Me.LblDescuentoFin.Name = "LblDescuentoFin"
		Me.LblDescuentoFin.P_Defecto = CType(0, Byte)
		Me.LblDescuentoFin.P_Edicion = 1
		Me.LblDescuentoFin.Size = New System.Drawing.Size(44, 14)
		Me.LblDescuentoFin.TabIndex = 199
		Me.LblDescuentoFin.Text = "Dscto Fin"
		Me.LblDescuentoFin.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblDescuentoFin.Visible = False
		'
		'TxtNeto
		'
		Me.TxtNeto.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtNeto.Enabled = False
		Me.TxtNeto.EnterMoveNextControl = True
		Me.TxtNeto.Location = New System.Drawing.Point(163, 107)
		Me.TxtNeto.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtNeto.Name = "TxtNeto"
		Me.TxtNeto.P_Defecto = CType(1, Byte)
		Me.TxtNeto.P_Edicion = 1
		Me.TxtNeto.P_HgiNavegar = Nothing
		Me.TxtNeto.P_Muestra = False
		Me.TxtNeto.P_Tabla = Nothing
		Me.TxtNeto.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtNeto.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtNeto.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtNeto.Properties.Appearance.Options.UseBackColor = True
		Me.TxtNeto.Properties.Appearance.Options.UseFont = True
		Me.TxtNeto.Properties.Appearance.Options.UseForeColor = True
		Me.TxtNeto.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtNeto.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtNeto.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtNeto.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtNeto.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtNeto.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtNeto.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtNeto.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtNeto.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtNeto.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtNeto.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtNeto.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtNeto.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtNeto.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtNeto.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtNeto.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtNeto.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtNeto.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtNeto.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtNeto.Properties.Mask.EditMask = "n"
		Me.TxtNeto.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtNeto.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtNeto.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtNeto.Size = New System.Drawing.Size(95, 20)
		Me.TxtNeto.TabIndex = 197
		Me.TxtNeto.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtRetIca
		'
		Me.TxtRetIca.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtRetIca.Enabled = False
		Me.TxtRetIca.EnterMoveNextControl = True
		Me.TxtRetIca.Location = New System.Drawing.Point(163, 65)
		Me.TxtRetIca.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtRetIca.Name = "TxtRetIca"
		Me.TxtRetIca.P_Defecto = CType(1, Byte)
		Me.TxtRetIca.P_Edicion = 1
		Me.TxtRetIca.P_HgiNavegar = Nothing
		Me.TxtRetIca.P_Muestra = False
		Me.TxtRetIca.P_Tabla = Nothing
		Me.TxtRetIca.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtRetIca.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtRetIca.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtRetIca.Properties.Appearance.Options.UseBackColor = True
		Me.TxtRetIca.Properties.Appearance.Options.UseFont = True
		Me.TxtRetIca.Properties.Appearance.Options.UseForeColor = True
		Me.TxtRetIca.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtRetIca.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetIca.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtRetIca.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtRetIca.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtRetIca.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtRetIca.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtRetIca.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetIca.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtRetIca.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtRetIca.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtRetIca.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtRetIca.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtRetIca.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtRetIca.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtRetIca.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtRetIca.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtRetIca.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetIca.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtRetIca.Properties.Mask.EditMask = "n"
		Me.TxtRetIca.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtRetIca.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtRetIca.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtRetIca.Size = New System.Drawing.Size(95, 20)
		Me.TxtRetIca.TabIndex = 196
		Me.TxtRetIca.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'HgiLabel10
		'
		Me.HgiLabel10.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel10.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel10.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel10.Appearance.Options.UseBackColor = True
		Me.HgiLabel10.Appearance.Options.UseFont = True
		Me.HgiLabel10.Appearance.Options.UseForeColor = True
		Me.HgiLabel10.Location = New System.Drawing.Point(106, 65)
		Me.HgiLabel10.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel10.Name = "HgiLabel10"
		Me.HgiLabel10.P_Defecto = CType(0, Byte)
		Me.HgiLabel10.P_Edicion = 1
		Me.HgiLabel10.Size = New System.Drawing.Size(35, 20)
		Me.HgiLabel10.TabIndex = 195
		Me.HgiLabel10.Text = "Ret Ica"
		Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel9
		'
		Me.HgiLabel9.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel9.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel9.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel9.Appearance.Options.UseBackColor = True
		Me.HgiLabel9.Appearance.Options.UseFont = True
		Me.HgiLabel9.Appearance.Options.UseForeColor = True
		Me.HgiLabel9.Location = New System.Drawing.Point(106, 23)
		Me.HgiLabel9.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel9.Name = "HgiLabel9"
		Me.HgiLabel9.P_Defecto = CType(0, Byte)
		Me.HgiLabel9.P_Edicion = 1
		Me.HgiLabel9.Size = New System.Drawing.Size(36, 20)
		Me.HgiLabel9.TabIndex = 193
		Me.HgiLabel9.Text = "Ret Iva"
		Me.HgiLabel9.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel8
		'
		Me.HgiLabel8.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel8.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel8.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel8.Appearance.Options.UseBackColor = True
		Me.HgiLabel8.Appearance.Options.UseFont = True
		Me.HgiLabel8.Appearance.Options.UseForeColor = True
		Me.HgiLabel8.Location = New System.Drawing.Point(106, 107)
		Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel8.Name = "HgiLabel8"
		Me.HgiLabel8.P_Defecto = CType(0, Byte)
		Me.HgiLabel8.P_Edicion = 1
		Me.HgiLabel8.Size = New System.Drawing.Size(23, 20)
		Me.HgiLabel8.TabIndex = 192
		Me.HgiLabel8.Text = "Neto"
		Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtRetFte
		'
		Me.TxtRetFte.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtRetFte.Enabled = False
		Me.TxtRetFte.EnterMoveNextControl = True
		Me.TxtRetFte.Location = New System.Drawing.Point(163, 2)
		Me.TxtRetFte.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtRetFte.Name = "TxtRetFte"
		Me.TxtRetFte.P_Defecto = CType(1, Byte)
		Me.TxtRetFte.P_Edicion = 1
		Me.TxtRetFte.P_HgiNavegar = Nothing
		Me.TxtRetFte.P_Muestra = False
		Me.TxtRetFte.P_Tabla = Nothing
		Me.TxtRetFte.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtRetFte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtRetFte.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtRetFte.Properties.Appearance.Options.UseBackColor = True
		Me.TxtRetFte.Properties.Appearance.Options.UseFont = True
		Me.TxtRetFte.Properties.Appearance.Options.UseForeColor = True
		Me.TxtRetFte.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtRetFte.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetFte.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtRetFte.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtRetFte.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtRetFte.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtRetFte.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtRetFte.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetFte.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtRetFte.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtRetFte.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtRetFte.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtRetFte.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtRetFte.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtRetFte.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtRetFte.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtRetFte.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtRetFte.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetFte.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtRetFte.Properties.Mask.EditMask = "n"
		Me.TxtRetFte.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtRetFte.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtRetFte.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtRetFte.Size = New System.Drawing.Size(95, 20)
		Me.TxtRetFte.TabIndex = 191
		Me.TxtRetFte.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'HgiLabel7
		'
		Me.HgiLabel7.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel7.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel7.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel7.Appearance.Options.UseBackColor = True
		Me.HgiLabel7.Appearance.Options.UseFont = True
		Me.HgiLabel7.Appearance.Options.UseForeColor = True
		Me.HgiLabel7.Location = New System.Drawing.Point(106, 2)
		Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel7.Name = "HgiLabel7"
		Me.HgiLabel7.P_Defecto = CType(0, Byte)
		Me.HgiLabel7.P_Edicion = 1
		Me.HgiLabel7.Size = New System.Drawing.Size(36, 20)
		Me.HgiLabel7.TabIndex = 190
		Me.HgiLabel7.Text = "Ret Fte"
		Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'GroupCasos
		'
		Me.GroupCasos.BackColor = System.Drawing.Color.Transparent
		Me.GroupCasos.Controls.Add(Me.HgiLabel14)
		Me.GroupCasos.Controls.Add(Me.TxtSintoma)
		Me.GroupCasos.Controls.Add(Me.HgiLabel15)
		Me.GroupCasos.Controls.Add(Me.Solucion)
		Me.GroupCasos.Location = New System.Drawing.Point(3, 22)
		Me.GroupCasos.Name = "GroupCasos"
		Me.GroupCasos.Size = New System.Drawing.Size(374, 99)
		Me.GroupCasos.TabIndex = 219
		Me.GroupCasos.TabStop = False
		Me.GroupCasos.Visible = False
		'
		'HgiLabel14
		'
		Me.HgiLabel14.Location = New System.Drawing.Point(204, 9)
		Me.HgiLabel14.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel14.Name = "HgiLabel14"
		Me.HgiLabel14.P_Defecto = CType(0, Byte)
		Me.HgiLabel14.P_Edicion = 1
		Me.HgiLabel14.Size = New System.Drawing.Size(39, 20)
		Me.HgiLabel14.TabIndex = 2
		Me.HgiLabel14.Text = "Solucion"
		Me.HgiLabel14.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtSintoma
		'
		Me.TxtSintoma.Location = New System.Drawing.Point(6, 30)
		Me.TxtSintoma.Name = "TxtSintoma"
		Me.TxtSintoma.P_Defecto = CType(0, Byte)
		Me.TxtSintoma.P_HgiNavegar = Nothing
		Me.TxtSintoma.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtSintoma.Properties.LinesCount = 6
		Me.TxtSintoma.Size = New System.Drawing.Size(171, 67)
		Me.TxtSintoma.TabIndex = 3
		'
		'HgiLabel15
		'
		Me.HgiLabel15.Location = New System.Drawing.Point(6, 9)
		Me.HgiLabel15.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel15.Name = "HgiLabel15"
		Me.HgiLabel15.P_Defecto = CType(0, Byte)
		Me.HgiLabel15.P_Edicion = 1
		Me.HgiLabel15.Size = New System.Drawing.Size(38, 20)
		Me.HgiLabel15.TabIndex = 1
		Me.HgiLabel15.Text = "Sintoma"
		Me.HgiLabel15.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Solucion
		'
		Me.Solucion.Location = New System.Drawing.Point(195, 29)
		Me.Solucion.Name = "Solucion"
		Me.Solucion.P_Defecto = CType(0, Byte)
		Me.Solucion.P_HgiNavegar = Nothing
		Me.Solucion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Solucion.Properties.LinesCount = 6
		Me.Solucion.Size = New System.Drawing.Size(171, 67)
		Me.Solucion.TabIndex = 4
		'
		'PanelBotones
		'
		Me.PanelBotones.Appearance.BackColor = System.Drawing.Color.SlateGray
		Me.PanelBotones.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.PanelBotones.Appearance.Options.UseBackColor = True
		Me.PanelBotones.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelBotones.Controls.Add(Me.BtnConvertirDoc)
		Me.PanelBotones.Controls.Add(Me.CmdDIAN)
		Me.PanelBotones.Controls.Add(Me.BtnTerminar)
		Me.PanelBotones.Controls.Add(Me.BtnRecibir)
		Me.PanelBotones.Controls.Add(Me.BtnTrasladar)
		Me.PanelBotones.Controls.Add(Me.CmdCasos)
		Me.PanelBotones.Controls.Add(Me.CmdImportar)
		Me.PanelBotones.Controls.Add(Me.CmdGestion)
		Me.PanelBotones.Controls.Add(Me.CmdResumen)
		Me.PanelBotones.Controls.Add(Me.CmdAjustar)
		Me.PanelBotones.Controls.Add(Me.CmdPago)
		Me.PanelBotones.Controls.Add(Me.CmdImprimirLote)
		Me.PanelBotones.Controls.Add(Me.CmdImprimir)
		Me.PanelBotones.Controls.Add(Me.CmdEliminar)
		Me.PanelBotones.Controls.Add(Me.CmdAnular)
		Me.PanelBotones.Controls.Add(Me.CmdGrabar)
		Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Right
		Me.PanelBotones.Location = New System.Drawing.Point(1133, 95)
		Me.PanelBotones.Name = "PanelBotones"
		Me.PanelBotones.Size = New System.Drawing.Size(48, 620)
		Me.PanelBotones.TabIndex = 29
		Me.PanelBotones.TabStop = True
		'
		'BtnConvertirDoc
		'
		Me.BtnConvertirDoc.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.BtnConvertirDoc.Appearance.Options.UseFont = True
		Me.BtnConvertirDoc.Cursor = System.Windows.Forms.Cursors.Hand
		Me.BtnConvertirDoc.DeshabilitaM = True
		Me.BtnConvertirDoc.Dock = System.Windows.Forms.DockStyle.Top
		Me.BtnConvertirDoc.Enabled = False
		Me.BtnConvertirDoc.ImageOptions.Image = CType(resources.GetObject("BtnConvertirDoc.ImageOptions.Image"), System.Drawing.Image)
		Me.BtnConvertirDoc.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnConvertirDoc.Location = New System.Drawing.Point(0, 618)
		Me.BtnConvertirDoc.Name = "BtnConvertirDoc"
		Me.BtnConvertirDoc.Oculta = False
		Me.BtnConvertirDoc.P_Edicion = -1
		Me.BtnConvertirDoc.Size = New System.Drawing.Size(48, 67)
		ToolTipTitleItem6.Text = "Convertir en Factura Electrónica"
		SuperToolTip6.Items.Add(ToolTipTitleItem6)
		Me.BtnConvertirDoc.SuperTip = SuperToolTip6
		Me.BtnConvertirDoc.TabIndex = 189
		Me.BtnConvertirDoc.Text = "&Convert. " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "en FE "
		Me.BtnConvertirDoc.Visible = False
		'
		'CmdDIAN
		'
		Me.CmdDIAN.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdDIAN.Appearance.Options.UseFont = True
		Me.CmdDIAN.DeshabilitaM = True
		Me.CmdDIAN.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdDIAN.Enabled = False
		Me.CmdDIAN.ImageOptions.Image = CType(resources.GetObject("CmdDIAN.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdDIAN.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdDIAN.Location = New System.Drawing.Point(0, 565)
		Me.CmdDIAN.Name = "CmdDIAN"
		Me.CmdDIAN.Oculta = False
		Me.CmdDIAN.P_Edicion = -1
		Me.CmdDIAN.Size = New System.Drawing.Size(48, 53)
		Me.CmdDIAN.TabIndex = 186
		Me.CmdDIAN.Text = "&DIAN"
		Me.CmdDIAN.Visible = False
		'
		'BtnTerminar
		'
		Me.BtnTerminar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.BtnTerminar.Appearance.Options.UseFont = True
		Me.BtnTerminar.DeshabilitaM = True
		Me.BtnTerminar.Dock = System.Windows.Forms.DockStyle.Top
		Me.BtnTerminar.Enabled = False
		Me.BtnTerminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnTerminar.Location = New System.Drawing.Point(0, 541)
		Me.BtnTerminar.Name = "BtnTerminar"
		Me.BtnTerminar.Oculta = False
		Me.BtnTerminar.P_Edicion = 3
		Me.BtnTerminar.Size = New System.Drawing.Size(48, 24)
		Me.BtnTerminar.TabIndex = 185
		Me.BtnTerminar.Text = "&Terminar"
		Me.BtnTerminar.Visible = False
		'
		'BtnRecibir
		'
		Me.BtnRecibir.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.BtnRecibir.Appearance.Options.UseFont = True
		Me.BtnRecibir.DeshabilitaM = True
		Me.BtnRecibir.Dock = System.Windows.Forms.DockStyle.Top
		Me.BtnRecibir.Enabled = False
		Me.BtnRecibir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnRecibir.Location = New System.Drawing.Point(0, 517)
		Me.BtnRecibir.Name = "BtnRecibir"
		Me.BtnRecibir.Oculta = False
		Me.BtnRecibir.P_Edicion = 3
		Me.BtnRecibir.Size = New System.Drawing.Size(48, 24)
		Me.BtnRecibir.TabIndex = 184
		Me.BtnRecibir.Text = "&Recibir"
		Me.BtnRecibir.Visible = False
		'
		'BtnTrasladar
		'
		Me.BtnTrasladar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.BtnTrasladar.Appearance.Options.UseFont = True
		Me.BtnTrasladar.DeshabilitaM = True
		Me.BtnTrasladar.Dock = System.Windows.Forms.DockStyle.Top
		Me.BtnTrasladar.Enabled = False
		Me.BtnTrasladar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnTrasladar.Location = New System.Drawing.Point(0, 491)
		Me.BtnTrasladar.Name = "BtnTrasladar"
		Me.BtnTrasladar.Oculta = False
		Me.BtnTrasladar.P_Edicion = 3
		Me.BtnTrasladar.Size = New System.Drawing.Size(48, 26)
		Me.BtnTrasladar.TabIndex = 183
		Me.BtnTrasladar.Text = "&Trasladar"
		Me.BtnTrasladar.Visible = False
		'
		'CmdCasos
		'
		Me.CmdCasos.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdCasos.Appearance.Options.UseFont = True
		Me.CmdCasos.DeshabilitaM = True
		Me.CmdCasos.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdCasos.Enabled = False
		Me.CmdCasos.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdCasos.Location = New System.Drawing.Point(0, 466)
		Me.CmdCasos.Name = "CmdCasos"
		Me.CmdCasos.Oculta = False
		Me.CmdCasos.P_Edicion = 3
		Me.CmdCasos.Size = New System.Drawing.Size(48, 25)
		Me.CmdCasos.TabIndex = 182
		Me.CmdCasos.Text = "&Casos"
		'
		'CmdImportar
		'
		Me.CmdImportar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdImportar.Appearance.Options.UseFont = True
		Me.CmdImportar.DeshabilitaM = True
		Me.CmdImportar.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdImportar.Enabled = False
		Me.CmdImportar.ImageOptions.Image = CType(resources.GetObject("CmdImportar.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdImportar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdImportar.Location = New System.Drawing.Point(0, 418)
		Me.CmdImportar.Name = "CmdImportar"
		Me.CmdImportar.Oculta = False
		Me.CmdImportar.P_Edicion = 2
		Me.CmdImportar.Size = New System.Drawing.Size(48, 48)
		Me.CmdImportar.TabIndex = 181
		Me.CmdImportar.Text = "I&mportar"
		'
		'CmdGestion
		'
		Me.CmdGestion.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdGestion.Appearance.Options.UseFont = True
		Me.CmdGestion.DeshabilitaM = True
		Me.CmdGestion.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdGestion.Enabled = False
		Me.CmdGestion.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdGestion.Location = New System.Drawing.Point(0, 394)
		Me.CmdGestion.Name = "CmdGestion"
		Me.CmdGestion.Oculta = True
		Me.CmdGestion.P_Edicion = 1
		Me.CmdGestion.Size = New System.Drawing.Size(48, 24)
		Me.CmdGestion.TabIndex = 180
		Me.CmdGestion.TabStop = False
		Me.CmdGestion.Text = "G&estion"
		Me.CmdGestion.Visible = False
		'
		'CmdResumen
		'
		Me.CmdResumen.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdResumen.Appearance.Options.UseFont = True
		Me.CmdResumen.DeshabilitaM = True
		Me.CmdResumen.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdResumen.ImageOptions.Image = CType(resources.GetObject("CmdResumen.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdResumen.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdResumen.Location = New System.Drawing.Point(0, 347)
		Me.CmdResumen.Name = "CmdResumen"
		Me.CmdResumen.Oculta = False
		Me.CmdResumen.P_Edicion = 1
		Me.CmdResumen.Size = New System.Drawing.Size(48, 47)
		Me.CmdResumen.TabIndex = 179
		Me.CmdResumen.TabStop = False
		Me.CmdResumen.Text = "&Resumen"
		'
		'CmdImprimirLote
		'
		Me.CmdImprimirLote.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdImprimirLote.Appearance.Options.UseFont = True
		Me.CmdImprimirLote.DeshabilitaM = True
		Me.CmdImprimirLote.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdImprimirLote.Enabled = False
		Me.CmdImprimirLote.ImageOptions.Image = Global.HGInetFormularios.PrintRibbonControllerResource.RibbonPrintPreview_PrintLarge
		Me.CmdImprimirLote.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdImprimirLote.Location = New System.Drawing.Point(0, 203)
		Me.CmdImprimirLote.Name = "CmdImprimirLote"
		Me.CmdImprimirLote.Oculta = False
		Me.CmdImprimirLote.P_Edicion = 2
		Me.CmdImprimirLote.Size = New System.Drawing.Size(48, 48)
		Me.CmdImprimirLote.TabIndex = 176
		Me.CmdImprimirLote.Text = "&Lote"
		'
		'CmdAnular
		'
		Me.CmdAnular.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdAnular.Appearance.Options.UseFont = True
		Me.CmdAnular.DeshabilitaM = True
		Me.CmdAnular.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdAnular.Enabled = False
		Me.CmdAnular.ImageOptions.Image = Global.HGInetFormularios.XRDesignRibbonControllerResource.RibbonUserDesigner_CutLarge
		Me.CmdAnular.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdAnular.Location = New System.Drawing.Point(0, 48)
		Me.CmdAnular.Name = "CmdAnular"
		Me.CmdAnular.Oculta = False
		Me.CmdAnular.P_Edicion = -1
		Me.CmdAnular.Size = New System.Drawing.Size(48, 48)
		Me.CmdAnular.TabIndex = 177
		Me.CmdAnular.Text = "&Anular"
		'
		'PanelEncabezado
		'
		Me.PanelEncabezado.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
		Me.PanelEncabezado.Appearance.Options.UseBackColor = True
		Me.PanelEncabezado.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelEncabezado.Controls.Add(Me.TabEncabezado1)
		Me.PanelEncabezado.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelEncabezado.Location = New System.Drawing.Point(0, 95)
		Me.PanelEncabezado.Name = "PanelEncabezado"
		Me.PanelEncabezado.Size = New System.Drawing.Size(1133, 162)
		Me.PanelEncabezado.TabIndex = 30
		'
		'XTxtDocumentoPago
		'
		Me.XTxtDocumentoPago.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.XTxtDocumentoPago.EnterMoveNextControl = True
		Me.XTxtDocumentoPago.Location = New System.Drawing.Point(829, 183)
		Me.XTxtDocumentoPago.MinimumSize = New System.Drawing.Size(0, 20)
		Me.XTxtDocumentoPago.Name = "XTxtDocumentoPago"
		Me.XTxtDocumentoPago.P_Defecto = CType(0, Byte)
		Me.XTxtDocumentoPago.P_Edicion = 1
		Me.XTxtDocumentoPago.P_HgiNavegar = Nothing
		Me.XTxtDocumentoPago.P_Muestra = False
		Me.XTxtDocumentoPago.P_Tabla = Nothing
		Me.XTxtDocumentoPago.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.XTxtDocumentoPago.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.XTxtDocumentoPago.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.XTxtDocumentoPago.Properties.Appearance.Options.UseBackColor = True
		Me.XTxtDocumentoPago.Properties.Appearance.Options.UseFont = True
		Me.XTxtDocumentoPago.Properties.Appearance.Options.UseForeColor = True
		Me.XTxtDocumentoPago.Properties.Appearance.Options.UseTextOptions = True
		Me.XTxtDocumentoPago.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.XTxtDocumentoPago.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.XTxtDocumentoPago.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.XTxtDocumentoPago.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.XTxtDocumentoPago.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.XTxtDocumentoPago.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.XTxtDocumentoPago.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.XTxtDocumentoPago.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.XTxtDocumentoPago.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.XTxtDocumentoPago.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Silver
		Me.XTxtDocumentoPago.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.XTxtDocumentoPago.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.XTxtDocumentoPago.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.XTxtDocumentoPago.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.XTxtDocumentoPago.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.XTxtDocumentoPago.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.XTxtDocumentoPago.Size = New System.Drawing.Size(51, 20)
		Me.XTxtDocumentoPago.TabIndex = 146
		Me.XTxtDocumentoPago.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.XTxtDocumentoPago.Visible = False
		'
		'Empresa
		'
		Me.Empresa.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.Empresa.EnterMoveNextControl = True
		Me.Empresa.Location = New System.Drawing.Point(6, 211)
		Me.Empresa.MinimumSize = New System.Drawing.Size(0, 20)
		Me.Empresa.Name = "Empresa"
		Me.Empresa.P_Defecto = CType(0, Byte)
		Me.Empresa.P_Edicion = 1
		Me.Empresa.P_HgiNavegar = Nothing
		Me.Empresa.P_Muestra = False
		Me.Empresa.P_Tabla = Nothing
		Me.Empresa.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.Empresa.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Empresa.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.Empresa.Properties.Appearance.Options.UseBackColor = True
		Me.Empresa.Properties.Appearance.Options.UseFont = True
		Me.Empresa.Properties.Appearance.Options.UseForeColor = True
		Me.Empresa.Properties.Appearance.Options.UseTextOptions = True
		Me.Empresa.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Empresa.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.Empresa.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.Empresa.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.Empresa.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.Empresa.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.Empresa.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Empresa.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.Empresa.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.Empresa.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.Empresa.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.Empresa.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.Empresa.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.Empresa.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.Empresa.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.Empresa.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.Empresa.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Empresa.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Empresa.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.Empresa.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.Empresa.RightToLeft = System.Windows.Forms.RightToLeft.Yes
		Me.Empresa.Size = New System.Drawing.Size(73, 20)
		Me.Empresa.TabIndex = 193
		Me.Empresa.TabStop = False
		Me.Empresa.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.Empresa.Visible = False
		'
		'Ano
		'
		Me.Ano.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.Ano.EnterMoveNextControl = True
		Me.Ano.Location = New System.Drawing.Point(6, 239)
		Me.Ano.MinimumSize = New System.Drawing.Size(0, 20)
		Me.Ano.Name = "Ano"
		Me.Ano.P_Defecto = CType(0, Byte)
		Me.Ano.P_Edicion = 1
		Me.Ano.P_HgiNavegar = Nothing
		Me.Ano.P_Muestra = False
		Me.Ano.P_Tabla = Nothing
		Me.Ano.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.Ano.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Ano.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.Ano.Properties.Appearance.Options.UseBackColor = True
		Me.Ano.Properties.Appearance.Options.UseFont = True
		Me.Ano.Properties.Appearance.Options.UseForeColor = True
		Me.Ano.Properties.Appearance.Options.UseTextOptions = True
		Me.Ano.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Ano.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.Ano.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.Ano.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.Ano.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.Ano.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.Ano.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Ano.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.Ano.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.Ano.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.Ano.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.Ano.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.Ano.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.Ano.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.Ano.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.Ano.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.Ano.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Ano.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Ano.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.Ano.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.Ano.RightToLeft = System.Windows.Forms.RightToLeft.Yes
		Me.Ano.Size = New System.Drawing.Size(73, 20)
		Me.Ano.TabIndex = 195
		Me.Ano.TabStop = False
		Me.Ano.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.Ano.Visible = False
		'
		'Usuario
		'
		Me.Usuario.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.Usuario.EnterMoveNextControl = True
		Me.Usuario.Location = New System.Drawing.Point(7, 183)
		Me.Usuario.MinimumSize = New System.Drawing.Size(0, 20)
		Me.Usuario.Name = "Usuario"
		Me.Usuario.P_Defecto = CType(0, Byte)
		Me.Usuario.P_Edicion = 1
		Me.Usuario.P_HgiNavegar = Nothing
		Me.Usuario.P_Muestra = False
		Me.Usuario.P_Tabla = Nothing
		Me.Usuario.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.Usuario.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Usuario.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.Usuario.Properties.Appearance.Options.UseBackColor = True
		Me.Usuario.Properties.Appearance.Options.UseFont = True
		Me.Usuario.Properties.Appearance.Options.UseForeColor = True
		Me.Usuario.Properties.Appearance.Options.UseTextOptions = True
		Me.Usuario.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Usuario.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.Usuario.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.Usuario.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.Usuario.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.Usuario.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.Usuario.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Usuario.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.Usuario.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.Usuario.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.Usuario.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.Usuario.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.Usuario.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.Usuario.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.Usuario.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.Usuario.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.Usuario.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Usuario.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Usuario.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.Usuario.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.Usuario.RightToLeft = System.Windows.Forms.RightToLeft.Yes
		Me.Usuario.Size = New System.Drawing.Size(73, 20)
		Me.Usuario.TabIndex = 191
		Me.Usuario.TabStop = False
		Me.Usuario.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.Usuario.Visible = False
		'
		'Periodo
		'
		Me.Periodo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.Periodo.EnterMoveNextControl = True
		Me.Periodo.Location = New System.Drawing.Point(7, 267)
		Me.Periodo.MinimumSize = New System.Drawing.Size(0, 20)
		Me.Periodo.Name = "Periodo"
		Me.Periodo.P_Defecto = CType(0, Byte)
		Me.Periodo.P_Edicion = 1
		Me.Periodo.P_HgiNavegar = Nothing
		Me.Periodo.P_Muestra = False
		Me.Periodo.P_Tabla = Nothing
		Me.Periodo.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.Periodo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Periodo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.Periodo.Properties.Appearance.Options.UseBackColor = True
		Me.Periodo.Properties.Appearance.Options.UseFont = True
		Me.Periodo.Properties.Appearance.Options.UseForeColor = True
		Me.Periodo.Properties.Appearance.Options.UseTextOptions = True
		Me.Periodo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Periodo.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.Periodo.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.Periodo.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.Periodo.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.Periodo.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.Periodo.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Periodo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.Periodo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.Periodo.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.Periodo.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.Periodo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.Periodo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.Periodo.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.Periodo.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.Periodo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.Periodo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Periodo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Periodo.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.Periodo.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.Periodo.RightToLeft = System.Windows.Forms.RightToLeft.Yes
		Me.Periodo.Size = New System.Drawing.Size(73, 20)
		Me.Periodo.TabIndex = 197
		Me.Periodo.TabStop = False
		Me.Periodo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.Periodo.Visible = False
		'
		'XLblDocumentoPago
		'
		Me.XLblDocumentoPago.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.XLblDocumentoPago.Appearance.Options.UseFont = True
		Me.XLblDocumentoPago.Location = New System.Drawing.Point(771, 182)
		Me.XLblDocumentoPago.MinimumSize = New System.Drawing.Size(0, 20)
		Me.XLblDocumentoPago.Name = "XLblDocumentoPago"
		Me.XLblDocumentoPago.P_Defecto = CType(0, Byte)
		Me.XLblDocumentoPago.P_Edicion = 1
		Me.XLblDocumentoPago.Size = New System.Drawing.Size(45, 20)
		Me.XLblDocumentoPago.TabIndex = 147
		Me.XLblDocumentoPago.Text = "Doc Pago"
		Me.XLblDocumentoPago.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.XLblDocumentoPago.Visible = False
		'
		'XLblPago
		'
		Me.XLblPago.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.XLblPago.Appearance.Options.UseFont = True
		Me.XLblPago.Location = New System.Drawing.Point(786, 207)
		Me.XLblPago.MinimumSize = New System.Drawing.Size(0, 20)
		Me.XLblPago.Name = "XLblPago"
		Me.XLblPago.P_Defecto = CType(0, Byte)
		Me.XLblPago.P_Edicion = 1
		Me.XLblPago.Size = New System.Drawing.Size(24, 20)
		Me.XLblPago.TabIndex = 142
		Me.XLblPago.Text = "Pago"
		Me.XLblPago.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.XLblPago.Visible = False
		'
		'XLblCambio
		'
		Me.XLblCambio.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.XLblCambio.Appearance.Options.UseFont = True
		Me.XLblCambio.Location = New System.Drawing.Point(788, 230)
		Me.XLblCambio.MinimumSize = New System.Drawing.Size(0, 20)
		Me.XLblCambio.Name = "XLblCambio"
		Me.XLblCambio.P_Defecto = CType(0, Byte)
		Me.XLblCambio.P_Edicion = 1
		Me.XLblCambio.Size = New System.Drawing.Size(35, 20)
		Me.XLblCambio.TabIndex = 144
		Me.XLblCambio.Text = "Cambio"
		Me.XLblCambio.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.XLblCambio.Visible = False
		'
		'DgrCuotas
		'
		Me.DgrCuotas.Adicionar = True
		Me.DgrCuotas.Anchor = System.Windows.Forms.AnchorStyles.None
		Me.DgrCuotas.AutoGuardar = False
		Me.DgrCuotas.CamposAnt = True
		Me.DgrCuotas.Defecto = True
		Me.DgrCuotas.DesactivarEvento = False
		Me.DgrCuotas.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrCuotas.Location = New System.Drawing.Point(112, -298)
		Me.DgrCuotas.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrCuotas.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrCuotas.MuestraGrupo = False
		Me.DgrCuotas.MuestraTitulo = False
		Me.DgrCuotas.Name = "DgrCuotas"
		Me.DgrCuotas.P_Edicion = 1
		Me.DgrCuotas.Size = New System.Drawing.Size(201, 125)
		Me.DgrCuotas.SoloLectura = False
		Me.DgrCuotas.SoloLecturaW = False
		Me.DgrCuotas.TabIndex = 177
		Me.DgrCuotas.TeclaMaestro = True
		Me.DgrCuotas.Titulo = Nothing
		Me.DgrCuotas.ValidaCeros = True
		'
		'ChkRecalculaCuotas
		'
		Me.ChkRecalculaCuotas.DeshabilitaM = True
		Me.ChkRecalculaCuotas.Location = New System.Drawing.Point(676, 145)
		Me.ChkRecalculaCuotas.Name = "ChkRecalculaCuotas"
		Me.ChkRecalculaCuotas.P_Edicion = 1
		Me.ChkRecalculaCuotas.Properties.AutoHeight = False
		Me.ChkRecalculaCuotas.Properties.AutoWidth = True
		Me.ChkRecalculaCuotas.Properties.Caption = "Recalcula Cuotas"
		Me.ChkRecalculaCuotas.Size = New System.Drawing.Size(104, 19)
		Me.ChkRecalculaCuotas.TabIndex = 35
		Me.ChkRecalculaCuotas.Visible = False
		'
		'PanelDetalle
		'
		Me.PanelDetalle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelDetalle.Controls.Add(Me.DgrDetalle)
		Me.PanelDetalle.Controls.Add(Me.DgrDetCasos)
		Me.PanelDetalle.Controls.Add(Me.FechaVencePuntos)
		Me.PanelDetalle.Controls.Add(Me.xTxtCambio)
		Me.PanelDetalle.Controls.Add(Me.TxtPago)
		Me.PanelDetalle.Controls.Add(Me.ChkRecalculaCuotas)
		Me.PanelDetalle.Controls.Add(Me.ChkInteres)
		Me.PanelDetalle.Controls.Add(Me.DgrCuotas)
		Me.PanelDetalle.Controls.Add(Me.XLblCambio)
		Me.PanelDetalle.Controls.Add(Me.XLblPago)
		Me.PanelDetalle.Controls.Add(Me.XLblDocumentoPago)
		Me.PanelDetalle.Controls.Add(Me.Periodo)
		Me.PanelDetalle.Controls.Add(Me.Usuario)
		Me.PanelDetalle.Controls.Add(Me.Ano)
		Me.PanelDetalle.Controls.Add(Me.Empresa)
		Me.PanelDetalle.Controls.Add(Me.XTxtDocumentoPago)
		Me.PanelDetalle.Dock = System.Windows.Forms.DockStyle.Fill
		Me.PanelDetalle.Location = New System.Drawing.Point(0, 257)
		Me.PanelDetalle.Name = "PanelDetalle"
		Me.PanelDetalle.Size = New System.Drawing.Size(1133, 333)
		Me.PanelDetalle.TabIndex = 31
		'
		'DgrDetalle
		'
		Me.DgrDetalle.Adicionar = True
		Me.DgrDetalle.Anchor = System.Windows.Forms.AnchorStyles.None
		Me.DgrDetalle.AutoGuardar = False
		Me.DgrDetalle.CamposAnt = True
		Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrDetalle.Defecto = True
		Me.DgrDetalle.DesactivarEvento = False
		Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrDetalle.Location = New System.Drawing.Point(145, 22)
		Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrDetalle.MuestraGrupo = False
		Me.DgrDetalle.MuestraTitulo = False
		Me.DgrDetalle.Name = "DgrDetalle"
		Me.DgrDetalle.P_Edicion = 1
		Me.DgrDetalle.Size = New System.Drawing.Size(366, 157)
		Me.DgrDetalle.SoloLectura = False
		Me.DgrDetalle.SoloLecturaW = False
		Me.DgrDetalle.TabIndex = 53
		Me.DgrDetalle.TeclaMaestro = False
		Me.DgrDetalle.Titulo = Nothing
		Me.DgrDetalle.ValidaCeros = True
		'
		'FechaVencePuntos
		'
		Me.FechaVencePuntos.EditValue = Nothing
		Me.FechaVencePuntos.EnterMoveNextControl = True
		Me.FechaVencePuntos.Location = New System.Drawing.Point(3, 293)
		Me.FechaVencePuntos.MinimumSize = New System.Drawing.Size(75, 20)
		Me.FechaVencePuntos.Name = "FechaVencePuntos"
		Me.FechaVencePuntos.P_Defecto = CType(1, Byte)
		Me.FechaVencePuntos.P_HgiNavegar = Nothing
		Me.FechaVencePuntos.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
		Me.FechaVencePuntos.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.FechaVencePuntos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.FechaVencePuntos.Properties.Appearance.Options.UseBackColor = True
		Me.FechaVencePuntos.Properties.Appearance.Options.UseFont = True
		Me.FechaVencePuntos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.FechaVencePuntos.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.FechaVencePuntos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.FechaVencePuntos.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.FechaVencePuntos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.FechaVencePuntos.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.FechaVencePuntos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.FechaVencePuntos.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.FechaVencePuntos.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.FechaVencePuntos.Properties.NullValuePrompt = "Null"
		Me.FechaVencePuntos.Size = New System.Drawing.Size(91, 20)
		Me.FechaVencePuntos.TabIndex = 201
		Me.FechaVencePuntos.Visible = False
		'
		'xTxtCambio
		'
		Me.xTxtCambio.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.xTxtCambio.Enabled = False
		Me.xTxtCambio.EnterMoveNextControl = True
		Me.xTxtCambio.Location = New System.Drawing.Point(829, 227)
		Me.xTxtCambio.MinimumSize = New System.Drawing.Size(0, 20)
		Me.xTxtCambio.Name = "xTxtCambio"
		Me.xTxtCambio.P_Defecto = CType(1, Byte)
		Me.xTxtCambio.P_Edicion = 1
		Me.xTxtCambio.P_HgiNavegar = Nothing
		Me.xTxtCambio.P_Muestra = False
		Me.xTxtCambio.P_Tabla = Nothing
		Me.xTxtCambio.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.xTxtCambio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.xTxtCambio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.xTxtCambio.Properties.Appearance.Options.UseBackColor = True
		Me.xTxtCambio.Properties.Appearance.Options.UseFont = True
		Me.xTxtCambio.Properties.Appearance.Options.UseForeColor = True
		Me.xTxtCambio.Properties.Appearance.Options.UseTextOptions = True
		Me.xTxtCambio.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.xTxtCambio.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.xTxtCambio.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.xTxtCambio.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.xTxtCambio.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.xTxtCambio.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.xTxtCambio.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.xTxtCambio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.xTxtCambio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.xTxtCambio.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.xTxtCambio.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.xTxtCambio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.xTxtCambio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.xTxtCambio.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.xTxtCambio.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.xTxtCambio.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.xTxtCambio.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.xTxtCambio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.xTxtCambio.Properties.Mask.EditMask = "n0"
		Me.xTxtCambio.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.xTxtCambio.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.xTxtCambio.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.xTxtCambio.Size = New System.Drawing.Size(95, 20)
		Me.xTxtCambio.TabIndex = 200
		Me.xTxtCambio.TipoDato = FworkHgi.HgiText.TipoDatos.Precio
		Me.xTxtCambio.Visible = False
		'
		'TxtPago
		'
		Me.TxtPago.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPago.Enabled = False
		Me.TxtPago.EnterMoveNextControl = True
		Me.TxtPago.Location = New System.Drawing.Point(829, 204)
		Me.TxtPago.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtPago.Name = "TxtPago"
		Me.TxtPago.P_Defecto = CType(1, Byte)
		Me.TxtPago.P_Edicion = 1
		Me.TxtPago.P_HgiNavegar = Nothing
		Me.TxtPago.P_Muestra = False
		Me.TxtPago.P_Tabla = Nothing
		Me.TxtPago.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtPago.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtPago.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtPago.Properties.Appearance.Options.UseBackColor = True
		Me.TxtPago.Properties.Appearance.Options.UseFont = True
		Me.TxtPago.Properties.Appearance.Options.UseForeColor = True
		Me.TxtPago.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPago.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtPago.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtPago.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtPago.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtPago.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtPago.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtPago.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtPago.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtPago.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtPago.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtPago.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtPago.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtPago.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtPago.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtPago.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtPago.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPago.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtPago.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtPago.Properties.Mask.EditMask = "n0"
		Me.TxtPago.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtPago.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtPago.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtPago.Size = New System.Drawing.Size(95, 20)
		Me.TxtPago.TabIndex = 199
		Me.TxtPago.TipoDato = FworkHgi.HgiText.TipoDatos.Precio
		Me.TxtPago.Visible = False
		'
		'DxErrorProvider
		'
		Me.DxErrorProvider.ContainerControl = Me
		'
		'OpenFileDialog1
		'
		Me.OpenFileDialog1.FileName = "OpenFileDialog1"
		'
		'ContextMenuStrip1
		'
		Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
		Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SaldosPorBodegaToolStripMenuItem})
		Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
		Me.ContextMenuStrip1.Size = New System.Drawing.Size(173, 26)
		'
		'SaldosPorBodegaToolStripMenuItem
		'
		Me.SaldosPorBodegaToolStripMenuItem.Name = "SaldosPorBodegaToolStripMenuItem"
		Me.SaldosPorBodegaToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
		Me.SaldosPorBodegaToolStripMenuItem.Text = "Saldos por Bodega"
		'
		'ContextMenuStrip2
		'
		Me.ContextMenuStrip2.ImageScalingSize = New System.Drawing.Size(20, 20)
		Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerDocumentoToolStripMenuItem})
		Me.ContextMenuStrip2.Name = "ContextMenuStrip1"
		Me.ContextMenuStrip2.Size = New System.Drawing.Size(157, 26)
		'
		'VerDocumentoToolStripMenuItem
		'
		Me.VerDocumentoToolStripMenuItem.Name = "VerDocumentoToolStripMenuItem"
		Me.VerDocumentoToolStripMenuItem.Size = New System.Drawing.Size(156, 22)
		Me.VerDocumentoToolStripMenuItem.Text = "Ver Documento"
		'
		'TxtCantidadProd
		'
		Me.TxtCantidadProd.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCantidadProd.EnterMoveNextControl = True
		Me.TxtCantidadProd.Location = New System.Drawing.Point(86, 59)
		Me.TxtCantidadProd.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtCantidadProd.Name = "TxtCantidadProd"
		Me.TxtCantidadProd.P_Defecto = CType(1, Byte)
		Me.TxtCantidadProd.P_Edicion = 1
		Me.TxtCantidadProd.P_HgiNavegar = Nothing
		Me.TxtCantidadProd.P_Muestra = False
		Me.TxtCantidadProd.P_Tabla = Nothing
		Me.TxtCantidadProd.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtCantidadProd.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtCantidadProd.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtCantidadProd.Properties.Appearance.Options.UseBackColor = True
		Me.TxtCantidadProd.Properties.Appearance.Options.UseFont = True
		Me.TxtCantidadProd.Properties.Appearance.Options.UseForeColor = True
		Me.TxtCantidadProd.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCantidadProd.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCantidadProd.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtCantidadProd.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtCantidadProd.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtCantidadProd.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtCantidadProd.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtCantidadProd.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtCantidadProd.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtCantidadProd.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCantidadProd.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCantidadProd.Properties.Mask.EditMask = "d"
		Me.TxtCantidadProd.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtCantidadProd.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtCantidadProd.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtCantidadProd.Size = New System.Drawing.Size(79, 20)
		Me.TxtCantidadProd.TabIndex = 66
		Me.TxtCantidadProd.TipoDato = FworkHgi.HgiText.TipoDatos.Cantidad
		'
		'LblBaseProd
		'
		Me.LblBaseProd.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblBaseProd.Appearance.Options.UseFont = True
		Me.LblBaseProd.Location = New System.Drawing.Point(15, 81)
		Me.LblBaseProd.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblBaseProd.Name = "LblBaseProd"
		Me.LblBaseProd.P_Defecto = CType(0, Byte)
		Me.LblBaseProd.P_Edicion = 1
		Me.LblBaseProd.Size = New System.Drawing.Size(23, 20)
		Me.LblBaseProd.TabIndex = 67
		Me.LblBaseProd.Text = "Base"
		Me.LblBaseProd.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblCantidadProd
		'
		Me.LblCantidadProd.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblCantidadProd.Appearance.Options.UseFont = True
		Me.LblCantidadProd.Location = New System.Drawing.Point(15, 59)
		Me.LblCantidadProd.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblCantidadProd.Name = "LblCantidadProd"
		Me.LblCantidadProd.P_Defecto = CType(0, Byte)
		Me.LblCantidadProd.P_Edicion = 1
		Me.LblCantidadProd.Size = New System.Drawing.Size(43, 20)
		Me.LblCantidadProd.TabIndex = 65
		Me.LblCantidadProd.Text = "Cantidad"
		Me.LblCantidadProd.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtBaseProd
		'
		Me.TxtBaseProd.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtBaseProd.EnterMoveNextControl = True
		Me.TxtBaseProd.Location = New System.Drawing.Point(86, 81)
		Me.TxtBaseProd.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtBaseProd.Name = "TxtBaseProd"
		Me.TxtBaseProd.P_Defecto = CType(1, Byte)
		Me.TxtBaseProd.P_Edicion = 1
		Me.TxtBaseProd.P_HgiNavegar = Nothing
		Me.TxtBaseProd.P_Muestra = False
		Me.TxtBaseProd.P_Tabla = Nothing
		Me.TxtBaseProd.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtBaseProd.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtBaseProd.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtBaseProd.Properties.Appearance.Options.UseBackColor = True
		Me.TxtBaseProd.Properties.Appearance.Options.UseFont = True
		Me.TxtBaseProd.Properties.Appearance.Options.UseForeColor = True
		Me.TxtBaseProd.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtBaseProd.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtBaseProd.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtBaseProd.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtBaseProd.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtBaseProd.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtBaseProd.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtBaseProd.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtBaseProd.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtBaseProd.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtBaseProd.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtBaseProd.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtBaseProd.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtBaseProd.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtBaseProd.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtBaseProd.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtBaseProd.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtBaseProd.Properties.Mask.EditMask = "d"
		Me.TxtBaseProd.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtBaseProd.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtBaseProd.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtBaseProd.Size = New System.Drawing.Size(79, 20)
		Me.TxtBaseProd.TabIndex = 68
		Me.TxtBaseProd.TipoDato = FworkHgi.HgiText.TipoDatos.Cantidad
		'
		'TblLoteP
		'
		Me.TblLoteP._EsConsulta = False
		Me.TblLoteP._EsGrid = False
		Me.TblLoteP._EsPersonaliza = False
		Me.TblLoteP._EsTactil = False
		Me.TblLoteP.BackColor = System.Drawing.Color.Transparent
		Me.TblLoteP.CampoClave1 = Nothing
		Me.TblLoteP.CampoDes = Nothing
		Me.TblLoteP.Location = New System.Drawing.Point(14, 37)
		Me.TblLoteP.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblLoteP.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblLoteP.Name = "TblLoteP"
		Me.TblLoteP.P_Edicion = 1
		Me.TblLoteP.P_STT = Nothing
		Me.TblLoteP.P_Tooltip = Nothing
		Me.TblLoteP.PReadOnly = False
		Me.TblLoteP.Size = New System.Drawing.Size(292, 20)
		Me.TblLoteP.TabIndex = 64
		Me.TblLoteP.Tabla = "QryLotes"
		Me.TblLoteP.Tag = ""
		Me.TblLoteP.titulo = "&Lote"
		'
		'LblCostoProd
		'
		Me.LblCostoProd.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblCostoProd.Appearance.Options.UseFont = True
		Me.LblCostoProd.Location = New System.Drawing.Point(15, 103)
		Me.LblCostoProd.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblCostoProd.Name = "LblCostoProd"
		Me.LblCostoProd.P_Defecto = CType(0, Byte)
		Me.LblCostoProd.P_Edicion = 1
		Me.LblCostoProd.Size = New System.Drawing.Size(28, 20)
		Me.LblCostoProd.TabIndex = 69
		Me.LblCostoProd.Text = "Costo"
		Me.LblCostoProd.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CmdProductoP
		'
		Me.CmdProductoP.DeshabilitaM = True
		Me.CmdProductoP.Enabled = False
		Me.CmdProductoP.Location = New System.Drawing.Point(310, 15)
		Me.CmdProductoP.Name = "CmdProductoP"
		Me.CmdProductoP.Oculta = False
		Me.CmdProductoP.P_Edicion = 1
		Me.CmdProductoP.Size = New System.Drawing.Size(34, 23)
		Me.CmdProductoP.TabIndex = 63
		Me.CmdProductoP.TabStop = False
		Me.CmdProductoP.Text = "..."
		Me.CmdProductoP.Visible = False
		'
		'TxtCostoProd
		'
		Me.TxtCostoProd.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCostoProd.EnterMoveNextControl = True
		Me.TxtCostoProd.Location = New System.Drawing.Point(86, 103)
		Me.TxtCostoProd.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtCostoProd.Name = "TxtCostoProd"
		Me.TxtCostoProd.P_Defecto = CType(0, Byte)
		Me.TxtCostoProd.P_Edicion = 3
		Me.TxtCostoProd.P_HgiNavegar = Nothing
		Me.TxtCostoProd.P_Muestra = False
		Me.TxtCostoProd.P_Tabla = Nothing
		Me.TxtCostoProd.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtCostoProd.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtCostoProd.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtCostoProd.Properties.Appearance.Options.UseBackColor = True
		Me.TxtCostoProd.Properties.Appearance.Options.UseFont = True
		Me.TxtCostoProd.Properties.Appearance.Options.UseForeColor = True
		Me.TxtCostoProd.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCostoProd.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCostoProd.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtCostoProd.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtCostoProd.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtCostoProd.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtCostoProd.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtCostoProd.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtCostoProd.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtCostoProd.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtCostoProd.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtCostoProd.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtCostoProd.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtCostoProd.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtCostoProd.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCostoProd.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCostoProd.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCostoProd.Properties.Mask.EditMask = "d"
		Me.TxtCostoProd.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtCostoProd.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtCostoProd.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtCostoProd.Size = New System.Drawing.Size(79, 20)
		Me.TxtCostoProd.TabIndex = 70
		Me.TxtCostoProd.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TblProductoP
		'
		Me.TblProductoP._EsConsulta = False
		Me.TblProductoP._EsGrid = False
		Me.TblProductoP._EsPersonaliza = False
		Me.TblProductoP._EsTactil = False
		Me.TblProductoP.BackColor = System.Drawing.Color.Transparent
		Me.TblProductoP.CampoClave1 = Nothing
		Me.TblProductoP.CampoDes = Nothing
		Me.TblProductoP.Location = New System.Drawing.Point(14, 15)
		Me.TblProductoP.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblProductoP.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblProductoP.Name = "TblProductoP"
		Me.TblProductoP.P_Edicion = 1
		Me.TblProductoP.P_STT = Nothing
		Me.TblProductoP.P_Tooltip = Nothing
		Me.TblProductoP.PReadOnly = False
		Me.TblProductoP.Size = New System.Drawing.Size(292, 20)
		Me.TblProductoP.TabIndex = 62
		Me.TblProductoP.Tabla = "TblProductos"
		Me.TblProductoP.titulo = "&ProductoP"
		'
		'FrmDocumentos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(1181, 715)
		Me.Controls.Add(Me.PanelDetalle)
		Me.Controls.Add(Me.PanelEncabezado)
		Me.Controls.Add(Me.PanelTotal)
		Me.Controls.Add(Me.PanelBotones)
		Me.Controls.Add(Me.PanelDocumento)
		Me.Controls.Add(Me.PanelTitulo)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmDocumentos"
		Me.Opacity = 0R
		Me.Text = "Documentos"
		Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
		CType(Me.Observaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtIva.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValorPar1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtSubTotal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TabEncabezado1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.TabEncabezado1.ResumeLayout(False)
		Me.Datos1A.ResumeLayout(False)
		Me.Datos1A.PerformLayout()
		CType(Me.TxtPeriodoCartera.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtAnoCartera.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtPorDescuento1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTransRef.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DocRef1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboPedido.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatVence.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatVence.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkCartera.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtPlazo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkIvaIncluido.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Datos2A.ResumeLayout(False)
		Me.Datos2A.PerformLayout()
		CType(Me.DgrDescuento, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboIntervaloCuotas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtCuotas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha1.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtCampo1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtReferencia3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtReferencia2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha4.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtReferencia1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha3.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha2.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Datos3.ResumeLayout(False)
		Me.Datos3.PerformLayout()
		Me.GbLiqCostos.ResumeLayout(False)
		Me.GbLiqCostos.PerformLayout()
		CType(Me.TxtTrCostos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtDocCostos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.TbImagenes.ResumeLayout(False)
		CType(Me.DgrImagenes, System.ComponentModel.ISupportInitialize).EndInit()
		Me.TbCasos.ResumeLayout(False)
		Me.TbCasos.PerformLayout()
		Me.Group2Casos.ResumeLayout(False)
		Me.Group2Casos.PerformLayout()
		CType(Me.Detalle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Group1Casos.ResumeLayout(False)
		Me.Group1Casos.PerformLayout()
		CType(Me.CboEnvio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.TbPagos.ResumeLayout(False)
		CType(Me.DgrPagos, System.ComponentModel.ISupportInitialize).EndInit()
		Me.TbAnexos.ResumeLayout(False)
		CType(Me.DgrAnexos, System.ComponentModel.ISupportInitialize).EndInit()
		Me.TbExtenciones.ResumeLayout(False)
		CType(Me.DgrExtensiones, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DgrDetCasos, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkInteres.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelDocumento.ResumeLayout(False)
		Me.PanelDocumento.PerformLayout()
		CType(Me.ChkExcentoIVa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelTotal, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelTotal.ResumeLayout(False)
		Me.PanelTotal.PerformLayout()
		CType(Me.TxtTasa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtIntereses.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtCostoAgregado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValorPar4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValorPar3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValorPar2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelTotales1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelTotales1.ResumeLayout(False)
		Me.PanelTotales1.PerformLayout()
		CType(Me.TxtFletes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RgTotalesManual.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtRetCree.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtImpuesto1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtPuntos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValor1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtRetIva.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtDescuentoFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtNeto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtRetIca.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtRetFte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GroupCasos.ResumeLayout(False)
		Me.GroupCasos.PerformLayout()
		CType(Me.TxtSintoma.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Solucion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelBotones.ResumeLayout(False)
		CType(Me.PanelEncabezado, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelEncabezado.ResumeLayout(False)
		CType(Me.XTxtDocumentoPago.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Empresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Ano.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Usuario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Periodo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DgrCuotas, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkRecalculaCuotas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelDetalle.ResumeLayout(False)
		Me.PanelDetalle.PerformLayout()
		CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.FechaVencePuntos.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.FechaVencePuntos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.xTxtCambio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtPago.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DxErrorProvider, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ContextMenuStrip1.ResumeLayout(False)
		Me.ContextMenuStrip2.ResumeLayout(False)
		CType(Me.TxtCantidadProd.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtBaseProd.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtCostoProd.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Friend WithEvents TblTransaccion As HgiComboTabla
    Friend WithEvents TxtDocumento As FworkHgi.HgiText
    Friend WithEvents TabEncabezado1 As FworkHgi.HgiTab
    Friend WithEvents Datos1A As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TblVendedor As FworkHgi.HgiComboTabla
    Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
    Friend WithEvents Datos2A As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TxtSubTotal As FworkHgi.HgiText
    Friend WithEvents TblBodega As FworkHgi.HgiComboTabla
    Friend WithEvents LblPorDescuento As FworkHgi.HgiLabel
    Friend WithEvents LblDocRef As FworkHgi.HgiLabel
    Friend WithEvents LblPedido As FworkHgi.HgiLabel
    Friend WithEvents LblDescuento As FworkHgi.HgiLabel
    Friend WithEvents TxtDescuento As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents ChkIvaIncluido As FworkHgi.HgiCheck
    Friend WithEvents LblPlazo As FworkHgi.HgiLabel
    Friend WithEvents TxtPlazo As FworkHgi.HgiText
    Friend WithEvents LblVence As FworkHgi.HgiLabel
    Friend WithEvents LblFecha As FworkHgi.HgiLabel
    Friend WithEvents CmdPago As FworkHgi.HgiBoton
    Friend WithEvents CmdAjustar As FworkHgi.HgiBoton
    Friend WithEvents ChkCartera As FworkHgi.HgiCheck
    Friend WithEvents LblCampo1 As FworkHgi.HgiLabel
    Friend WithEvents LblValorPar1 As FworkHgi.HgiLabel
    Friend WithEvents TxtValorPar1 As FworkHgi.HgiText
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents TxtTotal As FworkHgi.HgiText
    Friend WithEvents LblIva As FworkHgi.HgiLabel
    Friend WithEvents TxtIva As FworkHgi.HgiText
    Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
    Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
    Friend WithEvents DatVence As FworkHgi.HgiFecha
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents Observaciones As FworkHgi.HgiMemoText
    Friend WithEvents CmdEliminar As FworkHgi.HgiBoton
    Friend WithEvents PanelTitulo As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelDocumento As DevExpress.XtraEditors.PanelControl
    Friend WithEvents HgiLabel12 As FworkHgi.HgiLabel
    Friend WithEvents PanelTotal As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelBotones As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelEncabezado As DevExpress.XtraEditors.PanelControl
    Friend WithEvents CmdAnular As FworkHgi.HgiBoton
    Friend WithEvents CmdImprimirLote As FworkHgi.HgiBoton
    Friend WithEvents PanelTotales1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents TblReferencia As FworkHgi.HgiComboTabla
    Friend WithEvents TblTerceroAux As FworkHgi.HgiComboTabla
    Friend WithEvents CmdCalcular As FworkHgi.HgiBoton
    Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblSucursal As FworkHgi.HgiComboTabla
    Friend WithEvents LblFecha4 As FworkHgi.HgiLabel
    Friend WithEvents LblFecha3 As FworkHgi.HgiLabel
    Friend WithEvents LblFecha2 As FworkHgi.HgiLabel
    Friend WithEvents LblFecha1 As FworkHgi.HgiLabel
	Friend WithEvents TblTransportador As FworkHgi.HgiComboTabla
	Friend WithEvents TblMoneda As FworkHgi.HgiComboTabla
	Friend WithEvents LblReferencia3 As FworkHgi.HgiLabel
	Friend WithEvents LblReferencia2 As FworkHgi.HgiLabel
	Friend WithEvents LblReferencia1 As FworkHgi.HgiLabel
	Friend WithEvents TxtNeto As FworkHgi.HgiText
	Friend WithEvents TxtRetIca As FworkHgi.HgiText
	Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel9 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
	Friend WithEvents TxtRetFte As FworkHgi.HgiText
	Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
	Friend WithEvents TblClase As FworkHgi.HgiComboTabla
	Friend WithEvents DocRef1 As FworkHgi.HgiText
	Friend WithEvents TxtTransRef As FworkHgi.HgiText
	Friend WithEvents TxtPorDescuento1 As FworkHgi.HgiText
	Friend WithEvents DatFecha4 As FworkHgi.HgiFecha
	Friend WithEvents DatFecha3 As FworkHgi.HgiFecha
	Friend WithEvents DatFecha2 As FworkHgi.HgiFecha
	Friend WithEvents TxtReferencia1 As FworkHgi.HgiText
	Friend WithEvents TxtCampo1 As FworkHgi.HgiText
	Friend WithEvents TxtReferencia3 As FworkHgi.HgiText
	Friend WithEvents TxtReferencia2 As FworkHgi.HgiText
	Friend WithEvents DatFecha1 As FworkHgi.HgiFecha
	Friend WithEvents TblTipoEvento As FworkHgi.HgiComboTabla
	Friend WithEvents ChkInteres As FworkHgi.HgiCheck
	Friend WithEvents TxtCuotas As FworkHgi.HgiText
	Friend WithEvents LblCuotas1 As FworkHgi.HgiLabel
	Friend WithEvents LblExistencia As FworkHgi.HgiLabel
	Friend WithEvents TxtDescuentoFin As FworkHgi.HgiText
	Friend WithEvents LblDescuentoFin As FworkHgi.HgiLabel
	Friend WithEvents LblCostoAgregado As FworkHgi.HgiLabel
	Friend WithEvents TxtValorPar4 As FworkHgi.HgiText
	Friend WithEvents LblValorPar4 As FworkHgi.HgiLabel
	Friend WithEvents TxtValorPar3 As FworkHgi.HgiText
	Friend WithEvents LblValorPar3 As FworkHgi.HgiLabel
	Friend WithEvents TxtValorPar2 As FworkHgi.HgiText
	Friend WithEvents LblValorPar2 As FworkHgi.HgiLabel
	Friend WithEvents XTxtDocumentoPago As FworkHgi.HgiText
	Friend WithEvents Empresa As FworkHgi.HgiText
	Friend WithEvents Ano As FworkHgi.HgiText
	Friend WithEvents Usuario As FworkHgi.HgiText
	Friend WithEvents Periodo As FworkHgi.HgiText
	Friend WithEvents XLblDocumentoPago As FworkHgi.HgiLabel
	Friend WithEvents TxtFletes As FworkHgi.HgiText
	Friend WithEvents XLblPago As FworkHgi.HgiLabel
	Friend WithEvents XLblCambio As FworkHgi.HgiLabel
	Friend WithEvents DgrCuotas As FworkHgi.HgiGrid
	Friend WithEvents ChkRecalculaCuotas As FworkHgi.HgiCheck
	Friend WithEvents DxErrorProvider As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
	Friend WithEvents TxtCostoAgregado As FworkHgi.HgiText
	Friend WithEvents TxtPago As FworkHgi.HgiText
	Friend WithEvents xTxtCambio As FworkHgi.HgiText
	Friend WithEvents TxtIntereses As FworkHgi.HgiText
	Friend WithEvents LblIntereses As FworkHgi.HgiLabel
	Friend WithEvents TxtValor1 As FworkHgi.HgiText
	Friend WithEvents TxtRetIva As FworkHgi.HgiText
	Friend WithEvents CmdResumen As FworkHgi.HgiBoton
	Friend WithEvents TblDependencia1 As FworkHgi.HgiComboTabla
	Friend WithEvents LblFletes As FworkHgi.HgiLabel
	Friend WithEvents CmdGestion As FworkHgi.HgiBoton
	Friend WithEvents LblDato1A As FworkHgi.HgiLabel
	Friend WithEvents LblDato3a As FworkHgi.HgiLabel
	Friend WithEvents TblLocal As FworkHgi.HgiComboTabla
	Friend WithEvents LblNumDoc As FworkHgi.HgiLabel
	Friend WithEvents CmdImportar As FworkHgi.HgiBoton
	Friend WithEvents CboIntervaloCuotas As FworkHgi.HgiComboMultiple
	Friend WithEvents LblIntervaloCuotas As FworkHgi.HgiLabel
	Friend WithEvents LblPuntos As FworkHgi.HgiLabel
	Friend WithEvents TxtPuntos As FworkHgi.HgiText
	Friend WithEvents LblDato2A As FworkHgi.HgiLabel
	Friend WithEvents LblDato4a As FworkHgi.HgiLabel
	Friend WithEvents LblImpuesto1 As FworkHgi.HgiLabel
	Friend WithEvents TxtImpuesto1 As FworkHgi.HgiText
	Friend WithEvents TxtRetCree As FworkHgi.HgiText
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents LbLTituloTransaccion As FworkHgi.HgiLabel
	Friend WithEvents LblTexto1 As FworkHgi.HgiLabel
	Friend WithEvents Datos3 As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents TxtTasa As FworkHgi.HgiText
	Friend WithEvents lblTasa As FworkHgi.HgiLabel
	Friend WithEvents TbImagenes As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
	Friend WithEvents TbCasos As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents Group1Casos As System.Windows.Forms.GroupBox
	Friend WithEvents TblTipoC As FworkHgi.HgiComboTabla
	Friend WithEvents TblNivelC As FworkHgi.HgiComboTabla
	Friend WithEvents TblEstadoC As FworkHgi.HgiComboTabla
	Friend WithEvents Group2Casos As System.Windows.Forms.GroupBox
	Friend WithEvents CmdActualizaCaso As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents Detalle As FworkHgi.HgiMemoText
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents TblActividad As FworkHgi.HgiComboTabla
	Friend WithEvents CmdActualizar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents CmdNuevo As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents DgrDetCasos As FworkHgi.HgiGrid
	Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
	Friend WithEvents CboEnvio As FworkHgi.HgiComboMultiple
	Friend WithEvents TblParametro1 As FworkHgi.HgiComboTabla
	Friend WithEvents HgiImagenes As FworkHgi.CtrHgiImagen
	Friend WithEvents btnMostrar As FworkHgi.HgiBoton
	Friend WithEvents LblNumCaso As FworkHgi.HgiLabel
	Friend WithEvents TbPagos As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents DgrPagos As FworkHgi.HgiGrid
	Friend WithEvents FechaVencePuntos As FworkHgi.HgiFecha
	Friend WithEvents TblBodegaD As FworkHgi.HgiComboTabla
	Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
	Friend WithEvents SaldosPorBodegaToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
	Friend WithEvents DgrDescuento As FworkHgi.HgiGrid
	Public WithEvents PanelDetalle As DevExpress.XtraEditors.PanelControl
	Public WithEvents RgTotalesManual As FworkHgi.HgiRadioGrupo
	Friend WithEvents TxtPeriodoCartera As FworkHgi.HgiText
	Friend WithEvents LblAnoCartera As FworkHgi.HgiLabel
	Friend WithEvents TxtAnoCartera As FworkHgi.HgiText
	Friend WithEvents LblPeriodoCartera As FworkHgi.HgiLabel
	Friend WithEvents GroupCasos As System.Windows.Forms.GroupBox
	Friend WithEvents HgiLabel14 As FworkHgi.HgiLabel
	Friend WithEvents TxtSintoma As FworkHgi.HgiMemoText
	Friend WithEvents HgiLabel15 As FworkHgi.HgiLabel
	Friend WithEvents Solucion As FworkHgi.HgiMemoText
	Friend WithEvents CboPedido As FworkHgi.HgiCombo
	Public WithEvents DgrDetalle As FworkHgi.HgiGrid
	Friend WithEvents ContextMenuStrip2 As System.Windows.Forms.ContextMenuStrip
	Friend WithEvents VerDocumentoToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
	Friend WithEvents CmdCasos As FworkHgi.HgiBoton
	Friend WithEvents BtnListaChequeo As FworkHgi.HgiBoton
	Public WithEvents DgrImagenes As FworkHgi.HgiGrid
	Friend WithEvents BtnRecibir As FworkHgi.HgiBoton
	Friend WithEvents BtnTrasladar As FworkHgi.HgiBoton
	Friend WithEvents BtnTerminar As HgiBoton
	Friend WithEvents TblEnviar As HgiComboTabla
	Friend WithEvents TbAnexos As DevExpress.XtraTab.XtraTabPage
	Public WithEvents DgrAnexos As HgiGrid
	Friend WithEvents TxtConceptosDIAN As HgiComboTabla
	Friend WithEvents TblFDePagoDian As HgiComboTabla
	Friend WithEvents TblConceptoDocAdicional As HgiComboTabla
	Friend WithEvents CmdDIAN As HgiBoton
	Friend WithEvents LblAnulado As HgiLabel
	Friend WithEvents ChkExcentoIVa As HgiCheck
	Friend WithEvents TbExtenciones As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents BtnImportarExtenciones As HgiBoton
	Public WithEvents DgrExtensiones As HgiGrid
	Friend WithEvents TblDependencia2 As HgiComboTabla
	Friend WithEvents BtnConvertirDoc As HgiBoton
	Friend WithEvents GbLiqCostos As HgiGroup
	Friend WithEvents HgiLabel13 As HgiLabel
	Friend WithEvents HgiLabel11 As HgiLabel
	Friend WithEvents TxtTrCostos As HgiText
	Friend WithEvents TxtDocCostos As HgiText
	Friend WithEvents TblProductoP As HgiComboTabla
	Friend WithEvents TxtCostoProd As HgiText
	Friend WithEvents CmdProductoP As HgiBoton
	Friend WithEvents LblCostoProd As HgiLabel
	Friend WithEvents TxtCantidadProd As HgiText
	Friend WithEvents TblLoteP As HgiComboTabla
	Friend WithEvents LblBaseProd As HgiLabel
	Friend WithEvents TxtBaseProd As HgiText
	Friend WithEvents LblCantidadProd As HgiLabel
End Class
