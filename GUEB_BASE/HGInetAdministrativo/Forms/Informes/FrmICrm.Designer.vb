<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmICrm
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
        Me.BtnGenerar = New System.Windows.Forms.Button()
        Me.GBInforme = New System.Windows.Forms.GroupBox()
        Me.Informe = New FworkHgi.HgiInforme()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GrupoReporte = New FworkHgi.GruposReporte()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.LblColumna4 = New FworkHgi.HgiLabel()
        Me.CboColumna4 = New FworkHgi.HgiCombo()
        Me.LblColumna3 = New FworkHgi.HgiLabel()
        Me.CboColumna3 = New FworkHgi.HgiCombo()
        Me.TblFiltro2 = New FworkHgi.HgiComboTabla()
        Me.LblColumna2 = New FworkHgi.HgiLabel()
        Me.CboColumna2 = New FworkHgi.HgiCombo()
        Me.TblFiltro1 = New FworkHgi.HgiComboTabla()
        Me.TxtTexto1 = New FworkHgi.HgiText()
        Me.LblTexto1 = New FworkHgi.HgiLabel()
        Me.ChkFiltro1 = New FworkHgi.HgiCheck()
        Me.LblColumna1 = New FworkHgi.HgiLabel()
        Me.CboColumna1 = New FworkHgi.HgiCombo()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.ExpresadoEn1 = New FworkHgi.HgiCombo()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GBInforme.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.CboColumna4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ExpresadoEn1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelPpal.Controls.Add(Me.BtnGenerar)
        Me.PanelPpal.Controls.Add(Me.GBInforme)
        Me.PanelPpal.Controls.Add(Me.GroupBox2)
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
        Me.PanelPpal.Size = New System.Drawing.Size(720, 424)
        Me.PanelPpal.TabIndex = 3
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(13, 267)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 5
        '
        'BtnGenerar
        '
        Me.BtnGenerar.Location = New System.Drawing.Point(604, 327)
        Me.BtnGenerar.Name = "BtnGenerar"
        Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
        Me.BtnGenerar.TabIndex = 4
        Me.BtnGenerar.Text = "Generar"
        Me.BtnGenerar.UseVisualStyleBackColor = True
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
        'Informe
        '
        Me.Informe.Dock = System.Windows.Forms.DockStyle.Top
        Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Informe.Location = New System.Drawing.Point(3, 17)
        Me.Informe.Name = "Informe"
        Me.Informe.P_Funcion = CType(0, Byte)
        Me.Informe.Size = New System.Drawing.Size(694, 67)
        Me.Informe.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GrupoReporte)
        Me.GroupBox2.Location = New System.Drawing.Point(10, 93)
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
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.LblColumna4)
        Me.GroupBox1.Controls.Add(Me.CboColumna4)
        Me.GroupBox1.Controls.Add(Me.TblFiltro2)
        Me.GroupBox1.Controls.Add(Me.LblColumna2)
        Me.GroupBox1.Controls.Add(Me.CboColumna2)
        Me.GroupBox1.Controls.Add(Me.TblFiltro1)
        Me.GroupBox1.Controls.Add(Me.TxtTexto1)
        Me.GroupBox1.Controls.Add(Me.LblTexto1)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
        Me.GroupBox1.Controls.Add(Me.LblColumna1)
        Me.GroupBox1.Controls.Add(Me.CboColumna1)
        Me.GroupBox1.Controls.Add(Me.HgiLabel2)
        Me.GroupBox1.Controls.Add(Me.ExpresadoEn1)
        Me.GroupBox1.Controls.Add(Me.LblColumna3)
        Me.GroupBox1.Controls.Add(Me.CboColumna3)
        Me.GroupBox1.Location = New System.Drawing.Point(197, 266)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(401, 155)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Opciones"
        '
        'LblColumna4
        '
        Me.LblColumna4.Location = New System.Drawing.Point(162, 61)
        Me.LblColumna4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna4.Name = "LblColumna4"
        Me.LblColumna4.P_Defecto = CType(0, Byte)
        Me.LblColumna4.P_Edicion = 1
        Me.LblColumna4.Size = New System.Drawing.Size(37, 20)
        Me.LblColumna4.TabIndex = 22
        Me.LblColumna4.Text = "Cumplio"
        Me.LblColumna4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblColumna4.Visible = False
        '
        'CboColumna4
        '
        Me.CboColumna4.EditValue = "Inicio"
        Me.CboColumna4.EnterMoveNextControl = True
        Me.CboColumna4.Location = New System.Drawing.Point(201, 61)
        Me.CboColumna4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna4.Name = "CboColumna4"
        Me.CboColumna4.P_Defecto = CType(0, Byte)
        Me.CboColumna4.P_Edicion = 1
        Me.CboColumna4.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna4.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna4.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna4.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna4.Properties.Appearance.Options.UseFont = True
        Me.CboColumna4.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna4.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna4.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna4.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna4.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna4.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna4.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna4.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna4.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna4.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna4.Properties.Items.AddRange(New Object() {"Inicio", "Cierre Proyectado", "Cierre"})
        Me.CboColumna4.Size = New System.Drawing.Size(107, 20)
        Me.CboColumna4.TabIndex = 23
        Me.CboColumna4.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna4.Visible = False
        '
        'LblColumna3
        '
        Me.LblColumna3.Location = New System.Drawing.Point(6, 14)
        Me.LblColumna3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna3.Name = "LblColumna3"
        Me.LblColumna3.P_Defecto = CType(0, Byte)
        Me.LblColumna3.P_Edicion = 1
        Me.LblColumna3.Size = New System.Drawing.Size(38, 20)
        Me.LblColumna3.TabIndex = 20
        Me.LblColumna3.Text = "Fecha 1"
        Me.LblColumna3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblColumna3.Visible = False
        '
        'CboColumna3
        '
        Me.CboColumna3.EditValue = "Inicio"
        Me.CboColumna3.EnterMoveNextControl = True
        Me.CboColumna3.Location = New System.Drawing.Point(47, 14)
        Me.CboColumna3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna3.Name = "CboColumna3"
        Me.CboColumna3.P_Defecto = CType(0, Byte)
        Me.CboColumna3.P_Edicion = 1
        Me.CboColumna3.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna3.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna3.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna3.Properties.Appearance.Options.UseFont = True
        Me.CboColumna3.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna3.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna3.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna3.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna3.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna3.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna3.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna3.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna3.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna3.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna3.Properties.Items.AddRange(New Object() {"Inicio", "Cierre Proyectado", "Cierre"})
        Me.CboColumna3.Size = New System.Drawing.Size(107, 20)
        Me.CboColumna3.TabIndex = 21
        Me.CboColumna3.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna3.Visible = False
        '
        'TblFiltro2
        '
        Me.TblFiltro2._EsConsulta = True
        Me.TblFiltro2._EsGrid = False
        Me.TblFiltro2._EsPersonaliza = False
        Me.TblFiltro2._EsTactil = False
        Me.TblFiltro2.BackColor = System.Drawing.Color.Transparent
        Me.TblFiltro2.CampoClave1 = Nothing
        Me.TblFiltro2.CampoDes = Nothing
        Me.TblFiltro2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TblFiltro2.Location = New System.Drawing.Point(14, 118)
        Me.TblFiltro2.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblFiltro2.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblFiltro2.Name = "TblFiltro2"
        Me.TblFiltro2.P_Edicion = 1
        Me.TblFiltro2.P_STT = Nothing
        Me.TblFiltro2.P_Tooltip = Nothing
        Me.TblFiltro2.PReadOnly = False
        Me.TblFiltro2.Size = New System.Drawing.Size(362, 24)
        Me.TblFiltro2.TabIndex = 19
        Me.TblFiltro2.Tabla = ""
        Me.TblFiltro2.titulo = "&Titulo"
        Me.TblFiltro2.Visible = False
        '
        'LblColumna2
        '
        Me.LblColumna2.Location = New System.Drawing.Point(162, 38)
        Me.LblColumna2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna2.Name = "LblColumna2"
        Me.LblColumna2.P_Defecto = CType(0, Byte)
        Me.LblColumna2.P_Edicion = 1
        Me.LblColumna2.Size = New System.Drawing.Size(37, 20)
        Me.LblColumna2.TabIndex = 17
        Me.LblColumna2.Text = "Cumplio"
        Me.LblColumna2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblColumna2.Visible = False
        '
        'CboColumna2
        '
        Me.CboColumna2.EditValue = "Inicio"
        Me.CboColumna2.EnterMoveNextControl = True
        Me.CboColumna2.Location = New System.Drawing.Point(201, 38)
        Me.CboColumna2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna2.Name = "CboColumna2"
        Me.CboColumna2.P_Defecto = CType(0, Byte)
        Me.CboColumna2.P_Edicion = 1
        Me.CboColumna2.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna2.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna2.Properties.Appearance.Options.UseFont = True
        Me.CboColumna2.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna2.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna2.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna2.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna2.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna2.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna2.Properties.Items.AddRange(New Object() {"Inicio", "Cierre Proyectado", "Cierre"})
        Me.CboColumna2.Size = New System.Drawing.Size(107, 20)
        Me.CboColumna2.TabIndex = 18
        Me.CboColumna2.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna2.Visible = False
        '
        'TblFiltro1
        '
        Me.TblFiltro1._EsConsulta = True
        Me.TblFiltro1._EsGrid = False
        Me.TblFiltro1._EsPersonaliza = False
        Me.TblFiltro1._EsTactil = False
        Me.TblFiltro1.BackColor = System.Drawing.Color.Transparent
        Me.TblFiltro1.CampoClave1 = Nothing
        Me.TblFiltro1.CampoDes = Nothing
        Me.TblFiltro1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TblFiltro1.Location = New System.Drawing.Point(14, 95)
        Me.TblFiltro1.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblFiltro1.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblFiltro1.Name = "TblFiltro1"
        Me.TblFiltro1.P_Edicion = 1
        Me.TblFiltro1.P_STT = Nothing
        Me.TblFiltro1.P_Tooltip = Nothing
        Me.TblFiltro1.PReadOnly = False
        Me.TblFiltro1.Size = New System.Drawing.Size(362, 24)
        Me.TblFiltro1.TabIndex = 16
        Me.TblFiltro1.Tabla = "TblTiposEvento"
        Me.TblFiltro1.titulo = "&Tipo"
        Me.TblFiltro1.Visible = False
        '
        'TxtTexto1
        '
        Me.TxtTexto1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTexto1.EditValue = "30"
        Me.TxtTexto1.EnterMoveNextControl = True
        Me.TxtTexto1.Location = New System.Drawing.Point(14, 52)
        Me.TxtTexto1.Name = "TxtTexto1"
        Me.TxtTexto1.P_Defecto = CType(0, Byte)
        Me.TxtTexto1.P_Edicion = 1
        Me.TxtTexto1.P_HgiNavegar = Nothing
        Me.TxtTexto1.P_Muestra = True
        Me.TxtTexto1.P_Tabla = ""
        Me.TxtTexto1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTexto1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTexto1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTexto1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTexto1.Properties.Mask.EditMask = "n"
        Me.TxtTexto1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtTexto1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtTexto1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtTexto1.Size = New System.Drawing.Size(31, 20)
        Me.TxtTexto1.TabIndex = 15
        Me.TxtTexto1.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        Me.TxtTexto1.Visible = False
        '
        'LblTexto1
        '
        Me.LblTexto1.Location = New System.Drawing.Point(14, 31)
        Me.LblTexto1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTexto1.Name = "LblTexto1"
        Me.LblTexto1.P_Defecto = CType(0, Byte)
        Me.LblTexto1.P_Edicion = 1
        Me.LblTexto1.Size = New System.Drawing.Size(42, 20)
        Me.LblTexto1.TabIndex = 14
        Me.LblTexto1.Text = "Campo 1"
        Me.LblTexto1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblTexto1.Visible = False
        '
        'ChkFiltro1
        '
        Me.ChkFiltro1.DeshabilitaM = True
        Me.ChkFiltro1.Location = New System.Drawing.Point(14, 11)
        Me.ChkFiltro1.Name = "ChkFiltro1"
        Me.ChkFiltro1.P_Edicion = 1
        Me.ChkFiltro1.Properties.Caption = "Filtro 1"
        Me.ChkFiltro1.Size = New System.Drawing.Size(93, 19)
        Me.ChkFiltro1.TabIndex = 8
        Me.ChkFiltro1.Visible = False
        '
        'LblColumna1
        '
        Me.LblColumna1.Location = New System.Drawing.Point(162, 12)
        Me.LblColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna1.Name = "LblColumna1"
        Me.LblColumna1.P_Defecto = CType(0, Byte)
        Me.LblColumna1.P_Edicion = 1
        Me.LblColumna1.Size = New System.Drawing.Size(38, 20)
        Me.LblColumna1.TabIndex = 3
        Me.LblColumna1.Text = "Fecha 2"
        Me.LblColumna1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblColumna1.Visible = False
        '
        'CboColumna1
        '
        Me.CboColumna1.EditValue = "Inicio"
        Me.CboColumna1.EnterMoveNextControl = True
        Me.CboColumna1.Location = New System.Drawing.Point(201, 14)
        Me.CboColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna1.Name = "CboColumna1"
        Me.CboColumna1.P_Defecto = CType(0, Byte)
        Me.CboColumna1.P_Edicion = 1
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
        Me.CboColumna1.Properties.Items.AddRange(New Object() {"Inicio", "Cierre Proyectado", "Cierre"})
        Me.CboColumna1.Size = New System.Drawing.Size(107, 20)
        Me.CboColumna1.TabIndex = 4
        Me.CboColumna1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna1.Visible = False
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(320, 10)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(66, 20)
        Me.HgiLabel2.TabIndex = 1
        Me.HgiLabel2.Text = "Expresado en"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ExpresadoEn1
        '
        Me.ExpresadoEn1.EditValue = "Pesos"
        Me.ExpresadoEn1.EnterMoveNextControl = True
        Me.ExpresadoEn1.Location = New System.Drawing.Point(323, 31)
        Me.ExpresadoEn1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.ExpresadoEn1.Name = "ExpresadoEn1"
        Me.ExpresadoEn1.P_Defecto = CType(0, Byte)
        Me.ExpresadoEn1.P_Edicion = 1
        Me.ExpresadoEn1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.ExpresadoEn1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExpresadoEn1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.ExpresadoEn1.Properties.Appearance.Options.UseBackColor = True
        Me.ExpresadoEn1.Properties.Appearance.Options.UseFont = True
        Me.ExpresadoEn1.Properties.Appearance.Options.UseForeColor = True
        Me.ExpresadoEn1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.ExpresadoEn1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.ExpresadoEn1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.ExpresadoEn1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.ExpresadoEn1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.ExpresadoEn1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.ExpresadoEn1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.ExpresadoEn1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.ExpresadoEn1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.ExpresadoEn1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.ExpresadoEn1.Properties.Items.AddRange(New Object() {"Pesos", "Miles", "Millones"})
        Me.ExpresadoEn1.Size = New System.Drawing.Size(70, 20)
        Me.ExpresadoEn1.TabIndex = 2
        Me.ExpresadoEn1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'FrmICrm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(742, 490)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Name = "FrmICrm"
        Me.Text = "Informes Crm"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.GBInforme.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.CboColumna4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ExpresadoEn1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
	Public WithEvents Informe As FworkHgi.HgiInforme
	Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
	Public WithEvents GrupoReporte As FworkHgi.GruposReporte
	Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
	Friend WithEvents LblColumna1 As FworkHgi.HgiLabel
	Public WithEvents CboColumna1 As FworkHgi.HgiCombo
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Friend WithEvents ExpresadoEn1 As FworkHgi.HgiCombo
	Friend WithEvents BtnGenerar As System.Windows.Forms.Button
	Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
	Friend WithEvents TxtTexto1 As FworkHgi.HgiText
	Friend WithEvents LblTexto1 As FworkHgi.HgiLabel
	Friend WithEvents TblFiltro1 As FworkHgi.HgiComboTabla
	Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
	Friend WithEvents LblColumna2 As FworkHgi.HgiLabel
	Public WithEvents CboColumna2 As FworkHgi.HgiCombo
    Friend WithEvents TblFiltro2 As FworkHgi.HgiComboTabla
    Friend WithEvents LblColumna4 As FworkHgi.HgiLabel
    Public WithEvents CboColumna4 As FworkHgi.HgiCombo
    Friend WithEvents LblColumna3 As FworkHgi.HgiLabel
    Public WithEvents CboColumna3 As FworkHgi.HgiCombo
End Class
