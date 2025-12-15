<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIPedidos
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
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.BtnGenerar = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.Informe = New FworkHgi.HgiInforme()
        Me.GrupoReporte = New FworkHgi.GruposReporte()
        Me.ChkFiltro1 = New FworkHgi.HgiCheck()
        Me.LblColumna1 = New FworkHgi.HgiLabel()
        Me.CboColumna1 = New FworkHgi.HgiCombo()
        Me.chkFiltro4 = New FworkHgi.HgiCheck()
        Me.chkFiltro2 = New FworkHgi.HgiCheck()
        Me.chkFiltro3 = New FworkHgi.HgiCheck()
        Me.ExpresadoEn = New FworkHgi.HgiCombo()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GBInforme.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkFiltro4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkFiltro2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkFiltro3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.LblTitulo.Appearance.Options.UseTextOptions = True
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
        Me.GBInforme.Location = New System.Drawing.Point(10, 3)
        Me.GBInforme.Name = "GBInforme"
        Me.GBInforme.Size = New System.Drawing.Size(700, 88)
        Me.GBInforme.TabIndex = 0
        Me.GBInforme.TabStop = False
        Me.GBInforme.Text = "Seleccion del informe"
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
        'BtnGenerar
        '
        Me.BtnGenerar.Location = New System.Drawing.Point(604, 331)
        Me.BtnGenerar.Name = "BtnGenerar"
        Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
        Me.BtnGenerar.TabIndex = 3
        Me.BtnGenerar.Text = "Generar"
        Me.BtnGenerar.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
        Me.GroupBox1.Controls.Add(Me.LblColumna1)
        Me.GroupBox1.Controls.Add(Me.CboColumna1)
        Me.GroupBox1.Controls.Add(Me.chkFiltro4)
        Me.GroupBox1.Controls.Add(Me.chkFiltro2)
        Me.GroupBox1.Controls.Add(Me.chkFiltro3)
        Me.GroupBox1.Controls.Add(Me.ExpresadoEn)
        Me.GroupBox1.Controls.Add(Me.HgiLabel1)
        Me.GroupBox1.Location = New System.Drawing.Point(197, 271)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(401, 92)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Opciones"
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(13, 278)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 4
        '
        'Informe
        '
        Me.Informe.Dock = System.Windows.Forms.DockStyle.Left
        Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Informe.Location = New System.Drawing.Point(3, 17)
        Me.Informe.Name = "Informe"
        Me.Informe.P_Funcion = CType(0, Byte)
        Me.Informe.Size = New System.Drawing.Size(639, 68)
        Me.Informe.TabIndex = 0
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
        'ChkFiltro1
        '
        Me.ChkFiltro1.DeshabilitaM = True
        Me.ChkFiltro1.Location = New System.Drawing.Point(110, 67)
        Me.ChkFiltro1.Name = "ChkFiltro1"
        Me.ChkFiltro1.P_Edicion = -1
        Me.ChkFiltro1.Properties.AutoHeight = False
        Me.ChkFiltro1.Properties.AutoWidth = True
        Me.ChkFiltro1.Properties.Caption = "Mostrar Unidad de Medida"
        Me.ChkFiltro1.Size = New System.Drawing.Size(147, 19)
        Me.ChkFiltro1.TabIndex = 13
        '
        'LblColumna1
        '
        Me.LblColumna1.Location = New System.Drawing.Point(250, 20)
        Me.LblColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna1.Name = "LblColumna1"
        Me.LblColumna1.P_Defecto = CType(0, Byte)
        Me.LblColumna1.P_Edicion = -1
        Me.LblColumna1.Size = New System.Drawing.Size(47, 20)
        Me.LblColumna1.TabIndex = 12
        Me.LblColumna1.Text = "Validacion"
        Me.LblColumna1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna1
        '
        Me.CboColumna1.EditValue = "Todos"
        Me.CboColumna1.EnterMoveNextControl = True
        Me.CboColumna1.Location = New System.Drawing.Point(303, 21)
        Me.CboColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna1.Name = "CboColumna1"
        Me.CboColumna1.P_Defecto = CType(0, Byte)
        Me.CboColumna1.P_Edicion = -1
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
        Me.CboColumna1.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna1.TabIndex = 11
        Me.CboColumna1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'chkFiltro4
        '
        Me.chkFiltro4.DeshabilitaM = True
        Me.chkFiltro4.EditValue = True
        Me.chkFiltro4.Location = New System.Drawing.Point(110, 48)
        Me.chkFiltro4.Name = "chkFiltro4"
        Me.chkFiltro4.P_Edicion = 1
        Me.chkFiltro4.Properties.AutoHeight = False
        Me.chkFiltro4.Properties.AutoWidth = True
        Me.chkFiltro4.Properties.Caption = "Mostrar Candidad Doc."
        Me.chkFiltro4.Size = New System.Drawing.Size(132, 19)
        Me.chkFiltro4.TabIndex = 10
        '
        'chkFiltro2
        '
        Me.chkFiltro2.DeshabilitaM = True
        Me.chkFiltro2.Location = New System.Drawing.Point(110, 12)
        Me.chkFiltro2.Name = "chkFiltro2"
        Me.chkFiltro2.P_Edicion = 1
        Me.chkFiltro2.Properties.AutoHeight = False
        Me.chkFiltro2.Properties.AutoWidth = True
        Me.chkFiltro2.Properties.Caption = "Detalle"
        Me.chkFiltro2.Size = New System.Drawing.Size(55, 19)
        Me.chkFiltro2.TabIndex = 9
        '
        'chkFiltro3
        '
        Me.chkFiltro3.DeshabilitaM = True
        Me.chkFiltro3.Location = New System.Drawing.Point(110, 30)
        Me.chkFiltro3.Name = "chkFiltro3"
        Me.chkFiltro3.P_Edicion = 1
        Me.chkFiltro3.Properties.AutoHeight = False
        Me.chkFiltro3.Properties.AutoWidth = True
        Me.chkFiltro3.Properties.Caption = "Observaciones"
        Me.chkFiltro3.Size = New System.Drawing.Size(93, 19)
        Me.chkFiltro3.TabIndex = 8
        '
        'ExpresadoEn
        '
        Me.ExpresadoEn.EditValue = "Pesos"
        Me.ExpresadoEn.EnterMoveNextControl = True
        Me.ExpresadoEn.Location = New System.Drawing.Point(18, 41)
        Me.ExpresadoEn.MinimumSize = New System.Drawing.Size(0, 20)
        Me.ExpresadoEn.Name = "ExpresadoEn"
        Me.ExpresadoEn.P_Defecto = CType(0, Byte)
        Me.ExpresadoEn.P_Edicion = 1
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
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(15, 20)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(66, 20)
        Me.HgiLabel1.TabIndex = 2
        Me.HgiLabel1.Text = "Expresado en"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'FrmIPedidos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(758, 442)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Name = "FrmIPedidos"
        Me.Text = "Informes de Pedidos"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.GBInforme.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkFiltro4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkFiltro2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkFiltro3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ExpresadoEn As FworkHgi.HgiCombo
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Public WithEvents chkFiltro3 As FworkHgi.HgiCheck
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Public WithEvents chkFiltro2 As FworkHgi.HgiCheck
    Public WithEvents chkFiltro4 As FworkHgi.HgiCheck
    Public WithEvents CboColumna1 As FworkHgi.HgiCombo
    Friend WithEvents LblColumna1 As FworkHgi.HgiLabel
    Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
End Class
