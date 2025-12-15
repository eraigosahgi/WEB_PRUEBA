<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDeterioroCartera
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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDeterioroCartera))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.CmdGenerar = New FworkHgi.HgiBoton()
        Me.DgrParametros = New FworkHgi.HgiGrid()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.DatFechaCorte = New FworkHgi.HgiFecha()
        Me.TxtDetalle = New FworkHgi.HgiText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.DgrDetalle1 = New FworkHgi.HgiGrid()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.TblComprobante = New FworkHgi.HgiComboTabla()
        Me.TxtDocumento = New FworkHgi.HgiText()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.DgrParametros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaCorte.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaCorte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDetalle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 4)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(883, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.CmdGenerar)
        Me.PanelPpal.Controls.Add(Me.DgrParametros)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.DatFechaCorte)
        Me.PanelPpal.Controls.Add(Me.TxtDetalle)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.DatFecha)
        Me.PanelPpal.Controls.Add(Me.CmdCargar)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel4)
        Me.PanelPpal.Controls.Add(Me.TblComprobante)
        Me.PanelPpal.Controls.Add(Me.TxtDocumento)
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
        Me.PanelPpal.Location = New System.Drawing.Point(3, 39)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(883, 477)
        Me.PanelPpal.TabIndex = 1
        '
        'CmdGenerar
        '
        Me.CmdGenerar.DeshabilitaM = True
        Me.CmdGenerar.Location = New System.Drawing.Point(467, 442)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.P_Edicion = CType(1, Byte)
        Me.CmdGenerar.Size = New System.Drawing.Size(68, 26)
        Me.CmdGenerar.TabIndex = 86
        Me.CmdGenerar.Text = "Generar"
        '
        'DgrParametros
        '
        Me.DgrParametros.Adicionar = True
        Me.DgrParametros.AutoGuardar = False
        Me.DgrParametros.CamposAnt = True
        Me.DgrParametros.Defecto = True
        Me.DgrParametros.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrParametros.Location = New System.Drawing.Point(7, 2)
        Me.DgrParametros.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrParametros.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrParametros.MuestraGrupo = False
        Me.DgrParametros.MuestraTitulo = False
        Me.DgrParametros.Name = "DgrParametros"
        Me.DgrParametros.P_Edicion = CType(1, Byte)
        Me.DgrParametros.Size = New System.Drawing.Size(414, 129)
        Me.DgrParametros.SoloLectura = False
        Me.DgrParametros.SoloLecturaW = False
        Me.DgrParametros.TabIndex = 11
        Me.DgrParametros.TeclaMaestro = False
        Me.DgrParametros.Titulo = Nothing
        Me.DgrParametros.ValidaCeros = True
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Location = New System.Drawing.Point(9, 448)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel2.TabIndex = 84
        Me.HgiLabel2.Text = "&Detalle"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaCorte
        '
        Me.DatFechaCorte.EditValue = Nothing
        Me.DatFechaCorte.EnterMoveNextControl = True
        Me.DatFechaCorte.Location = New System.Drawing.Point(658, 7)
        Me.DatFechaCorte.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaCorte.Name = "DatFechaCorte"
        Me.DatFechaCorte.P_Defecto = CType(0, Byte)
        Me.DatFechaCorte.P_HgiNavegar = Nothing
        Me.DatFechaCorte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaCorte.Properties.Appearance.Options.UseFont = True
        Me.DatFechaCorte.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaCorte.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaCorte.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaCorte.Size = New System.Drawing.Size(86, 20)
        Me.DatFechaCorte.TabIndex = 10
        '
        'TxtDetalle
        '
        Me.TxtDetalle.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDetalle.EnterMoveNextControl = True
        Me.TxtDetalle.Location = New System.Drawing.Point(81, 447)
        Me.TxtDetalle.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDetalle.Name = "TxtDetalle"
        Me.TxtDetalle.P_Defecto = CType(1, Byte)
        Me.TxtDetalle.P_Edicion = CType(1, Byte)
        Me.TxtDetalle.P_HgiNavegar = Nothing
        Me.TxtDetalle.P_Muestra = True
        Me.TxtDetalle.P_Tabla = ""
        Me.TxtDetalle.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDetalle.Properties.Appearance.Options.UseFont = True
        Me.TxtDetalle.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDetalle.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDetalle.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDetalle.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDetalle.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDetalle.Size = New System.Drawing.Size(360, 20)
        Me.TxtDetalle.TabIndex = 83
        Me.TxtDetalle.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(593, 11)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel1.TabIndex = 9
        Me.HgiLabel1.Text = "Fecha Corte"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(81, 426)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecha.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Properties.ValidateOnEnterKey = True
        Me.DatFecha.Size = New System.Drawing.Size(88, 20)
        Me.DatFecha.TabIndex = 82
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdCargar.Location = New System.Drawing.Point(750, 3)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = CType(1, Byte)
        Me.CmdCargar.Size = New System.Drawing.Size(96, 27)
        ToolTipItem1.Text = "Carga las Cuentas por pagar"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdCargar.SuperTip = SuperToolTip1
        Me.CmdCargar.TabIndex = 6
        Me.CmdCargar.Text = "Cargar"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Location = New System.Drawing.Point(9, 427)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel3.TabIndex = 81
        Me.HgiLabel3.Text = "Fecha"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrDetalle1
        '
        Me.DgrDetalle1.Adicionar = True
        Me.DgrDetalle1.AutoGuardar = False
        Me.DgrDetalle1.CamposAnt = True
        Me.DgrDetalle1.Defecto = True
        Me.DgrDetalle1.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle1.Location = New System.Drawing.Point(7, 140)
        Me.DgrDetalle1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle1.MuestraGrupo = False
        Me.DgrDetalle1.MuestraTitulo = False
        Me.DgrDetalle1.Name = "DgrDetalle1"
        Me.DgrDetalle1.P_Edicion = CType(1, Byte)
        Me.DgrDetalle1.Size = New System.Drawing.Size(652, 123)
        Me.DgrDetalle1.SoloLectura = False
        Me.DgrDetalle1.SoloLecturaW = False
        Me.DgrDetalle1.TabIndex = 1
        Me.DgrDetalle1.TeclaMaestro = False
        Me.DgrDetalle1.Titulo = Nothing
        Me.DgrDetalle1.ValidaCeros = True
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel4.Location = New System.Drawing.Point(9, 406)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = CType(1, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel4.TabIndex = 80
        Me.HgiLabel4.Text = "&Documento"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblComprobante
        '
        Me.TblComprobante._EsConsulta = False
        Me.TblComprobante._EsGrid = False
        Me.TblComprobante._EsPersonaliza = False
        Me.TblComprobante.BackColor = System.Drawing.Color.Transparent
        Me.TblComprobante.CampoClave1 = Nothing
        Me.TblComprobante.CampoDes = Nothing
        Me.TblComprobante.Location = New System.Drawing.Point(9, 384)
        Me.TblComprobante.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblComprobante.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblComprobante.Name = "TblComprobante"
        Me.TblComprobante.P_Edicion = CType(1, Byte)
        Me.TblComprobante.P_STT = Nothing
        Me.TblComprobante.P_Tooltip = Nothing
        Me.TblComprobante.PReadOnly = False
        Me.TblComprobante.Size = New System.Drawing.Size(432, 20)
        Me.TblComprobante.TabIndex = 78
        Me.TblComprobante.Tabla = "TblComprobantes"
        Me.TblComprobante.titulo = "Comprobante"
        '
        'TxtDocumento
        '
        Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDocumento.EnterMoveNextControl = True
        Me.TxtDocumento.Location = New System.Drawing.Point(81, 405)
        Me.TxtDocumento.Name = "TxtDocumento"
        Me.TxtDocumento.P_Defecto = CType(0, Byte)
        Me.TxtDocumento.P_Edicion = CType(1, Byte)
        Me.TxtDocumento.P_HgiNavegar = Nothing
        Me.TxtDocumento.P_Muestra = True
        Me.TxtDocumento.P_Tabla = ""
        Me.TxtDocumento.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDocumento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumento.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDocumento.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDocumento.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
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
        Me.TxtDocumento.Size = New System.Drawing.Size(66, 20)
        Me.TxtDocumento.TabIndex = 79
        Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'FrmDeterioroCartera
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(891, 528)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmDeterioroCartera"
        Me.Text = "Deterioro de cartera"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.DgrParametros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaCorte.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaCorte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDetalle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Public WithEvents DgrDetalle1 As FworkHgi.HgiGrid
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents DatFechaCorte As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Public WithEvents DgrParametros As FworkHgi.HgiGrid
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtDetalle As FworkHgi.HgiText
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TxtDocumento As FworkHgi.HgiText
    Friend WithEvents TblComprobante As FworkHgi.HgiComboTabla
End Class
