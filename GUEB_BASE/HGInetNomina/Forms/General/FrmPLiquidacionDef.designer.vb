Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPLiquidacionDef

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPLiquidacionDef))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip4 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem4 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip5 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem5 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiLabel29 = New FworkHgi.HgiLabel()
        Me.ChkDiasLaborados = New FworkHgi.HgiCheck()
        Me.DatUltimaAno = New FworkHgi.HgiFecha()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.CmdAcumulados = New FworkHgi.HgiBoton()
        Me.DatFecRetiro = New FworkHgi.HgiFecha()
        Me.CmdImprimir = New FworkHgi.HgiImprimir()
        Me.DgrLiqDef = New FworkHgi.HgiGrid()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.HgiLabel28 = New FworkHgi.HgiLabel()
        Me.TxtMotivoRetiro = New FworkHgi.HgiMemoText()
        Me.HgiGroup4 = New FworkHgi.HgiGroup()
        Me.TxtDiasVacaciones = New FworkHgi.HgiText()
        Me.HgiLabel16 = New FworkHgi.HgiLabel()
        Me.TxtDiasUltAno = New FworkHgi.HgiText()
        Me.TxtDiasAno = New FworkHgi.HgiText()
        Me.HgiLabel17 = New FworkHgi.HgiLabel()
        Me.HgiLabel18 = New FworkHgi.HgiLabel()
        Me.TxtDiasI = New FworkHgi.HgiText()
        Me.TxtDiasNomina = New FworkHgi.HgiText()
        Me.HgiLabel14 = New FworkHgi.HgiLabel()
        Me.HgiLabel15 = New FworkHgi.HgiLabel()
        Me.TxtDiasSem = New FworkHgi.HgiText()
        Me.TxtDias = New FworkHgi.HgiText()
        Me.HgiLabel12 = New FworkHgi.HgiLabel()
        Me.HgiLabel13 = New FworkHgi.HgiLabel()
        Me.HgiGroup3 = New FworkHgi.HgiGroup()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.TxtAnticipoAntIntCes = New FworkHgi.HgiText()
        Me.TxtAnticipoAntCes = New FworkHgi.HgiText()
        Me.TxtAnticipoIntCes = New FworkHgi.HgiText()
        Me.TxtAnticipoCes = New FworkHgi.HgiText()
        Me.TxtStrOtrosPagos = New FworkHgi.HgiText()
        Me.TxtStrDeducciones = New FworkHgi.HgiText()
        Me.TxtPromedioCesAnt = New FworkHgi.HgiText()
        Me.TxtMesesPri = New FworkHgi.HgiText()
        Me.TxtPromedioPrima = New FworkHgi.HgiText()
        Me.TxtMesesVac = New FworkHgi.HgiText()
        Me.TxtPromedioVac = New FworkHgi.HgiText()
        Me.ChkIntCesantiasAnt = New FworkHgi.HgiCheck()
        Me.ChkCesantiasAnt = New FworkHgi.HgiCheck()
        Me.ChkIndemnizacion = New FworkHgi.HgiCheck()
        Me.ChkSalario = New FworkHgi.HgiCheck()
        Me.ChkPrima = New FworkHgi.HgiCheck()
        Me.TxtTotal = New FworkHgi.HgiText()
        Me.HgiLabel27 = New FworkHgi.HgiLabel()
        Me.TxtDeducciones = New FworkHgi.HgiText()
        Me.HgiLabel26 = New FworkHgi.HgiLabel()
        Me.TxtOtros = New FworkHgi.HgiText()
        Me.HgiLabel25 = New FworkHgi.HgiLabel()
        Me.TxtInteresesAnt = New FworkHgi.HgiText()
        Me.TxtCesantiasAnt = New FworkHgi.HgiText()
        Me.HgiLabel21 = New FworkHgi.HgiLabel()
        Me.HgiLabel22 = New FworkHgi.HgiLabel()
        Me.TxtIndemnizacion = New FworkHgi.HgiText()
        Me.TxtSalarios = New FworkHgi.HgiText()
        Me.HgiLabel23 = New FworkHgi.HgiLabel()
        Me.HgiLabel24 = New FworkHgi.HgiLabel()
        Me.TxtPrima = New FworkHgi.HgiText()
        Me.TxtVacaciones = New FworkHgi.HgiText()
        Me.HgiLabel19 = New FworkHgi.HgiLabel()
        Me.HgiLabel20 = New FworkHgi.HgiLabel()
        Me.TxtMesesCes = New FworkHgi.HgiText()
        Me.TxtPromedioCes = New FworkHgi.HgiText()
        Me.TxtIntereses = New FworkHgi.HgiText()
        Me.TxtCesantias = New FworkHgi.HgiText()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.TxtAuxTransporte = New FworkHgi.HgiText()
        Me.HgiLabel11 = New FworkHgi.HgiLabel()
        Me.TxtContrato = New FworkHgi.HgiText()
        Me.DatUltimaNomina = New FworkHgi.HgiFecha()
        Me.HgiLabel10 = New FworkHgi.HgiLabel()
        Me.HgiLabel9 = New FworkHgi.HgiLabel()
        Me.DatFechaIngreso = New FworkHgi.HgiFecha()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.TxtBasico = New FworkHgi.HgiText()
        Me.TblEmpleado = New FworkHgi.HgiComboTabla()
        Me.CmdLiquidar1 = New FworkHgi.HgiBoton()
        Me.CmdGrabar1 = New FworkHgi.HgiBoton()
        Me.Grupo = New FworkHgi.HgiGroup()
        Me.DatFechaAC = New FworkHgi.HgiFecha()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.RgTipoLiq = New FworkHgi.HgiRadioGrupo()
        Me.CmdAnular1 = New FworkHgi.HgiBoton()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal.SuspendLayout()
        CType(Me.ChkDiasLaborados.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatUltimaAno.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatUltimaAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecRetiro.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecRetiro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrLiqDef, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMotivoRetiro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup4.SuspendLayout()
        CType(Me.TxtDiasVacaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasUltAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasNomina.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasSem.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDias.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup3.SuspendLayout()
        CType(Me.TxtAnticipoAntIntCes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtAnticipoAntCes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtAnticipoIntCes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtAnticipoCes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtStrOtrosPagos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtStrDeducciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPromedioCesAnt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMesesPri.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPromedioPrima.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMesesVac.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPromedioVac.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkIntCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkIndemnizacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSalario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkPrima.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDeducciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtOtros.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtInteresesAnt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtIndemnizacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSalarios.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPrima.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVacaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMesesCes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPromedioCes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtIntereses.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtCesantias.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtAuxTransporte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtContrato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatUltimaNomina.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatUltimaNomina.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaIngreso.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaIngreso.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtBasico.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grupo.SuspendLayout()
        CType(Me.DatFechaAC.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaAC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.RgTipoLiq.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiLabel29)
        Me.PanelPpal.Controls.Add(Me.ChkDiasLaborados)
        Me.PanelPpal.Controls.Add(Me.DatUltimaAno)
        Me.PanelPpal.Controls.Add(Me.HgiLabel4)
        Me.PanelPpal.Controls.Add(Me.CmdAcumulados)
        Me.PanelPpal.Controls.Add(Me.DatFecRetiro)
        Me.PanelPpal.Controls.Add(Me.CmdImprimir)
        Me.PanelPpal.Controls.Add(Me.DgrLiqDef)
        Me.PanelPpal.Controls.Add(Me.CmdCargar)
        Me.PanelPpal.Controls.Add(Me.HgiLabel28)
        Me.PanelPpal.Controls.Add(Me.TxtMotivoRetiro)
        Me.PanelPpal.Controls.Add(Me.HgiGroup4)
        Me.PanelPpal.Controls.Add(Me.HgiGroup3)
        Me.PanelPpal.Controls.Add(Me.HgiLabel7)
        Me.PanelPpal.Controls.Add(Me.TxtAuxTransporte)
        Me.PanelPpal.Controls.Add(Me.HgiLabel11)
        Me.PanelPpal.Controls.Add(Me.TxtContrato)
        Me.PanelPpal.Controls.Add(Me.DatUltimaNomina)
        Me.PanelPpal.Controls.Add(Me.HgiLabel10)
        Me.PanelPpal.Controls.Add(Me.HgiLabel9)
        Me.PanelPpal.Controls.Add(Me.DatFechaIngreso)
        Me.PanelPpal.Controls.Add(Me.HgiLabel8)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.TxtBasico)
        Me.PanelPpal.Controls.Add(Me.TblEmpleado)
        Me.PanelPpal.Controls.Add(Me.CmdLiquidar1)
        Me.PanelPpal.Controls.Add(Me.CmdGrabar1)
        Me.PanelPpal.Controls.Add(Me.Grupo)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
        Me.PanelPpal.Controls.Add(Me.CmdAnular1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(2, 40)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(974, 438)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiLabel29
        '
        Me.HgiLabel29.Location = New System.Drawing.Point(606, 86)
        Me.HgiLabel29.Name = "HgiLabel29"
        Me.HgiLabel29.P_Defecto = CType(0, Byte)
        Me.HgiLabel29.P_Edicion = 1
        Me.HgiLabel29.Size = New System.Drawing.Size(96, 13)
        Me.HgiLabel29.TabIndex = 57
        Me.HgiLabel29.Text = "Solo Dias Laborados"
        Me.HgiLabel29.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkDiasLaborados
        '
        Me.ChkDiasLaborados.DeshabilitaM = True
        Me.ChkDiasLaborados.Location = New System.Drawing.Point(581, 83)
        Me.ChkDiasLaborados.Name = "ChkDiasLaborados"
        Me.ChkDiasLaborados.P_Edicion = 1
        Me.ChkDiasLaborados.Properties.AutoHeight = False
        Me.ChkDiasLaborados.Properties.AutoWidth = True
        Me.ChkDiasLaborados.Properties.Caption = ""
        Me.ChkDiasLaborados.Size = New System.Drawing.Size(19, 19)
        Me.ChkDiasLaborados.TabIndex = 56
        '
        'DatUltimaAno
        '
        Me.DatUltimaAno.EditValue = Nothing
        Me.DatUltimaAno.EnterMoveNextControl = True
        Me.DatUltimaAno.Location = New System.Drawing.Point(796, 101)
        Me.DatUltimaAno.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatUltimaAno.Name = "DatUltimaAno"
        Me.DatUltimaAno.P_Defecto = CType(0, Byte)
        Me.DatUltimaAno.P_HgiNavegar = Nothing
        Me.DatUltimaAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatUltimaAno.Properties.Appearance.Options.UseFont = True
        Me.DatUltimaAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatUltimaAno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatUltimaAno.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatUltimaAno.Size = New System.Drawing.Size(113, 20)
        Me.DatUltimaAno.TabIndex = 55
        Me.DatUltimaAno.ToolTip = "Fecha Inicio Labores Último Año "
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(796, 82)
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
        Me.CmdAcumulados.Location = New System.Drawing.Point(681, 51)
        Me.CmdAcumulados.Name = "CmdAcumulados"
        Me.CmdAcumulados.Oculta = False
        Me.CmdAcumulados.P_Edicion = 1
        Me.CmdAcumulados.Size = New System.Drawing.Size(108, 25)
        Me.CmdAcumulados.TabIndex = 53
        Me.CmdAcumulados.Text = "Acumulados"
        '
        'DatFecRetiro
        '
        Me.DatFecRetiro.EditValue = Nothing
        Me.DatFecRetiro.EnterMoveNextControl = True
        Me.DatFecRetiro.Location = New System.Drawing.Point(487, 6)
        Me.DatFecRetiro.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecRetiro.Name = "DatFecRetiro"
        Me.DatFecRetiro.P_Defecto = CType(0, Byte)
        Me.DatFecRetiro.P_HgiNavegar = Nothing
        Me.DatFecRetiro.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecRetiro.Properties.Appearance.Options.UseFont = True
        Me.DatFecRetiro.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecRetiro.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecRetiro.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecRetiro.Size = New System.Drawing.Size(78, 20)
        Me.DatFecRetiro.TabIndex = 8
        '
        'CmdImprimir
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
        Me.CmdImprimir.DropDownControl = DxPopupMenu1
        Me.CmdImprimir.Enabled = False
        Me.CmdImprimir.ImageOptions.Image = CType(resources.GetObject("CmdImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.CmdImprimir.Location = New System.Drawing.Point(856, 334)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.Size = New System.Drawing.Size(108, 26)
        ToolTipTitleItem1.Text = "Opciones para la generación del documento"
        SuperToolTip1.Items.Add(ToolTipItem1)
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        Me.CmdImprimir.SuperTip = SuperToolTip1
        Me.CmdImprimir.TabIndex = 52
        Me.CmdImprimir.Text = "Generar"
        '
        'DgrLiqDef
        '
        Me.DgrLiqDef.Adicionar = True
        Me.DgrLiqDef.AutoGuardar = False
        Me.DgrLiqDef.CamposAnt = True
        Me.DgrLiqDef.Defecto = True
        Me.DgrLiqDef.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrLiqDef.Location = New System.Drawing.Point(575, 214)
        Me.DgrLiqDef.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrLiqDef.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrLiqDef.MuestraGrupo = False
        Me.DgrLiqDef.MuestraTitulo = True
        Me.DgrLiqDef.Name = "DgrLiqDef"
        Me.DgrLiqDef.P_Edicion = 1
        Me.DgrLiqDef.Size = New System.Drawing.Size(265, 72)
        Me.DgrLiqDef.SoloLectura = False
        Me.DgrLiqDef.SoloLecturaW = False
        Me.DgrLiqDef.TabIndex = 51
        Me.DgrLiqDef.TeclaMaestro = True
        Me.DgrLiqDef.Titulo = "Otros Pagos y deducciones"
        Me.DgrLiqDef.ValidaCeros = True
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(856, 400)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = 1
        Me.CmdCargar.Size = New System.Drawing.Size(108, 25)
        ToolTipItem2.Text = "Carga los valores de la liquidación definitiva en la nómina actual"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.CmdCargar.SuperTip = SuperToolTip2
        Me.CmdCargar.TabIndex = 50
        Me.CmdCargar.Text = "Cargar en Nómina"
        '
        'HgiLabel28
        '
        Me.HgiLabel28.Location = New System.Drawing.Point(574, 338)
        Me.HgiLabel28.Name = "HgiLabel28"
        Me.HgiLabel28.P_Defecto = CType(0, Byte)
        Me.HgiLabel28.P_Edicion = 1
        Me.HgiLabel28.Size = New System.Drawing.Size(79, 13)
        Me.HgiLabel28.TabIndex = 49
        Me.HgiLabel28.Text = "Motivo de Retiro"
        Me.HgiLabel28.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtMotivoRetiro
        '
        Me.TxtMotivoRetiro.Location = New System.Drawing.Point(574, 357)
        Me.TxtMotivoRetiro.Name = "TxtMotivoRetiro"
        Me.TxtMotivoRetiro.P_Defecto = CType(0, Byte)
        Me.TxtMotivoRetiro.P_HgiNavegar = Nothing
        Me.TxtMotivoRetiro.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMotivoRetiro.Properties.LinesCount = 6
        Me.TxtMotivoRetiro.Size = New System.Drawing.Size(217, 48)
        Me.TxtMotivoRetiro.TabIndex = 48
        '
        'HgiGroup4
        '
        Me.HgiGroup4.Controls.Add(Me.TxtDiasVacaciones)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel16)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasUltAno)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasAno)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel17)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel18)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasI)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasNomina)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel14)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel15)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasSem)
        Me.HgiGroup4.Controls.Add(Me.TxtDias)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel12)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel13)
        Me.HgiGroup4.Location = New System.Drawing.Point(574, 105)
        Me.HgiGroup4.Name = "HgiGroup4"
        Me.HgiGroup4.P_Edicion = 1
        Me.HgiGroup4.Size = New System.Drawing.Size(217, 103)
        Me.HgiGroup4.TabIndex = 26
        Me.HgiGroup4.TabStop = False
        Me.HgiGroup4.Text = "Dias"
        '
        'TxtDiasVacaciones
        '
        Me.TxtDiasVacaciones.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasVacaciones.EnterMoveNextControl = True
        Me.TxtDiasVacaciones.Location = New System.Drawing.Point(178, 59)
        Me.TxtDiasVacaciones.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDiasVacaciones.Name = "TxtDiasVacaciones"
        Me.TxtDiasVacaciones.P_Defecto = CType(0, Byte)
        Me.TxtDiasVacaciones.P_Edicion = 1
        Me.TxtDiasVacaciones.P_HgiNavegar = Nothing
        Me.TxtDiasVacaciones.P_Muestra = False
        Me.TxtDiasVacaciones.P_Tabla = ""
        Me.TxtDiasVacaciones.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasVacaciones.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDiasVacaciones.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasVacaciones.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasVacaciones.Properties.Appearance.Options.UseFont = True
        Me.TxtDiasVacaciones.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasVacaciones.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasVacaciones.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasVacaciones.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasVacaciones.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasVacaciones.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasVacaciones.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasVacaciones.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasVacaciones.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasVacaciones.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasVacaciones.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasVacaciones.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasVacaciones.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasVacaciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasVacaciones.Properties.Mask.EditMask = "n"
        Me.TxtDiasVacaciones.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasVacaciones.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasVacaciones.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasVacaciones.Size = New System.Drawing.Size(33, 20)
        Me.TxtDiasVacaciones.TabIndex = 24
        Me.TxtDiasVacaciones.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiLabel16
        '
        Me.HgiLabel16.Location = New System.Drawing.Point(115, 59)
        Me.HgiLabel16.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel16.Name = "HgiLabel16"
        Me.HgiLabel16.P_Defecto = CType(0, Byte)
        Me.HgiLabel16.P_Edicion = 1
        Me.HgiLabel16.Size = New System.Drawing.Size(53, 20)
        Me.HgiLabel16.TabIndex = 23
        Me.HgiLabel16.Text = "Vacaciones"
        Me.HgiLabel16.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDiasUltAno
        '
        Me.TxtDiasUltAno.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasUltAno.EnterMoveNextControl = True
        Me.TxtDiasUltAno.Location = New System.Drawing.Point(177, 37)
        Me.TxtDiasUltAno.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDiasUltAno.Name = "TxtDiasUltAno"
        Me.TxtDiasUltAno.P_Defecto = CType(0, Byte)
        Me.TxtDiasUltAno.P_Edicion = 1
        Me.TxtDiasUltAno.P_HgiNavegar = Nothing
        Me.TxtDiasUltAno.P_Muestra = False
        Me.TxtDiasUltAno.P_Tabla = ""
        Me.TxtDiasUltAno.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasUltAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDiasUltAno.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasUltAno.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasUltAno.Properties.Appearance.Options.UseFont = True
        Me.TxtDiasUltAno.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasUltAno.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasUltAno.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasUltAno.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasUltAno.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasUltAno.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasUltAno.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasUltAno.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasUltAno.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasUltAno.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasUltAno.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasUltAno.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasUltAno.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasUltAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasUltAno.Properties.Mask.EditMask = "n"
        Me.TxtDiasUltAno.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasUltAno.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasUltAno.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasUltAno.Size = New System.Drawing.Size(33, 20)
        Me.TxtDiasUltAno.TabIndex = 22
        Me.TxtDiasUltAno.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtDiasAno
        '
        Me.TxtDiasAno.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasAno.EnterMoveNextControl = True
        Me.TxtDiasAno.Location = New System.Drawing.Point(177, 16)
        Me.TxtDiasAno.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDiasAno.Name = "TxtDiasAno"
        Me.TxtDiasAno.P_Defecto = CType(0, Byte)
        Me.TxtDiasAno.P_Edicion = 1
        Me.TxtDiasAno.P_HgiNavegar = Nothing
        Me.TxtDiasAno.P_Muestra = False
        Me.TxtDiasAno.P_Tabla = ""
        Me.TxtDiasAno.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDiasAno.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasAno.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasAno.Properties.Appearance.Options.UseFont = True
        Me.TxtDiasAno.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasAno.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasAno.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasAno.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasAno.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasAno.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasAno.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasAno.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasAno.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasAno.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasAno.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasAno.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasAno.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasAno.Properties.Mask.EditMask = "n"
        Me.TxtDiasAno.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasAno.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasAno.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasAno.Size = New System.Drawing.Size(33, 20)
        Me.TxtDiasAno.TabIndex = 20
        Me.TxtDiasAno.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiLabel17
        '
        Me.HgiLabel17.Location = New System.Drawing.Point(114, 16)
        Me.HgiLabel17.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel17.Name = "HgiLabel17"
        Me.HgiLabel17.P_Defecto = CType(0, Byte)
        Me.HgiLabel17.P_Edicion = 1
        Me.HgiLabel17.Size = New System.Drawing.Size(19, 20)
        Me.HgiLabel17.TabIndex = 19
        Me.HgiLabel17.Text = "Año"
        Me.HgiLabel17.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel18
        '
        Me.HgiLabel18.Location = New System.Drawing.Point(114, 37)
        Me.HgiLabel18.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel18.Name = "HgiLabel18"
        Me.HgiLabel18.P_Defecto = CType(0, Byte)
        Me.HgiLabel18.P_Edicion = 1
        Me.HgiLabel18.Size = New System.Drawing.Size(39, 20)
        Me.HgiLabel18.TabIndex = 21
        Me.HgiLabel18.Text = "Ult. Año"
        Me.HgiLabel18.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDiasI
        '
        Me.TxtDiasI.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasI.EditValue = "0"
        Me.TxtDiasI.EnterMoveNextControl = True
        Me.TxtDiasI.Location = New System.Drawing.Point(70, 59)
        Me.TxtDiasI.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDiasI.Name = "TxtDiasI"
        Me.TxtDiasI.P_Defecto = CType(0, Byte)
        Me.TxtDiasI.P_Edicion = 1
        Me.TxtDiasI.P_HgiNavegar = Nothing
        Me.TxtDiasI.P_Muestra = False
        Me.TxtDiasI.P_Tabla = ""
        Me.TxtDiasI.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDiasI.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasI.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasI.Properties.Appearance.Options.UseFont = True
        Me.TxtDiasI.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasI.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasI.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasI.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasI.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasI.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasI.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasI.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasI.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasI.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasI.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasI.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasI.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasI.Properties.Mask.EditMask = "n"
        Me.TxtDiasI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasI.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasI.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasI.Size = New System.Drawing.Size(33, 20)
        Me.TxtDiasI.TabIndex = 18
        Me.TxtDiasI.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtDiasNomina
        '
        Me.TxtDiasNomina.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasNomina.EnterMoveNextControl = True
        Me.TxtDiasNomina.Location = New System.Drawing.Point(177, 81)
        Me.TxtDiasNomina.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDiasNomina.Name = "TxtDiasNomina"
        Me.TxtDiasNomina.P_Defecto = CType(0, Byte)
        Me.TxtDiasNomina.P_Edicion = 1
        Me.TxtDiasNomina.P_HgiNavegar = Nothing
        Me.TxtDiasNomina.P_Muestra = False
        Me.TxtDiasNomina.P_Tabla = ""
        Me.TxtDiasNomina.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasNomina.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDiasNomina.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasNomina.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasNomina.Properties.Appearance.Options.UseFont = True
        Me.TxtDiasNomina.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasNomina.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasNomina.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasNomina.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasNomina.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasNomina.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasNomina.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasNomina.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasNomina.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasNomina.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasNomina.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasNomina.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasNomina.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasNomina.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasNomina.Properties.Mask.EditMask = "n"
        Me.TxtDiasNomina.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasNomina.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasNomina.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasNomina.Size = New System.Drawing.Size(33, 20)
        Me.TxtDiasNomina.TabIndex = 16
        Me.TxtDiasNomina.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        Me.TxtDiasNomina.Visible = False
        '
        'HgiLabel14
        '
        Me.HgiLabel14.Location = New System.Drawing.Point(114, 83)
        Me.HgiLabel14.Name = "HgiLabel14"
        Me.HgiLabel14.P_Defecto = CType(0, Byte)
        Me.HgiLabel14.P_Edicion = 1
        Me.HgiLabel14.Size = New System.Drawing.Size(35, 13)
        Me.HgiLabel14.TabIndex = 15
        Me.HgiLabel14.Text = "Nomina"
        Me.HgiLabel14.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel14.Visible = False
        '
        'HgiLabel15
        '
        Me.HgiLabel15.Location = New System.Drawing.Point(7, 59)
        Me.HgiLabel15.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel15.Name = "HgiLabel15"
        Me.HgiLabel15.P_Defecto = CType(0, Byte)
        Me.HgiLabel15.P_Edicion = 1
        Me.HgiLabel15.Size = New System.Drawing.Size(49, 20)
        Me.HgiLabel15.TabIndex = 17
        Me.HgiLabel15.Text = "Indemniza"
        Me.HgiLabel15.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDiasSem
        '
        Me.TxtDiasSem.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasSem.EnterMoveNextControl = True
        Me.TxtDiasSem.Location = New System.Drawing.Point(69, 37)
        Me.TxtDiasSem.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDiasSem.Name = "TxtDiasSem"
        Me.TxtDiasSem.P_Defecto = CType(0, Byte)
        Me.TxtDiasSem.P_Edicion = 1
        Me.TxtDiasSem.P_HgiNavegar = Nothing
        Me.TxtDiasSem.P_Muestra = False
        Me.TxtDiasSem.P_Tabla = ""
        Me.TxtDiasSem.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasSem.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDiasSem.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasSem.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasSem.Properties.Appearance.Options.UseFont = True
        Me.TxtDiasSem.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasSem.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasSem.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasSem.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasSem.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasSem.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasSem.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasSem.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasSem.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasSem.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasSem.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasSem.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasSem.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasSem.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasSem.Properties.Mask.EditMask = "n"
        Me.TxtDiasSem.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasSem.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasSem.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasSem.Size = New System.Drawing.Size(33, 20)
        Me.TxtDiasSem.TabIndex = 14
        Me.TxtDiasSem.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtDias
        '
        Me.TxtDias.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDias.EnterMoveNextControl = True
        Me.TxtDias.Location = New System.Drawing.Point(69, 16)
        Me.TxtDias.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDias.Name = "TxtDias"
        Me.TxtDias.P_Defecto = CType(0, Byte)
        Me.TxtDias.P_Edicion = 1
        Me.TxtDias.P_HgiNavegar = Nothing
        Me.TxtDias.P_Muestra = False
        Me.TxtDias.P_Tabla = ""
        Me.TxtDias.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDias.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDias.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDias.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDias.Properties.Appearance.Options.UseFont = True
        Me.TxtDias.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDias.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDias.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDias.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDias.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDias.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDias.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDias.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDias.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDias.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDias.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDias.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDias.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDias.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDias.Properties.Mask.EditMask = "n"
        Me.TxtDias.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDias.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDias.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDias.Size = New System.Drawing.Size(33, 20)
        Me.TxtDias.TabIndex = 12
        Me.TxtDias.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiLabel12
        '
        Me.HgiLabel12.Location = New System.Drawing.Point(6, 16)
        Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel12.Name = "HgiLabel12"
        Me.HgiLabel12.P_Defecto = CType(0, Byte)
        Me.HgiLabel12.P_Edicion = 1
        Me.HgiLabel12.Size = New System.Drawing.Size(50, 20)
        Me.HgiLabel12.TabIndex = 11
        Me.HgiLabel12.Text = "Laborados"
        Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel13
        '
        Me.HgiLabel13.Location = New System.Drawing.Point(6, 37)
        Me.HgiLabel13.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel13.Name = "HgiLabel13"
        Me.HgiLabel13.P_Defecto = CType(0, Byte)
        Me.HgiLabel13.P_Edicion = 1
        Me.HgiLabel13.Size = New System.Drawing.Size(45, 20)
        Me.HgiLabel13.TabIndex = 13
        Me.HgiLabel13.Text = "Semestre"
        Me.HgiLabel13.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGroup3
        '
        Me.HgiGroup3.Controls.Add(Me.HgiLabel6)
        Me.HgiGroup3.Controls.Add(Me.TxtAnticipoAntIntCes)
        Me.HgiGroup3.Controls.Add(Me.TxtAnticipoAntCes)
        Me.HgiGroup3.Controls.Add(Me.TxtAnticipoIntCes)
        Me.HgiGroup3.Controls.Add(Me.TxtAnticipoCes)
        Me.HgiGroup3.Controls.Add(Me.TxtStrOtrosPagos)
        Me.HgiGroup3.Controls.Add(Me.TxtStrDeducciones)
        Me.HgiGroup3.Controls.Add(Me.TxtPromedioCesAnt)
        Me.HgiGroup3.Controls.Add(Me.TxtMesesPri)
        Me.HgiGroup3.Controls.Add(Me.TxtPromedioPrima)
        Me.HgiGroup3.Controls.Add(Me.TxtMesesVac)
        Me.HgiGroup3.Controls.Add(Me.TxtPromedioVac)
        Me.HgiGroup3.Controls.Add(Me.ChkIntCesantiasAnt)
        Me.HgiGroup3.Controls.Add(Me.ChkCesantiasAnt)
        Me.HgiGroup3.Controls.Add(Me.ChkIndemnizacion)
        Me.HgiGroup3.Controls.Add(Me.ChkSalario)
        Me.HgiGroup3.Controls.Add(Me.ChkPrima)
        Me.HgiGroup3.Controls.Add(Me.TxtTotal)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel27)
        Me.HgiGroup3.Controls.Add(Me.TxtDeducciones)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel26)
        Me.HgiGroup3.Controls.Add(Me.TxtOtros)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel25)
        Me.HgiGroup3.Controls.Add(Me.TxtInteresesAnt)
        Me.HgiGroup3.Controls.Add(Me.TxtCesantiasAnt)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel21)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel22)
        Me.HgiGroup3.Controls.Add(Me.TxtIndemnizacion)
        Me.HgiGroup3.Controls.Add(Me.TxtSalarios)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel23)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel24)
        Me.HgiGroup3.Controls.Add(Me.TxtPrima)
        Me.HgiGroup3.Controls.Add(Me.TxtVacaciones)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel19)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel20)
        Me.HgiGroup3.Controls.Add(Me.TxtMesesCes)
        Me.HgiGroup3.Controls.Add(Me.TxtPromedioCes)
        Me.HgiGroup3.Controls.Add(Me.TxtIntereses)
        Me.HgiGroup3.Controls.Add(Me.TxtCesantias)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel3)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel1)
        Me.HgiGroup3.Location = New System.Drawing.Point(10, 76)
        Me.HgiGroup3.Name = "HgiGroup3"
        Me.HgiGroup3.P_Edicion = 1
        Me.HgiGroup3.Size = New System.Drawing.Size(555, 304)
        Me.HgiGroup3.TabIndex = 25
        Me.HgiGroup3.TabStop = False
        Me.HgiGroup3.Text = "Datos de Liquidación y Promedios"
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Location = New System.Drawing.Point(464, 6)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(43, 13)
        Me.HgiLabel6.TabIndex = 56
        Me.HgiLabel6.Text = "Anticipos"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtAnticipoAntIntCes
        '
        Me.TxtAnticipoAntIntCes.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAnticipoAntIntCes.EnterMoveNextControl = True
        Me.TxtAnticipoAntIntCes.Location = New System.Drawing.Point(439, 170)
        Me.TxtAnticipoAntIntCes.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtAnticipoAntIntCes.Name = "TxtAnticipoAntIntCes"
        Me.TxtAnticipoAntIntCes.P_Defecto = CType(0, Byte)
        Me.TxtAnticipoAntIntCes.P_Edicion = 1
        Me.TxtAnticipoAntIntCes.P_HgiNavegar = Nothing
        Me.TxtAnticipoAntIntCes.P_Muestra = False
        Me.TxtAnticipoAntIntCes.P_Tabla = ""
        Me.TxtAnticipoAntIntCes.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAnticipoAntIntCes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtAnticipoAntIntCes.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipoAntIntCes.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAnticipoAntIntCes.Properties.Appearance.Options.UseFont = True
        Me.TxtAnticipoAntIntCes.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAnticipoAntIntCes.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAnticipoAntIntCes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipoAntIntCes.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAnticipoAntIntCes.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipoAntIntCes.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAnticipoAntIntCes.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAnticipoAntIntCes.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAnticipoAntIntCes.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAnticipoAntIntCes.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAnticipoAntIntCes.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAnticipoAntIntCes.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAnticipoAntIntCes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipoAntIntCes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAnticipoAntIntCes.Properties.Mask.EditMask = "n"
        Me.TxtAnticipoAntIntCes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtAnticipoAntIntCes.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtAnticipoAntIntCes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtAnticipoAntIntCes.Size = New System.Drawing.Size(98, 20)
        Me.TxtAnticipoAntIntCes.TabIndex = 50
        Me.TxtAnticipoAntIntCes.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtAnticipoAntCes
        '
        Me.TxtAnticipoAntCes.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAnticipoAntCes.EnterMoveNextControl = True
        Me.TxtAnticipoAntCes.Location = New System.Drawing.Point(439, 149)
        Me.TxtAnticipoAntCes.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtAnticipoAntCes.Name = "TxtAnticipoAntCes"
        Me.TxtAnticipoAntCes.P_Defecto = CType(0, Byte)
        Me.TxtAnticipoAntCes.P_Edicion = 1
        Me.TxtAnticipoAntCes.P_HgiNavegar = Nothing
        Me.TxtAnticipoAntCes.P_Muestra = False
        Me.TxtAnticipoAntCes.P_Tabla = ""
        Me.TxtAnticipoAntCes.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAnticipoAntCes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtAnticipoAntCes.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipoAntCes.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAnticipoAntCes.Properties.Appearance.Options.UseFont = True
        Me.TxtAnticipoAntCes.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAnticipoAntCes.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAnticipoAntCes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipoAntCes.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAnticipoAntCes.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipoAntCes.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAnticipoAntCes.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAnticipoAntCes.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAnticipoAntCes.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAnticipoAntCes.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAnticipoAntCes.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAnticipoAntCes.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAnticipoAntCes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipoAntCes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAnticipoAntCes.Properties.Mask.EditMask = "n"
        Me.TxtAnticipoAntCes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtAnticipoAntCes.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtAnticipoAntCes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtAnticipoAntCes.Size = New System.Drawing.Size(98, 20)
        Me.TxtAnticipoAntCes.TabIndex = 49
        Me.TxtAnticipoAntCes.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtAnticipoIntCes
        '
        Me.TxtAnticipoIntCes.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAnticipoIntCes.EnterMoveNextControl = True
        Me.TxtAnticipoIntCes.Location = New System.Drawing.Point(439, 41)
        Me.TxtAnticipoIntCes.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtAnticipoIntCes.Name = "TxtAnticipoIntCes"
        Me.TxtAnticipoIntCes.P_Defecto = CType(0, Byte)
        Me.TxtAnticipoIntCes.P_Edicion = 1
        Me.TxtAnticipoIntCes.P_HgiNavegar = Nothing
        Me.TxtAnticipoIntCes.P_Muestra = False
        Me.TxtAnticipoIntCes.P_Tabla = ""
        Me.TxtAnticipoIntCes.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAnticipoIntCes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtAnticipoIntCes.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipoIntCes.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAnticipoIntCes.Properties.Appearance.Options.UseFont = True
        Me.TxtAnticipoIntCes.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAnticipoIntCes.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAnticipoIntCes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipoIntCes.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAnticipoIntCes.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipoIntCes.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAnticipoIntCes.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAnticipoIntCes.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAnticipoIntCes.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAnticipoIntCes.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAnticipoIntCes.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAnticipoIntCes.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAnticipoIntCes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipoIntCes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAnticipoIntCes.Properties.Mask.EditMask = "n"
        Me.TxtAnticipoIntCes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtAnticipoIntCes.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtAnticipoIntCes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtAnticipoIntCes.Size = New System.Drawing.Size(98, 20)
        Me.TxtAnticipoIntCes.TabIndex = 48
        Me.TxtAnticipoIntCes.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtAnticipoCes
        '
        Me.TxtAnticipoCes.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAnticipoCes.EnterMoveNextControl = True
        Me.TxtAnticipoCes.Location = New System.Drawing.Point(439, 20)
        Me.TxtAnticipoCes.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtAnticipoCes.Name = "TxtAnticipoCes"
        Me.TxtAnticipoCes.P_Defecto = CType(0, Byte)
        Me.TxtAnticipoCes.P_Edicion = 1
        Me.TxtAnticipoCes.P_HgiNavegar = Nothing
        Me.TxtAnticipoCes.P_Muestra = False
        Me.TxtAnticipoCes.P_Tabla = ""
        Me.TxtAnticipoCes.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAnticipoCes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtAnticipoCes.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipoCes.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAnticipoCes.Properties.Appearance.Options.UseFont = True
        Me.TxtAnticipoCes.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAnticipoCes.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAnticipoCes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipoCes.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAnticipoCes.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAnticipoCes.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAnticipoCes.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAnticipoCes.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAnticipoCes.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAnticipoCes.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAnticipoCes.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAnticipoCes.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAnticipoCes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAnticipoCes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAnticipoCes.Properties.Mask.EditMask = "n"
        Me.TxtAnticipoCes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtAnticipoCes.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtAnticipoCes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtAnticipoCes.Size = New System.Drawing.Size(98, 20)
        Me.TxtAnticipoCes.TabIndex = 47
        Me.TxtAnticipoCes.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtStrOtrosPagos
        '
        Me.TxtStrOtrosPagos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtStrOtrosPagos.EnterMoveNextControl = True
        Me.TxtStrOtrosPagos.Location = New System.Drawing.Point(257, 191)
        Me.TxtStrOtrosPagos.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtStrOtrosPagos.Name = "TxtStrOtrosPagos"
        Me.TxtStrOtrosPagos.P_Defecto = CType(0, Byte)
        Me.TxtStrOtrosPagos.P_Edicion = 1
        Me.TxtStrOtrosPagos.P_HgiNavegar = Nothing
        Me.TxtStrOtrosPagos.P_Muestra = False
        Me.TxtStrOtrosPagos.P_Tabla = ""
        Me.TxtStrOtrosPagos.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtStrOtrosPagos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtStrOtrosPagos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtStrOtrosPagos.Properties.Appearance.Options.UseBackColor = True
        Me.TxtStrOtrosPagos.Properties.Appearance.Options.UseFont = True
        Me.TxtStrOtrosPagos.Properties.Appearance.Options.UseForeColor = True
        Me.TxtStrOtrosPagos.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtStrOtrosPagos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtStrOtrosPagos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtStrOtrosPagos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtStrOtrosPagos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtStrOtrosPagos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtStrOtrosPagos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtStrOtrosPagos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtStrOtrosPagos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtStrOtrosPagos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtStrOtrosPagos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtStrOtrosPagos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtStrOtrosPagos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtStrOtrosPagos.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtStrOtrosPagos.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtStrOtrosPagos.Size = New System.Drawing.Size(175, 20)
        Me.TxtStrOtrosPagos.TabIndex = 46
        Me.TxtStrOtrosPagos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtStrDeducciones
        '
        Me.TxtStrDeducciones.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtStrDeducciones.EnterMoveNextControl = True
        Me.TxtStrDeducciones.Location = New System.Drawing.Point(257, 231)
        Me.TxtStrDeducciones.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtStrDeducciones.Name = "TxtStrDeducciones"
        Me.TxtStrDeducciones.P_Defecto = CType(0, Byte)
        Me.TxtStrDeducciones.P_Edicion = 1
        Me.TxtStrDeducciones.P_HgiNavegar = Nothing
        Me.TxtStrDeducciones.P_Muestra = False
        Me.TxtStrDeducciones.P_Tabla = ""
        Me.TxtStrDeducciones.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtStrDeducciones.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtStrDeducciones.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtStrDeducciones.Properties.Appearance.Options.UseBackColor = True
        Me.TxtStrDeducciones.Properties.Appearance.Options.UseFont = True
        Me.TxtStrDeducciones.Properties.Appearance.Options.UseForeColor = True
        Me.TxtStrDeducciones.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtStrDeducciones.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtStrDeducciones.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtStrDeducciones.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtStrDeducciones.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtStrDeducciones.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtStrDeducciones.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtStrDeducciones.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtStrDeducciones.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtStrDeducciones.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtStrDeducciones.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtStrDeducciones.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtStrDeducciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtStrDeducciones.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtStrDeducciones.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtStrDeducciones.Size = New System.Drawing.Size(175, 20)
        Me.TxtStrDeducciones.TabIndex = 45
        Me.TxtStrDeducciones.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtPromedioCesAnt
        '
        Me.TxtPromedioCesAnt.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPromedioCesAnt.EnterMoveNextControl = True
        Me.TxtPromedioCesAnt.Location = New System.Drawing.Point(257, 149)
        Me.TxtPromedioCesAnt.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtPromedioCesAnt.Name = "TxtPromedioCesAnt"
        Me.TxtPromedioCesAnt.P_Defecto = CType(0, Byte)
        Me.TxtPromedioCesAnt.P_Edicion = 1
        Me.TxtPromedioCesAnt.P_HgiNavegar = Nothing
        Me.TxtPromedioCesAnt.P_Muestra = False
        Me.TxtPromedioCesAnt.P_Tabla = ""
        Me.TxtPromedioCesAnt.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPromedioCesAnt.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPromedioCesAnt.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedioCesAnt.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPromedioCesAnt.Properties.Appearance.Options.UseFont = True
        Me.TxtPromedioCesAnt.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPromedioCesAnt.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPromedioCesAnt.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedioCesAnt.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPromedioCesAnt.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedioCesAnt.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPromedioCesAnt.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPromedioCesAnt.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPromedioCesAnt.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPromedioCesAnt.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPromedioCesAnt.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPromedioCesAnt.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPromedioCesAnt.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedioCesAnt.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPromedioCesAnt.Properties.Mask.EditMask = "n"
        Me.TxtPromedioCesAnt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPromedioCesAnt.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPromedioCesAnt.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPromedioCesAnt.Size = New System.Drawing.Size(98, 20)
        Me.TxtPromedioCesAnt.TabIndex = 44
        Me.TxtPromedioCesAnt.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtMesesPri
        '
        Me.TxtMesesPri.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtMesesPri.EnterMoveNextControl = True
        Me.TxtMesesPri.Location = New System.Drawing.Point(361, 84)
        Me.TxtMesesPri.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtMesesPri.Name = "TxtMesesPri"
        Me.TxtMesesPri.P_Defecto = CType(0, Byte)
        Me.TxtMesesPri.P_Edicion = 1
        Me.TxtMesesPri.P_HgiNavegar = Nothing
        Me.TxtMesesPri.P_Muestra = False
        Me.TxtMesesPri.P_Tabla = ""
        Me.TxtMesesPri.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtMesesPri.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMesesPri.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtMesesPri.Properties.Appearance.Options.UseBackColor = True
        Me.TxtMesesPri.Properties.Appearance.Options.UseFont = True
        Me.TxtMesesPri.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMesesPri.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMesesPri.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMesesPri.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtMesesPri.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtMesesPri.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtMesesPri.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtMesesPri.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMesesPri.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtMesesPri.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMesesPri.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtMesesPri.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMesesPri.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMesesPri.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMesesPri.Properties.Mask.EditMask = "n"
        Me.TxtMesesPri.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMesesPri.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMesesPri.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMesesPri.Size = New System.Drawing.Size(57, 20)
        Me.TxtMesesPri.TabIndex = 43
        Me.TxtMesesPri.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtPromedioPrima
        '
        Me.TxtPromedioPrima.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPromedioPrima.EnterMoveNextControl = True
        Me.TxtPromedioPrima.Location = New System.Drawing.Point(257, 84)
        Me.TxtPromedioPrima.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtPromedioPrima.Name = "TxtPromedioPrima"
        Me.TxtPromedioPrima.P_Defecto = CType(0, Byte)
        Me.TxtPromedioPrima.P_Edicion = 1
        Me.TxtPromedioPrima.P_HgiNavegar = Nothing
        Me.TxtPromedioPrima.P_Muestra = False
        Me.TxtPromedioPrima.P_Tabla = ""
        Me.TxtPromedioPrima.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPromedioPrima.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPromedioPrima.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedioPrima.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPromedioPrima.Properties.Appearance.Options.UseFont = True
        Me.TxtPromedioPrima.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPromedioPrima.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPromedioPrima.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedioPrima.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPromedioPrima.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedioPrima.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPromedioPrima.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPromedioPrima.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPromedioPrima.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPromedioPrima.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPromedioPrima.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPromedioPrima.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPromedioPrima.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedioPrima.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPromedioPrima.Properties.Mask.EditMask = "n"
        Me.TxtPromedioPrima.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPromedioPrima.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPromedioPrima.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPromedioPrima.Size = New System.Drawing.Size(98, 20)
        Me.TxtPromedioPrima.TabIndex = 42
        Me.TxtPromedioPrima.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtMesesVac
        '
        Me.TxtMesesVac.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtMesesVac.EnterMoveNextControl = True
        Me.TxtMesesVac.Location = New System.Drawing.Point(361, 63)
        Me.TxtMesesVac.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtMesesVac.Name = "TxtMesesVac"
        Me.TxtMesesVac.P_Defecto = CType(0, Byte)
        Me.TxtMesesVac.P_Edicion = 1
        Me.TxtMesesVac.P_HgiNavegar = Nothing
        Me.TxtMesesVac.P_Muestra = False
        Me.TxtMesesVac.P_Tabla = ""
        Me.TxtMesesVac.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtMesesVac.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMesesVac.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtMesesVac.Properties.Appearance.Options.UseBackColor = True
        Me.TxtMesesVac.Properties.Appearance.Options.UseFont = True
        Me.TxtMesesVac.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMesesVac.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMesesVac.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMesesVac.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtMesesVac.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtMesesVac.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtMesesVac.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtMesesVac.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMesesVac.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtMesesVac.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMesesVac.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtMesesVac.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMesesVac.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMesesVac.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMesesVac.Properties.Mask.EditMask = "n"
        Me.TxtMesesVac.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMesesVac.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMesesVac.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMesesVac.Size = New System.Drawing.Size(57, 20)
        Me.TxtMesesVac.TabIndex = 41
        Me.TxtMesesVac.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtPromedioVac
        '
        Me.TxtPromedioVac.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPromedioVac.EnterMoveNextControl = True
        Me.TxtPromedioVac.Location = New System.Drawing.Point(257, 63)
        Me.TxtPromedioVac.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtPromedioVac.Name = "TxtPromedioVac"
        Me.TxtPromedioVac.P_Defecto = CType(0, Byte)
        Me.TxtPromedioVac.P_Edicion = 1
        Me.TxtPromedioVac.P_HgiNavegar = Nothing
        Me.TxtPromedioVac.P_Muestra = False
        Me.TxtPromedioVac.P_Tabla = ""
        Me.TxtPromedioVac.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPromedioVac.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPromedioVac.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedioVac.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPromedioVac.Properties.Appearance.Options.UseFont = True
        Me.TxtPromedioVac.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPromedioVac.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPromedioVac.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedioVac.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPromedioVac.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedioVac.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPromedioVac.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPromedioVac.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPromedioVac.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPromedioVac.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPromedioVac.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPromedioVac.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPromedioVac.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedioVac.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPromedioVac.Properties.Mask.EditMask = "n"
        Me.TxtPromedioVac.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPromedioVac.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPromedioVac.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPromedioVac.Size = New System.Drawing.Size(98, 20)
        Me.TxtPromedioVac.TabIndex = 40
        Me.TxtPromedioVac.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'ChkIntCesantiasAnt
        '
        Me.ChkIntCesantiasAnt.DeshabilitaM = True
        Me.ChkIntCesantiasAnt.Location = New System.Drawing.Point(236, 174)
        Me.ChkIntCesantiasAnt.Name = "ChkIntCesantiasAnt"
        Me.ChkIntCesantiasAnt.P_Edicion = 1
        Me.ChkIntCesantiasAnt.Properties.AutoHeight = False
        Me.ChkIntCesantiasAnt.Properties.AutoWidth = True
        Me.ChkIntCesantiasAnt.Properties.Caption = ""
        Me.ChkIntCesantiasAnt.Size = New System.Drawing.Size(19, 19)
        Me.ChkIntCesantiasAnt.TabIndex = 39
        '
        'ChkCesantiasAnt
        '
        Me.ChkCesantiasAnt.DeshabilitaM = True
        Me.ChkCesantiasAnt.Location = New System.Drawing.Point(236, 152)
        Me.ChkCesantiasAnt.Name = "ChkCesantiasAnt"
        Me.ChkCesantiasAnt.P_Edicion = 1
        Me.ChkCesantiasAnt.Properties.AutoHeight = False
        Me.ChkCesantiasAnt.Properties.AutoWidth = True
        Me.ChkCesantiasAnt.Properties.Caption = ""
        Me.ChkCesantiasAnt.Size = New System.Drawing.Size(19, 19)
        Me.ChkCesantiasAnt.TabIndex = 38
        '
        'ChkIndemnizacion
        '
        Me.ChkIndemnizacion.DeshabilitaM = True
        Me.ChkIndemnizacion.Location = New System.Drawing.Point(236, 132)
        Me.ChkIndemnizacion.Name = "ChkIndemnizacion"
        Me.ChkIndemnizacion.P_Edicion = 1
        Me.ChkIndemnizacion.Properties.AutoHeight = False
        Me.ChkIndemnizacion.Properties.AutoWidth = True
        Me.ChkIndemnizacion.Properties.Caption = ""
        Me.ChkIndemnizacion.Size = New System.Drawing.Size(19, 19)
        Me.ChkIndemnizacion.TabIndex = 37
        '
        'ChkSalario
        '
        Me.ChkSalario.DeshabilitaM = True
        Me.ChkSalario.Location = New System.Drawing.Point(236, 111)
        Me.ChkSalario.Name = "ChkSalario"
        Me.ChkSalario.P_Edicion = 1
        Me.ChkSalario.Properties.AutoHeight = False
        Me.ChkSalario.Properties.AutoWidth = True
        Me.ChkSalario.Properties.Caption = ""
        Me.ChkSalario.Size = New System.Drawing.Size(19, 19)
        Me.ChkSalario.TabIndex = 36
        Me.ChkSalario.Visible = False
        '
        'ChkPrima
        '
        Me.ChkPrima.DeshabilitaM = True
        Me.ChkPrima.EditValue = True
        Me.ChkPrima.Location = New System.Drawing.Point(236, 88)
        Me.ChkPrima.Name = "ChkPrima"
        Me.ChkPrima.P_Edicion = 1
        Me.ChkPrima.Properties.AutoHeight = False
        Me.ChkPrima.Properties.AutoWidth = True
        Me.ChkPrima.Properties.Caption = ""
        Me.ChkPrima.Size = New System.Drawing.Size(19, 19)
        Me.ChkPrima.TabIndex = 35
        '
        'TxtTotal
        '
        Me.TxtTotal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTotal.EnterMoveNextControl = True
        Me.TxtTotal.Location = New System.Drawing.Point(136, 272)
        Me.TxtTotal.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtTotal.Name = "TxtTotal"
        Me.TxtTotal.P_Defecto = CType(0, Byte)
        Me.TxtTotal.P_Edicion = 1
        Me.TxtTotal.P_HgiNavegar = Nothing
        Me.TxtTotal.P_Muestra = False
        Me.TxtTotal.P_Tabla = ""
        Me.TxtTotal.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTotal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTotal.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTotal.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTotal.Properties.Appearance.Options.UseFont = True
        Me.TxtTotal.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTotal.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTotal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTotal.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtTotal.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtTotal.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtTotal.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtTotal.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtTotal.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTotal.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTotal.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTotal.Properties.Mask.EditMask = "n"
        Me.TxtTotal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtTotal.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtTotal.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtTotal.Size = New System.Drawing.Size(98, 20)
        Me.TxtTotal.TabIndex = 34
        Me.TxtTotal.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel27
        '
        Me.HgiLabel27.Location = New System.Drawing.Point(17, 276)
        Me.HgiLabel27.Name = "HgiLabel27"
        Me.HgiLabel27.P_Defecto = CType(0, Byte)
        Me.HgiLabel27.P_Edicion = 1
        Me.HgiLabel27.Size = New System.Drawing.Size(51, 13)
        Me.HgiLabel27.TabIndex = 33
        Me.HgiLabel27.Text = "Valor Pago"
        Me.HgiLabel27.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDeducciones
        '
        Me.TxtDeducciones.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDeducciones.EnterMoveNextControl = True
        Me.TxtDeducciones.Location = New System.Drawing.Point(136, 230)
        Me.TxtDeducciones.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDeducciones.Name = "TxtDeducciones"
        Me.TxtDeducciones.P_Defecto = CType(0, Byte)
        Me.TxtDeducciones.P_Edicion = 1
        Me.TxtDeducciones.P_HgiNavegar = Nothing
        Me.TxtDeducciones.P_Muestra = False
        Me.TxtDeducciones.P_Tabla = ""
        Me.TxtDeducciones.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDeducciones.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDeducciones.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDeducciones.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDeducciones.Properties.Appearance.Options.UseFont = True
        Me.TxtDeducciones.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDeducciones.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDeducciones.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDeducciones.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDeducciones.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDeducciones.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDeducciones.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDeducciones.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDeducciones.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDeducciones.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDeducciones.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDeducciones.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDeducciones.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDeducciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDeducciones.Properties.Mask.EditMask = "n"
        Me.TxtDeducciones.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDeducciones.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDeducciones.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDeducciones.Size = New System.Drawing.Size(98, 20)
        Me.TxtDeducciones.TabIndex = 32
        Me.TxtDeducciones.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel26
        '
        Me.HgiLabel26.Location = New System.Drawing.Point(17, 234)
        Me.HgiLabel26.Name = "HgiLabel26"
        Me.HgiLabel26.P_Defecto = CType(0, Byte)
        Me.HgiLabel26.P_Edicion = 1
        Me.HgiLabel26.Size = New System.Drawing.Size(60, 13)
        Me.HgiLabel26.TabIndex = 31
        Me.HgiLabel26.Text = "Deducciones"
        Me.HgiLabel26.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtOtros
        '
        Me.TxtOtros.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtOtros.EnterMoveNextControl = True
        Me.TxtOtros.Location = New System.Drawing.Point(136, 192)
        Me.TxtOtros.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtOtros.Name = "TxtOtros"
        Me.TxtOtros.P_Defecto = CType(0, Byte)
        Me.TxtOtros.P_Edicion = 1
        Me.TxtOtros.P_HgiNavegar = Nothing
        Me.TxtOtros.P_Muestra = False
        Me.TxtOtros.P_Tabla = ""
        Me.TxtOtros.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtOtros.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtOtros.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtOtros.Properties.Appearance.Options.UseBackColor = True
        Me.TxtOtros.Properties.Appearance.Options.UseFont = True
        Me.TxtOtros.Properties.Appearance.Options.UseForeColor = True
        Me.TxtOtros.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtOtros.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtOtros.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtOtros.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtOtros.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtOtros.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtOtros.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtOtros.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtOtros.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtOtros.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtOtros.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtOtros.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtOtros.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtOtros.Properties.Mask.EditMask = "n"
        Me.TxtOtros.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtOtros.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtOtros.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtOtros.Size = New System.Drawing.Size(98, 20)
        Me.TxtOtros.TabIndex = 30
        Me.TxtOtros.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel25
        '
        Me.HgiLabel25.Location = New System.Drawing.Point(17, 197)
        Me.HgiLabel25.Name = "HgiLabel25"
        Me.HgiLabel25.P_Defecto = CType(0, Byte)
        Me.HgiLabel25.P_Edicion = 1
        Me.HgiLabel25.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel25.TabIndex = 29
        Me.HgiLabel25.Text = "Otros Pagos"
        Me.HgiLabel25.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtInteresesAnt
        '
        Me.TxtInteresesAnt.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtInteresesAnt.EnterMoveNextControl = True
        Me.TxtInteresesAnt.Location = New System.Drawing.Point(136, 170)
        Me.TxtInteresesAnt.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtInteresesAnt.Name = "TxtInteresesAnt"
        Me.TxtInteresesAnt.P_Defecto = CType(0, Byte)
        Me.TxtInteresesAnt.P_Edicion = 1
        Me.TxtInteresesAnt.P_HgiNavegar = Nothing
        Me.TxtInteresesAnt.P_Muestra = False
        Me.TxtInteresesAnt.P_Tabla = ""
        Me.TxtInteresesAnt.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtInteresesAnt.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtInteresesAnt.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtInteresesAnt.Properties.Appearance.Options.UseBackColor = True
        Me.TxtInteresesAnt.Properties.Appearance.Options.UseFont = True
        Me.TxtInteresesAnt.Properties.Appearance.Options.UseForeColor = True
        Me.TxtInteresesAnt.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtInteresesAnt.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtInteresesAnt.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtInteresesAnt.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtInteresesAnt.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtInteresesAnt.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtInteresesAnt.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtInteresesAnt.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtInteresesAnt.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtInteresesAnt.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtInteresesAnt.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtInteresesAnt.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtInteresesAnt.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtInteresesAnt.Properties.Mask.EditMask = "n"
        Me.TxtInteresesAnt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtInteresesAnt.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtInteresesAnt.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtInteresesAnt.Size = New System.Drawing.Size(98, 20)
        Me.TxtInteresesAnt.TabIndex = 28
        Me.TxtInteresesAnt.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtCesantiasAnt
        '
        Me.TxtCesantiasAnt.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtCesantiasAnt.EnterMoveNextControl = True
        Me.TxtCesantiasAnt.Location = New System.Drawing.Point(136, 149)
        Me.TxtCesantiasAnt.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtCesantiasAnt.Name = "TxtCesantiasAnt"
        Me.TxtCesantiasAnt.P_Defecto = CType(0, Byte)
        Me.TxtCesantiasAnt.P_Edicion = 1
        Me.TxtCesantiasAnt.P_HgiNavegar = Nothing
        Me.TxtCesantiasAnt.P_Muestra = False
        Me.TxtCesantiasAnt.P_Tabla = ""
        Me.TxtCesantiasAnt.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtCesantiasAnt.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCesantiasAnt.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCesantiasAnt.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCesantiasAnt.Properties.Appearance.Options.UseFont = True
        Me.TxtCesantiasAnt.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCesantiasAnt.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCesantiasAnt.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtCesantiasAnt.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtCesantiasAnt.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtCesantiasAnt.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtCesantiasAnt.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtCesantiasAnt.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtCesantiasAnt.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtCesantiasAnt.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtCesantiasAnt.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtCesantiasAnt.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtCesantiasAnt.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtCesantiasAnt.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtCesantiasAnt.Properties.Mask.EditMask = "n"
        Me.TxtCesantiasAnt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtCesantiasAnt.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtCesantiasAnt.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtCesantiasAnt.Size = New System.Drawing.Size(98, 20)
        Me.TxtCesantiasAnt.TabIndex = 26
        Me.TxtCesantiasAnt.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel21
        '
        Me.HgiLabel21.Location = New System.Drawing.Point(17, 151)
        Me.HgiLabel21.Name = "HgiLabel21"
        Me.HgiLabel21.P_Defecto = CType(0, Byte)
        Me.HgiLabel21.P_Edicion = 1
        Me.HgiLabel21.Size = New System.Drawing.Size(89, 13)
        Me.HgiLabel21.TabIndex = 25
        Me.HgiLabel21.Text = "Cesantias Año Ant"
        Me.HgiLabel21.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel22
        '
        Me.HgiLabel22.Location = New System.Drawing.Point(17, 174)
        Me.HgiLabel22.Name = "HgiLabel22"
        Me.HgiLabel22.P_Defecto = CType(0, Byte)
        Me.HgiLabel22.P_Edicion = 1
        Me.HgiLabel22.Size = New System.Drawing.Size(77, 13)
        Me.HgiLabel22.TabIndex = 27
        Me.HgiLabel22.Text = "Int Ces Año Ant"
        Me.HgiLabel22.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtIndemnizacion
        '
        Me.TxtIndemnizacion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtIndemnizacion.EnterMoveNextControl = True
        Me.TxtIndemnizacion.Location = New System.Drawing.Point(136, 127)
        Me.TxtIndemnizacion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtIndemnizacion.Name = "TxtIndemnizacion"
        Me.TxtIndemnizacion.P_Defecto = CType(0, Byte)
        Me.TxtIndemnizacion.P_Edicion = 1
        Me.TxtIndemnizacion.P_HgiNavegar = Nothing
        Me.TxtIndemnizacion.P_Muestra = False
        Me.TxtIndemnizacion.P_Tabla = ""
        Me.TxtIndemnizacion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtIndemnizacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtIndemnizacion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtIndemnizacion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtIndemnizacion.Properties.Appearance.Options.UseFont = True
        Me.TxtIndemnizacion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtIndemnizacion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtIndemnizacion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtIndemnizacion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtIndemnizacion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtIndemnizacion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtIndemnizacion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtIndemnizacion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtIndemnizacion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtIndemnizacion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtIndemnizacion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtIndemnizacion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtIndemnizacion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtIndemnizacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtIndemnizacion.Properties.Mask.EditMask = "n"
        Me.TxtIndemnizacion.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtIndemnizacion.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtIndemnizacion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtIndemnizacion.Size = New System.Drawing.Size(98, 20)
        Me.TxtIndemnizacion.TabIndex = 24
        Me.TxtIndemnizacion.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtSalarios
        '
        Me.TxtSalarios.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtSalarios.EnterMoveNextControl = True
        Me.TxtSalarios.Location = New System.Drawing.Point(136, 106)
        Me.TxtSalarios.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtSalarios.Name = "TxtSalarios"
        Me.TxtSalarios.P_Defecto = CType(0, Byte)
        Me.TxtSalarios.P_Edicion = 1
        Me.TxtSalarios.P_HgiNavegar = Nothing
        Me.TxtSalarios.P_Muestra = False
        Me.TxtSalarios.P_Tabla = ""
        Me.TxtSalarios.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtSalarios.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtSalarios.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtSalarios.Properties.Appearance.Options.UseBackColor = True
        Me.TxtSalarios.Properties.Appearance.Options.UseFont = True
        Me.TxtSalarios.Properties.Appearance.Options.UseForeColor = True
        Me.TxtSalarios.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtSalarios.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtSalarios.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtSalarios.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtSalarios.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtSalarios.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtSalarios.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtSalarios.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtSalarios.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtSalarios.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtSalarios.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtSalarios.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtSalarios.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtSalarios.Properties.Mask.EditMask = "n"
        Me.TxtSalarios.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtSalarios.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtSalarios.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtSalarios.Size = New System.Drawing.Size(98, 20)
        Me.TxtSalarios.TabIndex = 22
        Me.TxtSalarios.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        Me.TxtSalarios.Visible = False
        '
        'HgiLabel23
        '
        Me.HgiLabel23.Location = New System.Drawing.Point(17, 108)
        Me.HgiLabel23.Name = "HgiLabel23"
        Me.HgiLabel23.P_Defecto = CType(0, Byte)
        Me.HgiLabel23.P_Edicion = 1
        Me.HgiLabel23.Size = New System.Drawing.Size(77, 13)
        Me.HgiLabel23.TabIndex = 21
        Me.HgiLabel23.Text = "Salarios x Pagar"
        Me.HgiLabel23.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel23.Visible = False
        '
        'HgiLabel24
        '
        Me.HgiLabel24.Location = New System.Drawing.Point(17, 131)
        Me.HgiLabel24.Name = "HgiLabel24"
        Me.HgiLabel24.P_Defecto = CType(0, Byte)
        Me.HgiLabel24.P_Edicion = 1
        Me.HgiLabel24.Size = New System.Drawing.Size(68, 13)
        Me.HgiLabel24.TabIndex = 23
        Me.HgiLabel24.Text = "Indemnizacion"
        Me.HgiLabel24.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtPrima
        '
        Me.TxtPrima.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPrima.EnterMoveNextControl = True
        Me.TxtPrima.Location = New System.Drawing.Point(136, 84)
        Me.TxtPrima.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtPrima.Name = "TxtPrima"
        Me.TxtPrima.P_Defecto = CType(0, Byte)
        Me.TxtPrima.P_Edicion = 1
        Me.TxtPrima.P_HgiNavegar = Nothing
        Me.TxtPrima.P_Muestra = False
        Me.TxtPrima.P_Tabla = ""
        Me.TxtPrima.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPrima.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPrima.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPrima.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPrima.Properties.Appearance.Options.UseFont = True
        Me.TxtPrima.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPrima.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPrima.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrima.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPrima.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPrima.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPrima.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPrima.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPrima.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPrima.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPrima.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPrima.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPrima.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrima.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPrima.Properties.Mask.EditMask = "n"
        Me.TxtPrima.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPrima.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPrima.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPrima.Size = New System.Drawing.Size(98, 20)
        Me.TxtPrima.TabIndex = 20
        Me.TxtPrima.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtVacaciones
        '
        Me.TxtVacaciones.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVacaciones.EnterMoveNextControl = True
        Me.TxtVacaciones.Location = New System.Drawing.Point(136, 63)
        Me.TxtVacaciones.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVacaciones.Name = "TxtVacaciones"
        Me.TxtVacaciones.P_Defecto = CType(0, Byte)
        Me.TxtVacaciones.P_Edicion = 1
        Me.TxtVacaciones.P_HgiNavegar = Nothing
        Me.TxtVacaciones.P_Muestra = False
        Me.TxtVacaciones.P_Tabla = ""
        Me.TxtVacaciones.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtVacaciones.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVacaciones.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtVacaciones.Properties.Appearance.Options.UseBackColor = True
        Me.TxtVacaciones.Properties.Appearance.Options.UseFont = True
        Me.TxtVacaciones.Properties.Appearance.Options.UseForeColor = True
        Me.TxtVacaciones.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVacaciones.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVacaciones.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtVacaciones.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtVacaciones.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtVacaciones.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtVacaciones.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtVacaciones.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtVacaciones.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtVacaciones.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtVacaciones.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVacaciones.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVacaciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVacaciones.Properties.Mask.EditMask = "n"
        Me.TxtVacaciones.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVacaciones.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVacaciones.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVacaciones.Size = New System.Drawing.Size(98, 20)
        Me.TxtVacaciones.TabIndex = 18
        Me.TxtVacaciones.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel19
        '
        Me.HgiLabel19.Location = New System.Drawing.Point(17, 65)
        Me.HgiLabel19.Name = "HgiLabel19"
        Me.HgiLabel19.P_Defecto = CType(0, Byte)
        Me.HgiLabel19.P_Edicion = 1
        Me.HgiLabel19.Size = New System.Drawing.Size(53, 13)
        Me.HgiLabel19.TabIndex = 17
        Me.HgiLabel19.Text = "Vacaciones"
        Me.HgiLabel19.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel20
        '
        Me.HgiLabel20.Location = New System.Drawing.Point(17, 88)
        Me.HgiLabel20.Name = "HgiLabel20"
        Me.HgiLabel20.P_Defecto = CType(0, Byte)
        Me.HgiLabel20.P_Edicion = 1
        Me.HgiLabel20.Size = New System.Drawing.Size(86, 13)
        Me.HgiLabel20.TabIndex = 19
        Me.HgiLabel20.Text = "Prima de Servicios"
        Me.HgiLabel20.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtMesesCes
        '
        Me.TxtMesesCes.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtMesesCes.EnterMoveNextControl = True
        Me.TxtMesesCes.Location = New System.Drawing.Point(361, 20)
        Me.TxtMesesCes.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtMesesCes.Name = "TxtMesesCes"
        Me.TxtMesesCes.P_Defecto = CType(0, Byte)
        Me.TxtMesesCes.P_Edicion = 1
        Me.TxtMesesCes.P_HgiNavegar = Nothing
        Me.TxtMesesCes.P_Muestra = False
        Me.TxtMesesCes.P_Tabla = ""
        Me.TxtMesesCes.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtMesesCes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMesesCes.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtMesesCes.Properties.Appearance.Options.UseBackColor = True
        Me.TxtMesesCes.Properties.Appearance.Options.UseFont = True
        Me.TxtMesesCes.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMesesCes.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMesesCes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMesesCes.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtMesesCes.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtMesesCes.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtMesesCes.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtMesesCes.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMesesCes.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtMesesCes.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMesesCes.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtMesesCes.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMesesCes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMesesCes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMesesCes.Properties.Mask.EditMask = "n"
        Me.TxtMesesCes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMesesCes.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMesesCes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMesesCes.Size = New System.Drawing.Size(57, 20)
        Me.TxtMesesCes.TabIndex = 16
        Me.TxtMesesCes.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtPromedioCes
        '
        Me.TxtPromedioCes.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPromedioCes.EnterMoveNextControl = True
        Me.TxtPromedioCes.Location = New System.Drawing.Point(257, 20)
        Me.TxtPromedioCes.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtPromedioCes.Name = "TxtPromedioCes"
        Me.TxtPromedioCes.P_Defecto = CType(0, Byte)
        Me.TxtPromedioCes.P_Edicion = 1
        Me.TxtPromedioCes.P_HgiNavegar = Nothing
        Me.TxtPromedioCes.P_Muestra = False
        Me.TxtPromedioCes.P_Tabla = ""
        Me.TxtPromedioCes.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPromedioCes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPromedioCes.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedioCes.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPromedioCes.Properties.Appearance.Options.UseFont = True
        Me.TxtPromedioCes.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPromedioCes.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPromedioCes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedioCes.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPromedioCes.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedioCes.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPromedioCes.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPromedioCes.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPromedioCes.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPromedioCes.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPromedioCes.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPromedioCes.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPromedioCes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedioCes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPromedioCes.Properties.Mask.EditMask = "n"
        Me.TxtPromedioCes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPromedioCes.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPromedioCes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPromedioCes.Size = New System.Drawing.Size(98, 20)
        Me.TxtPromedioCes.TabIndex = 15
        Me.TxtPromedioCes.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtIntereses
        '
        Me.TxtIntereses.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtIntereses.EnterMoveNextControl = True
        Me.TxtIntereses.Location = New System.Drawing.Point(136, 41)
        Me.TxtIntereses.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtIntereses.Name = "TxtIntereses"
        Me.TxtIntereses.P_Defecto = CType(0, Byte)
        Me.TxtIntereses.P_Edicion = 1
        Me.TxtIntereses.P_HgiNavegar = Nothing
        Me.TxtIntereses.P_Muestra = False
        Me.TxtIntereses.P_Tabla = ""
        Me.TxtIntereses.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtIntereses.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtIntereses.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtIntereses.Properties.Appearance.Options.UseBackColor = True
        Me.TxtIntereses.Properties.Appearance.Options.UseFont = True
        Me.TxtIntereses.Properties.Appearance.Options.UseForeColor = True
        Me.TxtIntereses.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtIntereses.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtIntereses.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtIntereses.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtIntereses.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtIntereses.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtIntereses.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtIntereses.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtIntereses.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtIntereses.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtIntereses.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtIntereses.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtIntereses.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtIntereses.Properties.Mask.EditMask = "n"
        Me.TxtIntereses.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtIntereses.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtIntereses.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtIntereses.Size = New System.Drawing.Size(98, 20)
        Me.TxtIntereses.TabIndex = 14
        Me.TxtIntereses.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtCesantias
        '
        Me.TxtCesantias.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtCesantias.EnterMoveNextControl = True
        Me.TxtCesantias.Location = New System.Drawing.Point(136, 20)
        Me.TxtCesantias.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtCesantias.Name = "TxtCesantias"
        Me.TxtCesantias.P_Defecto = CType(0, Byte)
        Me.TxtCesantias.P_Edicion = 1
        Me.TxtCesantias.P_HgiNavegar = Nothing
        Me.TxtCesantias.P_Muestra = False
        Me.TxtCesantias.P_Tabla = ""
        Me.TxtCesantias.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtCesantias.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCesantias.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCesantias.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCesantias.Properties.Appearance.Options.UseFont = True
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
        Me.TxtCesantias.Size = New System.Drawing.Size(98, 20)
        Me.TxtCesantias.TabIndex = 12
        Me.TxtCesantias.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(17, 22)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(47, 13)
        Me.HgiLabel3.TabIndex = 11
        Me.HgiLabel3.Text = "Cesantias"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(17, 45)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(96, 13)
        Me.HgiLabel1.TabIndex = 13
        Me.HgiLabel1.Text = "Intereses Cesantias"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(180, 57)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = 1
        Me.HgiLabel7.Size = New System.Drawing.Size(75, 13)
        Me.HgiLabel7.TabIndex = 23
        Me.HgiLabel7.Text = "Aux Transporte"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtAuxTransporte
        '
        Me.TxtAuxTransporte.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAuxTransporte.EnterMoveNextControl = True
        Me.TxtAuxTransporte.Location = New System.Drawing.Point(293, 50)
        Me.TxtAuxTransporte.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtAuxTransporte.Name = "TxtAuxTransporte"
        Me.TxtAuxTransporte.P_Defecto = CType(0, Byte)
        Me.TxtAuxTransporte.P_Edicion = 1
        Me.TxtAuxTransporte.P_HgiNavegar = Nothing
        Me.TxtAuxTransporte.P_Muestra = False
        Me.TxtAuxTransporte.P_Tabla = ""
        Me.TxtAuxTransporte.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAuxTransporte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtAuxTransporte.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAuxTransporte.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAuxTransporte.Properties.Appearance.Options.UseFont = True
        Me.TxtAuxTransporte.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAuxTransporte.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAuxTransporte.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAuxTransporte.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAuxTransporte.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAuxTransporte.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAuxTransporte.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAuxTransporte.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAuxTransporte.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAuxTransporte.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAuxTransporte.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAuxTransporte.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAuxTransporte.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAuxTransporte.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAuxTransporte.Properties.Mask.EditMask = "n"
        Me.TxtAuxTransporte.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtAuxTransporte.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtAuxTransporte.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtAuxTransporte.Size = New System.Drawing.Size(98, 20)
        Me.TxtAuxTransporte.TabIndex = 24
        Me.TxtAuxTransporte.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel11
        '
        Me.HgiLabel11.Location = New System.Drawing.Point(7, 33)
        Me.HgiLabel11.Name = "HgiLabel11"
        Me.HgiLabel11.P_Defecto = CType(0, Byte)
        Me.HgiLabel11.P_Edicion = 1
        Me.HgiLabel11.Size = New System.Drawing.Size(43, 13)
        Me.HgiLabel11.TabIndex = 1
        Me.HgiLabel11.Text = "Contrato"
        Me.HgiLabel11.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtContrato
        '
        Me.TxtContrato.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtContrato.Enabled = False
        Me.TxtContrato.EnterMoveNextControl = True
        Me.TxtContrato.Location = New System.Drawing.Point(83, 26)
        Me.TxtContrato.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtContrato.Name = "TxtContrato"
        Me.TxtContrato.P_Defecto = CType(0, Byte)
        Me.TxtContrato.P_Edicion = 1
        Me.TxtContrato.P_HgiNavegar = Nothing
        Me.TxtContrato.P_Muestra = False
        Me.TxtContrato.P_Tabla = ""
        Me.TxtContrato.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtContrato.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtContrato.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtContrato.Properties.Appearance.Options.UseBackColor = True
        Me.TxtContrato.Properties.Appearance.Options.UseFont = True
        Me.TxtContrato.Properties.Appearance.Options.UseForeColor = True
        Me.TxtContrato.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtContrato.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtContrato.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtContrato.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtContrato.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtContrato.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtContrato.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtContrato.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtContrato.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtContrato.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtContrato.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtContrato.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtContrato.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtContrato.Properties.Mask.EditMask = "n"
        Me.TxtContrato.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtContrato.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtContrato.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtContrato.Size = New System.Drawing.Size(30, 20)
        Me.TxtContrato.TabIndex = 2
        Me.TxtContrato.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'DatUltimaNomina
        '
        Me.DatUltimaNomina.EditValue = Nothing
        Me.DatUltimaNomina.EnterMoveNextControl = True
        Me.DatUltimaNomina.Location = New System.Drawing.Point(488, 56)
        Me.DatUltimaNomina.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatUltimaNomina.Name = "DatUltimaNomina"
        Me.DatUltimaNomina.P_Defecto = CType(0, Byte)
        Me.DatUltimaNomina.P_HgiNavegar = Nothing
        Me.DatUltimaNomina.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatUltimaNomina.Properties.Appearance.Options.UseFont = True
        Me.DatUltimaNomina.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatUltimaNomina.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatUltimaNomina.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatUltimaNomina.Size = New System.Drawing.Size(78, 20)
        Me.DatUltimaNomina.TabIndex = 10
        Me.DatUltimaNomina.Visible = False
        '
        'HgiLabel10
        '
        Me.HgiLabel10.Location = New System.Drawing.Point(412, 63)
        Me.HgiLabel10.Name = "HgiLabel10"
        Me.HgiLabel10.P_Defecto = CType(0, Byte)
        Me.HgiLabel10.P_Edicion = 1
        Me.HgiLabel10.Size = New System.Drawing.Size(87, 13)
        Me.HgiLabel10.TabIndex = 9
        Me.HgiLabel10.Text = "Fec Ultima Nomina"
        Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel10.Visible = False
        '
        'HgiLabel9
        '
        Me.HgiLabel9.Location = New System.Drawing.Point(412, 10)
        Me.HgiLabel9.Name = "HgiLabel9"
        Me.HgiLabel9.P_Defecto = CType(0, Byte)
        Me.HgiLabel9.P_Edicion = 1
        Me.HgiLabel9.Size = New System.Drawing.Size(49, 13)
        Me.HgiLabel9.TabIndex = 7
        Me.HgiLabel9.Text = "Fec Retiro"
        Me.HgiLabel9.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaIngreso
        '
        Me.DatFechaIngreso.EditValue = Nothing
        Me.DatFechaIngreso.EnterMoveNextControl = True
        Me.DatFechaIngreso.Location = New System.Drawing.Point(83, 50)
        Me.DatFechaIngreso.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaIngreso.Name = "DatFechaIngreso"
        Me.DatFechaIngreso.P_Defecto = CType(0, Byte)
        Me.DatFechaIngreso.P_HgiNavegar = Nothing
        Me.DatFechaIngreso.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaIngreso.Properties.Appearance.Options.UseFont = True
        Me.DatFechaIngreso.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaIngreso.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaIngreso.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaIngreso.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaIngreso.TabIndex = 6
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Location = New System.Drawing.Point(7, 52)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = 1
        Me.HgiLabel8.Size = New System.Drawing.Size(57, 13)
        Me.HgiLabel8.TabIndex = 5
        Me.HgiLabel8.Text = "Fec Ingreso"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(180, 33)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(65, 13)
        Me.HgiLabel2.TabIndex = 1
        Me.HgiLabel2.Text = "Salario Básico"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtBasico
        '
        Me.TxtBasico.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtBasico.EnterMoveNextControl = True
        Me.TxtBasico.Location = New System.Drawing.Point(293, 26)
        Me.TxtBasico.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtBasico.Name = "TxtBasico"
        Me.TxtBasico.P_Defecto = CType(0, Byte)
        Me.TxtBasico.P_Edicion = 1
        Me.TxtBasico.P_HgiNavegar = Nothing
        Me.TxtBasico.P_Muestra = False
        Me.TxtBasico.P_Tabla = ""
        Me.TxtBasico.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtBasico.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtBasico.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtBasico.Properties.Appearance.Options.UseBackColor = True
        Me.TxtBasico.Properties.Appearance.Options.UseFont = True
        Me.TxtBasico.Properties.Appearance.Options.UseForeColor = True
        Me.TxtBasico.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtBasico.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtBasico.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtBasico.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtBasico.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtBasico.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtBasico.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtBasico.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtBasico.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtBasico.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtBasico.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtBasico.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtBasico.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtBasico.Properties.Mask.EditMask = "n"
        Me.TxtBasico.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtBasico.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtBasico.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtBasico.Size = New System.Drawing.Size(98, 20)
        Me.TxtBasico.TabIndex = 2
        Me.TxtBasico.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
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
        Me.TblEmpleado.Location = New System.Drawing.Point(10, 3)
        Me.TblEmpleado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleado.Name = "TblEmpleado"
        Me.TblEmpleado.P_Edicion = 1
        Me.TblEmpleado.P_STT = Nothing
        Me.TblEmpleado.P_Tooltip = Nothing
        Me.TblEmpleado.PReadOnly = False
        Me.TblEmpleado.Size = New System.Drawing.Size(381, 20)
        Me.TblEmpleado.TabIndex = 0
        Me.TblEmpleado.Tabla = "TblEmpleados"
        Me.TblEmpleado.titulo = "Empleado"
        '
        'CmdLiquidar1
        '
        Me.CmdLiquidar1.DeshabilitaM = True
        Me.CmdLiquidar1.Location = New System.Drawing.Point(856, 257)
        Me.CmdLiquidar1.Name = "CmdLiquidar1"
        Me.CmdLiquidar1.Oculta = False
        Me.CmdLiquidar1.P_Edicion = 1
        Me.CmdLiquidar1.Size = New System.Drawing.Size(108, 25)
        ToolTipItem3.Text = "Calcula los valores para la liquidación definitiva"
        SuperToolTip3.Items.Add(ToolTipItem3)
        Me.CmdLiquidar1.SuperTip = SuperToolTip3
        Me.CmdLiquidar1.TabIndex = 17
        Me.CmdLiquidar1.Text = "Calcular Liquidación"
        '
        'CmdGrabar1
        '
        Me.CmdGrabar1.DeshabilitaM = True
        Me.CmdGrabar1.Location = New System.Drawing.Point(856, 299)
        Me.CmdGrabar1.Name = "CmdGrabar1"
        Me.CmdGrabar1.Oculta = False
        Me.CmdGrabar1.P_Edicion = 1
        Me.CmdGrabar1.Size = New System.Drawing.Size(108, 25)
        ToolTipItem4.Text = "Guarda la información de la liquidación definitiva"
        SuperToolTip4.Items.Add(ToolTipItem4)
        Me.CmdGrabar1.SuperTip = SuperToolTip4
        Me.CmdGrabar1.TabIndex = 18
        Me.CmdGrabar1.Text = "Grabar"
        '
        'Grupo
        '
        Me.Grupo.Controls.Add(Me.DatFechaAC)
        Me.Grupo.Controls.Add(Me.HgiLabel5)
        Me.Grupo.Location = New System.Drawing.Point(681, 3)
        Me.Grupo.Name = "Grupo"
        Me.Grupo.P_Edicion = 1
        Me.Grupo.Size = New System.Drawing.Size(141, 46)
        Me.Grupo.TabIndex = 16
        Me.Grupo.TabStop = False
        Me.Grupo.Text = "Acumulados"
        '
        'DatFechaAC
        '
        Me.DatFechaAC.EditValue = Nothing
        Me.DatFechaAC.EnterMoveNextControl = True
        Me.DatFechaAC.Location = New System.Drawing.Point(53, 20)
        Me.DatFechaAC.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaAC.Name = "DatFechaAC"
        Me.DatFechaAC.P_Defecto = CType(0, Byte)
        Me.DatFechaAC.P_HgiNavegar = Nothing
        Me.DatFechaAC.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaAC.Properties.Appearance.Options.UseFont = True
        Me.DatFechaAC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaAC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaAC.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaAC.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaAC.TabIndex = 3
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
        Me.HgiGroup1.Location = New System.Drawing.Point(572, -1)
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
        'CmdAnular1
        '
        Me.CmdAnular1.DeshabilitaM = True
        Me.CmdAnular1.Location = New System.Drawing.Point(856, 369)
        Me.CmdAnular1.Name = "CmdAnular1"
        Me.CmdAnular1.Oculta = False
        Me.CmdAnular1.P_Edicion = 1
        Me.CmdAnular1.Size = New System.Drawing.Size(108, 25)
        ToolTipItem5.Text = "Elimina la liquidación definitiva"
        SuperToolTip5.Items.Add(ToolTipItem5)
        Me.CmdAnular1.SuperTip = SuperToolTip5
        Me.CmdAnular1.TabIndex = 47
        Me.CmdAnular1.Text = "Anular"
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
        'FrmPLiquidacionDef
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(984, 497)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPLiquidacionDef"
        Me.Opacity = 0R
        Me.Text = "Liquidación Definitiva de Prestaciones Sociales"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.ChkDiasLaborados.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatUltimaAno.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatUltimaAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecRetiro.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecRetiro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrLiqDef, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMotivoRetiro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup4.ResumeLayout(False)
        Me.HgiGroup4.PerformLayout()
        CType(Me.TxtDiasVacaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasUltAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasNomina.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasSem.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDias.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup3.ResumeLayout(False)
        Me.HgiGroup3.PerformLayout()
        CType(Me.TxtAnticipoAntIntCes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtAnticipoAntCes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtAnticipoIntCes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtAnticipoCes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtStrOtrosPagos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtStrDeducciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPromedioCesAnt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMesesPri.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPromedioPrima.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMesesVac.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPromedioVac.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkIntCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkIndemnizacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSalario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkPrima.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDeducciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtOtros.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtInteresesAnt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtCesantiasAnt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtIndemnizacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSalarios.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPrima.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVacaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMesesCes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPromedioCes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtIntereses.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtCesantias.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtAuxTransporte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtContrato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatUltimaNomina.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatUltimaNomina.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaIngreso.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaIngreso.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtBasico.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grupo.ResumeLayout(False)
        Me.Grupo.PerformLayout()
        CType(Me.DatFechaAC.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaAC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        CType(Me.RgTipoLiq.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
	Friend WithEvents RgTipoLiq As FworkHgi.HgiRadioGrupo
	Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
	Friend WithEvents DatFechaAC As FworkHgi.HgiFecha
	Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
	Friend WithEvents CmdGrabar1 As FworkHgi.HgiBoton
	Friend WithEvents CmdLiquidar1 As FworkHgi.HgiBoton
	Friend WithEvents TblEmpleado As FworkHgi.HgiComboTabla
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Friend WithEvents TxtBasico As FworkHgi.HgiText
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents TxtIntereses As FworkHgi.HgiText
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents TxtCesantias As FworkHgi.HgiText
	Friend WithEvents DatUltimaNomina As FworkHgi.HgiFecha
	Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel9 As FworkHgi.HgiLabel
	Friend WithEvents DatFechaIngreso As FworkHgi.HgiFecha
	Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
	Friend WithEvents HgiGroup3 As FworkHgi.HgiGroup
	Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
	Friend WithEvents TxtAuxTransporte As FworkHgi.HgiText
	Friend WithEvents HgiLabel11 As FworkHgi.HgiLabel
	Friend WithEvents TxtContrato As FworkHgi.HgiText
	Friend WithEvents HgiGroup4 As FworkHgi.HgiGroup
	Friend WithEvents TxtDiasSem As FworkHgi.HgiText
	Friend WithEvents TxtDias As FworkHgi.HgiText
	Friend WithEvents HgiLabel12 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel13 As FworkHgi.HgiLabel
	Friend WithEvents TxtDiasVacaciones As FworkHgi.HgiText
	Friend WithEvents HgiLabel16 As FworkHgi.HgiLabel
	Friend WithEvents TxtDiasUltAno As FworkHgi.HgiText
	Friend WithEvents TxtDiasAno As FworkHgi.HgiText
	Friend WithEvents HgiLabel17 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel18 As FworkHgi.HgiLabel
	Friend WithEvents TxtDiasI As FworkHgi.HgiText
	Friend WithEvents TxtDiasNomina As FworkHgi.HgiText
	Friend WithEvents HgiLabel14 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel15 As FworkHgi.HgiLabel
	Friend WithEvents TxtMesesCes As FworkHgi.HgiText
	Friend WithEvents TxtPromedioCes As FworkHgi.HgiText
	Friend WithEvents TxtPrima As FworkHgi.HgiText
	Friend WithEvents TxtVacaciones As FworkHgi.HgiText
	Friend WithEvents HgiLabel19 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel20 As FworkHgi.HgiLabel
	Friend WithEvents TxtInteresesAnt As FworkHgi.HgiText
	Friend WithEvents TxtCesantiasAnt As FworkHgi.HgiText
	Friend WithEvents HgiLabel21 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel22 As FworkHgi.HgiLabel
	Friend WithEvents TxtIndemnizacion As FworkHgi.HgiText
	Friend WithEvents TxtSalarios As FworkHgi.HgiText
	Friend WithEvents HgiLabel23 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel24 As FworkHgi.HgiLabel
	Friend WithEvents TxtDeducciones As FworkHgi.HgiText
	Friend WithEvents HgiLabel26 As FworkHgi.HgiLabel
	Friend WithEvents TxtOtros As FworkHgi.HgiText
	Friend WithEvents HgiLabel25 As FworkHgi.HgiLabel
	Friend WithEvents TxtTotal As FworkHgi.HgiText
	Friend WithEvents HgiLabel27 As FworkHgi.HgiLabel
	Friend WithEvents ChkSalario As FworkHgi.HgiCheck
	Friend WithEvents ChkPrima As FworkHgi.HgiCheck
	Friend WithEvents ChkIntCesantiasAnt As FworkHgi.HgiCheck
	Friend WithEvents ChkCesantiasAnt As FworkHgi.HgiCheck
	Friend WithEvents ChkIndemnizacion As FworkHgi.HgiCheck
	Friend WithEvents TxtMesesPri As FworkHgi.HgiText
	Friend WithEvents TxtPromedioPrima As FworkHgi.HgiText
	Friend WithEvents TxtMesesVac As FworkHgi.HgiText
	Friend WithEvents TxtPromedioVac As FworkHgi.HgiText
	Friend WithEvents TxtPromedioCesAnt As FworkHgi.HgiText
	Friend WithEvents TxtStrDeducciones As FworkHgi.HgiText
	Friend WithEvents TxtStrOtrosPagos As FworkHgi.HgiText
	Friend WithEvents CmdAnular1 As FworkHgi.HgiBoton
	Friend WithEvents HgiLabel28 As FworkHgi.HgiLabel
	Friend WithEvents TxtMotivoRetiro As FworkHgi.HgiMemoText
	Friend WithEvents CmdCargar As FworkHgi.HgiBoton
	Friend WithEvents DgrLiqDef As FworkHgi.HgiGrid
	Friend WithEvents CmdImprimir As FworkHgi.HgiImprimir
	Friend WithEvents Grupo As FworkHgi.HgiGroup
	Friend WithEvents DatFecRetiro As FworkHgi.HgiFecha
	Friend WithEvents CmdAcumulados As FworkHgi.HgiBoton
	Friend WithEvents DatUltimaAno As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents TxtAnticipoAntIntCes As FworkHgi.HgiText
    Friend WithEvents TxtAnticipoAntCes As FworkHgi.HgiText
    Friend WithEvents TxtAnticipoIntCes As FworkHgi.HgiText
    Friend WithEvents TxtAnticipoCes As FworkHgi.HgiText
    Friend WithEvents HgiLabel29 As HgiLabel
    Friend WithEvents ChkDiasLaborados As HgiCheck


End Class
