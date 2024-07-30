<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIInformes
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
        Me.ChkFiltro2 = New FworkHgi.HgiCheck()
        Me.TxtTexto1 = New FworkHgi.HgiText()
        Me.LblTexto1 = New FworkHgi.HgiLabel()
        Me.LblCombo1 = New FworkHgi.HgiLabel()
        Me.CboColumna1 = New FworkHgi.HgiCombo()
        Me.ChkFiltro1 = New FworkHgi.HgiCheck()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.ExpresadoEn = New FworkHgi.HgiCombo()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.GBInforme = New System.Windows.Forms.GroupBox()
        Me.Informe = New FworkHgi.HgiInforme()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GrupoReporte = New FworkHgi.GruposReporte()
        Me.BtnGenerar = New System.Windows.Forms.Button()
        Me.ChkFiltro3 = New FworkHgi.HgiCheck()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GBInforme.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.ChkFiltro3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 1)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(689, 35)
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
        Me.LblTitulo.Size = New System.Drawing.Size(216, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Titulo"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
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
        Me.PanelPpal.Location = New System.Drawing.Point(3, 37)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(689, 372)
        Me.PanelPpal.TabIndex = 3
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ChkFiltro3)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro2)
        Me.GroupBox1.Controls.Add(Me.TxtTexto1)
        Me.GroupBox1.Controls.Add(Me.LblTexto1)
        Me.GroupBox1.Controls.Add(Me.LblCombo1)
        Me.GroupBox1.Controls.Add(Me.CboColumna1)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
        Me.GroupBox1.Controls.Add(Me.HgiLabel1)
        Me.GroupBox1.Controls.Add(Me.ExpresadoEn)
        Me.GroupBox1.Controls.Add(Me.Intervalo)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 264)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(546, 99)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Opciones"
        '
        'ChkFiltro2
        '
        Me.ChkFiltro2.Location = New System.Drawing.Point(260, 30)
        Me.ChkFiltro2.Name = "ChkFiltro2"
        Me.ChkFiltro2.P_Edicion = CType(1, Byte)
        Me.ChkFiltro2.Properties.AutoHeight = False
        Me.ChkFiltro2.Properties.AutoWidth = True
        Me.ChkFiltro2.Properties.Caption = "Filtro 2"
        Me.ChkFiltro2.Size = New System.Drawing.Size(56, 15)
        Me.ChkFiltro2.TabIndex = 9
        Me.ChkFiltro2.Visible = False
        '
        'TxtTexto1
        '
        Me.TxtTexto1.EditValue = "3"
        Me.TxtTexto1.EnterMoveNextControl = True
        Me.TxtTexto1.Location = New System.Drawing.Point(481, 28)
        Me.TxtTexto1.Name = "TxtTexto1"
        Me.TxtTexto1.P_Defecto = CType(0, Byte)
        Me.TxtTexto1.P_Edicion = CType(1, Byte)
        Me.TxtTexto1.P_HgiNavegar = Nothing
        Me.TxtTexto1.P_Muestra = False
        Me.TxtTexto1.P_Tabla = ""
        Me.TxtTexto1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTexto1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTexto1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTexto1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTexto1.Properties.Mask.EditMask = "n"
        Me.TxtTexto1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtTexto1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtTexto1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtTexto1.Size = New System.Drawing.Size(27, 20)
        Me.TxtTexto1.TabIndex = 8
        Me.TxtTexto1.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        Me.TxtTexto1.Visible = False
        '
        'LblTexto1
        '
        Me.LblTexto1.AutoSize = True
        Me.LblTexto1.Location = New System.Drawing.Point(478, 7)
        Me.LblTexto1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTexto1.Name = "LblTexto1"
        Me.LblTexto1.P_Defecto = CType(0, Byte)
        Me.LblTexto1.P_Edicion = CType(1, Byte)
        Me.LblTexto1.Size = New System.Drawing.Size(49, 20)
        Me.LblTexto1.TabIndex = 7
        Me.LblTexto1.Text = "Campo 1"
        Me.LblTexto1.Visible = False
        '
        'LblCombo1
        '
        Me.LblCombo1.AutoSize = True
        Me.LblCombo1.Location = New System.Drawing.Point(357, 11)
        Me.LblCombo1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblCombo1.Name = "LblCombo1"
        Me.LblCombo1.P_Defecto = CType(0, Byte)
        Me.LblCombo1.P_Edicion = CType(1, Byte)
        Me.LblCombo1.Size = New System.Drawing.Size(31, 20)
        Me.LblCombo1.TabIndex = 5
        Me.LblCombo1.Text = "Col 3"

        Me.LblCombo1.Visible = False
        '
        'CboColumna1
        '
        Me.CboColumna1.EditValue = "Descripcion"
        Me.CboColumna1.EnterMoveNextControl = True
        Me.CboColumna1.Location = New System.Drawing.Point(394, 11)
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
        Me.CboColumna1.Properties.Items.AddRange(New Object() {"Descripcion", "Ean"})
        Me.CboColumna1.Size = New System.Drawing.Size(78, 20)
        Me.CboColumna1.TabIndex = 6
        Me.CboColumna1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna1.Visible = False
        '
        'ChkFiltro1
        '
        Me.ChkFiltro1.Location = New System.Drawing.Point(260, 15)
        Me.ChkFiltro1.Name = "ChkFiltro1"
        Me.ChkFiltro1.P_Edicion = CType(1, Byte)
        Me.ChkFiltro1.Properties.AutoHeight = False
        Me.ChkFiltro1.Properties.AutoWidth = True
        Me.ChkFiltro1.Properties.Caption = "Filtro 1"
        Me.ChkFiltro1.Size = New System.Drawing.Size(56, 15)
        Me.ChkFiltro1.TabIndex = 4
        Me.ChkFiltro1.Visible = False
        '
        'HgiLabel1
        '
        Me.HgiLabel1.AutoSize = True
        Me.HgiLabel1.Location = New System.Drawing.Point(181, 4)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(73, 20)
        Me.HgiLabel1.TabIndex = 1
        Me.HgiLabel1.Text = "Expresado en"

        '
        'ExpresadoEn
        '
        Me.ExpresadoEn.EditValue = "Pesos"
        Me.ExpresadoEn.EnterMoveNextControl = True
        Me.ExpresadoEn.Location = New System.Drawing.Point(184, 25)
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
        Me.ExpresadoEn.TabIndex = 2
        Me.ExpresadoEn.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(0, 7)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 0
        '
        'GBInforme
        '
        Me.GBInforme.Controls.Add(Me.Informe)
        Me.GBInforme.Location = New System.Drawing.Point(8, 3)
        Me.GBInforme.Name = "GBInforme"
        Me.GBInforme.Size = New System.Drawing.Size(674, 84)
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
        Me.Informe.Size = New System.Drawing.Size(562, 66)
        Me.Informe.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GrupoReporte)
        Me.GroupBox2.Location = New System.Drawing.Point(8, 93)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(674, 168)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Filtros y Agrupamiento"
        '
        'GrupoReporte
        '
        Me.GrupoReporte.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GrupoReporte.Location = New System.Drawing.Point(3, 17)
        Me.GrupoReporte.Name = "GrupoReporte"
        Me.GrupoReporte.Size = New System.Drawing.Size(668, 148)
        Me.GrupoReporte.TabIndex = 0
        '
        'BtnGenerar
        '
        Me.BtnGenerar.Location = New System.Drawing.Point(573, 331)
        Me.BtnGenerar.Name = "BtnGenerar"
        Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
        Me.BtnGenerar.TabIndex = 2
        Me.BtnGenerar.Text = "Generar"
        Me.BtnGenerar.UseVisualStyleBackColor = True
        '
        'ChkFiltro3
        '
        Me.ChkFiltro3.Location = New System.Drawing.Point(260, 45)
        Me.ChkFiltro3.Name = "ChkFiltro3"
        Me.ChkFiltro3.P_Edicion = CType(1, Byte)
        Me.ChkFiltro3.Properties.AutoHeight = False
        Me.ChkFiltro3.Properties.AutoWidth = True
        Me.ChkFiltro3.Properties.Caption = "Filtro 3"
        Me.ChkFiltro3.Size = New System.Drawing.Size(56, 15)
        Me.ChkFiltro3.TabIndex = 10
        Me.ChkFiltro3.Visible = False
        '
        'FrmIInformes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(697, 471)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Name = "FrmIInformes"
        Me.Text = "Informes"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GBInforme.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.ChkFiltro3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Public WithEvents ChkFiltro2 As FworkHgi.HgiCheck
    Public WithEvents TxtTexto1 As FworkHgi.HgiText
    Friend WithEvents LblTexto1 As FworkHgi.HgiLabel
    Friend WithEvents LblCombo1 As FworkHgi.HgiLabel
    Public WithEvents CboColumna1 As FworkHgi.HgiCombo
    Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents ExpresadoEn As FworkHgi.HgiCombo
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Public WithEvents ChkFiltro3 As FworkHgi.HgiCheck
End Class
