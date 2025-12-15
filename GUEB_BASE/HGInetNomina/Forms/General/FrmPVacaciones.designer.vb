Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPVacaciones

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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPVacaciones))
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.CmdCargarValor = New FworkHgi.HgiBoton()
        Me.DgrVacacionesDis = New FworkHgi.HgiGrid()
        Me.HgiLabel14 = New FworkHgi.HgiLabel()
        Me.TxtValorCom = New FworkHgi.HgiText()
        Me.HgiGroup5 = New FworkHgi.HgiGroup()
        Me.CmdNuevo = New FworkHgi.HgiBoton()
        Me.CmdLiquidar = New FworkHgi.HgiBoton()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.CmdImprimir = New FworkHgi.HgiBoton()
        Me.DatIngreso = New FworkHgi.HgiFecha()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.HgiGroup4 = New FworkHgi.HgiGroup()
        Me.TxtDiasPVac = New FworkHgi.HgiText()
        Me.TxtDiasVac = New FworkHgi.HgiText()
        Me.TxtDiasPDis1 = New FworkHgi.HgiText()
        Me.HgiLabel13 = New FworkHgi.HgiLabel()
        Me.TxtDiasPCom1 = New FworkHgi.HgiText()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.TxtDiasCom = New FworkHgi.HgiText()
        Me.TxtDiasDis = New FworkHgi.HgiText()
        Me.HgiLabel11 = New FworkHgi.HgiLabel()
        Me.HgiGroup3 = New FworkHgi.HgiGroup()
        Me.DatFinal = New FworkHgi.HgiFecha()
        Me.DatRegr = New FworkHgi.HgiFecha()
        Me.HgiLabel9 = New FworkHgi.HgiLabel()
        Me.HgiLabel12 = New FworkHgi.HgiLabel()
        Me.DatInicio = New FworkHgi.HgiFecha()
        Me.HgiLabel10 = New FworkHgi.HgiLabel()
        Me.DgrVacacionesCau1 = New FworkHgi.HgiGrid()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtValorDis = New FworkHgi.HgiText()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.TxtPromedio = New FworkHgi.HgiText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.TxtBasico = New FworkHgi.HgiText()
        Me.TblEmpleado = New FworkHgi.HgiComboTabla()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.DatFechaAF = New FworkHgi.HgiFecha()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.TxtMeses = New FworkHgi.HgiText()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.RgTipoLiq = New FworkHgi.HgiRadioGrupo()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal.SuspendLayout()
        CType(Me.DgrVacacionesDis, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtValorCom.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup5.SuspendLayout()
        CType(Me.DatIngreso.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatIngreso.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup4.SuspendLayout()
        CType(Me.TxtDiasPVac.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasVac.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasPDis1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasPCom1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasCom.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasDis.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup3.SuspendLayout()
        CType(Me.DatFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFinal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatRegr.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatRegr.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatInicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrVacacionesCau1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtValorDis.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPromedio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtBasico.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.DatFechaAF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaAF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMeses.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelPpal.Controls.Add(Me.CmdCargarValor)
        Me.PanelPpal.Controls.Add(Me.DgrVacacionesDis)
        Me.PanelPpal.Controls.Add(Me.HgiLabel14)
        Me.PanelPpal.Controls.Add(Me.TxtValorCom)
        Me.PanelPpal.Controls.Add(Me.HgiGroup5)
        Me.PanelPpal.Controls.Add(Me.DatIngreso)
        Me.PanelPpal.Controls.Add(Me.HgiLabel8)
        Me.PanelPpal.Controls.Add(Me.HgiGroup4)
        Me.PanelPpal.Controls.Add(Me.HgiGroup3)
        Me.PanelPpal.Controls.Add(Me.DgrVacacionesCau1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtValorDis)
        Me.PanelPpal.Controls.Add(Me.HgiLabel7)
        Me.PanelPpal.Controls.Add(Me.TxtPromedio)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.TxtBasico)
        Me.PanelPpal.Controls.Add(Me.TblEmpleado)
        Me.PanelPpal.Controls.Add(Me.HgiGroup2)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(2, 44)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(989, 389)
        Me.PanelPpal.TabIndex = 1
        '
        'CmdCargarValor
        '
        Me.CmdCargarValor.DeshabilitaM = True
        Me.CmdCargarValor.Location = New System.Drawing.Point(756, 0)
        Me.CmdCargarValor.Name = "CmdCargarValor"
        Me.CmdCargarValor.Oculta = False
        Me.CmdCargarValor.P_Edicion = 1
        Me.CmdCargarValor.Size = New System.Drawing.Size(102, 25)
        ToolTipItem1.Text = "Carga las Vacaciones en un periodo diferente al liquidado"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdCargarValor.SuperTip = SuperToolTip1
        Me.CmdCargarValor.TabIndex = 34
        Me.CmdCargarValor.Text = "Cargar Vacaciones"
        Me.CmdCargarValor.Visible = False
        '
        'DgrVacacionesDis
        '
        Me.DgrVacacionesDis.Adicionar = True
        Me.DgrVacacionesDis.AutoGuardar = False
        Me.DgrVacacionesDis.CamposAnt = True
        Me.DgrVacacionesDis.Defecto = True
        Me.DgrVacacionesDis.DesactivarEvento = False
        Me.DgrVacacionesDis.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrVacacionesDis.Location = New System.Drawing.Point(290, 121)
        Me.DgrVacacionesDis.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrVacacionesDis.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrVacacionesDis.MuestraGrupo = False
        Me.DgrVacacionesDis.MuestraTitulo = True
        Me.DgrVacacionesDis.Name = "DgrVacacionesDis"
        Me.DgrVacacionesDis.P_Edicion = 1
        Me.DgrVacacionesDis.Size = New System.Drawing.Size(407, 72)
        Me.DgrVacacionesDis.SoloLectura = False
        Me.DgrVacacionesDis.SoloLecturaW = False
        Me.DgrVacacionesDis.TabIndex = 32
        Me.DgrVacacionesDis.TeclaMaestro = True
        Me.DgrVacacionesDis.Titulo = "LIQUIDACION"
        Me.DgrVacacionesDis.ValidaCeros = True
        '
        'HgiLabel14
        '
        Me.HgiLabel14.Location = New System.Drawing.Point(7, 87)
        Me.HgiLabel14.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel14.Name = "HgiLabel14"
        Me.HgiLabel14.P_Defecto = CType(0, Byte)
        Me.HgiLabel14.P_Edicion = 1
        Me.HgiLabel14.Size = New System.Drawing.Size(61, 20)
        Me.HgiLabel14.TabIndex = 30
        Me.HgiLabel14.Text = "Vr Compens."
        Me.HgiLabel14.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtValorCom
        '
        Me.TxtValorCom.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtValorCom.EditValue = ""
        Me.TxtValorCom.EnterMoveNextControl = True
        Me.TxtValorCom.Location = New System.Drawing.Point(83, 87)
        Me.TxtValorCom.Name = "TxtValorCom"
        Me.TxtValorCom.P_Defecto = CType(0, Byte)
        Me.TxtValorCom.P_Edicion = 1
        Me.TxtValorCom.P_HgiNavegar = Nothing
        Me.TxtValorCom.P_Muestra = True
        Me.TxtValorCom.P_Tabla = ""
        Me.TxtValorCom.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtValorCom.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtValorCom.Properties.Appearance.Options.UseBackColor = True
        Me.TxtValorCom.Properties.Appearance.Options.UseForeColor = True
        Me.TxtValorCom.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtValorCom.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorCom.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtValorCom.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtValorCom.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtValorCom.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtValorCom.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtValorCom.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtValorCom.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtValorCom.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtValorCom.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtValorCom.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorCom.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtValorCom.Properties.Mask.EditMask = "n"
        Me.TxtValorCom.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtValorCom.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtValorCom.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtValorCom.Size = New System.Drawing.Size(98, 20)
        Me.TxtValorCom.TabIndex = 31
        Me.TxtValorCom.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiGroup5
        '
        Me.HgiGroup5.Controls.Add(Me.CmdNuevo)
        Me.HgiGroup5.Controls.Add(Me.CmdLiquidar)
        Me.HgiGroup5.Controls.Add(Me.CmdCargar)
        Me.HgiGroup5.Controls.Add(Me.CmdImprimir)
        Me.HgiGroup5.Location = New System.Drawing.Point(756, 24)
        Me.HgiGroup5.Name = "HgiGroup5"
        Me.HgiGroup5.P_Edicion = 1
        Me.HgiGroup5.Size = New System.Drawing.Size(224, 77)
        Me.HgiGroup5.TabIndex = 29
        Me.HgiGroup5.TabStop = False
        '
        'CmdNuevo
        '
        Me.CmdNuevo.DeshabilitaM = True
        Me.CmdNuevo.Location = New System.Drawing.Point(9, 15)
        Me.CmdNuevo.Name = "CmdNuevo"
        Me.CmdNuevo.Oculta = False
        Me.CmdNuevo.P_Edicion = 1
        Me.CmdNuevo.Size = New System.Drawing.Size(74, 25)
        Me.CmdNuevo.TabIndex = 33
        Me.CmdNuevo.Text = "Nuevo"
        '
        'CmdLiquidar
        '
        Me.CmdLiquidar.DeshabilitaM = True
        Me.CmdLiquidar.Location = New System.Drawing.Point(9, 42)
        Me.CmdLiquidar.Name = "CmdLiquidar"
        Me.CmdLiquidar.Oculta = False
        Me.CmdLiquidar.P_Edicion = 1
        Me.CmdLiquidar.Size = New System.Drawing.Size(74, 25)
        Me.CmdLiquidar.TabIndex = 17
        Me.CmdLiquidar.Text = "Liquidar"
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(110, 14)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = 1
        Me.CmdCargar.Size = New System.Drawing.Size(98, 25)
        ToolTipItem2.Text = "Carga Vacaciones Como novedades del periodo"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.CmdCargar.SuperTip = SuperToolTip2
        Me.CmdCargar.TabIndex = 18
        Me.CmdCargar.Text = "Cargar En Nómina"
        '
        'CmdImprimir
        '
        Me.CmdImprimir.DeshabilitaM = True
        Me.CmdImprimir.Location = New System.Drawing.Point(110, 42)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.Oculta = False
        Me.CmdImprimir.P_Edicion = 1
        Me.CmdImprimir.Size = New System.Drawing.Size(98, 25)
        Me.CmdImprimir.TabIndex = 20
        Me.CmdImprimir.Text = "Imprimir"
        '
        'DatIngreso
        '
        Me.DatIngreso.EditValue = Nothing
        Me.DatIngreso.EnterMoveNextControl = True
        Me.DatIngreso.Location = New System.Drawing.Point(607, 1)
        Me.DatIngreso.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatIngreso.Name = "DatIngreso"
        Me.DatIngreso.P_Defecto = CType(0, Byte)
        Me.DatIngreso.P_HgiNavegar = Nothing
        Me.DatIngreso.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatIngreso.Properties.Appearance.Options.UseFont = True
        Me.DatIngreso.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatIngreso.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatIngreso.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatIngreso.Size = New System.Drawing.Size(78, 20)
        Me.DatIngreso.TabIndex = 6
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Location = New System.Drawing.Point(531, 1)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = 1
        Me.HgiLabel8.Size = New System.Drawing.Size(57, 20)
        Me.HgiLabel8.TabIndex = 5
        Me.HgiLabel8.Text = "Fec Ingreso"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGroup4
        '
        Me.HgiGroup4.Controls.Add(Me.TxtDiasPVac)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasVac)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasPDis1)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel13)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasPCom1)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel3)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasCom)
        Me.HgiGroup4.Controls.Add(Me.TxtDiasDis)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel11)
        Me.HgiGroup4.Location = New System.Drawing.Point(287, 24)
        Me.HgiGroup4.Name = "HgiGroup4"
        Me.HgiGroup4.P_Edicion = 1
        Me.HgiGroup4.Size = New System.Drawing.Size(152, 80)
        Me.HgiGroup4.TabIndex = 28
        Me.HgiGroup4.TabStop = False
        Me.HgiGroup4.Text = "Dias"
        '
        'TxtDiasPVac
        '
        Me.TxtDiasPVac.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasPVac.EditValue = "0"
        Me.TxtDiasPVac.EnterMoveNextControl = True
        Me.TxtDiasPVac.Location = New System.Drawing.Point(108, 13)
        Me.TxtDiasPVac.Name = "TxtDiasPVac"
        Me.TxtDiasPVac.P_Defecto = CType(0, Byte)
        Me.TxtDiasPVac.P_Edicion = 1
        Me.TxtDiasPVac.P_HgiNavegar = Nothing
        Me.TxtDiasPVac.P_Muestra = True
        Me.TxtDiasPVac.P_Tabla = ""
        Me.TxtDiasPVac.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasPVac.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasPVac.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasPVac.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasPVac.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasPVac.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasPVac.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasPVac.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasPVac.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasPVac.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasPVac.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasPVac.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasPVac.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasPVac.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasPVac.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasPVac.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasPVac.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasPVac.Properties.Mask.EditMask = "n"
        Me.TxtDiasPVac.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasPVac.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasPVac.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasPVac.Size = New System.Drawing.Size(38, 20)
        Me.TxtDiasPVac.TabIndex = 29
        Me.TxtDiasPVac.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtDiasVac
        '
        Me.TxtDiasVac.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasVac.EditValue = "0"
        Me.TxtDiasVac.EnterMoveNextControl = True
        Me.TxtDiasVac.Location = New System.Drawing.Point(69, 13)
        Me.TxtDiasVac.Name = "TxtDiasVac"
        Me.TxtDiasVac.P_Defecto = CType(0, Byte)
        Me.TxtDiasVac.P_Edicion = 1
        Me.TxtDiasVac.P_HgiNavegar = Nothing
        Me.TxtDiasVac.P_Muestra = True
        Me.TxtDiasVac.P_Tabla = ""
        Me.TxtDiasVac.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasVac.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasVac.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasVac.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasVac.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasVac.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasVac.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasVac.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasVac.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasVac.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasVac.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasVac.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasVac.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasVac.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasVac.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasVac.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasVac.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasVac.Properties.Mask.EditMask = "n"
        Me.TxtDiasVac.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasVac.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasVac.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasVac.Size = New System.Drawing.Size(38, 20)
        Me.TxtDiasVac.TabIndex = 28
        Me.TxtDiasVac.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtDiasPDis1
        '
        Me.TxtDiasPDis1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasPDis1.EditValue = ""
        Me.TxtDiasPDis1.EnterMoveNextControl = True
        Me.TxtDiasPDis1.Location = New System.Drawing.Point(108, 34)
        Me.TxtDiasPDis1.Name = "TxtDiasPDis1"
        Me.TxtDiasPDis1.P_Defecto = CType(0, Byte)
        Me.TxtDiasPDis1.P_Edicion = 1
        Me.TxtDiasPDis1.P_HgiNavegar = Nothing
        Me.TxtDiasPDis1.P_Muestra = True
        Me.TxtDiasPDis1.P_Tabla = ""
        Me.TxtDiasPDis1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasPDis1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasPDis1.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasPDis1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasPDis1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasPDis1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasPDis1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasPDis1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasPDis1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasPDis1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasPDis1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasPDis1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasPDis1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasPDis1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasPDis1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasPDis1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasPDis1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasPDis1.Properties.Mask.EditMask = "n"
        Me.TxtDiasPDis1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasPDis1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasPDis1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasPDis1.Size = New System.Drawing.Size(38, 20)
        Me.TxtDiasPDis1.TabIndex = 27
        Me.TxtDiasPDis1.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiLabel13
        '
        Me.HgiLabel13.Location = New System.Drawing.Point(6, 55)
        Me.HgiLabel13.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel13.Name = "HgiLabel13"
        Me.HgiLabel13.P_Defecto = CType(0, Byte)
        Me.HgiLabel13.P_Edicion = 1
        Me.HgiLabel13.Size = New System.Drawing.Size(48, 20)
        Me.HgiLabel13.TabIndex = 25
        Me.HgiLabel13.Text = "Compens."
        Me.HgiLabel13.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDiasPCom1
        '
        Me.TxtDiasPCom1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasPCom1.EditValue = ""
        Me.TxtDiasPCom1.EnterMoveNextControl = True
        Me.TxtDiasPCom1.Location = New System.Drawing.Point(108, 55)
        Me.TxtDiasPCom1.Name = "TxtDiasPCom1"
        Me.TxtDiasPCom1.P_Defecto = CType(0, Byte)
        Me.TxtDiasPCom1.P_Edicion = 1
        Me.TxtDiasPCom1.P_HgiNavegar = Nothing
        Me.TxtDiasPCom1.P_Muestra = True
        Me.TxtDiasPCom1.P_Tabla = ""
        Me.TxtDiasPCom1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasPCom1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasPCom1.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasPCom1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasPCom1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasPCom1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasPCom1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasPCom1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasPCom1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasPCom1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasPCom1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasPCom1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasPCom1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasPCom1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasPCom1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasPCom1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasPCom1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasPCom1.Properties.Mask.EditMask = "n"
        Me.TxtDiasPCom1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasPCom1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasPCom1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasPCom1.Size = New System.Drawing.Size(38, 20)
        Me.TxtDiasPCom1.TabIndex = 12
        Me.TxtDiasPCom1.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 13)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(53, 20)
        Me.HgiLabel3.TabIndex = 11
        Me.HgiLabel3.Text = "Vacaciones"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDiasCom
        '
        Me.TxtDiasCom.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasCom.EditValue = "0"
        Me.TxtDiasCom.EnterMoveNextControl = True
        Me.TxtDiasCom.Location = New System.Drawing.Point(69, 55)
        Me.TxtDiasCom.Name = "TxtDiasCom"
        Me.TxtDiasCom.P_Defecto = CType(0, Byte)
        Me.TxtDiasCom.P_Edicion = 1
        Me.TxtDiasCom.P_HgiNavegar = Nothing
        Me.TxtDiasCom.P_Muestra = True
        Me.TxtDiasCom.P_Tabla = ""
        Me.TxtDiasCom.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasCom.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasCom.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasCom.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasCom.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasCom.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasCom.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasCom.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasCom.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasCom.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasCom.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasCom.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasCom.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasCom.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasCom.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasCom.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasCom.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasCom.Properties.Mask.EditMask = "n"
        Me.TxtDiasCom.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasCom.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasCom.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasCom.Size = New System.Drawing.Size(38, 20)
        Me.TxtDiasCom.TabIndex = 26
        Me.TxtDiasCom.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtDiasDis
        '
        Me.TxtDiasDis.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasDis.EditValue = "0"
        Me.TxtDiasDis.EnterMoveNextControl = True
        Me.TxtDiasDis.Location = New System.Drawing.Point(69, 34)
        Me.TxtDiasDis.Name = "TxtDiasDis"
        Me.TxtDiasDis.P_Defecto = CType(0, Byte)
        Me.TxtDiasDis.P_Edicion = 1
        Me.TxtDiasDis.P_HgiNavegar = Nothing
        Me.TxtDiasDis.P_Muestra = True
        Me.TxtDiasDis.P_Tabla = ""
        Me.TxtDiasDis.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasDis.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasDis.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasDis.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasDis.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasDis.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasDis.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasDis.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasDis.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasDis.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasDis.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasDis.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasDis.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasDis.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasDis.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasDis.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasDis.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasDis.Properties.Mask.EditMask = "n"
        Me.TxtDiasDis.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasDis.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasDis.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasDis.Size = New System.Drawing.Size(38, 20)
        Me.TxtDiasDis.TabIndex = 22
        Me.TxtDiasDis.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiLabel11
        '
        Me.HgiLabel11.Location = New System.Drawing.Point(6, 34)
        Me.HgiLabel11.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel11.Name = "HgiLabel11"
        Me.HgiLabel11.P_Defecto = CType(0, Byte)
        Me.HgiLabel11.P_Edicion = 1
        Me.HgiLabel11.Size = New System.Drawing.Size(55, 20)
        Me.HgiLabel11.TabIndex = 21
        Me.HgiLabel11.Text = "Disfrutados"
        Me.HgiLabel11.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGroup3
        '
        Me.HgiGroup3.Controls.Add(Me.DatFinal)
        Me.HgiGroup3.Controls.Add(Me.DatRegr)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel9)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel12)
        Me.HgiGroup3.Controls.Add(Me.DatInicio)
        Me.HgiGroup3.Controls.Add(Me.HgiLabel10)
        Me.HgiGroup3.Location = New System.Drawing.Point(461, 24)
        Me.HgiGroup3.Name = "HgiGroup3"
        Me.HgiGroup3.P_Edicion = 1
        Me.HgiGroup3.Size = New System.Drawing.Size(142, 79)
        Me.HgiGroup3.TabIndex = 27
        Me.HgiGroup3.TabStop = False
        Me.HgiGroup3.Text = "Fechas"
        '
        'DatFinal
        '
        Me.DatFinal.EditValue = Nothing
        Me.DatFinal.EnterMoveNextControl = True
        Me.DatFinal.Location = New System.Drawing.Point(59, 34)
        Me.DatFinal.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFinal.Name = "DatFinal"
        Me.DatFinal.P_Defecto = CType(0, Byte)
        Me.DatFinal.P_HgiNavegar = Nothing
        Me.DatFinal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFinal.Properties.Appearance.Options.UseFont = True
        Me.DatFinal.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFinal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFinal.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFinal.Size = New System.Drawing.Size(78, 20)
        Me.DatFinal.TabIndex = 10
        '
        'DatRegr
        '
        Me.DatRegr.EditValue = Nothing
        Me.DatRegr.EnterMoveNextControl = True
        Me.DatRegr.Location = New System.Drawing.Point(59, 55)
        Me.DatRegr.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatRegr.Name = "DatRegr"
        Me.DatRegr.P_Defecto = CType(0, Byte)
        Me.DatRegr.P_HgiNavegar = Nothing
        Me.DatRegr.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatRegr.Properties.Appearance.Options.UseFont = True
        Me.DatRegr.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatRegr.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatRegr.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatRegr.Size = New System.Drawing.Size(78, 20)
        Me.DatRegr.TabIndex = 24
        '
        'HgiLabel9
        '
        Me.HgiLabel9.Location = New System.Drawing.Point(6, 13)
        Me.HgiLabel9.MaximumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel9.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel9.Name = "HgiLabel9"
        Me.HgiLabel9.P_Defecto = CType(0, Byte)
        Me.HgiLabel9.P_Edicion = 1
        Me.HgiLabel9.Size = New System.Drawing.Size(25, 20)
        Me.HgiLabel9.TabIndex = 7
        Me.HgiLabel9.Text = "Inicio"
        Me.HgiLabel9.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel12
        '
        Me.HgiLabel12.Location = New System.Drawing.Point(6, 55)
        Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel12.Name = "HgiLabel12"
        Me.HgiLabel12.P_Defecto = CType(0, Byte)
        Me.HgiLabel12.P_Edicion = 1
        Me.HgiLabel12.Size = New System.Drawing.Size(40, 20)
        Me.HgiLabel12.TabIndex = 23
        Me.HgiLabel12.Text = "Regreso"
        Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatInicio
        '
        Me.DatInicio.EditValue = Nothing
        Me.DatInicio.EnterMoveNextControl = True
        Me.DatInicio.Location = New System.Drawing.Point(59, 13)
        Me.DatInicio.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatInicio.Name = "DatInicio"
        Me.DatInicio.P_Defecto = CType(0, Byte)
        Me.DatInicio.P_HgiNavegar = Nothing
        Me.DatInicio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatInicio.Properties.Appearance.Options.UseFont = True
        Me.DatInicio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatInicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatInicio.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatInicio.Size = New System.Drawing.Size(78, 20)
        Me.DatInicio.TabIndex = 8
        '
        'HgiLabel10
        '
        Me.HgiLabel10.Location = New System.Drawing.Point(6, 34)
        Me.HgiLabel10.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel10.Name = "HgiLabel10"
        Me.HgiLabel10.P_Defecto = CType(0, Byte)
        Me.HgiLabel10.P_Edicion = 1
        Me.HgiLabel10.Size = New System.Drawing.Size(22, 20)
        Me.HgiLabel10.TabIndex = 9
        Me.HgiLabel10.Text = "Final"
        Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrVacacionesCau1
        '
        Me.DgrVacacionesCau1.Adicionar = True
        Me.DgrVacacionesCau1.AutoGuardar = False
        Me.DgrVacacionesCau1.CamposAnt = True
        Me.DgrVacacionesCau1.Defecto = True
        Me.DgrVacacionesCau1.DesactivarEvento = False
        Me.DgrVacacionesCau1.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrVacacionesCau1.Location = New System.Drawing.Point(10, 121)
        Me.DgrVacacionesCau1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrVacacionesCau1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrVacacionesCau1.MuestraGrupo = False
        Me.DgrVacacionesCau1.MuestraTitulo = True
        Me.DgrVacacionesCau1.Name = "DgrVacacionesCau1"
        Me.DgrVacacionesCau1.P_Edicion = 1
        Me.DgrVacacionesCau1.Size = New System.Drawing.Size(265, 72)
        Me.DgrVacacionesCau1.SoloLectura = False
        Me.DgrVacacionesCau1.SoloLecturaW = False
        Me.DgrVacacionesCau1.TabIndex = 19
        Me.DgrVacacionesCau1.TeclaMaestro = True
        Me.DgrVacacionesCau1.Titulo = "CAUSADAS"
        Me.DgrVacacionesCau1.ValidaCeros = True
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(7, 66)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(63, 20)
        Me.HgiLabel1.TabIndex = 13
        Me.HgiLabel1.Text = "Vr Disfrutado"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtValorDis
        '
        Me.TxtValorDis.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtValorDis.EditValue = ""
        Me.TxtValorDis.EnterMoveNextControl = True
        Me.TxtValorDis.Location = New System.Drawing.Point(83, 66)
        Me.TxtValorDis.Name = "TxtValorDis"
        Me.TxtValorDis.P_Defecto = CType(0, Byte)
        Me.TxtValorDis.P_Edicion = 1
        Me.TxtValorDis.P_HgiNavegar = Nothing
        Me.TxtValorDis.P_Muestra = True
        Me.TxtValorDis.P_Tabla = ""
        Me.TxtValorDis.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtValorDis.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtValorDis.Properties.Appearance.Options.UseBackColor = True
        Me.TxtValorDis.Properties.Appearance.Options.UseForeColor = True
        Me.TxtValorDis.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtValorDis.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorDis.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtValorDis.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtValorDis.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtValorDis.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtValorDis.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtValorDis.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtValorDis.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtValorDis.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtValorDis.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtValorDis.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorDis.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtValorDis.Properties.Mask.EditMask = "n"
        Me.TxtValorDis.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtValorDis.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtValorDis.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtValorDis.Size = New System.Drawing.Size(98, 20)
        Me.TxtValorDis.TabIndex = 14
        Me.TxtValorDis.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(7, 45)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = 1
        Me.HgiLabel7.Size = New System.Drawing.Size(44, 20)
        Me.HgiLabel7.TabIndex = 3
        Me.HgiLabel7.Text = "Promedio"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtPromedio
        '
        Me.TxtPromedio.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPromedio.EditValue = ""
        Me.TxtPromedio.EnterMoveNextControl = True
        Me.TxtPromedio.Location = New System.Drawing.Point(83, 45)
        Me.TxtPromedio.Name = "TxtPromedio"
        Me.TxtPromedio.P_Defecto = CType(0, Byte)
        Me.TxtPromedio.P_Edicion = 1
        Me.TxtPromedio.P_HgiNavegar = Nothing
        Me.TxtPromedio.P_Muestra = True
        Me.TxtPromedio.P_Tabla = ""
        Me.TxtPromedio.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPromedio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedio.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPromedio.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPromedio.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPromedio.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPromedio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPromedio.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPromedio.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPromedio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPromedio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPromedio.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPromedio.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPromedio.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPromedio.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPromedio.Properties.Mask.EditMask = "n"
        Me.TxtPromedio.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPromedio.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPromedio.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPromedio.Size = New System.Drawing.Size(98, 20)
        Me.TxtPromedio.TabIndex = 4
        Me.TxtPromedio.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(7, 24)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(30, 20)
        Me.HgiLabel2.TabIndex = 1
        Me.HgiLabel2.Text = "Básico"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtBasico
        '
        Me.TxtBasico.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtBasico.EditValue = ""
        Me.TxtBasico.EnterMoveNextControl = True
        Me.TxtBasico.Location = New System.Drawing.Point(83, 24)
        Me.TxtBasico.Name = "TxtBasico"
        Me.TxtBasico.P_Defecto = CType(0, Byte)
        Me.TxtBasico.P_Edicion = 1
        Me.TxtBasico.P_HgiNavegar = Nothing
        Me.TxtBasico.P_Muestra = True
        Me.TxtBasico.P_Tabla = ""
        Me.TxtBasico.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtBasico.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtBasico.Properties.Appearance.Options.UseBackColor = True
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
        Me.TblEmpleado.Size = New System.Drawing.Size(500, 20)
        Me.TblEmpleado.TabIndex = 0
        Me.TblEmpleado.Tabla = "TblEmpleados"
        Me.TblEmpleado.titulo = "Empleado"
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.DatFechaAF)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel5)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel4)
        Me.HgiGroup2.Controls.Add(Me.TxtMeses)
        Me.HgiGroup2.Location = New System.Drawing.Point(609, 24)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = 1
        Me.HgiGroup2.Size = New System.Drawing.Size(141, 78)
        Me.HgiGroup2.TabIndex = 16
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Acumulados"
        '
        'DatFechaAF
        '
        Me.DatFechaAF.EditValue = Nothing
        Me.DatFechaAF.EnterMoveNextControl = True
        Me.DatFechaAF.Location = New System.Drawing.Point(53, 15)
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
        Me.HgiLabel5.Location = New System.Drawing.Point(11, 15)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(30, 20)
        Me.HgiLabel5.TabIndex = 2
        Me.HgiLabel5.Text = "Desde"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(11, 36)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(30, 20)
        Me.HgiLabel4.TabIndex = 4
        Me.HgiLabel4.Text = "Meses"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtMeses
        '
        Me.TxtMeses.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtMeses.EditValue = "6"
        Me.TxtMeses.EnterMoveNextControl = True
        Me.TxtMeses.Location = New System.Drawing.Point(53, 36)
        Me.TxtMeses.Name = "TxtMeses"
        Me.TxtMeses.P_Defecto = CType(0, Byte)
        Me.TxtMeses.P_Edicion = 1
        Me.TxtMeses.P_HgiNavegar = Nothing
        Me.TxtMeses.P_Muestra = True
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
        Me.TxtMeses.Properties.Mask.EditMask = "n"
        Me.TxtMeses.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMeses.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMeses.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMeses.Size = New System.Drawing.Size(25, 20)
        Me.TxtMeses.TabIndex = 5
        Me.TxtMeses.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.RgTipoLiq)
        Me.HgiGroup1.Location = New System.Drawing.Point(183, 24)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = 1
        Me.HgiGroup1.Size = New System.Drawing.Size(103, 80)
        Me.HgiGroup1.TabIndex = 15
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Salario Base"
        '
        'RgTipoLiq
        '
        Me.RgTipoLiq.DeshabilitaM = True
        Me.RgTipoLiq.EditValue = 1
        Me.RgTipoLiq.Location = New System.Drawing.Point(6, 15)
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
        Me.PanelTitulo.Size = New System.Drawing.Size(989, 35)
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
        'FrmPVacaciones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(994, 437)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPVacaciones"
        Me.Opacity = 0R
        Me.Text = "Liquidación de Vacaciones"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.DgrVacacionesDis, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtValorCom.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup5.ResumeLayout(False)
        CType(Me.DatIngreso.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatIngreso.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup4.ResumeLayout(False)
        Me.HgiGroup4.PerformLayout()
        CType(Me.TxtDiasPVac.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasVac.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasPDis1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasPCom1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasCom.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasDis.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup3.ResumeLayout(False)
        Me.HgiGroup3.PerformLayout()
        CType(Me.DatFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFinal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatRegr.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatRegr.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatInicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrVacacionesCau1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtValorDis.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPromedio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtBasico.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup2.ResumeLayout(False)
        Me.HgiGroup2.PerformLayout()
        CType(Me.DatFechaAF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaAF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMeses.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TxtMeses As FworkHgi.HgiText
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents DatFechaAF As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents CmdLiquidar As FworkHgi.HgiBoton
    Friend WithEvents TblEmpleado As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents TxtPromedio As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtBasico As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtValorDis As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents TxtDiasPCom1 As FworkHgi.HgiText
    Friend WithEvents DatFinal As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
    Friend WithEvents DatInicio As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel9 As FworkHgi.HgiLabel
    Friend WithEvents DatIngreso As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
    Friend WithEvents DgrVacacionesCau1 As FworkHgi.HgiGrid
    Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel11 As FworkHgi.HgiLabel
    Friend WithEvents TxtDiasDis As FworkHgi.HgiText
    Friend WithEvents DatRegr As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel12 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel13 As FworkHgi.HgiLabel
    Friend WithEvents TxtDiasCom As FworkHgi.HgiText
    Friend WithEvents HgiGroup3 As FworkHgi.HgiGroup
    Friend WithEvents HgiGroup4 As FworkHgi.HgiGroup
    Friend WithEvents HgiGroup5 As FworkHgi.HgiGroup
    Friend WithEvents TxtDiasPDis1 As FworkHgi.HgiText
    Friend WithEvents HgiLabel14 As FworkHgi.HgiLabel
    Friend WithEvents TxtValorCom As FworkHgi.HgiText
    Friend WithEvents TxtDiasPVac As FworkHgi.HgiText
    Friend WithEvents TxtDiasVac As FworkHgi.HgiText
    Friend WithEvents DgrVacacionesDis As FworkHgi.HgiGrid
	Friend WithEvents CmdNuevo As FworkHgi.HgiBoton
	Friend WithEvents CmdCargarValor As FworkHgi.HgiBoton


End Class
