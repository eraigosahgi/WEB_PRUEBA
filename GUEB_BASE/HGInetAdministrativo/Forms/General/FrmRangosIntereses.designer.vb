<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRangosIntereses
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRangosIntereses))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel
        Me.CboIntervaloCuotas = New FworkHgi.HgiComboMultiple
        Me.LblIntervaloCuotas = New FworkHgi.HgiLabel
        Me.CmdGrabar = New FworkHgi.HgiBoton
        Me.DgrDetalle = New FworkHgi.HgiGrid
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.CboIntervaloCuotas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.CboIntervaloCuotas)
        Me.PanelPpal.Controls.Add(Me.LblIntervaloCuotas)
        Me.PanelPpal.Controls.Add(Me.CmdGrabar)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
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
        Me.PanelPpal.Size = New System.Drawing.Size(571, 425)
        Me.PanelPpal.TabIndex = 1
        '
        'CboIntervaloCuotas
        '
        Me.CboIntervaloCuotas.EnterMoveNextControl = True
        Me.CboIntervaloCuotas.Location = New System.Drawing.Point(68, 3)
        Me.CboIntervaloCuotas.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboIntervaloCuotas.Name = "CboIntervaloCuotas"
        Me.CboIntervaloCuotas.P_Defecto = CType(0, Byte)
        Me.CboIntervaloCuotas.P_Edicion = CType(1, Byte)
        Me.CboIntervaloCuotas.P_HgiNavegar = Nothing
        Me.CboIntervaloCuotas.P_OcultarColumna0 = True
        Me.CboIntervaloCuotas.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboIntervaloCuotas.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboIntervaloCuotas.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboIntervaloCuotas.Properties.Appearance.Options.UseBackColor = True
        Me.CboIntervaloCuotas.Properties.Appearance.Options.UseFont = True
        Me.CboIntervaloCuotas.Properties.Appearance.Options.UseForeColor = True
        Me.CboIntervaloCuotas.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboIntervaloCuotas.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboIntervaloCuotas.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboIntervaloCuotas.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboIntervaloCuotas.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboIntervaloCuotas.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboIntervaloCuotas.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboIntervaloCuotas.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboIntervaloCuotas.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboIntervaloCuotas.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboIntervaloCuotas.Size = New System.Drawing.Size(115, 20)
        Me.CboIntervaloCuotas.TabIndex = 1
        '
        'LblIntervaloCuotas
        '
        Me.LblIntervaloCuotas.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblIntervaloCuotas.Location = New System.Drawing.Point(10, 3)
        Me.LblIntervaloCuotas.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblIntervaloCuotas.Name = "LblIntervaloCuotas"
        Me.LblIntervaloCuotas.P_Defecto = CType(0, Byte)
        Me.LblIntervaloCuotas.P_Edicion = CType(1, Byte)
        Me.LblIntervaloCuotas.Size = New System.Drawing.Size(52, 20)
        Me.LblIntervaloCuotas.TabIndex = 0
        Me.LblIntervaloCuotas.Text = "Intervalo"

        '
        'CmdGrabar
        '
        Me.CmdGrabar.Location = New System.Drawing.Point(469, 340)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Oculta = False
        Me.CmdGrabar.P_Edicion = CType(1, Byte)
        Me.CmdGrabar.Size = New System.Drawing.Size(84, 28)
        Me.CmdGrabar.TabIndex = 3
        Me.CmdGrabar.Text = "Guardar"
        Me.CmdGrabar.Visible = False
        '
        'DgrDetalle
        '
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 29)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(550, 277)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 2
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'FrmRangosIntereses
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmRangosIntereses"
        Me.Text = "Rango de Intereses"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.CboIntervaloCuotas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
    Friend WithEvents CboIntervaloCuotas As FworkHgi.HgiComboMultiple
    Friend WithEvents LblIntervaloCuotas As FworkHgi.HgiLabel
End Class
