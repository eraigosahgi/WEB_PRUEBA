<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAdquiriente
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAdquiriente))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip()
        Me.VerDocumentoToolStripMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
        Me.Tab = New FworkHgi.HgiTab()
        Me.TabGestion = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelInfTributaria = New Dna2.Forms.AlphaGradientPanel()
        Me.SidePanel1 = New DevExpress.XtraEditors.SidePanel()
        Me.CmdConsulta = New FworkHgi.HgiBoton()
        Me.BtnMArcarProcesado = New FworkHgi.HgiBoton()
        Me.CboCrear = New FworkHgi.HgiBoton()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.CboTipoDoc1 = New FworkHgi.HgiComboMultiple()
        Me.DgrGestion = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit7 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit8 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit9 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.ChkSeleccionar = New FworkHgi.HgiCheck()
        Me.TabGestionados = New DevExpress.XtraTab.XtraTabPage()
        Me.AlphaGradientPanel2 = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnConsultar = New FworkHgi.HgiBoton()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.PdatFechaF = New FworkHgi.HgiFecha()
        Me.PDatFechaI = New FworkHgi.HgiFecha()
        Me.DgrGestionados = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit3 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.PanelTitulo.SuspendLayout()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.AlphaGradientPanel1.SuspendLayout()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tab.SuspendLayout()
        Me.TabGestion.SuspendLayout()
        Me.PanelInfTributaria.SuspendLayout()
        Me.SidePanel1.SuspendLayout()
        CType(Me.CboTipoDoc1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrGestion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSeleccionar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabGestionados.SuspendLayout()
        Me.AlphaGradientPanel2.SuspendLayout()
        CType(Me.PdatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PdatFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PDatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PDatFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrGestionados, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'PanelTitulo
        '
        Me.PanelTitulo.BackColor = System.Drawing.Color.Transparent
        Me.PanelTitulo.Border = True
        Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelTitulo.Controls.Add(Me.LblTitulo)
        Me.PanelTitulo.CornerRadius = 20
        Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelTitulo.Gradient = True
        Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelTitulo.GradientOffset = 1.0!
        Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelTitulo.Grayscale = False
        Me.PanelTitulo.Image = Nothing
        Me.PanelTitulo.ImageAlpha = 75
        Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 6)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(832, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerDocumentoToolStripMenu})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(157, 26)
        '
        'VerDocumentoToolStripMenu
        '
        Me.VerDocumentoToolStripMenu.Name = "VerDocumentoToolStripMenu"
        Me.VerDocumentoToolStripMenu.Size = New System.Drawing.Size(156, 22)
        Me.VerDocumentoToolStripMenu.Text = "Ver Documento"
        '
        'AlphaGradientPanel1
        '
        Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
        Me.AlphaGradientPanel1.Border = True
        Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.AlphaGradientPanel1.Controls.Add(Me.Tab)
        Me.AlphaGradientPanel1.CornerRadius = 20
        Me.AlphaGradientPanel1.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.AlphaGradientPanel1.Gradient = True
        Me.AlphaGradientPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.AlphaGradientPanel1.GradientOffset = 1.0!
        Me.AlphaGradientPanel1.GradientSize = New System.Drawing.Size(0, 0)
        Me.AlphaGradientPanel1.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.AlphaGradientPanel1.Grayscale = False
        Me.AlphaGradientPanel1.Image = Nothing
        Me.AlphaGradientPanel1.ImageAlpha = 75
        Me.AlphaGradientPanel1.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.AlphaGradientPanel1.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.AlphaGradientPanel1.ImageSize = New System.Drawing.Size(48, 48)
        Me.AlphaGradientPanel1.Location = New System.Drawing.Point(4, 47)
        Me.AlphaGradientPanel1.Name = "AlphaGradientPanel1"
        Me.AlphaGradientPanel1.Rounded = True
        Me.AlphaGradientPanel1.Size = New System.Drawing.Size(855, 483)
        Me.AlphaGradientPanel1.TabIndex = 30
        '
        'Tab
        '
        Me.Tab.Location = New System.Drawing.Point(2, 7)
        Me.Tab.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedTabPage = Me.TabGestion
        Me.Tab.Size = New System.Drawing.Size(834, 473)
        Me.Tab.TabIndex = 30
        Me.Tab.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.TabGestion, Me.TabGestionados})
        Me.Tab.TabStop = False
        '
        'TabGestion
        '
        Me.TabGestion.Controls.Add(Me.PanelInfTributaria)
        Me.TabGestion.Name = "TabGestion"
        Me.TabGestion.Size = New System.Drawing.Size(828, 445)
        Me.TabGestion.Tag = -1
        Me.TabGestion.Text = "Gestionar"
        '
        'PanelInfTributaria
        '
        Me.PanelInfTributaria.BackColor = System.Drawing.Color.Transparent
        Me.PanelInfTributaria.Border = True
        Me.PanelInfTributaria.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelInfTributaria.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelInfTributaria.Controls.Add(Me.SidePanel1)
        Me.PanelInfTributaria.Controls.Add(Me.HgiLabel2)
        Me.PanelInfTributaria.Controls.Add(Me.CboTipoDoc1)
        Me.PanelInfTributaria.Controls.Add(Me.DgrGestion)
        Me.PanelInfTributaria.Controls.Add(Me.TblTransaccion)
        Me.PanelInfTributaria.Controls.Add(Me.ChkSeleccionar)
        Me.PanelInfTributaria.CornerRadius = 20
        Me.PanelInfTributaria.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelInfTributaria.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelInfTributaria.Gradient = True
        Me.PanelInfTributaria.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelInfTributaria.GradientOffset = 1.0!
        Me.PanelInfTributaria.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelInfTributaria.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelInfTributaria.Grayscale = False
        Me.PanelInfTributaria.Image = Nothing
        Me.PanelInfTributaria.ImageAlpha = 75
        Me.PanelInfTributaria.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelInfTributaria.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelInfTributaria.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelInfTributaria.Location = New System.Drawing.Point(0, 0)
        Me.PanelInfTributaria.Name = "PanelInfTributaria"
        Me.PanelInfTributaria.Rounded = True
        Me.PanelInfTributaria.Size = New System.Drawing.Size(828, 445)
        Me.PanelInfTributaria.TabIndex = 0
        '
        'SidePanel1
        '
        Me.SidePanel1.BorderThickness = 4
        Me.SidePanel1.Controls.Add(Me.CmdConsulta)
        Me.SidePanel1.Controls.Add(Me.BtnMArcarProcesado)
        Me.SidePanel1.Controls.Add(Me.CboCrear)
        Me.SidePanel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.SidePanel1.Location = New System.Drawing.Point(755, 0)
        Me.SidePanel1.Name = "SidePanel1"
        Me.SidePanel1.Size = New System.Drawing.Size(73, 445)
        Me.SidePanel1.TabIndex = 13
        Me.SidePanel1.Text = "SidePanel1"
        '
        'CmdConsulta
        '
        Me.CmdConsulta.DeshabilitaM = True
        Me.CmdConsulta.ImageOptions.Image = Global.HGIFe.My.Resources.Resources.insert_32x32
        Me.CmdConsulta.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdConsulta.Location = New System.Drawing.Point(0, 137)
        Me.CmdConsulta.Name = "CmdConsulta"
        Me.CmdConsulta.Oculta = False
        Me.CmdConsulta.P_Edicion = 1
        Me.CmdConsulta.Size = New System.Drawing.Size(81, 67)
        Me.CmdConsulta.TabIndex = 16
        Me.CmdConsulta.Text = "Consultar" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Doc. FE"
        Me.CmdConsulta.Visible = False
        '
        'BtnMArcarProcesado
        '
        Me.BtnMArcarProcesado.DeshabilitaM = True
        Me.BtnMArcarProcesado.ImageOptions.Image = Global.HGIFe.My.Resources.Resources.botask_32x32
        Me.BtnMArcarProcesado.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.BtnMArcarProcesado.Location = New System.Drawing.Point(0, 69)
        Me.BtnMArcarProcesado.Name = "BtnMArcarProcesado"
        Me.BtnMArcarProcesado.Oculta = False
        Me.BtnMArcarProcesado.P_Edicion = 1
        Me.BtnMArcarProcesado.Size = New System.Drawing.Size(80, 67)
        Me.BtnMArcarProcesado.TabIndex = 12
        Me.BtnMArcarProcesado.Text = "Marcar" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Procesados"
        '
        'CboCrear
        '
        Me.CboCrear.DeshabilitaM = True
        Me.CboCrear.ImageOptions.Image = Global.HGIFe.My.Resources.Resources.edit_32x322
        Me.CboCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CboCrear.Location = New System.Drawing.Point(0, 3)
        Me.CboCrear.Name = "CboCrear"
        Me.CboCrear.Oculta = False
        Me.CboCrear.P_Edicion = 1
        Me.CboCrear.Size = New System.Drawing.Size(80, 67)
        Me.CboCrear.TabIndex = 8
        Me.CboCrear.Text = "Procesar" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Documentos"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(6, 6)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(45, 13)
        Me.HgiLabel2.TabIndex = 10
        Me.HgiLabel2.Text = "Tipo Doc."
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboTipoDoc1
        '
        Me.CboTipoDoc1.EnterMoveNextControl = True
        Me.CboTipoDoc1.Location = New System.Drawing.Point(79, 3)
        Me.CboTipoDoc1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboTipoDoc1.Name = "CboTipoDoc1"
        Me.CboTipoDoc1.P_Defecto = CType(0, Byte)
        Me.CboTipoDoc1.P_Edicion = 1
        Me.CboTipoDoc1.P_HgiNavegar = Nothing
        Me.CboTipoDoc1.P_OcultarColumna0 = True
        Me.CboTipoDoc1.P_OcultarColumna2 = True
        Me.CboTipoDoc1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboTipoDoc1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboTipoDoc1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboTipoDoc1.Properties.Appearance.Options.UseBackColor = True
        Me.CboTipoDoc1.Properties.Appearance.Options.UseFont = True
        Me.CboTipoDoc1.Properties.Appearance.Options.UseForeColor = True
        Me.CboTipoDoc1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboTipoDoc1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboTipoDoc1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboTipoDoc1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboTipoDoc1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboTipoDoc1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboTipoDoc1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboTipoDoc1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboTipoDoc1.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboTipoDoc1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboTipoDoc1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboTipoDoc1.Size = New System.Drawing.Size(106, 20)
        Me.CboTipoDoc1.TabIndex = 11
        '
        'DgrGestion
        '
        Me.DgrGestion.Adicionar = True
        Me.DgrGestion.AutoGuardar = False
        Me.DgrGestion.CamposAnt = True
        Me.DgrGestion.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrGestion.Defecto = True
        Me.DgrGestion.DesactivarEvento = False
        Me.DgrGestion.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrGestion.Location = New System.Drawing.Point(3, 69)
        Me.DgrGestion.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrGestion.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrGestion.MuestraGrupo = False
        Me.DgrGestion.MuestraTitulo = False
        Me.DgrGestion.Name = "DgrGestion"
        Me.DgrGestion.P_Edicion = 1
        Me.DgrGestion.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit7, Me.RepositoryItemCheckEdit8, Me.RepositoryItemCheckEdit9})
        Me.DgrGestion.Size = New System.Drawing.Size(753, 371)
        Me.DgrGestion.SoloLectura = False
        Me.DgrGestion.SoloLecturaW = False
        Me.DgrGestion.TabIndex = 2
        Me.DgrGestion.TeclaMaestro = False
        Me.DgrGestion.Titulo = Nothing
        Me.DgrGestion.ValidaCeros = True
        '
        'RepositoryItemCheckEdit7
        '
        Me.RepositoryItemCheckEdit7.AutoHeight = False
        Me.RepositoryItemCheckEdit7.Name = "RepositoryItemCheckEdit7"
        '
        'RepositoryItemCheckEdit8
        '
        Me.RepositoryItemCheckEdit8.AutoHeight = False
        Me.RepositoryItemCheckEdit8.Name = "RepositoryItemCheckEdit8"
        '
        'RepositoryItemCheckEdit9
        '
        Me.RepositoryItemCheckEdit9.AutoHeight = False
        Me.RepositoryItemCheckEdit9.Name = "RepositoryItemCheckEdit9"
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
        Me.TblTransaccion.Location = New System.Drawing.Point(6, 25)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = 1
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(385, 20)
        Me.TblTransaccion.TabIndex = 6
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "&Transacción"
        '
        'ChkSeleccionar
        '
        Me.ChkSeleccionar.DeshabilitaM = True
        Me.ChkSeleccionar.Location = New System.Drawing.Point(6, 51)
        Me.ChkSeleccionar.Name = "ChkSeleccionar"
        Me.ChkSeleccionar.P_Edicion = 1
        Me.ChkSeleccionar.Properties.AutoHeight = False
        Me.ChkSeleccionar.Properties.AutoWidth = True
        Me.ChkSeleccionar.Properties.Caption = "Marcar Todas"
        Me.ChkSeleccionar.Size = New System.Drawing.Size(87, 19)
        Me.ChkSeleccionar.TabIndex = 9
        '
        'TabGestionados
        '
        Me.TabGestionados.Controls.Add(Me.AlphaGradientPanel2)
        Me.TabGestionados.Name = "TabGestionados"
        Me.TabGestionados.Size = New System.Drawing.Size(828, 445)
        Me.TabGestionados.Tag = -1
        Me.TabGestionados.Text = "Procesados"
        '
        'AlphaGradientPanel2
        '
        Me.AlphaGradientPanel2.BackColor = System.Drawing.Color.Transparent
        Me.AlphaGradientPanel2.Border = True
        Me.AlphaGradientPanel2.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.AlphaGradientPanel2.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.AlphaGradientPanel2.Controls.Add(Me.BtnConsultar)
        Me.AlphaGradientPanel2.Controls.Add(Me.HgiLabel3)
        Me.AlphaGradientPanel2.Controls.Add(Me.HgiLabel5)
        Me.AlphaGradientPanel2.Controls.Add(Me.PdatFechaF)
        Me.AlphaGradientPanel2.Controls.Add(Me.PDatFechaI)
        Me.AlphaGradientPanel2.Controls.Add(Me.DgrGestionados)
        Me.AlphaGradientPanel2.CornerRadius = 20
        Me.AlphaGradientPanel2.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.AlphaGradientPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AlphaGradientPanel2.Gradient = True
        Me.AlphaGradientPanel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.AlphaGradientPanel2.GradientOffset = 1.0!
        Me.AlphaGradientPanel2.GradientSize = New System.Drawing.Size(0, 0)
        Me.AlphaGradientPanel2.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.AlphaGradientPanel2.Grayscale = False
        Me.AlphaGradientPanel2.Image = Nothing
        Me.AlphaGradientPanel2.ImageAlpha = 75
        Me.AlphaGradientPanel2.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.AlphaGradientPanel2.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.AlphaGradientPanel2.ImageSize = New System.Drawing.Size(48, 48)
        Me.AlphaGradientPanel2.Location = New System.Drawing.Point(0, 0)
        Me.AlphaGradientPanel2.Name = "AlphaGradientPanel2"
        Me.AlphaGradientPanel2.Rounded = True
        Me.AlphaGradientPanel2.Size = New System.Drawing.Size(828, 445)
        Me.AlphaGradientPanel2.TabIndex = 1
        '
        'BtnConsultar
        '
        Me.BtnConsultar.DeshabilitaM = True
        Me.BtnConsultar.ImageOptions.Image = Global.HGIFe.My.Resources.Resources.show_32x32
        Me.BtnConsultar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.BtnConsultar.Location = New System.Drawing.Point(218, 3)
        Me.BtnConsultar.Name = "BtnConsultar"
        Me.BtnConsultar.Oculta = False
        Me.BtnConsultar.P_Edicion = 1
        Me.BtnConsultar.Size = New System.Drawing.Size(84, 50)
        Me.BtnConsultar.TabIndex = 19
        Me.BtnConsultar.Text = "Consultar"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(5, 31)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(54, 13)
        Me.HgiLabel3.TabIndex = 17
        Me.HgiLabel3.Text = "Fecha Final"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(5, 9)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel5.TabIndex = 15
        Me.HgiLabel5.Text = "Fecha Inicial"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PdatFechaF
        '
        Me.PdatFechaF.EditValue = Nothing
        Me.PdatFechaF.EnterMoveNextControl = True
        Me.PdatFechaF.Location = New System.Drawing.Point(86, 28)
        Me.PdatFechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.PdatFechaF.Name = "PdatFechaF"
        Me.PdatFechaF.P_Defecto = CType(0, Byte)
        Me.PdatFechaF.P_HgiNavegar = Nothing
        Me.PdatFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PdatFechaF.Properties.Appearance.Options.UseFont = True
        Me.PdatFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.PdatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.PdatFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.PdatFechaF.Size = New System.Drawing.Size(100, 20)
        Me.PdatFechaF.TabIndex = 18
        '
        'PDatFechaI
        '
        Me.PDatFechaI.EditValue = Nothing
        Me.PDatFechaI.EnterMoveNextControl = True
        Me.PDatFechaI.Location = New System.Drawing.Point(86, 5)
        Me.PDatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.PDatFechaI.Name = "PDatFechaI"
        Me.PDatFechaI.P_Defecto = CType(0, Byte)
        Me.PDatFechaI.P_HgiNavegar = Nothing
        Me.PDatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PDatFechaI.Properties.Appearance.Options.UseFont = True
        Me.PDatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.PDatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.PDatFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.PDatFechaI.Size = New System.Drawing.Size(100, 20)
        Me.PDatFechaI.TabIndex = 16
        '
        'DgrGestionados
        '
        Me.DgrGestionados.Adicionar = True
        Me.DgrGestionados.AutoGuardar = False
        Me.DgrGestionados.CamposAnt = True
        Me.DgrGestionados.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrGestionados.Defecto = True
        Me.DgrGestionados.DesactivarEvento = False
        Me.DgrGestionados.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrGestionados.Location = New System.Drawing.Point(5, 54)
        Me.DgrGestionados.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrGestionados.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrGestionados.MuestraGrupo = False
        Me.DgrGestionados.MuestraTitulo = False
        Me.DgrGestionados.Name = "DgrGestionados"
        Me.DgrGestionados.P_Edicion = 1
        Me.DgrGestionados.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemCheckEdit2, Me.RepositoryItemCheckEdit3})
        Me.DgrGestionados.Size = New System.Drawing.Size(806, 380)
        Me.DgrGestionados.SoloLectura = False
        Me.DgrGestionados.SoloLecturaW = False
        Me.DgrGestionados.TabIndex = 2
        Me.DgrGestionados.TeclaMaestro = False
        Me.DgrGestionados.Titulo = Nothing
        Me.DgrGestionados.ValidaCeros = True
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'RepositoryItemCheckEdit2
        '
        Me.RepositoryItemCheckEdit2.AutoHeight = False
        Me.RepositoryItemCheckEdit2.Name = "RepositoryItemCheckEdit2"
        '
        'RepositoryItemCheckEdit3
        '
        Me.RepositoryItemCheckEdit3.AutoHeight = False
        Me.RepositoryItemCheckEdit3.Name = "RepositoryItemCheckEdit3"
        '
        'FrmAdquiriente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(878, 555)
        Me.Controls.Add(Me.AlphaGradientPanel1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAdquiriente"
        Me.Text = "Consulta de Documentos por Adquiriente"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.AlphaGradientPanel1.ResumeLayout(False)
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tab.ResumeLayout(False)
        Me.TabGestion.ResumeLayout(False)
        Me.PanelInfTributaria.ResumeLayout(False)
        Me.PanelInfTributaria.PerformLayout()
        Me.SidePanel1.ResumeLayout(False)
        CType(Me.CboTipoDoc1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrGestion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSeleccionar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabGestionados.ResumeLayout(False)
        Me.AlphaGradientPanel2.ResumeLayout(False)
        Me.AlphaGradientPanel2.PerformLayout()
        CType(Me.PdatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PdatFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PDatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PDatFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrGestionados, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents VerDocumentoToolStripMenu As System.Windows.Forms.ToolStripMenuItem
    Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents Tab As FworkHgi.HgiTab
    Friend WithEvents TabGestion As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents PanelInfTributaria As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrGestion As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemCheckEdit7 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemCheckEdit8 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemCheckEdit9 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents CboCrear As FworkHgi.HgiBoton
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents ChkSeleccionar As FworkHgi.HgiCheck
    Friend WithEvents TabGestionados As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents AlphaGradientPanel2 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrGestionados As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemCheckEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemCheckEdit3 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents CboTipoDoc1 As FworkHgi.HgiComboMultiple
    Friend WithEvents BtnMArcarProcesado As FworkHgi.HgiBoton
    Friend WithEvents BtnConsultar As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents PdatFechaF As FworkHgi.HgiFecha
    Friend WithEvents PDatFechaI As FworkHgi.HgiFecha
    Friend WithEvents SidePanel1 As DevExpress.XtraEditors.SidePanel
    Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
End Class
