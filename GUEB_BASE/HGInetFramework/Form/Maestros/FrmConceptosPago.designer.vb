Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmConceptosPago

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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConceptosPago))
		Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
		Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
		Me.XtraTabControl1 = New FworkHgi.HgiTab()
		Me.Registro = New DevExpress.XtraTab.XtraTabPage()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.ChkValidaSaldoCartera = New FworkHgi.HgiCheck()
		Me.ChkActualizaValor = New FworkHgi.HgiCheck()
		Me.HgiTexTValor = New FworkHgi.HgiText()
		Me.Label5 = New System.Windows.Forms.Label()
		Me.TblCuentaNIIF = New FworkHgi.HgiComboTabla()
		Me.ChkCartera = New FworkHgi.HgiCheck()
		Me.Label3 = New System.Windows.Forms.Label()
		Me.RgComisiones = New FworkHgi.HgiRadioGrupo()
		Me.HgiCMTipo = New FworkHgi.HgiComboMultiple()
		Me.Label10 = New System.Windows.Forms.Label()
		Me.Label4 = New System.Windows.Forms.Label()
		Me.RadioGCuadre = New DevExpress.XtraEditors.RadioGroup()
		Me.TblCuentaPCGA = New FworkHgi.HgiComboTabla()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.HgiTextDescripcion = New FworkHgi.HgiText()
		Me.HgiText1 = New FworkHgi.HgiText()
		Me._LAbel1_1 = New System.Windows.Forms.Label()
		Me.Label2 = New System.Windows.Forms.Label()
		Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
		Me.HgiGrid1 = New FworkHgi.HgiGrid()
		Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
		Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
		Me.RepositoryItemRadioGroup1 = New DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup()
		Me.RepositoryItemRadioGroup2 = New DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup()
		Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
		Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		CType(Me.XtraTabControl1,System.ComponentModel.ISupportInitialize).BeginInit
		Me.XtraTabControl1.SuspendLayout
		Me.Registro.SuspendLayout
		Me.PanelPpal.SuspendLayout
		CType(Me.ChkValidaSaldoCartera.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkActualizaValor.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiTexTValor.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkCartera.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RgComisiones.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiCMTipo.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RadioGCuadre.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiTextDescripcion.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiText1.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.Detalle.SuspendLayout
		CType(Me.HgiGrid1,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemCheckEdit1,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemTimeEdit1,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemRadioGroup1,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemRadioGroup2,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemLookUpEdit1,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DxErrorProvider1,System.ComponentModel.ISupportInitialize).BeginInit
		Me.PanelTitulo.SuspendLayout
		Me.SuspendLayout
		'
		'HgiNavegar1
		'
		Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
		Me.HgiNavegar1.Location = New System.Drawing.Point(1, 274)
		Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 60)
		Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
		Me.HgiNavegar1.Name = "HgiNavegar1"
		Me.HgiNavegar1.Size = New System.Drawing.Size(520, 60)
		Me.HgiNavegar1.TabIndex = 0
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
		Me.XtraTabControl1.Location = New System.Drawing.Point(1, 37)
		Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
		Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = false
		Me.XtraTabControl1.Name = "XtraTabControl1"
		Me.XtraTabControl1.SelectedTabPage = Me.Registro
		Me.XtraTabControl1.Size = New System.Drawing.Size(529, 237)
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
		Me.Registro.Size = New System.Drawing.Size(500, 231)
		Me.Registro.Tag = -1
		Me.Registro.Text = "Registro"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = true
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.ChkValidaSaldoCartera)
		Me.PanelPpal.Controls.Add(Me.ChkActualizaValor)
		Me.PanelPpal.Controls.Add(Me.HgiTexTValor)
		Me.PanelPpal.Controls.Add(Me.Label5)
		Me.PanelPpal.Controls.Add(Me.TblCuentaNIIF)
		Me.PanelPpal.Controls.Add(Me.ChkCartera)
		Me.PanelPpal.Controls.Add(Me.Label3)
		Me.PanelPpal.Controls.Add(Me.RgComisiones)
		Me.PanelPpal.Controls.Add(Me.HgiCMTipo)
		Me.PanelPpal.Controls.Add(Me.Label10)
		Me.PanelPpal.Controls.Add(Me.Label4)
		Me.PanelPpal.Controls.Add(Me.RadioGCuadre)
		Me.PanelPpal.Controls.Add(Me.TblCuentaPCGA)
		Me.PanelPpal.Controls.Add(Me.Label1)
		Me.PanelPpal.Controls.Add(Me.HgiTextDescripcion)
		Me.PanelPpal.Controls.Add(Me.HgiText1)
		Me.PanelPpal.Controls.Add(Me._LAbel1_1)
		Me.PanelPpal.Controls.Add(Me.Label2)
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
		Me.PanelPpal.Size = New System.Drawing.Size(500, 231)
		Me.PanelPpal.TabIndex = 0
		'
		'ChkValidaSaldoCartera
		'
		Me.ChkValidaSaldoCartera.DeshabilitaM = true
		Me.ChkValidaSaldoCartera.Location = New System.Drawing.Point(7, 184)
		Me.ChkValidaSaldoCartera.Name = "ChkValidaSaldoCartera"
		Me.ChkValidaSaldoCartera.P_Edicion = 1
		Me.ChkValidaSaldoCartera.Properties.AutoHeight = false
		Me.ChkValidaSaldoCartera.Properties.AutoWidth = true
		Me.ChkValidaSaldoCartera.Properties.Caption = "Valida Saldo Cartera"
		Me.ChkValidaSaldoCartera.Size = New System.Drawing.Size(119, 19)
		Me.ChkValidaSaldoCartera.TabIndex = 38
		'
		'ChkActualizaValor
		'
		Me.ChkActualizaValor.DeshabilitaM = true
		Me.ChkActualizaValor.Location = New System.Drawing.Point(7, 159)
		Me.ChkActualizaValor.Name = "ChkActualizaValor"
		Me.ChkActualizaValor.P_Edicion = 1
		Me.ChkActualizaValor.Properties.AutoHeight = false
		Me.ChkActualizaValor.Properties.AutoWidth = true
		Me.ChkActualizaValor.Properties.Caption = "Actualiza Valor"
		Me.ChkActualizaValor.Size = New System.Drawing.Size(92, 19)
		Me.ChkActualizaValor.TabIndex = 37
		'
		'HgiTexTValor
		'
		Me.HgiTexTValor.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
		Me.HgiTexTValor.EnterMoveNextControl = true
		Me.HgiTexTValor.Location = New System.Drawing.Point(81, 67)
		Me.HgiTexTValor.Name = "HgiTexTValor"
		Me.HgiTexTValor.P_Defecto = CType(0,Byte)
		Me.HgiTexTValor.P_Edicion = 1
		Me.HgiTexTValor.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiTexTValor.P_Muestra = true
		Me.HgiTexTValor.P_Tabla = ""
		Me.HgiTexTValor.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiTexTValor.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTexTValor.Properties.Appearance.Options.UseBackColor = true
		Me.HgiTexTValor.Properties.Appearance.Options.UseForeColor = true
		Me.HgiTexTValor.Properties.Appearance.Options.UseTextOptions = true
		Me.HgiTexTValor.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTexTValor.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTexTValor.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTexTValor.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.HgiTexTValor.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.HgiTexTValor.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiTexTValor.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiTexTValor.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.HgiTexTValor.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.HgiTexTValor.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.HgiTexTValor.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTexTValor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTexTValor.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.HgiTexTValor.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.HgiTexTValor.Properties.ValidateOnEnterKey = true
		Me.HgiTexTValor.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.HgiTexTValor.Size = New System.Drawing.Size(150, 20)
		Me.HgiTexTValor.TabIndex = 36
		Me.HgiTexTValor.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'Label5
		'
		Me.Label5.BackColor = System.Drawing.Color.Transparent
		Me.Label5.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label5.Location = New System.Drawing.Point(6, 71)
		Me.Label5.Name = "Label5"
		Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label5.Size = New System.Drawing.Size(65, 16)
		Me.Label5.TabIndex = 35
		Me.Label5.Text = "Valor"
		'
		'TblCuentaNIIF
		'
		Me.TblCuentaNIIF._EsConsulta = false
		Me.TblCuentaNIIF._EsGrid = false
		Me.TblCuentaNIIF._EsPersonaliza = false
		Me.TblCuentaNIIF._EsTactil = false
		Me.TblCuentaNIIF.BackColor = System.Drawing.Color.Transparent
		Me.TblCuentaNIIF.CampoClave1 = Nothing
		Me.TblCuentaNIIF.CampoDes = Nothing
		Me.TblCuentaNIIF.Location = New System.Drawing.Point(9, 109)
		Me.TblCuentaNIIF.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCuentaNIIF.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCuentaNIIF.Name = "TblCuentaNIIF"
		Me.TblCuentaNIIF.P_Edicion = 1
		Me.TblCuentaNIIF.P_STT = Nothing
		Me.TblCuentaNIIF.P_Tooltip = Nothing
		Me.TblCuentaNIIF.PReadOnly = false
		Me.TblCuentaNIIF.Size = New System.Drawing.Size(354, 20)
		Me.TblCuentaNIIF.TabIndex = 34
		Me.TblCuentaNIIF.Tabla = "TblPlanContableNIIF"
		Me.TblCuentaNIIF.titulo = "Cuenta NIIF"
		'
		'ChkCartera
		'
		Me.ChkCartera.DeshabilitaM = true
		Me.ChkCartera.Location = New System.Drawing.Point(7, 134)
		Me.ChkCartera.Name = "ChkCartera"
		Me.ChkCartera.P_Edicion = 1
		Me.ChkCartera.Properties.AutoHeight = false
		Me.ChkCartera.Properties.AutoWidth = true
		Me.ChkCartera.Properties.Caption = "Actualiza Cartera"
		Me.ChkCartera.Size = New System.Drawing.Size(105, 19)
		Me.ChkCartera.TabIndex = 33
		'
		'Label3
		'
		Me.Label3.BackColor = System.Drawing.Color.Transparent
		Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label3.Location = New System.Drawing.Point(369, 97)
		Me.Label3.Name = "Label3"
		Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label3.Size = New System.Drawing.Size(63, 15)
		Me.Label3.TabIndex = 8
		Me.Label3.Text = "Comisiones"
		'
		'RgComisiones
		'
		Me.RgComisiones.DeshabilitaM = true
		Me.RgComisiones.Location = New System.Drawing.Point(369, 109)
		Me.RgComisiones.Name = "RgComisiones"
		Me.RgComisiones.P_Edicion = 1
		Me.RgComisiones.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgComisiones.Properties.Appearance.Options.UseBackColor = true
		Me.RgComisiones.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Suma"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Suma - Iva"), New DevExpress.XtraEditors.Controls.RadioGroupItem(3, "Resta"), New DevExpress.XtraEditors.Controls.RadioGroupItem(4, "Resta - Iva"), New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Ninguna")})
		Me.RgComisiones.Size = New System.Drawing.Size(82, 102)
		Me.RgComisiones.TabIndex = 9
		'
		'HgiCMTipo
		'
		Me.HgiCMTipo.EnterMoveNextControl = true
		Me.HgiCMTipo.Location = New System.Drawing.Point(81, 46)
		Me.HgiCMTipo.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiCMTipo.Name = "HgiCMTipo"
		Me.HgiCMTipo.P_Defecto = CType(0,Byte)
		Me.HgiCMTipo.P_Edicion = 1
		Me.HgiCMTipo.P_HgiNavegar = Nothing
		Me.HgiCMTipo.P_OcultarColumna0 = true
		Me.HgiCMTipo.P_OcultarColumna2 = true
		Me.HgiCMTipo.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiCMTipo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiCMTipo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiCMTipo.Properties.Appearance.Options.UseBackColor = true
		Me.HgiCMTipo.Properties.Appearance.Options.UseFont = true
		Me.HgiCMTipo.Properties.Appearance.Options.UseForeColor = true
		Me.HgiCMTipo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiCMTipo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiCMTipo.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.HgiCMTipo.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.HgiCMTipo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiCMTipo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiCMTipo.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.HgiCMTipo.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.HgiCMTipo.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.HgiCMTipo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiCMTipo.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.HgiCMTipo.Size = New System.Drawing.Size(150, 20)
		Me.HgiCMTipo.TabIndex = 5
		'
		'Label10
		'
		Me.Label10.BackColor = System.Drawing.Color.Transparent
		Me.Label10.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label10.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label10.Location = New System.Drawing.Point(6, 7)
		Me.Label10.Name = "Label10"
		Me.Label10.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label10.Size = New System.Drawing.Size(65, 16)
		Me.Label10.TabIndex = 0
		Me.Label10.Text = "Código"
		'
		'Label4
		'
		Me.Label4.BackColor = System.Drawing.Color.Transparent
		Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label4.Location = New System.Drawing.Point(221, 131)
		Me.Label4.Name = "Label4"
		Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label4.Size = New System.Drawing.Size(81, 15)
		Me.Label4.TabIndex = 10
		Me.Label4.Text = "Cuadre / Dcto"
		'
		'RadioGCuadre
		'
		Me.RadioGCuadre.Location = New System.Drawing.Point(224, 139)
		Me.RadioGCuadre.Name = "RadioGCuadre"
		Me.RadioGCuadre.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RadioGCuadre.Properties.Appearance.Options.UseBackColor = true
		Me.RadioGCuadre.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Suma"), New DevExpress.XtraEditors.Controls.RadioGroupItem(-1, "Resta"), New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Ninguna")})
		Me.RadioGCuadre.Size = New System.Drawing.Size(110, 64)
		Me.RadioGCuadre.TabIndex = 11
		'
		'TblCuentaPCGA
		'
		Me.TblCuentaPCGA._EsConsulta = false
		Me.TblCuentaPCGA._EsGrid = false
		Me.TblCuentaPCGA._EsPersonaliza = false
		Me.TblCuentaPCGA._EsTactil = false
		Me.TblCuentaPCGA.BackColor = System.Drawing.Color.Transparent
		Me.TblCuentaPCGA.CampoClave1 = Nothing
		Me.TblCuentaPCGA.CampoDes = Nothing
		Me.TblCuentaPCGA.Location = New System.Drawing.Point(8, 88)
		Me.TblCuentaPCGA.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCuentaPCGA.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCuentaPCGA.Name = "TblCuentaPCGA"
		Me.TblCuentaPCGA.P_Edicion = 1
		Me.TblCuentaPCGA.P_STT = Nothing
		Me.TblCuentaPCGA.P_Tooltip = Nothing
		Me.TblCuentaPCGA.PReadOnly = false
		Me.TblCuentaPCGA.Size = New System.Drawing.Size(354, 20)
		Me.TblCuentaPCGA.TabIndex = 6
		Me.TblCuentaPCGA.Tabla = "TblPlanContablePCGA"
		Me.TblCuentaPCGA.titulo = "Cuenta PCGA"
		'
		'Label1
		'
		Me.Label1.BackColor = System.Drawing.Color.Transparent
		Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1.Location = New System.Drawing.Point(5, 51)
		Me.Label1.Name = "Label1"
		Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label1.Size = New System.Drawing.Size(70, 14)
		Me.Label1.TabIndex = 4
		Me.Label1.Text = "Tipo"
		'
		'HgiTextDescripcion
		'
		Me.HgiTextDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextDescripcion.EnterMoveNextControl = true
		Me.HgiTextDescripcion.Location = New System.Drawing.Point(81, 25)
		Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
		Me.HgiTextDescripcion.P_Defecto = CType(0,Byte)
		Me.HgiTextDescripcion.P_Edicion = 1
		Me.HgiTextDescripcion.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiTextDescripcion.P_Muestra = true
		Me.HgiTextDescripcion.P_Tabla = ""
		Me.HgiTextDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiTextDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextDescripcion.Properties.Appearance.Options.UseBackColor = true
		Me.HgiTextDescripcion.Properties.Appearance.Options.UseForeColor = true
		Me.HgiTextDescripcion.Properties.Appearance.Options.UseTextOptions = true
		Me.HgiTextDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextDescripcion.Properties.ValidateOnEnterKey = true
		Me.HgiTextDescripcion.Size = New System.Drawing.Size(392, 20)
		Me.HgiTextDescripcion.TabIndex = 3
		Me.HgiTextDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiText1
		'
		Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiText1.EnterMoveNextControl = true
		Me.HgiText1.Location = New System.Drawing.Point(81, 4)
		Me.HgiText1.Name = "HgiText1"
		Me.HgiText1.P_Defecto = CType(0,Byte)
		Me.HgiText1.P_Edicion = 1
		Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiText1.P_Muestra = true
		Me.HgiText1.P_Tabla = "TblConceptosPago"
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
		Me._LAbel1_1.Location = New System.Drawing.Point(5, -139)
		Me._LAbel1_1.Name = "_LAbel1_1"
		Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
		Me._LAbel1_1.TabIndex = 32
		Me._LAbel1_1.Text = "*&Código "
		'
		'Label2
		'
		Me.Label2.BackColor = System.Drawing.Color.Transparent
		Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label2.Location = New System.Drawing.Point(5, 29)
		Me.Label2.Name = "Label2"
		Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label2.Size = New System.Drawing.Size(65, 16)
		Me.Label2.TabIndex = 2
		Me.Label2.Text = "Descripción"
		'
		'Detalle
		'
		Me.Detalle.Controls.Add(Me.HgiGrid1)
		Me.Detalle.Name = "Detalle"
		Me.Detalle.Size = New System.Drawing.Size(500, 231)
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
		Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1, Me.RepositoryItemRadioGroup1, Me.RepositoryItemRadioGroup2, Me.RepositoryItemLookUpEdit1})
		Me.HgiGrid1.Size = New System.Drawing.Size(500, 231)
		Me.HgiGrid1.SoloLectura = true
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
		'RepositoryItemRadioGroup1
		'
		Me.RepositoryItemRadioGroup1.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Suma"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Suma - Iva"), New DevExpress.XtraEditors.Controls.RadioGroupItem(3, "Resta"), New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Ninguna")})
		Me.RepositoryItemRadioGroup1.Name = "RepositoryItemRadioGroup1"
		'
		'RepositoryItemRadioGroup2
		'
		Me.RepositoryItemRadioGroup2.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Suma"), New DevExpress.XtraEditors.Controls.RadioGroupItem(-1, "Resta"), New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Núnguna")})
		Me.RepositoryItemRadioGroup2.Name = "RepositoryItemRadioGroup2"
		'
		'RepositoryItemLookUpEdit1
		'
		Me.RepositoryItemLookUpEdit1.AutoHeight = false
		Me.RepositoryItemLookUpEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.RepositoryItemLookUpEdit1.Name = "RepositoryItemLookUpEdit1"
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
		Me.PanelTitulo.Location = New System.Drawing.Point(1, 2)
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
		'FrmConceptosPago
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(561, 349)
		Me.Controls.Add(Me.HgiNavegar1)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.XtraTabControl1)
		Me.Cursor = System.Windows.Forms.Cursors.Default
		Me.HelpButton = true
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MinimumSize = New System.Drawing.Size(16, 248)
		Me.Name = "FrmConceptosPago"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
		Me.Tag = "AConceptosPago"
		Me.Text = "Titulo"
		CType(Me.XtraTabControl1,System.ComponentModel.ISupportInitialize).EndInit
		Me.XtraTabControl1.ResumeLayout(false)
		Me.Registro.ResumeLayout(false)
		Me.PanelPpal.ResumeLayout(false)
		Me.PanelPpal.PerformLayout
		CType(Me.ChkValidaSaldoCartera.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkActualizaValor.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiTexTValor.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkCartera.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RgComisiones.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiCMTipo.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RadioGCuadre.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiTextDescripcion.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiText1.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.Detalle.ResumeLayout(false)
		CType(Me.HgiGrid1,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemCheckEdit1,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemTimeEdit1,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemRadioGroup1,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemRadioGroup2,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemLookUpEdit1,System.ComponentModel.ISupportInitialize).EndInit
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
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiTextDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Public WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TblCuentaPCGA As FworkHgi.HgiComboTabla
    Friend WithEvents RadioGCuadre As DevExpress.XtraEditors.RadioGroup
    Public WithEvents Label4 As System.Windows.Forms.Label
    Public WithEvents Label3 As System.Windows.Forms.Label
    Public WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents RepositoryItemRadioGroup1 As DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup
    Friend WithEvents RepositoryItemRadioGroup2 As DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup
    Friend WithEvents HgiCMTipo As FworkHgi.HgiComboMultiple
    Friend WithEvents RepositoryItemLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents RgComisiones As FworkHgi.HgiRadioGrupo
    Friend WithEvents ChkCartera As FworkHgi.HgiCheck
    Friend WithEvents TblCuentaNIIF As FworkHgi.HgiComboTabla
    Friend WithEvents HgiTexTValor As FworkHgi.HgiText
    Public WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ChkActualizaValor As FworkHgi.HgiCheck
    Friend WithEvents ChkValidaSaldoCartera As HgiCheck
#End Region
End Class