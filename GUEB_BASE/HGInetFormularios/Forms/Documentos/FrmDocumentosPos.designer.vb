<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDocumentosPos
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDocumentosPos))
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Me.Panel1 = New DevExpress.XtraEditors.PanelControl()
		Me.HgiLabel14 = New FworkHgi.HgiLabel()
		Me.LblUsuario = New FworkHgi.HgiLabel()
		Me.LblCaja = New FworkHgi.HgiLabel()
		Me.HgiLabel12 = New FworkHgi.HgiLabel()
		Me.TblTransaccion = New FworkHgi.HgiComboTabla()
		Me.Panel2 = New DevExpress.XtraEditors.PanelControl()
		Me.DgrDetalle = New FworkHgi.HgiGrid()
		Me.PanelInferior = New DevExpress.XtraEditors.PanelControl()
		Me.Panel6 = New System.Windows.Forms.Panel()
		Me.CmdCerrarCaja = New FworkHgi.HgiBoton()
		Me.ColeccionImagenes = New DevExpress.Utils.ImageCollection(Me.components)
		Me.CmdRetiro = New FworkHgi.HgiBoton()
		Me.CmdRecaudos = New FworkHgi.HgiBoton()
		Me.CmdEstadoCaja1 = New FworkHgi.HgiBoton()
		Me.Panel5 = New System.Windows.Forms.Panel()
		Me.LblExistencia1 = New FworkHgi.HgiLabel()
		Me.Observaciones = New FworkHgi.HgiMemoText()
		Me.Panel3 = New System.Windows.Forms.Panel()
		Me.HgiLabel7 = New FworkHgi.HgiLabel()
		Me.TxtRetIva = New FworkHgi.HgiText()
		Me.LblValorPar1 = New FworkHgi.HgiLabel()
		Me.TxtValorPar1 = New FworkHgi.HgiText()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.TxtRetCree = New FworkHgi.HgiText()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.TxtRetFte = New FworkHgi.HgiText()
		Me.LblImpuesto1 = New FworkHgi.HgiLabel()
		Me.TxtImpuesto1 = New FworkHgi.HgiText()
		Me.LblPuntos = New FworkHgi.HgiLabel()
		Me.TxtPuntos = New FworkHgi.HgiText()
		Me.TxtNeto = New FworkHgi.HgiText()
		Me.Cambio = New FworkHgi.HgiText()
		Me.Pago = New FworkHgi.HgiText()
		Me.HgiLabel13 = New FworkHgi.HgiLabel()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.TxtValor = New FworkHgi.HgiText()
		Me.HgiLabel6 = New FworkHgi.HgiLabel()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.TxtIva1 = New FworkHgi.HgiText()
		Me.TxtDescuento = New FworkHgi.HgiText()
		Me.TxtSubTotal = New FworkHgi.HgiText()
		Me.ControlTotal = New DevExpress.XtraGauges.Win.GaugeControl()
		Me.DgTotal = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalGauge()
		Me.DigitalBackgroundLayerComponent3 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
		Me.LabelComponent1 = New DevExpress.XtraGauges.Win.Base.LabelComponent()
		Me.HgiLabel5 = New FworkHgi.HgiLabel()
		Me.DigitalBackgroundLayerComponent2 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
		Me.Panel4 = New DevExpress.XtraEditors.PanelControl()
		Me.TxtTransRef = New FworkHgi.HgiText()
		Me.DocRef1 = New FworkHgi.HgiText()
		Me.LblDocRef = New FworkHgi.HgiLabel()
		Me.TxtConceptosDIAN = New FworkHgi.HgiComboTabla()
		Me.TblParametro1 = New FworkHgi.HgiComboTabla()
		Me.TblFDePagoDian = New FworkHgi.HgiComboTabla()
		Me.ChkExcentoIVa = New FworkHgi.HgiCheck()
		Me.LblVence = New FworkHgi.HgiLabel()
		Me.DatVence = New FworkHgi.HgiFecha()
		Me.ChkCartera = New FworkHgi.HgiCheck()
		Me.LblNumDoc = New FworkHgi.HgiLabel()
		Me.TxtDocumento = New FworkHgi.HgiText()
		Me.TblBodega = New FworkHgi.HgiComboTabla()
		Me.TblVendedor1 = New FworkHgi.HgiComboTabla()
		Me.TblTercero = New FworkHgi.HgiComboTabla()
		Me.DatFecha = New FworkHgi.HgiFecha()
		Me.TxtPorDescuento = New FworkHgi.HgiText()
		Me.LblPorDescuento = New FworkHgi.HgiLabel()
		Me.LblTrRef = New FworkHgi.HgiLabel()
		Me.PanelBotones = New DevExpress.XtraEditors.PanelControl()
		Me.BtnConvertirDoc = New FworkHgi.HgiBoton()
		Me.CmdDIAN = New FworkHgi.HgiBoton()
		Me.CmdSalir = New FworkHgi.HgiBoton()
		Me.CmdAbrirCajon = New FworkHgi.HgiBoton()
		Me.CmdComanda = New FworkHgi.HgiBoton()
		Me.CmdImprimirLote = New FworkHgi.HgiBoton()
		Me.CmdImprimir = New FworkHgi.HgiBoton()
		Me.HgiPrefactura = New FworkHgi.HgiBoton()
		Me.CmdPago = New FworkHgi.HgiBoton()
		Me.CmdEliminar = New FworkHgi.HgiBoton()
		Me.CmdAnular = New FworkHgi.HgiBoton()
		Me.CmdUnirDocs = New FworkHgi.HgiBoton()
		Me.CmdCongelar = New FworkHgi.HgiBoton()
		Me.CmdGrabar = New FworkHgi.HgiBoton()
		Me.DigitalBackgroundLayerComponent1 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
		Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
		Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
		Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.TxtTotal = New FworkHgi.HgiText()
		CType(Me.Panel1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel1.SuspendLayout()
		CType(Me.Panel2, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel2.SuspendLayout()
		CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelInferior, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelInferior.SuspendLayout()
		Me.Panel6.SuspendLayout()
		CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel5.SuspendLayout()
		CType(Me.Observaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel3.SuspendLayout()
		CType(Me.TxtRetIva.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValorPar1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtRetCree.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtRetFte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtImpuesto1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtPuntos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtNeto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Cambio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Pago.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtIva1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtSubTotal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.ControlTotal.SuspendLayout()
		CType(Me.DgTotal, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DigitalBackgroundLayerComponent3, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.LabelComponent1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Panel4, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel4.SuspendLayout()
		CType(Me.TxtTransRef.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DocRef1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkExcentoIVa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatVence.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatVence.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkCartera.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtPorDescuento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelBotones.SuspendLayout()
		CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'Panel1
		'
		Me.Panel1.Appearance.BackColor = System.Drawing.Color.LightSlateGray
		Me.Panel1.Appearance.BackColor2 = System.Drawing.Color.Black
		Me.Panel1.Appearance.Options.UseBackColor = True
		Me.Panel1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.Panel1.Controls.Add(Me.HgiLabel14)
		Me.Panel1.Controls.Add(Me.LblUsuario)
		Me.Panel1.Controls.Add(Me.LblCaja)
		Me.Panel1.Controls.Add(Me.HgiLabel12)
		Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
		Me.Panel1.Location = New System.Drawing.Point(0, 0)
		Me.Panel1.Name = "Panel1"
		Me.Panel1.Size = New System.Drawing.Size(1360, 29)
		Me.Panel1.TabIndex = 1
		'
		'HgiLabel14
		'
		Me.HgiLabel14.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel14.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel14.Appearance.ForeColor = System.Drawing.Color.White
		Me.HgiLabel14.Appearance.Options.UseBackColor = True
		Me.HgiLabel14.Appearance.Options.UseFont = True
		Me.HgiLabel14.Appearance.Options.UseForeColor = True
		Me.HgiLabel14.Dock = System.Windows.Forms.DockStyle.Right
		Me.HgiLabel14.Location = New System.Drawing.Point(1020, 0)
		Me.HgiLabel14.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel14.Name = "HgiLabel14"
		Me.HgiLabel14.P_Defecto = CType(0, Byte)
		Me.HgiLabel14.P_Edicion = 1
		Me.HgiLabel14.Size = New System.Drawing.Size(160, 33)
		Me.HgiLabel14.TabIndex = 2
		Me.HgiLabel14.Text = "DOCUMENTO"
		Me.HgiLabel14.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblUsuario
		'
		Me.LblUsuario.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblUsuario.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblUsuario.Appearance.ForeColor = System.Drawing.Color.White
		Me.LblUsuario.Appearance.Options.UseBackColor = True
		Me.LblUsuario.Appearance.Options.UseFont = True
		Me.LblUsuario.Appearance.Options.UseForeColor = True
		Me.LblUsuario.Dock = System.Windows.Forms.DockStyle.Left
		Me.LblUsuario.Location = New System.Drawing.Point(169, 0)
		Me.LblUsuario.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblUsuario.Name = "LblUsuario"
		Me.LblUsuario.P_Defecto = CType(0, Byte)
		Me.LblUsuario.P_Edicion = 1
		Me.LblUsuario.Size = New System.Drawing.Size(131, 33)
		Me.LblUsuario.TabIndex = 1
		Me.LblUsuario.Text = "USUARIO: "
		Me.LblUsuario.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblCaja
		'
		Me.LblCaja.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblCaja.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblCaja.Appearance.ForeColor = System.Drawing.Color.White
		Me.LblCaja.Appearance.Options.UseBackColor = True
		Me.LblCaja.Appearance.Options.UseFont = True
		Me.LblCaja.Appearance.Options.UseForeColor = True
		Me.LblCaja.Dock = System.Windows.Forms.DockStyle.Left
		Me.LblCaja.Location = New System.Drawing.Point(0, 0)
		Me.LblCaja.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblCaja.Name = "LblCaja"
		Me.LblCaja.P_Defecto = CType(0, Byte)
		Me.LblCaja.P_Edicion = 1
		Me.LblCaja.Size = New System.Drawing.Size(169, 33)
		Me.LblCaja.TabIndex = 0
		Me.LblCaja.Text = "CAJA NRO: 06"
		Me.LblCaja.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel12
		'
		Me.HgiLabel12.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel12.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel12.Appearance.ForeColor = System.Drawing.Color.White
		Me.HgiLabel12.Appearance.Options.UseBackColor = True
		Me.HgiLabel12.Appearance.Options.UseFont = True
		Me.HgiLabel12.Appearance.Options.UseForeColor = True
		Me.HgiLabel12.Dock = System.Windows.Forms.DockStyle.Right
		Me.HgiLabel12.Location = New System.Drawing.Point(1180, 0)
		Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel12.Name = "HgiLabel12"
		Me.HgiLabel12.P_Defecto = CType(0, Byte)
		Me.HgiLabel12.P_Edicion = 1
		Me.HgiLabel12.Padding = New System.Windows.Forms.Padding(100, 0, 0, 0)
		Me.HgiLabel12.Size = New System.Drawing.Size(180, 33)
		Me.HgiLabel12.TabIndex = 3
		Me.HgiLabel12.Text = "FECHA"
		Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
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
		Me.TblTransaccion.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TblTransaccion.Location = New System.Drawing.Point(6, 1)
		Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblTransaccion.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblTransaccion.Name = "TblTransaccion"
		Me.TblTransaccion.P_Edicion = 1
		Me.TblTransaccion.P_STT = Nothing
		Me.TblTransaccion.P_Tooltip = Nothing
		Me.TblTransaccion.PReadOnly = False
		Me.TblTransaccion.Size = New System.Drawing.Size(362, 24)
		Me.TblTransaccion.TabIndex = 0
		Me.TblTransaccion.Tabla = "TblTransacciones"
		Me.TblTransaccion.titulo = "&Transacción"
		'
		'Panel2
		'
		Me.Panel2.Controls.Add(Me.DgrDetalle)
		Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
		Me.Panel2.Location = New System.Drawing.Point(0, 201)
		Me.Panel2.Name = "Panel2"
		Me.Panel2.Size = New System.Drawing.Size(1360, 314)
		Me.Panel2.TabIndex = 2
		'
		'DgrDetalle
		'
		Me.DgrDetalle.Adicionar = True
		Me.DgrDetalle.AutoGuardar = False
		Me.DgrDetalle.BackgroundImage = CType(resources.GetObject("DgrDetalle.BackgroundImage"), System.Drawing.Image)
		Me.DgrDetalle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.DgrDetalle.CamposAnt = False
		Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrDetalle.Defecto = True
		Me.DgrDetalle.DesactivarEvento = False
		Me.DgrDetalle.Dock = System.Windows.Forms.DockStyle.Fill
		Me.DgrDetalle.EmbeddedNavigator.Text = "Barra de desplazamiento"
		Me.DgrDetalle.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DgrDetalle.Location = New System.Drawing.Point(2, 2)
		Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrDetalle.MuestraGrupo = False
		Me.DgrDetalle.MuestraTitulo = False
		Me.DgrDetalle.Name = "DgrDetalle"
		Me.DgrDetalle.P_Edicion = 1
		Me.DgrDetalle.Size = New System.Drawing.Size(1356, 310)
		Me.DgrDetalle.SoloLectura = False
		Me.DgrDetalle.SoloLecturaW = False
		Me.DgrDetalle.TabIndex = 0
		Me.DgrDetalle.TeclaMaestro = False
		Me.DgrDetalle.Titulo = Nothing
		Me.DgrDetalle.ValidaCeros = True
		'
		'PanelInferior
		'
		Me.PanelInferior.Appearance.BackColor = System.Drawing.Color.LightSlateGray
		Me.PanelInferior.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.PanelInferior.Appearance.Options.UseBackColor = True
		Me.PanelInferior.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelInferior.Controls.Add(Me.Panel6)
		Me.PanelInferior.Controls.Add(Me.Panel5)
		Me.PanelInferior.Controls.Add(Me.Panel3)
		Me.PanelInferior.Controls.Add(Me.ControlTotal)
		Me.PanelInferior.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.PanelInferior.Location = New System.Drawing.Point(0, 515)
		Me.PanelInferior.Name = "PanelInferior"
		Me.PanelInferior.Size = New System.Drawing.Size(1360, 132)
		Me.PanelInferior.TabIndex = 3
		'
		'Panel6
		'
		Me.Panel6.BackColor = System.Drawing.Color.Transparent
		Me.Panel6.Controls.Add(Me.CmdCerrarCaja)
		Me.Panel6.Controls.Add(Me.CmdRetiro)
		Me.Panel6.Controls.Add(Me.CmdRecaudos)
		Me.Panel6.Controls.Add(Me.CmdEstadoCaja1)
		Me.Panel6.Dock = System.Windows.Forms.DockStyle.Fill
		Me.Panel6.Location = New System.Drawing.Point(0, 66)
		Me.Panel6.Name = "Panel6"
		Me.Panel6.Size = New System.Drawing.Size(684, 66)
		Me.Panel6.TabIndex = 227
		'
		'CmdCerrarCaja
		'
		Me.CmdCerrarCaja.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdCerrarCaja.Appearance.Options.UseFont = True
		Me.CmdCerrarCaja.Appearance.Options.UseImage = True
		Me.CmdCerrarCaja.Appearance.Options.UseTextOptions = True
		Me.CmdCerrarCaja.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdCerrarCaja.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdCerrarCaja.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdCerrarCaja.DeshabilitaM = True
		Me.CmdCerrarCaja.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdCerrarCaja.Enabled = False
		Me.CmdCerrarCaja.ImageOptions.ImageIndex = 7
		Me.CmdCerrarCaja.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdCerrarCaja.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdCerrarCaja.Location = New System.Drawing.Point(258, 0)
		Me.CmdCerrarCaja.Name = "CmdCerrarCaja"
		Me.CmdCerrarCaja.Oculta = False
		Me.CmdCerrarCaja.P_Edicion = 1
		Me.CmdCerrarCaja.Size = New System.Drawing.Size(86, 66)
		Me.CmdCerrarCaja.TabIndex = 9
		Me.CmdCerrarCaja.Text = "&Cerrar Caja"
		'
		'ColeccionImagenes
		'
		Me.ColeccionImagenes.ImageSize = New System.Drawing.Size(32, 32)
		Me.ColeccionImagenes.ImageStream = CType(resources.GetObject("ColeccionImagenes.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
		Me.ColeccionImagenes.TransparentColor = System.Drawing.Color.Transparent
		Me.ColeccionImagenes.Images.SetKeyName(0, "HGIunirdocumentos.png")
		Me.ColeccionImagenes.Images.SetKeyName(1, "HGIterminardocumento.png")
		Me.ColeccionImagenes.Images.SetKeyName(2, "HGIprefacturacion.png")
		Me.ColeccionImagenes.Images.SetKeyName(3, "HGIabrircajonmonedero.png")
		Me.ColeccionImagenes.Images.SetKeyName(4, "HGISalir.png")
		Me.ColeccionImagenes.Images.SetKeyName(5, "HGIverventascongeladas.png")
		Me.ColeccionImagenes.Images.SetKeyName(6, "HGIcongelarventa.png")
		Me.ColeccionImagenes.Images.SetKeyName(7, "HGIcerrarcaja32.png")
		Me.ColeccionImagenes.Images.SetKeyName(8, "HGIretiroparcial.png")
		Me.ColeccionImagenes.Images.SetKeyName(9, "HGIestadodecaja.png")
		Me.ColeccionImagenes.Images.SetKeyName(10, "HGInetComanda.png")
		'
		'CmdRetiro
		'
		Me.CmdRetiro.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdRetiro.Appearance.Options.UseFont = True
		Me.CmdRetiro.Appearance.Options.UseImage = True
		Me.CmdRetiro.Appearance.Options.UseTextOptions = True
		Me.CmdRetiro.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdRetiro.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdRetiro.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdRetiro.DeshabilitaM = True
		Me.CmdRetiro.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdRetiro.Enabled = False
		Me.CmdRetiro.ImageOptions.ImageIndex = 8
		Me.CmdRetiro.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdRetiro.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdRetiro.Location = New System.Drawing.Point(172, 0)
		Me.CmdRetiro.Name = "CmdRetiro"
		Me.CmdRetiro.Oculta = False
		Me.CmdRetiro.P_Edicion = 1
		Me.CmdRetiro.Size = New System.Drawing.Size(86, 66)
		Me.CmdRetiro.TabIndex = 8
		Me.CmdRetiro.Text = "&Retiro Parcial"
		'
		'CmdRecaudos
		'
		Me.CmdRecaudos.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdRecaudos.Appearance.Options.UseFont = True
		Me.CmdRecaudos.Appearance.Options.UseImage = True
		Me.CmdRecaudos.Appearance.Options.UseTextOptions = True
		Me.CmdRecaudos.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdRecaudos.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdRecaudos.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdRecaudos.DeshabilitaM = True
		Me.CmdRecaudos.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdRecaudos.Enabled = False
		Me.CmdRecaudos.ImageOptions.ImageIndex = 5
		Me.CmdRecaudos.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdRecaudos.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdRecaudos.Location = New System.Drawing.Point(86, 0)
		Me.CmdRecaudos.Name = "CmdRecaudos"
		Me.CmdRecaudos.Oculta = False
		Me.CmdRecaudos.P_Edicion = 3
		Me.CmdRecaudos.Size = New System.Drawing.Size(86, 66)
		Me.CmdRecaudos.TabIndex = 7
		Me.CmdRecaudos.Text = "&Recaudos"
		'
		'CmdEstadoCaja1
		'
		Me.CmdEstadoCaja1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdEstadoCaja1.Appearance.Options.UseFont = True
		Me.CmdEstadoCaja1.Appearance.Options.UseImage = True
		Me.CmdEstadoCaja1.Appearance.Options.UseTextOptions = True
		Me.CmdEstadoCaja1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdEstadoCaja1.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdEstadoCaja1.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdEstadoCaja1.DeshabilitaM = True
		Me.CmdEstadoCaja1.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdEstadoCaja1.Enabled = False
		Me.CmdEstadoCaja1.ImageOptions.ImageIndex = 9
		Me.CmdEstadoCaja1.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdEstadoCaja1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdEstadoCaja1.Location = New System.Drawing.Point(0, 0)
		Me.CmdEstadoCaja1.Name = "CmdEstadoCaja1"
		Me.CmdEstadoCaja1.Oculta = False
		Me.CmdEstadoCaja1.P_Edicion = 1
		Me.CmdEstadoCaja1.Size = New System.Drawing.Size(86, 66)
		Me.CmdEstadoCaja1.TabIndex = 2
		Me.CmdEstadoCaja1.Text = "&Estado Caja"
		'
		'Panel5
		'
		Me.Panel5.BackColor = System.Drawing.Color.Transparent
		Me.Panel5.Controls.Add(Me.LblExistencia1)
		Me.Panel5.Controls.Add(Me.Observaciones)
		Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
		Me.Panel5.Location = New System.Drawing.Point(0, 0)
		Me.Panel5.Name = "Panel5"
		Me.Panel5.Size = New System.Drawing.Size(684, 66)
		Me.Panel5.TabIndex = 226
		'
		'LblExistencia1
		'
		Me.LblExistencia1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblExistencia1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblExistencia1.Appearance.ForeColor = System.Drawing.Color.White
		Me.LblExistencia1.Appearance.Options.UseBackColor = True
		Me.LblExistencia1.Appearance.Options.UseFont = True
		Me.LblExistencia1.Appearance.Options.UseForeColor = True
		Me.LblExistencia1.Dock = System.Windows.Forms.DockStyle.Top
		Me.LblExistencia1.Location = New System.Drawing.Point(0, 0)
		Me.LblExistencia1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblExistencia1.Name = "LblExistencia1"
		Me.LblExistencia1.P_Defecto = CType(0, Byte)
		Me.LblExistencia1.P_Edicion = 1
		Me.LblExistencia1.Size = New System.Drawing.Size(64, 20)
		Me.LblExistencia1.TabIndex = 0
		Me.LblExistencia1.Text = "Existencia"
		Me.LblExistencia1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Observaciones
		'
		Me.Observaciones.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.Observaciones.EditValue = "Observaciones:"
		Me.Observaciones.Location = New System.Drawing.Point(0, 20)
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
		Me.Observaciones.Size = New System.Drawing.Size(684, 46)
		Me.Observaciones.TabIndex = 1
		'
		'Panel3
		'
		Me.Panel3.BackColor = System.Drawing.Color.Transparent
		Me.Panel3.Controls.Add(Me.HgiLabel7)
		Me.Panel3.Controls.Add(Me.TxtRetIva)
		Me.Panel3.Controls.Add(Me.LblValorPar1)
		Me.Panel3.Controls.Add(Me.TxtValorPar1)
		Me.Panel3.Controls.Add(Me.HgiLabel2)
		Me.Panel3.Controls.Add(Me.TxtRetCree)
		Me.Panel3.Controls.Add(Me.HgiLabel1)
		Me.Panel3.Controls.Add(Me.TxtRetFte)
		Me.Panel3.Controls.Add(Me.LblImpuesto1)
		Me.Panel3.Controls.Add(Me.TxtImpuesto1)
		Me.Panel3.Controls.Add(Me.LblPuntos)
		Me.Panel3.Controls.Add(Me.TxtPuntos)
		Me.Panel3.Controls.Add(Me.TxtNeto)
		Me.Panel3.Controls.Add(Me.Cambio)
		Me.Panel3.Controls.Add(Me.Pago)
		Me.Panel3.Controls.Add(Me.HgiLabel13)
		Me.Panel3.Controls.Add(Me.HgiLabel4)
		Me.Panel3.Controls.Add(Me.TxtValor)
		Me.Panel3.Controls.Add(Me.HgiLabel6)
		Me.Panel3.Controls.Add(Me.HgiLabel3)
		Me.Panel3.Controls.Add(Me.TxtIva1)
		Me.Panel3.Controls.Add(Me.TxtDescuento)
		Me.Panel3.Controls.Add(Me.TxtSubTotal)
		Me.Panel3.Dock = System.Windows.Forms.DockStyle.Right
		Me.Panel3.Location = New System.Drawing.Point(684, 0)
		Me.Panel3.Name = "Panel3"
		Me.Panel3.Size = New System.Drawing.Size(384, 132)
		Me.Panel3.TabIndex = 0
		'
		'HgiLabel7
		'
		Me.HgiLabel7.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.HgiLabel7.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel7.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel7.Appearance.Options.UseBackColor = True
		Me.HgiLabel7.Appearance.Options.UseFont = True
		Me.HgiLabel7.Location = New System.Drawing.Point(7, 30)
		Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel7.Name = "HgiLabel7"
		Me.HgiLabel7.P_Defecto = CType(0, Byte)
		Me.HgiLabel7.P_Edicion = 1
		Me.HgiLabel7.Size = New System.Drawing.Size(52, 20)
		Me.HgiLabel7.TabIndex = 217
		Me.HgiLabel7.Text = "RET IVA"
		Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtRetIva
		'
		Me.TxtRetIva.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtRetIva.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtRetIva.EnterMoveNextControl = True
		Me.TxtRetIva.Location = New System.Drawing.Point(96, 30)
		Me.TxtRetIva.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtRetIva.Name = "TxtRetIva"
		Me.TxtRetIva.P_Defecto = CType(1, Byte)
		Me.TxtRetIva.P_Edicion = 1
		Me.TxtRetIva.P_HgiNavegar = Nothing
		Me.TxtRetIva.P_Muestra = False
		Me.TxtRetIva.P_Tabla = ""
		Me.TxtRetIva.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtRetIva.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
		Me.TxtRetIva.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtRetIva.Properties.DisplayFormat.FormatString = "n0"
		Me.TxtRetIva.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.TxtRetIva.Properties.Mask.BeepOnError = True
		Me.TxtRetIva.Properties.Mask.EditMask = "n2"
		Me.TxtRetIva.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtRetIva.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtRetIva.Properties.NullText = "0"
		Me.TxtRetIva.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtRetIva.Size = New System.Drawing.Size(99, 22)
		Me.TxtRetIva.TabIndex = 213
		Me.TxtRetIva.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblValorPar1
		'
		Me.LblValorPar1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.LblValorPar1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblValorPar1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblValorPar1.Appearance.Options.UseBackColor = True
		Me.LblValorPar1.Appearance.Options.UseFont = True
		Me.LblValorPar1.Location = New System.Drawing.Point(7, 76)
		Me.LblValorPar1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblValorPar1.Name = "LblValorPar1"
		Me.LblValorPar1.P_Defecto = CType(0, Byte)
		Me.LblValorPar1.P_Edicion = 3
		Me.LblValorPar1.Size = New System.Drawing.Size(68, 20)
		Me.LblValorPar1.TabIndex = 215
		Me.LblValorPar1.Text = "Valor Par1"
		Me.LblValorPar1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblValorPar1.Visible = False
		'
		'TxtValorPar1
		'
		Me.TxtValorPar1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValorPar1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtValorPar1.EnterMoveNextControl = True
		Me.TxtValorPar1.Location = New System.Drawing.Point(96, 76)
		Me.TxtValorPar1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValorPar1.Name = "TxtValorPar1"
		Me.TxtValorPar1.P_Defecto = CType(0, Byte)
		Me.TxtValorPar1.P_Edicion = 3
		Me.TxtValorPar1.P_HgiNavegar = Nothing
		Me.TxtValorPar1.P_Muestra = False
		Me.TxtValorPar1.P_Tabla = ""
		Me.TxtValorPar1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValorPar1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
		Me.TxtValorPar1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValorPar1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtValorPar1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtValorPar1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValorPar1.Properties.DisplayFormat.FormatString = "n0"
		Me.TxtValorPar1.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.TxtValorPar1.Properties.Mask.BeepOnError = True
		Me.TxtValorPar1.Properties.Mask.EditMask = "n2"
		Me.TxtValorPar1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValorPar1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValorPar1.Properties.NullText = "0"
		Me.TxtValorPar1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValorPar1.Size = New System.Drawing.Size(99, 22)
		Me.TxtValorPar1.TabIndex = 216
		Me.TxtValorPar1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		Me.TxtValorPar1.Visible = False
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.HgiLabel2.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel2.Appearance.Options.UseBackColor = True
		Me.HgiLabel2.Appearance.Options.UseFont = True
		Me.HgiLabel2.Location = New System.Drawing.Point(7, 53)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0, Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(87, 20)
		Me.HgiLabel2.TabIndex = 213
		Me.HgiLabel2.Text = "AUT. RETE FTE"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtRetCree
		'
		Me.TxtRetCree.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtRetCree.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtRetCree.EnterMoveNextControl = True
		Me.TxtRetCree.Location = New System.Drawing.Point(96, 53)
		Me.TxtRetCree.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtRetCree.Name = "TxtRetCree"
		Me.TxtRetCree.P_Defecto = CType(1, Byte)
		Me.TxtRetCree.P_Edicion = 1
		Me.TxtRetCree.P_HgiNavegar = Nothing
		Me.TxtRetCree.P_Muestra = False
		Me.TxtRetCree.P_Tabla = ""
		Me.TxtRetCree.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtRetCree.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
		Me.TxtRetCree.Properties.DisplayFormat.FormatString = "n0"
		Me.TxtRetCree.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.TxtRetCree.Properties.Mask.BeepOnError = True
		Me.TxtRetCree.Properties.Mask.EditMask = "n2"
		Me.TxtRetCree.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtRetCree.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtRetCree.Properties.NullText = "0"
		Me.TxtRetCree.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtRetCree.Size = New System.Drawing.Size(99, 22)
		Me.TxtRetCree.TabIndex = 214
		Me.TxtRetCree.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.HgiLabel1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel1.Appearance.Options.UseBackColor = True
		Me.HgiLabel1.Appearance.Options.UseFont = True
		Me.HgiLabel1.Location = New System.Drawing.Point(7, 7)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(47, 20)
		Me.HgiLabel1.TabIndex = 211
		Me.HgiLabel1.Text = "RET FTE"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtRetFte
		'
		Me.TxtRetFte.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtRetFte.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtRetFte.EnterMoveNextControl = True
		Me.TxtRetFte.Location = New System.Drawing.Point(96, 7)
		Me.TxtRetFte.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtRetFte.Name = "TxtRetFte"
		Me.TxtRetFte.P_Defecto = CType(1, Byte)
		Me.TxtRetFte.P_Edicion = 1
		Me.TxtRetFte.P_HgiNavegar = Nothing
		Me.TxtRetFte.P_Muestra = False
		Me.TxtRetFte.P_Tabla = ""
		Me.TxtRetFte.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtRetFte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
		Me.TxtRetFte.Properties.DisplayFormat.FormatString = "n0"
		Me.TxtRetFte.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.TxtRetFte.Properties.Mask.BeepOnError = True
		Me.TxtRetFte.Properties.Mask.EditMask = "n2"
		Me.TxtRetFte.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtRetFte.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtRetFte.Properties.NullText = "0"
		Me.TxtRetFte.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtRetFte.Size = New System.Drawing.Size(99, 22)
		Me.TxtRetFte.TabIndex = 212
		Me.TxtRetFte.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblImpuesto1
		'
		Me.LblImpuesto1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.LblImpuesto1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblImpuesto1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblImpuesto1.Appearance.Options.UseBackColor = True
		Me.LblImpuesto1.Appearance.Options.UseFont = True
		Me.LblImpuesto1.Location = New System.Drawing.Point(207, 98)
		Me.LblImpuesto1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblImpuesto1.Name = "LblImpuesto1"
		Me.LblImpuesto1.P_Defecto = CType(0, Byte)
		Me.LblImpuesto1.P_Edicion = 1
		Me.LblImpuesto1.Size = New System.Drawing.Size(53, 20)
		Me.LblImpuesto1.TabIndex = 209
		Me.LblImpuesto1.Text = "IMP CON"
		Me.LblImpuesto1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtImpuesto1
		'
		Me.TxtImpuesto1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtImpuesto1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtImpuesto1.EnterMoveNextControl = True
		Me.TxtImpuesto1.Location = New System.Drawing.Point(280, 98)
		Me.TxtImpuesto1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtImpuesto1.Name = "TxtImpuesto1"
		Me.TxtImpuesto1.P_Defecto = CType(1, Byte)
		Me.TxtImpuesto1.P_Edicion = 1
		Me.TxtImpuesto1.P_HgiNavegar = Nothing
		Me.TxtImpuesto1.P_Muestra = False
		Me.TxtImpuesto1.P_Tabla = ""
		Me.TxtImpuesto1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtImpuesto1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
		Me.TxtImpuesto1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtImpuesto1.Properties.DisplayFormat.FormatString = "n0"
		Me.TxtImpuesto1.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.TxtImpuesto1.Properties.Mask.BeepOnError = True
		Me.TxtImpuesto1.Properties.Mask.EditMask = "n2"
		Me.TxtImpuesto1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtImpuesto1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtImpuesto1.Properties.NullText = "0"
		Me.TxtImpuesto1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtImpuesto1.Size = New System.Drawing.Size(99, 22)
		Me.TxtImpuesto1.TabIndex = 210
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
		Me.LblPuntos.Location = New System.Drawing.Point(50, 107)
		Me.LblPuntos.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblPuntos.Name = "LblPuntos"
		Me.LblPuntos.P_Defecto = CType(0, Byte)
		Me.LblPuntos.P_Edicion = 1
		Me.LblPuntos.Size = New System.Drawing.Size(33, 20)
		Me.LblPuntos.TabIndex = 208
		Me.LblPuntos.Text = "Puntos"
		Me.LblPuntos.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtPuntos
		'
		Me.TxtPuntos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPuntos.EnterMoveNextControl = True
		Me.TxtPuntos.Location = New System.Drawing.Point(97, 108)
		Me.TxtPuntos.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtPuntos.Name = "TxtPuntos"
		Me.TxtPuntos.P_Defecto = CType(0, Byte)
		Me.TxtPuntos.P_Edicion = 1
		Me.TxtPuntos.P_HgiNavegar = Nothing
		Me.TxtPuntos.P_Muestra = False
		Me.TxtPuntos.P_Tabla = ""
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
		Me.TxtPuntos.TabIndex = 207
		Me.TxtPuntos.TabStop = False
		Me.TxtPuntos.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtNeto
		'
		Me.TxtNeto.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtNeto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtNeto.EnterMoveNextControl = True
		Me.TxtNeto.Location = New System.Drawing.Point(50, 103)
		Me.TxtNeto.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtNeto.Name = "TxtNeto"
		Me.TxtNeto.P_Defecto = CType(1, Byte)
		Me.TxtNeto.P_Edicion = 1
		Me.TxtNeto.P_HgiNavegar = Nothing
		Me.TxtNeto.P_Muestra = False
		Me.TxtNeto.P_Tabla = ""
		Me.TxtNeto.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtNeto.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
		Me.TxtNeto.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtNeto.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtNeto.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtNeto.Size = New System.Drawing.Size(22, 22)
		Me.TxtNeto.TabIndex = 10
		Me.TxtNeto.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'Cambio
		'
		Me.Cambio.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.Cambio.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.Cambio.EnterMoveNextControl = True
		Me.Cambio.Location = New System.Drawing.Point(26, 104)
		Me.Cambio.MinimumSize = New System.Drawing.Size(0, 20)
		Me.Cambio.Name = "Cambio"
		Me.Cambio.P_Defecto = CType(1, Byte)
		Me.Cambio.P_Edicion = 1
		Me.Cambio.P_HgiNavegar = Nothing
		Me.Cambio.P_Muestra = False
		Me.Cambio.P_Tabla = ""
		Me.Cambio.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.Cambio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Cambio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.Cambio.Properties.Appearance.Options.UseBackColor = True
		Me.Cambio.Properties.Appearance.Options.UseFont = True
		Me.Cambio.Properties.Appearance.Options.UseForeColor = True
		Me.Cambio.Properties.Appearance.Options.UseTextOptions = True
		Me.Cambio.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Cambio.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.Cambio.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.Cambio.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.Cambio.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.Cambio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.Cambio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.Cambio.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.Cambio.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.Cambio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.Cambio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.Cambio.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.Cambio.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.Cambio.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.Cambio.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Cambio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Cambio.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.Cambio.Size = New System.Drawing.Size(20, 22)
		Me.Cambio.TabIndex = 2
		Me.Cambio.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.Cambio.Visible = False
		'
		'Pago
		'
		Me.Pago.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.Pago.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.Pago.EnterMoveNextControl = True
		Me.Pago.Location = New System.Drawing.Point(5, 105)
		Me.Pago.MinimumSize = New System.Drawing.Size(0, 20)
		Me.Pago.Name = "Pago"
		Me.Pago.P_Defecto = CType(1, Byte)
		Me.Pago.P_Edicion = 1
		Me.Pago.P_HgiNavegar = Nothing
		Me.Pago.P_Muestra = False
		Me.Pago.P_Tabla = ""
		Me.Pago.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.Pago.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Pago.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.Pago.Properties.Appearance.Options.UseBackColor = True
		Me.Pago.Properties.Appearance.Options.UseFont = True
		Me.Pago.Properties.Appearance.Options.UseForeColor = True
		Me.Pago.Properties.Appearance.Options.UseTextOptions = True
		Me.Pago.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Pago.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.Pago.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.Pago.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.Pago.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.Pago.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.Pago.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.Pago.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.Pago.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.Pago.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.Pago.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.Pago.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.Pago.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.Pago.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.Pago.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Pago.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Pago.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.Pago.Size = New System.Drawing.Size(19, 22)
		Me.Pago.TabIndex = 0
		Me.Pago.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.Pago.Visible = False
		'
		'HgiLabel13
		'
		Me.HgiLabel13.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.HgiLabel13.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel13.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel13.Appearance.Options.UseBackColor = True
		Me.HgiLabel13.Appearance.Options.UseFont = True
		Me.HgiLabel13.Location = New System.Drawing.Point(207, 52)
		Me.HgiLabel13.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel13.Name = "HgiLabel13"
		Me.HgiLabel13.P_Defecto = CType(0, Byte)
		Me.HgiLabel13.P_Edicion = 1
		Me.HgiLabel13.Size = New System.Drawing.Size(68, 20)
		Me.HgiLabel13.TabIndex = 6
		Me.HgiLabel13.Text = "SUB TOTAL"
		Me.HgiLabel13.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.HgiLabel4.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel4.Appearance.Options.UseBackColor = True
		Me.HgiLabel4.Appearance.Options.UseFont = True
		Me.HgiLabel4.Location = New System.Drawing.Point(207, 31)
		Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0, Byte)
		Me.HgiLabel4.P_Edicion = 1
		Me.HgiLabel4.Size = New System.Drawing.Size(33, 20)
		Me.HgiLabel4.TabIndex = 3
		Me.HgiLabel4.Text = "DCTO"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtValor
		'
		Me.TxtValor.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtValor.EnterMoveNextControl = True
		Me.TxtValor.Location = New System.Drawing.Point(280, 6)
		Me.TxtValor.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValor.Name = "TxtValor"
		Me.TxtValor.P_Defecto = CType(1, Byte)
		Me.TxtValor.P_Edicion = 1
		Me.TxtValor.P_HgiNavegar = Nothing
		Me.TxtValor.P_Muestra = False
		Me.TxtValor.P_Tabla = ""
		Me.TxtValor.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValor.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValor.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValor.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValor.Properties.Appearance.Options.UseFont = True
		Me.TxtValor.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValor.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValor.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValor.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValor.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValor.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValor.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValor.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValor.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtValor.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValor.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValor.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtValor.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValor.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValor.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValor.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValor.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValor.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValor.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValor.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValor.Size = New System.Drawing.Size(99, 22)
		Me.TxtValor.TabIndex = 4
		Me.TxtValor.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'HgiLabel6
		'
		Me.HgiLabel6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.HgiLabel6.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel6.Appearance.Options.UseBackColor = True
		Me.HgiLabel6.Appearance.Options.UseFont = True
		Me.HgiLabel6.Location = New System.Drawing.Point(207, 75)
		Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel6.Name = "HgiLabel6"
		Me.HgiLabel6.P_Defecto = CType(0, Byte)
		Me.HgiLabel6.P_Edicion = 1
		Me.HgiLabel6.Size = New System.Drawing.Size(25, 20)
		Me.HgiLabel6.TabIndex = 8
		Me.HgiLabel6.Text = "IVA"
		Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel3.Appearance.Options.UseBackColor = True
		Me.HgiLabel3.Appearance.Options.UseFont = True
		Me.HgiLabel3.Location = New System.Drawing.Point(206, 6)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0, Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(45, 20)
		Me.HgiLabel3.TabIndex = 1
		Me.HgiLabel3.Text = "VALOR"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtIva1
		'
		Me.TxtIva1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtIva1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtIva1.EnterMoveNextControl = True
		Me.TxtIva1.Location = New System.Drawing.Point(280, 75)
		Me.TxtIva1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtIva1.Name = "TxtIva1"
		Me.TxtIva1.P_Defecto = CType(1, Byte)
		Me.TxtIva1.P_Edicion = 1
		Me.TxtIva1.P_HgiNavegar = Nothing
		Me.TxtIva1.P_Muestra = False
		Me.TxtIva1.P_Tabla = ""
		Me.TxtIva1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtIva1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtIva1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtIva1.Properties.Appearance.Options.UseBackColor = True
		Me.TxtIva1.Properties.Appearance.Options.UseFont = True
		Me.TxtIva1.Properties.Appearance.Options.UseForeColor = True
		Me.TxtIva1.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtIva1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtIva1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtIva1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtIva1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtIva1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtIva1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtIva1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtIva1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtIva1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtIva1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtIva1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtIva1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtIva1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtIva1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtIva1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtIva1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtIva1.Properties.DisplayFormat.FormatString = "n0"
		Me.TxtIva1.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.TxtIva1.Properties.Mask.BeepOnError = True
		Me.TxtIva1.Properties.Mask.EditMask = "n2"
		Me.TxtIva1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtIva1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtIva1.Properties.NullText = "0"
		Me.TxtIva1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtIva1.Size = New System.Drawing.Size(99, 22)
		Me.TxtIva1.TabIndex = 9
		Me.TxtIva1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtDescuento
		'
		Me.TxtDescuento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDescuento.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtDescuento.EnterMoveNextControl = True
		Me.TxtDescuento.Location = New System.Drawing.Point(280, 29)
		Me.TxtDescuento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDescuento.Name = "TxtDescuento"
		Me.TxtDescuento.P_Defecto = CType(1, Byte)
		Me.TxtDescuento.P_Edicion = 1
		Me.TxtDescuento.P_HgiNavegar = Nothing
		Me.TxtDescuento.P_Muestra = False
		Me.TxtDescuento.P_Tabla = ""
		Me.TxtDescuento.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDescuento.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
		Me.TxtDescuento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDescuento.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtDescuento.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtDescuento.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtDescuento.Size = New System.Drawing.Size(99, 22)
		Me.TxtDescuento.TabIndex = 5
		Me.TxtDescuento.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtSubTotal
		'
		Me.TxtSubTotal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtSubTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtSubTotal.EnterMoveNextControl = True
		Me.TxtSubTotal.Location = New System.Drawing.Point(280, 52)
		Me.TxtSubTotal.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtSubTotal.Name = "TxtSubTotal"
		Me.TxtSubTotal.P_Defecto = CType(1, Byte)
		Me.TxtSubTotal.P_Edicion = 1
		Me.TxtSubTotal.P_HgiNavegar = Nothing
		Me.TxtSubTotal.P_Muestra = False
		Me.TxtSubTotal.P_Tabla = ""
		Me.TxtSubTotal.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtSubTotal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
		Me.TxtSubTotal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtSubTotal.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtSubTotal.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtSubTotal.Size = New System.Drawing.Size(99, 22)
		Me.TxtSubTotal.TabIndex = 7
		Me.TxtSubTotal.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'ControlTotal
		'
		Me.ControlTotal.AutoLayout = False
		Me.ControlTotal.BackColor = System.Drawing.Color.Transparent
		Me.ControlTotal.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.ControlTotal.Controls.Add(Me.TxtTotal)
		Me.ControlTotal.Dock = System.Windows.Forms.DockStyle.Right
		Me.ControlTotal.Gauges.AddRange(New DevExpress.XtraGauges.Base.IGauge() {Me.DgTotal})
		Me.ControlTotal.Location = New System.Drawing.Point(1068, 0)
		Me.ControlTotal.Name = "ControlTotal"
		Me.ControlTotal.Size = New System.Drawing.Size(292, 132)
		Me.ControlTotal.TabIndex = 211
		'
		'DgTotal
		'
		Me.DgTotal.AppearanceOff.ContentBrush = New DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:#00FFFFFF")
		Me.DgTotal.AppearanceOn.ContentBrush = New DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:WhiteSmoke")
		Me.DgTotal.BackgroundLayers.AddRange(New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent() {Me.DigitalBackgroundLayerComponent3})
		Me.DgTotal.Bounds = New System.Drawing.Rectangle(3, 0, 289, 91)
		Me.DgTotal.DigitCount = 11
		Me.DgTotal.DisplayMode = DevExpress.XtraGauges.Core.Model.DigitalGaugeDisplayMode.Matrix8x14
		Me.DgTotal.Labels.AddRange(New DevExpress.XtraGauges.Win.Base.LabelComponent() {Me.LabelComponent1})
		Me.DgTotal.Name = "DgTotal"
		Me.DgTotal.ProportionalStretch = False
		'
		'DigitalBackgroundLayerComponent3
		'
		Me.DigitalBackgroundLayerComponent3.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(548.0!, 124.0!)
		Me.DigitalBackgroundLayerComponent3.Name = "digitalBackgroundLayerComponent6"
		Me.DigitalBackgroundLayerComponent3.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style6
		Me.DigitalBackgroundLayerComponent3.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
		Me.DigitalBackgroundLayerComponent3.ZOrder = 1000
		'
		'LabelComponent1
		'
		Me.LabelComponent1.AppearanceText.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LabelComponent1.Name = "LabelComponent1"
		Me.LabelComponent1.Text = ""
		'
		'HgiLabel5
		'
		Me.HgiLabel5.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.HgiLabel5.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel5.Appearance.Options.UseBackColor = True
		Me.HgiLabel5.Appearance.Options.UseFont = True
		Me.HgiLabel5.Location = New System.Drawing.Point(28, 56)
		Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel5.Name = "HgiLabel5"
		Me.HgiLabel5.P_Defecto = CType(0, Byte)
		Me.HgiLabel5.P_Edicion = 1
		Me.HgiLabel5.Size = New System.Drawing.Size(76, 20)
		Me.HgiLabel5.TabIndex = 222
		Me.HgiLabel5.Text = "SUBTOTAL"
		Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'DigitalBackgroundLayerComponent2
		'
		Me.DigitalBackgroundLayerComponent2.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(390.2!, 106.075!)
		Me.DigitalBackgroundLayerComponent2.Name = "digitalBackgroundLayerComponent6"
		Me.DigitalBackgroundLayerComponent2.Shader = New DevExpress.XtraGauges.Core.Drawing.OpacityShader("")
		Me.DigitalBackgroundLayerComponent2.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style8
		Me.DigitalBackgroundLayerComponent2.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
		Me.DigitalBackgroundLayerComponent2.ZOrder = 1000
		'
		'Panel4
		'
		Me.Panel4.Appearance.BackColor = System.Drawing.Color.LightSlateGray
		Me.Panel4.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.Panel4.Appearance.Options.UseBackColor = True
		Me.Panel4.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.Panel4.Controls.Add(Me.TxtTransRef)
		Me.Panel4.Controls.Add(Me.DocRef1)
		Me.Panel4.Controls.Add(Me.LblDocRef)
		Me.Panel4.Controls.Add(Me.TxtConceptosDIAN)
		Me.Panel4.Controls.Add(Me.TblParametro1)
		Me.Panel4.Controls.Add(Me.TblFDePagoDian)
		Me.Panel4.Controls.Add(Me.ChkExcentoIVa)
		Me.Panel4.Controls.Add(Me.LblVence)
		Me.Panel4.Controls.Add(Me.DatVence)
		Me.Panel4.Controls.Add(Me.ChkCartera)
		Me.Panel4.Controls.Add(Me.LblNumDoc)
		Me.Panel4.Controls.Add(Me.TxtDocumento)
		Me.Panel4.Controls.Add(Me.TblBodega)
		Me.Panel4.Controls.Add(Me.TblVendedor1)
		Me.Panel4.Controls.Add(Me.TblTercero)
		Me.Panel4.Controls.Add(Me.DatFecha)
		Me.Panel4.Controls.Add(Me.TblTransaccion)
		Me.Panel4.Controls.Add(Me.TxtPorDescuento)
		Me.Panel4.Controls.Add(Me.LblPorDescuento)
		Me.Panel4.Controls.Add(Me.LblTrRef)
		Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
		Me.Panel4.Location = New System.Drawing.Point(0, 29)
		Me.Panel4.Name = "Panel4"
		Me.Panel4.Size = New System.Drawing.Size(1360, 110)
		Me.Panel4.TabIndex = 0
		'
		'TxtTransRef
		'
		Me.TxtTransRef.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTransRef.EnterMoveNextControl = True
		Me.TxtTransRef.Location = New System.Drawing.Point(712, 57)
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
		Me.TxtTransRef.Size = New System.Drawing.Size(45, 20)
		Me.TxtTransRef.TabIndex = 8
		Me.TxtTransRef.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtTransRef.Visible = False
		'
		'DocRef1
		'
		Me.DocRef1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.DocRef1.EnterMoveNextControl = True
		Me.DocRef1.Location = New System.Drawing.Point(758, 57)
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
		Me.DocRef1.Size = New System.Drawing.Size(74, 20)
		Me.DocRef1.TabIndex = 9
		Me.DocRef1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.DocRef1.Visible = False
		'
		'LblDocRef
		'
		Me.LblDocRef.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblDocRef.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblDocRef.Appearance.Options.UseFont = True
		Me.LblDocRef.Appearance.Options.UseForeColor = True
		Me.LblDocRef.Location = New System.Drawing.Point(770, 41)
		Me.LblDocRef.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblDocRef.Name = "LblDocRef"
		Me.LblDocRef.P_Defecto = CType(0, Byte)
		Me.LblDocRef.P_Edicion = -1
		Me.LblDocRef.Size = New System.Drawing.Size(44, 20)
		Me.LblDocRef.TabIndex = 775
		Me.LblDocRef.Text = "Doc Ref"
		Me.LblDocRef.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblDocRef.Visible = False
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
		Me.TxtConceptosDIAN.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(53, Byte), Integer))
		Me.TxtConceptosDIAN.Location = New System.Drawing.Point(640, 79)
		Me.TxtConceptosDIAN.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TxtConceptosDIAN.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TxtConceptosDIAN.Name = "TxtConceptosDIAN"
		Me.TxtConceptosDIAN.P_Edicion = -1
		Me.TxtConceptosDIAN.P_STT = Nothing
		Me.TxtConceptosDIAN.P_Tooltip = Nothing
		Me.TxtConceptosDIAN.PReadOnly = False
		Me.TxtConceptosDIAN.Size = New System.Drawing.Size(292, 20)
		Me.TxtConceptosDIAN.TabIndex = 10
		Me.TxtConceptosDIAN.Tabla = "TblConceptosNotasDIAN"
		Me.TxtConceptosDIAN.titulo = "&Notas DIAN"
		Me.TxtConceptosDIAN.Visible = False
		'
		'TblParametro1
		'
		Me.TblParametro1._EsConsulta = False
		Me.TblParametro1._EsGrid = False
		Me.TblParametro1._EsPersonaliza = False
		Me.TblParametro1._EsTactil = False
		Me.TblParametro1.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange
		Me.TblParametro1.BackColor = System.Drawing.Color.Transparent
		Me.TblParametro1.CampoClave1 = Nothing
		Me.TblParametro1.CampoDes = Nothing
		Me.TblParametro1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(53, Byte), Integer))
		Me.TblParametro1.Location = New System.Drawing.Point(6, 85)
		Me.TblParametro1.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblParametro1.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblParametro1.Name = "TblParametro1"
		Me.TblParametro1.P_Edicion = 1
		Me.TblParametro1.P_STT = Nothing
		Me.TblParametro1.P_Tooltip = Nothing
		Me.TblParametro1.PReadOnly = False
		Me.TblParametro1.Size = New System.Drawing.Size(361, 20)
		Me.TblParametro1.TabIndex = 6
		Me.TblParametro1.Tabla = "TblDocParametro1"
		Me.TblParametro1.titulo = "&Parametro1"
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
		Me.TblFDePagoDian.ForeColor = System.Drawing.Color.White
		Me.TblFDePagoDian.Location = New System.Drawing.Point(373, 43)
		Me.TblFDePagoDian.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblFDePagoDian.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblFDePagoDian.Name = "TblFDePagoDian"
		Me.TblFDePagoDian.P_Edicion = 1
		Me.TblFDePagoDian.P_STT = Nothing
		Me.TblFDePagoDian.P_Tooltip = Nothing
		Me.TblFDePagoDian.PReadOnly = False
		Me.TblFDePagoDian.Size = New System.Drawing.Size(291, 20)
		Me.TblFDePagoDian.TabIndex = 7
		Me.TblFDePagoDian.Tabla = "TblFormasDePagoDian"
		Me.TblFDePagoDian.titulo = "F. Pago"
		'
		'ChkExcentoIVa
		'
		Me.ChkExcentoIVa.DeshabilitaM = True
		Me.ChkExcentoIVa.Location = New System.Drawing.Point(372, 88)
		Me.ChkExcentoIVa.Name = "ChkExcentoIVa"
		Me.ChkExcentoIVa.P_Edicion = 1
		Me.ChkExcentoIVa.Properties.AutoHeight = False
		Me.ChkExcentoIVa.Properties.AutoWidth = True
		Me.ChkExcentoIVa.Properties.Caption = "Exento  De IVA"
		Me.ChkExcentoIVa.Size = New System.Drawing.Size(95, 19)
		Me.ChkExcentoIVa.TabIndex = 14
		Me.ChkExcentoIVa.TabStop = False
		'
		'LblVence
		'
		Me.LblVence.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblVence.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblVence.Appearance.Options.UseBackColor = True
		Me.LblVence.Appearance.Options.UseFont = True
		Me.LblVence.Location = New System.Drawing.Point(486, 64)
		Me.LblVence.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblVence.Name = "LblVence"
		Me.LblVence.P_Defecto = CType(0, Byte)
		Me.LblVence.P_Edicion = 1
		Me.LblVence.Size = New System.Drawing.Size(40, 20)
		Me.LblVence.TabIndex = 8
		Me.LblVence.Text = "Vence"
		Me.LblVence.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'DatVence
		'
		Me.DatVence.EditValue = Nothing
		Me.DatVence.EnterMoveNextControl = True
		Me.DatVence.Location = New System.Drawing.Point(538, 64)
		Me.DatVence.Name = "DatVence"
		Me.DatVence.P_Defecto = CType(0, Byte)
		Me.DatVence.P_HgiNavegar = Nothing
		Me.DatVence.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatVence.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatVence.Size = New System.Drawing.Size(87, 20)
		Me.DatVence.TabIndex = 12
		'
		'ChkCartera
		'
		Me.ChkCartera.DeshabilitaM = True
		Me.ChkCartera.Location = New System.Drawing.Point(372, 67)
		Me.ChkCartera.Name = "ChkCartera"
		Me.ChkCartera.P_Edicion = 1
		Me.ChkCartera.Properties.AutoHeight = False
		Me.ChkCartera.Properties.AutoWidth = True
		Me.ChkCartera.Properties.Caption = "Cartera"
		Me.ChkCartera.Size = New System.Drawing.Size(59, 19)
		Me.ChkCartera.TabIndex = 13
		'
		'LblNumDoc
		'
		Me.LblNumDoc.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblNumDoc.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblNumDoc.Appearance.Options.UseBackColor = True
		Me.LblNumDoc.Appearance.Options.UseFont = True
		Me.LblNumDoc.Appearance.Options.UseTextOptions = True
		Me.LblNumDoc.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.LblNumDoc.Dock = System.Windows.Forms.DockStyle.Right
		Me.LblNumDoc.Location = New System.Drawing.Point(968, 0)
		Me.LblNumDoc.MinimumSize = New System.Drawing.Size(0, 38)
		Me.LblNumDoc.Name = "LblNumDoc"
		Me.LblNumDoc.P_Defecto = CType(0, Byte)
		Me.LblNumDoc.P_Edicion = 1
		Me.LblNumDoc.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
		Me.LblNumDoc.Size = New System.Drawing.Size(45, 38)
		Me.LblNumDoc.TabIndex = 11
		Me.LblNumDoc.Text = "Doc"
		Me.LblNumDoc.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblNumDoc.Visible = False
		'
		'TxtDocumento
		'
		Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDocumento.Dock = System.Windows.Forms.DockStyle.Right
		Me.TxtDocumento.EnterMoveNextControl = True
		Me.TxtDocumento.Location = New System.Drawing.Point(1013, 0)
		Me.TxtDocumento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDocumento.Name = "TxtDocumento"
		Me.TxtDocumento.P_Defecto = CType(0, Byte)
		Me.TxtDocumento.P_Edicion = 1
		Me.TxtDocumento.P_HgiNavegar = Nothing
		Me.TxtDocumento.P_Muestra = False
		Me.TxtDocumento.P_Tabla = ""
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
		Me.TxtDocumento.Size = New System.Drawing.Size(164, 40)
		Me.TxtDocumento.TabIndex = 1
		Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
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
		Me.TblBodega.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TblBodega.Location = New System.Drawing.Point(6, 64)
		Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblBodega.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblBodega.Name = "TblBodega"
		Me.TblBodega.P_Edicion = 1
		Me.TblBodega.P_STT = Nothing
		Me.TblBodega.P_Tooltip = Nothing
		Me.TblBodega.PReadOnly = False
		Me.TblBodega.Size = New System.Drawing.Size(361, 24)
		Me.TblBodega.TabIndex = 5
		Me.TblBodega.Tabla = "TblBodegas"
		Me.TblBodega.titulo = "&Bodega"
		'
		'TblVendedor1
		'
		Me.TblVendedor1._EsConsulta = False
		Me.TblVendedor1._EsGrid = False
		Me.TblVendedor1._EsPersonaliza = False
		Me.TblVendedor1._EsTactil = False
		Me.TblVendedor1.BackColor = System.Drawing.Color.Transparent
		Me.TblVendedor1.CampoClave1 = Nothing
		Me.TblVendedor1.CampoDes = Nothing
		Me.TblVendedor1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TblVendedor1.Location = New System.Drawing.Point(6, 43)
		Me.TblVendedor1.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblVendedor1.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblVendedor1.Name = "TblVendedor1"
		Me.TblVendedor1.P_Edicion = 1
		Me.TblVendedor1.P_STT = Nothing
		Me.TblVendedor1.P_Tooltip = Nothing
		Me.TblVendedor1.PReadOnly = False
		Me.TblVendedor1.Size = New System.Drawing.Size(362, 24)
		Me.TblVendedor1.TabIndex = 4
		Me.TblVendedor1.Tabla = "TblVendedores"
		Me.TblVendedor1.titulo = "&Vendedor"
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
		Me.TblTercero.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TblTercero.Location = New System.Drawing.Point(6, 22)
		Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblTercero.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblTercero.Name = "TblTercero"
		Me.TblTercero.P_Edicion = 1
		Me.TblTercero.P_STT = Nothing
		Me.TblTercero.P_Tooltip = Nothing
		Me.TblTercero.PReadOnly = False
		Me.TblTercero.Size = New System.Drawing.Size(362, 24)
		Me.TblTercero.TabIndex = 3
		Me.TblTercero.Tabla = "TblTerceros"
		Me.TblTercero.titulo = "&Tercero"
		'
		'DatFecha
		'
		Me.DatFecha.Dock = System.Windows.Forms.DockStyle.Right
		Me.DatFecha.EditValue = New Date(2010, 10, 13, 16, 6, 34, 0)
		Me.DatFecha.EnterMoveNextControl = True
		Me.DatFecha.Location = New System.Drawing.Point(1177, 0)
		Me.DatFecha.MaximumSize = New System.Drawing.Size(183, 40)
		Me.DatFecha.MinimumSize = New System.Drawing.Size(183, 40)
		Me.DatFecha.Name = "DatFecha"
		Me.DatFecha.P_Defecto = CType(0, Byte)
		Me.DatFecha.P_HgiNavegar = Nothing
		Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFecha.Properties.Appearance.Options.UseFont = True
		Me.DatFecha.Properties.Appearance.Options.UseTextOptions = True
		Me.DatFecha.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFecha.Properties.ValidateOnEnterKey = True
		Me.DatFecha.Size = New System.Drawing.Size(183, 40)
		Me.DatFecha.TabIndex = 2
		'
		'TxtPorDescuento
		'
		Me.TxtPorDescuento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPorDescuento.EnterMoveNextControl = True
		Me.TxtPorDescuento.Location = New System.Drawing.Point(539, 85)
		Me.TxtPorDescuento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtPorDescuento.Name = "TxtPorDescuento"
		Me.TxtPorDescuento.P_Defecto = CType(1, Byte)
		Me.TxtPorDescuento.P_Edicion = 1
		Me.TxtPorDescuento.P_HgiNavegar = Nothing
		Me.TxtPorDescuento.P_Muestra = False
		Me.TxtPorDescuento.P_Tabla = ""
		Me.TxtPorDescuento.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtPorDescuento.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtPorDescuento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtPorDescuento.Properties.Appearance.Options.UseBackColor = True
		Me.TxtPorDescuento.Properties.Appearance.Options.UseFont = True
		Me.TxtPorDescuento.Properties.Appearance.Options.UseForeColor = True
		Me.TxtPorDescuento.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPorDescuento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtPorDescuento.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtPorDescuento.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtPorDescuento.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtPorDescuento.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtPorDescuento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtPorDescuento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtPorDescuento.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtPorDescuento.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtPorDescuento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtPorDescuento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtPorDescuento.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtPorDescuento.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtPorDescuento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPorDescuento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtPorDescuento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtPorDescuento.Properties.Mask.EditMask = "p2"
		Me.TxtPorDescuento.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtPorDescuento.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtPorDescuento.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtPorDescuento.Size = New System.Drawing.Size(86, 22)
		Me.TxtPorDescuento.TabIndex = 11
		Me.TxtPorDescuento.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
		'
		'LblPorDescuento
		'
		Me.LblPorDescuento.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblPorDescuento.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblPorDescuento.Appearance.Options.UseBackColor = True
		Me.LblPorDescuento.Appearance.Options.UseFont = True
		Me.LblPorDescuento.Location = New System.Drawing.Point(477, 85)
		Me.LblPorDescuento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblPorDescuento.Name = "LblPorDescuento"
		Me.LblPorDescuento.P_Defecto = CType(0, Byte)
		Me.LblPorDescuento.P_Edicion = 1
		Me.LblPorDescuento.Size = New System.Drawing.Size(53, 20)
		Me.LblPorDescuento.TabIndex = 12
		Me.LblPorDescuento.Text = "% Desc."
		Me.LblPorDescuento.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblTrRef
		'
		Me.LblTrRef.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblTrRef.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblTrRef.Appearance.Options.UseFont = True
		Me.LblTrRef.Appearance.Options.UseForeColor = True
		Me.LblTrRef.Location = New System.Drawing.Point(716, 41)
		Me.LblTrRef.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblTrRef.Name = "LblTrRef"
		Me.LblTrRef.P_Defecto = CType(0, Byte)
		Me.LblTrRef.P_Edicion = -1
		Me.LblTrRef.Size = New System.Drawing.Size(35, 20)
		Me.LblTrRef.TabIndex = 776
		Me.LblTrRef.Text = "Tr Ref"
		Me.LblTrRef.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblTrRef.Visible = False
		'
		'PanelBotones
		'
		Me.PanelBotones.Appearance.BackColor = System.Drawing.Color.Black
		Me.PanelBotones.Appearance.BackColor2 = System.Drawing.Color.Black
		Me.PanelBotones.Appearance.Options.UseBackColor = True
		Me.PanelBotones.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelBotones.Controls.Add(Me.BtnConvertirDoc)
		Me.PanelBotones.Controls.Add(Me.CmdDIAN)
		Me.PanelBotones.Controls.Add(Me.CmdSalir)
		Me.PanelBotones.Controls.Add(Me.CmdAbrirCajon)
		Me.PanelBotones.Controls.Add(Me.CmdComanda)
		Me.PanelBotones.Controls.Add(Me.CmdImprimirLote)
		Me.PanelBotones.Controls.Add(Me.CmdImprimir)
		Me.PanelBotones.Controls.Add(Me.HgiPrefactura)
		Me.PanelBotones.Controls.Add(Me.CmdPago)
		Me.PanelBotones.Controls.Add(Me.CmdEliminar)
		Me.PanelBotones.Controls.Add(Me.CmdAnular)
		Me.PanelBotones.Controls.Add(Me.CmdUnirDocs)
		Me.PanelBotones.Controls.Add(Me.CmdCongelar)
		Me.PanelBotones.Controls.Add(Me.CmdGrabar)
		Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelBotones.Location = New System.Drawing.Point(0, 139)
		Me.PanelBotones.Name = "PanelBotones"
		Me.PanelBotones.Size = New System.Drawing.Size(1360, 62)
		Me.PanelBotones.TabIndex = 1
		'
		'BtnConvertirDoc
		'
		Me.BtnConvertirDoc.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.BtnConvertirDoc.Appearance.Options.UseFont = True
		Me.BtnConvertirDoc.Cursor = System.Windows.Forms.Cursors.Hand
		Me.BtnConvertirDoc.DeshabilitaM = True
		Me.BtnConvertirDoc.Dock = System.Windows.Forms.DockStyle.Left
		Me.BtnConvertirDoc.Enabled = False
		Me.BtnConvertirDoc.ImageOptions.Image = CType(resources.GetObject("BtnConvertirDoc.ImageOptions.Image"), System.Drawing.Image)
		Me.BtnConvertirDoc.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnConvertirDoc.Location = New System.Drawing.Point(1079, 0)
		Me.BtnConvertirDoc.Name = "BtnConvertirDoc"
		Me.BtnConvertirDoc.Oculta = False
		Me.BtnConvertirDoc.P_Edicion = -1
		Me.BtnConvertirDoc.Size = New System.Drawing.Size(83, 62)
		ToolTipTitleItem1.Text = "Convertir en Factura Electrónica"
		SuperToolTip1.Items.Add(ToolTipTitleItem1)
		Me.BtnConvertirDoc.SuperTip = SuperToolTip1
		Me.BtnConvertirDoc.TabIndex = 194
		Me.BtnConvertirDoc.Text = "&Convertir FE"
		'
		'CmdDIAN
		'
		Me.CmdDIAN.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdDIAN.Appearance.Options.UseFont = True
		Me.CmdDIAN.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdDIAN.DeshabilitaM = True
		Me.CmdDIAN.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdDIAN.Enabled = False
		Me.CmdDIAN.ImageOptions.Image = CType(resources.GetObject("CmdDIAN.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdDIAN.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdDIAN.Location = New System.Drawing.Point(996, 0)
		Me.CmdDIAN.Name = "CmdDIAN"
		Me.CmdDIAN.Oculta = False
		Me.CmdDIAN.P_Edicion = -1
		Me.CmdDIAN.Size = New System.Drawing.Size(83, 62)
		Me.CmdDIAN.TabIndex = 193
		Me.CmdDIAN.Text = "&DIAN"
		Me.CmdDIAN.Visible = False
		'
		'CmdSalir
		'
		Me.CmdSalir.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdSalir.Appearance.Options.UseFont = True
		Me.CmdSalir.Appearance.Options.UseImage = True
		Me.CmdSalir.Appearance.Options.UseTextOptions = True
		Me.CmdSalir.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdSalir.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdSalir.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdSalir.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdSalir.DeshabilitaM = True
		Me.CmdSalir.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdSalir.ImageOptions.ImageIndex = 4
		Me.CmdSalir.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdSalir.Location = New System.Drawing.Point(913, 0)
		Me.CmdSalir.Name = "CmdSalir"
		Me.CmdSalir.Oculta = False
		Me.CmdSalir.P_Edicion = 1
		Me.CmdSalir.Size = New System.Drawing.Size(83, 62)
		Me.CmdSalir.TabIndex = 192
		Me.CmdSalir.Text = "&Salir "
		'
		'CmdAbrirCajon
		'
		Me.CmdAbrirCajon.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdAbrirCajon.Appearance.Options.UseFont = True
		Me.CmdAbrirCajon.Appearance.Options.UseImage = True
		Me.CmdAbrirCajon.Appearance.Options.UseTextOptions = True
		Me.CmdAbrirCajon.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdAbrirCajon.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdAbrirCajon.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdAbrirCajon.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdAbrirCajon.DeshabilitaM = True
		Me.CmdAbrirCajon.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdAbrirCajon.ImageOptions.ImageIndex = 3
		Me.CmdAbrirCajon.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdAbrirCajon.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdAbrirCajon.Location = New System.Drawing.Point(830, 0)
		Me.CmdAbrirCajon.Name = "CmdAbrirCajon"
		Me.CmdAbrirCajon.Oculta = False
		Me.CmdAbrirCajon.P_Edicion = 1
		Me.CmdAbrirCajon.Size = New System.Drawing.Size(83, 62)
		Me.CmdAbrirCajon.TabIndex = 191
		Me.CmdAbrirCajon.Text = "&Abrir Cajón <F2>"
		'
		'CmdComanda
		'
		Me.CmdComanda.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdComanda.Appearance.Options.UseFont = True
		Me.CmdComanda.Appearance.Options.UseImage = True
		Me.CmdComanda.Appearance.Options.UseTextOptions = True
		Me.CmdComanda.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdComanda.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdComanda.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdComanda.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdComanda.DeshabilitaM = True
		Me.CmdComanda.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdComanda.Enabled = False
		Me.CmdComanda.ImageOptions.Image = Global.HGInetFormularios.My.Resources.Resources.HGInetComanda
		Me.CmdComanda.ImageOptions.ImageIndex = 10
		Me.CmdComanda.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdComanda.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdComanda.Location = New System.Drawing.Point(747, 0)
		Me.CmdComanda.Name = "CmdComanda"
		Me.CmdComanda.Oculta = False
		Me.CmdComanda.P_Edicion = 3
		Me.CmdComanda.Size = New System.Drawing.Size(83, 62)
		Me.CmdComanda.TabIndex = 190
		Me.CmdComanda.Text = "&Comanda"
		Me.CmdComanda.Visible = False
		'
		'CmdImprimirLote
		'
		Me.CmdImprimirLote.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdImprimirLote.Appearance.Options.UseFont = True
		Me.CmdImprimirLote.DeshabilitaM = True
		Me.CmdImprimirLote.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdImprimirLote.Enabled = False
		Me.CmdImprimirLote.ImageOptions.Image = Global.HGInetFormularios.PrintRibbonControllerResource.RibbonPrintPreview_PrintLarge
		Me.CmdImprimirLote.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdImprimirLote.Location = New System.Drawing.Point(664, 0)
		Me.CmdImprimirLote.Name = "CmdImprimirLote"
		Me.CmdImprimirLote.Oculta = False
		Me.CmdImprimirLote.P_Edicion = 2
		Me.CmdImprimirLote.Size = New System.Drawing.Size(83, 62)
		Me.CmdImprimirLote.TabIndex = 189
		Me.CmdImprimirLote.Text = "&Lote"
		'
		'CmdImprimir
		'
		Me.CmdImprimir.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdImprimir.Appearance.Options.UseFont = True
		Me.CmdImprimir.Appearance.Options.UseImage = True
		Me.CmdImprimir.Appearance.Options.UseTextOptions = True
		Me.CmdImprimir.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdImprimir.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdImprimir.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdImprimir.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdImprimir.DeshabilitaM = True
		Me.CmdImprimir.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdImprimir.Enabled = False
		Me.CmdImprimir.ImageOptions.Image = Global.HGInetFormularios.PrintRibbonControllerResource.RibbonPrintPreview_PrintDirectLarge
		Me.CmdImprimir.ImageOptions.ImageIndex = 0
		Me.CmdImprimir.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdImprimir.Location = New System.Drawing.Point(581, 0)
		Me.CmdImprimir.Name = "CmdImprimir"
		Me.CmdImprimir.Oculta = False
		Me.CmdImprimir.P_Edicion = 1
		Me.CmdImprimir.Size = New System.Drawing.Size(83, 62)
		Me.CmdImprimir.TabIndex = 7
		Me.CmdImprimir.Text = "&Imprimir "
		'
		'HgiPrefactura
		'
		Me.HgiPrefactura.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiPrefactura.Appearance.Options.UseFont = True
		Me.HgiPrefactura.Appearance.Options.UseImage = True
		Me.HgiPrefactura.Appearance.Options.UseTextOptions = True
		Me.HgiPrefactura.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.HgiPrefactura.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.HgiPrefactura.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.HgiPrefactura.Cursor = System.Windows.Forms.Cursors.Hand
		Me.HgiPrefactura.DeshabilitaM = True
		Me.HgiPrefactura.Dock = System.Windows.Forms.DockStyle.Left
		Me.HgiPrefactura.Enabled = False
		Me.HgiPrefactura.ImageOptions.ImageIndex = 2
		Me.HgiPrefactura.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.HgiPrefactura.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.HgiPrefactura.Location = New System.Drawing.Point(498, 0)
		Me.HgiPrefactura.Name = "HgiPrefactura"
		Me.HgiPrefactura.Oculta = False
		Me.HgiPrefactura.P_Edicion = 1
		Me.HgiPrefactura.Size = New System.Drawing.Size(83, 62)
		Me.HgiPrefactura.TabIndex = 6
		Me.HgiPrefactura.Text = "&Prefactura"
		Me.HgiPrefactura.Visible = False
		'
		'CmdPago
		'
		Me.CmdPago.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdPago.Appearance.Options.UseFont = True
		Me.CmdPago.Appearance.Options.UseImage = True
		Me.CmdPago.Appearance.Options.UseTextOptions = True
		Me.CmdPago.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdPago.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdPago.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdPago.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdPago.DeshabilitaM = True
		Me.CmdPago.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdPago.Enabled = False
		Me.CmdPago.ImageOptions.ImageIndex = 1
		Me.CmdPago.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdPago.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdPago.Location = New System.Drawing.Point(415, 0)
		Me.CmdPago.Name = "CmdPago"
		Me.CmdPago.Oculta = False
		Me.CmdPago.P_Edicion = 1
		Me.CmdPago.Size = New System.Drawing.Size(83, 62)
		Me.CmdPago.TabIndex = 5
		Me.CmdPago.Text = "&Pago"
		'
		'CmdEliminar
		'
		Me.CmdEliminar.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdEliminar.Appearance.Options.UseFont = True
		Me.CmdEliminar.Appearance.Options.UseImage = True
		Me.CmdEliminar.Appearance.Options.UseTextOptions = True
		Me.CmdEliminar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdEliminar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdEliminar.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdEliminar.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdEliminar.DeshabilitaM = True
		Me.CmdEliminar.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdEliminar.Enabled = False
		Me.CmdEliminar.ImageOptions.Image = Global.HGInetFormularios.XRDesignRibbonControllerResource.RibbonUserDesigner_HtmlStopLarge
		Me.CmdEliminar.ImageOptions.ImageIndex = 0
		Me.CmdEliminar.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdEliminar.Location = New System.Drawing.Point(332, 0)
		Me.CmdEliminar.Name = "CmdEliminar"
		Me.CmdEliminar.Oculta = False
		Me.CmdEliminar.P_Edicion = 1
		Me.CmdEliminar.Size = New System.Drawing.Size(83, 62)
		Me.CmdEliminar.TabIndex = 4
		Me.CmdEliminar.Text = "&Eliminar"
		'
		'CmdAnular
		'
		Me.CmdAnular.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdAnular.Appearance.Options.UseFont = True
		Me.CmdAnular.Appearance.Options.UseImage = True
		Me.CmdAnular.Appearance.Options.UseTextOptions = True
		Me.CmdAnular.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdAnular.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdAnular.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdAnular.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdAnular.DeshabilitaM = True
		Me.CmdAnular.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdAnular.Enabled = False
		Me.CmdAnular.ImageOptions.Image = Global.HGInetFormularios.XRDesignRibbonControllerResource.RibbonUserDesigner_CutLarge
		Me.CmdAnular.ImageOptions.ImageIndex = 0
		Me.CmdAnular.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdAnular.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdAnular.Location = New System.Drawing.Point(249, 0)
		Me.CmdAnular.Name = "CmdAnular"
		Me.CmdAnular.Oculta = False
		Me.CmdAnular.P_Edicion = 1
		Me.CmdAnular.Size = New System.Drawing.Size(83, 62)
		Me.CmdAnular.TabIndex = 3
		Me.CmdAnular.Text = "&Anular"
		'
		'CmdUnirDocs
		'
		Me.CmdUnirDocs.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdUnirDocs.Appearance.Options.UseFont = True
		Me.CmdUnirDocs.Appearance.Options.UseImage = True
		Me.CmdUnirDocs.Appearance.Options.UseTextOptions = True
		Me.CmdUnirDocs.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdUnirDocs.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdUnirDocs.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdUnirDocs.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdUnirDocs.DeshabilitaM = True
		Me.CmdUnirDocs.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdUnirDocs.Enabled = False
		Me.CmdUnirDocs.ImageOptions.ImageIndex = 0
		Me.CmdUnirDocs.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdUnirDocs.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdUnirDocs.Location = New System.Drawing.Point(166, 0)
		Me.CmdUnirDocs.Name = "CmdUnirDocs"
		Me.CmdUnirDocs.Oculta = False
		Me.CmdUnirDocs.P_Edicion = 1
		Me.CmdUnirDocs.Size = New System.Drawing.Size(83, 62)
		Me.CmdUnirDocs.TabIndex = 2
		Me.CmdUnirDocs.TabStop = False
		Me.CmdUnirDocs.Text = "&Unir Docs"
		Me.CmdUnirDocs.Visible = False
		'
		'CmdCongelar
		'
		Me.CmdCongelar.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdCongelar.Appearance.Options.UseFont = True
		Me.CmdCongelar.Appearance.Options.UseTextOptions = True
		Me.CmdCongelar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdCongelar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdCongelar.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdCongelar.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdCongelar.DeshabilitaM = True
		Me.CmdCongelar.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdCongelar.Enabled = False
		Me.CmdCongelar.ImageOptions.ImageIndex = 6
		Me.CmdCongelar.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdCongelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdCongelar.Location = New System.Drawing.Point(83, 0)
		Me.CmdCongelar.Name = "CmdCongelar"
		Me.CmdCongelar.Oculta = False
		Me.CmdCongelar.P_Edicion = 1
		Me.CmdCongelar.Size = New System.Drawing.Size(83, 62)
		Me.CmdCongelar.TabIndex = 1
		Me.CmdCongelar.Text = "&Congelar"
		Me.CmdCongelar.Visible = False
		'
		'CmdGrabar
		'
		Me.CmdGrabar.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdGrabar.Appearance.Options.UseFont = True
		Me.CmdGrabar.Appearance.Options.UseTextOptions = True
		Me.CmdGrabar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdGrabar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdGrabar.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdGrabar.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdGrabar.DeshabilitaM = True
		Me.CmdGrabar.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdGrabar.Enabled = False
		Me.CmdGrabar.ImageOptions.Image = Global.HGInetFormularios.XRDesignRibbonControllerResource.RibbonUserDesigner_SaveFileLarge
		Me.CmdGrabar.ImageOptions.ImageIndex = 0
		Me.CmdGrabar.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdGrabar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdGrabar.Location = New System.Drawing.Point(0, 0)
		Me.CmdGrabar.Name = "CmdGrabar"
		Me.CmdGrabar.Oculta = False
		Me.CmdGrabar.P_Edicion = 1
		Me.CmdGrabar.Size = New System.Drawing.Size(83, 62)
		Me.CmdGrabar.TabIndex = 0
		Me.CmdGrabar.Text = "&Grabar"
		'
		'DigitalBackgroundLayerComponent1
		'
		Me.DigitalBackgroundLayerComponent1.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(436.475!, 150.0!)
		Me.DigitalBackgroundLayerComponent1.Name = "b1"
		Me.DigitalBackgroundLayerComponent1.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
		Me.DigitalBackgroundLayerComponent1.ZOrder = 1000
		'
		'LabelControl1
		'
		Me.LabelControl1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LabelControl1.Appearance.Options.UseBackColor = True
		Me.LabelControl1.Appearance.Options.UseFont = True
		Me.LabelControl1.Appearance.Options.UseTextOptions = True
		Me.LabelControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.LabelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LabelControl1.Location = New System.Drawing.Point(13, 79)
		Me.LabelControl1.Name = "LabelControl1"
		Me.LabelControl1.Size = New System.Drawing.Size(250, 19)
		Me.LabelControl1.TabIndex = 0
		Me.LabelControl1.Text = "TOTAL"
		'
		'Timer1
		'
		Me.Timer1.Enabled = True
		Me.Timer1.Interval = 1000
		'
		'DxErrorProvider1
		'
		Me.DxErrorProvider1.ContainerControl = Me
		'
		'TxtTotal
		'
		Me.TxtTotal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.TxtTotal.EnterMoveNextControl = True
		Me.TxtTotal.Location = New System.Drawing.Point(27, 97)
		Me.TxtTotal.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtTotal.Name = "TxtTotal"
		Me.TxtTotal.P_Defecto = CType(1, Byte)
		Me.TxtTotal.P_Edicion = 1
		Me.TxtTotal.P_HgiNavegar = Nothing
		Me.TxtTotal.P_Muestra = False
		Me.TxtTotal.P_Tabla = ""
		Me.TxtTotal.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtTotal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtTotal.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtTotal.Properties.Appearance.Options.UseBackColor = True
		Me.TxtTotal.Properties.Appearance.Options.UseFont = True
		Me.TxtTotal.Properties.Appearance.Options.UseForeColor = True
		Me.TxtTotal.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTotal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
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
		Me.TxtTotal.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTotal.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTotal.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtTotal.Size = New System.Drawing.Size(98, 22)
		Me.TxtTotal.TabIndex = 218
		Me.TxtTotal.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtTotal.Visible = False
		'
		'FrmDocumentosPos
		'
		Me.Appearance.BackColor = System.Drawing.Color.White
		Me.Appearance.Options.UseBackColor = True
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(1360, 647)
		Me.Controls.Add(Me.Panel2)
		Me.Controls.Add(Me.PanelBotones)
		Me.Controls.Add(Me.PanelInferior)
		Me.Controls.Add(Me.Panel4)
		Me.Controls.Add(Me.Panel1)
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmDocumentosPos"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "+"
		Me.TopMost = True
		Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
		CType(Me.Panel1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel1.ResumeLayout(False)
		Me.Panel1.PerformLayout()
		CType(Me.Panel2, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel2.ResumeLayout(False)
		CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelInferior, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelInferior.ResumeLayout(False)
		Me.Panel6.ResumeLayout(False)
		CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel5.ResumeLayout(False)
		Me.Panel5.PerformLayout()
		CType(Me.Observaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel3.ResumeLayout(False)
		Me.Panel3.PerformLayout()
		CType(Me.TxtRetIva.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValorPar1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtRetCree.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtRetFte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtImpuesto1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtPuntos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtNeto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Cambio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Pago.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtIva1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtSubTotal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ControlTotal.ResumeLayout(False)
		CType(Me.DgTotal, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DigitalBackgroundLayerComponent3, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.LabelComponent1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Panel4, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel4.ResumeLayout(False)
		Me.Panel4.PerformLayout()
		CType(Me.TxtTransRef.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DocRef1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkExcentoIVa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatVence.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatVence.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkCartera.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtPorDescuento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelBotones.ResumeLayout(False)
		CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Friend WithEvents Panel1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents Panel2 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelInferior As DevExpress.XtraEditors.PanelControl
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel12 As FworkHgi.HgiLabel
    Friend WithEvents TxtPorDescuento As FworkHgi.HgiText
    Friend WithEvents LblPorDescuento As FworkHgi.HgiLabel
    Public WithEvents Panel4 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelBotones As DevExpress.XtraEditors.PanelControl
    Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
    Friend WithEvents CmdAnular As FworkHgi.HgiBoton
    Friend WithEvents CmdUnirDocs As FworkHgi.HgiBoton
    Friend WithEvents CmdCongelar As FworkHgi.HgiBoton
    Friend WithEvents Observaciones As FworkHgi.HgiMemoText
    Private WithEvents DigitalBackgroundLayerComponent1 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Private WithEvents DigitalBackgroundLayerComponent2 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CmdPago As FworkHgi.HgiBoton
    Friend WithEvents CmdEliminar As FworkHgi.HgiBoton
    Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
    Friend WithEvents HgiPrefactura As FworkHgi.HgiBoton
    Public WithEvents ColeccionImagenes As DevExpress.Utils.ImageCollection
    Friend WithEvents TxtValor As FworkHgi.HgiText
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents TxtIva1 As FworkHgi.HgiText
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents TxtSubTotal As FworkHgi.HgiText
    Friend WithEvents TxtDescuento As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents CmdEstadoCaja1 As FworkHgi.HgiBoton
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents HgiLabel14 As FworkHgi.HgiLabel
    Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
    Friend WithEvents TblVendedor1 As FworkHgi.HgiComboTabla
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Public WithEvents ControlTotal As DevExpress.XtraGauges.Win.GaugeControl
    Private WithEvents DigitalBackgroundLayerComponent3 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Private WithEvents LabelComponent1 As DevExpress.XtraGauges.Win.Base.LabelComponent
    Public WithEvents TblBodega As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel13 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents DgTotal As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalGauge
    Friend WithEvents LblExistencia1 As FworkHgi.HgiLabel
    Public WithEvents LblUsuario As FworkHgi.HgiLabel
    Public WithEvents LblCaja As FworkHgi.HgiLabel
    Public WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Cambio As FworkHgi.HgiText
    Friend WithEvents Pago As FworkHgi.HgiText
    Public WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents ChkCartera As FworkHgi.HgiCheck
    Friend WithEvents LblVence As FworkHgi.HgiLabel
    Friend WithEvents DatVence As FworkHgi.HgiFecha
    Friend WithEvents TxtNeto As FworkHgi.HgiText
    Friend WithEvents LblPuntos As FworkHgi.HgiLabel
    Friend WithEvents TxtPuntos As FworkHgi.HgiText
    Friend WithEvents LblImpuesto1 As FworkHgi.HgiLabel
    Friend WithEvents TxtImpuesto1 As FworkHgi.HgiText
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtRetCree As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtRetFte As FworkHgi.HgiText
    Friend WithEvents TxtValorPar1 As FworkHgi.HgiText
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents TxtRetIva As FworkHgi.HgiText
    Friend WithEvents ChkExcentoIVa As FworkHgi.HgiCheck
    Friend WithEvents TblFDePagoDian As FworkHgi.HgiComboTabla
    Friend WithEvents TblParametro1 As FworkHgi.HgiComboTabla
    Friend WithEvents TxtConceptosDIAN As FworkHgi.HgiComboTabla
    Friend WithEvents TxtTransRef As FworkHgi.HgiText
    Friend WithEvents DocRef1 As FworkHgi.HgiText
    Friend WithEvents LblDocRef As FworkHgi.HgiLabel
    Friend WithEvents LblTrRef As FworkHgi.HgiLabel
    Friend WithEvents LblNumDoc As FworkHgi.HgiLabel
    Friend WithEvents TxtDocumento As FworkHgi.HgiText
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents LblValorPar1 As FworkHgi.HgiLabel
    Friend WithEvents BtnConvertirDoc As FworkHgi.HgiBoton
    Friend WithEvents CmdDIAN As FworkHgi.HgiBoton
    Friend WithEvents CmdSalir As FworkHgi.HgiBoton
    Friend WithEvents CmdAbrirCajon As FworkHgi.HgiBoton
    Friend WithEvents CmdComanda As FworkHgi.HgiBoton
    Friend WithEvents CmdImprimirLote As FworkHgi.HgiBoton
    Friend WithEvents CmdCerrarCaja As FworkHgi.HgiBoton
    Friend WithEvents CmdRetiro As FworkHgi.HgiBoton
    Friend WithEvents CmdRecaudos As FworkHgi.HgiBoton
	Friend WithEvents TxtTotal As FworkHgi.HgiText
End Class
