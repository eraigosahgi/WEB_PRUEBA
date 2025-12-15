Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmCrmParametro4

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCrmParametro4))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblCrmParametro4 = New FworkHgi.HgiComboTabla()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.FechaInicial = New FworkHgi.HgiFecha()
        Me.HgiLabel13 = New FworkHgi.HgiLabel()
        Me.FechaFinal = New FworkHgi.HgiFecha()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.HgiLabel11 = New FworkHgi.HgiLabel()
        Me.TxtOrden = New FworkHgi.HgiText()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.FechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FechaInicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FechaFinal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.TxtOrden.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(12, 277)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.TabIndex = 6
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
        Me.XtraTabControl1.Size = New System.Drawing.Size(496, 229)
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
        Me.Registro.Size = New System.Drawing.Size(467, 223)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiLabel11)
        Me.PanelPpal.Controls.Add(Me.TxtOrden)
        Me.PanelPpal.Controls.Add(Me.TblCrmParametro4)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.FechaInicial)
        Me.PanelPpal.Controls.Add(Me.HgiLabel13)
        Me.PanelPpal.Controls.Add(Me.FechaFinal)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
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
        Me.PanelPpal.Size = New System.Drawing.Size(467, 223)
        Me.PanelPpal.TabIndex = 1
        '
        'TblCrmParametro4
        '
        Me.TblCrmParametro4._EsConsulta = False
        Me.TblCrmParametro4._EsGrid = False
        Me.TblCrmParametro4._EsPersonaliza = False
        Me.TblCrmParametro4._EsTactil = False
        Me.TblCrmParametro4.BackColor = System.Drawing.Color.Transparent
        Me.TblCrmParametro4.CampoClave1 = Nothing
        Me.TblCrmParametro4.CampoDes = Nothing
        Me.TblCrmParametro4.Location = New System.Drawing.Point(10, 54)
        Me.TblCrmParametro4.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCrmParametro4.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCrmParametro4.Name = "TblCrmParametro4"
        Me.TblCrmParametro4.P_Edicion = -1
        Me.TblCrmParametro4.P_STT = Nothing
        Me.TblCrmParametro4.P_Tooltip = Nothing
        Me.TblCrmParametro4.PReadOnly = False
        Me.TblCrmParametro4.Size = New System.Drawing.Size(314, 20)
        Me.TblCrmParametro4.TabIndex = 34
        Me.TblCrmParametro4.Tabla = "TblCrmParametro4"
        Me.TblCrmParametro4.titulo = "Crm"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Location = New System.Drawing.Point(180, 169)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel3.TabIndex = 9
        Me.HgiLabel3.Text = "Fecha Final"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel3.Visible = False
        '
        'FechaInicial
        '
        Me.FechaInicial.EditValue = Nothing
        Me.FechaInicial.EnterMoveNextControl = True
        Me.FechaInicial.Location = New System.Drawing.Point(246, 143)
        Me.FechaInicial.MinimumSize = New System.Drawing.Size(75, 20)
        Me.FechaInicial.Name = "FechaInicial"
        Me.FechaInicial.P_Defecto = CType(1, Byte)
        Me.FechaInicial.P_HgiNavegar = Me.HgiNavegar1
        Me.FechaInicial.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.FechaInicial.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.FechaInicial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FechaInicial.Properties.Appearance.Options.UseBackColor = True
        Me.FechaInicial.Properties.Appearance.Options.UseFont = True
        Me.FechaInicial.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.FechaInicial.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.FechaInicial.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.FechaInicial.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.FechaInicial.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.FechaInicial.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.FechaInicial.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.FechaInicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.FechaInicial.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.FechaInicial.Properties.NullValuePrompt = "Null"
        Me.FechaInicial.Size = New System.Drawing.Size(91, 20)
        Me.FechaInicial.TabIndex = 8
        Me.FechaInicial.Visible = False
        '
        'HgiLabel13
        '
        Me.HgiLabel13.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel13.Appearance.Options.UseFont = True
        Me.HgiLabel13.Location = New System.Drawing.Point(180, 143)
        Me.HgiLabel13.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel13.Name = "HgiLabel13"
        Me.HgiLabel13.P_Defecto = CType(0, Byte)
        Me.HgiLabel13.P_Edicion = 1
        Me.HgiLabel13.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel13.TabIndex = 7
        Me.HgiLabel13.Text = "Fecha Inicial"
        Me.HgiLabel13.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel13.Visible = False
        '
        'FechaFinal
        '
        Me.FechaFinal.EditValue = Nothing
        Me.FechaFinal.EnterMoveNextControl = True
        Me.FechaFinal.Location = New System.Drawing.Point(246, 167)
        Me.FechaFinal.MinimumSize = New System.Drawing.Size(75, 20)
        Me.FechaFinal.Name = "FechaFinal"
        Me.FechaFinal.P_Defecto = CType(1, Byte)
        Me.FechaFinal.P_HgiNavegar = Me.HgiNavegar1
        Me.FechaFinal.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.FechaFinal.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.FechaFinal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FechaFinal.Properties.Appearance.Options.UseBackColor = True
        Me.FechaFinal.Properties.Appearance.Options.UseFont = True
        Me.FechaFinal.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.FechaFinal.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.FechaFinal.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.FechaFinal.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.FechaFinal.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.FechaFinal.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.FechaFinal.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.FechaFinal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.FechaFinal.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.FechaFinal.Properties.NullValuePrompt = "Null"
        Me.FechaFinal.Size = New System.Drawing.Size(91, 20)
        Me.FechaFinal.TabIndex = 6
        Me.FechaFinal.Visible = False
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(10, 32)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel2.TabIndex = 4
        Me.HgiLabel2.Text = "Descripcion"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(10, 10)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel1.TabIndex = 2
        Me.HgiLabel1.Text = "Código"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDescripcion
        '
        Me.TxtDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDescripcion.EnterMoveNextControl = True
        Me.TxtDescripcion.Location = New System.Drawing.Point(83, 32)
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.P_Defecto = CType(0, Byte)
        Me.TxtDescripcion.P_Edicion = 1
        Me.TxtDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDescripcion.P_Muestra = False
        Me.TxtDescripcion.P_Tabla = ""
        Me.TxtDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDescripcion.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtDescripcion.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtDescripcion.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.AppearanceDisabled.Options.UseForeColor = True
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
        Me.TxtDescripcion.Size = New System.Drawing.Size(362, 20)
        Me.TxtDescripcion.TabIndex = 5
        Me.TxtDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(83, 10)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = "TblCrmParametro4"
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
        Me.HgiText1.TabIndex = 3
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(467, 223)
        Me.Detalle.Tag = -1
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(3, 3)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.Size = New System.Drawing.Size(319, 187)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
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
        Me.PanelTitulo.Location = New System.Drawing.Point(4, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(496, 35)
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
        'HgiLabel11
        '
        Me.HgiLabel11.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel11.Appearance.Options.UseFont = True
        Me.HgiLabel11.Location = New System.Drawing.Point(10, 78)
        Me.HgiLabel11.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel11.Name = "HgiLabel11"
        Me.HgiLabel11.P_Defecto = CType(0, Byte)
        Me.HgiLabel11.P_Edicion = -1
        Me.HgiLabel11.Size = New System.Drawing.Size(30, 20)
        Me.HgiLabel11.TabIndex = 35
        Me.HgiLabel11.Text = "Orden"
        Me.HgiLabel11.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtOrden
        '
        Me.TxtOrden.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtOrden.EnterMoveNextControl = True
        Me.TxtOrden.Location = New System.Drawing.Point(83, 75)
        Me.TxtOrden.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtOrden.Name = "TxtOrden"
        Me.TxtOrden.P_Defecto = CType(1, Byte)
        Me.TxtOrden.P_Edicion = -1
        Me.TxtOrden.P_HgiNavegar = Nothing
        Me.TxtOrden.P_Muestra = False
        Me.TxtOrden.P_Tabla = ""
        Me.TxtOrden.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtOrden.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtOrden.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtOrden.Properties.Appearance.Options.UseBackColor = True
        Me.TxtOrden.Properties.Appearance.Options.UseFont = True
        Me.TxtOrden.Properties.Appearance.Options.UseForeColor = True
        Me.TxtOrden.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtOrden.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtOrden.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtOrden.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtOrden.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtOrden.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtOrden.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtOrden.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtOrden.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtOrden.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtOrden.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.TxtOrden.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtOrden.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtOrden.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtOrden.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtOrden.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtOrden.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtOrden.Size = New System.Drawing.Size(47, 20)
        Me.TxtOrden.TabIndex = 36
        Me.TxtOrden.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'FrmCrmParametro4
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(567, 340)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmCrmParametro4"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "AProdParametro1"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.FechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FechaInicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FechaFinal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(Me.TxtOrden.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Friend WithEvents FechaFinal As HgiFecha
    Friend WithEvents HgiLabel3 As HgiLabel
    Friend WithEvents FechaInicial As HgiFecha
    Friend WithEvents HgiLabel13 As HgiLabel
    Friend WithEvents TblCrmParametro4 As HgiComboTabla
    Friend WithEvents HgiLabel11 As HgiLabel
    Friend WithEvents TxtOrden As HgiText
#End Region
End Class