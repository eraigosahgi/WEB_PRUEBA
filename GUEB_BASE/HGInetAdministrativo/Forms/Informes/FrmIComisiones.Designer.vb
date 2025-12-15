<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIComisiones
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
		Me.GroupBox1 = New System.Windows.Forms.GroupBox()
		Me.ChkFiltro2 = New FworkHgi.HgiCheck()
		Me.ChkFiltro1 = New FworkHgi.HgiCheck()
		Me.ExpresadoEn = New FworkHgi.HgiCombo()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.PostFechados = New FworkHgi.HgiCombo()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.Intervalo = New FworkHgi.IntervaloReporte()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		Me.GBInforme.SuspendLayout()
		CType(Me.RgTipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GroupBox2.SuspendLayout()
		Me.GroupBox1.SuspendLayout()
		CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PostFechados.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelPpal.Controls.Add(Me.GroupBox1)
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
		Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Informe.Location = New System.Drawing.Point(6, 12)
		Me.Informe.Name = "Informe"
		Me.Informe.P_Funcion = CType(0, Byte)
		Me.Informe.Size = New System.Drawing.Size(508, 70)
		Me.Informe.TabIndex = 2
		'
		'RgTipo
		'
		Me.RgTipo.DeshabilitaM = True
		Me.RgTipo.EditValue = "CxC"
		Me.RgTipo.Location = New System.Drawing.Point(520, 12)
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
		Me.BtnGenerar.Location = New System.Drawing.Point(604, 329)
		Me.BtnGenerar.Name = "BtnGenerar"
		Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
		Me.BtnGenerar.TabIndex = 3
		Me.BtnGenerar.Text = "Generar"
		Me.BtnGenerar.UseVisualStyleBackColor = True
		'
		'GroupBox1
		'
		Me.GroupBox1.Controls.Add(Me.ChkFiltro2)
		Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
		Me.GroupBox1.Controls.Add(Me.ExpresadoEn)
		Me.GroupBox1.Controls.Add(Me.HgiLabel4)
		Me.GroupBox1.Controls.Add(Me.PostFechados)
		Me.GroupBox1.Controls.Add(Me.HgiLabel1)
		Me.GroupBox1.Location = New System.Drawing.Point(200, 271)
		Me.GroupBox1.Name = "GroupBox1"
		Me.GroupBox1.Size = New System.Drawing.Size(398, 90)
		Me.GroupBox1.TabIndex = 2
		Me.GroupBox1.TabStop = False
		Me.GroupBox1.Text = "Opciones"
		'
		'ChkFiltro2
		'
		Me.ChkFiltro2.DeshabilitaM = True
		Me.ChkFiltro2.Location = New System.Drawing.Point(55, 68)
		Me.ChkFiltro2.Name = "ChkFiltro2"
		Me.ChkFiltro2.P_Edicion = CType(1, Byte)
		Me.ChkFiltro2.Properties.AutoHeight = False
		Me.ChkFiltro2.Properties.AutoWidth = True
		Me.ChkFiltro2.Properties.Caption = "Filtro 2"
		Me.ChkFiltro2.Size = New System.Drawing.Size(55, 19)
		Me.ChkFiltro2.TabIndex = 16
		Me.ChkFiltro2.Visible = False
		'
		'ChkFiltro1
		'
		Me.ChkFiltro1.DeshabilitaM = True
		Me.ChkFiltro1.Location = New System.Drawing.Point(55, 52)
		Me.ChkFiltro1.Name = "ChkFiltro1"
		Me.ChkFiltro1.P_Edicion = CType(1, Byte)
		Me.ChkFiltro1.Properties.AutoHeight = False
		Me.ChkFiltro1.Properties.AutoWidth = True
		Me.ChkFiltro1.Properties.Caption = "Filtro 1"
		Me.ChkFiltro1.Size = New System.Drawing.Size(55, 19)
		Me.ChkFiltro1.TabIndex = 15
		Me.ChkFiltro1.Visible = False
		'
		'ExpresadoEn
		'
		Me.ExpresadoEn.EditValue = "Pesos"
		Me.ExpresadoEn.EnterMoveNextControl = True
		Me.ExpresadoEn.Location = New System.Drawing.Point(57, 31)
		Me.ExpresadoEn.MinimumSize = New System.Drawing.Size(0, 20)
		Me.ExpresadoEn.Name = "ExpresadoEn"
		Me.ExpresadoEn.P_Defecto = CType(0, Byte)
		Me.ExpresadoEn.P_Edicion = CType(1, Byte)
		Me.ExpresadoEn.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.ExpresadoEn.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.ExpresadoEn.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.ExpresadoEn.Properties.Appearance.Options.UseBackColor = True
		Me.ExpresadoEn.Properties.Appearance.Options.UseFont = True
		Me.ExpresadoEn.Properties.Appearance.Options.UseForeColor = True
		Me.ExpresadoEn.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.ExpresadoEn.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.ExpresadoEn.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.ExpresadoEn.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.ExpresadoEn.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.ExpresadoEn.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.ExpresadoEn.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.ExpresadoEn.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.ExpresadoEn.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.ExpresadoEn.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.ExpresadoEn.Properties.Items.AddRange(New Object() {"Pesos", "Miles", "Millones"})
		Me.ExpresadoEn.Size = New System.Drawing.Size(70, 20)
		Me.ExpresadoEn.TabIndex = 6
		Me.ExpresadoEn.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Location = New System.Drawing.Point(140, 10)
		Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0, Byte)
		Me.HgiLabel4.P_Edicion = CType(1, Byte)
		Me.HgiLabel4.Size = New System.Drawing.Size(65, 20)
		Me.HgiLabel4.TabIndex = 3
		Me.HgiLabel4.Text = "Postfechados"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.HgiLabel4.Visible = False
		'
		'PostFechados
		'
		Me.PostFechados.EditValue = "Incluye"
		Me.PostFechados.EnterMoveNextControl = True
		Me.PostFechados.Location = New System.Drawing.Point(143, 31)
		Me.PostFechados.MinimumSize = New System.Drawing.Size(0, 20)
		Me.PostFechados.Name = "PostFechados"
		Me.PostFechados.P_Defecto = CType(0, Byte)
		Me.PostFechados.P_Edicion = CType(1, Byte)
		Me.PostFechados.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.PostFechados.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.PostFechados.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.PostFechados.Properties.Appearance.Options.UseBackColor = True
		Me.PostFechados.Properties.Appearance.Options.UseFont = True
		Me.PostFechados.Properties.Appearance.Options.UseForeColor = True
		Me.PostFechados.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.PostFechados.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.PostFechados.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.PostFechados.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.PostFechados.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.PostFechados.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.PostFechados.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.PostFechados.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.PostFechados.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.PostFechados.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.PostFechados.Properties.Items.AddRange(New Object() {"Incluye", "No Inlcuye", "Solo Post"})
		Me.PostFechados.Size = New System.Drawing.Size(70, 20)
		Me.PostFechados.TabIndex = 5
		Me.PostFechados.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		Me.PostFechados.Visible = False
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(54, 10)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = CType(1, Byte)
		Me.HgiLabel1.Size = New System.Drawing.Size(66, 20)
		Me.HgiLabel1.TabIndex = 2
		Me.HgiLabel1.Text = "Expresado en"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Intervalo
		'
		Me.Intervalo.Location = New System.Drawing.Point(16, 273)
		Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MuestraHora = False
		Me.Intervalo.Name = "Intervalo"
		Me.Intervalo.Size = New System.Drawing.Size(178, 85)
		Me.Intervalo.TabIndex = 4
		'
		'FrmIComisiones
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(788, 426)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Name = "FrmIComisiones"
		Me.Text = "Informes de Comisiones"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelPpal.ResumeLayout(False)
		Me.GBInforme.ResumeLayout(False)
		CType(Me.RgTipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GroupBox2.ResumeLayout(False)
		Me.GroupBox1.ResumeLayout(False)
		Me.GroupBox1.PerformLayout()
		CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PostFechados.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
    Friend WithEvents RgTipo As FworkHgi.HgiRadioGrupo
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Public WithEvents GrupoReporte As FworkHgi.GruposReporte
    Friend WithEvents BtnGenerar As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ExpresadoEn As FworkHgi.HgiCombo
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents PostFechados As FworkHgi.HgiCombo
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Public WithEvents ChkFiltro2 As FworkHgi.HgiCheck
    Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
	Friend WithEvents Informe As FworkHgi.HgiInforme
	Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
End Class
