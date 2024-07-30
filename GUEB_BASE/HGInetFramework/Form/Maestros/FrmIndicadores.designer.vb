Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmIndicadores

#Region "Código generado por el Diseñador de Windows Forms "
    <System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
        MyBase.New()
        'Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
    End Sub
    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
        If Disposing Then
            If Not components Is Nothing Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(Disposing)
    End Sub
    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer
    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar mediante el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmIndicadores))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TxtFuente = New FworkHgi.HgiText()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtFrecuencia = New FworkHgi.HgiText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TblAreas = New FworkHgi.HgiComboTabla()
        Me.TxtDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me._LAbel1_1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtFuente.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFrecuencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(6, 277)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.TabIndex = 29
        '
        'ColorFondo3
        '
        Me.ColorFondo3.Alpha = 255
        Me.ColorFondo3.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo3.Parent = Nothing
        '
        'ColorFondo4
        '
        Me.ColorFondo4.Alpha = 255
        Me.ColorFondo4.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo4.Parent = Nothing
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.XtraTabControl1.Location = New System.Drawing.Point(6, 42)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(529, 229)
        Me.XtraTabControl1.TabIndex = 21
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.PanelPpal)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(500, 223)
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TxtFuente)
        Me.PanelPpal.Controls.Add(Me.Label3)
        Me.PanelPpal.Controls.Add(Me.TxtFrecuencia)
        Me.PanelPpal.Controls.Add(Me.Label1)
        Me.PanelPpal.Controls.Add(Me.TblAreas)
        Me.PanelPpal.Controls.Add(Me.TxtDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.Controls.Add(Me._LAbel1_1)
        Me.PanelPpal.Controls.Add(Me.Label2)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPpal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelPpal.Gradient = True
        Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPpal.GradientOffset = 1.0!
        Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPpal.Grayscale = False
        Me.PanelPpal.Image = Nothing
        Me.PanelPpal.ImageAlpha = 75
        Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPpal.Location = New System.Drawing.Point(0, 0)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(500, 223)
        Me.PanelPpal.TabIndex = 28
        '
        'TxtFuente
        '
        Me.TxtFuente.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtFuente.EnterMoveNextControl = True
        Me.TxtFuente.Location = New System.Drawing.Point(76, 96)
        Me.TxtFuente.Name = "TxtFuente"
        Me.TxtFuente.P_Defecto = CType(0, Byte)
        Me.TxtFuente.P_Edicion = CType(1, Byte)
        Me.TxtFuente.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtFuente.P_Muestra = True
        Me.TxtFuente.P_Tabla = ""
        Me.TxtFuente.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtFuente.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtFuente.Properties.Appearance.Options.UseBackColor = True
        Me.TxtFuente.Properties.Appearance.Options.UseForeColor = True
        Me.TxtFuente.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtFuente.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFuente.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtFuente.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtFuente.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtFuente.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtFuente.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtFuente.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtFuente.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtFuente.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtFuente.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtFuente.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFuente.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtFuente.Properties.ValidateOnEnterKey = True
        Me.TxtFuente.Size = New System.Drawing.Size(387, 20)
        Me.TxtFuente.TabIndex = 37
        Me.TxtFuente.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(5, 96)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(65, 16)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "&Fuente"
        '
        'TxtFrecuencia
        '
        Me.TxtFrecuencia.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtFrecuencia.EnterMoveNextControl = True
        Me.TxtFrecuencia.Location = New System.Drawing.Point(76, 74)
        Me.TxtFrecuencia.Name = "TxtFrecuencia"
        Me.TxtFrecuencia.P_Defecto = CType(0, Byte)
        Me.TxtFrecuencia.P_Edicion = CType(1, Byte)
        Me.TxtFrecuencia.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtFrecuencia.P_Muestra = True
        Me.TxtFrecuencia.P_Tabla = ""
        Me.TxtFrecuencia.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtFrecuencia.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtFrecuencia.Properties.Appearance.Options.UseBackColor = True
        Me.TxtFrecuencia.Properties.Appearance.Options.UseForeColor = True
        Me.TxtFrecuencia.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtFrecuencia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFrecuencia.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtFrecuencia.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtFrecuencia.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtFrecuencia.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtFrecuencia.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtFrecuencia.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtFrecuencia.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtFrecuencia.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtFrecuencia.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtFrecuencia.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFrecuencia.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtFrecuencia.Properties.ValidateOnEnterKey = True
        Me.TxtFrecuencia.Size = New System.Drawing.Size(387, 20)
        Me.TxtFrecuencia.TabIndex = 35
        Me.TxtFrecuencia.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(5, 74)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(65, 16)
        Me.Label1.TabIndex = 36
        Me.Label1.Text = "&Frecuencia"
        '
        'TblAreas
        '
        Me.TblAreas._EsConsulta = False
        Me.TblAreas._EsGrid = False
        Me.TblAreas._EsPersonaliza = False
        Me.TblAreas._EsTactil = False
        Me.TblAreas.BackColor = System.Drawing.Color.Transparent
        Me.TblAreas.CampoClave1 = Nothing
        Me.TblAreas.CampoDes = Nothing
        Me.TblAreas.Location = New System.Drawing.Point(5, 52)
        Me.TblAreas.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblAreas.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblAreas.Name = "TblAreas"
        Me.TblAreas.P_Edicion = CType(1, Byte)
        Me.TblAreas.P_STT = Nothing
        Me.TblAreas.P_Tooltip = Nothing
        Me.TblAreas.PReadOnly = False
        Me.TblAreas.Size = New System.Drawing.Size(360, 20)
        Me.TblAreas.TabIndex = 34
        Me.TblAreas.Tabla = "TblAreas"
        Me.TblAreas.titulo = "Area"
        '
        'TxtDescripcion
        '
        Me.TxtDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDescripcion.EnterMoveNextControl = True
        Me.TxtDescripcion.Location = New System.Drawing.Point(76, 30)
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.P_Defecto = CType(0, Byte)
        Me.TxtDescripcion.P_Edicion = CType(1, Byte)
        Me.TxtDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDescripcion.P_Muestra = True
        Me.TxtDescripcion.P_Tabla = ""
        Me.TxtDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDescripcion.Properties.ValidateOnEnterKey = True
        Me.TxtDescripcion.Size = New System.Drawing.Size(387, 20)
        Me.TxtDescripcion.TabIndex = 2
        Me.TxtDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(76, 4)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = CType(1, Byte)
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = True
        Me.HgiText1.P_Tabla = "TblVariables"
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText1.Properties.ValidateOnEnterKey = True
        Me.HgiText1.Size = New System.Drawing.Size(66, 20)
        Me.HgiText1.TabIndex = 1
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        '_LAbel1_1
        '
        Me._LAbel1_1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me._LAbel1_1.BackColor = System.Drawing.Color.Transparent
        Me._LAbel1_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._LAbel1_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._LAbel1_1.Location = New System.Drawing.Point(5, 15)
        Me._LAbel1_1.Name = "_LAbel1_1"
        Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
        Me._LAbel1_1.TabIndex = 32
        Me._LAbel1_1.Text = "*&Código "
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(5, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(65, 16)
        Me.Label2.TabIndex = 33
        Me.Label2.Text = "&Descripción"
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(500, 223)
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = CType(1, Byte)
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(500, 223)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'RepositoryItemTimeEdit1
        '
        Me.RepositoryItemTimeEdit1.AutoHeight = False
        Me.RepositoryItemTimeEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.RepositoryItemTimeEdit1.Name = "RepositoryItemTimeEdit1"
        '
        'DxErrorProvider1
        '
        Me.DxErrorProvider1.ContainerControl = Me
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(523, 35)
        Me.PanelTitulo.TabIndex = 22
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'FrmIndicadores
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(567, 351)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmIndicadores"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "UIndicadores"
        Me.Text = "Indicadores"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.TxtFuente.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFrecuencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
    Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Friend WithEvents TxtFuente As FworkHgi.HgiText
    Public WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TxtFrecuencia As FworkHgi.HgiText
    Public WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TblAreas As FworkHgi.HgiComboTabla
#End Region
End Class