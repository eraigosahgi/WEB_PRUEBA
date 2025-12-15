<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIntTesoreria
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
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmIntTesoreria))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.ChkActualiza = New FworkHgi.HgiCheck()
        Me.TblEmpleados = New FworkHgi.HgiComboTabla()
        Me.CmdEmpleados = New DevExpress.XtraEditors.SimpleButton()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        Me.TblEmpleados1 = New FworkHgi.HgiComboTabla()
        Me.ChkGeneral = New FworkHgi.HgiCheck()
        Me.ChkVacaciones = New FworkHgi.HgiCheck()
        Me.ChkRetirados = New FworkHgi.HgiCheck()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.TblSucursal = New FworkHgi.HgiComboTabla()
        Me.TblConcepto = New FworkHgi.HgiComboTabla()
        Me.Generar = New DevExpress.XtraEditors.SimpleButton()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtDocumento = New FworkHgi.HgiText()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.ChkActualiza.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.ChkGeneral.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkVacaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkRetirados.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(4, 4)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiGroup2)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(4, 40)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(573, 425)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.ChkActualiza)
        Me.HgiGroup2.Controls.Add(Me.TblEmpleados)
        Me.HgiGroup2.Controls.Add(Me.CmdEmpleados)
        Me.HgiGroup2.Location = New System.Drawing.Point(3, 243)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = CType(1, Byte)
        Me.HgiGroup2.Size = New System.Drawing.Size(350, 79)
        Me.HgiGroup2.TabIndex = 1
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Empleados"
        '
        'ChkActualiza
        '
        Me.ChkActualiza.DeshabilitaM = True
        Me.ChkActualiza.Location = New System.Drawing.Point(86, 46)
        Me.ChkActualiza.Name = "ChkActualiza"
        Me.ChkActualiza.P_Edicion = CType(1, Byte)
        Me.ChkActualiza.Properties.Caption = "Actualiza Existentes"
        Me.ChkActualiza.Size = New System.Drawing.Size(127, 19)
        Me.ChkActualiza.TabIndex = 1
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
        Me.TblEmpleados.Location = New System.Drawing.Point(13, 20)
        Me.TblEmpleados.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleados.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleados.Name = "TblEmpleados"
        Me.TblEmpleados.P_Edicion = CType(1, Byte)
        Me.TblEmpleados.P_STT = Nothing
        Me.TblEmpleados.P_Tooltip = Nothing
        Me.TblEmpleados.PReadOnly = False
        Me.TblEmpleados.Size = New System.Drawing.Size(318, 20)
        Me.TblEmpleados.TabIndex = 0
        Me.TblEmpleados.Tabla = "TblEmpleados"
        Me.TblEmpleados.titulo = "Empleado"
        '
        'CmdEmpleados
        '
        Me.CmdEmpleados.Location = New System.Drawing.Point(248, 46)
        Me.CmdEmpleados.Name = "CmdEmpleados"
        Me.CmdEmpleados.Size = New System.Drawing.Size(96, 24)
        Me.CmdEmpleados.TabIndex = 2
        Me.CmdEmpleados.Text = "Empleados"
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.TblTercero)
        Me.HgiGroup1.Controls.Add(Me.TblEmpleados1)
        Me.HgiGroup1.Controls.Add(Me.ChkGeneral)
        Me.HgiGroup1.Controls.Add(Me.ChkVacaciones)
        Me.HgiGroup1.Controls.Add(Me.ChkRetirados)
        Me.HgiGroup1.Controls.Add(Me.TblSubCCosto)
        Me.HgiGroup1.Controls.Add(Me.TblCCosto)
        Me.HgiGroup1.Controls.Add(Me.TblSucursal)
        Me.HgiGroup1.Controls.Add(Me.TblConcepto)
        Me.HgiGroup1.Controls.Add(Me.Generar)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel3)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel1)
        Me.HgiGroup1.Controls.Add(Me.TxtDocumento)
        Me.HgiGroup1.Controls.Add(Me.DatFecha)
        Me.HgiGroup1.Controls.Add(Me.TblTransaccion)
        Me.HgiGroup1.Location = New System.Drawing.Point(3, 3)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = CType(1, Byte)
        Me.HgiGroup1.Size = New System.Drawing.Size(458, 234)
        Me.HgiGroup1.TabIndex = 0
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Nomina"
        '
        'TblTercero
        '
        Me.TblTercero._EsConsulta = False
        Me.TblTercero._EsGrid = False
        Me.TblTercero._EsPersonaliza = False
        Me.TblTercero._EsTactil = False
        Me.TblTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTercero.CampoClave1 = Nothing
        Me.TblTercero.CampoDes = Nothing
        Me.TblTercero.Location = New System.Drawing.Point(6, 36)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = CType(1, Byte)
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(318, 20)
        Me.TblTercero.TabIndex = 2
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "Tercero"
        '
        'TblEmpleados1
        '
        Me.TblEmpleados1._EsConsulta = True
        Me.TblEmpleados1._EsGrid = False
        Me.TblEmpleados1._EsPersonaliza = False
        Me.TblEmpleados1._EsTactil = False
        Me.TblEmpleados1.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleados1.CampoClave1 = Nothing
        Me.TblEmpleados1.CampoDes = Nothing
        Me.TblEmpleados1.Location = New System.Drawing.Point(5, 185)
        Me.TblEmpleados1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleados1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleados1.Name = "TblEmpleados1"
        Me.TblEmpleados1.P_Edicion = CType(1, Byte)
        Me.TblEmpleados1.P_STT = Nothing
        Me.TblEmpleados1.P_Tooltip = Nothing
        Me.TblEmpleados1.PReadOnly = False
        Me.TblEmpleados1.Size = New System.Drawing.Size(318, 20)
        Me.TblEmpleados1.TabIndex = 10
        Me.TblEmpleados1.Tabla = "TblEmpleados"
        Me.TblEmpleados1.titulo = "Empleado"
        '
        'ChkGeneral
        '
        Me.ChkGeneral.DeshabilitaM = True
        Me.ChkGeneral.EditValue = True
        Me.ChkGeneral.Location = New System.Drawing.Point(361, 37)
        Me.ChkGeneral.Name = "ChkGeneral"
        Me.ChkGeneral.P_Edicion = CType(1, Byte)
        Me.ChkGeneral.Properties.AutoHeight = False
        Me.ChkGeneral.Properties.AutoWidth = True
        Me.ChkGeneral.Properties.Caption = "General"
        Me.ChkGeneral.Size = New System.Drawing.Size(59, 19)
        ToolTipItem1.Text = "Incluye los Empleados  en Vacaciones" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkGeneral.SuperTip = SuperToolTip1
        Me.ChkGeneral.TabIndex = 11
        '
        'ChkVacaciones
        '
        Me.ChkVacaciones.DeshabilitaM = True
        Me.ChkVacaciones.EditValue = True
        Me.ChkVacaciones.Location = New System.Drawing.Point(361, 54)
        Me.ChkVacaciones.Name = "ChkVacaciones"
        Me.ChkVacaciones.P_Edicion = CType(1, Byte)
        Me.ChkVacaciones.Properties.AutoHeight = False
        Me.ChkVacaciones.Properties.AutoWidth = True
        Me.ChkVacaciones.Properties.Caption = "Vacaciones"
        Me.ChkVacaciones.Size = New System.Drawing.Size(75, 19)
        ToolTipItem2.Text = "Incluye los Empleados  en Vacaciones" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.ChkVacaciones.SuperTip = SuperToolTip2
        Me.ChkVacaciones.TabIndex = 12
        '
        'ChkRetirados
        '
        Me.ChkRetirados.DeshabilitaM = True
        Me.ChkRetirados.EditValue = True
        Me.ChkRetirados.Location = New System.Drawing.Point(361, 72)
        Me.ChkRetirados.Name = "ChkRetirados"
        Me.ChkRetirados.P_Edicion = CType(1, Byte)
        Me.ChkRetirados.Properties.AutoHeight = False
        Me.ChkRetirados.Properties.AutoWidth = True
        Me.ChkRetirados.Properties.Caption = "Retirados"
        Me.ChkRetirados.Size = New System.Drawing.Size(68, 19)
        ToolTipItem3.Text = "Incluye los Empleados Retirados, con pagos durante el periodo de pago." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        SuperToolTip3.Items.Add(ToolTipItem3)
        Me.ChkRetirados.SuperTip = SuperToolTip3
        Me.ChkRetirados.TabIndex = 13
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
        Me.TblSubCCosto.Location = New System.Drawing.Point(6, 163)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = CType(1, Byte)
        Me.TblSubCCosto.P_STT = Nothing
        Me.TblSubCCosto.P_Tooltip = Nothing
        Me.TblSubCCosto.PReadOnly = False
        Me.TblSubCCosto.Size = New System.Drawing.Size(318, 20)
        Me.TblSubCCosto.TabIndex = 9
        Me.TblSubCCosto.Tabla = "TblSubCCosto"
        Me.TblSubCCosto.titulo = "Sub. CCosto"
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
        Me.TblCCosto.Location = New System.Drawing.Point(6, 142)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = CType(1, Byte)
        Me.TblCCosto.P_STT = Nothing
        Me.TblCCosto.P_Tooltip = Nothing
        Me.TblCCosto.PReadOnly = False
        Me.TblCCosto.Size = New System.Drawing.Size(318, 20)
        Me.TblCCosto.TabIndex = 8
        Me.TblCCosto.Tabla = "TblCCosto"
        Me.TblCCosto.titulo = "C.Costo"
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
        Me.TblSucursal.Location = New System.Drawing.Point(6, 121)
        Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSucursal.Name = "TblSucursal"
        Me.TblSucursal.P_Edicion = CType(1, Byte)
        Me.TblSucursal.P_STT = Nothing
        Me.TblSucursal.P_Tooltip = Nothing
        Me.TblSucursal.PReadOnly = False
        Me.TblSucursal.Size = New System.Drawing.Size(318, 20)
        Me.TblSucursal.TabIndex = 7
        Me.TblSucursal.Tabla = "TblSucursales"
        Me.TblSucursal.titulo = "Sucursal"
        '
        'TblConcepto
        '
        Me.TblConcepto._EsConsulta = False
        Me.TblConcepto._EsGrid = False
        Me.TblConcepto._EsPersonaliza = False
        Me.TblConcepto._EsTactil = False
        Me.TblConcepto.BackColor = System.Drawing.Color.Transparent
        Me.TblConcepto.CampoClave1 = Nothing
        Me.TblConcepto.CampoDes = Nothing
        Me.TblConcepto.Location = New System.Drawing.Point(6, 57)
        Me.TblConcepto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblConcepto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblConcepto.Name = "TblConcepto"
        Me.TblConcepto.P_Edicion = CType(1, Byte)
        Me.TblConcepto.P_STT = Nothing
        Me.TblConcepto.P_Tooltip = Nothing
        Me.TblConcepto.PReadOnly = False
        Me.TblConcepto.Size = New System.Drawing.Size(318, 20)
        Me.TblConcepto.TabIndex = 3
        Me.TblConcepto.Tabla = "TblConceptosPago"
        Me.TblConcepto.titulo = "Concepto"
        '
        'Generar
        '
        Me.Generar.Location = New System.Drawing.Point(340, 96)
        Me.Generar.Name = "Generar"
        Me.Generar.Size = New System.Drawing.Size(96, 24)
        Me.Generar.TabIndex = 14
        Me.Generar.Text = "Generar"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 98)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel3.TabIndex = 5
        Me.HgiLabel3.Text = "Documento"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 11)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Fecha"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDocumento
        '
        Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDocumento.EnterMoveNextControl = True
        Me.TxtDocumento.Location = New System.Drawing.Point(78, 99)
        Me.TxtDocumento.Name = "TxtDocumento"
        Me.TxtDocumento.P_Defecto = CType(0, Byte)
        Me.TxtDocumento.P_Edicion = CType(1, Byte)
        Me.TxtDocumento.P_HgiNavegar = Nothing
        Me.TxtDocumento.P_Muestra = True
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
        Me.TxtDocumento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocumento.Size = New System.Drawing.Size(61, 20)
        Me.TxtDocumento.TabIndex = 6
        Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(79, 14)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecha.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Size = New System.Drawing.Size(90, 20)
        Me.DatFecha.TabIndex = 1
        '
        'TblTransaccion
        '
        Me.TblTransaccion._EsConsulta = False
        Me.TblTransaccion._EsGrid = False
        Me.TblTransaccion._EsPersonaliza = False
        Me.TblTransaccion._EsTactil = False
        Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccion.CampoClave1 = Nothing
        Me.TblTransaccion.CampoDes = Nothing
        Me.TblTransaccion.Location = New System.Drawing.Point(6, 78)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = CType(1, Byte)
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(318, 20)
        Me.TblTransaccion.TabIndex = 4
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "Transaccion"
        '
        'FrmIntTesoreria
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmIntTesoreria"
        Me.Text = "Generar comprobante de Tesoreria"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.HgiGroup2.ResumeLayout(False)
        CType(Me.ChkActualiza.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup1.PerformLayout()
        CType(Me.ChkGeneral.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkVacaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkRetirados.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Generar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtDocumento As FworkHgi.HgiText
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents TblConcepto As FworkHgi.HgiComboTabla
    Friend WithEvents CmdEmpleados As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents TblEmpleados As FworkHgi.HgiComboTabla
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents ChkActualiza As FworkHgi.HgiCheck
    Public WithEvents ChkGeneral As FworkHgi.HgiCheck
    Public WithEvents ChkVacaciones As FworkHgi.HgiCheck
    Public WithEvents ChkRetirados As FworkHgi.HgiCheck
    Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblSucursal As FworkHgi.HgiComboTabla
    Friend WithEvents TblEmpleados1 As FworkHgi.HgiComboTabla
    Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
End Class
