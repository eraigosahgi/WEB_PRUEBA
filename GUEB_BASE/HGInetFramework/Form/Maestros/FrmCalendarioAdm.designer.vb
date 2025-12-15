Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmCalendarioAdm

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCalendarioAdm))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.DgrDiasIva = New FworkHgi.HgiGrid()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.Festivos = New FworkHgi.HgiText()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.Dias = New FworkHgi.HgiText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.TxtTasa = New FworkHgi.HgiText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiGrid2 = New FworkHgi.HgiGrid()
        Me.TxtAno = New FworkHgi.HgiText()
        Me.DateFechaF = New DevExpress.XtraEditors.DateEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DateFechaI = New DevExpress.XtraEditors.DateEdit()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemTextEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.DgrDiasIva, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Festivos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Dias.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTasa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiGrid2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DateFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DateFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DateFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DateFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(2, 257)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.TabIndex = 0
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
        Me.XtraTabControl1.Location = New System.Drawing.Point(1, 42)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(540, 209)
        Me.XtraTabControl1.TabIndex = 1
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.PanelPpal)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(511, 203)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiLabel5)
        Me.PanelPpal.Controls.Add(Me.DgrDiasIva)
        Me.PanelPpal.Controls.Add(Me.HgiLabel4)
        Me.PanelPpal.Controls.Add(Me.Festivos)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.Dias)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.TxtTasa)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.HgiGrid2)
        Me.PanelPpal.Controls.Add(Me.TxtAno)
        Me.PanelPpal.Controls.Add(Me.DateFechaF)
        Me.PanelPpal.Controls.Add(Me.Label3)
        Me.PanelPpal.Controls.Add(Me.DateFechaI)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.Controls.Add(Me.Label1)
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
        Me.PanelPpal.Size = New System.Drawing.Size(511, 203)
        Me.PanelPpal.TabIndex = 0
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(8, 34)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(36, 20)
        Me.HgiLabel5.TabIndex = 17
        Me.HgiLabel5.Text = "Periodo"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrDiasIva
        '
        Me.DgrDiasIva.Adicionar = True
        Me.DgrDiasIva.AutoGuardar = False
        Me.DgrDiasIva.CamposAnt = True
        Me.DgrDiasIva.Defecto = True
        Me.DgrDiasIva.DesactivarEvento = False
        Me.DgrDiasIva.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDiasIva.Location = New System.Drawing.Point(382, 11)
        Me.DgrDiasIva.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDiasIva.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDiasIva.MuestraGrupo = False
        Me.DgrDiasIva.MuestraTitulo = True
        Me.DgrDiasIva.Name = "DgrDiasIva"
        Me.DgrDiasIva.P_Edicion = 1
        Me.DgrDiasIva.Size = New System.Drawing.Size(115, 166)
        Me.DgrDiasIva.SoloLectura = False
        Me.DgrDiasIva.SoloLecturaW = False
        Me.DgrDiasIva.TabIndex = 16
        Me.DgrDiasIva.TabStop = False
        Me.DgrDiasIva.TeclaMaestro = False
        Me.DgrDiasIva.Titulo = "Dias Sin IVA"
        Me.DgrDiasIva.ValidaCeros = True
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(8, 12)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(19, 20)
        Me.HgiLabel4.TabIndex = 15
        Me.HgiLabel4.Text = "Año"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Festivos
        '
        Me.Festivos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.Festivos.EnterMoveNextControl = True
        Me.Festivos.Location = New System.Drawing.Point(75, 144)
        Me.Festivos.Name = "Festivos"
        Me.Festivos.P_Defecto = CType(0, Byte)
        Me.Festivos.P_Edicion = 1
        Me.Festivos.P_HgiNavegar = Me.HgiNavegar1
        Me.Festivos.P_Muestra = True
        Me.Festivos.P_Tabla = ""
        Me.Festivos.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Festivos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Festivos.Properties.Appearance.Options.UseBackColor = True
        Me.Festivos.Properties.Appearance.Options.UseForeColor = True
        Me.Festivos.Properties.Appearance.Options.UseTextOptions = True
        Me.Festivos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Festivos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.Festivos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.Festivos.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.Festivos.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.Festivos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Festivos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Festivos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Festivos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Festivos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Festivos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Festivos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Festivos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Festivos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Festivos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Festivos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Festivos.Properties.ValidateOnEnterKey = True
        Me.Festivos.Size = New System.Drawing.Size(36, 20)
        Me.Festivos.TabIndex = 6
        Me.Festivos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(8, 144)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(40, 20)
        Me.HgiLabel3.TabIndex = 25
        Me.HgiLabel3.Text = "Festivos"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Dias
        '
        Me.Dias.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.Dias.EnterMoveNextControl = True
        Me.Dias.Location = New System.Drawing.Point(75, 122)
        Me.Dias.Name = "Dias"
        Me.Dias.P_Defecto = CType(0, Byte)
        Me.Dias.P_Edicion = 1
        Me.Dias.P_HgiNavegar = Me.HgiNavegar1
        Me.Dias.P_Muestra = True
        Me.Dias.P_Tabla = ""
        Me.Dias.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Dias.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Dias.Properties.Appearance.Options.UseBackColor = True
        Me.Dias.Properties.Appearance.Options.UseForeColor = True
        Me.Dias.Properties.Appearance.Options.UseTextOptions = True
        Me.Dias.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Dias.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.Dias.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.Dias.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.Dias.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.Dias.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Dias.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Dias.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Dias.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Dias.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Dias.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Dias.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Dias.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Dias.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Dias.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Dias.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Dias.Properties.ValidateOnEnterKey = True
        Me.Dias.Size = New System.Drawing.Size(36, 20)
        Me.Dias.TabIndex = 5
        Me.Dias.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(8, 122)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(20, 20)
        Me.HgiLabel2.TabIndex = 23
        Me.HgiLabel2.Text = "Días"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtTasa
        '
        Me.TxtTasa.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTasa.EnterMoveNextControl = True
        Me.TxtTasa.Location = New System.Drawing.Point(75, 100)
        Me.TxtTasa.Name = "TxtTasa"
        Me.TxtTasa.P_Defecto = CType(0, Byte)
        Me.TxtTasa.P_Edicion = -1
        Me.TxtTasa.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtTasa.P_Muestra = True
        Me.TxtTasa.P_Tabla = ""
        Me.TxtTasa.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTasa.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTasa.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTasa.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTasa.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTasa.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTasa.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtTasa.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtTasa.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtTasa.Properties.AppearanceDisabled.Options.UseForeColor = True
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
        Me.TxtTasa.Properties.Mask.EditMask = "p4"
        Me.TxtTasa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtTasa.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtTasa.Properties.ValidateOnEnterKey = True
        Me.TxtTasa.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtTasa.Size = New System.Drawing.Size(66, 20)
        Me.TxtTasa.TabIndex = 4
        Me.TxtTasa.TipoDato = FworkHgi.HgiText.TipoDatos.Libre
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(8, 100)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = -1
        Me.HgiLabel1.Size = New System.Drawing.Size(23, 20)
        Me.HgiLabel1.TabIndex = 22
        Me.HgiLabel1.Text = "Tasa"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGrid2
        '
        Me.HgiGrid2.Adicionar = True
        Me.HgiGrid2.AutoGuardar = False
        Me.HgiGrid2.CamposAnt = True
        Me.HgiGrid2.Defecto = True
        Me.HgiGrid2.DesactivarEvento = False
        Me.HgiGrid2.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.HgiGrid2.Location = New System.Drawing.Point(165, 11)
        Me.HgiGrid2.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid2.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid2.MuestraGrupo = False
        Me.HgiGrid2.MuestraTitulo = True
        Me.HgiGrid2.Name = "HgiGrid2"
        Me.HgiGrid2.P_Edicion = 1
        Me.HgiGrid2.Size = New System.Drawing.Size(211, 166)
        Me.HgiGrid2.SoloLectura = False
        Me.HgiGrid2.SoloLecturaW = False
        Me.HgiGrid2.TabIndex = 13
        Me.HgiGrid2.TabStop = False
        Me.HgiGrid2.TeclaMaestro = False
        Me.HgiGrid2.Titulo = "Festivos"
        Me.HgiGrid2.ValidaCeros = True
        '
        'TxtAno
        '
        Me.TxtAno.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAno.EnterMoveNextControl = True
        Me.TxtAno.Location = New System.Drawing.Point(75, 12)
        Me.TxtAno.Name = "TxtAno"
        Me.TxtAno.P_Defecto = CType(0, Byte)
        Me.TxtAno.P_Edicion = -1
        Me.TxtAno.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtAno.P_Muestra = True
        Me.TxtAno.P_Tabla = ""
        Me.TxtAno.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAno.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAno.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAno.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAno.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAno.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtAno.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtAno.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtAno.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtAno.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtAno.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAno.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAno.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAno.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAno.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAno.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAno.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAno.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAno.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAno.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAno.Properties.ValidateOnEnterKey = True
        Me.TxtAno.Size = New System.Drawing.Size(36, 20)
        Me.TxtAno.TabIndex = 14
        Me.TxtAno.TabStop = False
        Me.TxtAno.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'DateFechaF
        '
        Me.DateFechaF.EditValue = New Date(2009, 12, 14, 10, 26, 18, 0)
        Me.DateFechaF.EnterMoveNextControl = True
        Me.DateFechaF.Location = New System.Drawing.Point(74, 78)
        Me.DateFechaF.Name = "DateFechaF"
        Me.DateFechaF.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DateFechaF.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DateFechaF.Properties.Appearance.Options.UseBackColor = True
        Me.DateFechaF.Properties.Appearance.Options.UseForeColor = True
        Me.DateFechaF.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DateFechaF.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DateFechaF.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DateFechaF.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DateFechaF.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DateFechaF.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.DateFechaF.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DateFechaF.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DateFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DateFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DateFechaF.Properties.NullDate = New Date(2009, 12, 14, 10, 37, 14, 267)
        Me.DateFechaF.Size = New System.Drawing.Size(85, 20)
        Me.DateFechaF.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(8, 78)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(80, 17)
        Me.Label3.TabIndex = 21
        Me.Label3.Text = "Fecha Final"
        '
        'DateFechaI
        '
        Me.DateFechaI.EditValue = New Date(2009, 12, 14, 10, 25, 35, 0)
        Me.DateFechaI.EnterMoveNextControl = True
        Me.DateFechaI.Location = New System.Drawing.Point(74, 56)
        Me.DateFechaI.Name = "DateFechaI"
        Me.DateFechaI.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DateFechaI.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DateFechaI.Properties.Appearance.Options.UseBackColor = True
        Me.DateFechaI.Properties.Appearance.Options.UseForeColor = True
        Me.DateFechaI.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DateFechaI.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DateFechaI.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DateFechaI.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DateFechaI.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DateFechaI.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.DateFechaI.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DateFechaI.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DateFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DateFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DateFechaI.Properties.NullDate = New Date(2009, 12, 14, 10, 37, 5, 548)
        Me.DateFechaI.Size = New System.Drawing.Size(85, 20)
        Me.DateFechaI.TabIndex = 2
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(75, 34)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = -1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = True
        Me.HgiText1.P_Tabla = "TblCalendarioAdm"
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.HgiText1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.HgiText1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceDisabled.Options.UseForeColor = True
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
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(8, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(80, 17)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Fecha Inicial"
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(511, 203)
        Me.Detalle.Tag = -1
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.DesactivarEvento = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemTextEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(511, 203)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemTextEdit1
        '
        Me.RepositoryItemTextEdit1.AutoHeight = False
        Me.RepositoryItemTextEdit1.DisplayFormat.FormatString = "n0"
        Me.RepositoryItemTextEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.RepositoryItemTextEdit1.EditFormat.FormatString = "n0"
        Me.RepositoryItemTextEdit1.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.RepositoryItemTextEdit1.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.RepositoryItemTextEdit1.Name = "RepositoryItemTextEdit1"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(539, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'FrmCalendarioAdm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(540, 316)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmCalendarioAdm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "ACalendario"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.DgrDiasIva, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Festivos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Dias.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTasa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiGrid2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DateFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DateFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DateFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DateFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).EndInit()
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
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Friend WithEvents DateFechaI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents DateFechaF As DevExpress.XtraEditors.DateEdit
    Public WithEvents Label3 As System.Windows.Forms.Label
    Public WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TxtAno As FworkHgi.HgiText
    Friend WithEvents HgiGrid2 As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemTextEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents Festivos As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents Dias As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtTasa As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As HgiLabel
    Friend WithEvents DgrDiasIva As HgiGrid
    Friend WithEvents HgiLabel5 As HgiLabel
End Class