Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmTurnos

#Region "Código generado por el Diseñador de Windows Forms "
    <System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
        MyBase.New()
        'Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
    End Sub
    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
        If Disposing Then
            If Not components Is Nothing Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(Disposing)
    End Sub
    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer
    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar mediante el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTurnos))
		Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
		Me.XtraTabControl1 = New FworkHgi.HgiTab()
		Me.Registro = New DevExpress.XtraTab.XtraTabPage()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.CmdActualizarE = New FworkHgi.HgiBoton()
		Me.ChkDescanso = New FworkHgi.HgiCheck()
		Me.ChkBaseFactura = New FworkHgi.HgiCheck()
		Me.Label5 = New System.Windows.Forms.Label()
		Me.TxtTiempo = New FworkHgi.HgiText()
		Me.ChkCompensaFestivos = New FworkHgi.HgiCheck()
		Me.ChkTrabajaFestivos = New FworkHgi.HgiCheck()
		Me.TxtHoraF = New FworkHgi.HgiText()
		Me.Label4 = New System.Windows.Forms.Label()
		Me.HgiText3 = New FworkHgi.HgiText()
		Me.Label3 = New System.Windows.Forms.Label()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.HgiText2 = New FworkHgi.HgiText()
		Me.HgiText1 = New FworkHgi.HgiText()
		Me._LAbel1_1 = New System.Windows.Forms.Label()
		Me.Label2 = New System.Windows.Forms.Label()
		Me.TxtHoraI = New FworkHgi.HgiText()
		Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
		Me.HgiGrid1 = New FworkHgi.HgiGrid()
		Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
		Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
		Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
		CType(Me.XtraTabControl1,System.ComponentModel.ISupportInitialize).BeginInit
		Me.XtraTabControl1.SuspendLayout
		Me.Registro.SuspendLayout
		Me.PanelPpal.SuspendLayout
		CType(Me.ChkDescanso.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkBaseFactura.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtTiempo.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkCompensaFestivos.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkTrabajaFestivos.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtHoraF.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiText3.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiText2.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiText1.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtHoraI.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.Detalle.SuspendLayout
		CType(Me.HgiGrid1,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemCheckEdit1,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemTimeEdit1,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DxErrorProvider1,System.ComponentModel.ISupportInitialize).BeginInit
		Me.PanelTitulo.SuspendLayout
		Me.SuspendLayout
		'
		'ColorFondo3
		'
		Me.ColorFondo3.Alpha = 255
		Me.ColorFondo3.Color = System.Drawing.SystemColors.Control
		Me.ColorFondo3.Parent = Nothing
		'
		'ColorFondo4
		'
		Me.ColorFondo4.Alpha = 255
		Me.ColorFondo4.Color = System.Drawing.SystemColors.Control
		Me.ColorFondo4.Parent = Nothing
		'
		'XtraTabControl1
		'
		Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
		Me.XtraTabControl1.Location = New System.Drawing.Point(6, 42)
		Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
		Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = false
		Me.XtraTabControl1.Name = "XtraTabControl1"
		Me.XtraTabControl1.SelectedTabPage = Me.Registro
		Me.XtraTabControl1.Size = New System.Drawing.Size(529, 229)
		Me.XtraTabControl1.TabIndex = 1
		Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
		Me.XtraTabControl1.TabStop = false
		'
		'Registro
		'
		Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
		Me.Registro.Appearance.PageClient.Options.UseBackColor = true
		Me.Registro.Controls.Add(Me.PanelPpal)
		Me.Registro.Name = "Registro"
		Me.Registro.Size = New System.Drawing.Size(500, 223)
		Me.Registro.Tag = -1
		Me.Registro.Text = "Registro"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = true
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.CmdActualizarE)
		Me.PanelPpal.Controls.Add(Me.ChkDescanso)
		Me.PanelPpal.Controls.Add(Me.ChkBaseFactura)
		Me.PanelPpal.Controls.Add(Me.Label5)
		Me.PanelPpal.Controls.Add(Me.TxtTiempo)
		Me.PanelPpal.Controls.Add(Me.ChkCompensaFestivos)
		Me.PanelPpal.Controls.Add(Me.ChkTrabajaFestivos)
		Me.PanelPpal.Controls.Add(Me.TxtHoraF)
		Me.PanelPpal.Controls.Add(Me.Label4)
		Me.PanelPpal.Controls.Add(Me.HgiText3)
		Me.PanelPpal.Controls.Add(Me.Label3)
		Me.PanelPpal.Controls.Add(Me.Label1)
		Me.PanelPpal.Controls.Add(Me.HgiText2)
		Me.PanelPpal.Controls.Add(Me.HgiText1)
		Me.PanelPpal.Controls.Add(Me._LAbel1_1)
		Me.PanelPpal.Controls.Add(Me.Label2)
		Me.PanelPpal.Controls.Add(Me.TxtHoraI)
		Me.PanelPpal.CornerRadius = 20
		Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelPpal.Dock = System.Windows.Forms.DockStyle.Fill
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
		Me.PanelPpal.Location = New System.Drawing.Point(0, 0)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = true
		Me.PanelPpal.Size = New System.Drawing.Size(500, 223)
		Me.PanelPpal.TabIndex = 0
		'
		'CmdActualizarE
		'
		Me.CmdActualizarE.DeshabilitaM = true
		Me.CmdActualizarE.Location = New System.Drawing.Point(267, 153)
		Me.CmdActualizarE.Name = "CmdActualizarE"
		Me.CmdActualizarE.Oculta = false
		Me.CmdActualizarE.P_Edicion = 1
		Me.CmdActualizarE.Size = New System.Drawing.Size(108, 25)
		ToolTipTitleItem1.Text = "Actualiza en Empleados:"
		ToolTipItem1.LeftIndent = 6
		ToolTipItem1.Text = "Actualiza las Horas Bases ingresadas en el turno en las Horas diarias de los empl"& _ 
    "eados que tengan asignado este turno."
		SuperToolTip1.Items.Add(ToolTipTitleItem1)
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.CmdActualizarE.SuperTip = SuperToolTip1
		Me.CmdActualizarE.TabIndex = 16
		Me.CmdActualizarE.Text = "Actualiza Empleados"
		'
		'ChkDescanso
		'
		Me.ChkDescanso.DeshabilitaM = true
		Me.ChkDescanso.Location = New System.Drawing.Point(167, 108)
		Me.ChkDescanso.Name = "ChkDescanso"
		Me.ChkDescanso.P_Edicion = 1
		Me.ChkDescanso.Properties.AutoHeight = false
		Me.ChkDescanso.Properties.AutoWidth = true
		Me.ChkDescanso.Properties.Caption = "Descanso"
		Me.ChkDescanso.Size = New System.Drawing.Size(68, 19)
		Me.ChkDescanso.TabIndex = 15
		Me.ChkDescanso.ToolTip = "Indica si este turno es el de descanso del empleado."
		'
		'ChkBaseFactura
		'
		Me.ChkBaseFactura.DeshabilitaM = true
		Me.ChkBaseFactura.Location = New System.Drawing.Point(167, 87)
		Me.ChkBaseFactura.Name = "ChkBaseFactura"
		Me.ChkBaseFactura.P_Edicion = 1
		Me.ChkBaseFactura.Properties.AutoHeight = false
		Me.ChkBaseFactura.Properties.AutoWidth = true
		Me.ChkBaseFactura.Properties.Caption = "Base Factura"
		Me.ChkBaseFactura.Size = New System.Drawing.Size(85, 19)
		Me.ChkBaseFactura.TabIndex = 14
		Me.ChkBaseFactura.ToolTip = "Indicar si este turno hace base para las novedades de la facturacion."
		'
		'Label5
		'
		Me.Label5.BackColor = System.Drawing.Color.Transparent
		Me.Label5.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label5.Location = New System.Drawing.Point(5, 115)
		Me.Label5.Name = "Label5"
		Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label5.Size = New System.Drawing.Size(75, 16)
		Me.Label5.TabIndex = 10
		Me.Label5.Text = "&Resta Tiempo"
		'
		'TxtTiempo
		'
		Me.TxtTiempo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTiempo.EnterMoveNextControl = true
		Me.TxtTiempo.Location = New System.Drawing.Point(86, 111)
		Me.TxtTiempo.Name = "TxtTiempo"
		Me.TxtTiempo.P_Defecto = CType(0,Byte)
		Me.TxtTiempo.P_Edicion = 1
		Me.TxtTiempo.P_HgiNavegar = Nothing
		Me.TxtTiempo.P_Muestra = false
		Me.TxtTiempo.P_Tabla = ""
		Me.TxtTiempo.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtTiempo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtTiempo.Properties.Appearance.Options.UseBackColor = true
		Me.TxtTiempo.Properties.Appearance.Options.UseForeColor = true
		Me.TxtTiempo.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtTiempo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtTiempo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtTiempo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtTiempo.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtTiempo.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtTiempo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtTiempo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtTiempo.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtTiempo.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtTiempo.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtTiempo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtTiempo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTiempo.Properties.Mask.EditMask = "n2"
		Me.TxtTiempo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtTiempo.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.TxtTiempo.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtTiempo.Size = New System.Drawing.Size(51, 20)
		ToolTipItem2.Text = "Realiza la resta del tiempo en minutos para el proceso de Resumir en las marcacio"& _ 
    "nes del reloj"
		SuperToolTip2.Items.Add(ToolTipItem2)
		Me.TxtTiempo.SuperTip = SuperToolTip2
		Me.TxtTiempo.TabIndex = 11
		Me.TxtTiempo.TipoDato = FworkHgi.HgiText.TipoDatos.Libre
		'
		'ChkCompensaFestivos
		'
		Me.ChkCompensaFestivos.DeshabilitaM = true
		Me.ChkCompensaFestivos.Location = New System.Drawing.Point(167, 66)
		Me.ChkCompensaFestivos.Name = "ChkCompensaFestivos"
		Me.ChkCompensaFestivos.P_Edicion = 1
		Me.ChkCompensaFestivos.Properties.AutoHeight = false
		Me.ChkCompensaFestivos.Properties.AutoWidth = true
		Me.ChkCompensaFestivos.Properties.Caption = "Compensa Festivos"
		Me.ChkCompensaFestivos.Size = New System.Drawing.Size(115, 19)
		Me.ChkCompensaFestivos.TabIndex = 13
		'
		'ChkTrabajaFestivos
		'
		Me.ChkTrabajaFestivos.DeshabilitaM = true
		Me.ChkTrabajaFestivos.Location = New System.Drawing.Point(167, 47)
		Me.ChkTrabajaFestivos.Name = "ChkTrabajaFestivos"
		Me.ChkTrabajaFestivos.P_Edicion = 1
		Me.ChkTrabajaFestivos.Properties.AutoHeight = false
		Me.ChkTrabajaFestivos.Properties.AutoWidth = true
		Me.ChkTrabajaFestivos.Properties.Caption = "Trabaja Festivos"
		Me.ChkTrabajaFestivos.Size = New System.Drawing.Size(102, 19)
		Me.ChkTrabajaFestivos.TabIndex = 12
		'
		'TxtHoraF
		'
		Me.TxtHoraF.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtHoraF.EnterMoveNextControl = true
		Me.TxtHoraF.Location = New System.Drawing.Point(86, 68)
		Me.TxtHoraF.Name = "TxtHoraF"
		Me.TxtHoraF.P_Defecto = CType(0,Byte)
		Me.TxtHoraF.P_Edicion = 1
		Me.TxtHoraF.P_HgiNavegar = Nothing
		Me.TxtHoraF.P_Muestra = false
		Me.TxtHoraF.P_Tabla = ""
		Me.TxtHoraF.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtHoraF.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtHoraF.Properties.Appearance.Options.UseBackColor = true
		Me.TxtHoraF.Properties.Appearance.Options.UseForeColor = true
		Me.TxtHoraF.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtHoraF.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHoraF.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtHoraF.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtHoraF.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtHoraF.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtHoraF.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtHoraF.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtHoraF.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtHoraF.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtHoraF.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtHoraF.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHoraF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtHoraF.Size = New System.Drawing.Size(79, 20)
		Me.TxtHoraF.TabIndex = 7
		Me.TxtHoraF.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Label4
		'
		Me.Label4.BackColor = System.Drawing.Color.Transparent
		Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label4.Location = New System.Drawing.Point(5, 94)
		Me.Label4.Name = "Label4"
		Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label4.Size = New System.Drawing.Size(65, 16)
		Me.Label4.TabIndex = 8
		Me.Label4.Text = "&Horas Base"
		'
		'HgiText3
		'
		Me.HgiText3.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiText3.EnterMoveNextControl = true
		Me.HgiText3.Location = New System.Drawing.Point(86, 89)
		Me.HgiText3.Name = "HgiText3"
		Me.HgiText3.P_Defecto = CType(0,Byte)
		Me.HgiText3.P_Edicion = 1
		Me.HgiText3.P_HgiNavegar = Nothing
		Me.HgiText3.P_Muestra = false
		Me.HgiText3.P_Tabla = ""
		Me.HgiText3.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiText3.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiText3.Properties.Appearance.Options.UseBackColor = true
		Me.HgiText3.Properties.Appearance.Options.UseForeColor = true
		Me.HgiText3.Properties.Appearance.Options.UseTextOptions = true
		Me.HgiText3.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiText3.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiText3.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiText3.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.HgiText3.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.HgiText3.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiText3.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiText3.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.HgiText3.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.HgiText3.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.HgiText3.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiText3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiText3.Properties.Mask.EditMask = "n5"
		Me.HgiText3.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.HgiText3.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.HgiText3.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.HgiText3.Size = New System.Drawing.Size(51, 20)
		Me.HgiText3.TabIndex = 9
		Me.HgiText3.TipoDato = FworkHgi.HgiText.TipoDatos.Libre
		'
		'Label3
		'
		Me.Label3.BackColor = System.Drawing.Color.Transparent
		Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label3.Location = New System.Drawing.Point(5, 75)
		Me.Label3.Name = "Label3"
		Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label3.Size = New System.Drawing.Size(65, 16)
		Me.Label3.TabIndex = 6
		Me.Label3.Text = "&Hora Final"
		'
		'Label1
		'
		Me.Label1.BackColor = System.Drawing.Color.Transparent
		Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1.Location = New System.Drawing.Point(5, 54)
		Me.Label1.Name = "Label1"
		Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label1.Size = New System.Drawing.Size(65, 16)
		Me.Label1.TabIndex = 4
		Me.Label1.Text = "&Hora Inicio"
		'
		'HgiText2
		'
		Me.HgiText2.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiText2.EnterMoveNextControl = true
		Me.HgiText2.Location = New System.Drawing.Point(86, 25)
		Me.HgiText2.Name = "HgiText2"
		Me.HgiText2.P_Defecto = CType(0,Byte)
		Me.HgiText2.P_Edicion = 1
		Me.HgiText2.P_HgiNavegar = Nothing
		Me.HgiText2.P_Muestra = false
		Me.HgiText2.P_Tabla = ""
		Me.HgiText2.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiText2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiText2.Properties.Appearance.Options.UseBackColor = true
		Me.HgiText2.Properties.Appearance.Options.UseForeColor = true
		Me.HgiText2.Properties.Appearance.Options.UseTextOptions = true
		Me.HgiText2.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiText2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiText2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiText2.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.HgiText2.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.HgiText2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiText2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiText2.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.HgiText2.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.HgiText2.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.HgiText2.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiText2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiText2.Properties.ValidateOnEnterKey = true
		Me.HgiText2.Size = New System.Drawing.Size(387, 20)
		Me.HgiText2.TabIndex = 3
		Me.HgiText2.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiText1
		'
		Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiText1.EnterMoveNextControl = true
		Me.HgiText1.Location = New System.Drawing.Point(86, 4)
		Me.HgiText1.Name = "HgiText1"
		Me.HgiText1.P_Defecto = CType(0,Byte)
		Me.HgiText1.P_Edicion = 1
		Me.HgiText1.P_HgiNavegar = Nothing
		Me.HgiText1.P_Muestra = false
		Me.HgiText1.P_Tabla = ""
		Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiText1.Properties.Appearance.Options.UseBackColor = true
		Me.HgiText1.Properties.Appearance.Options.UseForeColor = true
		Me.HgiText1.Properties.Appearance.Options.UseTextOptions = true
		Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiText1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiText1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiText1.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.HgiText1.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.HgiText1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiText1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiText1.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.HgiText1.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.HgiText1.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.HgiText1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiText1.Properties.ValidateOnEnterKey = true
		Me.HgiText1.Size = New System.Drawing.Size(66, 20)
		Me.HgiText1.TabIndex = 1
		Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'_LAbel1_1
		'
		Me._LAbel1_1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
		Me._LAbel1_1.BackColor = System.Drawing.Color.Transparent
		Me._LAbel1_1.Cursor = System.Windows.Forms.Cursors.Default
		Me._LAbel1_1.ForeColor = System.Drawing.SystemColors.ControlText
		Me._LAbel1_1.Location = New System.Drawing.Point(5, 3)
		Me._LAbel1_1.Name = "_LAbel1_1"
		Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
		Me._LAbel1_1.TabIndex = 0
		Me._LAbel1_1.Text = "&Código "
		'
		'Label2
		'
		Me.Label2.BackColor = System.Drawing.Color.Transparent
		Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label2.Location = New System.Drawing.Point(5, 25)
		Me.Label2.Name = "Label2"
		Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label2.Size = New System.Drawing.Size(65, 16)
		Me.Label2.TabIndex = 2
		Me.Label2.Text = "&Descripción"
		'
		'TxtHoraI
		'
		Me.TxtHoraI.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtHoraI.EnterMoveNextControl = true
		Me.TxtHoraI.Location = New System.Drawing.Point(86, 46)
		Me.TxtHoraI.Name = "TxtHoraI"
		Me.TxtHoraI.P_Defecto = CType(0,Byte)
		Me.TxtHoraI.P_Edicion = 1
		Me.TxtHoraI.P_HgiNavegar = Nothing
		Me.TxtHoraI.P_Muestra = true
		Me.TxtHoraI.P_Tabla = ""
		Me.TxtHoraI.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtHoraI.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtHoraI.Properties.Appearance.Options.UseBackColor = true
		Me.TxtHoraI.Properties.Appearance.Options.UseForeColor = true
		Me.TxtHoraI.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtHoraI.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHoraI.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtHoraI.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtHoraI.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtHoraI.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtHoraI.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtHoraI.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtHoraI.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtHoraI.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtHoraI.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtHoraI.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHoraI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtHoraI.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.TxtHoraI.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtHoraI.Size = New System.Drawing.Size(79, 20)
		Me.TxtHoraI.TabIndex = 5
		Me.TxtHoraI.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Detalle
		'
		Me.Detalle.Controls.Add(Me.HgiGrid1)
		Me.Detalle.Name = "Detalle"
		Me.Detalle.Size = New System.Drawing.Size(500, 223)
		Me.Detalle.Tag = -1
		Me.Detalle.Text = "Detalle"
		'
		'HgiGrid1
		'
		Me.HgiGrid1.Adicionar = true
		Me.HgiGrid1.AutoGuardar = false
		Me.HgiGrid1.CamposAnt = true
		Me.HgiGrid1.Defecto = true
		Me.HgiGrid1.DesactivarEvento = false
		Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
		Me.HgiGrid1.Location = New System.Drawing.Point(3, 3)
		Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = false
		Me.HgiGrid1.MuestraGrupo = false
		Me.HgiGrid1.MuestraTitulo = false
		Me.HgiGrid1.Name = "HgiGrid1"
		Me.HgiGrid1.P_Edicion = 1
		Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
		Me.HgiGrid1.Size = New System.Drawing.Size(493, 214)
		Me.HgiGrid1.SoloLectura = false
		Me.HgiGrid1.SoloLecturaW = false
		Me.HgiGrid1.TabIndex = 0
		Me.HgiGrid1.TeclaMaestro = false
		Me.HgiGrid1.Titulo = Nothing
		Me.HgiGrid1.ValidaCeros = true
		'
		'RepositoryItemCheckEdit1
		'
		Me.RepositoryItemCheckEdit1.AutoHeight = false
		Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
		'
		'RepositoryItemTimeEdit1
		'
		Me.RepositoryItemTimeEdit1.AutoHeight = false
		Me.RepositoryItemTimeEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.RepositoryItemTimeEdit1.Name = "RepositoryItemTimeEdit1"
		'
		'DxErrorProvider1
		'
		Me.DxErrorProvider1.ContainerControl = Me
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
		Me.PanelTitulo.Location = New System.Drawing.Point(12, 2)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = true
		Me.PanelTitulo.Size = New System.Drawing.Size(523, 35)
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
		'HgiNavegar1
		'
		Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
		Me.HgiNavegar1.Location = New System.Drawing.Point(6, 273)
		Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 39)
		Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
		Me.HgiNavegar1.Name = "HgiNavegar1"
		Me.HgiNavegar1.Size = New System.Drawing.Size(520, 39)
		Me.HgiNavegar1.TabIndex = 1
		'
		'FrmTurnos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(567, 340)
		Me.Controls.Add(Me.HgiNavegar1)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.XtraTabControl1)
		Me.Cursor = System.Windows.Forms.Cursors.Default
		Me.HelpButton = true
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MinimumSize = New System.Drawing.Size(16, 248)
		Me.Name = "FrmTurnos"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
		Me.Tag = "ATurnos"
		Me.Text = "Titulo"
		CType(Me.XtraTabControl1,System.ComponentModel.ISupportInitialize).EndInit
		Me.XtraTabControl1.ResumeLayout(false)
		Me.Registro.ResumeLayout(false)
		Me.PanelPpal.ResumeLayout(false)
		Me.PanelPpal.PerformLayout
		CType(Me.ChkDescanso.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkBaseFactura.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtTiempo.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkCompensaFestivos.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkTrabajaFestivos.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtHoraF.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiText3.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiText2.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiText1.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtHoraI.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.Detalle.ResumeLayout(false)
		CType(Me.HgiGrid1,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemCheckEdit1,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemTimeEdit1,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DxErrorProvider1,System.ComponentModel.ISupportInitialize).EndInit
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelTitulo.PerformLayout
		Me.ResumeLayout(false)

End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
    Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiText2 As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents Label3 As System.Windows.Forms.Label
    Public WithEvents Label1 As System.Windows.Forms.Label
    Public WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents HgiText3 As FworkHgi.HgiText
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Friend WithEvents TxtHoraI As FworkHgi.HgiText
    Friend WithEvents TxtHoraF As FworkHgi.HgiText

    Friend WithEvents ChkCompensaFestivos As FworkHgi.HgiCheck
    Friend WithEvents ChkTrabajaFestivos As FworkHgi.HgiCheck
    Public WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TxtTiempo As FworkHgi.HgiText
    Friend WithEvents ChkBaseFactura As FworkHgi.HgiCheck
    Public WithEvents HgiNavegar1 As HgiNavegar
    Friend WithEvents ChkDescanso As HgiCheck
	Friend WithEvents CmdActualizarE As HgiBoton

#End Region
End Class