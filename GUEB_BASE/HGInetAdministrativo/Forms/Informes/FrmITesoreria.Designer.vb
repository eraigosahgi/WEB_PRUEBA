<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmITesoreria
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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.GBInforme = New System.Windows.Forms.GroupBox()
        Me.Informe = New FworkHgi.HgiInforme()
        Me.RgrTipoCartera = New FworkHgi.HgiRadioGrupo()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GrupoReporte = New FworkHgi.GruposReporte()
        Me.BtnGenerar = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ChkFiltro1 = New FworkHgi.HgiCheck()
        Me.ExpresadoEn = New FworkHgi.HgiCombo()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.PostFechados = New FworkHgi.HgiCombo()
        Me.GrFecha = New System.Windows.Forms.GroupBox()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.SpnDias = New DevExpress.XtraEditors.SpinEdit()
        Me.FechaCorte = New FworkHgi.HgiFecha()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GBInforme.SuspendLayout()
        CType(Me.RgrTipoCartera.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PostFechados.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrFecha.SuspendLayout()
        CType(Me.SpnDias.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FechaCorte.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FechaCorte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.GBInforme.Controls.Add(Me.RgrTipoCartera)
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
        Me.Informe.Size = New System.Drawing.Size(515, 68)
        Me.Informe.TabIndex = 0
        '
        'RgrTipoCartera
        '
        Me.RgrTipoCartera.DeshabilitaM = True
        Me.RgrTipoCartera.EditValue = "CxC"
        Me.RgrTipoCartera.Location = New System.Drawing.Point(524, 12)
        Me.RgrTipoCartera.Name = "RgrTipoCartera"
        Me.RgrTipoCartera.P_Edicion = CType(1, Byte)
        Me.RgrTipoCartera.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrTipoCartera.Properties.Appearance.Options.UseBackColor = True
        Me.RgrTipoCartera.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem("CxC", "CxC"), New DevExpress.XtraEditors.Controls.RadioGroupItem("CxP", "CxP"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Ambos", "Ambos")})
        Me.RgrTipoCartera.Size = New System.Drawing.Size(173, 22)
        Me.RgrTipoCartera.TabIndex = 1
        Me.RgrTipoCartera.Visible = False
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
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
        Me.GroupBox1.Controls.Add(Me.ExpresadoEn)
        Me.GroupBox1.Controls.Add(Me.HgiLabel4)
        Me.GroupBox1.Controls.Add(Me.PostFechados)
        Me.GroupBox1.Controls.Add(Me.GrFecha)
        Me.GroupBox1.Controls.Add(Me.HgiLabel1)
        Me.GroupBox1.Controls.Add(Me.Intervalo)
        Me.GroupBox1.Location = New System.Drawing.Point(10, 271)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(590, 92)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Opciones"
        '
        'ChkFiltro1
        '
        Me.ChkFiltro1.DeshabilitaM = True
        Me.ChkFiltro1.Location = New System.Drawing.Point(185, 50)
        Me.ChkFiltro1.Name = "ChkFiltro1"
        Me.ChkFiltro1.P_Edicion = CType(1, Byte)
        Me.ChkFiltro1.Properties.AutoHeight = False
        Me.ChkFiltro1.Properties.AutoWidth = True
        Me.ChkFiltro1.Properties.Caption = "Filtro1"
        Me.ChkFiltro1.Size = New System.Drawing.Size(52, 19)
        Me.ChkFiltro1.TabIndex = 7
        Me.ChkFiltro1.Visible = False
        '
        'ExpresadoEn
        '
        Me.ExpresadoEn.EditValue = "Pesos"
        Me.ExpresadoEn.EnterMoveNextControl = True
        Me.ExpresadoEn.Location = New System.Drawing.Point(187, 28)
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
        Me.HgiLabel4.Location = New System.Drawing.Point(270, 7)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = CType(1, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(65, 20)
        Me.HgiLabel4.TabIndex = 3
        Me.HgiLabel4.Text = "Postfechados"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PostFechados
        '
        Me.PostFechados.EditValue = "Incluye"
        Me.PostFechados.EnterMoveNextControl = True
        Me.PostFechados.Location = New System.Drawing.Point(273, 28)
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
        '
        'GrFecha
        '
        Me.GrFecha.Controls.Add(Me.LabelControl2)
        Me.GrFecha.Controls.Add(Me.SpnDias)
        Me.GrFecha.Controls.Add(Me.FechaCorte)
        Me.GrFecha.Controls.Add(Me.HgiLabel6)
        Me.GrFecha.Location = New System.Drawing.Point(5, 8)
        Me.GrFecha.Name = "GrFecha"
        Me.GrFecha.Size = New System.Drawing.Size(169, 61)
        Me.GrFecha.TabIndex = 1
        Me.GrFecha.TabStop = False
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Location = New System.Drawing.Point(9, 39)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(24, 16)
        Me.LabelControl2.TabIndex = 7
        Me.LabelControl2.Text = "Dias"
        '
        'SpnDias
        '
        Me.SpnDias.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnDias.EnterMoveNextControl = True
        Me.SpnDias.Location = New System.Drawing.Point(109, 33)
        Me.SpnDias.Name = "SpnDias"
        Me.SpnDias.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SpnDias.Properties.Appearance.Options.UseFont = True
        Me.SpnDias.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnDias.Properties.Mask.EditMask = "d"
        Me.SpnDias.Size = New System.Drawing.Size(51, 22)
        ToolTipItem1.Text = "Muestra la cartera Vencida a n Dias" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "0- todos"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.SpnDias.SuperTip = SuperToolTip1
        Me.SpnDias.TabIndex = 6
        '
        'FechaCorte
        '
        Me.FechaCorte.EditValue = Nothing
        Me.FechaCorte.EnterMoveNextControl = True
        Me.FechaCorte.Location = New System.Drawing.Point(77, 10)
        Me.FechaCorte.MinimumSize = New System.Drawing.Size(75, 20)
        Me.FechaCorte.Name = "FechaCorte"
        Me.FechaCorte.P_Defecto = CType(0, Byte)
        Me.FechaCorte.P_HgiNavegar = Nothing
        Me.FechaCorte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FechaCorte.Properties.Appearance.Options.UseFont = True
        Me.FechaCorte.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.FechaCorte.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.FechaCorte.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.FechaCorte.Size = New System.Drawing.Size(83, 20)
        Me.FechaCorte.TabIndex = 1
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Location = New System.Drawing.Point(6, 10)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = CType(1, Byte)
        Me.HgiLabel6.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel6.TabIndex = 0
        Me.HgiLabel6.Text = "Fecha Corte"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(184, 7)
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
        Me.Intervalo.Location = New System.Drawing.Point(0, 7)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 0
        '
        'FrmITesoreria
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(741, 426)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Name = "FrmITesoreria"
        Me.Text = "Informes de Tesoreria"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.GBInforme.ResumeLayout(False)
        CType(Me.RgrTipoCartera.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PostFechados.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrFecha.ResumeLayout(False)
        Me.GrFecha.PerformLayout()
        CType(Me.SpnDias.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FechaCorte.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FechaCorte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
    Public WithEvents Informe As FworkHgi.HgiInforme
    Friend WithEvents RgrTipoCartera As FworkHgi.HgiRadioGrupo
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Public WithEvents GrupoReporte As FworkHgi.GruposReporte
    Friend WithEvents BtnGenerar As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ExpresadoEn As FworkHgi.HgiCombo
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents PostFechados As FworkHgi.HgiCombo
    Friend WithEvents GrFecha As System.Windows.Forms.GroupBox
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SpnDias As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents FechaCorte As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Friend WithEvents ChkFiltro1 As FworkHgi.HgiCheck
End Class
