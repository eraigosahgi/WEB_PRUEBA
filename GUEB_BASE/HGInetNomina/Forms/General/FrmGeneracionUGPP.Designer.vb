<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmGeneracionUGPP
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
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Tab = New FworkHgi.HgiTab()
        Me.TabSalarios = New DevExpress.XtraTab.XtraTabPage()
        Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnGenerarSalarios = New System.Windows.Forms.Button()
        Me.ArcArchivo = New FworkHgi.HgiArchivo()
        Me.CmdCargarSalarios = New System.Windows.Forms.Button()
        Me.GBFecha = New System.Windows.Forms.GroupBox()
        Me.DatFechaF = New FworkHgi.HgiFecha()
        Me.DatFechaI = New FworkHgi.HgiFecha()
        Me.LblFechaF = New FworkHgi.HgiLabel()
        Me.LblFechaI = New FworkHgi.HgiLabel()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.DgrDatosSalario = New FworkHgi.HgiGrid()
        Me.TabCompesacion = New DevExpress.XtraTab.XtraTabPage()
        Me.ArcArchivoCom = New FworkHgi.HgiArchivo()
        Me.BtnCargarCom = New System.Windows.Forms.Button()
        Me.BtnGenerarCom = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.DatFechaFCom = New FworkHgi.HgiFecha()
        Me.DatFechaICom = New FworkHgi.HgiFecha()
        Me.LblFechaFCom = New FworkHgi.HgiLabel()
        Me.LblFechaICom = New FworkHgi.HgiLabel()
        Me.DgrDatosCom = New FworkHgi.HgiGrid()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal.SuspendLayout()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tab.SuspendLayout()
        Me.TabSalarios.SuspendLayout()
        Me.AlphaGradientPanel1.SuspendLayout()
        Me.GBFecha.SuspendLayout()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDatosSalario, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabCompesacion.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DatFechaFCom.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaFCom.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaICom.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaICom.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDatosCom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Tab)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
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
        Me.PanelPpal.Location = New System.Drawing.Point(8, 42)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(687, 393)
        Me.PanelPpal.TabIndex = 3
        '
        'Tab
        '
        Me.Tab.Location = New System.Drawing.Point(3, 3)
        Me.Tab.LookAndFeel.SkinName = "Black"
        Me.Tab.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedTabPage = Me.TabSalarios
        Me.Tab.Size = New System.Drawing.Size(686, 387)
        Me.Tab.TabIndex = 121
        Me.Tab.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.TabSalarios, Me.TabCompesacion})
        Me.Tab.TabStop = False
        '
        'TabSalarios
        '
        Me.TabSalarios.Controls.Add(Me.AlphaGradientPanel1)
        Me.TabSalarios.Name = "TabSalarios"
        Me.TabSalarios.Size = New System.Drawing.Size(681, 361)
        Me.TabSalarios.Tag = -1
        Me.TabSalarios.Text = "Salarios"
        '
        'AlphaGradientPanel1
        '
        Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
        Me.AlphaGradientPanel1.Border = True
        Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.AlphaGradientPanel1.Controls.Add(Me.BtnGenerarSalarios)
        Me.AlphaGradientPanel1.Controls.Add(Me.ArcArchivo)
        Me.AlphaGradientPanel1.Controls.Add(Me.CmdCargarSalarios)
        Me.AlphaGradientPanel1.Controls.Add(Me.GBFecha)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiText1)
        Me.AlphaGradientPanel1.Controls.Add(Me.DgrDatosSalario)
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
        Me.AlphaGradientPanel1.Location = New System.Drawing.Point(6, 3)
        Me.AlphaGradientPanel1.Name = "AlphaGradientPanel1"
        Me.AlphaGradientPanel1.Rounded = True
        Me.AlphaGradientPanel1.Size = New System.Drawing.Size(672, 355)
        Me.AlphaGradientPanel1.TabIndex = 123
        '
        'BtnGenerarSalarios
        '
        Me.BtnGenerarSalarios.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnGenerarSalarios.Location = New System.Drawing.Point(548, 269)
        Me.BtnGenerarSalarios.Name = "BtnGenerarSalarios"
        Me.BtnGenerarSalarios.Size = New System.Drawing.Size(106, 32)
        Me.BtnGenerarSalarios.TabIndex = 126
        Me.BtnGenerarSalarios.Text = "Generar"
        Me.BtnGenerarSalarios.UseVisualStyleBackColor = True
        '
        'ArcArchivo
        '
        Me.ArcArchivo.Archivos = "Archivos de texto (*.xlsx)|*.xls|Todos los archivos (*.*)|*.*"
        Me.ArcArchivo.EsCopia = False
        Me.ArcArchivo.Location = New System.Drawing.Point(278, 307)
        Me.ArcArchivo.Name = "ArcArchivo"
        Me.ArcArchivo.Size = New System.Drawing.Size(234, 21)
        Me.ArcArchivo.TabIndex = 124
        Me.ArcArchivo.TipoDialogo = CType(1, Byte)
        Me.ArcArchivo.Titulo = "Archivo"
        '
        'CmdCargarSalarios
        '
        Me.CmdCargarSalarios.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CmdCargarSalarios.Location = New System.Drawing.Point(548, 231)
        Me.CmdCargarSalarios.Name = "CmdCargarSalarios"
        Me.CmdCargarSalarios.Size = New System.Drawing.Size(106, 32)
        Me.CmdCargarSalarios.TabIndex = 125
        Me.CmdCargarSalarios.Text = "Cargar"
        Me.CmdCargarSalarios.UseVisualStyleBackColor = True
        '
        'GBFecha
        '
        Me.GBFecha.Controls.Add(Me.DatFechaF)
        Me.GBFecha.Controls.Add(Me.DatFechaI)
        Me.GBFecha.Controls.Add(Me.LblFechaF)
        Me.GBFecha.Controls.Add(Me.LblFechaI)
        Me.GBFecha.Location = New System.Drawing.Point(73, 242)
        Me.GBFecha.Name = "GBFecha"
        Me.GBFecha.Size = New System.Drawing.Size(166, 86)
        Me.GBFecha.TabIndex = 120
        Me.GBFecha.TabStop = False
        Me.GBFecha.Text = "Rango de Generación"
        '
        'DatFechaF
        '
        Me.DatFechaF.EditValue = Nothing
        Me.DatFechaF.EnterMoveNextControl = True
        Me.DatFechaF.Location = New System.Drawing.Point(76, 51)
        Me.DatFechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaF.Name = "DatFechaF"
        Me.DatFechaF.P_Defecto = CType(0, Byte)
        Me.DatFechaF.P_HgiNavegar = Nothing
        Me.DatFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaF.Properties.Appearance.Options.UseFont = True
        Me.DatFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaF.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaF.TabIndex = 123
        '
        'DatFechaI
        '
        Me.DatFechaI.EditValue = Nothing
        Me.DatFechaI.EnterMoveNextControl = True
        Me.DatFechaI.Location = New System.Drawing.Point(76, 29)
        Me.DatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaI.Name = "DatFechaI"
        Me.DatFechaI.P_Defecto = CType(0, Byte)
        Me.DatFechaI.P_HgiNavegar = Nothing
        Me.DatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaI.Properties.Appearance.Options.UseFont = True
        Me.DatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaI.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaI.TabIndex = 122
        '
        'LblFechaF
        '
        Me.LblFechaF.Location = New System.Drawing.Point(6, 53)
        Me.LblFechaF.Name = "LblFechaF"
        Me.LblFechaF.P_Defecto = CType(0, Byte)
        Me.LblFechaF.P_Edicion = 1
        Me.LblFechaF.Size = New System.Drawing.Size(54, 13)
        Me.LblFechaF.TabIndex = 121
        Me.LblFechaF.Text = "Fecha Final"
        Me.LblFechaF.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblFechaI
        '
        Me.LblFechaI.Location = New System.Drawing.Point(6, 31)
        Me.LblFechaI.Name = "LblFechaI"
        Me.LblFechaI.P_Defecto = CType(0, Byte)
        Me.LblFechaI.P_Edicion = 1
        Me.LblFechaI.Size = New System.Drawing.Size(59, 13)
        Me.LblFechaI.TabIndex = 121
        Me.LblFechaI.Text = "Fecha Inicial"
        Me.LblFechaI.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(707, 105)
        Me.HgiText1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Nothing
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = ""
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseFont = True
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
        Me.HgiText1.Size = New System.Drawing.Size(30, 20)
        Me.HgiText1.TabIndex = 61
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.HgiText1.Visible = False
        '
        'DgrDatosSalario
        '
        Me.DgrDatosSalario.Adicionar = True
        Me.DgrDatosSalario.AutoGuardar = False
        Me.DgrDatosSalario.CamposAnt = False
        Me.DgrDatosSalario.Defecto = True
        Me.DgrDatosSalario.DesactivarEvento = False
        Me.DgrDatosSalario.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDatosSalario.Location = New System.Drawing.Point(3, 3)
        Me.DgrDatosSalario.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDatosSalario.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDatosSalario.MuestraGrupo = False
        Me.DgrDatosSalario.MuestraTitulo = False
        Me.DgrDatosSalario.Name = "DgrDatosSalario"
        Me.DgrDatosSalario.P_Edicion = 1
        Me.DgrDatosSalario.Size = New System.Drawing.Size(666, 206)
        Me.DgrDatosSalario.SoloLectura = False
        Me.DgrDatosSalario.SoloLecturaW = False
        Me.DgrDatosSalario.TabIndex = 1
        Me.DgrDatosSalario.TeclaMaestro = False
        Me.DgrDatosSalario.Titulo = Nothing
        Me.DgrDatosSalario.ValidaCeros = True
        '
        'TabCompesacion
        '
        Me.TabCompesacion.Controls.Add(Me.ArcArchivoCom)
        Me.TabCompesacion.Controls.Add(Me.BtnCargarCom)
        Me.TabCompesacion.Controls.Add(Me.BtnGenerarCom)
        Me.TabCompesacion.Controls.Add(Me.GroupBox1)
        Me.TabCompesacion.Controls.Add(Me.DgrDatosCom)
        Me.TabCompesacion.Name = "TabCompesacion"
        Me.TabCompesacion.Size = New System.Drawing.Size(681, 361)
        Me.TabCompesacion.Tag = -1
        Me.TabCompesacion.Text = "Compensaciones"
        '
        'ArcArchivoCom
        '
        Me.ArcArchivoCom.Archivos = "Archivos de texto (*.xlsx)|*.xls|Todos los archivos (*.*)|*.*"
        Me.ArcArchivoCom.EsCopia = False
        Me.ArcArchivoCom.Location = New System.Drawing.Point(282, 316)
        Me.ArcArchivoCom.Name = "ArcArchivoCom"
        Me.ArcArchivoCom.Size = New System.Drawing.Size(234, 21)
        Me.ArcArchivoCom.TabIndex = 124
        Me.ArcArchivoCom.TipoDialogo = CType(1, Byte)
        Me.ArcArchivoCom.Titulo = "Archivo"
        '
        'BtnCargarCom
        '
        Me.BtnCargarCom.Location = New System.Drawing.Point(552, 240)
        Me.BtnCargarCom.Name = "BtnCargarCom"
        Me.BtnCargarCom.Size = New System.Drawing.Size(106, 32)
        Me.BtnCargarCom.TabIndex = 125
        Me.BtnCargarCom.Text = "Cargar"
        Me.BtnCargarCom.UseVisualStyleBackColor = True
        '
        'BtnGenerarCom
        '
        Me.BtnGenerarCom.Location = New System.Drawing.Point(552, 277)
        Me.BtnGenerarCom.Name = "BtnGenerarCom"
        Me.BtnGenerarCom.Size = New System.Drawing.Size(106, 32)
        Me.BtnGenerarCom.TabIndex = 126
        Me.BtnGenerarCom.Text = "Generar"
        Me.BtnGenerarCom.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.DatFechaFCom)
        Me.GroupBox1.Controls.Add(Me.DatFechaICom)
        Me.GroupBox1.Controls.Add(Me.LblFechaFCom)
        Me.GroupBox1.Controls.Add(Me.LblFechaICom)
        Me.GroupBox1.Location = New System.Drawing.Point(77, 251)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(166, 86)
        Me.GroupBox1.TabIndex = 125
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Rango de Generación"
        '
        'DatFechaFCom
        '
        Me.DatFechaFCom.EditValue = Nothing
        Me.DatFechaFCom.EnterMoveNextControl = True
        Me.DatFechaFCom.Location = New System.Drawing.Point(76, 51)
        Me.DatFechaFCom.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaFCom.Name = "DatFechaFCom"
        Me.DatFechaFCom.P_Defecto = CType(0, Byte)
        Me.DatFechaFCom.P_HgiNavegar = Nothing
        Me.DatFechaFCom.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaFCom.Properties.Appearance.Options.UseFont = True
        Me.DatFechaFCom.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaFCom.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaFCom.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaFCom.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaFCom.TabIndex = 123
        '
        'DatFechaICom
        '
        Me.DatFechaICom.EditValue = Nothing
        Me.DatFechaICom.EnterMoveNextControl = True
        Me.DatFechaICom.Location = New System.Drawing.Point(76, 29)
        Me.DatFechaICom.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaICom.Name = "DatFechaICom"
        Me.DatFechaICom.P_Defecto = CType(0, Byte)
        Me.DatFechaICom.P_HgiNavegar = Nothing
        Me.DatFechaICom.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaICom.Properties.Appearance.Options.UseFont = True
        Me.DatFechaICom.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaICom.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaICom.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaICom.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaICom.TabIndex = 122
        '
        'LblFechaFCom
        '
        Me.LblFechaFCom.Location = New System.Drawing.Point(6, 53)
        Me.LblFechaFCom.Name = "LblFechaFCom"
        Me.LblFechaFCom.P_Defecto = CType(0, Byte)
        Me.LblFechaFCom.P_Edicion = 1
        Me.LblFechaFCom.Size = New System.Drawing.Size(54, 13)
        Me.LblFechaFCom.TabIndex = 12
        Me.LblFechaFCom.Text = "Fecha Final"
        Me.LblFechaFCom.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblFechaICom
        '
        Me.LblFechaICom.Location = New System.Drawing.Point(6, 31)
        Me.LblFechaICom.Name = "LblFechaICom"
        Me.LblFechaICom.P_Defecto = CType(0, Byte)
        Me.LblFechaICom.P_Edicion = 1
        Me.LblFechaICom.Size = New System.Drawing.Size(59, 13)
        Me.LblFechaICom.TabIndex = 121
        Me.LblFechaICom.Text = "Fecha Inicial"
        Me.LblFechaICom.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrDatosCom
        '
        Me.DgrDatosCom.Adicionar = True
        Me.DgrDatosCom.AutoGuardar = False
        Me.DgrDatosCom.CamposAnt = False
        Me.DgrDatosCom.Defecto = True
        Me.DgrDatosCom.DesactivarEvento = False
        Me.DgrDatosCom.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDatosCom.Location = New System.Drawing.Point(7, 12)
        Me.DgrDatosCom.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDatosCom.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDatosCom.MuestraGrupo = False
        Me.DgrDatosCom.MuestraTitulo = False
        Me.DgrDatosCom.Name = "DgrDatosCom"
        Me.DgrDatosCom.P_Edicion = 1
        Me.DgrDatosCom.Size = New System.Drawing.Size(666, 206)
        Me.DgrDatosCom.SoloLectura = False
        Me.DgrDatosCom.SoloLecturaW = False
        Me.DgrDatosCom.TabIndex = 121
        Me.DgrDatosCom.TeclaMaestro = False
        Me.DgrDatosCom.Titulo = Nothing
        Me.DgrDatosCom.ValidaCeros = True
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
        Me.PanelTitulo.Location = New System.Drawing.Point(8, 4)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(687, 35)
        Me.PanelTitulo.TabIndex = 2
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'FrmGeneracionUGPP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(709, 445)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmGeneracionUGPP"
        Me.Text = "Generación UGPP"
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tab.ResumeLayout(False)
        Me.TabSalarios.ResumeLayout(False)
        Me.AlphaGradientPanel1.ResumeLayout(False)
        Me.GBFecha.ResumeLayout(False)
        Me.GBFecha.PerformLayout()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDatosSalario, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabCompesacion.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DatFechaFCom.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaFCom.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaICom.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaICom.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDatosCom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Tab As FworkHgi.HgiTab
    Friend WithEvents TabSalarios As DevExpress.XtraTab.XtraTabPage
    Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents BtnGenerarSalarios As System.Windows.Forms.Button
    Friend WithEvents ArcArchivo As FworkHgi.HgiArchivo
    Friend WithEvents CmdCargarSalarios As System.Windows.Forms.Button
    Friend WithEvents GBFecha As System.Windows.Forms.GroupBox
    Friend WithEvents DatFechaF As FworkHgi.HgiFecha
    Friend WithEvents DatFechaI As FworkHgi.HgiFecha
    Friend WithEvents LblFechaF As FworkHgi.HgiLabel
    Friend WithEvents LblFechaI As FworkHgi.HgiLabel
    Friend WithEvents HgiText1 As FworkHgi.HgiText
    Friend WithEvents DgrDatosSalario As FworkHgi.HgiGrid
    Friend WithEvents TabCompesacion As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents ArcArchivoCom As FworkHgi.HgiArchivo
    Friend WithEvents BtnCargarCom As System.Windows.Forms.Button
    Friend WithEvents BtnGenerarCom As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents DatFechaFCom As FworkHgi.HgiFecha
    Friend WithEvents DatFechaICom As FworkHgi.HgiFecha
    Friend WithEvents LblFechaFCom As FworkHgi.HgiLabel
    Friend WithEvents LblFechaICom As FworkHgi.HgiLabel
    Friend WithEvents DgrDatosCom As FworkHgi.HgiGrid
End Class
