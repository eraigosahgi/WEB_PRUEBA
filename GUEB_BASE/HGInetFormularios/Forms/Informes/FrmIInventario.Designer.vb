<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIInventario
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
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem3 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Intervalo1 = New FworkHgi.IntervaloReporte()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.LblDocumento = New FworkHgi.HgiLabel()
        Me.TxtDocumento = New FworkHgi.HgiText()
        Me.TblTabla = New FworkHgi.HgiComboTabla()
        Me.GBInforme = New System.Windows.Forms.GroupBox()
        Me.RgTipo2 = New FworkHgi.HgiRadioGrupo()
        Me.RgTipo1 = New FworkHgi.HgiRadioGrupo()
        Me.Informe = New FworkHgi.HgiInforme()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GrupoReporte = New FworkHgi.GruposReporte()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CboColumna4 = New FworkHgi.HgiCombo()
        Me.ChkFiltro4 = New FworkHgi.HgiCheck()
        Me.LblCombo3 = New FworkHgi.HgiLabel()
        Me.CboColumna3 = New FworkHgi.HgiCombo()
        Me.ChkFiltro3 = New FworkHgi.HgiCheck()
        Me.LblCombo2 = New FworkHgi.HgiLabel()
        Me.CboColumna2 = New FworkHgi.HgiCombo()
        Me.ChkFiltro2 = New FworkHgi.HgiCheck()
        Me.TxtTexto1 = New FworkHgi.HgiText()
        Me.LblTexto1 = New FworkHgi.HgiLabel()
        Me.LblColumna1 = New FworkHgi.HgiLabel()
        Me.CboColumna1 = New FworkHgi.HgiCombo()
        Me.ChkFiltro1 = New FworkHgi.HgiCheck()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.ExpresadoEn = New FworkHgi.HgiCombo()
        Me.CmdImprimir = New System.Windows.Forms.Button()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GBInforme.SuspendLayout()
        CType(Me.RgTipo2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RgTipo1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.CboColumna4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelPpal.Controls.Add(Me.Intervalo1)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
        Me.PanelPpal.Controls.Add(Me.GBInforme)
        Me.PanelPpal.Controls.Add(Me.GroupBox2)
        Me.PanelPpal.Controls.Add(Me.GroupBox1)
        Me.PanelPpal.Controls.Add(Me.CmdImprimir)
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
        Me.PanelPpal.Size = New System.Drawing.Size(720, 439)
        Me.PanelPpal.TabIndex = 3
        '
        'Intervalo1
        '
        Me.Intervalo1.Location = New System.Drawing.Point(19, 275)
        Me.Intervalo1.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo1.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo1.MuestraHora = False
        Me.Intervalo1.Name = "Intervalo1"
        Me.Intervalo1.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo1.TabIndex = 64
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.LblDocumento)
        Me.HgiGroup1.Controls.Add(Me.TxtDocumento)
        Me.HgiGroup1.Controls.Add(Me.TblTabla)
        Me.HgiGroup1.Location = New System.Drawing.Point(9, 374)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = 1
        Me.HgiGroup1.Size = New System.Drawing.Size(567, 60)
        Me.HgiGroup1.TabIndex = 63
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Por Documento"
        Me.HgiGroup1.Visible = False
        '
        'LblDocumento
        '
        Me.LblDocumento.Location = New System.Drawing.Point(10, 42)
        Me.LblDocumento.Name = "LblDocumento"
        Me.LblDocumento.P_Defecto = CType(0, Byte)
        Me.LblDocumento.P_Edicion = 1
        Me.LblDocumento.Size = New System.Drawing.Size(54, 13)
        Me.LblDocumento.TabIndex = 64
        Me.LblDocumento.Text = "Documento"
        Me.LblDocumento.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDocumento
        '
        Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDocumento.EnterMoveNextControl = True
        Me.TxtDocumento.Location = New System.Drawing.Point(78, 37)
        Me.TxtDocumento.Name = "TxtDocumento"
        Me.TxtDocumento.P_Defecto = CType(0, Byte)
        Me.TxtDocumento.P_Edicion = 1
        Me.TxtDocumento.P_HgiNavegar = Nothing
        Me.TxtDocumento.P_Muestra = False
        Me.TxtDocumento.P_Tabla = ""
        Me.TxtDocumento.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDocumento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumento.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDocumento.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDocumento.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDocumento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumento.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDocumento.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDocumento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocumento.Properties.ValidateOnEnterKey = True
        Me.TxtDocumento.Size = New System.Drawing.Size(66, 20)
        Me.TxtDocumento.TabIndex = 63
        Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblTabla
        '
        Me.TblTabla._EsConsulta = False
        Me.TblTabla._EsGrid = False
        Me.TblTabla._EsPersonaliza = False
        Me.TblTabla._EsTactil = False
        Me.TblTabla.BackColor = System.Drawing.Color.Transparent
        Me.TblTabla.CampoClave1 = Nothing
        Me.TblTabla.CampoDes = Nothing
        Me.TblTabla.Location = New System.Drawing.Point(6, 15)
        Me.TblTabla.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTabla.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTabla.Name = "TblTabla"
        Me.TblTabla.P_Edicion = 1
        Me.TblTabla.P_STT = Nothing
        Me.TblTabla.P_Tooltip = Nothing
        Me.TblTabla.PReadOnly = False
        Me.TblTabla.Size = New System.Drawing.Size(424, 20)
        Me.TblTabla.TabIndex = 62
        Me.TblTabla.Tabla = "TblTransacciones"
        Me.TblTabla.titulo = "Transaccion"
        '
        'GBInforme
        '
        Me.GBInforme.Controls.Add(Me.RgTipo2)
        Me.GBInforme.Controls.Add(Me.RgTipo1)
        Me.GBInforme.Controls.Add(Me.Informe)
        Me.GBInforme.Location = New System.Drawing.Point(10, 3)
        Me.GBInforme.Name = "GBInforme"
        Me.GBInforme.Size = New System.Drawing.Size(700, 98)
        Me.GBInforme.TabIndex = 0
        Me.GBInforme.TabStop = False
        Me.GBInforme.Text = "Seleccion del informe"
        '
        'RgTipo2
        '
        Me.RgTipo2.DeshabilitaM = True
        Me.RgTipo2.EditValue = 0
        Me.RgTipo2.Location = New System.Drawing.Point(617, 11)
        Me.RgTipo2.Name = "RgTipo2"
        Me.RgTipo2.P_Edicion = 1
        Me.RgTipo2.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgTipo2.Properties.Appearance.Options.UseBackColor = True
        Me.RgTipo2.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Minimo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Máximo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Promedio"), New DevExpress.XtraEditors.Controls.RadioGroupItem(3, "Documento"), New DevExpress.XtraEditors.Controls.RadioGroupItem(4, "Pedido")})
        Me.RgTipo2.Size = New System.Drawing.Size(80, 90)
        ToolTipTitleItem3.Text = "Base de reorden"
        ToolTipItem2.LeftIndent = 6
        ToolTipItem2.Text = "Indica si el reorden lo sugiere por el valor minimo que debe tener el producto en" &
    " existencias, por el Valor Maximo, o por un promedio de consumo"
        SuperToolTip3.Items.Add(ToolTipTitleItem3)
        SuperToolTip3.Items.Add(ToolTipItem2)
        Me.RgTipo2.SuperTip = SuperToolTip3
        Me.RgTipo2.TabIndex = 3
        Me.RgTipo2.Visible = False
        '
        'RgTipo1
        '
        Me.RgTipo1.DeshabilitaM = True
        Me.RgTipo1.EditValue = 0
        Me.RgTipo1.Location = New System.Drawing.Point(515, 11)
        Me.RgTipo1.Name = "RgTipo1"
        Me.RgTipo1.P_Edicion = 1
        Me.RgTipo1.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgTipo1.Properties.Appearance.Options.UseBackColor = True
        Me.RgTipo1.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Bajo el Minimo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Sobre el Máximo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Ambos")})
        Me.RgTipo1.Size = New System.Drawing.Size(102, 76)
        ToolTipTitleItem1.Text = "Tipo"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        Me.RgTipo1.SuperTip = SuperToolTip1
        Me.RgTipo1.TabIndex = 2
        Me.RgTipo1.Visible = False
        '
        'Informe
        '
        Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Informe.Location = New System.Drawing.Point(6, 12)
        Me.Informe.Name = "Informe"
        Me.Informe.P_Funcion = CType(0, Byte)
        Me.Informe.Size = New System.Drawing.Size(500, 68)
        Me.Informe.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GrupoReporte)
        Me.GroupBox2.Location = New System.Drawing.Point(10, 102)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(700, 173)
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
        Me.GrupoReporte.Size = New System.Drawing.Size(694, 153)
        Me.GrupoReporte.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.CboColumna4)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro4)
        Me.GroupBox1.Controls.Add(Me.LblCombo3)
        Me.GroupBox1.Controls.Add(Me.CboColumna3)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro3)
        Me.GroupBox1.Controls.Add(Me.LblCombo2)
        Me.GroupBox1.Controls.Add(Me.CboColumna2)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro2)
        Me.GroupBox1.Controls.Add(Me.TxtTexto1)
        Me.GroupBox1.Controls.Add(Me.LblTexto1)
        Me.GroupBox1.Controls.Add(Me.LblColumna1)
        Me.GroupBox1.Controls.Add(Me.CboColumna1)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
        Me.GroupBox1.Controls.Add(Me.HgiLabel1)
        Me.GroupBox1.Controls.Add(Me.ExpresadoEn)
        Me.GroupBox1.Location = New System.Drawing.Point(203, 278)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(398, 99)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Opciones"
        '
        'CboColumna4
        '
        Me.CboColumna4.EditValue = "Descripcion"
        Me.CboColumna4.EnterMoveNextControl = True
        Me.CboColumna4.Location = New System.Drawing.Point(93, 75)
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
        Me.CboColumna4.Properties.Items.AddRange(New Object() {"Descripcion", "Ean"})
        Me.CboColumna4.Size = New System.Drawing.Size(78, 20)
        Me.CboColumna4.TabIndex = 17
        Me.CboColumna4.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna4.Visible = False
        '
        'ChkFiltro4
        '
        Me.ChkFiltro4.DeshabilitaM = True
        Me.ChkFiltro4.Location = New System.Drawing.Point(91, 60)
        Me.ChkFiltro4.Name = "ChkFiltro4"
        Me.ChkFiltro4.P_Edicion = 1
        Me.ChkFiltro4.Properties.AutoHeight = False
        Me.ChkFiltro4.Properties.AutoWidth = True
        Me.ChkFiltro4.Properties.Caption = "Filtro 4"
        Me.ChkFiltro4.Size = New System.Drawing.Size(55, 15)
        Me.ChkFiltro4.TabIndex = 15
        Me.ChkFiltro4.Visible = False
        '
        'LblCombo3
        '
        Me.LblCombo3.Location = New System.Drawing.Point(188, 53)
        Me.LblCombo3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblCombo3.Name = "LblCombo3"
        Me.LblCombo3.P_Defecto = CType(0, Byte)
        Me.LblCombo3.P_Edicion = 1
        Me.LblCombo3.Size = New System.Drawing.Size(24, 20)
        Me.LblCombo3.TabIndex = 13
        Me.LblCombo3.Text = "Col 6"
        Me.LblCombo3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblCombo3.Visible = False
        '
        'CboColumna3
        '
        Me.CboColumna3.EditValue = "Descripcion"
        Me.CboColumna3.EnterMoveNextControl = True
        Me.CboColumna3.Location = New System.Drawing.Point(225, 55)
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
        Me.CboColumna3.Properties.Items.AddRange(New Object() {"Descripcion", "Ean"})
        Me.CboColumna3.Size = New System.Drawing.Size(78, 20)
        Me.CboColumna3.TabIndex = 14
        Me.CboColumna3.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna3.Visible = False
        '
        'ChkFiltro3
        '
        Me.ChkFiltro3.DeshabilitaM = True
        Me.ChkFiltro3.Location = New System.Drawing.Point(91, 45)
        Me.ChkFiltro3.Name = "ChkFiltro3"
        Me.ChkFiltro3.P_Edicion = 1
        Me.ChkFiltro3.Properties.AutoHeight = False
        Me.ChkFiltro3.Properties.AutoWidth = True
        Me.ChkFiltro3.Properties.Caption = "Filtro 3"
        Me.ChkFiltro3.Size = New System.Drawing.Size(55, 15)
        Me.ChkFiltro3.TabIndex = 12
        Me.ChkFiltro3.Visible = False
        '
        'LblCombo2
        '
        Me.LblCombo2.Location = New System.Drawing.Point(188, 31)
        Me.LblCombo2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblCombo2.Name = "LblCombo2"
        Me.LblCombo2.P_Defecto = CType(0, Byte)
        Me.LblCombo2.P_Edicion = 1
        Me.LblCombo2.Size = New System.Drawing.Size(24, 20)
        Me.LblCombo2.TabIndex = 10
        Me.LblCombo2.Text = "Col 5"
        Me.LblCombo2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblCombo2.Visible = False
        '
        'CboColumna2
        '
        Me.CboColumna2.EditValue = "Descripcion"
        Me.CboColumna2.EnterMoveNextControl = True
        Me.CboColumna2.Location = New System.Drawing.Point(225, 33)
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
        Me.CboColumna2.Properties.Items.AddRange(New Object() {"Descripcion", "Ean"})
        Me.CboColumna2.Size = New System.Drawing.Size(78, 20)
        Me.CboColumna2.TabIndex = 11
        Me.CboColumna2.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna2.Visible = False
        '
        'ChkFiltro2
        '
        Me.ChkFiltro2.DeshabilitaM = True
        Me.ChkFiltro2.Location = New System.Drawing.Point(91, 30)
        Me.ChkFiltro2.Name = "ChkFiltro2"
        Me.ChkFiltro2.P_Edicion = 1
        Me.ChkFiltro2.Properties.AutoHeight = False
        Me.ChkFiltro2.Properties.AutoWidth = True
        Me.ChkFiltro2.Properties.Caption = "Filtro 2"
        Me.ChkFiltro2.Size = New System.Drawing.Size(55, 15)
        Me.ChkFiltro2.TabIndex = 9
        Me.ChkFiltro2.Visible = False
        '
        'TxtTexto1
        '
        Me.TxtTexto1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTexto1.EditValue = "3"
        Me.TxtTexto1.EnterMoveNextControl = True
        Me.TxtTexto1.Location = New System.Drawing.Point(312, 28)
        Me.TxtTexto1.Name = "TxtTexto1"
        Me.TxtTexto1.P_Defecto = CType(0, Byte)
        Me.TxtTexto1.P_Edicion = 1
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
        Me.LblTexto1.Location = New System.Drawing.Point(309, 7)
        Me.LblTexto1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTexto1.Name = "LblTexto1"
        Me.LblTexto1.P_Defecto = CType(0, Byte)
        Me.LblTexto1.P_Edicion = 1
        Me.LblTexto1.Size = New System.Drawing.Size(42, 20)
        Me.LblTexto1.TabIndex = 7
        Me.LblTexto1.Text = "Campo 1"
        Me.LblTexto1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblTexto1.Visible = False
        '
        'LblColumna1
        '
        Me.LblColumna1.Location = New System.Drawing.Point(188, 11)
        Me.LblColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna1.Name = "LblColumna1"
        Me.LblColumna1.P_Defecto = CType(0, Byte)
        Me.LblColumna1.P_Edicion = 1
        Me.LblColumna1.Size = New System.Drawing.Size(24, 20)
        Me.LblColumna1.TabIndex = 5
        Me.LblColumna1.Text = "Col 3"
        Me.LblColumna1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblColumna1.Visible = False
        '
        'CboColumna1
        '
        Me.CboColumna1.EditValue = "Descripcion"
        Me.CboColumna1.EnterMoveNextControl = True
        Me.CboColumna1.Location = New System.Drawing.Point(225, 11)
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
        Me.CboColumna1.Properties.Items.AddRange(New Object() {"Descripcion", "Ean"})
        Me.CboColumna1.Size = New System.Drawing.Size(78, 20)
        Me.CboColumna1.TabIndex = 6
        Me.CboColumna1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna1.Visible = False
        '
        'ChkFiltro1
        '
        Me.ChkFiltro1.DeshabilitaM = True
        Me.ChkFiltro1.Location = New System.Drawing.Point(91, 15)
        Me.ChkFiltro1.Name = "ChkFiltro1"
        Me.ChkFiltro1.P_Edicion = 1
        Me.ChkFiltro1.Properties.AutoHeight = False
        Me.ChkFiltro1.Properties.AutoWidth = True
        Me.ChkFiltro1.Properties.Caption = "Filtro 1"
        Me.ChkFiltro1.Size = New System.Drawing.Size(55, 15)
        Me.ChkFiltro1.TabIndex = 4
        Me.ChkFiltro1.Visible = False
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(12, 11)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(66, 20)
        Me.HgiLabel1.TabIndex = 1
        Me.HgiLabel1.Text = "Expresado en"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ExpresadoEn
        '
        Me.ExpresadoEn.EditValue = "Pesos"
        Me.ExpresadoEn.EnterMoveNextControl = True
        Me.ExpresadoEn.Location = New System.Drawing.Point(15, 31)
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
        Me.ExpresadoEn.TabIndex = 2
        Me.ExpresadoEn.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'CmdImprimir
        '
        Me.CmdImprimir.Location = New System.Drawing.Point(604, 328)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.Size = New System.Drawing.Size(106, 32)
        Me.CmdImprimir.TabIndex = 3
        Me.CmdImprimir.Text = "Generar"
        Me.CmdImprimir.UseVisualStyleBackColor = True
        '
        'FrmIInventario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(757, 486)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Name = "FrmIInventario"
        Me.Text = "Informes de Inventarios"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup1.PerformLayout()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GBInforme.ResumeLayout(False)
        CType(Me.RgTipo2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RgTipo1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.CboColumna4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents ExpresadoEn As FworkHgi.HgiCombo
	Friend WithEvents CmdImprimir As System.Windows.Forms.Button
    Friend WithEvents RgTipo1 As FworkHgi.HgiRadioGrupo
    Friend WithEvents LblColumna1 As FworkHgi.HgiLabel
    Friend WithEvents RgTipo2 As FworkHgi.HgiRadioGrupo
    Friend WithEvents LblTexto1 As FworkHgi.HgiLabel
    Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
    Public WithEvents CboColumna1 As FworkHgi.HgiCombo
    Public WithEvents TxtTexto1 As FworkHgi.HgiText
    Public WithEvents ChkFiltro2 As FworkHgi.HgiCheck
    Friend WithEvents LblCombo2 As FworkHgi.HgiLabel
    Public WithEvents CboColumna2 As FworkHgi.HgiCombo
    Public WithEvents ChkFiltro3 As FworkHgi.HgiCheck
    Friend WithEvents LblCombo3 As FworkHgi.HgiLabel
    Public WithEvents CboColumna3 As FworkHgi.HgiCombo
    Public WithEvents ChkFiltro4 As FworkHgi.HgiCheck
    Public WithEvents CboColumna4 As FworkHgi.HgiCombo
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents LblDocumento As FworkHgi.HgiLabel
    Public WithEvents TxtDocumento As FworkHgi.HgiText
	Friend WithEvents TblTabla As FworkHgi.HgiComboTabla
	Friend WithEvents Intervalo1 As FworkHgi.IntervaloReporte
End Class
