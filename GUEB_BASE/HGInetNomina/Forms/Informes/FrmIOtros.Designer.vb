<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIOtros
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
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.GroupBox1 = New System.Windows.Forms.GroupBox()
		Me.LblControl = New FworkHgi.HgiLabel()
		Me.CboControl = New FworkHgi.HgiCombo()
		Me.GBInforme = New System.Windows.Forms.GroupBox()
		Me.Informe = New FworkHgi.HgiInforme()
		Me.GroupBox2 = New System.Windows.Forms.GroupBox()
		Me.GrupoReporte = New FworkHgi.GruposReporte()
		Me.BtnGenerar = New System.Windows.Forms.Button()
		Me.Intervalo = New FworkHgi.IntervaloReporte()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		Me.GroupBox1.SuspendLayout()
		CType(Me.CboControl.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GBInforme.SuspendLayout()
		Me.GroupBox2.SuspendLayout()
		Me.SuspendLayout()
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
		Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(720, 35)
		Me.PanelTitulo.TabIndex = 30
		'
		'LblTitulo
		'
		Me.LblTitulo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LblTitulo.Location = New System.Drawing.Point(290, 10)
		Me.LblTitulo.Name = "LblTitulo"
		Me.LblTitulo.Size = New System.Drawing.Size(247, 13)
		Me.LblTitulo.TabIndex = 0
		Me.LblTitulo.Text = "Titulo"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.Intervalo)
		Me.PanelPpal.Controls.Add(Me.GroupBox1)
		Me.PanelPpal.Controls.Add(Me.GBInforme)
		Me.PanelPpal.Controls.Add(Me.GroupBox2)
		Me.PanelPpal.Controls.Add(Me.BtnGenerar)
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
		Me.PanelPpal.Location = New System.Drawing.Point(0, 35)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(720, 379)
		Me.PanelPpal.TabIndex = 29
		'
		'GroupBox1
		'
		Me.GroupBox1.Controls.Add(Me.LblControl)
		Me.GroupBox1.Controls.Add(Me.CboControl)
		Me.GroupBox1.Location = New System.Drawing.Point(200, 260)
		Me.GroupBox1.Name = "GroupBox1"
		Me.GroupBox1.Size = New System.Drawing.Size(400, 90)
		Me.GroupBox1.TabIndex = 11
		Me.GroupBox1.TabStop = False
		Me.GroupBox1.Text = "Opciones"
		'
		'LblControl
		'
		Me.LblControl.Location = New System.Drawing.Point(69, 7)
		Me.LblControl.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblControl.Name = "LblControl"
		Me.LblControl.P_Defecto = CType(0, Byte)
		Me.LblControl.P_Edicion = CType(1, Byte)
		Me.LblControl.Size = New System.Drawing.Size(67, 20)
		Me.LblControl.TabIndex = 3
		Me.LblControl.Text = "Fecha Control"
		Me.LblControl.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CboControl
		'
		Me.CboControl.EditValue = "Vence"
		Me.CboControl.EnterMoveNextControl = True
		Me.CboControl.Location = New System.Drawing.Point(72, 28)
		Me.CboControl.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboControl.Name = "CboControl"
		Me.CboControl.P_Defecto = CType(0, Byte)
		Me.CboControl.P_Edicion = CType(1, Byte)
		Me.CboControl.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboControl.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboControl.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboControl.Properties.Appearance.Options.UseBackColor = True
		Me.CboControl.Properties.Appearance.Options.UseFont = True
		Me.CboControl.Properties.Appearance.Options.UseForeColor = True
		Me.CboControl.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboControl.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboControl.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboControl.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CboControl.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboControl.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboControl.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboControl.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CboControl.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboControl.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboControl.Properties.Items.AddRange(New Object() {"Inicio", "Vence", "Retiro", "Ninguno"})
		Me.CboControl.Size = New System.Drawing.Size(70, 20)
		Me.CboControl.TabIndex = 4
		Me.CboControl.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'GBInforme
		'
		Me.GBInforme.Controls.Add(Me.Informe)
		Me.GBInforme.Location = New System.Drawing.Point(10, 3)
		Me.GBInforme.Name = "GBInforme"
		Me.GBInforme.Size = New System.Drawing.Size(700, 88)
		Me.GBInforme.TabIndex = 9
		Me.GBInforme.TabStop = False
		Me.GBInforme.Text = "Seleccion del informe"
		'
		'Informe
		'
		Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Informe.Location = New System.Drawing.Point(6, 12)
		Me.Informe.Name = "Informe"
		Me.Informe.P_Funcion = CType(0, Byte)
		Me.Informe.Size = New System.Drawing.Size(560, 69)
		Me.Informe.TabIndex = 0
		'
		'GroupBox2
		'
		Me.GroupBox2.Controls.Add(Me.GrupoReporte)
		Me.GroupBox2.Location = New System.Drawing.Point(10, 90)
		Me.GroupBox2.Name = "GroupBox2"
		Me.GroupBox2.Size = New System.Drawing.Size(700, 168)
		Me.GroupBox2.TabIndex = 10
		Me.GroupBox2.TabStop = False
		Me.GroupBox2.Text = "Filtros y Agrupamiento"
		'
		'GrupoReporte
		'
		Me.GrupoReporte.AutoScroll = True
		Me.GrupoReporte.Dock = System.Windows.Forms.DockStyle.Fill
		Me.GrupoReporte.Location = New System.Drawing.Point(3, 17)
		Me.GrupoReporte.Name = "GrupoReporte"
		Me.GrupoReporte.Size = New System.Drawing.Size(694, 148)
		Me.GrupoReporte.TabIndex = 0
		'
		'BtnGenerar
		'
		Me.BtnGenerar.Location = New System.Drawing.Point(604, 318)
		Me.BtnGenerar.Name = "BtnGenerar"
		Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
		Me.BtnGenerar.TabIndex = 8
		Me.BtnGenerar.Text = "Generar"
		Me.BtnGenerar.UseVisualStyleBackColor = True
		'
		'Intervalo
		'
		Me.Intervalo.Location = New System.Drawing.Point(16, 267)
		Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MuestraHora = False
		Me.Intervalo.Name = "Intervalo"
		Me.Intervalo.Size = New System.Drawing.Size(178, 85)
		Me.Intervalo.TabIndex = 12
		'
		'FrmIOtros
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(772, 433)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Name = "FrmIOtros"
		Me.Text = "Informes de Nomina"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelPpal.ResumeLayout(False)
		Me.GroupBox1.ResumeLayout(False)
		Me.GroupBox1.PerformLayout()
		CType(Me.CboControl.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GBInforme.ResumeLayout(False)
		Me.GroupBox2.ResumeLayout(False)
		Me.ResumeLayout(False)

	End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
	Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
    Public WithEvents Informe As FworkHgi.HgiInforme
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Public WithEvents GrupoReporte As FworkHgi.GruposReporte
    Friend WithEvents BtnGenerar As System.Windows.Forms.Button
    Friend WithEvents LblControl As FworkHgi.HgiLabel
	Friend WithEvents CboControl As FworkHgi.HgiCombo
	Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
End Class
