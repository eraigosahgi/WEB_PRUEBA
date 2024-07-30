<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmICartera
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
        Dim DxPopupMenu1 As DevExpress.Utils.Menu.DXPopupMenu = New DevExpress.Utils.Menu.DXPopupMenu()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmICartera))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiImprimir = New FworkHgi.HgiImprimir()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.GBInforme = New System.Windows.Forms.GroupBox()
        Me.Informe = New FworkHgi.HgiInforme()
        Me.RgrTipoCartera = New FworkHgi.HgiRadioGrupo()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GrupoReporte = New FworkHgi.GruposReporte()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ChkDetallePagos = New FworkHgi.HgiCheck()
        Me.TxtNumActa = New FworkHgi.HgiText()
        Me.lblNumActa = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.SpnDiasF = New DevExpress.XtraEditors.SpinEdit()
        Me.LblDias = New DevExpress.XtraEditors.LabelControl()
        Me.LblColumna1 = New FworkHgi.HgiLabel()
        Me.SpnDiasI = New DevExpress.XtraEditors.SpinEdit()
        Me.CboColumna1 = New FworkHgi.HgiCombo()
        Me.ChkFiltro4 = New FworkHgi.HgiCheck()
        Me.ChkFiltro3 = New FworkHgi.HgiCheck()
        Me.ChkFiltro2 = New FworkHgi.HgiCheck()
        Me.ChkFiltro1 = New FworkHgi.HgiCheck()
        Me.ExpresadoEn = New FworkHgi.HgiCombo()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.CboPostFechados1 = New FworkHgi.HgiCombo()
        Me.LblExpresado = New FworkHgi.HgiLabel()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GBInforme.SuspendLayout()
        CType(Me.RgrTipoCartera.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.ChkDetallePagos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNumActa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnDiasF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnDiasI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboPostFechados1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelPpal.Controls.Add(Me.HgiImprimir)
        Me.PanelPpal.Controls.Add(Me.Intervalo)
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
        Me.PanelPpal.Size = New System.Drawing.Size(720, 380)
        Me.PanelPpal.TabIndex = 3
        '
        'HgiImprimir
        '
        DxPopupMenu1.AllowToolbarTransparency = False
        DxPopupMenu1.BeginGroup = False
        DxPopupMenu1.Caption = ""
        DxPopupMenu1.ContextOwnerControl = Nothing
        DxPopupMenu1.Enabled = True
        DxPopupMenu1.IsDesignTimeMenu = False
        DxPopupMenu1.IsRightToLeft = False
        DxPopupMenu1.Owner = Nothing
        DxPopupMenu1.OwnerPopup = Nothing
        DxPopupMenu1.Priority = DevExpress.Utils.Menu.DXMenuItemPriority.Normal
        DxPopupMenu1.Shortcut = System.Windows.Forms.Shortcut.None
        DxPopupMenu1.ShowCaption = False
        DxPopupMenu1.ShowItemToolTips = Nothing
        DxPopupMenu1.SuperTip = Nothing
        DxPopupMenu1.SvgImage = Nothing
        DxPopupMenu1.Tag = Nothing
        DxPopupMenu1.ToolbarHideDistance = -1
        DxPopupMenu1.ToolbarRowCount = 2
        DxPopupMenu1.Visible = True
        Me.HgiImprimir.ImageOptions.Image = CType(resources.GetObject("HgiImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.HgiImprimir.Location = New System.Drawing.Point(605, 331)
        Me.HgiImprimir.Name = "HgiImprimir"
        Me.HgiImprimir.Size = New System.Drawing.Size(106, 32)
        Me.HgiImprimir.TabIndex = 8
        Me.HgiImprimir.Text = "Generar"
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(6, 277)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 4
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
        Me.Informe.Size = New System.Drawing.Size(502, 68)
        Me.Informe.TabIndex = 0
        '
        'RgrTipoCartera
        '
        Me.RgrTipoCartera.DeshabilitaM = True
        Me.RgrTipoCartera.EditValue = "CxC"
        Me.RgrTipoCartera.Location = New System.Drawing.Point(521, 11)
        Me.RgrTipoCartera.Name = "RgrTipoCartera"
        Me.RgrTipoCartera.P_Edicion = 1
        Me.RgrTipoCartera.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrTipoCartera.Properties.Appearance.Options.UseBackColor = True
        Me.RgrTipoCartera.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem("CxC", "CxC"), New DevExpress.XtraEditors.Controls.RadioGroupItem("CxP", "CxP"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Ambos", "Ambos")})
        Me.RgrTipoCartera.Size = New System.Drawing.Size(173, 22)
        Me.RgrTipoCartera.TabIndex = 1
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GrupoReporte)
        Me.GroupBox2.Location = New System.Drawing.Point(10, 95)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(700, 176)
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
        Me.GrupoReporte.Size = New System.Drawing.Size(694, 156)
        Me.GrupoReporte.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ChkDetallePagos)
        Me.GroupBox1.Controls.Add(Me.TxtNumActa)
        Me.GroupBox1.Controls.Add(Me.lblNumActa)
        Me.GroupBox1.Controls.Add(Me.HgiLabel1)
        Me.GroupBox1.Controls.Add(Me.SpnDiasF)
        Me.GroupBox1.Controls.Add(Me.LblDias)
        Me.GroupBox1.Controls.Add(Me.LblColumna1)
        Me.GroupBox1.Controls.Add(Me.SpnDiasI)
        Me.GroupBox1.Controls.Add(Me.CboColumna1)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro4)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro3)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro2)
        Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
        Me.GroupBox1.Controls.Add(Me.ExpresadoEn)
        Me.GroupBox1.Controls.Add(Me.HgiLabel4)
        Me.GroupBox1.Controls.Add(Me.CboPostFechados1)
        Me.GroupBox1.Controls.Add(Me.LblExpresado)
        Me.GroupBox1.Location = New System.Drawing.Point(188, 274)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(410, 90)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Opciones"
        '
        'ChkDetallePagos
        '
        Me.ChkDetallePagos.DeshabilitaM = True
        Me.ChkDetallePagos.Location = New System.Drawing.Point(292, 16)
        Me.ChkDetallePagos.Name = "ChkDetallePagos"
        Me.ChkDetallePagos.P_Edicion = 1
        Me.ChkDetallePagos.Properties.AutoHeight = False
        Me.ChkDetallePagos.Properties.AutoWidth = True
        Me.ChkDetallePagos.Properties.Caption = "Detalle Pagos"
        Me.ChkDetallePagos.Size = New System.Drawing.Size(87, 19)
        ToolTipTitleItem1.Text = "Muestra la informacion del campo Detalle de los pagos"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Se debe tener activo el filtro pagos"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkDetallePagos.SuperTip = SuperToolTip1
        Me.ChkDetallePagos.TabIndex = 17
        Me.ChkDetallePagos.Visible = False
        '
        'TxtNumActa
        '
        Me.TxtNumActa.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtNumActa.EditValue = "0"
        Me.TxtNumActa.EnterMoveNextControl = True
        Me.TxtNumActa.Location = New System.Drawing.Point(326, 64)
        Me.TxtNumActa.Name = "TxtNumActa"
        Me.TxtNumActa.P_Defecto = CType(0, Byte)
        Me.TxtNumActa.P_Edicion = 1
        Me.TxtNumActa.P_HgiNavegar = Nothing
        Me.TxtNumActa.P_Muestra = True
        Me.TxtNumActa.P_Tabla = ""
        Me.TxtNumActa.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtNumActa.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtNumActa.Properties.Appearance.Options.UseBackColor = True
        Me.TxtNumActa.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNumActa.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtNumActa.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtNumActa.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtNumActa.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtNumActa.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtNumActa.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtNumActa.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtNumActa.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtNumActa.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtNumActa.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtNumActa.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtNumActa.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtNumActa.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtNumActa.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtNumActa.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtNumActa.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtNumActa.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtNumActa.Properties.Mask.EditMask = "d"
        Me.TxtNumActa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtNumActa.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtNumActa.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtNumActa.Size = New System.Drawing.Size(62, 20)
        Me.TxtNumActa.TabIndex = 16
        Me.TxtNumActa.TipoDato = FworkHgi.HgiText.TipoDatos.NumSf
        Me.TxtNumActa.Visible = False
        '
        'lblNumActa
        '
        Me.lblNumActa.Location = New System.Drawing.Point(254, 65)
        Me.lblNumActa.MinimumSize = New System.Drawing.Size(0, 20)
        Me.lblNumActa.Name = "lblNumActa"
        Me.lblNumActa.P_Defecto = CType(0, Byte)
        Me.lblNumActa.P_Edicion = 1
        Me.lblNumActa.Size = New System.Drawing.Size(66, 20)
        Me.lblNumActa.TabIndex = 15
        Me.lblNumActa.Text = "Acta Número:"
        Me.lblNumActa.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.lblNumActa.Visible = False
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(85, 61)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(4, 20)
        Me.HgiLabel1.TabIndex = 14
        Me.HgiLabel1.Text = "-"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'SpnDiasF
        '
        Me.SpnDiasF.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnDiasF.EnterMoveNextControl = True
        Me.SpnDiasF.Location = New System.Drawing.Point(94, 59)
        Me.SpnDiasF.Name = "SpnDiasF"
        Me.SpnDiasF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SpnDiasF.Properties.Appearance.Options.UseFont = True
        Me.SpnDiasF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnDiasF.Properties.Mask.EditMask = "d"
        Me.SpnDiasF.Size = New System.Drawing.Size(47, 22)
        ToolTipItem2.Text = "Muestra la cartera Vencida a n Dias" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "0- todos"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.SpnDiasF.SuperTip = SuperToolTip2
        Me.SpnDiasF.TabIndex = 13
        '
        'LblDias
        '
        Me.LblDias.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDias.Appearance.Options.UseFont = True
        Me.LblDias.Location = New System.Drawing.Point(7, 65)
        Me.LblDias.Name = "LblDias"
        Me.LblDias.Size = New System.Drawing.Size(24, 16)
        Me.LblDias.TabIndex = 7
        Me.LblDias.Text = "Dias"
        '
        'LblColumna1
        '
        Me.LblColumna1.Location = New System.Drawing.Point(295, 37)
        Me.LblColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna1.Name = "LblColumna1"
        Me.LblColumna1.P_Defecto = CType(0, Byte)
        Me.LblColumna1.P_Edicion = 1
        Me.LblColumna1.Size = New System.Drawing.Size(24, 20)
        Me.LblColumna1.TabIndex = 11
        Me.LblColumna1.Text = "Col 7"
        Me.LblColumna1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblColumna1.Visible = False
        '
        'SpnDiasI
        '
        Me.SpnDiasI.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnDiasI.EnterMoveNextControl = True
        Me.SpnDiasI.Location = New System.Drawing.Point(36, 59)
        Me.SpnDiasI.Name = "SpnDiasI"
        Me.SpnDiasI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SpnDiasI.Properties.Appearance.Options.UseFont = True
        Me.SpnDiasI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnDiasI.Properties.Mask.EditMask = "d"
        Me.SpnDiasI.Size = New System.Drawing.Size(47, 22)
        ToolTipItem3.Text = "Muestra la cartera Vencida a n Dias" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "0- todos"
        SuperToolTip3.Items.Add(ToolTipItem3)
        Me.SpnDiasI.SuperTip = SuperToolTip3
        Me.SpnDiasI.TabIndex = 6
        '
        'CboColumna1
        '
        Me.CboColumna1.EditValue = ""
        Me.CboColumna1.EnterMoveNextControl = True
        Me.CboColumna1.Location = New System.Drawing.Point(331, 39)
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
        Me.CboColumna1.Properties.Items.AddRange(New Object() {"Vence", "Doc Ref", "Pedido", "Referencia", "Referencia1", "Referencia2", "Referencia3"})
        Me.CboColumna1.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna1.TabIndex = 12
        Me.CboColumna1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboColumna1.Visible = False
        '
        'ChkFiltro4
        '
        Me.ChkFiltro4.DeshabilitaM = True
        Me.ChkFiltro4.Location = New System.Drawing.Point(170, 67)
        Me.ChkFiltro4.Name = "ChkFiltro4"
        Me.ChkFiltro4.P_Edicion = 1
        Me.ChkFiltro4.Properties.AutoHeight = False
        Me.ChkFiltro4.Properties.AutoWidth = True
        Me.ChkFiltro4.Properties.Caption = "Filtro4"
        Me.ChkFiltro4.Size = New System.Drawing.Size(52, 19)
        Me.ChkFiltro4.TabIndex = 10
        Me.ChkFiltro4.Visible = False
        '
        'ChkFiltro3
        '
        Me.ChkFiltro3.DeshabilitaM = True
        Me.ChkFiltro3.Location = New System.Drawing.Point(170, 49)
        Me.ChkFiltro3.Name = "ChkFiltro3"
        Me.ChkFiltro3.P_Edicion = 1
        Me.ChkFiltro3.Properties.AutoHeight = False
        Me.ChkFiltro3.Properties.AutoWidth = True
        Me.ChkFiltro3.Properties.Caption = "Sobre Cupo"
        Me.ChkFiltro3.Size = New System.Drawing.Size(78, 19)
        Me.ChkFiltro3.TabIndex = 9
        Me.ChkFiltro3.Visible = False
        '
        'ChkFiltro2
        '
        Me.ChkFiltro2.DeshabilitaM = True
        Me.ChkFiltro2.Location = New System.Drawing.Point(170, 32)
        Me.ChkFiltro2.Name = "ChkFiltro2"
        Me.ChkFiltro2.P_Edicion = 1
        Me.ChkFiltro2.Properties.AutoHeight = False
        Me.ChkFiltro2.Properties.AutoWidth = True
        Me.ChkFiltro2.Properties.Caption = "Saldos En Cero"
        Me.ChkFiltro2.Size = New System.Drawing.Size(94, 19)
        Me.ChkFiltro2.TabIndex = 8
        Me.ChkFiltro2.Visible = False
        '
        'ChkFiltro1
        '
        Me.ChkFiltro1.DeshabilitaM = True
        Me.ChkFiltro1.Location = New System.Drawing.Point(170, 16)
        Me.ChkFiltro1.Name = "ChkFiltro1"
        Me.ChkFiltro1.P_Edicion = 1
        Me.ChkFiltro1.Properties.AutoHeight = False
        Me.ChkFiltro1.Properties.AutoWidth = True
        Me.ChkFiltro1.Properties.Caption = "Solo Fecha Corte"
        Me.ChkFiltro1.Size = New System.Drawing.Size(104, 19)
        Me.ChkFiltro1.TabIndex = 7
        Me.ChkFiltro1.Visible = False
        '
        'ExpresadoEn
        '
        Me.ExpresadoEn.EditValue = "Pesos"
        Me.ExpresadoEn.EnterMoveNextControl = True
        Me.ExpresadoEn.Location = New System.Drawing.Point(9, 36)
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
        Me.ExpresadoEn.Size = New System.Drawing.Size(73, 20)
        Me.ExpresadoEn.TabIndex = 6
        Me.ExpresadoEn.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(92, 15)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(65, 20)
        Me.HgiLabel4.TabIndex = 3
        Me.HgiLabel4.Text = "Postfechados"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboPostFechados1
        '
        Me.CboPostFechados1.EditValue = "Incluye"
        Me.CboPostFechados1.EnterMoveNextControl = True
        Me.CboPostFechados1.Location = New System.Drawing.Point(95, 36)
        Me.CboPostFechados1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboPostFechados1.Name = "CboPostFechados1"
        Me.CboPostFechados1.P_Defecto = CType(0, Byte)
        Me.CboPostFechados1.P_Edicion = 1
        Me.CboPostFechados1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboPostFechados1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPostFechados1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboPostFechados1.Properties.Appearance.Options.UseBackColor = True
        Me.CboPostFechados1.Properties.Appearance.Options.UseFont = True
        Me.CboPostFechados1.Properties.Appearance.Options.UseForeColor = True
        Me.CboPostFechados1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboPostFechados1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboPostFechados1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboPostFechados1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboPostFechados1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboPostFechados1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboPostFechados1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboPostFechados1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboPostFechados1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboPostFechados1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboPostFechados1.Properties.Items.AddRange(New Object() {"Incluye", "No Incluye", "Solo PostF"})
        Me.CboPostFechados1.Size = New System.Drawing.Size(70, 20)
        Me.CboPostFechados1.TabIndex = 5
        Me.CboPostFechados1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LblExpresado
        '
        Me.LblExpresado.Location = New System.Drawing.Point(6, 15)
        Me.LblExpresado.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblExpresado.Name = "LblExpresado"
        Me.LblExpresado.P_Defecto = CType(0, Byte)
        Me.LblExpresado.P_Edicion = 1
        Me.LblExpresado.Size = New System.Drawing.Size(66, 20)
        Me.LblExpresado.TabIndex = 2
        Me.LblExpresado.Text = "Expresado en"
        Me.LblExpresado.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'FrmICartera
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(734, 426)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Name = "FrmICartera"
        Me.Tag = "ICartera"
        Me.Text = "Informes de Cartera"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.GBInforme.ResumeLayout(False)
        CType(Me.RgrTipoCartera.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.ChkDetallePagos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNumActa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnDiasF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnDiasI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboPostFechados1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
	Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
	Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents SpnDiasF As DevExpress.XtraEditors.SpinEdit
	Friend WithEvents LblDias As DevExpress.XtraEditors.LabelControl
	Friend WithEvents LblColumna1 As FworkHgi.HgiLabel
	Friend WithEvents SpnDiasI As DevExpress.XtraEditors.SpinEdit
	Public WithEvents CboColumna1 As FworkHgi.HgiCombo
	Public WithEvents ChkFiltro4 As FworkHgi.HgiCheck
	Public WithEvents ChkFiltro3 As FworkHgi.HgiCheck
	Public WithEvents ChkFiltro2 As FworkHgi.HgiCheck
	Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
	Friend WithEvents ExpresadoEn As FworkHgi.HgiCombo
	Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
	Friend WithEvents CboPostFechados1 As FworkHgi.HgiCombo
	Friend WithEvents LblExpresado As FworkHgi.HgiLabel
    Friend WithEvents lblNumActa As FworkHgi.HgiLabel
    Friend WithEvents TxtNumActa As FworkHgi.HgiText
    Public WithEvents ChkDetallePagos As FworkHgi.HgiCheck
    Friend WithEvents HgiImprimir As FworkHgi.HgiImprimir
End Class
