Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmFondos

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
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiComboMultiple1 = New FworkHgi.HgiComboMultiple()
        Me.HgiText4 = New FworkHgi.HgiText()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.HgiText3 = New FworkHgi.HgiText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.HgiText2 = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me._LAbel1_1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.HgiComboMultiple1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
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
        Me.XtraTabControl1.Location = New System.Drawing.Point(3, 43)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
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
        Me.PanelPpal.Controls.Add(Me.HgiComboMultiple1)
        Me.PanelPpal.Controls.Add(Me.HgiText4)
        Me.PanelPpal.Controls.Add(Me.Label3)
        Me.PanelPpal.Controls.Add(Me.HgiText3)
        Me.PanelPpal.Controls.Add(Me.Label1)
        Me.PanelPpal.Controls.Add(Me.HgiText2)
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
        'HgiComboMultiple1
        '
        Me.HgiComboMultiple1.EnterMoveNextControl = True
        Me.HgiComboMultiple1.Location = New System.Drawing.Point(76, 91)
        Me.HgiComboMultiple1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiComboMultiple1.Name = "HgiComboMultiple1"
        Me.HgiComboMultiple1.P_Defecto = CType(0, Byte)
        Me.HgiComboMultiple1.P_Edicion = CType(1, Byte)
        Me.HgiComboMultiple1.P_OcultarColumna0 = True
        Me.HgiComboMultiple1.P_OcultarColumna2 = True
        Me.HgiComboMultiple1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiComboMultiple1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiComboMultiple1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiComboMultiple1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiComboMultiple1.Properties.Appearance.Options.UseFont = True
        Me.HgiComboMultiple1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiComboMultiple1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiComboMultiple1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiComboMultiple1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiComboMultiple1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiComboMultiple1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiComboMultiple1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiComboMultiple1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiComboMultiple1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiComboMultiple1.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.HgiComboMultiple1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiComboMultiple1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiComboMultiple1.Size = New System.Drawing.Size(193, 20)
        Me.HgiComboMultiple1.TabIndex = 42
        '
        'HgiText4
        '
        Me.HgiText4.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText4.EnterMoveNextControl = True
        Me.HgiText4.Location = New System.Drawing.Point(230, 56)
        Me.HgiText4.Name = "HgiText4"
        Me.HgiText4.P_Defecto = CType(0, Byte)
        Me.HgiText4.P_Edicion = CType(1, Byte)
        Me.HgiText4.P_Muestra = True
        Me.HgiText4.P_Tabla = ""
        Me.HgiText4.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText4.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText4.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText4.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText4.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText4.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText4.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.White
        Me.HgiText4.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.HgiText4.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText4.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText4.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText4.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText4.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText4.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText4.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText4.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText4.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText4.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText4.Properties.MaxLength = 1
        Me.HgiText4.Properties.ValidateOnEnterKey = True
        Me.HgiText4.Size = New System.Drawing.Size(21, 20)
        Me.HgiText4.TabIndex = 3
        Me.HgiText4.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(6, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(65, 16)
        Me.Label3.TabIndex = 39
        Me.Label3.Text = "&Nit"
        '
        'HgiText3
        '
        Me.HgiText3.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText3.EnterMoveNextControl = True
        Me.HgiText3.Location = New System.Drawing.Point(76, 56)
        Me.HgiText3.Name = "HgiText3"
        Me.HgiText3.P_Defecto = CType(0, Byte)
        Me.HgiText3.P_Edicion = CType(1, Byte)
        Me.HgiText3.P_Muestra = True
        Me.HgiText3.P_Tabla = ""
        Me.HgiText3.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText3.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText3.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText3.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText3.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText3.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText3.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText3.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText3.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText3.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText3.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText3.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText3.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText3.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText3.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText3.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText3.Properties.ValidateOnEnterKey = True
        Me.HgiText3.Size = New System.Drawing.Size(151, 20)
        Me.HgiText3.TabIndex = 2
        Me.HgiText3.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(3, 94)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(65, 16)
        Me.Label1.TabIndex = 37
        Me.Label1.Text = "&Tipo Fondo"
        '
        'HgiText2
        '
        Me.HgiText2.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText2.EnterMoveNextControl = True
        Me.HgiText2.Location = New System.Drawing.Point(76, 30)
        Me.HgiText2.Name = "HgiText2"
        Me.HgiText2.P_Defecto = CType(0, Byte)
        Me.HgiText2.P_Edicion = CType(1, Byte)
        Me.HgiText2.P_Muestra = True
        Me.HgiText2.P_Tabla = ""
        Me.HgiText2.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText2.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText2.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText2.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText2.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText2.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText2.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText2.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText2.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText2.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText2.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText2.Properties.ValidateOnEnterKey = True
        Me.HgiText2.Size = New System.Drawing.Size(387, 20)
        Me.HgiText2.TabIndex = 1
        Me.HgiText2.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(76, 4)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = CType(1, Byte)
        Me.HgiText1.P_Muestra = True
        Me.HgiText1.P_Tabla = ""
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
        Me.HgiText1.TabIndex = 0
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        '_LAbel1_1
        '
        Me._LAbel1_1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me._LAbel1_1.BackColor = System.Drawing.Color.Transparent
        Me._LAbel1_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._LAbel1_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._LAbel1_1.Location = New System.Drawing.Point(5, 8)
        Me._LAbel1_1.Name = "_LAbel1_1"
        Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
        Me._LAbel1_1.TabIndex = 32
        Me._LAbel1_1.Text = "*&Titulo "
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(5, 31)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(65, 16)
        Me.Label2.TabIndex = 33
        Me.Label2.Text = "&Nombre"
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
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemLookUpEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(500, 223)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemLookUpEdit1
        '
        Me.RepositoryItemLookUpEdit1.AutoHeight = False
        Me.RepositoryItemLookUpEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemLookUpEdit1.Name = "RepositoryItemLookUpEdit1"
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
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(4, 273)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.TabIndex = 30
        '
        'FrmFondos
        '
        Me.Appearance.BackColor = System.Drawing.SystemColors.Control
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(549, 340)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmFondos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "AFondos"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.HgiComboMultiple1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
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
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiText2 As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents HgiText4 As FworkHgi.HgiText
    Public WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents HgiText3 As FworkHgi.HgiText
    Friend WithEvents HgiComboMultiple1 As FworkHgi.HgiComboMultiple
    Public WithEvents HgiNavegar1 As HgiNavegar
#End Region
End Class