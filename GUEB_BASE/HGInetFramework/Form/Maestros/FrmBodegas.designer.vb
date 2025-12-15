Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmBodegas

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
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmBodegas))
        Dim SerializableAppearanceObject1 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject2 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject3 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject4 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Tab = New FworkHgi.HgiTab()
        Me.General = New DevExpress.XtraTab.XtraTabPage()
        Me.TblCiudad = New FworkHgi.HgiComboTabla()
        Me.ChkEcommerce = New FworkHgi.HgiCheck()
        Me.HgiLabel24 = New FworkHgi.HgiLabel()
        Me.CboListaPrecios = New FworkHgi.HgiComboMultiple()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.RgrEstado = New DevExpress.XtraEditors.RadioGroup()
        Me.HgiCTTer = New FworkHgi.HgiComboTabla()
        Me.HgiTextResponsable = New FworkHgi.HgiText()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtTelefono = New FworkHgi.HgiText()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.HgiTextDireccion = New FworkHgi.HgiText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Precios = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrListaPrecios = New FworkHgi.HgiGrid()
        Me.RepBoton = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.HgiTextDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me._LAbel1_1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tab.SuspendLayout()
        Me.General.SuspendLayout()
        CType(Me.ChkEcommerce.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboListaPrecios.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RgrEstado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextResponsable.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTelefono.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextDireccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Precios.SuspendLayout()
        CType(Me.DgrListaPrecios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepBoton, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(5, 313)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.TabIndex = 12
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
        Me.XtraTabControl1.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.XtraTabControl1.Appearance.Options.UseBackColor = True
        Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.XtraTabControl1.Location = New System.Drawing.Point(2, 42)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(529, 265)
        Me.XtraTabControl1.TabIndex = 1
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.Header.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Registro.Appearance.Header.Options.UseBackColor = True
        Me.Registro.Appearance.HeaderActive.BackColor = System.Drawing.Color.Silver
        Me.Registro.Appearance.HeaderActive.Options.UseBackColor = True
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.PanelPpal)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(500, 259)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Tab)
        Me.PanelPpal.Controls.Add(Me.HgiTextDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.Controls.Add(Me._LAbel1_1)
        Me.PanelPpal.Controls.Add(Me.Label2)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPpal.Dock = System.Windows.Forms.DockStyle.Fill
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 0)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(500, 259)
        Me.PanelPpal.TabIndex = 0
        '
        'Tab
        '
        Me.Tab.Location = New System.Drawing.Point(5, 47)
        Me.Tab.LookAndFeel.SkinName = "Black"
        Me.Tab.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedTabPage = Me.General
        Me.Tab.Size = New System.Drawing.Size(492, 209)
        Me.Tab.TabIndex = 80
        Me.Tab.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.General, Me.Precios})
        Me.Tab.TabStop = False
        '
        'General
        '
        Me.General.Controls.Add(Me.TblCiudad)
        Me.General.Controls.Add(Me.ChkEcommerce)
        Me.General.Controls.Add(Me.HgiLabel24)
        Me.General.Controls.Add(Me.CboListaPrecios)
        Me.General.Controls.Add(Me.Label26)
        Me.General.Controls.Add(Me.RgrEstado)
        Me.General.Controls.Add(Me.HgiCTTer)
        Me.General.Controls.Add(Me.HgiTextResponsable)
        Me.General.Controls.Add(Me.Label4)
        Me.General.Controls.Add(Me.TxtTelefono)
        Me.General.Controls.Add(Me.Label3)
        Me.General.Controls.Add(Me.HgiTextDireccion)
        Me.General.Controls.Add(Me.Label1)
        Me.General.Name = "General"
        Me.General.Size = New System.Drawing.Size(486, 181)
        Me.General.Tag = -1
        Me.General.Text = "General"
        '
        'TblCiudad
        '
        Me.TblCiudad._EsConsulta = False
        Me.TblCiudad._EsGrid = False
        Me.TblCiudad._EsPersonaliza = False
        Me.TblCiudad._EsTactil = False
        Me.TblCiudad.BackColor = System.Drawing.Color.Transparent
        Me.TblCiudad.CampoClave1 = Nothing
        Me.TblCiudad.CampoDes = Nothing
        Me.TblCiudad.Location = New System.Drawing.Point(206, 29)
        Me.TblCiudad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCiudad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCiudad.Name = "TblCiudad"
        Me.TblCiudad.P_Edicion = -1
        Me.TblCiudad.P_STT = Nothing
        Me.TblCiudad.P_Tooltip = Nothing
        Me.TblCiudad.PReadOnly = False
        Me.TblCiudad.Size = New System.Drawing.Size(261, 20)
        Me.TblCiudad.TabIndex = 5
        Me.TblCiudad.Tabla = "TblCiudades"
        Me.TblCiudad.titulo = "Ciudad"
        '
        'ChkEcommerce
        '
        Me.ChkEcommerce.DeshabilitaM = True
        Me.ChkEcommerce.Location = New System.Drawing.Point(218, 95)
        Me.ChkEcommerce.MaximumSize = New System.Drawing.Size(100, 15)
        Me.ChkEcommerce.MinimumSize = New System.Drawing.Size(0, 15)
        Me.ChkEcommerce.Name = "ChkEcommerce"
        Me.ChkEcommerce.P_Edicion = 1
        Me.ChkEcommerce.Properties.AutoHeight = False
        Me.ChkEcommerce.Properties.AutoWidth = True
        Me.ChkEcommerce.Properties.Caption = "E-commerce"
        Me.ChkEcommerce.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.[Default]
        Me.ChkEcommerce.Size = New System.Drawing.Size(80, 15)
        Me.ChkEcommerce.TabIndex = 9
        '
        'HgiLabel24
        '
        Me.HgiLabel24.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel24.Appearance.Options.UseFont = True
        Me.HgiLabel24.Location = New System.Drawing.Point(6, 92)
        Me.HgiLabel24.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel24.Name = "HgiLabel24"
        Me.HgiLabel24.P_Defecto = CType(0, Byte)
        Me.HgiLabel24.P_Edicion = 1
        Me.HgiLabel24.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel24.TabIndex = 89
        Me.HgiLabel24.Text = "Lista Precios"
        Me.HgiLabel24.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboListaPrecios
        '
        Me.CboListaPrecios.EnterMoveNextControl = True
        Me.CboListaPrecios.Location = New System.Drawing.Point(80, 92)
        Me.CboListaPrecios.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboListaPrecios.Name = "CboListaPrecios"
        Me.CboListaPrecios.P_Defecto = CType(0, Byte)
        Me.CboListaPrecios.P_Edicion = 1
        Me.CboListaPrecios.P_HgiNavegar = Nothing
        Me.CboListaPrecios.P_OcultarColumna0 = True
        Me.CboListaPrecios.P_OcultarColumna2 = True
        Me.CboListaPrecios.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboListaPrecios.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboListaPrecios.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboListaPrecios.Properties.Appearance.Options.UseBackColor = True
        Me.CboListaPrecios.Properties.Appearance.Options.UseFont = True
        Me.CboListaPrecios.Properties.Appearance.Options.UseForeColor = True
        Me.CboListaPrecios.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboListaPrecios.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboListaPrecios.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboListaPrecios.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboListaPrecios.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboListaPrecios.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboListaPrecios.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboListaPrecios.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboListaPrecios.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboListaPrecios.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboListaPrecios.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboListaPrecios.Size = New System.Drawing.Size(132, 20)
        Me.CboListaPrecios.TabIndex = 8
        '
        'Label26
        '
        Me.Label26.BackColor = System.Drawing.Color.Transparent
        Me.Label26.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label26.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label26.Location = New System.Drawing.Point(5, 114)
        Me.Label26.Name = "Label26"
        Me.Label26.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label26.Size = New System.Drawing.Size(44, 12)
        Me.Label26.TabIndex = 88
        Me.Label26.Text = "Estado"
        '
        'RgrEstado
        '
        Me.RgrEstado.Location = New System.Drawing.Point(80, 115)
        Me.RgrEstado.Name = "RgrEstado"
        Me.RgrEstado.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrEstado.Properties.Appearance.Options.UseBackColor = True
        Me.RgrEstado.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Normal"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Cerrada"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Inactiva")})
        Me.RgrEstado.Size = New System.Drawing.Size(95, 56)
        Me.RgrEstado.TabIndex = 10
        '
        'HgiCTTer
        '
        Me.HgiCTTer._EsConsulta = False
        Me.HgiCTTer._EsGrid = False
        Me.HgiCTTer._EsPersonaliza = False
        Me.HgiCTTer._EsTactil = False
        Me.HgiCTTer.BackColor = System.Drawing.Color.Transparent
        Me.HgiCTTer.CampoClave1 = Nothing
        Me.HgiCTTer.CampoDes = Nothing
        Me.HgiCTTer.Location = New System.Drawing.Point(8, 71)
        Me.HgiCTTer.MaximumSize = New System.Drawing.Size(500, 20)
        Me.HgiCTTer.MinimumSize = New System.Drawing.Size(150, 20)
        Me.HgiCTTer.Name = "HgiCTTer"
        Me.HgiCTTer.P_Edicion = 1
        Me.HgiCTTer.P_STT = Nothing
        Me.HgiCTTer.P_Tooltip = Nothing
        Me.HgiCTTer.PReadOnly = False
        Me.HgiCTTer.Size = New System.Drawing.Size(337, 20)
        Me.HgiCTTer.TabIndex = 7
        Me.HgiCTTer.Tabla = "TblTerceros"
        Me.HgiCTTer.titulo = "Tercero"
        '
        'HgiTextResponsable
        '
        Me.HgiTextResponsable.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextResponsable.EnterMoveNextControl = True
        Me.HgiTextResponsable.Location = New System.Drawing.Point(80, 50)
        Me.HgiTextResponsable.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiTextResponsable.Name = "HgiTextResponsable"
        Me.HgiTextResponsable.P_Defecto = CType(0, Byte)
        Me.HgiTextResponsable.P_Edicion = 1
        Me.HgiTextResponsable.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiTextResponsable.P_Muestra = False
        Me.HgiTextResponsable.P_Tabla = ""
        Me.HgiTextResponsable.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiTextResponsable.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextResponsable.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextResponsable.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextResponsable.Properties.Appearance.Options.UseFont = True
        Me.HgiTextResponsable.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextResponsable.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextResponsable.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextResponsable.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiTextResponsable.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiTextResponsable.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiTextResponsable.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiTextResponsable.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiTextResponsable.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextResponsable.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiTextResponsable.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiTextResponsable.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextResponsable.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextResponsable.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiTextResponsable.Properties.ValidateOnEnterKey = True
        Me.HgiTextResponsable.Size = New System.Drawing.Size(387, 20)
        Me.HgiTextResponsable.TabIndex = 6
        Me.HgiTextResponsable.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label4.Location = New System.Drawing.Point(5, 50)
        Me.Label4.Name = "Label4"
        Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label4.Size = New System.Drawing.Size(70, 17)
        Me.Label4.TabIndex = 84
        Me.Label4.Text = "Responsable"
        '
        'TxtTelefono
        '
        Me.TxtTelefono.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTelefono.EnterMoveNextControl = True
        Me.TxtTelefono.Location = New System.Drawing.Point(80, 29)
        Me.TxtTelefono.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtTelefono.Name = "TxtTelefono"
        Me.TxtTelefono.P_Defecto = CType(0, Byte)
        Me.TxtTelefono.P_Edicion = 1
        Me.TxtTelefono.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtTelefono.P_Muestra = False
        Me.TxtTelefono.P_Tabla = ""
        Me.TxtTelefono.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTelefono.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTelefono.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTelefono.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTelefono.Properties.Appearance.Options.UseFont = True
        Me.TxtTelefono.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTelefono.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTelefono.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTelefono.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtTelefono.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtTelefono.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtTelefono.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtTelefono.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtTelefono.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtTelefono.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtTelefono.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtTelefono.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTelefono.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTelefono.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTelefono.Properties.ValidateOnEnterKey = True
        Me.TxtTelefono.Size = New System.Drawing.Size(120, 20)
        Me.TxtTelefono.TabIndex = 4
        Me.TxtTelefono.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(5, 29)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(65, 16)
        Me.Label3.TabIndex = 82
        Me.Label3.Text = "Teléfono"
        '
        'HgiTextDireccion
        '
        Me.HgiTextDireccion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextDireccion.EnterMoveNextControl = True
        Me.HgiTextDireccion.Location = New System.Drawing.Point(80, 8)
        Me.HgiTextDireccion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiTextDireccion.Name = "HgiTextDireccion"
        Me.HgiTextDireccion.P_Defecto = CType(0, Byte)
        Me.HgiTextDireccion.P_Edicion = 1
        Me.HgiTextDireccion.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiTextDireccion.P_Muestra = False
        Me.HgiTextDireccion.P_Tabla = ""
        Me.HgiTextDireccion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiTextDireccion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextDireccion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDireccion.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextDireccion.Properties.Appearance.Options.UseFont = True
        Me.HgiTextDireccion.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextDireccion.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextDireccion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDireccion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiTextDireccion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDireccion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiTextDireccion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDireccion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiTextDireccion.Properties.ValidateOnEnterKey = True
        Me.HgiTextDireccion.Size = New System.Drawing.Size(387, 20)
        Me.HgiTextDireccion.TabIndex = 3
        Me.HgiTextDireccion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(5, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(65, 16)
        Me.Label1.TabIndex = 80
        Me.Label1.Text = "Dirección"
        '
        'Precios
        '
        Me.Precios.Controls.Add(Me.DgrListaPrecios)
        Me.Precios.Name = "Precios"
        Me.Precios.PageEnabled = False
        Me.Precios.Size = New System.Drawing.Size(486, 181)
        Me.Precios.Tag = "2"
        Me.Precios.Text = "Precios"
        '
        'DgrListaPrecios
        '
        Me.DgrListaPrecios.Adicionar = True
        Me.DgrListaPrecios.AutoGuardar = False
        Me.DgrListaPrecios.CamposAnt = True
        Me.DgrListaPrecios.Defecto = True
        Me.DgrListaPrecios.DesactivarEvento = False
        Me.DgrListaPrecios.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrListaPrecios.Location = New System.Drawing.Point(3, 6)
        Me.DgrListaPrecios.LookAndFeel.SkinName = "Office 2016 Dark"
        Me.DgrListaPrecios.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrListaPrecios.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrListaPrecios.MuestraGrupo = False
        Me.DgrListaPrecios.MuestraTitulo = True
        Me.DgrListaPrecios.Name = "DgrListaPrecios"
        Me.DgrListaPrecios.P_Edicion = 1
        Me.DgrListaPrecios.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepBoton})
        Me.DgrListaPrecios.Size = New System.Drawing.Size(469, 148)
        Me.DgrListaPrecios.SoloLectura = False
        Me.DgrListaPrecios.SoloLecturaW = False
        Me.DgrListaPrecios.TabIndex = 3
        Me.DgrListaPrecios.TeclaMaestro = False
        Me.DgrListaPrecios.Titulo = "Parametrización de lista de Precios"
        Me.DgrListaPrecios.ValidaCeros = True
        '
        'RepBoton
        '
        Me.RepBoton.AutoHeight = False
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        Me.RepBoton.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, True, True, True, EditorButtonImageOptions1, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject1, SerializableAppearanceObject2, SerializableAppearanceObject3, SerializableAppearanceObject4, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.RepBoton.Name = "RepBoton"
        '
        'HgiTextDescripcion
        '
        Me.HgiTextDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextDescripcion.EnterMoveNextControl = True
        Me.HgiTextDescripcion.Location = New System.Drawing.Point(80, 25)
        Me.HgiTextDescripcion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
        Me.HgiTextDescripcion.P_Defecto = CType(0, Byte)
        Me.HgiTextDescripcion.P_Edicion = 1
        Me.HgiTextDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiTextDescripcion.P_Muestra = False
        Me.HgiTextDescripcion.P_Tabla = ""
        Me.HgiTextDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiTextDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseFont = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiTextDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiTextDescripcion.Properties.ValidateOnEnterKey = True
        Me.HgiTextDescripcion.Size = New System.Drawing.Size(387, 20)
        Me.HgiTextDescripcion.TabIndex = 2
        Me.HgiTextDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(80, 4)
        Me.HgiText1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = "TblBodegas"
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseFont = True
        Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText1.Properties.ValidateOnEnterKey = True
        Me.HgiText1.Size = New System.Drawing.Size(66, 20)
        Me.HgiText1.TabIndex = 1
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        '_LAbel1_1
        '
        Me._LAbel1_1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me._LAbel1_1.BackColor = System.Drawing.Color.Transparent
        Me._LAbel1_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._LAbel1_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._LAbel1_1.Location = New System.Drawing.Point(5, 6)
        Me._LAbel1_1.Name = "_LAbel1_1"
        Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
        Me._LAbel1_1.TabIndex = 0
        Me._LAbel1_1.Text = "*&Código "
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
        Me.Label2.Text = "Descripción"
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(500, 259)
        Me.Detalle.Tag = -1
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.DesactivarEvento = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrid1.LookAndFeel.SkinName = "Office 2016 Dark"
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(500, 259)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'RepositoryItemTimeEdit1
        '
        Me.RepositoryItemTimeEdit1.AutoHeight = False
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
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
        'FrmBodegas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(540, 377)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.LookAndFeel.SkinName = "Caramel"
        Me.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmBodegas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "ABodegas"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tab.ResumeLayout(False)
        Me.General.ResumeLayout(False)
        Me.General.PerformLayout()
        CType(Me.ChkEcommerce.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboListaPrecios.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RgrEstado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextResponsable.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTelefono.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextDireccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Precios.ResumeLayout(False)
        CType(Me.DgrListaPrecios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepBoton, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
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
    Friend WithEvents Tab As HgiTab
    Friend WithEvents General As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents ChkEcommerce As HgiCheck
    Friend WithEvents HgiLabel24 As HgiLabel
    Friend WithEvents CboListaPrecios As HgiComboMultiple
    Public WithEvents Label26 As Label
    Friend WithEvents RgrEstado As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents HgiCTTer As HgiComboTabla
    Friend WithEvents HgiTextResponsable As HgiText
    Public WithEvents Label4 As Label
    Friend WithEvents TxtTelefono As HgiText
    Public WithEvents Label3 As Label
    Friend WithEvents HgiTextDireccion As HgiText
    Public WithEvents Label1 As Label
    Friend WithEvents Precios As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DgrListaPrecios As HgiGrid
    Friend WithEvents RepBoton As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Friend WithEvents TblCiudad As HgiComboTabla
#End Region
End Class