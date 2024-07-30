Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPCesantiasAnt

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DxPopupMenu1 As DevExpress.Utils.Menu.DXPopupMenu = New DevExpress.Utils.Menu.DXPopupMenu()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPCesantiasAnt))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiImprimir = New FworkHgi.HgiImprimir()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.TxtAnticipo = New FworkHgi.HgiText()
        Me.lblAnticpo = New FworkHgi.HgiLabel()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.TxtInteresesC = New FworkHgi.HgiText()
        Me.LblIntereses = New FworkHgi.HgiLabel()
        Me.TxtCesantias = New FworkHgi.HgiText()
        Me.LblCesantias = New FworkHgi.HgiLabel()
        Me.TblEmpleado = New FworkHgi.HgiComboTabla()
        Me.CmdLiquidar = New FworkHgi.HgiBoton()
        Me.CmdGrabar = New FworkHgi.HgiBoton()
        Me.DatFechaCorte = New FworkHgi.HgiFecha()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtAnticipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtInteresesC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtCesantias.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaCorte.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaCorte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiImprimir)
        Me.PanelPpal.Controls.Add(Me.CmdCargar)
        Me.PanelPpal.Controls.Add(Me.TxtAnticipo)
        Me.PanelPpal.Controls.Add(Me.lblAnticpo)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.TxtInteresesC)
        Me.PanelPpal.Controls.Add(Me.LblIntereses)
        Me.PanelPpal.Controls.Add(Me.TxtCesantias)
        Me.PanelPpal.Controls.Add(Me.LblCesantias)
        Me.PanelPpal.Controls.Add(Me.TblEmpleado)
        Me.PanelPpal.Controls.Add(Me.CmdLiquidar)
        Me.PanelPpal.Controls.Add(Me.CmdGrabar)
        Me.PanelPpal.Controls.Add(Me.DatFechaCorte)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = Dna2.Forms.Corner.None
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 55)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(506, 287)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiImprimir
        '
        DxPopupMenu1.BeginGroup = False
        DxPopupMenu1.Caption = ""
        DxPopupMenu1.Enabled = True
        DxPopupMenu1.Image = Nothing
        DxPopupMenu1.ImageDisabled = Nothing
        DxPopupMenu1.IsRightToLeft = False
        DxPopupMenu1.LargeImage = Nothing
        DxPopupMenu1.LargeImageDisabled = Nothing
        DxPopupMenu1.OwnerPopup = Nothing
        DxPopupMenu1.Priority = DevExpress.Utils.Menu.DXMenuItemPriority.Normal
        DxPopupMenu1.Shortcut = System.Windows.Forms.Shortcut.None
        DxPopupMenu1.SuperTip = Nothing
        DxPopupMenu1.Tag = Nothing
        DxPopupMenu1.Visible = True
        Me.HgiImprimir.Image = CType(resources.GetObject("HgiImprimir.Image"), System.Drawing.Image)
        Me.HgiImprimir.Location = New System.Drawing.Point(392, 94)
        Me.HgiImprimir.Name = "HgiImprimir"
        Me.HgiImprimir.Size = New System.Drawing.Size(108, 25)
        Me.HgiImprimir.TabIndex = 20
        Me.HgiImprimir.Text = "Imprimir"
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(392, 64)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = CType(1, Byte)
        Me.CmdCargar.Size = New System.Drawing.Size(108, 25)
        ToolTipItem1.Text = "Carga los intereses de las cesantias en la nomina actual"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdCargar.SuperTip = SuperToolTip1
        Me.CmdCargar.TabIndex = 19
        Me.CmdCargar.Text = "Cargar En Nómina"
        '
        'TxtAnticipo
        '
        Me.TxtAnticipo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAnticipo.EditValue = "0"
        Me.TxtAnticipo.EnterMoveNextControl = True
        Me.TxtAnticipo.Location = New System.Drawing.Point(71, 83)
        Me.TxtAnticipo.Name = "TxtAnticipo"
        Me.TxtAnticipo.P_Defecto = CType(0, Byte)
        Me.TxtAnticipo.P_Edicion = CType(1, Byte)
        Me.TxtAnticipo.P_HgiNavegar = Nothing
        Me.TxtAnticipo.P_Muestra = True
        Me.TxtAnticipo.P_Tabla = ""
        Me.TxtAnticipo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAnticipo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAnticipo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAnticipo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAnticipo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAnticipo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAnticipo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAnticipo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAnticipo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAnticipo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAnticipo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAnticipo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAnticipo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAnticipo.Properties.Mask.EditMask = "n"
        Me.TxtAnticipo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtAnticipo.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtAnticipo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtAnticipo.Size = New System.Drawing.Size(83, 20)
        Me.TxtAnticipo.TabIndex = 4
        Me.TxtAnticipo.TipoDato = FworkHgi.HgiText.TipoDatos.ValorDet
        '
        'lblAnticpo
        '
        Me.lblAnticpo.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAnticpo.Location = New System.Drawing.Point(6, 83)
        Me.lblAnticpo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.lblAnticpo.Name = "lblAnticpo"
        Me.lblAnticpo.P_Defecto = CType(0, Byte)
        Me.lblAnticpo.P_Edicion = CType(1, Byte)
        Me.lblAnticpo.Size = New System.Drawing.Size(38, 20)
        Me.lblAnticpo.TabIndex = 18
        Me.lblAnticpo.Text = "Anticipo"
        Me.lblAnticpo.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(6, 111)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(266, 153)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 17
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'TxtInteresesC
        '
        Me.TxtInteresesC.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtInteresesC.EditValue = "0"
        Me.TxtInteresesC.Enabled = False
        Me.TxtInteresesC.EnterMoveNextControl = True
        Me.TxtInteresesC.Location = New System.Drawing.Point(264, 57)
        Me.TxtInteresesC.Name = "TxtInteresesC"
        Me.TxtInteresesC.P_Defecto = CType(0, Byte)
        Me.TxtInteresesC.P_Edicion = CType(1, Byte)
        Me.TxtInteresesC.P_HgiNavegar = Nothing
        Me.TxtInteresesC.P_Muestra = True
        Me.TxtInteresesC.P_Tabla = ""
        Me.TxtInteresesC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtInteresesC.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtInteresesC.Properties.Appearance.Options.UseBackColor = True
        Me.TxtInteresesC.Properties.Appearance.Options.UseForeColor = True
        Me.TxtInteresesC.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtInteresesC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtInteresesC.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtInteresesC.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtInteresesC.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtInteresesC.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtInteresesC.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtInteresesC.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtInteresesC.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtInteresesC.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtInteresesC.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtInteresesC.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtInteresesC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtInteresesC.Properties.Mask.EditMask = "n"
        Me.TxtInteresesC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtInteresesC.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtInteresesC.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtInteresesC.Size = New System.Drawing.Size(88, 20)
        Me.TxtInteresesC.TabIndex = 16
        Me.TxtInteresesC.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblIntereses
        '
        Me.LblIntereses.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblIntereses.Location = New System.Drawing.Point(160, 57)
        Me.LblIntereses.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblIntereses.Name = "LblIntereses"
        Me.LblIntereses.P_Defecto = CType(0, Byte)
        Me.LblIntereses.P_Edicion = CType(1, Byte)
        Me.LblIntereses.Size = New System.Drawing.Size(96, 20)
        Me.LblIntereses.TabIndex = 15
        Me.LblIntereses.Text = "Intereses Cesantias"
        Me.LblIntereses.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtCesantias
        '
        Me.TxtCesantias.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtCesantias.EditValue = "0"
        Me.TxtCesantias.Enabled = False
        Me.TxtCesantias.EnterMoveNextControl = True
        Me.TxtCesantias.Location = New System.Drawing.Point(71, 57)
        Me.TxtCesantias.Name = "TxtCesantias"
        Me.TxtCesantias.P_Defecto = CType(0, Byte)
        Me.TxtCesantias.P_Edicion = CType(1, Byte)
        Me.TxtCesantias.P_HgiNavegar = Nothing
        Me.TxtCesantias.P_Muestra = True
        Me.TxtCesantias.P_Tabla = ""
        Me.TxtCesantias.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtCesantias.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCesantias.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCesantias.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCesantias.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCesantias.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtCesantias.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtCesantias.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtCesantias.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtCesantias.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtCesantias.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtCesantias.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtCesantias.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtCesantias.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtCesantias.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtCesantias.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtCesantias.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtCesantias.Properties.Mask.EditMask = "n"
        Me.TxtCesantias.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtCesantias.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtCesantias.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtCesantias.Size = New System.Drawing.Size(83, 20)
        Me.TxtCesantias.TabIndex = 14
        Me.TxtCesantias.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblCesantias
        '
        Me.LblCesantias.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCesantias.Location = New System.Drawing.Point(5, 57)
        Me.LblCesantias.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblCesantias.Name = "LblCesantias"
        Me.LblCesantias.P_Defecto = CType(0, Byte)
        Me.LblCesantias.P_Edicion = CType(1, Byte)
        Me.LblCesantias.Size = New System.Drawing.Size(47, 20)
        Me.LblCesantias.TabIndex = 13
        Me.LblCesantias.Text = "Cesantias"
        Me.LblCesantias.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblEmpleado
        '
        Me.TblEmpleado._EsConsulta = False
        Me.TblEmpleado._EsGrid = False
        Me.TblEmpleado._EsPersonaliza = False
        Me.TblEmpleado._EsTactil = False
        Me.TblEmpleado.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleado.CampoClave1 = Nothing
        Me.TblEmpleado.CampoDes = Nothing
        Me.TblEmpleado.Location = New System.Drawing.Point(4, 5)
        Me.TblEmpleado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleado.Name = "TblEmpleado"
        Me.TblEmpleado.P_Edicion = CType(1, Byte)
        Me.TblEmpleado.P_STT = Nothing
        Me.TblEmpleado.P_Tooltip = Nothing
        Me.TblEmpleado.PReadOnly = False
        Me.TblEmpleado.Size = New System.Drawing.Size(328, 20)
        Me.TblEmpleado.TabIndex = 1
        Me.TblEmpleado.Tabla = "TblEmpleados"
        Me.TblEmpleado.titulo = "Empleado"
        '
        'CmdLiquidar
        '
        Me.CmdLiquidar.DeshabilitaM = True
        Me.CmdLiquidar.Location = New System.Drawing.Point(392, 4)
        Me.CmdLiquidar.Name = "CmdLiquidar"
        Me.CmdLiquidar.Oculta = False
        Me.CmdLiquidar.P_Edicion = CType(1, Byte)
        Me.CmdLiquidar.Size = New System.Drawing.Size(108, 25)
        Me.CmdLiquidar.TabIndex = 3
        Me.CmdLiquidar.Text = "Calcular Cesantias"
        '
        'CmdGrabar
        '
        Me.CmdGrabar.DeshabilitaM = True
        Me.CmdGrabar.Location = New System.Drawing.Point(392, 34)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Oculta = False
        Me.CmdGrabar.P_Edicion = CType(1, Byte)
        Me.CmdGrabar.Size = New System.Drawing.Size(108, 25)
        ToolTipItem2.Text = "Carga los intereses de las cesantias en la nomina actual"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.CmdGrabar.SuperTip = SuperToolTip2
        Me.CmdGrabar.TabIndex = 5
        Me.CmdGrabar.Text = "Grabar"
        '
        'DatFechaCorte
        '
        Me.DatFechaCorte.EditValue = Nothing
        Me.DatFechaCorte.EnterMoveNextControl = True
        Me.DatFechaCorte.Location = New System.Drawing.Point(71, 31)
        Me.DatFechaCorte.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaCorte.Name = "DatFechaCorte"
        Me.DatFechaCorte.P_Defecto = CType(0, Byte)
        Me.DatFechaCorte.P_HgiNavegar = Nothing
        Me.DatFechaCorte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaCorte.Properties.Appearance.Options.UseFont = True
        Me.DatFechaCorte.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaCorte.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaCorte.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaCorte.Size = New System.Drawing.Size(83, 20)
        Me.DatFechaCorte.TabIndex = 2
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 33)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Fecha Corte"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ColorWithAlpha1
        '
        Me.ColorWithAlpha1.Alpha = 255
        Me.ColorWithAlpha1.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha1.Parent = Nothing
        '
        'ColorWithAlpha2
        '
        Me.ColorWithAlpha2.Alpha = 255
        Me.ColorWithAlpha2.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha2.Parent = Nothing
        '
        'ColorWithAlpha3
        '
        Me.ColorWithAlpha3.Alpha = 255
        Me.ColorWithAlpha3.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha3.Parent = Nothing
        '
        'ColorWithAlpha4
        '
        Me.ColorWithAlpha4.Alpha = 255
        Me.ColorWithAlpha4.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha4.Parent = Nothing
        '
        'ColorWithAlpha5
        '
        Me.ColorWithAlpha5.Alpha = 255
        Me.ColorWithAlpha5.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha5.Parent = Nothing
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 12)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(506, 37)
        Me.PanelTitulo.TabIndex = 0
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'FrmPCesantiasAnt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(524, 348)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPCesantiasAnt"
        Me.Opacity = 0.0R
        Me.Text = "Cesantías Anticipadas"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtAnticipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtInteresesC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtCesantias.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaCorte.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaCorte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha5 As Dna2.Forms.ColorWithAlpha
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DatFechaCorte As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
    Friend WithEvents CmdLiquidar As FworkHgi.HgiBoton
    Friend WithEvents TblEmpleado As FworkHgi.HgiComboTabla
    Friend WithEvents TxtInteresesC As FworkHgi.HgiText
    Friend WithEvents LblIntereses As FworkHgi.HgiLabel
    Friend WithEvents TxtCesantias As FworkHgi.HgiText
    Friend WithEvents LblCesantias As FworkHgi.HgiLabel
    Friend WithEvents TxtAnticipo As FworkHgi.HgiText
    Friend WithEvents lblAnticpo As FworkHgi.HgiLabel
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents HgiImprimir As FworkHgi.HgiImprimir
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton


End Class
