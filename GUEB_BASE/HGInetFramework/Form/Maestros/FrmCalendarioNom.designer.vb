Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmCalendarioNom

#Region "Código generado por el Diseñador de Windows Forms "
    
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCalendarioNom))
		Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
		Me.XtraTabControl1 = New FworkHgi.HgiTab()
		Me.Registro = New DevExpress.XtraTab.XtraTabPage()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.Label4 = New System.Windows.Forms.Label()
		Me.Label2 = New System.Windows.Forms.Label()
		Me.ChkNovedadesP = New FworkHgi.HgiCheck()
		Me.TxtDescripcion = New FworkHgi.HgiText()
		Me.HgiLabel6 = New FworkHgi.HgiLabel()
		Me.TxtFestivos = New FworkHgi.HgiText()
		Me.Grupo = New System.Windows.Forms.GroupBox()
		Me.ChkFestivosTL = New FworkHgi.HgiCheck()
		Me.TxtHorasTl = New FworkHgi.HgiText()
		Me.HgiLabel5 = New FworkHgi.HgiLabel()
		Me.DgrTiempo = New FworkHgi.HgiGrid()
		Me.TxtNumero = New FworkHgi.HgiText()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.TxtMes = New FworkHgi.HgiText()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.TxtHoras = New FworkHgi.HgiText()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.TxtDias = New FworkHgi.HgiText()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.HgiGrid2 = New FworkHgi.HgiGrid()
		Me.TxtAgno = New FworkHgi.HgiText()
		Me.Label7 = New System.Windows.Forms.Label()
		Me.DateFechaF = New DevExpress.XtraEditors.DateEdit()
		Me.Label3 = New System.Windows.Forms.Label()
		Me.DateFechaI = New DevExpress.XtraEditors.DateEdit()
		Me.HgiText1 = New FworkHgi.HgiText()
		Me._LAbel1_1 = New System.Windows.Forms.Label()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
		Me.HgiGrid1 = New FworkHgi.HgiGrid()
		Me.RepositoryItemTextEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
		Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
		CType(Me.XtraTabControl1,System.ComponentModel.ISupportInitialize).BeginInit
		Me.XtraTabControl1.SuspendLayout
		Me.Registro.SuspendLayout
		Me.PanelPpal.SuspendLayout
		CType(Me.ChkNovedadesP.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtDescripcion.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtFestivos.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.Grupo.SuspendLayout
		CType(Me.ChkFestivosTL.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtHorasTl.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DgrTiempo,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtNumero.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtMes.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtHoras.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtDias.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiGrid2,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtAgno.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DateFechaF.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DateFechaF.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DateFechaI.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DateFechaI.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiText1.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.Detalle.SuspendLayout
		CType(Me.HgiGrid1,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemTextEdit1,System.ComponentModel.ISupportInitialize).BeginInit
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
		Me.XtraTabControl1.Size = New System.Drawing.Size(639, 229)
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
		Me.Registro.Size = New System.Drawing.Size(610, 223)
		Me.Registro.Tag = -1
		Me.Registro.Text = "Registro"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = true
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.Label4)
		Me.PanelPpal.Controls.Add(Me.Label2)
		Me.PanelPpal.Controls.Add(Me.ChkNovedadesP)
		Me.PanelPpal.Controls.Add(Me.TxtDescripcion)
		Me.PanelPpal.Controls.Add(Me.HgiLabel6)
		Me.PanelPpal.Controls.Add(Me.TxtFestivos)
		Me.PanelPpal.Controls.Add(Me.Grupo)
		Me.PanelPpal.Controls.Add(Me.TxtNumero)
		Me.PanelPpal.Controls.Add(Me.HgiLabel4)
		Me.PanelPpal.Controls.Add(Me.TxtMes)
		Me.PanelPpal.Controls.Add(Me.HgiLabel3)
		Me.PanelPpal.Controls.Add(Me.TxtHoras)
		Me.PanelPpal.Controls.Add(Me.HgiLabel2)
		Me.PanelPpal.Controls.Add(Me.TxtDias)
		Me.PanelPpal.Controls.Add(Me.HgiLabel1)
		Me.PanelPpal.Controls.Add(Me.HgiGrid2)
		Me.PanelPpal.Controls.Add(Me.TxtAgno)
		Me.PanelPpal.Controls.Add(Me.Label7)
		Me.PanelPpal.Controls.Add(Me.DateFechaF)
		Me.PanelPpal.Controls.Add(Me.Label3)
		Me.PanelPpal.Controls.Add(Me.DateFechaI)
		Me.PanelPpal.Controls.Add(Me.HgiText1)
		Me.PanelPpal.Controls.Add(Me._LAbel1_1)
		Me.PanelPpal.Controls.Add(Me.Label1)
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
		Me.PanelPpal.Size = New System.Drawing.Size(610, 223)
		Me.PanelPpal.TabIndex = 0
		'
		'Label4
		'
		Me.Label4.BackColor = System.Drawing.Color.Transparent
		Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label4.Location = New System.Drawing.Point(386, 10)
		Me.Label4.Name = "Label4"
		Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label4.Size = New System.Drawing.Size(31, 14)
		Me.Label4.TabIndex = 23
		Me.Label4.Text = "Año"
		'
		'Label2
		'
		Me.Label2.BackColor = System.Drawing.Color.Transparent
		Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label2.Location = New System.Drawing.Point(5, 7)
		Me.Label2.Name = "Label2"
		Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label2.Size = New System.Drawing.Size(65, 17)
		Me.Label2.TabIndex = 22
		Me.Label2.Text = "Periodo"
		'
		'ChkNovedadesP
		'
		Me.ChkNovedadesP.DeshabilitaM = true
		Me.ChkNovedadesP.Location = New System.Drawing.Point(8, 193)
		Me.ChkNovedadesP.Name = "ChkNovedadesP"
		Me.ChkNovedadesP.P_Edicion = 1
		Me.ChkNovedadesP.Properties.AutoHeight = false
		Me.ChkNovedadesP.Properties.AutoWidth = true
		Me.ChkNovedadesP.Properties.Caption = "Novedades Periodo"
		Me.ChkNovedadesP.Size = New System.Drawing.Size(115, 18)
		Me.ChkNovedadesP.TabIndex = 21
		Me.ChkNovedadesP.ToolTip = "Si está activo solo  liquida  las novedades del periodo, sin tener en cuenta nove"& _ 
    "dades generales."&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)
		'
		'TxtDescripcion
		'
		Me.TxtDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDescripcion.EnterMoveNextControl = true
		Me.TxtDescripcion.Location = New System.Drawing.Point(76, 167)
		Me.TxtDescripcion.Name = "TxtDescripcion"
		Me.TxtDescripcion.P_Defecto = CType(0,Byte)
		Me.TxtDescripcion.P_Edicion = 1
		Me.TxtDescripcion.P_HgiNavegar = Nothing
		Me.TxtDescripcion.P_Muestra = false
		Me.TxtDescripcion.P_Tabla = ""
		Me.TxtDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtDescripcion.Properties.Appearance.Options.UseBackColor = true
		Me.TxtDescripcion.Properties.Appearance.Options.UseForeColor = true
		Me.TxtDescripcion.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDescripcion.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtDescripcion.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtDescripcion.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtDescripcion.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtDescripcion.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtDescripcion.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDescripcion.Properties.ValidateOnEnterKey = true
		Me.TxtDescripcion.Size = New System.Drawing.Size(252, 20)
		Me.TxtDescripcion.TabIndex = 9
		Me.TxtDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel6
		'
		Me.HgiLabel6.Location = New System.Drawing.Point(5, 167)
		Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel6.Name = "HgiLabel6"
		Me.HgiLabel6.P_Defecto = CType(0,Byte)
		Me.HgiLabel6.P_Edicion = 1
		Me.HgiLabel6.Size = New System.Drawing.Size(54, 20)
		Me.HgiLabel6.TabIndex = 19
		Me.HgiLabel6.Text = "Descripcion"
		Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtFestivos
		'
		Me.TxtFestivos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtFestivos.EnterMoveNextControl = true
		Me.TxtFestivos.Location = New System.Drawing.Point(293, 4)
		Me.TxtFestivos.Name = "TxtFestivos"
		Me.TxtFestivos.P_Defecto = CType(0,Byte)
		Me.TxtFestivos.P_Edicion = 1
		Me.TxtFestivos.P_HgiNavegar = Nothing
		Me.TxtFestivos.P_Muestra = false
		Me.TxtFestivos.P_Tabla = ""
		Me.TxtFestivos.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtFestivos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtFestivos.Properties.Appearance.Options.UseBackColor = true
		Me.TxtFestivos.Properties.Appearance.Options.UseForeColor = true
		Me.TxtFestivos.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtFestivos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtFestivos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtFestivos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtFestivos.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtFestivos.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtFestivos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtFestivos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtFestivos.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtFestivos.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtFestivos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtFestivos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtFestivos.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtFestivos.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtFestivos.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtFestivos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtFestivos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtFestivos.Properties.ValidateOnEnterKey = true
		Me.TxtFestivos.Size = New System.Drawing.Size(36, 20)
		Me.TxtFestivos.TabIndex = 10
		Me.TxtFestivos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Grupo
		'
		Me.Grupo.Controls.Add(Me.ChkFestivosTL)
		Me.Grupo.Controls.Add(Me.TxtHorasTl)
		Me.Grupo.Controls.Add(Me.HgiLabel5)
		Me.Grupo.Controls.Add(Me.DgrTiempo)
		Me.Grupo.Location = New System.Drawing.Point(334, 30)
		Me.Grupo.Name = "Grupo"
		Me.Grupo.Size = New System.Drawing.Size(276, 146)
		Me.Grupo.TabIndex = 30
		Me.Grupo.TabStop = false
		Me.Grupo.Text = "Tiempo Laborado"
		'
		'ChkFestivosTL
		'
		Me.ChkFestivosTL.DeshabilitaM = true
		Me.ChkFestivosTL.Location = New System.Drawing.Point(126, 15)
		Me.ChkFestivosTL.Name = "ChkFestivosTL"
		Me.ChkFestivosTL.P_Edicion = 1
		Me.ChkFestivosTL.Properties.AutoHeight = false
		Me.ChkFestivosTL.Properties.AutoWidth = true
		Me.ChkFestivosTL.Properties.Caption = "Festivos"
		Me.ChkFestivosTL.Size = New System.Drawing.Size(62, 18)
		Me.ChkFestivosTL.TabIndex = 12
		'
		'TxtHorasTl
		'
		Me.TxtHorasTl.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtHorasTl.EnterMoveNextControl = true
		Me.TxtHorasTl.Location = New System.Drawing.Point(62, 15)
		Me.TxtHorasTl.Name = "TxtHorasTl"
		Me.TxtHorasTl.P_Defecto = CType(0,Byte)
		Me.TxtHorasTl.P_Edicion = 1
		Me.TxtHorasTl.P_HgiNavegar = Nothing
		Me.TxtHorasTl.P_Muestra = false
		Me.TxtHorasTl.P_Tabla = ""
		Me.TxtHorasTl.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtHorasTl.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtHorasTl.Properties.Appearance.Options.UseBackColor = true
		Me.TxtHorasTl.Properties.Appearance.Options.UseForeColor = true
		Me.TxtHorasTl.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtHorasTl.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHorasTl.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtHorasTl.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtHorasTl.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtHorasTl.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtHorasTl.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtHorasTl.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtHorasTl.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtHorasTl.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtHorasTl.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtHorasTl.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtHorasTl.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtHorasTl.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtHorasTl.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtHorasTl.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHorasTl.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtHorasTl.Properties.ValidateOnEnterKey = true
		Me.TxtHorasTl.Size = New System.Drawing.Size(36, 20)
		Me.TxtHorasTl.TabIndex = 11
		Me.TxtHorasTl.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel5
		'
		Me.HgiLabel5.Location = New System.Drawing.Point(13, 15)
		Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel5.Name = "HgiLabel5"
		Me.HgiLabel5.P_Defecto = CType(0,Byte)
		Me.HgiLabel5.P_Edicion = 1
		Me.HgiLabel5.Size = New System.Drawing.Size(28, 20)
		Me.HgiLabel5.TabIndex = 23
		Me.HgiLabel5.Text = "Horas"
		Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'DgrTiempo
		'
		Me.DgrTiempo.Adicionar = true
		Me.DgrTiempo.AutoGuardar = false
		Me.DgrTiempo.CamposAnt = true
		Me.DgrTiempo.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrTiempo.Defecto = true
		Me.DgrTiempo.DesactivarEvento = false
		Me.DgrTiempo.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrTiempo.Location = New System.Drawing.Point(13, 41)
		Me.DgrTiempo.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrTiempo.LookAndFeel.UseDefaultLookAndFeel = false
		Me.DgrTiempo.MuestraGrupo = false
		Me.DgrTiempo.MuestraTitulo = false
		Me.DgrTiempo.Name = "DgrTiempo"
		Me.DgrTiempo.P_Edicion = 1
		Me.DgrTiempo.Size = New System.Drawing.Size(263, 99)
		Me.DgrTiempo.SoloLectura = false
		Me.DgrTiempo.SoloLecturaW = false
		Me.DgrTiempo.TabIndex = 22
		Me.DgrTiempo.TabStop = false
		Me.DgrTiempo.TeclaMaestro = false
		Me.DgrTiempo.Titulo = Nothing
		Me.DgrTiempo.ValidaCeros = true
		'
		'TxtNumero
		'
		Me.TxtNumero.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtNumero.EnterMoveNextControl = true
		Me.TxtNumero.Location = New System.Drawing.Point(76, 145)
		Me.TxtNumero.Name = "TxtNumero"
		Me.TxtNumero.P_Defecto = CType(0,Byte)
		Me.TxtNumero.P_Edicion = 1
		Me.TxtNumero.P_HgiNavegar = Nothing
		Me.TxtNumero.P_Muestra = false
		Me.TxtNumero.P_Tabla = ""
		Me.TxtNumero.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtNumero.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtNumero.Properties.Appearance.Options.UseBackColor = true
		Me.TxtNumero.Properties.Appearance.Options.UseForeColor = true
		Me.TxtNumero.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtNumero.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtNumero.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtNumero.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtNumero.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtNumero.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtNumero.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtNumero.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtNumero.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtNumero.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtNumero.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtNumero.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtNumero.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtNumero.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtNumero.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtNumero.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtNumero.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtNumero.Properties.ValidateOnEnterKey = true
		Me.TxtNumero.Size = New System.Drawing.Size(47, 20)
		Me.TxtNumero.TabIndex = 8
		Me.TxtNumero.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Location = New System.Drawing.Point(5, 145)
		Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0,Byte)
		Me.HgiLabel4.P_Edicion = 1
		Me.HgiLabel4.Size = New System.Drawing.Size(37, 20)
		Me.HgiLabel4.TabIndex = 13
		Me.HgiLabel4.Text = "Numero"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtMes
		'
		Me.TxtMes.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtMes.EnterMoveNextControl = true
		Me.TxtMes.Location = New System.Drawing.Point(76, 124)
		Me.TxtMes.Name = "TxtMes"
		Me.TxtMes.P_Defecto = CType(0,Byte)
		Me.TxtMes.P_Edicion = 1
		Me.TxtMes.P_HgiNavegar = Nothing
		Me.TxtMes.P_Muestra = false
		Me.TxtMes.P_Tabla = ""
		Me.TxtMes.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtMes.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtMes.Properties.Appearance.Options.UseBackColor = true
		Me.TxtMes.Properties.Appearance.Options.UseForeColor = true
		Me.TxtMes.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtMes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtMes.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtMes.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtMes.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtMes.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtMes.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtMes.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtMes.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtMes.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtMes.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtMes.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtMes.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtMes.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtMes.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtMes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtMes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtMes.Properties.ValidateOnEnterKey = true
		Me.TxtMes.Size = New System.Drawing.Size(47, 20)
		Me.TxtMes.TabIndex = 7
		Me.TxtMes.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Location = New System.Drawing.Point(5, 124)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0,Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(19, 20)
		Me.HgiLabel3.TabIndex = 11
		Me.HgiLabel3.Text = "Mes"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtHoras
		'
		Me.TxtHoras.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtHoras.EnterMoveNextControl = true
		Me.TxtHoras.Location = New System.Drawing.Point(76, 103)
		Me.TxtHoras.Name = "TxtHoras"
		Me.TxtHoras.P_Defecto = CType(0,Byte)
		Me.TxtHoras.P_Edicion = 1
		Me.TxtHoras.P_HgiNavegar = Nothing
		Me.TxtHoras.P_Muestra = false
		Me.TxtHoras.P_Tabla = ""
		Me.TxtHoras.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtHoras.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtHoras.Properties.Appearance.Options.UseBackColor = true
		Me.TxtHoras.Properties.Appearance.Options.UseForeColor = true
		Me.TxtHoras.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtHoras.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHoras.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtHoras.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtHoras.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtHoras.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtHoras.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtHoras.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtHoras.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtHoras.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtHoras.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtHoras.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtHoras.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtHoras.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtHoras.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtHoras.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHoras.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtHoras.Properties.Mask.EditMask = "n2"
		Me.TxtHoras.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtHoras.Properties.ValidateOnEnterKey = true
		Me.TxtHoras.Size = New System.Drawing.Size(47, 20)
		Me.TxtHoras.TabIndex = 6
		Me.TxtHoras.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Location = New System.Drawing.Point(5, 103)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0,Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(28, 20)
		Me.HgiLabel2.TabIndex = 9
		Me.HgiLabel2.Text = "Horas"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtDias
		'
		Me.TxtDias.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDias.EnterMoveNextControl = true
		Me.TxtDias.Location = New System.Drawing.Point(76, 82)
		Me.TxtDias.Name = "TxtDias"
		Me.TxtDias.P_Defecto = CType(0,Byte)
		Me.TxtDias.P_Edicion = 1
		Me.TxtDias.P_HgiNavegar = Nothing
		Me.TxtDias.P_Muestra = false
		Me.TxtDias.P_Tabla = ""
		Me.TxtDias.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDias.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtDias.Properties.Appearance.Options.UseBackColor = true
		Me.TxtDias.Properties.Appearance.Options.UseForeColor = true
		Me.TxtDias.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtDias.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDias.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtDias.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtDias.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtDias.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtDias.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtDias.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtDias.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtDias.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtDias.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtDias.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtDias.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtDias.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtDias.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtDias.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDias.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDias.Properties.ValidateOnEnterKey = true
		Me.TxtDias.Size = New System.Drawing.Size(47, 20)
		Me.TxtDias.TabIndex = 5
		Me.TxtDias.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(5, 82)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0,Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(20, 20)
		Me.HgiLabel1.TabIndex = 6
		Me.HgiLabel1.Text = "Dias"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiGrid2
		'
		Me.HgiGrid2.Adicionar = true
		Me.HgiGrid2.AutoGuardar = false
		Me.HgiGrid2.CamposAnt = true
		Me.HgiGrid2.Defecto = true
		Me.HgiGrid2.DesactivarEvento = false
		Me.HgiGrid2.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.HgiGrid2.Location = New System.Drawing.Point(167, 46)
		Me.HgiGrid2.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiGrid2.LookAndFeel.UseDefaultLookAndFeel = false
		Me.HgiGrid2.MuestraGrupo = false
		Me.HgiGrid2.MuestraTitulo = false
		Me.HgiGrid2.Name = "HgiGrid2"
		Me.HgiGrid2.P_Edicion = 1
		Me.HgiGrid2.Size = New System.Drawing.Size(148, 114)
		Me.HgiGrid2.SoloLectura = false
		Me.HgiGrid2.SoloLecturaW = false
		Me.HgiGrid2.TabIndex = 16
		Me.HgiGrid2.TabStop = false
		Me.HgiGrid2.TeclaMaestro = false
		Me.HgiGrid2.Titulo = Nothing
		Me.HgiGrid2.ValidaCeros = true
		'
		'TxtAgno
		'
		Me.TxtAgno.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtAgno.EnterMoveNextControl = true
		Me.TxtAgno.Location = New System.Drawing.Point(423, 8)
		Me.TxtAgno.Name = "TxtAgno"
		Me.TxtAgno.P_Defecto = CType(0,Byte)
		Me.TxtAgno.P_Edicion = 1
		Me.TxtAgno.P_HgiNavegar = Nothing
		Me.TxtAgno.P_Muestra = false
		Me.TxtAgno.P_Tabla = ""
		Me.TxtAgno.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtAgno.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtAgno.Properties.Appearance.Options.UseBackColor = true
		Me.TxtAgno.Properties.Appearance.Options.UseForeColor = true
		Me.TxtAgno.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtAgno.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtAgno.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtAgno.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtAgno.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtAgno.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtAgno.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtAgno.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtAgno.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtAgno.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtAgno.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtAgno.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtAgno.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtAgno.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtAgno.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtAgno.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtAgno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtAgno.Properties.ValidateOnEnterKey = true
		Me.TxtAgno.Size = New System.Drawing.Size(36, 20)
		Me.TxtAgno.TabIndex = 1
		Me.TxtAgno.TabStop = false
		Me.TxtAgno.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Label7
		'
		Me.Label7.BackColor = System.Drawing.Color.Transparent
		Me.Label7.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label7.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label7.Location = New System.Drawing.Point(232, 9)
		Me.Label7.Name = "Label7"
		Me.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label7.Size = New System.Drawing.Size(55, 19)
		Me.Label7.TabIndex = 15
		Me.Label7.Text = "Festivos"
		'
		'DateFechaF
		'
		Me.DateFechaF.EditValue = New Date(2009, 12, 14, 10, 26, 18, 0)
		Me.DateFechaF.EnterMoveNextControl = true
		Me.DateFechaF.Location = New System.Drawing.Point(76, 52)
		Me.DateFechaF.Name = "DateFechaF"
		Me.DateFechaF.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.DateFechaF.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.DateFechaF.Properties.Appearance.Options.UseBackColor = true
		Me.DateFechaF.Properties.Appearance.Options.UseForeColor = true
		Me.DateFechaF.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.DateFechaF.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.DateFechaF.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.DateFechaF.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.DateFechaF.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.DateFechaF.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.DateFechaF.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.DateFechaF.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.DateFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DateFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DateFechaF.Properties.NullDate = New Date(2009, 12, 14, 10, 37, 14, 267)
		Me.DateFechaF.Size = New System.Drawing.Size(85, 20)
		Me.DateFechaF.TabIndex = 4
		'
		'Label3
		'
		Me.Label3.BackColor = System.Drawing.Color.Transparent
		Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label3.Location = New System.Drawing.Point(5, 55)
		Me.Label3.Name = "Label3"
		Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label3.Size = New System.Drawing.Size(80, 17)
		Me.Label3.TabIndex = 4
		Me.Label3.Text = "Fecha Final"
		'
		'DateFechaI
		'
		Me.DateFechaI.EditValue = New Date(2009, 12, 14, 10, 25, 35, 0)
		Me.DateFechaI.EnterMoveNextControl = true
		Me.DateFechaI.Location = New System.Drawing.Point(76, 30)
		Me.DateFechaI.Name = "DateFechaI"
		Me.DateFechaI.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.DateFechaI.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.DateFechaI.Properties.Appearance.Options.UseBackColor = true
		Me.DateFechaI.Properties.Appearance.Options.UseForeColor = true
		Me.DateFechaI.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.DateFechaI.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.DateFechaI.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.DateFechaI.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.DateFechaI.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.DateFechaI.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.DateFechaI.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.DateFechaI.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.DateFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DateFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DateFechaI.Properties.NullDate = New Date(2009, 12, 14, 10, 37, 5, 548)
		Me.DateFechaI.Size = New System.Drawing.Size(85, 20)
		Me.DateFechaI.TabIndex = 3
		'
		'HgiText1
		'
		Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiText1.EnterMoveNextControl = true
		Me.HgiText1.Location = New System.Drawing.Point(76, 4)
		Me.HgiText1.Name = "HgiText1"
		Me.HgiText1.P_Defecto = CType(0,Byte)
		Me.HgiText1.P_Edicion = 1
		Me.HgiText1.P_HgiNavegar = Nothing
		Me.HgiText1.P_Muestra = false
		Me.HgiText1.P_Tabla = "TblCalendarioNom"
		Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiText1.Properties.Appearance.Options.UseBackColor = true
		Me.HgiText1.Properties.Appearance.Options.UseForeColor = true
		Me.HgiText1.Properties.Appearance.Options.UseTextOptions = true
		Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiText1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.HgiText1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.HgiText1.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.HgiText1.Properties.AppearanceDisabled.Options.UseForeColor = true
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
		Me.HgiText1.TabIndex = 2
		Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'_LAbel1_1
		'
		Me._LAbel1_1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
		Me._LAbel1_1.BackColor = System.Drawing.Color.Transparent
		Me._LAbel1_1.Cursor = System.Windows.Forms.Cursors.Default
		Me._LAbel1_1.ForeColor = System.Drawing.SystemColors.ControlText
		Me._LAbel1_1.Location = New System.Drawing.Point(5, -449)
		Me._LAbel1_1.Name = "_LAbel1_1"
		Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
		Me._LAbel1_1.TabIndex = 0
		Me._LAbel1_1.Text = "*Periodo "
		'
		'Label1
		'
		Me.Label1.BackColor = System.Drawing.Color.Transparent
		Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1.Location = New System.Drawing.Point(5, 33)
		Me.Label1.Name = "Label1"
		Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label1.Size = New System.Drawing.Size(80, 17)
		Me.Label1.TabIndex = 2
		Me.Label1.Text = "Fecha Inicial"
		'
		'Detalle
		'
		Me.Detalle.Controls.Add(Me.HgiGrid1)
		Me.Detalle.Name = "Detalle"
		Me.Detalle.Size = New System.Drawing.Size(610, 223)
		Me.Detalle.Tag = -1
		Me.Detalle.Text = "Detalle"
		'
		'HgiGrid1
		'
		Me.HgiGrid1.Adicionar = true
		Me.HgiGrid1.AutoGuardar = false
		Me.HgiGrid1.CamposAnt = true
		Me.HgiGrid1.Defecto = true
		Me.HgiGrid1.DesactivarEvento = true
		Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
		Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
		Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
		Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = false
		Me.HgiGrid1.MuestraGrupo = false
		Me.HgiGrid1.MuestraTitulo = false
		Me.HgiGrid1.Name = "HgiGrid1"
		Me.HgiGrid1.P_Edicion = 1
		Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemTextEdit1})
		Me.HgiGrid1.Size = New System.Drawing.Size(610, 223)
		Me.HgiGrid1.SoloLectura = true
		Me.HgiGrid1.SoloLecturaW = false
		Me.HgiGrid1.TabIndex = 0
		Me.HgiGrid1.TeclaMaestro = false
		Me.HgiGrid1.Titulo = Nothing
		Me.HgiGrid1.ValidaCeros = true
		'
		'RepositoryItemTextEdit1
		'
		Me.RepositoryItemTextEdit1.AutoHeight = false
		Me.RepositoryItemTextEdit1.DisplayFormat.FormatString = "n0"
		Me.RepositoryItemTextEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.RepositoryItemTextEdit1.EditFormat.FormatString = "n0"
		Me.RepositoryItemTextEdit1.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.RepositoryItemTextEdit1.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.RepositoryItemTextEdit1.Name = "RepositoryItemTextEdit1"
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
		Me.PanelTitulo.Size = New System.Drawing.Size(624, 35)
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
		Me.HgiNavegar1.TabIndex = 2
		'
		'FrmCalendarioNom
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(648, 332)
		Me.Controls.Add(Me.HgiNavegar1)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.XtraTabControl1)
		Me.Cursor = System.Windows.Forms.Cursors.Default
		Me.HelpButton = true
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MinimumSize = New System.Drawing.Size(16, 248)
		Me.Name = "FrmCalendarioNom"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
		Me.Tag = "ACalendario"
		Me.Text = "Titulo"
		CType(Me.XtraTabControl1,System.ComponentModel.ISupportInitialize).EndInit
		Me.XtraTabControl1.ResumeLayout(false)
		Me.Registro.ResumeLayout(false)
		Me.PanelPpal.ResumeLayout(false)
		Me.PanelPpal.PerformLayout
		CType(Me.ChkNovedadesP.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtDescripcion.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtFestivos.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.Grupo.ResumeLayout(false)
		Me.Grupo.PerformLayout
		CType(Me.ChkFestivosTL.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtHorasTl.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DgrTiempo,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtNumero.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtMes.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtHoras.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtDias.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiGrid2,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtAgno.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DateFechaF.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DateFechaF.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DateFechaI.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DateFechaI.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiText1.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.Detalle.ResumeLayout(false)
		CType(Me.HgiGrid1,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemTextEdit1,System.ComponentModel.ISupportInitialize).EndInit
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
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Friend WithEvents DateFechaI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents DateFechaF As DevExpress.XtraEditors.DateEdit
    Public WithEvents Label3 As System.Windows.Forms.Label
    Public WithEvents Label1 As System.Windows.Forms.Label
    Public WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TxtAgno As FworkHgi.HgiText
    Friend WithEvents HgiGrid2 As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemTextEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents TxtMes As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents TxtHoras As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtDias As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtNumero As FworkHgi.HgiText
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents Grupo As System.Windows.Forms.GroupBox
    Friend WithEvents TxtFestivos As FworkHgi.HgiText
    Friend WithEvents TxtDescripcion As FworkHgi.HgiText
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents ChkNovedadesP As FworkHgi.HgiCheck
    Friend WithEvents DgrTiempo As FworkHgi.HgiGrid
    Friend WithEvents ChkFestivosTL As FworkHgi.HgiCheck
    Friend WithEvents TxtHorasTl As FworkHgi.HgiText
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Public WithEvents HgiNavegar1 As HgiNavegar
    Public WithEvents Label4 As Label
    Public WithEvents Label2 As Label
#End Region
End Class