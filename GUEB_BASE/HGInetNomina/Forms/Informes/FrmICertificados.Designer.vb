<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmICertificados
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
		Me.GrTextos = New System.Windows.Forms.GroupBox()
		Me.GBInforme = New System.Windows.Forms.GroupBox()
		Me.GroupBox2 = New System.Windows.Forms.GroupBox()
		Me.BtnGenerar = New System.Windows.Forms.Button()
		Me.TxtCiudad = New FworkHgi.HgiMemoText()
		Me.TxtTexto3 = New FworkHgi.HgiMemoText()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.TxtTexto2 = New FworkHgi.HgiMemoText()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.TxtTexto1 = New FworkHgi.HgiMemoText()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.Informe = New FworkHgi.HgiInforme()
		Me.GrupoReporte = New FworkHgi.GruposReporte()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		Me.GrTextos.SuspendLayout()
		Me.GBInforme.SuspendLayout()
		Me.GroupBox2.SuspendLayout()
		CType(Me.TxtCiudad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTexto3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTexto2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelPpal.Controls.Add(Me.GrTextos)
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
		'GrTextos
		'
		Me.GrTextos.Controls.Add(Me.TxtCiudad)
		Me.GrTextos.Controls.Add(Me.TxtTexto3)
		Me.GrTextos.Controls.Add(Me.HgiLabel3)
		Me.GrTextos.Controls.Add(Me.TxtTexto2)
		Me.GrTextos.Controls.Add(Me.HgiLabel2)
		Me.GrTextos.Controls.Add(Me.TxtTexto1)
		Me.GrTextos.Controls.Add(Me.HgiLabel1)
		Me.GrTextos.Location = New System.Drawing.Point(10, 137)
		Me.GrTextos.Name = "GrTextos"
		Me.GrTextos.Size = New System.Drawing.Size(590, 205)
		Me.GrTextos.TabIndex = 11
		Me.GrTextos.TabStop = False
		Me.GrTextos.Text = "Opciones"
		Me.GrTextos.Visible = False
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
		'GroupBox2
		'
		Me.GroupBox2.Controls.Add(Me.GrupoReporte)
		Me.GroupBox2.Location = New System.Drawing.Point(10, 90)
		Me.GroupBox2.Name = "GroupBox2"
		Me.GroupBox2.Size = New System.Drawing.Size(700, 41)
		Me.GroupBox2.TabIndex = 10
		Me.GroupBox2.TabStop = False
		Me.GroupBox2.Text = "Filtros y Agrupamiento"
		'
		'BtnGenerar
		'
		Me.BtnGenerar.Location = New System.Drawing.Point(604, 315)
		Me.BtnGenerar.Name = "BtnGenerar"
		Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
		Me.BtnGenerar.TabIndex = 8
		Me.BtnGenerar.Text = "Generar"
		Me.BtnGenerar.UseVisualStyleBackColor = True
		'
		'TxtCiudad
		'
		Me.TxtCiudad.EditValue = "Ciudad y Fecha"
		Me.TxtCiudad.Location = New System.Drawing.Point(53, 167)
		Me.TxtCiudad.Name = "TxtCiudad"
		Me.TxtCiudad.P_Defecto = CType(0, Byte)
		Me.TxtCiudad.P_HgiNavegar = Nothing
		Me.TxtCiudad.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCiudad.Properties.LinesCount = 6
		Me.TxtCiudad.Size = New System.Drawing.Size(466, 32)
		Me.TxtCiudad.TabIndex = 7
		'
		'TxtTexto3
		'
		Me.TxtTexto3.EditValue = "Firma Autorizada"
		Me.TxtTexto3.Location = New System.Drawing.Point(53, 127)
		Me.TxtTexto3.Name = "TxtTexto3"
		Me.TxtTexto3.P_Defecto = CType(0, Byte)
		Me.TxtTexto3.P_HgiNavegar = Nothing
		Me.TxtTexto3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTexto3.Properties.LinesCount = 6
		Me.TxtTexto3.Size = New System.Drawing.Size(466, 32)
		Me.TxtTexto3.TabIndex = 5
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Location = New System.Drawing.Point(6, 126)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0, Byte)
		Me.HgiLabel3.P_Edicion = CType(1, Byte)
		Me.HgiLabel3.Size = New System.Drawing.Size(26, 13)
		Me.HgiLabel3.TabIndex = 4
		Me.HgiLabel3.Text = "Firma"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtTexto2
		'
		Me.TxtTexto2.EditValue = "Cualquier Información adicional estaremos dispuestos a suministrarla" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Se expide" & _
	" el presente Certificado por solicitud del interesado."
		Me.TxtTexto2.Location = New System.Drawing.Point(53, 66)
		Me.TxtTexto2.Name = "TxtTexto2"
		Me.TxtTexto2.P_Defecto = CType(0, Byte)
		Me.TxtTexto2.P_HgiNavegar = Nothing
		Me.TxtTexto2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTexto2.Properties.LinesCount = 6
		Me.TxtTexto2.Size = New System.Drawing.Size(466, 55)
		Me.TxtTexto2.TabIndex = 3
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Location = New System.Drawing.Point(6, 65)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0, Byte)
		Me.HgiLabel2.P_Edicion = CType(1, Byte)
		Me.HgiLabel2.Size = New System.Drawing.Size(34, 13)
		Me.HgiLabel2.TabIndex = 2
		Me.HgiLabel2.Text = "Texto2"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtTexto1
		'
		Me.TxtTexto1.EditValue = "Certificamos La vinculación Laboral de:"
		Me.TxtTexto1.Location = New System.Drawing.Point(53, 18)
		Me.TxtTexto1.Name = "TxtTexto1"
		Me.TxtTexto1.P_Defecto = CType(0, Byte)
		Me.TxtTexto1.P_HgiNavegar = Nothing
		Me.TxtTexto1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTexto1.Properties.LinesCount = 6
		Me.TxtTexto1.Size = New System.Drawing.Size(466, 42)
		Me.TxtTexto1.TabIndex = 1
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(6, 17)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = CType(1, Byte)
		Me.HgiLabel1.Size = New System.Drawing.Size(34, 13)
		Me.HgiLabel1.TabIndex = 0
		Me.HgiLabel1.Text = "Texto1"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Informe
		'
		Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Informe.Location = New System.Drawing.Point(6, 12)
		Me.Informe.Name = "Informe"
		Me.Informe.P_Funcion = CType(0, Byte)
		Me.Informe.Size = New System.Drawing.Size(419, 69)
		Me.Informe.TabIndex = 0
		'
		'GrupoReporte
		'
		Me.GrupoReporte.AutoScroll = True
		Me.GrupoReporte.Dock = System.Windows.Forms.DockStyle.Fill
		Me.GrupoReporte.Location = New System.Drawing.Point(3, 17)
		Me.GrupoReporte.Name = "GrupoReporte"
		Me.GrupoReporte.Size = New System.Drawing.Size(694, 21)
		Me.GrupoReporte.TabIndex = 0
		'
		'FrmICertificados
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(772, 433)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Name = "FrmICertificados"
		Me.Text = "Certificados"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelPpal.ResumeLayout(False)
		Me.GrTextos.ResumeLayout(False)
		Me.GrTextos.PerformLayout()
		Me.GBInforme.ResumeLayout(False)
		Me.GroupBox2.ResumeLayout(False)
		CType(Me.TxtCiudad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTexto3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTexto2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
    Public WithEvents Informe As FworkHgi.HgiInforme
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Public WithEvents GrupoReporte As FworkHgi.GruposReporte
    Friend WithEvents BtnGenerar As System.Windows.Forms.Button
    Friend WithEvents GrTextos As System.Windows.Forms.GroupBox
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtCiudad As FworkHgi.HgiMemoText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Public WithEvents TxtTexto2 As FworkHgi.HgiMemoText
    Public WithEvents TxtTexto1 As FworkHgi.HgiMemoText
    Public WithEvents TxtTexto3 As FworkHgi.HgiMemoText
End Class
