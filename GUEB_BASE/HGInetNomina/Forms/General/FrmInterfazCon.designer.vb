<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmInterfazCon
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
		Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim SuperToolTip4 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipItem4 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmInterfazCon))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.HgiGroup1 = New FworkHgi.HgiGroup()
		Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
		Me.TblCCosto = New FworkHgi.HgiComboTabla()
		Me.TblSucursal = New FworkHgi.HgiComboTabla()
		Me.TblEmpleados1 = New FworkHgi.HgiComboTabla()
		Me.ChkGeneral = New FworkHgi.HgiCheck()
		Me.ChkVacaciones = New FworkHgi.HgiCheck()
		Me.ChkRetirados = New FworkHgi.HgiCheck()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.Generar = New DevExpress.XtraEditors.SimpleButton()
		Me.RgDestino = New FworkHgi.HgiRadioGrupo()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.DatFecha = New FworkHgi.HgiFecha()
		Me.ArcArchivo = New FworkHgi.HgiArchivo()
		Me.RgTipo = New FworkHgi.HgiRadioGrupo()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.Comprobante = New FworkHgi.HgiComboTabla()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.Documento = New FworkHgi.HgiText()
		Me.HgiGroup2 = New FworkHgi.HgiGroup()
		Me.ChkActualizaEmp = New FworkHgi.HgiCheck()
		Me.TblEmpleados = New FworkHgi.HgiComboTabla()
		Me.CmdEmpleados = New DevExpress.XtraEditors.SimpleButton()
		Me.ChkIntEmp1 = New FworkHgi.HgiCheck()
		Me.PanelTitulo.SuspendLayout
		Me.PanelPpal.SuspendLayout
		Me.HgiGroup1.SuspendLayout
		CType(Me.ChkGeneral.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkVacaciones.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkRetirados.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RgDestino.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFecha.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFecha.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RgTipo.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.Documento.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.HgiGroup2.SuspendLayout
		CType(Me.ChkActualizaEmp.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkIntEmp1.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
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
		Me.PanelTitulo.Border = true
		Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelTitulo.Controls.Add(Me.LblTitulo)
		Me.PanelTitulo.CornerRadius = 20
		Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelTitulo.Gradient = true
		Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelTitulo.GradientOffset = 1!
		Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelTitulo.Grayscale = false
		Me.PanelTitulo.Image = Nothing
		Me.PanelTitulo.ImageAlpha = 75
		Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 4)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = true
		Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
		Me.PanelTitulo.TabIndex = 0
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = true
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.HgiGroup1)
		Me.PanelPpal.Controls.Add(Me.HgiGroup2)
		Me.PanelPpal.CornerRadius = 20
		Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelPpal.Gradient = true
		Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelPpal.GradientOffset = 1!
		Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelPpal.Grayscale = false
		Me.PanelPpal.Image = Nothing
		Me.PanelPpal.ImageAlpha = 75
		Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelPpal.Location = New System.Drawing.Point(3, 39)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = true
		Me.PanelPpal.Size = New System.Drawing.Size(571, 425)
		Me.PanelPpal.TabIndex = 1
		'
		'HgiGroup1
		'
		Me.HgiGroup1.Controls.Add(Me.ChkIntEmp1)
		Me.HgiGroup1.Controls.Add(Me.TblSubCCosto)
		Me.HgiGroup1.Controls.Add(Me.TblCCosto)
		Me.HgiGroup1.Controls.Add(Me.TblSucursal)
		Me.HgiGroup1.Controls.Add(Me.TblEmpleados1)
		Me.HgiGroup1.Controls.Add(Me.ChkGeneral)
		Me.HgiGroup1.Controls.Add(Me.ChkVacaciones)
		Me.HgiGroup1.Controls.Add(Me.ChkRetirados)
		Me.HgiGroup1.Controls.Add(Me.HgiLabel4)
		Me.HgiGroup1.Controls.Add(Me.Generar)
		Me.HgiGroup1.Controls.Add(Me.RgDestino)
		Me.HgiGroup1.Controls.Add(Me.HgiLabel1)
		Me.HgiGroup1.Controls.Add(Me.DatFecha)
		Me.HgiGroup1.Controls.Add(Me.ArcArchivo)
		Me.HgiGroup1.Controls.Add(Me.RgTipo)
		Me.HgiGroup1.Controls.Add(Me.HgiLabel3)
		Me.HgiGroup1.Controls.Add(Me.Comprobante)
		Me.HgiGroup1.Controls.Add(Me.HgiLabel2)
		Me.HgiGroup1.Controls.Add(Me.Documento)
		Me.HgiGroup1.Location = New System.Drawing.Point(3, 6)
		Me.HgiGroup1.Name = "HgiGroup1"
		Me.HgiGroup1.P_Edicion = 1
		Me.HgiGroup1.Size = New System.Drawing.Size(498, 275)
		Me.HgiGroup1.TabIndex = 0
		Me.HgiGroup1.TabStop = false
		Me.HgiGroup1.Text = "Nomina"
		'
		'TblSubCCosto
		'
		Me.TblSubCCosto._EsConsulta = true
		Me.TblSubCCosto._EsGrid = false
		Me.TblSubCCosto._EsPersonaliza = false
		Me.TblSubCCosto._EsTactil = false
		Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
		Me.TblSubCCosto.CampoClave1 = Nothing
		Me.TblSubCCosto.CampoDes = Nothing
		Me.TblSubCCosto.Location = New System.Drawing.Point(9, 205)
		Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblSubCCosto.Name = "TblSubCCosto"
		Me.TblSubCCosto.P_Edicion = 1
		Me.TblSubCCosto.P_STT = Nothing
		Me.TblSubCCosto.P_Tooltip = Nothing
		Me.TblSubCCosto.PReadOnly = false
		Me.TblSubCCosto.Size = New System.Drawing.Size(318, 20)
		Me.TblSubCCosto.TabIndex = 7
		Me.TblSubCCosto.Tabla = "TblSubCCosto"
		Me.TblSubCCosto.titulo = "Sub. CCosto"
		'
		'TblCCosto
		'
		Me.TblCCosto._EsConsulta = true
		Me.TblCCosto._EsGrid = false
		Me.TblCCosto._EsPersonaliza = false
		Me.TblCCosto._EsTactil = false
		Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
		Me.TblCCosto.CampoClave1 = Nothing
		Me.TblCCosto.CampoDes = Nothing
		Me.TblCCosto.Location = New System.Drawing.Point(9, 182)
		Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCCosto.Name = "TblCCosto"
		Me.TblCCosto.P_Edicion = 1
		Me.TblCCosto.P_STT = Nothing
		Me.TblCCosto.P_Tooltip = Nothing
		Me.TblCCosto.PReadOnly = false
		Me.TblCCosto.Size = New System.Drawing.Size(318, 20)
		Me.TblCCosto.TabIndex = 6
		Me.TblCCosto.Tabla = "TblCCosto"
		Me.TblCCosto.titulo = "C.Costo"
		'
		'TblSucursal
		'
		Me.TblSucursal._EsConsulta = true
		Me.TblSucursal._EsGrid = false
		Me.TblSucursal._EsPersonaliza = false
		Me.TblSucursal._EsTactil = false
		Me.TblSucursal.BackColor = System.Drawing.Color.Transparent
		Me.TblSucursal.CampoClave1 = Nothing
		Me.TblSucursal.CampoDes = Nothing
		Me.TblSucursal.Location = New System.Drawing.Point(9, 158)
		Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblSucursal.Name = "TblSucursal"
		Me.TblSucursal.P_Edicion = 1
		Me.TblSucursal.P_STT = Nothing
		Me.TblSucursal.P_Tooltip = Nothing
		Me.TblSucursal.PReadOnly = false
		Me.TblSucursal.Size = New System.Drawing.Size(318, 20)
		Me.TblSucursal.TabIndex = 5
		Me.TblSucursal.Tabla = "TblSucursales"
		Me.TblSucursal.titulo = "Sucursal"
		'
		'TblEmpleados1
		'
		Me.TblEmpleados1._EsConsulta = true
		Me.TblEmpleados1._EsGrid = false
		Me.TblEmpleados1._EsPersonaliza = false
		Me.TblEmpleados1._EsTactil = false
		Me.TblEmpleados1.BackColor = System.Drawing.Color.Transparent
		Me.TblEmpleados1.CampoClave1 = Nothing
		Me.TblEmpleados1.CampoDes = Nothing
		Me.TblEmpleados1.Location = New System.Drawing.Point(9, 226)
		Me.TblEmpleados1.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblEmpleados1.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblEmpleados1.Name = "TblEmpleados1"
		Me.TblEmpleados1.P_Edicion = 1
		Me.TblEmpleados1.P_STT = Nothing
		Me.TblEmpleados1.P_Tooltip = Nothing
		Me.TblEmpleados1.PReadOnly = false
		Me.TblEmpleados1.Size = New System.Drawing.Size(318, 20)
		Me.TblEmpleados1.TabIndex = 8
		Me.TblEmpleados1.Tabla = "TblEmpleados"
		Me.TblEmpleados1.titulo = "Empleado"
		'
		'ChkGeneral
		'
		Me.ChkGeneral.DeshabilitaM = true
		Me.ChkGeneral.EditValue = true
		Me.ChkGeneral.Location = New System.Drawing.Point(195, 34)
		Me.ChkGeneral.Name = "ChkGeneral"
		Me.ChkGeneral.P_Edicion = 1
		Me.ChkGeneral.Properties.AutoHeight = false
		Me.ChkGeneral.Properties.AutoWidth = true
		Me.ChkGeneral.Properties.Caption = "General"
		Me.ChkGeneral.Size = New System.Drawing.Size(59, 19)
		ToolTipItem2.Text = "Incluye los Empleados  en Vacaciones"&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)
		SuperToolTip2.Items.Add(ToolTipItem2)
		Me.ChkGeneral.SuperTip = SuperToolTip2
		Me.ChkGeneral.TabIndex = 21
		'
		'ChkVacaciones
		'
		Me.ChkVacaciones.DeshabilitaM = true
		Me.ChkVacaciones.EditValue = true
		Me.ChkVacaciones.Location = New System.Drawing.Point(195, 51)
		Me.ChkVacaciones.Name = "ChkVacaciones"
		Me.ChkVacaciones.P_Edicion = 1
		Me.ChkVacaciones.Properties.AutoHeight = false
		Me.ChkVacaciones.Properties.AutoWidth = true
		Me.ChkVacaciones.Properties.Caption = "Vacaciones"
		Me.ChkVacaciones.Size = New System.Drawing.Size(75, 19)
		ToolTipItem3.Text = "Incluye los Empleados  en Vacaciones"&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)
		SuperToolTip3.Items.Add(ToolTipItem3)
		Me.ChkVacaciones.SuperTip = SuperToolTip3
		Me.ChkVacaciones.TabIndex = 20
		'
		'ChkRetirados
		'
		Me.ChkRetirados.DeshabilitaM = true
		Me.ChkRetirados.EditValue = true
		Me.ChkRetirados.Location = New System.Drawing.Point(195, 69)
		Me.ChkRetirados.Name = "ChkRetirados"
		Me.ChkRetirados.P_Edicion = 1
		Me.ChkRetirados.Properties.AutoHeight = false
		Me.ChkRetirados.Properties.AutoWidth = true
		Me.ChkRetirados.Properties.Caption = "Retirados"
		Me.ChkRetirados.Size = New System.Drawing.Size(68, 19)
		ToolTipItem4.Text = "Incluye los Empleados Retirados, con pagos durante el periodo de pago."&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)
		SuperToolTip4.Items.Add(ToolTipItem4)
		Me.ChkRetirados.SuperTip = SuperToolTip4
		Me.ChkRetirados.TabIndex = 19
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Location = New System.Drawing.Point(6, 14)
		Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0,Byte)
		Me.HgiLabel4.P_Edicion = 1
		Me.HgiLabel4.Size = New System.Drawing.Size(36, 20)
		Me.HgiLabel4.TabIndex = 0
		Me.HgiLabel4.Text = "Destino"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Generar
		'
		Me.Generar.Location = New System.Drawing.Point(333, 222)
		Me.Generar.Name = "Generar"
		Me.Generar.Size = New System.Drawing.Size(96, 24)
		Me.Generar.TabIndex = 10
		Me.Generar.Text = "Generar"
		'
		'RgDestino
		'
		Me.RgDestino.DeshabilitaM = true
		Me.RgDestino.EditValue = 1
		Me.RgDestino.Location = New System.Drawing.Point(9, 37)
		Me.RgDestino.Name = "RgDestino"
		Me.RgDestino.P_Edicion = 1
		Me.RgDestino.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgDestino.Properties.Appearance.Options.UseBackColor = true
		Me.RgDestino.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Plano"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Hgi")})
		Me.RgDestino.Size = New System.Drawing.Size(62, 41)
		Me.RgDestino.TabIndex = 0
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(9, 94)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0,Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(29, 20)
		Me.HgiLabel1.TabIndex = 4
		Me.HgiLabel1.Text = "Fecha"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'DatFecha
		'
		Me.DatFecha.EditValue = Nothing
		Me.DatFecha.EnterMoveNextControl = true
		Me.DatFecha.Location = New System.Drawing.Point(81, 94)
		Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFecha.Name = "DatFecha"
		Me.DatFecha.P_Defecto = CType(0,Byte)
		Me.DatFecha.P_HgiNavegar = Nothing
		Me.DatFecha.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.DatFecha.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.DatFecha.Properties.Appearance.Options.UseBackColor = true
		Me.DatFecha.Properties.Appearance.Options.UseFont = true
		Me.DatFecha.Properties.Appearance.Options.UseForeColor = true
		Me.DatFecha.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.DatFecha.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.DatFecha.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.DatFecha.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.DatFecha.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.DatFecha.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.DatFecha.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.DatFecha.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFecha.Size = New System.Drawing.Size(90, 20)
		Me.DatFecha.TabIndex = 2
		'
		'ArcArchivo
		'
		Me.ArcArchivo.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma ("& _ 
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
		Me.ArcArchivo.Enabled = false
		Me.ArcArchivo.EsCopia = false
		Me.ArcArchivo.Location = New System.Drawing.Point(6, 248)
		Me.ArcArchivo.Name = "ArcArchivo"
		Me.ArcArchivo.Size = New System.Drawing.Size(370, 20)
		Me.ArcArchivo.TabIndex = 9
		Me.ArcArchivo.TipoDialogo = CType(1,Byte)
		Me.ArcArchivo.Titulo = "Archivo"
		'
		'RgTipo
		'
		Me.RgTipo.DeshabilitaM = true
		Me.RgTipo.EditValue = 1
		Me.RgTipo.Location = New System.Drawing.Point(76, 37)
		Me.RgTipo.Name = "RgTipo"
		Me.RgTipo.P_Edicion = 1
		Me.RgTipo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgTipo.Properties.Appearance.Options.UseBackColor = true
		Me.RgTipo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Nomina"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Seguridad Social"), New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Ambas")})
		Me.RgTipo.Size = New System.Drawing.Size(113, 55)
		Me.RgTipo.TabIndex = 1
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Location = New System.Drawing.Point(9, 137)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0,Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(54, 20)
		Me.HgiLabel3.TabIndex = 7
		Me.HgiLabel3.Text = "Documento"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Comprobante
		'
		Me.Comprobante._EsConsulta = false
		Me.Comprobante._EsGrid = false
		Me.Comprobante._EsPersonaliza = false
		Me.Comprobante._EsTactil = false
		Me.Comprobante.BackColor = System.Drawing.Color.Transparent
		Me.Comprobante.CampoClave1 = Nothing
		Me.Comprobante.CampoDes = Nothing
		Me.Comprobante.Location = New System.Drawing.Point(9, 115)
		Me.Comprobante.MaximumSize = New System.Drawing.Size(500, 20)
		Me.Comprobante.MinimumSize = New System.Drawing.Size(150, 20)
		Me.Comprobante.Name = "Comprobante"
		Me.Comprobante.P_Edicion = 1
		Me.Comprobante.P_STT = Nothing
		Me.Comprobante.P_Tooltip = Nothing
		Me.Comprobante.PReadOnly = false
		Me.Comprobante.Size = New System.Drawing.Size(318, 20)
		Me.Comprobante.TabIndex = 3
		Me.Comprobante.Tabla = "TblComprobantes"
		Me.Comprobante.titulo = "Comprobante"
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Location = New System.Drawing.Point(73, 14)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0,Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(20, 20)
		Me.HgiLabel2.TabIndex = 1
		Me.HgiLabel2.Text = "Tipo"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Documento
		'
		Me.Documento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.Documento.EnterMoveNextControl = true
		Me.Documento.Location = New System.Drawing.Point(81, 137)
		Me.Documento.Name = "Documento"
		Me.Documento.P_Defecto = CType(0,Byte)
		Me.Documento.P_Edicion = 1
		Me.Documento.P_HgiNavegar = Nothing
		Me.Documento.P_Muestra = false
		Me.Documento.P_Tabla = ""
		Me.Documento.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.Documento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.Documento.Properties.Appearance.Options.UseBackColor = true
		Me.Documento.Properties.Appearance.Options.UseForeColor = true
		Me.Documento.Properties.Appearance.Options.UseTextOptions = true
		Me.Documento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Documento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.Documento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.Documento.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.Documento.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.Documento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.Documento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.Documento.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.Documento.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.Documento.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.Documento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.Documento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Documento.Size = New System.Drawing.Size(61, 20)
		Me.Documento.TabIndex = 4
		Me.Documento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiGroup2
		'
		Me.HgiGroup2.Controls.Add(Me.ChkActualizaEmp)
		Me.HgiGroup2.Controls.Add(Me.TblEmpleados)
		Me.HgiGroup2.Controls.Add(Me.CmdEmpleados)
		Me.HgiGroup2.Location = New System.Drawing.Point(9, 287)
		Me.HgiGroup2.Name = "HgiGroup2"
		Me.HgiGroup2.P_Edicion = 1
		Me.HgiGroup2.Size = New System.Drawing.Size(396, 100)
		Me.HgiGroup2.TabIndex = 1
		Me.HgiGroup2.TabStop = false
		Me.HgiGroup2.Text = "Empleados"
		'
		'ChkActualizaEmp
		'
		Me.ChkActualizaEmp.DeshabilitaM = true
		Me.ChkActualizaEmp.Location = New System.Drawing.Point(86, 46)
		Me.ChkActualizaEmp.Name = "ChkActualizaEmp"
		Me.ChkActualizaEmp.P_Edicion = 1
		Me.ChkActualizaEmp.Properties.AutoHeight = false
		Me.ChkActualizaEmp.Properties.AutoWidth = true
		Me.ChkActualizaEmp.Properties.Caption = "Actualiza Existentes"
		Me.ChkActualizaEmp.Size = New System.Drawing.Size(118, 19)
		Me.ChkActualizaEmp.TabIndex = 1
		'
		'TblEmpleados
		'
		Me.TblEmpleados._EsConsulta = true
		Me.TblEmpleados._EsGrid = false
		Me.TblEmpleados._EsPersonaliza = false
		Me.TblEmpleados._EsTactil = false
		Me.TblEmpleados.BackColor = System.Drawing.Color.Transparent
		Me.TblEmpleados.CampoClave1 = Nothing
		Me.TblEmpleados.CampoDes = Nothing
		Me.TblEmpleados.Location = New System.Drawing.Point(13, 20)
		Me.TblEmpleados.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblEmpleados.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblEmpleados.Name = "TblEmpleados"
		Me.TblEmpleados.P_Edicion = 1
		Me.TblEmpleados.P_STT = Nothing
		Me.TblEmpleados.P_Tooltip = Nothing
		Me.TblEmpleados.PReadOnly = false
		Me.TblEmpleados.Size = New System.Drawing.Size(318, 20)
		Me.TblEmpleados.TabIndex = 0
		Me.TblEmpleados.Tabla = "TblEmpleados"
		Me.TblEmpleados.titulo = "Empleado"
		'
		'CmdEmpleados
		'
		Me.CmdEmpleados.Location = New System.Drawing.Point(235, 46)
		Me.CmdEmpleados.Name = "CmdEmpleados"
		Me.CmdEmpleados.Size = New System.Drawing.Size(96, 24)
		Me.CmdEmpleados.TabIndex = 2
		Me.CmdEmpleados.Text = "Empleados"
		'
		'ChkIntEmp1
		'
		Me.ChkIntEmp1.DeshabilitaM = true
		Me.ChkIntEmp1.Enabled = false
		Me.ChkIntEmp1.Location = New System.Drawing.Point(333, 20)
		Me.ChkIntEmp1.Name = "ChkIntEmp1"
		Me.ChkIntEmp1.P_Edicion = 1
		Me.ChkIntEmp1.Properties.AutoHeight = false
		Me.ChkIntEmp1.Properties.AutoWidth = true
		Me.ChkIntEmp1.Properties.Caption = "Interfaz Empresa 1"
		Me.ChkIntEmp1.Size = New System.Drawing.Size(114, 19)
		ToolTipTitleItem1.Text = "Interfazar Empresa 1"
		ToolTipItem1.LeftIndent = 6
		ToolTipItem1.Text = "Teniendo esta opción seleccionada el movimiento se interfaza como si fuera de la "& _ 
    "empresa 1 independiente de la empresa actual del usuario."
		SuperToolTip1.Items.Add(ToolTipTitleItem1)
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.ChkIntEmp1.SuperTip = SuperToolTip1
		Me.ChkIntEmp1.TabIndex = 22
		'
		'FrmInterfazCon
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(580, 467)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.MaximizeBox = false
		Me.MinimizeBox = false
		Me.Name = "FrmInterfazCon"
		Me.Text = "Interfaz Contable"
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelTitulo.PerformLayout
		Me.PanelPpal.ResumeLayout(false)
		Me.HgiGroup1.ResumeLayout(false)
		Me.HgiGroup1.PerformLayout
		CType(Me.ChkGeneral.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkVacaciones.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkRetirados.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RgDestino.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFecha.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFecha.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RgTipo.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.Documento.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.HgiGroup2.ResumeLayout(false)
		Me.HgiGroup2.PerformLayout
		CType(Me.ChkActualizaEmp.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkIntEmp1.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub
    Friend WithEvents Generar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents Documento As FworkHgi.HgiText
    Friend WithEvents Comprobante As FworkHgi.HgiComboTabla
    Friend WithEvents RgTipo As FworkHgi.HgiRadioGrupo
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents ArcArchivo As FworkHgi.HgiArchivo
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents RgDestino As FworkHgi.HgiRadioGrupo
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents ChkActualizaEmp As FworkHgi.HgiCheck
    Friend WithEvents TblEmpleados As FworkHgi.HgiComboTabla
    Friend WithEvents CmdEmpleados As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Public WithEvents ChkGeneral As FworkHgi.HgiCheck
    Public WithEvents ChkVacaciones As FworkHgi.HgiCheck
    Public WithEvents ChkRetirados As FworkHgi.HgiCheck
    Friend WithEvents TblEmpleados1 As FworkHgi.HgiComboTabla
    Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblSucursal As FworkHgi.HgiComboTabla
	Friend WithEvents ChkIntEmp1 As FworkHgi.HgiCheck
End Class
