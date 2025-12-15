<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmImpLote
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmImpLote))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.SpinDesde = New DevExpress.XtraEditors.SpinEdit()
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.HgiDestino = New DevExpress.XtraEditors.ImageComboBoxEdit()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.Label11 = New System.Windows.Forms.Label()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.GrOpciones = New System.Windows.Forms.GroupBox()
        Me.chkEnviaAnexo = New FworkHgi.HgiCheck()
        Me.HgiCheckSolicitarImpresora = New FworkHgi.HgiCheck()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.HgiBtnSolicitarRuta = New FworkHgi.HgiBoton()
        Me.HgiTextRuta = New FworkHgi.HgiText()
        Me.HgiCMFormato = New FworkHgi.HgiComboMultiple()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GbFiltros = New System.Windows.Forms.GroupBox()
        Me.TblCiudad = New FworkHgi.HgiComboTabla()
        Me.RgTipoRango = New FworkHgi.HgiRadioGrupo()
        Me.TblVendedor = New FworkHgi.HgiComboTabla()
        Me.ChkOpcion3 = New FworkHgi.HgiCheck()
        Me.ChkOpcion2 = New FworkHgi.HgiCheck()
        Me.ChkOpcion1 = New FworkHgi.HgiCheck()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.SpinHasta = New DevExpress.XtraEditors.SpinEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.SpinDesde.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiDestino.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrOpciones.SuspendLayout()
        CType(Me.chkEnviaAnexo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiCheckSolicitarImpresora.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextRuta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiCMFormato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.GbFiltros.SuspendLayout()
        CType(Me.RgTipoRango.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkOpcion3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkOpcion2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkOpcion1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpinHasta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SpinDesde
        '
        Me.SpinDesde.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpinDesde.EnterMoveNextControl = True
        Me.SpinDesde.Location = New System.Drawing.Point(270, 154)
        Me.SpinDesde.Name = "SpinDesde"
        Me.SpinDesde.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SpinDesde.Properties.Appearance.Options.UseFont = True
        Me.SpinDesde.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpinDesde.Properties.Mask.EditMask = "d"
        Me.SpinDesde.Size = New System.Drawing.Size(102, 22)
        Me.SpinDesde.TabIndex = 10
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnAceptar.ImageOptions.Image = CType(resources.GetObject("BtnAceptar.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnAceptar.Location = New System.Drawing.Point(103, 6)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
        Me.BtnAceptar.TabIndex = 0
        Me.BtnAceptar.Text = "Aceptar"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCancelar.ImageOptions.Image = CType(resources.GetObject("BtnCancelar.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnCancelar.Location = New System.Drawing.Point(242, 6)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(93, 35)
        Me.BtnCancelar.TabIndex = 1
        Me.BtnCancelar.Text = "Cancelar"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(230, 157)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(35, 16)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Desde"
        '
        'LblTitulo
        '
        Me.LblTitulo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LblTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo.Appearance.Options.UseBackColor = True
        Me.LblTitulo.Appearance.Options.UseFont = True
        Me.LblTitulo.Appearance.Options.UseTextOptions = True
        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.LblTitulo.Location = New System.Drawing.Point(6, 4)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(418, 30)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "IMPRESIÓN EN LOTE"
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(34, 49)
        Me.Label6.Name = "Label6"
        Me.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label6.Size = New System.Drawing.Size(82, 19)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Destino"
        '
        'HgiDestino
        '
        Me.HgiDestino.EditValue = "0"
        Me.HgiDestino.EnterMoveNextControl = True
        Me.HgiDestino.Location = New System.Drawing.Point(174, 47)
        Me.HgiDestino.Name = "HgiDestino"
        Me.HgiDestino.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiDestino.Properties.Appearance.Options.UseFont = True
        Me.HgiDestino.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HgiDestino.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiDestino.Properties.LargeImages = Me.ImageCollection2
        Me.HgiDestino.Size = New System.Drawing.Size(184, 20)
        Me.HgiDestino.TabIndex = 3
        '
        'ImageCollection2
        '
        Me.ImageCollection2.ImageStream = CType(resources.GetObject("ImageCollection2.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection2.Images.SetKeyName(0, "RibbonUserDesigner_ZoomLarge.png")
        Me.ImageCollection2.Images.SetKeyName(1, "RibbonPrintPreview_PrintDirectLarge.png")
        Me.ImageCollection2.Images.SetKeyName(2, "RibbonPrintPreview_ExportPdfLarge.png")
        Me.ImageCollection2.Images.SetKeyName(3, "RibbonPrintPreview_ExportGraphicLarge.png")
        Me.ImageCollection2.Images.SetKeyName(4, "HGIgestioncorreos.png")
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label11.Location = New System.Drawing.Point(34, 22)
        Me.Label11.Name = "Label11"
        Me.Label11.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label11.Size = New System.Drawing.Size(121, 17)
        Me.Label11.TabIndex = 0
        Me.Label11.Text = "Formato Impresión"
        '
        'FolderBrowserDialog1
        '
        Me.FolderBrowserDialog1.Description = "Selecionar Ruta"
        '
        'GrOpciones
        '
        Me.GrOpciones.BackColor = System.Drawing.Color.Transparent
        Me.GrOpciones.Controls.Add(Me.chkEnviaAnexo)
        Me.GrOpciones.Controls.Add(Me.HgiCheckSolicitarImpresora)
        Me.GrOpciones.Controls.Add(Me.Label1)
        Me.GrOpciones.Controls.Add(Me.HgiBtnSolicitarRuta)
        Me.GrOpciones.Controls.Add(Me.HgiTextRuta)
        Me.GrOpciones.Controls.Add(Me.HgiCMFormato)
        Me.GrOpciones.Controls.Add(Me.Label11)
        Me.GrOpciones.Controls.Add(Me.Label6)
        Me.GrOpciones.Controls.Add(Me.HgiDestino)
        Me.GrOpciones.Location = New System.Drawing.Point(14, 243)
        Me.GrOpciones.Name = "GrOpciones"
        Me.GrOpciones.Size = New System.Drawing.Size(401, 123)
        Me.GrOpciones.TabIndex = 6
        Me.GrOpciones.TabStop = False
        Me.GrOpciones.Text = "Opciones"
        '
        'chkEnviaAnexo
        '
        Me.chkEnviaAnexo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkEnviaAnexo.DeshabilitaM = True
        Me.chkEnviaAnexo.Location = New System.Drawing.Point(159, 105)
        Me.chkEnviaAnexo.Name = "chkEnviaAnexo"
        Me.chkEnviaAnexo.P_Edicion = 1
        Me.chkEnviaAnexo.Properties.AutoHeight = False
        Me.chkEnviaAnexo.Properties.AutoWidth = True
        Me.chkEnviaAnexo.Properties.Caption = "Enviar Anexos"
        Me.chkEnviaAnexo.Size = New System.Drawing.Size(91, 19)
        ToolTipTitleItem1.Text = "Enviar Anexos"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Si el documento tiene anexos, los envia adjunto en el correo"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.chkEnviaAnexo.SuperTip = SuperToolTip1
        Me.chkEnviaAnexo.TabIndex = 8
        Me.chkEnviaAnexo.Visible = False
        '
        'HgiCheckSolicitarImpresora
        '
        Me.HgiCheckSolicitarImpresora.DeshabilitaM = True
        Me.HgiCheckSolicitarImpresora.Location = New System.Drawing.Point(172, 108)
        Me.HgiCheckSolicitarImpresora.Name = "HgiCheckSolicitarImpresora"
        Me.HgiCheckSolicitarImpresora.P_Edicion = 1
        Me.HgiCheckSolicitarImpresora.Properties.AutoHeight = False
        Me.HgiCheckSolicitarImpresora.Properties.AutoWidth = True
        Me.HgiCheckSolicitarImpresora.Properties.Caption = "Solicitar Impresora"
        Me.HgiCheckSolicitarImpresora.Size = New System.Drawing.Size(111, 19)
        Me.HgiCheckSolicitarImpresora.TabIndex = 6
        Me.HgiCheckSolicitarImpresora.Visible = False
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(34, 80)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(57, 19)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Ruta Destino"
        '
        'HgiBtnSolicitarRuta
        '
        Me.HgiBtnSolicitarRuta.DeshabilitaM = True
        Me.HgiBtnSolicitarRuta.Location = New System.Drawing.Point(366, 80)
        Me.HgiBtnSolicitarRuta.Name = "HgiBtnSolicitarRuta"
        Me.HgiBtnSolicitarRuta.Oculta = False
        Me.HgiBtnSolicitarRuta.P_Edicion = 1
        Me.HgiBtnSolicitarRuta.Size = New System.Drawing.Size(25, 20)
        Me.HgiBtnSolicitarRuta.TabIndex = 7
        Me.HgiBtnSolicitarRuta.TabStop = False
        Me.HgiBtnSolicitarRuta.Text = "..."
        '
        'HgiTextRuta
        '
        Me.HgiTextRuta.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextRuta.EnterMoveNextControl = True
        Me.HgiTextRuta.Location = New System.Drawing.Point(95, 79)
        Me.HgiTextRuta.Name = "HgiTextRuta"
        Me.HgiTextRuta.P_Defecto = CType(0, Byte)
        Me.HgiTextRuta.P_Edicion = 1
        Me.HgiTextRuta.P_HgiNavegar = Nothing
        Me.HgiTextRuta.P_Muestra = True
        Me.HgiTextRuta.P_Tabla = ""
        Me.HgiTextRuta.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextRuta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextRuta.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextRuta.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextRuta.Properties.ReadOnly = True
        Me.HgiTextRuta.Size = New System.Drawing.Size(265, 20)
        Me.HgiTextRuta.TabIndex = 5
        Me.HgiTextRuta.TabStop = False
        Me.HgiTextRuta.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiCMFormato
        '
        Me.HgiCMFormato.EnterMoveNextControl = True
        Me.HgiCMFormato.Location = New System.Drawing.Point(174, 19)
        Me.HgiCMFormato.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiCMFormato.Name = "HgiCMFormato"
        Me.HgiCMFormato.P_Defecto = CType(0, Byte)
        Me.HgiCMFormato.P_Edicion = 1
        Me.HgiCMFormato.P_HgiNavegar = Nothing
        Me.HgiCMFormato.P_OcultarColumna0 = False
        Me.HgiCMFormato.P_OcultarColumna2 = True
        Me.HgiCMFormato.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiCMFormato.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiCMFormato.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiCMFormato.Properties.Appearance.Options.UseBackColor = True
        Me.HgiCMFormato.Properties.Appearance.Options.UseFont = True
        Me.HgiCMFormato.Properties.Appearance.Options.UseForeColor = True
        Me.HgiCMFormato.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiCMFormato.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiCMFormato.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiCMFormato.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiCMFormato.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiCMFormato.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiCMFormato.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiCMFormato.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiCMFormato.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.HgiCMFormato.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiCMFormato.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiCMFormato.Size = New System.Drawing.Size(184, 22)
        Me.HgiCMFormato.TabIndex = 14
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.BtnCancelar)
        Me.Panel1.Controls.Add(Me.BtnAceptar)
        Me.Panel1.Location = New System.Drawing.Point(6, 368)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(418, 50)
        Me.Panel1.TabIndex = 7
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(6, 4)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(418, 414)
        Me.Label2.TabIndex = 10
        '
        'GbFiltros
        '
        Me.GbFiltros.BackColor = System.Drawing.Color.Transparent
        Me.GbFiltros.Controls.Add(Me.TblCiudad)
        Me.GbFiltros.Location = New System.Drawing.Point(14, 34)
        Me.GbFiltros.Name = "GbFiltros"
        Me.GbFiltros.Size = New System.Drawing.Size(401, 115)
        Me.GbFiltros.TabIndex = 37
        Me.GbFiltros.TabStop = False
        '
        'TblCiudad
        '
        Me.TblCiudad._EsConsulta = False
        Me.TblCiudad._EsGrid = False
        Me.TblCiudad._EsPersonaliza = False
        Me.TblCiudad._EsTactil = False
        Me.TblCiudad.BackColor = System.Drawing.Color.Transparent
        Me.TblCiudad.CampoClave1 = Nothing
        Me.TblCiudad.CampoDes = Nothing
        Me.TblCiudad.Location = New System.Drawing.Point(14, 58)
        Me.TblCiudad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCiudad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCiudad.Name = "TblCiudad"
        Me.TblCiudad.P_Edicion = -1
        Me.TblCiudad.P_STT = Nothing
        Me.TblCiudad.P_Tooltip = Nothing
        Me.TblCiudad.PReadOnly = False
        Me.TblCiudad.Size = New System.Drawing.Size(362, 20)
        Me.TblCiudad.TabIndex = 4
        Me.TblCiudad.Tabla = "TblCiudades"
        Me.TblCiudad.titulo = "Ciudad Terc."
        '
        'RgTipoRango
        '
        Me.RgTipoRango.DeshabilitaM = True
        Me.RgTipoRango.Location = New System.Drawing.Point(16, 154)
        Me.RgTipoRango.Name = "RgTipoRango"
        Me.RgTipoRango.P_Edicion = 3
        Me.RgTipoRango.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgTipoRango.Properties.Appearance.Options.UseBackColor = True
        Me.RgTipoRango.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(Nothing, "Por Consecutivos"), New DevExpress.XtraEditors.Controls.RadioGroupItem(Nothing, "Por Fechas")})
        Me.RgTipoRango.Size = New System.Drawing.Size(112, 40)
        ToolTipItem2.Text = "Indica si la impresión se realizará por rango de consecutivos o por rango de fech" &
    "as"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.RgTipoRango.SuperTip = SuperToolTip2
        Me.RgTipoRango.TabIndex = 159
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
        Me.TblVendedor.Location = New System.Drawing.Point(28, 116)
        Me.TblVendedor.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblVendedor.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblVendedor.Name = "TblVendedor"
        Me.TblVendedor.P_Edicion = 1
        Me.TblVendedor.P_STT = Nothing
        Me.TblVendedor.P_Tooltip = Nothing
        Me.TblVendedor.PReadOnly = False
        Me.TblVendedor.Size = New System.Drawing.Size(362, 22)
        Me.TblVendedor.TabIndex = 5
        Me.TblVendedor.Tabla = "TblVendedores"
        Me.TblVendedor.titulo = "&Vendedor"
        '
        'ChkOpcion3
        '
        Me.ChkOpcion3.DeshabilitaM = True
        Me.ChkOpcion3.Location = New System.Drawing.Point(12, 233)
        Me.ChkOpcion3.Name = "ChkOpcion3"
        Me.ChkOpcion3.P_Edicion = -1
        Me.ChkOpcion3.Properties.AutoHeight = False
        Me.ChkOpcion3.Properties.AutoWidth = True
        Me.ChkOpcion3.Properties.Caption = "Opcion3"
        Me.ChkOpcion3.Size = New System.Drawing.Size(61, 19)
        Me.ChkOpcion3.TabIndex = 9
        Me.ChkOpcion3.Visible = False
        '
        'ChkOpcion2
        '
        Me.ChkOpcion2.DeshabilitaM = True
        Me.ChkOpcion2.Location = New System.Drawing.Point(12, 216)
        Me.ChkOpcion2.Name = "ChkOpcion2"
        Me.ChkOpcion2.P_Edicion = -1
        Me.ChkOpcion2.Properties.AutoHeight = False
        Me.ChkOpcion2.Properties.AutoWidth = True
        Me.ChkOpcion2.Properties.Caption = "Opcion2"
        Me.ChkOpcion2.Size = New System.Drawing.Size(61, 19)
        Me.ChkOpcion2.TabIndex = 8
        Me.ChkOpcion2.Visible = False
        '
        'ChkOpcion1
        '
        Me.ChkOpcion1.DeshabilitaM = True
        Me.ChkOpcion1.Location = New System.Drawing.Point(12, 200)
        Me.ChkOpcion1.Name = "ChkOpcion1"
        Me.ChkOpcion1.P_Edicion = -1
        Me.ChkOpcion1.Properties.AutoHeight = False
        Me.ChkOpcion1.Properties.AutoWidth = True
        Me.ChkOpcion1.Properties.Caption = "Opcion1"
        Me.ChkOpcion1.Size = New System.Drawing.Size(61, 19)
        Me.ChkOpcion1.TabIndex = 5
        Me.ChkOpcion1.Visible = False
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(212, 204)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 36
        Me.Intervalo.Visible = False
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
        Me.TblTercero.Location = New System.Drawing.Point(28, 69)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = -1
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(362, 22)
        Me.TblTercero.TabIndex = 3
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "&Tercero"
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
        Me.TblTransaccion.Location = New System.Drawing.Point(28, 46)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = -1
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(362, 24)
        Me.TblTransaccion.TabIndex = 2
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "&Transacción"
        '
        'SpinHasta
        '
        Me.SpinHasta.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpinHasta.EnterMoveNextControl = True
        Me.SpinHasta.Location = New System.Drawing.Point(270, 179)
        Me.SpinHasta.Name = "SpinHasta"
        Me.SpinHasta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SpinHasta.Properties.Appearance.Options.UseFont = True
        Me.SpinHasta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpinHasta.Properties.Mask.EditMask = "d"
        Me.SpinHasta.Size = New System.Drawing.Size(102, 22)
        Me.SpinHasta.TabIndex = 12
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(233, 185)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(32, 16)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Hasta"
        '
        'FrmImpLote
        '
        Me.Appearance.BorderColor = System.Drawing.Color.Black
        Me.Appearance.Options.UseBorderColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(458, 454)
        Me.ControlBox = False
        Me.Controls.Add(Me.RgTipoRango)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.SpinDesde)
        Me.Controls.Add(Me.TblVendedor)
        Me.Controls.Add(Me.ChkOpcion3)
        Me.Controls.Add(Me.SpinHasta)
        Me.Controls.Add(Me.ChkOpcion2)
        Me.Controls.Add(Me.ChkOpcion1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.GrOpciones)
        Me.Controls.Add(Me.LblTitulo)
        Me.Controls.Add(Me.Intervalo)
        Me.Controls.Add(Me.TblTercero)
        Me.Controls.Add(Me.TblTransaccion)
        Me.Controls.Add(Me.GbFiltros)
        Me.Controls.Add(Me.Label2)
        Me.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "FrmImpLote"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.SpinDesde.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiDestino.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrOpciones.ResumeLayout(False)
        Me.GrOpciones.PerformLayout()
        CType(Me.chkEnviaAnexo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiCheckSolicitarImpresora.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextRuta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiCMFormato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.GbFiltros.ResumeLayout(False)
        CType(Me.RgTipoRango.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkOpcion3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkOpcion2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkOpcion1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpinHasta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SpinDesde As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents Label11 As System.Windows.Forms.Label
    Public WithEvents HgiDestino As DevExpress.XtraEditors.ImageComboBoxEdit
    Public WithEvents HgiCMFormato As FworkHgi.HgiComboMultiple
    Friend WithEvents HgiTextRuta As FworkHgi.HgiText
    Friend WithEvents HgiBtnSolicitarRuta As FworkHgi.HgiBoton
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents GrOpciones As System.Windows.Forms.GroupBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ChkOpcion1 As FworkHgi.HgiCheck
    Friend WithEvents ChkOpcion2 As FworkHgi.HgiCheck
    Friend WithEvents HgiCheckSolicitarImpresora As FworkHgi.HgiCheck
    Public WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ChkOpcion3 As HgiCheck
    Friend WithEvents chkEnviaAnexo As HgiCheck
    Public WithEvents Label2 As Label
    Friend WithEvents TblVendedor As HgiComboTabla
    Friend WithEvents TblTercero As HgiComboTabla
    Friend WithEvents TblTransaccion As HgiComboTabla
    Friend WithEvents Intervalo As IntervaloReporte
    Friend WithEvents GbFiltros As GroupBox
    Friend WithEvents TblCiudad As HgiComboTabla
    Friend WithEvents RgTipoRango As HgiRadioGrupo
    Friend WithEvents SpinHasta As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
End Class
