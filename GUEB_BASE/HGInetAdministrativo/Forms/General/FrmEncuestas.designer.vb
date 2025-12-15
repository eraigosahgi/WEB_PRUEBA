<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEncuestas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEncuestas))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.SSTab1 = New FworkHgi.HgiTab()
        Me.Encuesta = New DevExpress.XtraTab.XtraTabPage()
        Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
        Me.TxtDescripcion = New FworkHgi.HgiText()
        Me.CmdGrabar = New FworkHgi.HgiBoton()
        Me.TblTipoEncuesta = New FworkHgi.HgiComboTabla()
        Me.TxtEncuesta = New FworkHgi.HgiText()
        Me._LAbel1_1 = New System.Windows.Forms.Label()
        Me.Tercero = New DevExpress.XtraTab.XtraTabPage()
        Me.TxtNro = New FworkHgi.HgiText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.SSTab1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SSTab1.SuspendLayout()
        Me.Encuesta.SuspendLayout()
        Me.AlphaGradientPanel1.SuspendLayout()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtEncuesta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tercero.SuspendLayout()
        CType(Me.TxtNro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(756, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.SSTab1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(1, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(756, 451)
        Me.PanelPpal.TabIndex = 1
        '
        'SSTab1
        '
        Me.SSTab1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.SSTab1.Location = New System.Drawing.Point(3, 3)
        Me.SSTab1.LookAndFeel.SkinName = "Black"
        Me.SSTab1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.SSTab1.Name = "SSTab1"
        Me.SSTab1.SelectedTabPage = Me.Encuesta
        Me.SSTab1.Size = New System.Drawing.Size(750, 229)
        Me.SSTab1.TabIndex = 46
        Me.SSTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Encuesta, Me.Tercero})
        Me.SSTab1.TabStop = False
        '
        'Encuesta
        '
        Me.Encuesta.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Encuesta.Appearance.PageClient.Options.UseBackColor = True
        Me.Encuesta.Controls.Add(Me.AlphaGradientPanel1)
        Me.Encuesta.Name = "Encuesta"
        Me.Encuesta.Size = New System.Drawing.Size(722, 223)
        Me.Encuesta.Text = "Encuesta"
        '
        'AlphaGradientPanel1
        '
        Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
        Me.AlphaGradientPanel1.Border = True
        Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.AlphaGradientPanel1.Controls.Add(Me.TxtDescripcion)
        Me.AlphaGradientPanel1.Controls.Add(Me.CmdGrabar)
        Me.AlphaGradientPanel1.Controls.Add(Me.TblTipoEncuesta)
        Me.AlphaGradientPanel1.Controls.Add(Me.TxtEncuesta)
        Me.AlphaGradientPanel1.Controls.Add(Me._LAbel1_1)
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
        Me.AlphaGradientPanel1.Size = New System.Drawing.Size(722, 223)
        Me.AlphaGradientPanel1.TabIndex = 0
        '
        'TxtDescripcion
        '
        Me.TxtDescripcion.EnterMoveNextControl = True
        Me.TxtDescripcion.Location = New System.Drawing.Point(127, 4)
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.P_Defecto = CType(0, Byte)
        Me.TxtDescripcion.P_Edicion = CType(1, Byte)
        Me.TxtDescripcion.P_HgiNavegar = Nothing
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
        Me.TxtDescripcion.Size = New System.Drawing.Size(289, 20)
        Me.TxtDescripcion.TabIndex = 1
        Me.TxtDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'CmdGrabar
        '
        Me.CmdGrabar.Location = New System.Drawing.Point(469, 6)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Oculta = False
        Me.CmdGrabar.P_Edicion = CType(1, Byte)
        Me.CmdGrabar.Size = New System.Drawing.Size(84, 25)
        Me.CmdGrabar.TabIndex = 4
        Me.CmdGrabar.Text = "Grabar"
        '
        'TblTipoEncuesta
        '
        Me.TblTipoEncuesta._EsConsulta = False
        Me.TblTipoEncuesta._EsGrid = False
        Me.TblTipoEncuesta._EsPersonaliza = False
        Me.TblTipoEncuesta.BackColor = System.Drawing.Color.Transparent
        Me.TblTipoEncuesta.CampoClave1 = Nothing
        Me.TblTipoEncuesta.CampoDes = Nothing
        Me.TblTipoEncuesta.Location = New System.Drawing.Point(9, 27)
        Me.TblTipoEncuesta.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTipoEncuesta.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTipoEncuesta.Name = "TblTipoEncuesta"
        Me.TblTipoEncuesta.P_Edicion = CType(1, Byte)
        Me.TblTipoEncuesta.P_STT = Nothing
        Me.TblTipoEncuesta.P_Tooltip = Nothing
        Me.TblTipoEncuesta.PReadOnly = False
        Me.TblTipoEncuesta.Size = New System.Drawing.Size(303, 20)
        Me.TblTipoEncuesta.TabIndex = 3
        Me.TblTipoEncuesta.Tabla = "TblEncTipoEncuestas"
        Me.TblTipoEncuesta.titulo = "Tipo Encuesta"
        '
        'TxtEncuesta
        '
        Me.TxtEncuesta.EnterMoveNextControl = True
        Me.TxtEncuesta.Location = New System.Drawing.Point(81, 4)
        Me.TxtEncuesta.Name = "TxtEncuesta"
        Me.TxtEncuesta.P_Defecto = CType(0, Byte)
        Me.TxtEncuesta.P_Edicion = CType(1, Byte)
        Me.TxtEncuesta.P_HgiNavegar = Nothing
        Me.TxtEncuesta.P_Muestra = True
        Me.TxtEncuesta.P_Tabla = ""
        Me.TxtEncuesta.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtEncuesta.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtEncuesta.Properties.Appearance.Options.UseBackColor = True
        Me.TxtEncuesta.Properties.Appearance.Options.UseForeColor = True
        Me.TxtEncuesta.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtEncuesta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEncuesta.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtEncuesta.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtEncuesta.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtEncuesta.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtEncuesta.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtEncuesta.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtEncuesta.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtEncuesta.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtEncuesta.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtEncuesta.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEncuesta.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtEncuesta.Properties.ValidateOnEnterKey = True
        Me.TxtEncuesta.Size = New System.Drawing.Size(43, 20)
        Me.TxtEncuesta.TabIndex = 0
        Me.TxtEncuesta.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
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
        Me._LAbel1_1.TabIndex = 2
        Me._LAbel1_1.Text = "Encuesta"
        '
        'Tercero
        '
        Me.Tercero.Controls.Add(Me.TxtNro)
        Me.Tercero.Controls.Add(Me.Label1)
        Me.Tercero.Name = "Tercero"
        Me.Tercero.Size = New System.Drawing.Size(722, 223)
        Me.Tercero.Text = "Tercero"
        '
        'TxtNro
        '
        Me.TxtNro.EnterMoveNextControl = True
        Me.TxtNro.Location = New System.Drawing.Point(85, 3)
        Me.TxtNro.Name = "TxtNro"
        Me.TxtNro.P_Defecto = CType(0, Byte)
        Me.TxtNro.P_Edicion = CType(1, Byte)
        Me.TxtNro.P_HgiNavegar = Nothing
        Me.TxtNro.P_Muestra = True
        Me.TxtNro.P_Tabla = ""
        Me.TxtNro.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtNro.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtNro.Properties.Appearance.Options.UseBackColor = True
        Me.TxtNro.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNro.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtNro.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNro.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtNro.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtNro.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtNro.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtNro.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtNro.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtNro.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtNro.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtNro.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtNro.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNro.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtNro.Properties.ValidateOnEnterKey = True
        Me.TxtNro.Size = New System.Drawing.Size(43, 20)
        Me.TxtNro.TabIndex = 3
        Me.TxtNro.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(9, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(65, 19)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Encuesta"
        '
        'FrmEncuestas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(844, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEncuestas"
        Me.Text = "Encuestas"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.SSTab1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SSTab1.ResumeLayout(False)
        Me.Encuesta.ResumeLayout(False)
        Me.AlphaGradientPanel1.ResumeLayout(False)
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtEncuesta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tercero.ResumeLayout(False)
        CType(Me.TxtNro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Public WithEvents SSTab1 As FworkHgi.HgiTab
    Public WithEvents Encuesta As DevExpress.XtraTab.XtraTabPage
    Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblTipoEncuesta As FworkHgi.HgiComboTabla
    Public WithEvents TxtEncuesta As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Public WithEvents Tercero As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
    Public WithEvents TxtDescripcion As FworkHgi.HgiText
    Public WithEvents TxtNro As FworkHgi.HgiText
    Public WithEvents Label1 As System.Windows.Forms.Label
End Class
