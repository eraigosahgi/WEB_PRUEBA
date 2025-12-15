Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPCesantias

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPCesantias))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiImprimir = New FworkHgi.HgiImprimir()
        Me.TblEmpleado = New FworkHgi.HgiComboTabla()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.TblSucursal = New FworkHgi.HgiComboTabla()
        Me.CboAno = New FworkHgi.HgiCombo()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.CmdLiquidar = New FworkHgi.HgiBoton()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.DatFechaAF = New FworkHgi.HgiFecha()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.DatFechaAI = New FworkHgi.HgiFecha()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.TxtMeses = New FworkHgi.HgiText()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.RgTipoLiq = New FworkHgi.HgiRadioGrupo()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.DatFechaCorte = New FworkHgi.HgiFecha()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtTasa = New FworkHgi.HgiText()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal.SuspendLayout()
        CType(Me.CboAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.DatFechaAF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaAF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaAI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaAI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMeses.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.RgTipoLiq.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaCorte.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaCorte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTasa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelPpal.Controls.Add(Me.TblEmpleado)
        Me.PanelPpal.Controls.Add(Me.TblSubCCosto)
        Me.PanelPpal.Controls.Add(Me.TblCCosto)
        Me.PanelPpal.Controls.Add(Me.TblSucursal)
        Me.PanelPpal.Controls.Add(Me.CboAno)
        Me.PanelPpal.Controls.Add(Me.LabelControl2)
        Me.PanelPpal.Controls.Add(Me.CmdLiquidar)
        Me.PanelPpal.Controls.Add(Me.CmdCargar)
        Me.PanelPpal.Controls.Add(Me.HgiGroup2)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.DatFechaCorte)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtTasa)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 53)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(537, 298)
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
        Me.HgiImprimir.Location = New System.Drawing.Point(415, 244)
        Me.HgiImprimir.Name = "HgiImprimir"
        Me.HgiImprimir.Size = New System.Drawing.Size(108, 25)
        Me.HgiImprimir.TabIndex = 13
        Me.HgiImprimir.Text = "Imprimir"
        '
        'TblEmpleado
        '
        Me.TblEmpleado._EsConsulta = True
        Me.TblEmpleado._EsGrid = False
        Me.TblEmpleado._EsPersonaliza = False
        Me.TblEmpleado.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleado.CampoClave1 = Nothing
        Me.TblEmpleado.CampoDes = Nothing
        Me.TblEmpleado.Location = New System.Drawing.Point(195, 67)
        Me.TblEmpleado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleado.Name = "TblEmpleado"
        Me.TblEmpleado.P_Edicion = CType(1, Byte)
        Me.TblEmpleado.P_STT = Nothing
        Me.TblEmpleado.P_Tooltip = Nothing
        Me.TblEmpleado.PReadOnly = False
        Me.TblEmpleado.Size = New System.Drawing.Size(328, 20)
        Me.TblEmpleado.TabIndex = 12
        Me.TblEmpleado.Tabla = "TblEmpleados"
        Me.TblEmpleado.titulo = "Empleado"
        '
        'TblSubCCosto
        '
        Me.TblSubCCosto._EsConsulta = True
        Me.TblSubCCosto._EsGrid = False
        Me.TblSubCCosto._EsPersonaliza = False
        Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblSubCCosto.CampoClave1 = Nothing
        Me.TblSubCCosto.CampoDes = Nothing
        Me.TblSubCCosto.Location = New System.Drawing.Point(195, 46)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = CType(1, Byte)
        Me.TblSubCCosto.P_STT = Nothing
        Me.TblSubCCosto.P_Tooltip = Nothing
        Me.TblSubCCosto.PReadOnly = False
        Me.TblSubCCosto.Size = New System.Drawing.Size(328, 20)
        Me.TblSubCCosto.TabIndex = 8
        Me.TblSubCCosto.Tabla = "TblSubCCosto"
        Me.TblSubCCosto.titulo = "Sub CCosto"
        '
        'TblCCosto
        '
        Me.TblCCosto._EsConsulta = True
        Me.TblCCosto._EsGrid = False
        Me.TblCCosto._EsPersonaliza = False
        Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblCCosto.CampoClave1 = Nothing
        Me.TblCCosto.CampoDes = Nothing
        Me.TblCCosto.Location = New System.Drawing.Point(195, 25)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = CType(1, Byte)
        Me.TblCCosto.P_STT = Nothing
        Me.TblCCosto.P_Tooltip = Nothing
        Me.TblCCosto.PReadOnly = False
        Me.TblCCosto.Size = New System.Drawing.Size(328, 20)
        Me.TblCCosto.TabIndex = 7
        Me.TblCCosto.Tabla = "TblCCosto"
        Me.TblCCosto.titulo = "CCosto"
        '
        'TblSucursal
        '
        Me.TblSucursal._EsConsulta = True
        Me.TblSucursal._EsGrid = False
        Me.TblSucursal._EsPersonaliza = False
        Me.TblSucursal.BackColor = System.Drawing.Color.Transparent
        Me.TblSucursal.CampoClave1 = Nothing
        Me.TblSucursal.CampoDes = Nothing
        Me.TblSucursal.Location = New System.Drawing.Point(195, 4)
        Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSucursal.Name = "TblSucursal"
        Me.TblSucursal.P_Edicion = CType(1, Byte)
        Me.TblSucursal.P_STT = Nothing
        Me.TblSucursal.P_Tooltip = Nothing
        Me.TblSucursal.PReadOnly = False
        Me.TblSucursal.Size = New System.Drawing.Size(328, 20)
        Me.TblSucursal.TabIndex = 6
        Me.TblSucursal.Tabla = "TblSucursales"
        Me.TblSucursal.titulo = "Sucursal"
        '
        'CboAno
        '
        Me.CboAno.EnterMoveNextControl = True
        Me.CboAno.Location = New System.Drawing.Point(76, 46)
        Me.CboAno.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboAno.Name = "CboAno"
        Me.CboAno.P_Defecto = CType(0, Byte)
        Me.CboAno.P_Edicion = CType(1, Byte)
        Me.CboAno.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboAno.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboAno.Properties.Appearance.Options.UseBackColor = True
        Me.CboAno.Properties.Appearance.Options.UseFont = True
        Me.CboAno.Properties.Appearance.Options.UseForeColor = True
        Me.CboAno.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboAno.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboAno.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboAno.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboAno.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboAno.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboAno.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboAno.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboAno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboAno.Size = New System.Drawing.Size(56, 20)
        Me.CboAno.TabIndex = 5
        Me.CboAno.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(9, 46)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(19, 13)
        Me.LabelControl2.TabIndex = 4
        Me.LabelControl2.Text = "Año"
        '
        'CmdLiquidar
        '
        Me.CmdLiquidar.DeshabilitaM = True
        Me.CmdLiquidar.Location = New System.Drawing.Point(415, 184)
        Me.CmdLiquidar.Name = "CmdLiquidar"
        Me.CmdLiquidar.Oculta = False
        Me.CmdLiquidar.P_Edicion = CType(1, Byte)
        Me.CmdLiquidar.Size = New System.Drawing.Size(108, 25)
        Me.CmdLiquidar.TabIndex = 11
        Me.CmdLiquidar.Text = "Liquidar"
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(415, 214)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = CType(1, Byte)
        Me.CmdCargar.Size = New System.Drawing.Size(108, 25)
        ToolTipItem1.Text = "Carga los intereses de las cesantias en la nomina actual"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdCargar.SuperTip = SuperToolTip1
        Me.CmdCargar.TabIndex = 10
        Me.CmdCargar.Text = "Cargar En Nómina"
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.DatFechaAF)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel5)
        Me.HgiGroup2.Controls.Add(Me.DatFechaAI)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel6)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel4)
        Me.HgiGroup2.Controls.Add(Me.TxtMeses)
        Me.HgiGroup2.Location = New System.Drawing.Point(300, 95)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = CType(1, Byte)
        Me.HgiGroup2.Size = New System.Drawing.Size(141, 82)
        Me.HgiGroup2.TabIndex = 7
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Acumulados"
        Me.HgiGroup2.Visible = False
        '
        'DatFechaAF
        '
        Me.DatFechaAF.EditValue = Nothing
        Me.DatFechaAF.EnterMoveNextControl = True
        Me.DatFechaAF.Location = New System.Drawing.Point(53, 35)
        Me.DatFechaAF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaAF.Name = "DatFechaAF"
        Me.DatFechaAF.P_Defecto = CType(0, Byte)
        Me.DatFechaAF.P_HgiNavegar = Nothing
        Me.DatFechaAF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaAF.Properties.Appearance.Options.UseFont = True
        Me.DatFechaAF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaAF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaAF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaAF.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaAF.TabIndex = 3
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(11, 35)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = CType(1, Byte)
        Me.HgiLabel5.Size = New System.Drawing.Size(28, 13)
        Me.HgiLabel5.TabIndex = 2
        Me.HgiLabel5.Text = "Hasta"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaAI
        '
        Me.DatFechaAI.EditValue = Nothing
        Me.DatFechaAI.EnterMoveNextControl = True
        Me.DatFechaAI.Location = New System.Drawing.Point(53, 14)
        Me.DatFechaAI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaAI.Name = "DatFechaAI"
        Me.DatFechaAI.P_Defecto = CType(0, Byte)
        Me.DatFechaAI.P_HgiNavegar = Nothing
        Me.DatFechaAI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaAI.Properties.Appearance.Options.UseFont = True
        Me.DatFechaAI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaAI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaAI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaAI.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaAI.TabIndex = 1
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Location = New System.Drawing.Point(10, 14)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = CType(1, Byte)
        Me.HgiLabel6.Size = New System.Drawing.Size(30, 13)
        Me.HgiLabel6.TabIndex = 0
        Me.HgiLabel6.Text = "Desde"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(11, 56)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = CType(1, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(30, 13)
        Me.HgiLabel4.TabIndex = 4
        Me.HgiLabel4.Text = "Meses"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtMeses
        '
        Me.TxtMeses.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtMeses.EditValue = "6"
        Me.TxtMeses.EnterMoveNextControl = True
        Me.TxtMeses.Location = New System.Drawing.Point(53, 56)
        Me.TxtMeses.Name = "TxtMeses"
        Me.TxtMeses.P_Defecto = CType(0, Byte)
        Me.TxtMeses.P_Edicion = CType(1, Byte)
        Me.TxtMeses.P_HgiNavegar = Nothing
        Me.TxtMeses.P_Muestra = False
        Me.TxtMeses.P_Tabla = ""
        Me.TxtMeses.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtMeses.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtMeses.Properties.Appearance.Options.UseBackColor = True
        Me.TxtMeses.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMeses.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMeses.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMeses.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtMeses.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtMeses.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtMeses.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtMeses.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMeses.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtMeses.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMeses.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtMeses.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMeses.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMeses.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMeses.Properties.Mask.EditMask = "n2"
        Me.TxtMeses.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMeses.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMeses.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMeses.Size = New System.Drawing.Size(25, 20)
        Me.TxtMeses.TabIndex = 5
        Me.TxtMeses.TipoDato = FworkHgi.HgiText.TipoDatos.Cantidad
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.RgTipoLiq)
        Me.HgiGroup1.Location = New System.Drawing.Point(195, 95)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = CType(1, Byte)
        Me.HgiGroup1.Size = New System.Drawing.Size(103, 83)
        Me.HgiGroup1.TabIndex = 6
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Salario Base"
        Me.HgiGroup1.Visible = False
        '
        'RgTipoLiq
        '
        Me.RgTipoLiq.DeshabilitaM = True
        Me.RgTipoLiq.EditValue = 1
        Me.RgTipoLiq.Location = New System.Drawing.Point(6, 15)
        Me.RgTipoLiq.Name = "RgTipoLiq"
        Me.RgTipoLiq.P_Edicion = CType(1, Byte)
        Me.RgTipoLiq.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgTipoLiq.Properties.Appearance.Options.UseBackColor = True
        Me.RgTipoLiq.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Basico"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Promedio"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Tipo Salario")})
        Me.RgTipoLiq.Size = New System.Drawing.Size(92, 60)
        Me.RgTipoLiq.TabIndex = 0
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 25)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(61, 13)
        Me.HgiLabel3.TabIndex = 2
        Me.HgiLabel3.Text = "Tasa Interes"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaCorte
        '
        Me.DatFechaCorte.EditValue = Nothing
        Me.DatFechaCorte.EnterMoveNextControl = True
        Me.DatFechaCorte.Location = New System.Drawing.Point(76, 4)
        Me.DatFechaCorte.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaCorte.Name = "DatFechaCorte"
        Me.DatFechaCorte.P_Defecto = CType(0, Byte)
        Me.DatFechaCorte.P_HgiNavegar = Nothing
        Me.DatFechaCorte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaCorte.Properties.Appearance.Options.UseFont = True
        Me.DatFechaCorte.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaCorte.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaCorte.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaCorte.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaCorte.TabIndex = 1
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 4)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Fecha Corte"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtTasa
        '
        Me.TxtTasa.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTasa.EditValue = ".12"
        Me.TxtTasa.EnterMoveNextControl = True
        Me.TxtTasa.Location = New System.Drawing.Point(76, 25)
        Me.TxtTasa.Name = "TxtTasa"
        Me.TxtTasa.P_Defecto = CType(0, Byte)
        Me.TxtTasa.P_Edicion = CType(1, Byte)
        Me.TxtTasa.P_HgiNavegar = Nothing
        Me.TxtTasa.P_Muestra = False
        Me.TxtTasa.P_Tabla = ""
        Me.TxtTasa.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTasa.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTasa.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTasa.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTasa.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTasa.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTasa.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtTasa.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtTasa.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtTasa.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtTasa.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtTasa.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtTasa.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtTasa.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtTasa.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTasa.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTasa.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTasa.Properties.Mask.EditMask = "p2"
        Me.TxtTasa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtTasa.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtTasa.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtTasa.Size = New System.Drawing.Size(47, 20)
        Me.TxtTasa.TabIndex = 3
        Me.TxtTasa.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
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
        Me.PanelTitulo.Size = New System.Drawing.Size(537, 35)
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
        'FrmPCesantias
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(740, 397)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPCesantias"
        Me.Opacity = 0.0R
        Me.Text = "Proceso de Liquidación de Cesantías"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.CboAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup2.ResumeLayout(False)
        Me.HgiGroup2.PerformLayout()
        CType(Me.DatFechaAF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaAF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaAI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaAI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMeses.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        CType(Me.RgTipoLiq.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaCorte.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaCorte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTasa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents TxtTasa As FworkHgi.HgiText
    Friend WithEvents DatFechaCorte As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents RgTipoLiq As FworkHgi.HgiRadioGrupo
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TxtMeses As FworkHgi.HgiText
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents DatFechaAF As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents DatFechaAI As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents CmdLiquidar As FworkHgi.HgiBoton
    Friend WithEvents CboAno As FworkHgi.HgiCombo
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblSucursal As FworkHgi.HgiComboTabla
    Friend WithEvents TblEmpleado As HgiComboTabla
    Friend WithEvents HgiImprimir As FworkHgi.HgiImprimir


End Class
