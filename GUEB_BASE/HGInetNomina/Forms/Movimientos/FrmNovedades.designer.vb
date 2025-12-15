Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmNovedades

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmNovedades))
        Me.GrGrupo = New System.Windows.Forms.GroupBox()
        Me.OptPeriodo = New System.Windows.Forms.RadioButton()
        Me.OptGeneral = New System.Windows.Forms.RadioButton()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPPal = New Dna2.Forms.AlphaGradientPanel()
        Me.TabGeneral = New FworkHgi.HgiTab()
        Me.TabEmpleados = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.TblPpal = New FworkHgi.HgiComboTabla()
        Me.TabTurnos = New DevExpress.XtraTab.XtraTabPage()
        Me.CboTurno = New FworkHgi.HgiComboTabla()
        Me.DgrTurno = New FworkHgi.HgiGrid()
        Me.CmdGenerar = New DevExpress.XtraEditors.SimpleButton()
        Me.ChkSoloFecha = New FworkHgi.HgiCheck()
        Me.LblFecha = New FworkHgi.HgiLabel()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.TblSecu2 = New FworkHgi.HgiComboTabla()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.TblSucursal1 = New FworkHgi.HgiComboTabla()
        Me.TblSecu1 = New FworkHgi.HgiComboTabla()
        Me.GrGrupo.SuspendLayout()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPPal.SuspendLayout()
        CType(Me.TabGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabGeneral.SuspendLayout()
        Me.TabEmpleados.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabTurnos.SuspendLayout()
        CType(Me.DgrTurno, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSoloFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GrGrupo
        '
        Me.GrGrupo.Controls.Add(Me.OptPeriodo)
        Me.GrGrupo.Controls.Add(Me.OptGeneral)
        Me.GrGrupo.Location = New System.Drawing.Point(3, 0)
        Me.GrGrupo.Name = "GrGrupo"
        Me.GrGrupo.Size = New System.Drawing.Size(166, 37)
        Me.GrGrupo.TabIndex = 1
        Me.GrGrupo.TabStop = False
        '
        'OptPeriodo
        '
        Me.OptPeriodo.AutoSize = True
        Me.OptPeriodo.Checked = True
        Me.OptPeriodo.Location = New System.Drawing.Point(6, 14)
        Me.OptPeriodo.Name = "OptPeriodo"
        Me.OptPeriodo.Size = New System.Drawing.Size(79, 17)
        Me.OptPeriodo.TabIndex = 2
        Me.OptPeriodo.TabStop = True
        Me.OptPeriodo.Text = "Del Periodo"
        Me.OptPeriodo.UseVisualStyleBackColor = True
        '
        'OptGeneral
        '
        Me.OptGeneral.AutoSize = True
        Me.OptGeneral.Location = New System.Drawing.Point(92, 14)
        Me.OptGeneral.Name = "OptGeneral"
        Me.OptGeneral.Size = New System.Drawing.Size(62, 17)
        Me.OptGeneral.TabIndex = 2
        Me.OptGeneral.TabStop = True
        Me.OptGeneral.Text = "General"
        Me.OptGeneral.UseVisualStyleBackColor = True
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
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(678, 35)
        Me.PanelTitulo.TabIndex = 0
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
        Me.LblTitulo.Size = New System.Drawing.Size(205, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Titulo"
        '
        'PanelPPal
        '
        Me.PanelPPal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPPal.Border = True
        Me.PanelPPal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPPal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPPal.Controls.Add(Me.TabGeneral)
        Me.PanelPPal.Controls.Add(Me.CmdGenerar)
        Me.PanelPPal.Controls.Add(Me.ChkSoloFecha)
        Me.PanelPPal.Controls.Add(Me.LblFecha)
        Me.PanelPPal.Controls.Add(Me.DatFecha)
        Me.PanelPPal.Controls.Add(Me.TblSecu2)
        Me.PanelPPal.Controls.Add(Me.TblSubCCosto)
        Me.PanelPPal.Controls.Add(Me.TblCCosto)
        Me.PanelPPal.Controls.Add(Me.TblSucursal1)
        Me.PanelPPal.Controls.Add(Me.TblSecu1)
        Me.PanelPPal.Controls.Add(Me.GrGrupo)
        Me.PanelPPal.CornerRadius = 20
        Me.PanelPPal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPPal.Gradient = True
        Me.PanelPPal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPPal.GradientOffset = 1.0!
        Me.PanelPPal.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPPal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPPal.Grayscale = False
        Me.PanelPPal.Image = Nothing
        Me.PanelPPal.ImageAlpha = 75
        Me.PanelPPal.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPPal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPPal.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPPal.Location = New System.Drawing.Point(1, 39)
        Me.PanelPPal.Name = "PanelPPal"
        Me.PanelPPal.Rounded = True
        Me.PanelPPal.Size = New System.Drawing.Size(678, 376)
        Me.PanelPPal.TabIndex = 25
        '
        'TabGeneral
        '
        Me.TabGeneral.Location = New System.Drawing.Point(3, 40)
        Me.TabGeneral.Name = "TabGeneral"
        Me.TabGeneral.SelectedTabPage = Me.TabEmpleados
        Me.TabGeneral.Size = New System.Drawing.Size(666, 246)
        Me.TabGeneral.TabIndex = 137
        Me.TabGeneral.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.TabEmpleados, Me.TabTurnos})
        Me.TabGeneral.TabStop = False
        '
        'TabEmpleados
        '
        Me.TabEmpleados.Controls.Add(Me.HgiGrid1)
        Me.TabEmpleados.Controls.Add(Me.TblPpal)
        Me.TabEmpleados.Name = "TabEmpleados"
        Me.TabEmpleados.Size = New System.Drawing.Size(661, 220)
        Me.TabEmpleados.Tag = -1
        Me.TabEmpleados.Text = "Empleados"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.DesactivarEvento = False
        Me.HgiGrid1.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(7, 31)
        Me.HgiGrid1.LookAndFeel.SkinName = "Black"
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.Size = New System.Drawing.Size(163, 99)
        Me.HgiGrid1.SoloLectura = False
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 6
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'TblPpal
        '
        Me.TblPpal._EsConsulta = False
        Me.TblPpal._EsGrid = False
        Me.TblPpal._EsPersonaliza = False
        Me.TblPpal._EsTactil = False
        Me.TblPpal.BackColor = System.Drawing.Color.Transparent
        Me.TblPpal.CampoClave1 = Nothing
        Me.TblPpal.CampoDes = Nothing
        Me.TblPpal.Location = New System.Drawing.Point(4, 3)
        Me.TblPpal.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblPpal.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblPpal.Name = "TblPpal"
        Me.TblPpal.P_Edicion = 1
        Me.TblPpal.P_STT = Nothing
        Me.TblPpal.P_Tooltip = Nothing
        Me.TblPpal.PReadOnly = False
        Me.TblPpal.Size = New System.Drawing.Size(409, 22)
        Me.TblPpal.TabIndex = 5
        Me.TblPpal.Tabla = "TblEmpleados"
        Me.TblPpal.titulo = "&Empleado"
        '
        'TabTurnos
        '
        Me.TabTurnos.Controls.Add(Me.CboTurno)
        Me.TabTurnos.Controls.Add(Me.DgrTurno)
        Me.TabTurnos.Name = "TabTurnos"
        Me.TabTurnos.Size = New System.Drawing.Size(661, 220)
        Me.TabTurnos.Tag = -1
        Me.TabTurnos.Text = "Turnos"
        '
        'CboTurno
        '
        Me.CboTurno._EsConsulta = False
        Me.CboTurno._EsGrid = False
        Me.CboTurno._EsPersonaliza = False
        Me.CboTurno._EsTactil = False
        Me.CboTurno.BackColor = System.Drawing.Color.Transparent
        Me.CboTurno.CampoClave1 = Nothing
        Me.CboTurno.CampoDes = Nothing
        Me.CboTurno.Location = New System.Drawing.Point(7, 3)
        Me.CboTurno.MaximumSize = New System.Drawing.Size(500, 24)
        Me.CboTurno.MinimumSize = New System.Drawing.Size(334, 20)
        Me.CboTurno.Name = "CboTurno"
        Me.CboTurno.P_Edicion = 1
        Me.CboTurno.P_STT = Nothing
        Me.CboTurno.P_Tooltip = Nothing
        Me.CboTurno.PReadOnly = False
        Me.CboTurno.Size = New System.Drawing.Size(409, 22)
        Me.CboTurno.TabIndex = 12
        Me.CboTurno.Tabla = "TblTurnos"
        Me.CboTurno.titulo = "Turno"
        '
        'DgrTurno
        '
        Me.DgrTurno.Adicionar = True
        Me.DgrTurno.AutoGuardar = False
        Me.DgrTurno.CamposAnt = True
        Me.DgrTurno.Defecto = True
        Me.DgrTurno.DesactivarEvento = False
        Me.DgrTurno.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrTurno.Location = New System.Drawing.Point(7, 31)
        Me.DgrTurno.LookAndFeel.SkinName = "Black"
        Me.DgrTurno.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrTurno.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrTurno.MuestraGrupo = False
        Me.DgrTurno.MuestraTitulo = False
        Me.DgrTurno.Name = "DgrTurno"
        Me.DgrTurno.P_Edicion = 1
        Me.DgrTurno.Size = New System.Drawing.Size(194, 135)
        Me.DgrTurno.SoloLectura = False
        Me.DgrTurno.SoloLecturaW = False
        Me.DgrTurno.TabIndex = 13
        Me.DgrTurno.TeclaMaestro = False
        Me.DgrTurno.Titulo = Nothing
        Me.DgrTurno.ValidaCeros = True
        '
        'CmdGenerar
        '
        Me.CmdGenerar.Location = New System.Drawing.Point(454, 12)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Size = New System.Drawing.Size(96, 24)
        ToolTipItem1.Text = "Genera la novedad para todos los empleados del centro de costos"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdGenerar.SuperTip = SuperToolTip1
        Me.CmdGenerar.TabIndex = 136
        Me.CmdGenerar.Text = "Generar"
        '
        'ChkSoloFecha
        '
        Me.ChkSoloFecha.DeshabilitaM = True
        Me.ChkSoloFecha.Location = New System.Drawing.Point(344, 17)
        Me.ChkSoloFecha.Name = "ChkSoloFecha"
        Me.ChkSoloFecha.P_Edicion = 1
        Me.ChkSoloFecha.Properties.AutoHeight = False
        Me.ChkSoloFecha.Properties.AutoWidth = True
        Me.ChkSoloFecha.Properties.Caption = "solo Fecha"
        Me.ChkSoloFecha.Size = New System.Drawing.Size(72, 19)
        ToolTipItem2.Text = "muestra solo  las novedades de la fecha"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.ChkSoloFecha.SuperTip = SuperToolTip2
        Me.ChkSoloFecha.TabIndex = 135
        '
        'LblFecha
        '
        Me.LblFecha.Location = New System.Drawing.Point(205, 21)
        Me.LblFecha.Name = "LblFecha"
        Me.LblFecha.P_Defecto = CType(0, Byte)
        Me.LblFecha.P_Edicion = 1
        Me.LblFecha.Size = New System.Drawing.Size(29, 13)
        Me.LblFecha.TabIndex = 1
        Me.LblFecha.Text = "Fecha"
        Me.LblFecha.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(247, 14)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Size = New System.Drawing.Size(92, 20)
        Me.DatFecha.TabIndex = 2
        '
        'TblSecu2
        '
        Me.TblSecu2._EsConsulta = False
        Me.TblSecu2._EsGrid = True
        Me.TblSecu2._EsPersonaliza = False
        Me.TblSecu2._EsTactil = False
        Me.TblSecu2.BackColor = System.Drawing.Color.Transparent
        Me.TblSecu2.CampoClave1 = Nothing
        Me.TblSecu2.CampoDes = Nothing
        Me.TblSecu2.Location = New System.Drawing.Point(3, 313)
        Me.TblSecu2.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSecu2.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSecu2.Name = "TblSecu2"
        Me.TblSecu2.P_Edicion = 1
        Me.TblSecu2.P_STT = Nothing
        Me.TblSecu2.P_Tooltip = Nothing
        Me.TblSecu2.PReadOnly = False
        Me.TblSecu2.Size = New System.Drawing.Size(295, 20)
        Me.TblSecu2.TabIndex = 6
        Me.TblSecu2.Tabla = "TblConceptosNom"
        Me.TblSecu2.titulo = "Concepto"
        '
        'TblSubCCosto
        '
        Me.TblSubCCosto._EsConsulta = False
        Me.TblSubCCosto._EsGrid = True
        Me.TblSubCCosto._EsPersonaliza = False
        Me.TblSubCCosto._EsTactil = False
        Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblSubCCosto.CampoClave1 = Nothing
        Me.TblSubCCosto.CampoDes = Nothing
        Me.TblSubCCosto.Location = New System.Drawing.Point(380, 334)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = 1
        Me.TblSubCCosto.P_STT = Nothing
        Me.TblSubCCosto.P_Tooltip = Nothing
        Me.TblSubCCosto.PReadOnly = False
        Me.TblSubCCosto.Size = New System.Drawing.Size(295, 20)
        Me.TblSubCCosto.TabIndex = 9
        Me.TblSubCCosto.Tabla = "TblSubCCosto"
        Me.TblSubCCosto.titulo = "SubCCosto"
        '
        'TblCCosto
        '
        Me.TblCCosto._EsConsulta = False
        Me.TblCCosto._EsGrid = True
        Me.TblCCosto._EsPersonaliza = False
        Me.TblCCosto._EsTactil = False
        Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblCCosto.CampoClave1 = Nothing
        Me.TblCCosto.CampoDes = Nothing
        Me.TblCCosto.Location = New System.Drawing.Point(380, 313)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = 1
        Me.TblCCosto.P_STT = Nothing
        Me.TblCCosto.P_Tooltip = Nothing
        Me.TblCCosto.PReadOnly = False
        Me.TblCCosto.Size = New System.Drawing.Size(295, 20)
        Me.TblCCosto.TabIndex = 8
        Me.TblCCosto.Tabla = "TblCCosto"
        Me.TblCCosto.titulo = "CCosto"
        '
        'TblSucursal1
        '
        Me.TblSucursal1._EsConsulta = False
        Me.TblSucursal1._EsGrid = True
        Me.TblSucursal1._EsPersonaliza = False
        Me.TblSucursal1._EsTactil = False
        Me.TblSucursal1.BackColor = System.Drawing.Color.Transparent
        Me.TblSucursal1.CampoClave1 = Nothing
        Me.TblSucursal1.CampoDes = Nothing
        Me.TblSucursal1.Location = New System.Drawing.Point(380, 292)
        Me.TblSucursal1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSucursal1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSucursal1.Name = "TblSucursal1"
        Me.TblSucursal1.P_Edicion = 1
        Me.TblSucursal1.P_STT = Nothing
        Me.TblSucursal1.P_Tooltip = Nothing
        Me.TblSucursal1.PReadOnly = False
        Me.TblSucursal1.Size = New System.Drawing.Size(295, 20)
        Me.TblSucursal1.TabIndex = 7
        Me.TblSucursal1.Tabla = "TblSucursales"
        Me.TblSucursal1.titulo = "Sucursal"
        '
        'TblSecu1
        '
        Me.TblSecu1._EsConsulta = False
        Me.TblSecu1._EsGrid = True
        Me.TblSecu1._EsPersonaliza = False
        Me.TblSecu1._EsTactil = False
        Me.TblSecu1.BackColor = System.Drawing.Color.Transparent
        Me.TblSecu1.CampoClave1 = Nothing
        Me.TblSecu1.CampoDes = Nothing
        Me.TblSecu1.Location = New System.Drawing.Point(3, 292)
        Me.TblSecu1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSecu1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSecu1.Name = "TblSecu1"
        Me.TblSecu1.P_Edicion = 1
        Me.TblSecu1.P_STT = Nothing
        Me.TblSecu1.P_Tooltip = Nothing
        Me.TblSecu1.PReadOnly = False
        Me.TblSecu1.Size = New System.Drawing.Size(295, 20)
        Me.TblSecu1.TabIndex = 5
        Me.TblSecu1.Tabla = "TblConceptosNom"
        Me.TblSecu1.titulo = "Concepto"
        '
        'FrmNovedades
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(682, 419)
        Me.Controls.Add(Me.PanelPPal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmNovedades"
        Me.Opacity = 0R
        Me.Text = "Captura de Novedades por Empleado"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.GrGrupo.ResumeLayout(False)
        Me.GrGrupo.PerformLayout()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPPal.ResumeLayout(False)
        Me.PanelPPal.PerformLayout()
        CType(Me.TabGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabGeneral.ResumeLayout(False)
        Me.TabEmpleados.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabTurnos.ResumeLayout(False)
        CType(Me.DgrTurno, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSoloFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GrGrupo As System.Windows.Forms.GroupBox
	Friend WithEvents OptPeriodo As System.Windows.Forms.RadioButton
	Friend WithEvents OptGeneral As System.Windows.Forms.RadioButton
	Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
	Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
	Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelPPal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents TblSucursal1 As FworkHgi.HgiComboTabla
	Friend WithEvents TblSecu1 As FworkHgi.HgiComboTabla
	Friend WithEvents TblSecu2 As FworkHgi.HgiComboTabla
	Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
	Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
	Friend WithEvents LblFecha As FworkHgi.HgiLabel
	Friend WithEvents DatFecha As FworkHgi.HgiFecha
	Friend WithEvents ChkSoloFecha As FworkHgi.HgiCheck
	Friend WithEvents CmdGenerar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents TabGeneral As FworkHgi.HgiTab
	Friend WithEvents TabEmpleados As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents TabTurnos As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
	Friend WithEvents TblPpal As FworkHgi.HgiComboTabla
	Friend WithEvents DgrTurno As FworkHgi.HgiGrid
	Friend WithEvents CboTurno As FworkHgi.HgiComboTabla
End Class
