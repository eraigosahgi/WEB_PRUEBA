<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmISeguridad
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
		Me.GBInforme = New System.Windows.Forms.GroupBox()
		Me.Informe = New FworkHgi.HgiInforme()
		Me.RgTipo = New FworkHgi.HgiRadioGrupo()
		Me.GroupBox2 = New System.Windows.Forms.GroupBox()
		Me.GrupoReporte = New FworkHgi.GruposReporte()
		Me.BtnGenerar = New System.Windows.Forms.Button()
		Me.CboExpresadoEn = New FworkHgi.HgiCombo()
		Me.GroupBox1 = New System.Windows.Forms.GroupBox()
		Me.LblColumna1 = New FworkHgi.HgiLabel()
		Me.CboColumna1 = New FworkHgi.HgiCombo()
		Me.ChkFiltro1 = New FworkHgi.HgiCheck()
		Me.LblExpresado = New FworkHgi.HgiLabel()
		Me.Intervalo = New FworkHgi.IntervaloReporte()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		Me.GBInforme.SuspendLayout()
		CType(Me.RgTipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GroupBox2.SuspendLayout()
		CType(Me.CboExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GroupBox1.SuspendLayout()
		CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelTitulo.TabIndex = 2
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
		Me.PanelPpal.Controls.Add(Me.GBInforme)
		Me.PanelPpal.Controls.Add(Me.GroupBox2)
		Me.PanelPpal.Controls.Add(Me.BtnGenerar)
		Me.PanelPpal.Controls.Add(Me.CboExpresadoEn)
		Me.PanelPpal.Controls.Add(Me.GroupBox1)
		Me.PanelPpal.Controls.Add(Me.LblExpresado)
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
		Me.PanelPpal.Size = New System.Drawing.Size(720, 380)
		Me.PanelPpal.TabIndex = 3
		'
		'GBInforme
		'
		Me.GBInforme.Controls.Add(Me.Informe)
		Me.GBInforme.Controls.Add(Me.RgTipo)
		Me.GBInforme.Location = New System.Drawing.Point(10, 3)
		Me.GBInforme.Name = "GBInforme"
		Me.GBInforme.Size = New System.Drawing.Size(700, 88)
		Me.GBInforme.TabIndex = 0
		Me.GBInforme.TabStop = False
		Me.GBInforme.Text = "Seleccion del informe"
		'
		'Informe
		'
		Me.Informe.Dock = System.Windows.Forms.DockStyle.Left
		Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Informe.Location = New System.Drawing.Point(3, 17)
		Me.Informe.Name = "Informe"
		Me.Informe.P_Funcion = CType(0, Byte)
		Me.Informe.Size = New System.Drawing.Size(502, 68)
		Me.Informe.TabIndex = 0
		'
		'RgTipo
		'
		Me.RgTipo.DeshabilitaM = True
		Me.RgTipo.EditValue = "CxC"
		Me.RgTipo.Location = New System.Drawing.Point(521, 12)
		Me.RgTipo.Name = "RgTipo"
		Me.RgTipo.P_Edicion = CType(1, Byte)
		Me.RgTipo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgTipo.Properties.Appearance.Options.UseBackColor = True
		Me.RgTipo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem("CxC", "CxC"), New DevExpress.XtraEditors.Controls.RadioGroupItem("CxP", "CxP"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Ambos", "Ambos")})
		Me.RgTipo.Size = New System.Drawing.Size(173, 22)
		Me.RgTipo.TabIndex = 1
		Me.RgTipo.Visible = False
		'
		'GroupBox2
		'
		Me.GroupBox2.Controls.Add(Me.GrupoReporte)
		Me.GroupBox2.Location = New System.Drawing.Point(10, 97)
		Me.GroupBox2.Name = "GroupBox2"
		Me.GroupBox2.Size = New System.Drawing.Size(700, 168)
		Me.GroupBox2.TabIndex = 1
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
		Me.BtnGenerar.Location = New System.Drawing.Point(604, 331)
		Me.BtnGenerar.Name = "BtnGenerar"
		Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
		Me.BtnGenerar.TabIndex = 3
		Me.BtnGenerar.Text = "Generar"
		Me.BtnGenerar.UseVisualStyleBackColor = True
		'
		'CboExpresadoEn
		'
		Me.CboExpresadoEn.EditValue = "Pesos"
		Me.CboExpresadoEn.EnterMoveNextControl = True
		Me.CboExpresadoEn.Location = New System.Drawing.Point(634, 299)
		Me.CboExpresadoEn.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboExpresadoEn.Name = "CboExpresadoEn"
		Me.CboExpresadoEn.P_Defecto = CType(0, Byte)
		Me.CboExpresadoEn.P_Edicion = CType(1, Byte)
		Me.CboExpresadoEn.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboExpresadoEn.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboExpresadoEn.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboExpresadoEn.Properties.Appearance.Options.UseBackColor = True
		Me.CboExpresadoEn.Properties.Appearance.Options.UseFont = True
		Me.CboExpresadoEn.Properties.Appearance.Options.UseForeColor = True
		Me.CboExpresadoEn.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboExpresadoEn.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboExpresadoEn.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboExpresadoEn.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CboExpresadoEn.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboExpresadoEn.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboExpresadoEn.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboExpresadoEn.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CboExpresadoEn.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboExpresadoEn.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboExpresadoEn.Properties.Items.AddRange(New Object() {"Pesos", "Miles", "Millones"})
		Me.CboExpresadoEn.Size = New System.Drawing.Size(70, 20)
		Me.CboExpresadoEn.TabIndex = 6
		Me.CboExpresadoEn.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'GroupBox1
		'
		Me.GroupBox1.Controls.Add(Me.LblColumna1)
		Me.GroupBox1.Controls.Add(Me.CboColumna1)
		Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
		Me.GroupBox1.Location = New System.Drawing.Point(197, 271)
		Me.GroupBox1.Name = "GroupBox1"
		Me.GroupBox1.Size = New System.Drawing.Size(403, 92)
		Me.GroupBox1.TabIndex = 2
		Me.GroupBox1.TabStop = False
		Me.GroupBox1.Text = "Opciones"
		'
		'LblColumna1
		'
		Me.LblColumna1.Location = New System.Drawing.Point(150, 21)
		Me.LblColumna1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblColumna1.Name = "LblColumna1"
		Me.LblColumna1.P_Defecto = CType(0, Byte)
		Me.LblColumna1.P_Edicion = CType(1, Byte)
		Me.LblColumna1.Size = New System.Drawing.Size(26, 20)
		Me.LblColumna1.TabIndex = 11
		Me.LblColumna1.Text = "Tabla"
		Me.LblColumna1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblColumna1.Visible = False
		'
		'CboColumna1
		'
		Me.CboColumna1.EditValue = ""
		Me.CboColumna1.EnterMoveNextControl = True
		Me.CboColumna1.Location = New System.Drawing.Point(186, 21)
		Me.CboColumna1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboColumna1.Name = "CboColumna1"
		Me.CboColumna1.P_Defecto = CType(0, Byte)
		Me.CboColumna1.P_Edicion = CType(1, Byte)
		Me.CboColumna1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboColumna1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboColumna1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboColumna1.Properties.Appearance.Options.UseBackColor = True
		Me.CboColumna1.Properties.Appearance.Options.UseFont = True
		Me.CboColumna1.Properties.Appearance.Options.UseForeColor = True
		Me.CboColumna1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboColumna1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboColumna1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboColumna1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CboColumna1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboColumna1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboColumna1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboColumna1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CboColumna1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboColumna1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboColumna1.Properties.Items.AddRange(New Object() {"Vence", "Doc Ref", "Pedido", "Referencia", "Referencia1", "Referencia2", "Referencia3"})
		Me.CboColumna1.Size = New System.Drawing.Size(122, 20)
		Me.CboColumna1.TabIndex = 12
		Me.CboColumna1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		Me.CboColumna1.Visible = False
		'
		'ChkFiltro1
		'
		Me.ChkFiltro1.DeshabilitaM = True
		Me.ChkFiltro1.Location = New System.Drawing.Point(58, 19)
		Me.ChkFiltro1.Name = "ChkFiltro1"
		Me.ChkFiltro1.P_Edicion = CType(1, Byte)
		Me.ChkFiltro1.Properties.AutoHeight = False
		Me.ChkFiltro1.Properties.AutoWidth = True
		Me.ChkFiltro1.Properties.Caption = "Filtro 1"
		Me.ChkFiltro1.Size = New System.Drawing.Size(55, 19)
		Me.ChkFiltro1.TabIndex = 10
		Me.ChkFiltro1.Visible = False
		'
		'LblExpresado
		'
		Me.LblExpresado.Location = New System.Drawing.Point(631, 278)
		Me.LblExpresado.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblExpresado.Name = "LblExpresado"
		Me.LblExpresado.P_Defecto = CType(0, Byte)
		Me.LblExpresado.P_Edicion = CType(1, Byte)
		Me.LblExpresado.Size = New System.Drawing.Size(66, 20)
		Me.LblExpresado.TabIndex = 2
		Me.LblExpresado.Text = "Expresado en"
		Me.LblExpresado.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Intervalo
		'
		Me.Intervalo.Location = New System.Drawing.Point(13, 271)
		Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MuestraHora = False
		Me.Intervalo.Name = "Intervalo"
		Me.Intervalo.Size = New System.Drawing.Size(178, 85)
		Me.Intervalo.TabIndex = 7
		'
		'FrmISeguridad
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(721, 418)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Name = "FrmISeguridad"
		Me.Text = "Informes de Seguridad"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelPpal.ResumeLayout(False)
		Me.PanelPpal.PerformLayout()
		Me.GBInforme.ResumeLayout(False)
		CType(Me.RgTipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GroupBox2.ResumeLayout(False)
		CType(Me.CboExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GroupBox1.ResumeLayout(False)
		Me.GroupBox1.PerformLayout()
		CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
    Public WithEvents Informe As FworkHgi.HgiInforme
    Friend WithEvents RgTipo As FworkHgi.HgiRadioGrupo
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Public WithEvents GrupoReporte As FworkHgi.GruposReporte
    Friend WithEvents BtnGenerar As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents CboExpresadoEn As FworkHgi.HgiCombo
    Friend WithEvents LblExpresado As FworkHgi.HgiLabel
	Friend WithEvents LblColumna1 As FworkHgi.HgiLabel
    Public WithEvents CboColumna1 As FworkHgi.HgiCombo
	Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
	Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
End Class
