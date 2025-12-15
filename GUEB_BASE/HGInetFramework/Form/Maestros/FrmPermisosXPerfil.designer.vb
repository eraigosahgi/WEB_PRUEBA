<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPermisosXPerfil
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPermisosXPerfil))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.HgiCTPerfil = New FworkHgi.HgiComboTabla()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.ArbolOpciones = New DevExpress.XtraTreeList.TreeList()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.ImageCollection1 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.BtnGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.HgiTab1 = New FworkHgi.HgiTab()
        Me.Generales = New DevExpress.XtraTab.XtraTabPage()
        Me.TabExtrasAdm = New DevExpress.XtraTab.XtraTabPage()
        Me.AlphaGradientPanel2 = New Dna2.Forms.AlphaGradientPanel()
        Me.TabGeneral = New FworkHgi.HgiTab()
        Me.TabPermisos = New DevExpress.XtraTab.XtraTabPage()
        Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
        Me.DgrTransaccionesActivarDoc = New FworkHgi.HgiGrid()
        Me.DgrEmpresas = New FworkHgi.HgiGrid()
        Me.DgrTipoEvento = New FworkHgi.HgiGrid()
        Me.DgrEstados = New FworkHgi.HgiGrid()
        Me.DgrActividades = New FworkHgi.HgiGrid()
        Me.DgrConceptoPago = New FworkHgi.HgiGrid()
        Me.DgrLineas = New FworkHgi.HgiGrid()
        Me.DgrTiposTercero = New FworkHgi.HgiGrid()
        Me.DgrTiposDoc = New FworkHgi.HgiGrid()
        Me.DgrTransacciones = New FworkHgi.HgiGrid()
        Me.DgrBodegas = New FworkHgi.HgiGrid()
        Me.Panel2 = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnDuplicar = New DevExpress.XtraEditors.SimpleButton()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.ArbolOpciones, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiTab1.SuspendLayout()
        Me.Generales.SuspendLayout()
        Me.TabExtrasAdm.SuspendLayout()
        Me.AlphaGradientPanel2.SuspendLayout()
        CType(Me.TabGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabGeneral.SuspendLayout()
        Me.TabPermisos.SuspendLayout()
        Me.AlphaGradientPanel1.SuspendLayout()
        CType(Me.DgrTransaccionesActivarDoc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrEmpresas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrTipoEvento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrEstados, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrActividades, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrConceptoPago, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrLineas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrTiposTercero, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrTiposDoc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrTransacciones, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrBodegas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'HgiCTPerfil
        '
        Me.HgiCTPerfil._EsConsulta = False
        Me.HgiCTPerfil._EsGrid = False
        Me.HgiCTPerfil._EsPersonaliza = False
        Me.HgiCTPerfil._EsTactil = False
        Me.HgiCTPerfil.BackColor = System.Drawing.Color.Transparent
        Me.HgiCTPerfil.CampoClave1 = Nothing
        Me.HgiCTPerfil.CampoDes = Nothing
        Me.HgiCTPerfil.Location = New System.Drawing.Point(12, 5)
        Me.HgiCTPerfil.MaximumSize = New System.Drawing.Size(500, 20)
        Me.HgiCTPerfil.MinimumSize = New System.Drawing.Size(150, 20)
        Me.HgiCTPerfil.Name = "HgiCTPerfil"
        Me.HgiCTPerfil.P_Edicion = 1
        Me.HgiCTPerfil.P_STT = Nothing
        Me.HgiCTPerfil.P_Tooltip = Nothing
        Me.HgiCTPerfil.PReadOnly = False
        Me.HgiCTPerfil.Size = New System.Drawing.Size(361, 20)
        Me.HgiCTPerfil.TabIndex = 0
        Me.HgiCTPerfil.Tabla = "TblPerfiles"
        Me.HgiCTPerfil.titulo = "Perfil"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(933, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'ArbolOpciones
        '
        Me.ArbolOpciones.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(CType(CType(151, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(197, Byte), Integer))
        Me.ArbolOpciones.Appearance.Empty.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.ArbolOpciones.Appearance.EvenRow.BackColor2 = System.Drawing.Color.GhostWhite
        Me.ArbolOpciones.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black
        Me.ArbolOpciones.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.ArbolOpciones.Appearance.EvenRow.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.EvenRow.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.ArbolOpciones.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(129, Byte), Integer), CType(CType(151, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.ArbolOpciones.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White
        Me.ArbolOpciones.Appearance.FocusedRow.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.FocusedRow.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.ArbolOpciones.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.ArbolOpciones.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black
        Me.ArbolOpciones.Appearance.FooterPanel.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.FooterPanel.Options.UseBorderColor = True
        Me.ArbolOpciones.Appearance.FooterPanel.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.ArbolOpciones.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.ArbolOpciones.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black
        Me.ArbolOpciones.Appearance.GroupButton.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.GroupButton.Options.UseBorderColor = True
        Me.ArbolOpciones.Appearance.GroupButton.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(187, Byte), Integer))
        Me.ArbolOpciones.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(187, Byte), Integer))
        Me.ArbolOpciones.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black
        Me.ArbolOpciones.Appearance.GroupFooter.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.GroupFooter.Options.UseBorderColor = True
        Me.ArbolOpciones.Appearance.GroupFooter.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.ArbolOpciones.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.ArbolOpciones.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Bold)
        Me.ArbolOpciones.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black
        Me.ArbolOpciones.Appearance.HeaderPanel.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.HeaderPanel.Options.UseBorderColor = True
        Me.ArbolOpciones.Appearance.HeaderPanel.Options.UseFont = True
        Me.ArbolOpciones.Appearance.HeaderPanel.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Gray
        Me.ArbolOpciones.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.ArbolOpciones.Appearance.HideSelectionRow.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.HideSelectionRow.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.ArbolOpciones.Appearance.HorzLine.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(193, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.ArbolOpciones.Appearance.OddRow.BackColor2 = System.Drawing.Color.White
        Me.ArbolOpciones.Appearance.OddRow.ForeColor = System.Drawing.Color.Black
        Me.ArbolOpciones.Appearance.OddRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.ArbolOpciones.Appearance.OddRow.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.OddRow.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.ArbolOpciones.Appearance.Preview.BackColor2 = System.Drawing.Color.White
        Me.ArbolOpciones.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(CType(CType(79, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.ArbolOpciones.Appearance.Preview.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.Preview.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.Row.BackColor = System.Drawing.Color.White
        Me.ArbolOpciones.Appearance.Row.ForeColor = System.Drawing.Color.Black
        Me.ArbolOpciones.Appearance.Row.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.Row.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(135, Byte), Integer))
        Me.ArbolOpciones.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White
        Me.ArbolOpciones.Appearance.SelectedRow.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.SelectedRow.Options.UseForeColor = True
        Me.ArbolOpciones.Appearance.TreeLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.ArbolOpciones.Appearance.TreeLine.Options.UseBackColor = True
        Me.ArbolOpciones.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.ArbolOpciones.Appearance.VertLine.Options.UseBackColor = True
        Me.ArbolOpciones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ArbolOpciones.ImageIndexFieldName = "IdImagen"
        Me.ArbolOpciones.KeyFieldName = "Opcion"
        Me.ArbolOpciones.Location = New System.Drawing.Point(0, 0)
        Me.ArbolOpciones.Name = "ArbolOpciones"
        Me.ArbolOpciones.OptionsView.EnableAppearanceEvenRow = True
        Me.ArbolOpciones.OptionsView.EnableAppearanceOddRow = True
        Me.ArbolOpciones.ParentFieldName = "OpcionPadre"
        Me.ArbolOpciones.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1})
        Me.ArbolOpciones.SelectImageList = Me.ImageCollection1
        Me.ArbolOpciones.Size = New System.Drawing.Size(927, 534)
        Me.ArbolOpciones.TabIndex = 2
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.Style1
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'ImageCollection1
        '
        Me.ImageCollection1.ImageStream = CType(resources.GetObject("ImageCollection1.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection1.Images.SetKeyName(0, "Tab.png")
        Me.ImageCollection1.Images.SetKeyName(1, "next.png")
        Me.ImageCollection1.Images.SetKeyName(2, "navigate_48.png")
        Me.ImageCollection1.Images.SetKeyName(3, "circle_blue.png")
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Location = New System.Drawing.Point(778, 4)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(90, 24)
        Me.BtnGuardar.TabIndex = 2
        Me.BtnGuardar.Text = "Guardar"
        '
        'HgiTab1
        '
        Me.HgiTab1.Location = New System.Drawing.Point(0, 34)
        Me.HgiTab1.LookAndFeel.SkinName = "Black"
        Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiTab1.Name = "HgiTab1"
        Me.HgiTab1.SelectedTabPage = Me.Generales
        Me.HgiTab1.Size = New System.Drawing.Size(933, 562)
        Me.HgiTab1.TabIndex = 3
        Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Generales, Me.TabExtrasAdm})
        Me.HgiTab1.TabStop = False
        '
        'Generales
        '
        Me.Generales.Controls.Add(Me.ArbolOpciones)
        Me.Generales.Name = "Generales"
        Me.Generales.Size = New System.Drawing.Size(927, 534)
        Me.Generales.Tag = -1
        Me.Generales.Text = "Opciones Generales"
        '
        'TabExtrasAdm
        '
        Me.TabExtrasAdm.Controls.Add(Me.AlphaGradientPanel2)
        Me.TabExtrasAdm.Name = "TabExtrasAdm"
        Me.TabExtrasAdm.PageEnabled = False
        Me.TabExtrasAdm.Size = New System.Drawing.Size(927, 534)
        Me.TabExtrasAdm.Tag = "2"
        Me.TabExtrasAdm.Text = "Opciones Extras"
        '
        'AlphaGradientPanel2
        '
        Me.AlphaGradientPanel2.BackColor = System.Drawing.Color.Transparent
        Me.AlphaGradientPanel2.Border = True
        Me.AlphaGradientPanel2.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.AlphaGradientPanel2.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.AlphaGradientPanel2.Controls.Add(Me.TabGeneral)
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
        Me.AlphaGradientPanel2.Size = New System.Drawing.Size(927, 534)
        Me.AlphaGradientPanel2.TabIndex = 128
        '
        'TabGeneral
        '
        Me.TabGeneral.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabGeneral.Location = New System.Drawing.Point(0, 0)
        Me.TabGeneral.Name = "TabGeneral"
        Me.TabGeneral.SelectedTabPage = Me.TabPermisos
        Me.TabGeneral.Size = New System.Drawing.Size(927, 534)
        Me.TabGeneral.TabIndex = 17
        Me.TabGeneral.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.TabPermisos})
        Me.TabGeneral.TabStop = False
        '
        'TabPermisos
        '
        Me.TabPermisos.Controls.Add(Me.AlphaGradientPanel1)
        Me.TabPermisos.Name = "TabPermisos"
        Me.TabPermisos.Size = New System.Drawing.Size(921, 515)
        Me.TabPermisos.Tag = -1
        '
        'AlphaGradientPanel1
        '
        Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
        Me.AlphaGradientPanel1.Border = True
        Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrTransaccionesActivarDoc)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrEmpresas)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrTipoEvento)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrEstados)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrActividades)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrConceptoPago)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrLineas)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrTiposTercero)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrTiposDoc)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrTransacciones)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrBodegas)
        Me.AlphaGradientPanel1.CornerRadius = 20
        Me.AlphaGradientPanel1.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.AlphaGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill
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
        Me.AlphaGradientPanel1.Location = New System.Drawing.Point(0, 0)
        Me.AlphaGradientPanel1.Name = "AlphaGradientPanel1"
        Me.AlphaGradientPanel1.Rounded = True
        Me.AlphaGradientPanel1.Size = New System.Drawing.Size(921, 515)
        Me.AlphaGradientPanel1.TabIndex = 128
        '
        'DgrTransaccionesActivarDoc
        '
        Me.DgrTransaccionesActivarDoc.Adicionar = True
        Me.DgrTransaccionesActivarDoc.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrTransaccionesActivarDoc.AutoGuardar = False
        Me.DgrTransaccionesActivarDoc.CamposAnt = True
        Me.DgrTransaccionesActivarDoc.Defecto = True
        Me.DgrTransaccionesActivarDoc.DesactivarEvento = False
        Me.DgrTransaccionesActivarDoc.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrTransaccionesActivarDoc.Location = New System.Drawing.Point(638, 3)
        Me.DgrTransaccionesActivarDoc.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrTransaccionesActivarDoc.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrTransaccionesActivarDoc.MuestraGrupo = False
        Me.DgrTransaccionesActivarDoc.MuestraTitulo = True
        Me.DgrTransaccionesActivarDoc.Name = "DgrTransaccionesActivarDoc"
        Me.DgrTransaccionesActivarDoc.P_Edicion = 3
        Me.DgrTransaccionesActivarDoc.Size = New System.Drawing.Size(280, 123)
        Me.DgrTransaccionesActivarDoc.SoloLectura = False
        Me.DgrTransaccionesActivarDoc.SoloLecturaW = False
        Me.DgrTransaccionesActivarDoc.TabIndex = 33
        Me.DgrTransaccionesActivarDoc.TeclaMaestro = False
        Me.DgrTransaccionesActivarDoc.Titulo = "Transacciones(Activar Documento)"
        Me.DgrTransaccionesActivarDoc.ValidaCeros = True
        '
        'DgrEmpresas
        '
        Me.DgrEmpresas.Adicionar = True
        Me.DgrEmpresas.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrEmpresas.AutoGuardar = False
        Me.DgrEmpresas.CamposAnt = True
        Me.DgrEmpresas.Defecto = True
        Me.DgrEmpresas.DesactivarEvento = False
        Me.DgrEmpresas.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrEmpresas.Location = New System.Drawing.Point(625, 402)
        Me.DgrEmpresas.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrEmpresas.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrEmpresas.MuestraGrupo = False
        Me.DgrEmpresas.MuestraTitulo = True
        Me.DgrEmpresas.Name = "DgrEmpresas"
        Me.DgrEmpresas.P_Edicion = 3
        Me.DgrEmpresas.Size = New System.Drawing.Size(280, 72)
        Me.DgrEmpresas.SoloLectura = False
        Me.DgrEmpresas.SoloLecturaW = False
        Me.DgrEmpresas.TabIndex = 22
        Me.DgrEmpresas.TeclaMaestro = False
        Me.DgrEmpresas.Titulo = "Empresas"
        Me.DgrEmpresas.ValidaCeros = True
        '
        'DgrTipoEvento
        '
        Me.DgrTipoEvento.Adicionar = True
        Me.DgrTipoEvento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrTipoEvento.AutoGuardar = False
        Me.DgrTipoEvento.CamposAnt = True
        Me.DgrTipoEvento.Defecto = True
        Me.DgrTipoEvento.DesactivarEvento = False
        Me.DgrTipoEvento.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrTipoEvento.Location = New System.Drawing.Point(313, 402)
        Me.DgrTipoEvento.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrTipoEvento.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrTipoEvento.MuestraGrupo = False
        Me.DgrTipoEvento.MuestraTitulo = True
        Me.DgrTipoEvento.Name = "DgrTipoEvento"
        Me.DgrTipoEvento.P_Edicion = 3
        Me.DgrTipoEvento.Size = New System.Drawing.Size(280, 72)
        Me.DgrTipoEvento.SoloLectura = False
        Me.DgrTipoEvento.SoloLecturaW = False
        Me.DgrTipoEvento.TabIndex = 21
        Me.DgrTipoEvento.TeclaMaestro = False
        Me.DgrTipoEvento.Titulo = "Tipo Evento"
        Me.DgrTipoEvento.ValidaCeros = True
        '
        'DgrEstados
        '
        Me.DgrEstados.Adicionar = True
        Me.DgrEstados.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrEstados.AutoGuardar = False
        Me.DgrEstados.CamposAnt = True
        Me.DgrEstados.Defecto = True
        Me.DgrEstados.DesactivarEvento = False
        Me.DgrEstados.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrEstados.Location = New System.Drawing.Point(1, 402)
        Me.DgrEstados.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrEstados.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrEstados.MuestraGrupo = False
        Me.DgrEstados.MuestraTitulo = True
        Me.DgrEstados.Name = "DgrEstados"
        Me.DgrEstados.P_Edicion = 3
        Me.DgrEstados.Size = New System.Drawing.Size(280, 72)
        Me.DgrEstados.SoloLectura = False
        Me.DgrEstados.SoloLecturaW = False
        Me.DgrEstados.TabIndex = 20
        Me.DgrEstados.TeclaMaestro = False
        Me.DgrEstados.Titulo = "Estados"
        Me.DgrEstados.ValidaCeros = True
        '
        'DgrActividades
        '
        Me.DgrActividades.Adicionar = True
        Me.DgrActividades.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrActividades.AutoGuardar = False
        Me.DgrActividades.CamposAnt = True
        Me.DgrActividades.Defecto = True
        Me.DgrActividades.DesactivarEvento = False
        Me.DgrActividades.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrActividades.Location = New System.Drawing.Point(625, 273)
        Me.DgrActividades.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrActividades.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrActividades.MuestraGrupo = False
        Me.DgrActividades.MuestraTitulo = True
        Me.DgrActividades.Name = "DgrActividades"
        Me.DgrActividades.P_Edicion = 3
        Me.DgrActividades.Size = New System.Drawing.Size(280, 72)
        Me.DgrActividades.SoloLectura = False
        Me.DgrActividades.SoloLecturaW = False
        Me.DgrActividades.TabIndex = 19
        Me.DgrActividades.TeclaMaestro = False
        Me.DgrActividades.Titulo = "Actividades"
        Me.DgrActividades.ValidaCeros = True
        '
        'DgrConceptoPago
        '
        Me.DgrConceptoPago.Adicionar = True
        Me.DgrConceptoPago.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrConceptoPago.AutoGuardar = False
        Me.DgrConceptoPago.CamposAnt = True
        Me.DgrConceptoPago.Defecto = True
        Me.DgrConceptoPago.DesactivarEvento = False
        Me.DgrConceptoPago.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrConceptoPago.Location = New System.Drawing.Point(316, 273)
        Me.DgrConceptoPago.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrConceptoPago.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrConceptoPago.MuestraGrupo = False
        Me.DgrConceptoPago.MuestraTitulo = True
        Me.DgrConceptoPago.Name = "DgrConceptoPago"
        Me.DgrConceptoPago.P_Edicion = 3
        Me.DgrConceptoPago.Size = New System.Drawing.Size(280, 72)
        Me.DgrConceptoPago.SoloLectura = False
        Me.DgrConceptoPago.SoloLecturaW = False
        Me.DgrConceptoPago.TabIndex = 18
        Me.DgrConceptoPago.TeclaMaestro = False
        Me.DgrConceptoPago.Titulo = "Conceptos Pago"
        Me.DgrConceptoPago.ValidaCeros = True
        '
        'DgrLineas
        '
        Me.DgrLineas.Adicionar = True
        Me.DgrLineas.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrLineas.AutoGuardar = False
        Me.DgrLineas.CamposAnt = True
        Me.DgrLineas.Defecto = True
        Me.DgrLineas.DesactivarEvento = False
        Me.DgrLineas.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrLineas.Location = New System.Drawing.Point(4, 273)
        Me.DgrLineas.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrLineas.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrLineas.MuestraGrupo = False
        Me.DgrLineas.MuestraTitulo = True
        Me.DgrLineas.Name = "DgrLineas"
        Me.DgrLineas.P_Edicion = 3
        Me.DgrLineas.Size = New System.Drawing.Size(280, 72)
        Me.DgrLineas.SoloLectura = False
        Me.DgrLineas.SoloLecturaW = False
        Me.DgrLineas.TabIndex = 17
        Me.DgrLineas.TeclaMaestro = False
        Me.DgrLineas.Titulo = "Líneas"
        Me.DgrLineas.ValidaCeros = True
        '
        'DgrTiposTercero
        '
        Me.DgrTiposTercero.Adicionar = True
        Me.DgrTiposTercero.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrTiposTercero.AutoGuardar = False
        Me.DgrTiposTercero.CamposAnt = True
        Me.DgrTiposTercero.Defecto = True
        Me.DgrTiposTercero.DesactivarEvento = False
        Me.DgrTiposTercero.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrTiposTercero.Location = New System.Drawing.Point(4, 146)
        Me.DgrTiposTercero.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrTiposTercero.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrTiposTercero.MuestraGrupo = False
        Me.DgrTiposTercero.MuestraTitulo = True
        Me.DgrTiposTercero.Name = "DgrTiposTercero"
        Me.DgrTiposTercero.P_Edicion = 2
        Me.DgrTiposTercero.Size = New System.Drawing.Size(280, 54)
        Me.DgrTiposTercero.SoloLectura = False
        Me.DgrTiposTercero.SoloLecturaW = False
        Me.DgrTiposTercero.TabIndex = 15
        Me.DgrTiposTercero.TeclaMaestro = False
        Me.DgrTiposTercero.Titulo = "Tipos Tercero"
        Me.DgrTiposTercero.ValidaCeros = True
        '
        'DgrTiposDoc
        '
        Me.DgrTiposDoc.Adicionar = True
        Me.DgrTiposDoc.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrTiposDoc.AutoGuardar = False
        Me.DgrTiposDoc.CamposAnt = True
        Me.DgrTiposDoc.Defecto = True
        Me.DgrTiposDoc.DesactivarEvento = False
        Me.DgrTiposDoc.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrTiposDoc.Location = New System.Drawing.Point(625, 146)
        Me.DgrTiposDoc.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrTiposDoc.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrTiposDoc.MuestraGrupo = False
        Me.DgrTiposDoc.MuestraTitulo = True
        Me.DgrTiposDoc.Name = "DgrTiposDoc"
        Me.DgrTiposDoc.P_Edicion = 3
        Me.DgrTiposDoc.Size = New System.Drawing.Size(280, 54)
        Me.DgrTiposDoc.SoloLectura = False
        Me.DgrTiposDoc.SoloLecturaW = False
        Me.DgrTiposDoc.TabIndex = 15
        Me.DgrTiposDoc.TeclaMaestro = False
        Me.DgrTiposDoc.Titulo = "Tipos (Gestion Documental)"
        Me.DgrTiposDoc.ValidaCeros = True
        '
        'DgrTransacciones
        '
        Me.DgrTransacciones.Adicionar = True
        Me.DgrTransacciones.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrTransacciones.AutoGuardar = False
        Me.DgrTransacciones.CamposAnt = True
        Me.DgrTransacciones.Defecto = True
        Me.DgrTransacciones.DesactivarEvento = False
        Me.DgrTransacciones.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrTransacciones.Location = New System.Drawing.Point(3, 3)
        Me.DgrTransacciones.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrTransacciones.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrTransacciones.MuestraGrupo = False
        Me.DgrTransacciones.MuestraTitulo = True
        Me.DgrTransacciones.Name = "DgrTransacciones"
        Me.DgrTransacciones.P_Edicion = 2
        Me.DgrTransacciones.Size = New System.Drawing.Size(629, 123)
        Me.DgrTransacciones.SoloLectura = False
        Me.DgrTransacciones.SoloLecturaW = False
        Me.DgrTransacciones.TabIndex = 14
        Me.DgrTransacciones.TeclaMaestro = False
        Me.DgrTransacciones.Titulo = "Transacciones"
        Me.DgrTransacciones.ValidaCeros = True
        '
        'DgrBodegas
        '
        Me.DgrBodegas.Adicionar = True
        Me.DgrBodegas.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DgrBodegas.AutoGuardar = False
        Me.DgrBodegas.CamposAnt = True
        Me.DgrBodegas.Defecto = True
        Me.DgrBodegas.DesactivarEvento = False
        Me.DgrBodegas.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrBodegas.Location = New System.Drawing.Point(316, 146)
        Me.DgrBodegas.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrBodegas.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrBodegas.MuestraGrupo = False
        Me.DgrBodegas.MuestraTitulo = True
        Me.DgrBodegas.Name = "DgrBodegas"
        Me.DgrBodegas.P_Edicion = 2
        Me.DgrBodegas.Size = New System.Drawing.Size(280, 54)
        Me.DgrBodegas.SoloLectura = False
        Me.DgrBodegas.SoloLecturaW = False
        Me.DgrBodegas.TabIndex = 16
        Me.DgrBodegas.TeclaMaestro = False
        Me.DgrBodegas.Titulo = "Bodegas"
        Me.DgrBodegas.ValidaCeros = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.Border = True
        Me.Panel2.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.Panel2.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.Panel2.Controls.Add(Me.BtnDuplicar)
        Me.Panel2.Controls.Add(Me.BtnGuardar)
        Me.Panel2.Controls.Add(Me.HgiCTPerfil)
        Me.Panel2.Controls.Add(Me.HgiTab1)
        Me.Panel2.CornerRadius = 20
        Me.Panel2.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.Panel2.Gradient = True
        Me.Panel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Panel2.GradientOffset = 1.0!
        Me.Panel2.GradientSize = New System.Drawing.Size(0, 0)
        Me.Panel2.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.Panel2.Grayscale = False
        Me.Panel2.Image = Nothing
        Me.Panel2.ImageAlpha = 75
        Me.Panel2.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.Panel2.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.Panel2.ImageSize = New System.Drawing.Size(48, 48)
        Me.Panel2.Location = New System.Drawing.Point(0, 38)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Rounded = True
        Me.Panel2.Size = New System.Drawing.Size(933, 603)
        Me.Panel2.TabIndex = 4
        '
        'BtnDuplicar
        '
        Me.BtnDuplicar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnDuplicar.Enabled = False
        Me.BtnDuplicar.ImageOptions.Image = CType(resources.GetObject("BtnDuplicar.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnDuplicar.Location = New System.Drawing.Point(682, 4)
        Me.BtnDuplicar.Name = "BtnDuplicar"
        Me.BtnDuplicar.Size = New System.Drawing.Size(90, 24)
        ToolTipTitleItem1.Text = "Duplicar permisos"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Permite duplicar los permisos de otro perfil al perfil actual"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.BtnDuplicar.SuperTip = SuperToolTip1
        Me.BtnDuplicar.TabIndex = 4
        Me.BtnDuplicar.Text = "Duplicar"
        '
        'FrmPermisosXPerfil
        '
        Me.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(959, 646)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPermisosXPerfil"
        Me.Tag = "HPermisosxPerfil"
        Me.Text = "Permisos X Perfil"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(Me.ArbolOpciones, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiTab1.ResumeLayout(False)
        Me.Generales.ResumeLayout(False)
        Me.TabExtrasAdm.ResumeLayout(False)
        Me.AlphaGradientPanel2.ResumeLayout(False)
        CType(Me.TabGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabGeneral.ResumeLayout(False)
        Me.TabPermisos.ResumeLayout(False)
        Me.AlphaGradientPanel1.ResumeLayout(False)
        CType(Me.DgrTransaccionesActivarDoc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrEmpresas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrTipoEvento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrEstados, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrActividades, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrConceptoPago, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrLineas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrTiposTercero, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrTiposDoc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrTransacciones, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrBodegas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HgiCTPerfil As FworkHgi.HgiComboTabla
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents BtnGuardar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents ArbolOpciones As DevExpress.XtraTreeList.TreeList
    Public WithEvents ImageCollection1 As DevExpress.Utils.ImageCollection
    Public WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents HgiTab1 As FworkHgi.HgiTab
    Friend WithEvents Generales As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TabExtrasAdm As DevExpress.XtraTab.XtraTabPage
    Public WithEvents AlphaGradientPanel2 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TabGeneral As FworkHgi.HgiTab
    Friend WithEvents TabPermisos As DevExpress.XtraTab.XtraTabPage
    Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrTiposTercero As FworkHgi.HgiGrid
    Friend WithEvents DgrTiposDoc As FworkHgi.HgiGrid
    Friend WithEvents DgrTransacciones As FworkHgi.HgiGrid
    Friend WithEvents DgrBodegas As FworkHgi.HgiGrid
    Friend WithEvents DgrLineas As FworkHgi.HgiGrid
    Friend WithEvents DgrConceptoPago As FworkHgi.HgiGrid
    Friend WithEvents DgrActividades As HgiGrid
    Public WithEvents Panel2 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrEstados As HgiGrid
    Friend WithEvents DgrTipoEvento As HgiGrid
    Friend WithEvents DgrEmpresas As HgiGrid
    Friend WithEvents DgrTransaccionesActivarDoc As HgiGrid
    Public WithEvents BtnDuplicar As DevExpress.XtraEditors.SimpleButton
End Class
