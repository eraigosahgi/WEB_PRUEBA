Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPLiquidacionDefMasiva

    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DxPopupMenu1 As DevExpress.Utils.Menu.DXPopupMenu = New DevExpress.Utils.Menu.DXPopupMenu()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPLiquidacionDefMasiva))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip4 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem4 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim DxPopupMenu2 As DevExpress.Utils.Menu.DXPopupMenu = New DevExpress.Utils.Menu.DXPopupMenu()
        Dim SuperToolTip5 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem5 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim SuperToolTip6 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem6 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip7 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem7 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip8 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem8 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip9 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem9 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.PanelPpal1 = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiImprimir = New FworkHgi.HgiImprimir()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.CmdCargarNomina = New FworkHgi.HgiBoton()
        Me.CmdLiquidar1 = New FworkHgi.HgiBoton()
        Me.CmdGrabar1 = New FworkHgi.HgiBoton()
        Me.CmdAnular1 = New FworkHgi.HgiBoton()
        Me.DatUltimaAno = New FworkHgi.HgiFecha()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.CmdAcumulados = New FworkHgi.HgiBoton()
        Me.Grupo = New FworkHgi.HgiGroup()
        Me.DatFechaACumulados = New FworkHgi.HgiFecha()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.RgTipoLiq = New FworkHgi.HgiRadioGrupo()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.TblEmpleados = New FworkHgi.HgiComboTabla()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.TblSucursal = New FworkHgi.HgiComboTabla()
        Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
        Me.DatFechaRetiro = New FworkHgi.HgiFecha()
        Me.HgiLabel9 = New FworkHgi.HgiLabel()
        Me.ChkIntCesantiasAnt = New FworkHgi.HgiCheck()
        Me.ChkCesantiasAnt = New FworkHgi.HgiCheck()
        Me.HgiLabel21 = New FworkHgi.HgiLabel()
        Me.HgiLabel22 = New FworkHgi.HgiLabel()
        Me.ChkIndemnizacion = New FworkHgi.HgiCheck()
        Me.HgiLabel24 = New FworkHgi.HgiLabel()
        Me.ChkPrima = New FworkHgi.HgiCheck()
        Me.HgiLabel20 = New FworkHgi.HgiLabel()
        Me.CmdCargarEmpleados = New FworkHgi.HgiBoton()
        Me.HgiImprimir1 = New FworkHgi.HgiImprimir()
        Me.HgiBoton1 = New FworkHgi.HgiBoton()
        Me.HgiBoton2 = New FworkHgi.HgiBoton()
        Me.HgiBoton3 = New FworkHgi.HgiBoton()
        Me.HgiBoton4 = New FworkHgi.HgiBoton()
        Me.PanelPpal1.SuspendLayout()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatUltimaAno.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatUltimaAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grupo.SuspendLayout()
        CType(Me.DatFechaACumulados.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaACumulados.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.RgTipoLiq.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.AlphaGradientPanel1.SuspendLayout()
        CType(Me.DatFechaRetiro.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaRetiro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkIntCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkIndemnizacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkPrima.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelPpal1
        '
        Me.PanelPpal1.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal1.Border = True
        Me.PanelPpal1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal1.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal1.Controls.Add(Me.HgiImprimir)
        Me.PanelPpal1.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal1.Controls.Add(Me.CmdCargarNomina)
        Me.PanelPpal1.Controls.Add(Me.CmdLiquidar1)
        Me.PanelPpal1.Controls.Add(Me.CmdGrabar1)
        Me.PanelPpal1.Controls.Add(Me.CmdAnular1)
        Me.PanelPpal1.CornerRadius = 20
        Me.PanelPpal1.Corners = Dna2.Forms.Corner.None
        Me.PanelPpal1.Gradient = True
        Me.PanelPpal1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPpal1.GradientOffset = 1.0!
        Me.PanelPpal1.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPpal1.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPpal1.Grayscale = False
        Me.PanelPpal1.Image = Nothing
        Me.PanelPpal1.ImageAlpha = 75
        Me.PanelPpal1.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPpal1.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPpal1.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPpal1.Location = New System.Drawing.Point(2, 154)
        Me.PanelPpal1.Name = "PanelPpal1"
        Me.PanelPpal1.Rounded = True
        Me.PanelPpal1.Size = New System.Drawing.Size(974, 422)
        Me.PanelPpal1.TabIndex = 1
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
        Me.HgiImprimir.DropDownControl = DxPopupMenu1
        Me.HgiImprimir.Enabled = False
        Me.HgiImprimir.ImageOptions.Image = CType(resources.GetObject("HgiImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.HgiImprimir.Location = New System.Drawing.Point(856, 309)
        Me.HgiImprimir.Name = "HgiImprimir"
        Me.HgiImprimir.Size = New System.Drawing.Size(108, 25)
        Me.HgiImprimir.TabIndex = 54
        Me.HgiImprimir.Text = "Imprimir"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = False
        Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(0, 0)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(839, 409)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 53
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'CmdCargarNomina
        '
        Me.CmdCargarNomina.DeshabilitaM = True
        Me.CmdCargarNomina.Enabled = False
        Me.CmdCargarNomina.Location = New System.Drawing.Point(856, 371)
        Me.CmdCargarNomina.Name = "CmdCargarNomina"
        Me.CmdCargarNomina.Oculta = False
        Me.CmdCargarNomina.P_Edicion = 1
        Me.CmdCargarNomina.Size = New System.Drawing.Size(108, 25)
        ToolTipItem1.Text = "Carga los valores de la liquidación definitiva en la nómina actual"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdCargarNomina.SuperTip = SuperToolTip1
        Me.CmdCargarNomina.TabIndex = 50
        Me.CmdCargarNomina.Text = "Cargar en Nómina"
        '
        'CmdLiquidar1
        '
        Me.CmdLiquidar1.DeshabilitaM = True
        Me.CmdLiquidar1.Enabled = False
        Me.CmdLiquidar1.Location = New System.Drawing.Point(856, 228)
        Me.CmdLiquidar1.Name = "CmdLiquidar1"
        Me.CmdLiquidar1.Oculta = False
        Me.CmdLiquidar1.P_Edicion = 1
        Me.CmdLiquidar1.Size = New System.Drawing.Size(108, 25)
        ToolTipItem2.Text = "Calcula los valores para la liquidación definitiva"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.CmdLiquidar1.SuperTip = SuperToolTip2
        Me.CmdLiquidar1.TabIndex = 17
        Me.CmdLiquidar1.Text = "Calcular Liquidación"
        '
        'CmdGrabar1
        '
        Me.CmdGrabar1.DeshabilitaM = True
        Me.CmdGrabar1.Enabled = False
        Me.CmdGrabar1.Location = New System.Drawing.Point(856, 270)
        Me.CmdGrabar1.Name = "CmdGrabar1"
        Me.CmdGrabar1.Oculta = False
        Me.CmdGrabar1.P_Edicion = 1
        Me.CmdGrabar1.Size = New System.Drawing.Size(108, 25)
        ToolTipItem3.Text = "Guarda la información de la liquidación definitiva"
        SuperToolTip3.Items.Add(ToolTipItem3)
        Me.CmdGrabar1.SuperTip = SuperToolTip3
        Me.CmdGrabar1.TabIndex = 18
        Me.CmdGrabar1.Text = "Grabar"
        '
        'CmdAnular1
        '
        Me.CmdAnular1.DeshabilitaM = True
        Me.CmdAnular1.Location = New System.Drawing.Point(856, 340)
        Me.CmdAnular1.Name = "CmdAnular1"
        Me.CmdAnular1.Oculta = False
        Me.CmdAnular1.P_Edicion = 1
        Me.CmdAnular1.Size = New System.Drawing.Size(108, 25)
        ToolTipItem4.Text = "Elimina la liquidación definitiva"
        SuperToolTip4.Items.Add(ToolTipItem4)
        Me.CmdAnular1.SuperTip = SuperToolTip4
        Me.CmdAnular1.TabIndex = 47
        Me.CmdAnular1.Text = "Anular"
        '
        'DatUltimaAno
        '
        Me.DatUltimaAno.EditValue = Nothing
        Me.DatUltimaAno.EnterMoveNextControl = True
        Me.DatUltimaAno.Location = New System.Drawing.Point(858, 6)
        Me.DatUltimaAno.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatUltimaAno.Name = "DatUltimaAno"
        Me.DatUltimaAno.P_Defecto = CType(0, Byte)
        Me.DatUltimaAno.P_HgiNavegar = Nothing
        Me.DatUltimaAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatUltimaAno.Properties.Appearance.Options.UseFont = True
        Me.DatUltimaAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatUltimaAno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatUltimaAno.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatUltimaAno.Size = New System.Drawing.Size(106, 20)
        Me.DatUltimaAno.TabIndex = 55
        Me.DatUltimaAno.ToolTip = "Fecha Inicio Labores Último Año "
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(727, 10)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(127, 13)
        Me.HgiLabel4.TabIndex = 54
        Me.HgiLabel4.Text = "Fec Ini Labores Último Año"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdAcumulados
        '
        Me.CmdAcumulados.DeshabilitaM = True
        Me.CmdAcumulados.Location = New System.Drawing.Point(580, 52)
        Me.CmdAcumulados.Name = "CmdAcumulados"
        Me.CmdAcumulados.Oculta = False
        Me.CmdAcumulados.P_Edicion = 1
        Me.CmdAcumulados.Size = New System.Drawing.Size(108, 25)
        Me.CmdAcumulados.TabIndex = 53
        Me.CmdAcumulados.Text = "Acumulados"
        '
        'Grupo
        '
        Me.Grupo.Controls.Add(Me.DatFechaACumulados)
        Me.Grupo.Controls.Add(Me.HgiLabel5)
        Me.Grupo.Location = New System.Drawing.Point(580, 4)
        Me.Grupo.Name = "Grupo"
        Me.Grupo.P_Edicion = 1
        Me.Grupo.Size = New System.Drawing.Size(141, 46)
        Me.Grupo.TabIndex = 16
        Me.Grupo.TabStop = False
        Me.Grupo.Text = "Acumulados"
        '
        'DatFechaACumulados
        '
        Me.DatFechaACumulados.EditValue = Nothing
        Me.DatFechaACumulados.EnterMoveNextControl = True
        Me.DatFechaACumulados.Location = New System.Drawing.Point(53, 20)
        Me.DatFechaACumulados.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaACumulados.Name = "DatFechaACumulados"
        Me.DatFechaACumulados.P_Defecto = CType(0, Byte)
        Me.DatFechaACumulados.P_HgiNavegar = Nothing
        Me.DatFechaACumulados.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaACumulados.Properties.Appearance.Options.UseFont = True
        Me.DatFechaACumulados.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaACumulados.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaACumulados.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaACumulados.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaACumulados.TabIndex = 3
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(11, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(28, 13)
        Me.HgiLabel5.TabIndex = 2
        Me.HgiLabel5.Text = "Hasta"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.RgTipoLiq)
        Me.HgiGroup1.Location = New System.Drawing.Point(471, 3)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = 1
        Me.HgiGroup1.Size = New System.Drawing.Size(103, 78)
        Me.HgiGroup1.TabIndex = 15
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Liquida por"
        '
        'RgTipoLiq
        '
        Me.RgTipoLiq.DeshabilitaM = True
        Me.RgTipoLiq.EditValue = 0
        Me.RgTipoLiq.Location = New System.Drawing.Point(5, 15)
        Me.RgTipoLiq.Name = "RgTipoLiq"
        Me.RgTipoLiq.P_Edicion = 1
        Me.RgTipoLiq.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgTipoLiq.Properties.Appearance.Options.UseBackColor = True
        Me.RgTipoLiq.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Basico"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Promedio"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Tipo Salario", False)})
        Me.RgTipoLiq.Size = New System.Drawing.Size(92, 59)
        Me.RgTipoLiq.TabIndex = 0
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(974, 35)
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
        'TblEmpleados
        '
        Me.TblEmpleados._EsConsulta = True
        Me.TblEmpleados._EsGrid = False
        Me.TblEmpleados._EsPersonaliza = False
        Me.TblEmpleados._EsTactil = False
        Me.TblEmpleados.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleados.CampoClave1 = Nothing
        Me.TblEmpleados.CampoDes = Nothing
        Me.TblEmpleados.Location = New System.Drawing.Point(12, 67)
        Me.TblEmpleados.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleados.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleados.Name = "TblEmpleados"
        Me.TblEmpleados.P_Edicion = 1
        Me.TblEmpleados.P_STT = Nothing
        Me.TblEmpleados.P_Tooltip = Nothing
        Me.TblEmpleados.PReadOnly = False
        Me.TblEmpleados.Size = New System.Drawing.Size(328, 20)
        Me.TblEmpleados.TabIndex = 9
        Me.TblEmpleados.Tabla = "TblEmpleados"
        Me.TblEmpleados.titulo = "Empleado"
        '
        'TblSubCCosto
        '
        Me.TblSubCCosto._EsConsulta = True
        Me.TblSubCCosto._EsGrid = False
        Me.TblSubCCosto._EsPersonaliza = False
        Me.TblSubCCosto._EsTactil = False
        Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblSubCCosto.CampoClave1 = Nothing
        Me.TblSubCCosto.CampoDes = Nothing
        Me.TblSubCCosto.Location = New System.Drawing.Point(12, 45)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = 1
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
        Me.TblCCosto._EsTactil = False
        Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblCCosto.CampoClave1 = Nothing
        Me.TblCCosto.CampoDes = Nothing
        Me.TblCCosto.Location = New System.Drawing.Point(12, 24)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = 1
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
        Me.TblSucursal._EsTactil = False
        Me.TblSucursal.BackColor = System.Drawing.Color.Transparent
        Me.TblSucursal.CampoClave1 = Nothing
        Me.TblSucursal.CampoDes = Nothing
        Me.TblSucursal.Location = New System.Drawing.Point(12, 3)
        Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSucursal.Name = "TblSucursal"
        Me.TblSucursal.P_Edicion = 1
        Me.TblSucursal.P_STT = Nothing
        Me.TblSucursal.P_Tooltip = Nothing
        Me.TblSucursal.PReadOnly = False
        Me.TblSucursal.Size = New System.Drawing.Size(328, 20)
        Me.TblSucursal.TabIndex = 6
        Me.TblSucursal.Tabla = "TblSucursales"
        Me.TblSucursal.titulo = "Sucursal"
        '
        'AlphaGradientPanel1
        '
        Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
        Me.AlphaGradientPanel1.Border = True
        Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.AlphaGradientPanel1.Controls.Add(Me.DatFechaRetiro)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel9)
        Me.AlphaGradientPanel1.Controls.Add(Me.ChkIntCesantiasAnt)
        Me.AlphaGradientPanel1.Controls.Add(Me.ChkCesantiasAnt)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel21)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel22)
        Me.AlphaGradientPanel1.Controls.Add(Me.ChkIndemnizacion)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel24)
        Me.AlphaGradientPanel1.Controls.Add(Me.ChkPrima)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel20)
        Me.AlphaGradientPanel1.Controls.Add(Me.CmdCargarEmpleados)
        Me.AlphaGradientPanel1.Controls.Add(Me.DatUltimaAno)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiImprimir1)
        Me.AlphaGradientPanel1.Controls.Add(Me.TblEmpleados)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiBoton1)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel4)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiBoton2)
        Me.AlphaGradientPanel1.Controls.Add(Me.TblSubCCosto)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiBoton3)
        Me.AlphaGradientPanel1.Controls.Add(Me.CmdAcumulados)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiBoton4)
        Me.AlphaGradientPanel1.Controls.Add(Me.TblCCosto)
        Me.AlphaGradientPanel1.Controls.Add(Me.TblSucursal)
        Me.AlphaGradientPanel1.Controls.Add(Me.Grupo)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiGroup1)
        Me.AlphaGradientPanel1.CornerRadius = 20
        Me.AlphaGradientPanel1.Corners = Dna2.Forms.Corner.None
        Me.AlphaGradientPanel1.Gradient = True
        Me.AlphaGradientPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.AlphaGradientPanel1.GradientOffset = 1.0!
        Me.AlphaGradientPanel1.GradientSize = New System.Drawing.Size(0, 0)
        Me.AlphaGradientPanel1.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.AlphaGradientPanel1.Grayscale = False
        Me.AlphaGradientPanel1.Image = Nothing
        Me.AlphaGradientPanel1.ImageAlpha = 75
        Me.AlphaGradientPanel1.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.AlphaGradientPanel1.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.AlphaGradientPanel1.ImageSize = New System.Drawing.Size(48, 48)
        Me.AlphaGradientPanel1.Location = New System.Drawing.Point(5, 44)
        Me.AlphaGradientPanel1.Name = "AlphaGradientPanel1"
        Me.AlphaGradientPanel1.Rounded = True
        Me.AlphaGradientPanel1.Size = New System.Drawing.Size(971, 107)
        Me.AlphaGradientPanel1.TabIndex = 53
        '
        'DatFechaRetiro
        '
        Me.DatFechaRetiro.EditValue = Nothing
        Me.DatFechaRetiro.EnterMoveNextControl = True
        Me.DatFechaRetiro.Location = New System.Drawing.Point(346, 57)
        Me.DatFechaRetiro.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaRetiro.Name = "DatFechaRetiro"
        Me.DatFechaRetiro.P_Defecto = CType(0, Byte)
        Me.DatFechaRetiro.P_HgiNavegar = Nothing
        Me.DatFechaRetiro.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaRetiro.Properties.Appearance.Options.UseFont = True
        Me.DatFechaRetiro.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaRetiro.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaRetiro.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaRetiro.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaRetiro.TabIndex = 66
        '
        'HgiLabel9
        '
        Me.HgiLabel9.Location = New System.Drawing.Point(346, 35)
        Me.HgiLabel9.Name = "HgiLabel9"
        Me.HgiLabel9.P_Defecto = CType(0, Byte)
        Me.HgiLabel9.P_Edicion = 1
        Me.HgiLabel9.Size = New System.Drawing.Size(49, 13)
        Me.HgiLabel9.TabIndex = 65
        Me.HgiLabel9.Text = "Fec Retiro"
        Me.HgiLabel9.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkIntCesantiasAnt
        '
        Me.ChkIntCesantiasAnt.DeshabilitaM = True
        Me.ChkIntCesantiasAnt.Location = New System.Drawing.Point(858, 88)
        Me.ChkIntCesantiasAnt.Name = "ChkIntCesantiasAnt"
        Me.ChkIntCesantiasAnt.P_Edicion = 1
        Me.ChkIntCesantiasAnt.Properties.AutoHeight = False
        Me.ChkIntCesantiasAnt.Properties.AutoWidth = True
        Me.ChkIntCesantiasAnt.Properties.Caption = ""
        Me.ChkIntCesantiasAnt.Size = New System.Drawing.Size(19, 19)
        Me.ChkIntCesantiasAnt.TabIndex = 64
        '
        'ChkCesantiasAnt
        '
        Me.ChkCesantiasAnt.DeshabilitaM = True
        Me.ChkCesantiasAnt.Location = New System.Drawing.Point(858, 70)
        Me.ChkCesantiasAnt.Name = "ChkCesantiasAnt"
        Me.ChkCesantiasAnt.P_Edicion = 1
        Me.ChkCesantiasAnt.Properties.AutoHeight = False
        Me.ChkCesantiasAnt.Properties.AutoWidth = True
        Me.ChkCesantiasAnt.Properties.Caption = ""
        Me.ChkCesantiasAnt.Size = New System.Drawing.Size(19, 19)
        Me.ChkCesantiasAnt.TabIndex = 63
        '
        'HgiLabel21
        '
        Me.HgiLabel21.Location = New System.Drawing.Point(727, 73)
        Me.HgiLabel21.Name = "HgiLabel21"
        Me.HgiLabel21.P_Defecto = CType(0, Byte)
        Me.HgiLabel21.P_Edicion = 1
        Me.HgiLabel21.Size = New System.Drawing.Size(89, 13)
        Me.HgiLabel21.TabIndex = 61
        Me.HgiLabel21.Text = "Cesantias Año Ant"
        Me.HgiLabel21.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel22
        '
        Me.HgiLabel22.Location = New System.Drawing.Point(727, 91)
        Me.HgiLabel22.Name = "HgiLabel22"
        Me.HgiLabel22.P_Defecto = CType(0, Byte)
        Me.HgiLabel22.P_Edicion = 1
        Me.HgiLabel22.Size = New System.Drawing.Size(77, 13)
        Me.HgiLabel22.TabIndex = 62
        Me.HgiLabel22.Text = "Int Ces Año Ant"
        Me.HgiLabel22.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkIndemnizacion
        '
        Me.ChkIndemnizacion.DeshabilitaM = True
        Me.ChkIndemnizacion.Location = New System.Drawing.Point(858, 49)
        Me.ChkIndemnizacion.Name = "ChkIndemnizacion"
        Me.ChkIndemnizacion.P_Edicion = 1
        Me.ChkIndemnizacion.Properties.AutoHeight = False
        Me.ChkIndemnizacion.Properties.AutoWidth = True
        Me.ChkIndemnizacion.Properties.Caption = ""
        Me.ChkIndemnizacion.Size = New System.Drawing.Size(19, 19)
        Me.ChkIndemnizacion.TabIndex = 60
        '
        'HgiLabel24
        '
        Me.HgiLabel24.Location = New System.Drawing.Point(727, 52)
        Me.HgiLabel24.Name = "HgiLabel24"
        Me.HgiLabel24.P_Defecto = CType(0, Byte)
        Me.HgiLabel24.P_Edicion = 1
        Me.HgiLabel24.Size = New System.Drawing.Size(68, 13)
        Me.HgiLabel24.TabIndex = 59
        Me.HgiLabel24.Text = "Indemnizacion"
        Me.HgiLabel24.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkPrima
        '
        Me.ChkPrima.DeshabilitaM = True
        Me.ChkPrima.EditValue = True
        Me.ChkPrima.Location = New System.Drawing.Point(858, 32)
        Me.ChkPrima.Name = "ChkPrima"
        Me.ChkPrima.P_Edicion = 1
        Me.ChkPrima.Properties.AutoHeight = False
        Me.ChkPrima.Properties.AutoWidth = True
        Me.ChkPrima.Properties.Caption = ""
        Me.ChkPrima.Size = New System.Drawing.Size(19, 19)
        Me.ChkPrima.TabIndex = 58
        '
        'HgiLabel20
        '
        Me.HgiLabel20.Location = New System.Drawing.Point(727, 35)
        Me.HgiLabel20.Name = "HgiLabel20"
        Me.HgiLabel20.P_Defecto = CType(0, Byte)
        Me.HgiLabel20.P_Edicion = 1
        Me.HgiLabel20.Size = New System.Drawing.Size(86, 13)
        Me.HgiLabel20.TabIndex = 57
        Me.HgiLabel20.Text = "Prima de Servicios"
        Me.HgiLabel20.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdCargarEmpleados
        '
        Me.CmdCargarEmpleados.DeshabilitaM = True
        Me.CmdCargarEmpleados.Location = New System.Drawing.Point(346, 3)
        Me.CmdCargarEmpleados.Name = "CmdCargarEmpleados"
        Me.CmdCargarEmpleados.Oculta = False
        Me.CmdCargarEmpleados.P_Edicion = 1
        Me.CmdCargarEmpleados.Size = New System.Drawing.Size(108, 25)
        Me.CmdCargarEmpleados.TabIndex = 56
        Me.CmdCargarEmpleados.Text = "cargar"
        '
        'HgiImprimir1
        '
        DxPopupMenu2.AllowToolbarTransparency = False
        DxPopupMenu2.BeginGroup = False
        DxPopupMenu2.Caption = ""
        DxPopupMenu2.ContextOwnerControl = Nothing
        DxPopupMenu2.Enabled = True
        DxPopupMenu2.IsDesignTimeMenu = False
        DxPopupMenu2.IsRightToLeft = False
        DxPopupMenu2.Owner = Nothing
        DxPopupMenu2.OwnerPopup = Nothing
        DxPopupMenu2.Priority = DevExpress.Utils.Menu.DXMenuItemPriority.Normal
        DxPopupMenu2.Shortcut = System.Windows.Forms.Shortcut.None
        DxPopupMenu2.ShowCaption = False
        DxPopupMenu2.ShowItemToolTips = Nothing
        DxPopupMenu2.SuperTip = Nothing
        DxPopupMenu2.SvgImage = Nothing
        DxPopupMenu2.Tag = Nothing
        DxPopupMenu2.ToolbarHideDistance = -1
        DxPopupMenu2.ToolbarRowCount = 2
        DxPopupMenu2.Visible = True
        Me.HgiImprimir1.DropDownControl = DxPopupMenu2
        Me.HgiImprimir1.Enabled = False
        Me.HgiImprimir1.ImageOptions.Image = CType(resources.GetObject("HgiImprimir1.ImageOptions.Image"), System.Drawing.Image)
        Me.HgiImprimir1.Location = New System.Drawing.Point(856, 305)
        Me.HgiImprimir1.Name = "HgiImprimir1"
        Me.HgiImprimir1.Size = New System.Drawing.Size(108, 26)
        ToolTipTitleItem1.Text = "Opciones para la generación del documento"
        SuperToolTip5.Items.Add(ToolTipItem5)
        SuperToolTip5.Items.Add(ToolTipTitleItem1)
        Me.HgiImprimir1.SuperTip = SuperToolTip5
        Me.HgiImprimir1.TabIndex = 52
        Me.HgiImprimir1.Text = "Generar"
        '
        'HgiBoton1
        '
        Me.HgiBoton1.DeshabilitaM = True
        Me.HgiBoton1.Location = New System.Drawing.Point(856, 371)
        Me.HgiBoton1.Name = "HgiBoton1"
        Me.HgiBoton1.Oculta = False
        Me.HgiBoton1.P_Edicion = 1
        Me.HgiBoton1.Size = New System.Drawing.Size(108, 25)
        ToolTipItem6.Text = "Carga los valores de la liquidación definitiva en la nómina actual"
        SuperToolTip6.Items.Add(ToolTipItem6)
        Me.HgiBoton1.SuperTip = SuperToolTip6
        Me.HgiBoton1.TabIndex = 50
        Me.HgiBoton1.Text = "Cargar en Nómina"
        '
        'HgiBoton2
        '
        Me.HgiBoton2.DeshabilitaM = True
        Me.HgiBoton2.Location = New System.Drawing.Point(856, 228)
        Me.HgiBoton2.Name = "HgiBoton2"
        Me.HgiBoton2.Oculta = False
        Me.HgiBoton2.P_Edicion = 1
        Me.HgiBoton2.Size = New System.Drawing.Size(108, 25)
        ToolTipItem7.Text = "Calcula los valores para la liquidación definitiva"
        SuperToolTip7.Items.Add(ToolTipItem7)
        Me.HgiBoton2.SuperTip = SuperToolTip7
        Me.HgiBoton2.TabIndex = 17
        Me.HgiBoton2.Text = "Calcular Liquidación"
        '
        'HgiBoton3
        '
        Me.HgiBoton3.DeshabilitaM = True
        Me.HgiBoton3.Location = New System.Drawing.Point(856, 270)
        Me.HgiBoton3.Name = "HgiBoton3"
        Me.HgiBoton3.Oculta = False
        Me.HgiBoton3.P_Edicion = 1
        Me.HgiBoton3.Size = New System.Drawing.Size(108, 25)
        ToolTipItem8.Text = "Guarda la información de la liquidación definitiva"
        SuperToolTip8.Items.Add(ToolTipItem8)
        Me.HgiBoton3.SuperTip = SuperToolTip8
        Me.HgiBoton3.TabIndex = 18
        Me.HgiBoton3.Text = "Grabar"
        '
        'HgiBoton4
        '
        Me.HgiBoton4.DeshabilitaM = True
        Me.HgiBoton4.Location = New System.Drawing.Point(856, 340)
        Me.HgiBoton4.Name = "HgiBoton4"
        Me.HgiBoton4.Oculta = False
        Me.HgiBoton4.P_Edicion = 1
        Me.HgiBoton4.Size = New System.Drawing.Size(108, 25)
        ToolTipItem9.Text = "Elimina la liquidación definitiva"
        SuperToolTip9.Items.Add(ToolTipItem9)
        Me.HgiBoton4.SuperTip = SuperToolTip9
        Me.HgiBoton4.TabIndex = 47
        Me.HgiBoton4.Text = "Anular"
        '
        'FrmPLiquidacionDefMasiva
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(984, 588)
        Me.Controls.Add(Me.AlphaGradientPanel1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPLiquidacionDefMasiva"
        Me.Opacity = 0R
        Me.Text = "Liquidación Definitiva de Prestaciones Sociales"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal1.ResumeLayout(False)
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatUltimaAno.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatUltimaAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grupo.ResumeLayout(False)
        Me.Grupo.PerformLayout()
        CType(Me.DatFechaACumulados.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaACumulados.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        CType(Me.RgTipoLiq.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.AlphaGradientPanel1.ResumeLayout(False)
        Me.AlphaGradientPanel1.PerformLayout()
        CType(Me.DatFechaRetiro.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaRetiro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkIntCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkIndemnizacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkPrima.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha5 As Dna2.Forms.ColorWithAlpha
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal1 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents RgTipoLiq As FworkHgi.HgiRadioGrupo
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents DatFechaACumulados As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents CmdGrabar1 As FworkHgi.HgiBoton
    Friend WithEvents CmdLiquidar1 As FworkHgi.HgiBoton
    Friend WithEvents CmdAnular1 As FworkHgi.HgiBoton
    Friend WithEvents CmdCargarNomina As FworkHgi.HgiBoton
    Friend WithEvents Grupo As FworkHgi.HgiGroup
    Friend WithEvents CmdAcumulados As FworkHgi.HgiBoton
    Friend WithEvents DatUltimaAno As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TblEmpleados As HgiComboTabla
    Friend WithEvents TblSubCCosto As HgiComboTabla
    Friend WithEvents TblCCosto As HgiComboTabla
    Friend WithEvents TblSucursal As HgiComboTabla
    Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiImprimir1 As HgiImprimir
    Friend WithEvents HgiBoton1 As HgiBoton
    Friend WithEvents HgiBoton2 As HgiBoton
    Friend WithEvents HgiBoton3 As HgiBoton
    Friend WithEvents HgiBoton4 As HgiBoton
    Friend WithEvents CmdCargarEmpleados As HgiBoton
    Friend WithEvents HgiLabel20 As HgiLabel
    Friend WithEvents ChkPrima As HgiCheck
    Friend WithEvents ChkIndemnizacion As HgiCheck
    Friend WithEvents HgiLabel24 As HgiLabel
    Friend WithEvents ChkIntCesantiasAnt As HgiCheck
    Friend WithEvents ChkCesantiasAnt As HgiCheck
    Friend WithEvents HgiLabel21 As HgiLabel
    Friend WithEvents HgiLabel22 As HgiLabel
    Friend WithEvents DgrDetalle As HgiGrid
    Friend WithEvents DatFechaRetiro As HgiFecha
    Friend WithEvents HgiLabel9 As HgiLabel
    Friend WithEvents HgiImprimir As HgiImprimir
End Class
