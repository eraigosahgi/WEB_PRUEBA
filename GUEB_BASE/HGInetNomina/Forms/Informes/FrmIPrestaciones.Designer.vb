<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIPrestaciones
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
		Me.Intervalo = New FworkHgi.IntervaloReporte()
		Me.GroupBox1 = New System.Windows.Forms.GroupBox()
		Me.CboColumna1 = New FworkHgi.HgiCombo()
		Me.ChkFiltro3 = New FworkHgi.HgiCheck()
		Me.ChkFiltro2 = New FworkHgi.HgiCheck()
		Me.LblColumna1A = New FworkHgi.HgiLabel()
		Me.ChkFiltro1 = New FworkHgi.HgiCheck()
		Me.GBInforme = New System.Windows.Forms.GroupBox()
		Me.Informe = New FworkHgi.HgiInforme()
		Me.GroupBox2 = New System.Windows.Forms.GroupBox()
		Me.GrupoReporte = New FworkHgi.GruposReporte()
		Me.BtnGenerar = New System.Windows.Forms.Button()
		Me.ExpresadoEn1 = New FworkHgi.HgiCombo()
		Me.PanelTitulo.SuspendLayout
		Me.PanelPpal.SuspendLayout
		Me.GroupBox1.SuspendLayout
		CType(Me.CboColumna1.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkFiltro3.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkFiltro2.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkFiltro1.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.GBInforme.SuspendLayout
		Me.GroupBox2.SuspendLayout
		CType(Me.ExpresadoEn1.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
		'
		'PanelTitulo
		'
		Me.PanelTitulo.BackColor = System.Drawing.Color.Transparent
		Me.PanelTitulo.Border = true
		Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelTitulo.Controls.Add(Me.LblTitulo)
		Me.PanelTitulo.CornerRadius = 20
		Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelTitulo.Gradient = true
		Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelTitulo.GradientOffset = 1!
		Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelTitulo.Grayscale = false
		Me.PanelTitulo.Image = Nothing
		Me.PanelTitulo.ImageAlpha = 75
		Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = true
		Me.PanelTitulo.Size = New System.Drawing.Size(720, 35)
		Me.PanelTitulo.TabIndex = 30
		'
		'LblTitulo
		'
		Me.LblTitulo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.LblTitulo.Appearance.Options.UseTextOptions = true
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
		Me.PanelPpal.Border = true
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.Intervalo)
		Me.PanelPpal.Controls.Add(Me.GroupBox1)
		Me.PanelPpal.Controls.Add(Me.GBInforme)
		Me.PanelPpal.Controls.Add(Me.GroupBox2)
		Me.PanelPpal.Controls.Add(Me.BtnGenerar)
		Me.PanelPpal.Controls.Add(Me.ExpresadoEn1)
		Me.PanelPpal.CornerRadius = 20
		Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelPpal.Gradient = true
		Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelPpal.GradientOffset = 1!
		Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelPpal.Grayscale = false
		Me.PanelPpal.Image = Nothing
		Me.PanelPpal.ImageAlpha = 75
		Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelPpal.Location = New System.Drawing.Point(0, 35)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = true
		Me.PanelPpal.Size = New System.Drawing.Size(720, 379)
		Me.PanelPpal.TabIndex = 29
		'
		'Intervalo
		'
		Me.Intervalo.Location = New System.Drawing.Point(16, 262)
		Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MuestraHora = false
		Me.Intervalo.Name = "Intervalo"
		Me.Intervalo.Size = New System.Drawing.Size(178, 85)
		Me.Intervalo.TabIndex = 16
		'
		'GroupBox1
		'
		Me.GroupBox1.Controls.Add(Me.CboColumna1)
		Me.GroupBox1.Controls.Add(Me.ChkFiltro3)
		Me.GroupBox1.Controls.Add(Me.ChkFiltro2)
		Me.GroupBox1.Controls.Add(Me.LblColumna1A)
		Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
		Me.GroupBox1.Location = New System.Drawing.Point(200, 257)
		Me.GroupBox1.Name = "GroupBox1"
		Me.GroupBox1.Size = New System.Drawing.Size(400, 90)
		Me.GroupBox1.TabIndex = 11
		Me.GroupBox1.TabStop = false
		Me.GroupBox1.Text = "Opciones"
		'
		'CboColumna1
		'
		Me.CboColumna1.EditValue = "Ninguna"
		Me.CboColumna1.EnterMoveNextControl = true
		Me.CboColumna1.Location = New System.Drawing.Point(20, 39)
		Me.CboColumna1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboColumna1.Name = "CboColumna1"
		Me.CboColumna1.P_Defecto = CType(0,Byte)
		Me.CboColumna1.P_Edicion = 1
		Me.CboColumna1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboColumna1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.CboColumna1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboColumna1.Properties.Appearance.Options.UseBackColor = true
		Me.CboColumna1.Properties.Appearance.Options.UseFont = true
		Me.CboColumna1.Properties.Appearance.Options.UseForeColor = true
		Me.CboColumna1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboColumna1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboColumna1.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.CboColumna1.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.CboColumna1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboColumna1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboColumna1.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.CboColumna1.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.CboColumna1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboColumna1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboColumna1.Properties.Items.AddRange(New Object() {"Causacion", "Disfrute", "Ninguna"})
		Me.CboColumna1.Size = New System.Drawing.Size(73, 20)
		Me.CboColumna1.TabIndex = 15
		Me.CboColumna1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		Me.CboColumna1.Visible = false
		'
		'ChkFiltro3
		'
		Me.ChkFiltro3.DeshabilitaM = true
		Me.ChkFiltro3.Location = New System.Drawing.Point(96, 51)
		Me.ChkFiltro3.Name = "ChkFiltro3"
		Me.ChkFiltro3.P_Edicion = 1
		Me.ChkFiltro3.Properties.AutoHeight = false
		Me.ChkFiltro3.Properties.AutoWidth = true
		Me.ChkFiltro3.Properties.Caption = "Filtro 1"
		Me.ChkFiltro3.Size = New System.Drawing.Size(55, 19)
		Me.ChkFiltro3.TabIndex = 14
		Me.ChkFiltro3.Visible = false
		'
		'ChkFiltro2
		'
		Me.ChkFiltro2.DeshabilitaM = true
		Me.ChkFiltro2.Location = New System.Drawing.Point(96, 34)
		Me.ChkFiltro2.Name = "ChkFiltro2"
		Me.ChkFiltro2.P_Edicion = 1
		Me.ChkFiltro2.Properties.AutoHeight = false
		Me.ChkFiltro2.Properties.AutoWidth = true
		Me.ChkFiltro2.Properties.Caption = "Filtro 1"
		Me.ChkFiltro2.Size = New System.Drawing.Size(55, 19)
		Me.ChkFiltro2.TabIndex = 13
		Me.ChkFiltro2.Visible = false
		'
		'LblColumna1A
		'
		Me.LblColumna1A.Location = New System.Drawing.Point(17, 16)
		Me.LblColumna1A.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblColumna1A.Name = "LblColumna1A"
		Me.LblColumna1A.P_Defecto = CType(0,Byte)
		Me.LblColumna1A.P_Edicion = 1
		Me.LblColumna1A.Size = New System.Drawing.Size(29, 20)
		Me.LblColumna1A.TabIndex = 1
		Me.LblColumna1A.Text = "Fecha"
		Me.LblColumna1A.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblColumna1A.Visible = false
		'
		'ChkFiltro1
		'
		Me.ChkFiltro1.DeshabilitaM = true
		Me.ChkFiltro1.Location = New System.Drawing.Point(96, 16)
		Me.ChkFiltro1.Name = "ChkFiltro1"
		Me.ChkFiltro1.P_Edicion = 1
		Me.ChkFiltro1.Properties.AutoHeight = false
		Me.ChkFiltro1.Properties.AutoWidth = true
		Me.ChkFiltro1.Properties.Caption = "Filtro 1"
		Me.ChkFiltro1.Size = New System.Drawing.Size(55, 19)
		Me.ChkFiltro1.TabIndex = 12
		Me.ChkFiltro1.Visible = false
		'
		'GBInforme
		'
		Me.GBInforme.Controls.Add(Me.Informe)
		Me.GBInforme.Location = New System.Drawing.Point(10, 3)
		Me.GBInforme.Name = "GBInforme"
		Me.GBInforme.Size = New System.Drawing.Size(700, 88)
		Me.GBInforme.TabIndex = 9
		Me.GBInforme.TabStop = false
		Me.GBInforme.Text = "Seleccion del informe"
		'
		'Informe
		'
		Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Informe.Location = New System.Drawing.Point(6, 12)
		Me.Informe.Name = "Informe"
		Me.Informe.P_Funcion = CType(0,Byte)
		Me.Informe.Size = New System.Drawing.Size(584, 64)
		Me.Informe.TabIndex = 0
		'
		'GroupBox2
		'
		Me.GroupBox2.Controls.Add(Me.GrupoReporte)
		Me.GroupBox2.Location = New System.Drawing.Point(10, 89)
		Me.GroupBox2.Name = "GroupBox2"
		Me.GroupBox2.Size = New System.Drawing.Size(700, 168)
		Me.GroupBox2.TabIndex = 10
		Me.GroupBox2.TabStop = false
		Me.GroupBox2.Text = "Filtros y Agrupamiento"
		'
		'GrupoReporte
		'
		Me.GrupoReporte.AutoScroll = true
		Me.GrupoReporte.Dock = System.Windows.Forms.DockStyle.Fill
		Me.GrupoReporte.Location = New System.Drawing.Point(3, 17)
		Me.GrupoReporte.Name = "GrupoReporte"
		Me.GrupoReporte.Size = New System.Drawing.Size(694, 148)
		Me.GrupoReporte.TabIndex = 0
		'
		'BtnGenerar
		'
		Me.BtnGenerar.Location = New System.Drawing.Point(604, 310)
		Me.BtnGenerar.Name = "BtnGenerar"
		Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
		Me.BtnGenerar.TabIndex = 8
		Me.BtnGenerar.Text = "Generar"
		Me.BtnGenerar.UseVisualStyleBackColor = true
		'
		'ExpresadoEn1
		'
		Me.ExpresadoEn1.EditValue = "Pesos"
		Me.ExpresadoEn1.EnterMoveNextControl = true
		Me.ExpresadoEn1.Location = New System.Drawing.Point(637, 284)
		Me.ExpresadoEn1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.ExpresadoEn1.Name = "ExpresadoEn1"
		Me.ExpresadoEn1.P_Defecto = CType(0,Byte)
		Me.ExpresadoEn1.P_Edicion = 1
		Me.ExpresadoEn1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.ExpresadoEn1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.ExpresadoEn1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.ExpresadoEn1.Properties.Appearance.Options.UseBackColor = true
		Me.ExpresadoEn1.Properties.Appearance.Options.UseFont = true
		Me.ExpresadoEn1.Properties.Appearance.Options.UseForeColor = true
		Me.ExpresadoEn1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.ExpresadoEn1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.ExpresadoEn1.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.ExpresadoEn1.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.ExpresadoEn1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.ExpresadoEn1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.ExpresadoEn1.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.ExpresadoEn1.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.ExpresadoEn1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.ExpresadoEn1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.ExpresadoEn1.Properties.Items.AddRange(New Object() {"Pesos", "Miles", "Millones"})
		Me.ExpresadoEn1.Size = New System.Drawing.Size(70, 20)
		Me.ExpresadoEn1.TabIndex = 2
		Me.ExpresadoEn1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		Me.ExpresadoEn1.Visible = false
		'
		'FrmIPrestaciones
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(732, 433)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Name = "FrmIPrestaciones"
		Me.Text = "Informes Prestaciones sociales"
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelPpal.ResumeLayout(false)
		Me.GroupBox1.ResumeLayout(false)
		Me.GroupBox1.PerformLayout
		CType(Me.CboColumna1.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkFiltro3.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkFiltro2.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkFiltro1.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.GBInforme.ResumeLayout(false)
		Me.GroupBox2.ResumeLayout(false)
		CType(Me.ExpresadoEn1.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents LblColumna1A As FworkHgi.HgiLabel
    Friend WithEvents ExpresadoEn1 As FworkHgi.HgiCombo
	Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
    Public WithEvents Informe As FworkHgi.HgiInforme
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Public WithEvents GrupoReporte As FworkHgi.GruposReporte
    Friend WithEvents BtnGenerar As System.Windows.Forms.Button
    Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
    Public WithEvents ChkFiltro3 As FworkHgi.HgiCheck
    Public WithEvents ChkFiltro2 As FworkHgi.HgiCheck
	Public WithEvents CboColumna1 As FworkHgi.HgiCombo
	Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
End Class
