Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAperturaLocales

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAperturaLocales))
        Me.Local = New FworkHgi.HgiComboTabla
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha
        Me.DgrDetalle = New FworkHgi.HgiGrid
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl
        Me.PanelPPal = New Dna2.Forms.AlphaGradientPanel
        Me.CmdGrabar = New System.Windows.Forms.Button
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPPal.SuspendLayout()
        Me.SuspendLayout()
        '
        'Local
        '
        Me.Local._EsConsulta = False
        Me.Local._EsGrid = False
        Me.Local.BackColor = System.Drawing.Color.Transparent
        Me.Local.CampoDes = Nothing
        Me.Local.Location = New System.Drawing.Point(3, 20)
        Me.Local.MaximumSize = New System.Drawing.Size(500, 24)
        Me.Local.MinimumSize = New System.Drawing.Size(334, 20)
        Me.Local.Name = "Local"
        Me.Local.Size = New System.Drawing.Size(409, 22)
        Me.Local.TabIndex = 0
        Me.Local.Tabla = "TblLocales"
        Me.Local.titulo = "&Local"
        '
        'ColorWithAlpha1
        '
        Me.ColorWithAlpha1.Alpha = 255
        Me.ColorWithAlpha1.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha1.Parent = Nothing
        '
        'ColorWithAlpha2
        '
        Me.ColorWithAlpha2.Alpha = 255
        Me.ColorWithAlpha2.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha2.Parent = Nothing
        '
        'ColorWithAlpha3
        '
        Me.ColorWithAlpha3.Alpha = 255
        Me.ColorWithAlpha3.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha3.Parent = Nothing
        '
        'DgrDetalle
        '
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 48)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.Size = New System.Drawing.Size(163, 99)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.TabIndex = 3
        Me.DgrDetalle.Titulo = Nothing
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 12)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(816, 35)
        Me.PanelTitulo.TabIndex = 24
        '
        'LblTitulo
        '
        Me.LblTitulo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LblTitulo.Appearance.Options.UseTextOptions = True
        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo.Location = New System.Drawing.Point(290, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(343, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Titulo"
        '
        'PanelPPal
        '
        Me.PanelPPal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPPal.Border = True
        Me.PanelPPal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPPal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPPal.Controls.Add(Me.CmdGrabar)
        Me.PanelPPal.Controls.Add(Me.DgrDetalle)
        Me.PanelPPal.Controls.Add(Me.Local)
        Me.PanelPPal.CornerRadius = 20
        Me.PanelPPal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
                    Or Dna2.Forms.Corner.BottomLeft) _
                    Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPPal.Gradient = True
        Me.PanelPPal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPPal.GradientOffset = 1.0!
        Me.PanelPPal.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPPal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPPal.Grayscale = False
        Me.PanelPPal.Image = Nothing
        Me.PanelPPal.ImageAlpha = 75
        Me.PanelPPal.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPPal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPPal.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPPal.Location = New System.Drawing.Point(12, 53)
        Me.PanelPPal.Name = "PanelPPal"
        Me.PanelPPal.Rounded = True
        Me.PanelPPal.Size = New System.Drawing.Size(816, 376)
        Me.PanelPPal.TabIndex = 25
        '
        'CmdGrabar
        '
        Me.CmdGrabar.Location = New System.Drawing.Point(418, 20)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Size = New System.Drawing.Size(57, 28)
        Me.CmdGrabar.TabIndex = 4
        Me.CmdGrabar.Text = "Grabar"
        Me.CmdGrabar.UseVisualStyleBackColor = True
        '
        'FrmAperturaLocales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(920, 475)
        Me.Controls.Add(Me.PanelPPal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAperturaLocales"
        Me.Opacity = 0
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPPal.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Local As HgiComboTabla
    Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPPal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents CmdGrabar As System.Windows.Forms.Button
End Class
