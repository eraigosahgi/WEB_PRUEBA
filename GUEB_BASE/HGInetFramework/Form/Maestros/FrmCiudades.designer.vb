Imports FworkHgi

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmCiudades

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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCiudades))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtCodigoISO = New FworkHgi.HgiText()
        Me.Defecto = New FworkHgi.HgiCheck()
        Me.CiudadDane = New FworkHgi.HgiText()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Descripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me._LAbel1_1 = New System.Windows.Forms.Label()
        Me.PaisDane = New FworkHgi.HgiText()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TblDepartamentos = New FworkHgi.HgiComboTabla()
        Me.Zona = New FworkHgi.HgiComboTabla()
        Me.TblDivipola = New FworkHgi.HgiComboTabla()
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.LineShape1 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.RepositoryItemSpinEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtCodigoISO.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Defecto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CiudadDane.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Descripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PaisDane.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemSpinEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(5, 273)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.TabIndex = 1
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
        Me.XtraTabControl1.Location = New System.Drawing.Point(3, 43)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(529, 229)
        Me.XtraTabControl1.TabIndex = 21
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.PanelPpal)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(500, 223)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Label6)
        Me.PanelPpal.Controls.Add(Me.TxtCodigoISO)
        Me.PanelPpal.Controls.Add(Me.Defecto)
        Me.PanelPpal.Controls.Add(Me.CiudadDane)
        Me.PanelPpal.Controls.Add(Me.Label5)
        Me.PanelPpal.Controls.Add(Me.Descripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.Controls.Add(Me._LAbel1_1)
        Me.PanelPpal.Controls.Add(Me.PaisDane)
        Me.PanelPpal.Controls.Add(Me.Label2)
        Me.PanelPpal.Controls.Add(Me.TblDepartamentos)
        Me.PanelPpal.Controls.Add(Me.Zona)
        Me.PanelPpal.Controls.Add(Me.TblDivipola)
        Me.PanelPpal.Controls.Add(Me.ShapeContainer1)
        Me.PanelPpal.Controls.Add(Me.Label1)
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
        Me.PanelPpal.Size = New System.Drawing.Size(500, 223)
        Me.PanelPpal.TabIndex = 28
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(203, 161)
        Me.Label6.Name = "Label6"
        Me.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label6.Size = New System.Drawing.Size(86, 16)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Pais Código ISO"
        '
        'TxtCodigoISO
        '
        Me.TxtCodigoISO.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtCodigoISO.EnterMoveNextControl = True
        Me.TxtCodigoISO.Location = New System.Drawing.Point(295, 153)
        Me.TxtCodigoISO.Name = "TxtCodigoISO"
        Me.TxtCodigoISO.P_Defecto = CType(0, Byte)
        Me.TxtCodigoISO.P_Edicion = -1
        Me.TxtCodigoISO.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtCodigoISO.P_Muestra = True
        Me.TxtCodigoISO.P_Tabla = ""
        Me.TxtCodigoISO.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtCodigoISO.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCodigoISO.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCodigoISO.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCodigoISO.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCodigoISO.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCodigoISO.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtCodigoISO.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtCodigoISO.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtCodigoISO.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtCodigoISO.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtCodigoISO.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtCodigoISO.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtCodigoISO.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtCodigoISO.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtCodigoISO.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtCodigoISO.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtCodigoISO.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtCodigoISO.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtCodigoISO.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCodigoISO.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtCodigoISO.Properties.ValidateOnEnterKey = True
        Me.TxtCodigoISO.Size = New System.Drawing.Size(91, 20)
        ToolTipItem1.Text = "Código del pais  según estándar ISO 3166-1"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.TxtCodigoISO.SuperTip = SuperToolTip1
        Me.TxtCodigoISO.TabIndex = 13
        Me.TxtCodigoISO.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Defecto
        '
        Me.Defecto.DeshabilitaM = True
        Me.Defecto.Location = New System.Drawing.Point(384, 2)
        Me.Defecto.Name = "Defecto"
        Me.Defecto.P_Edicion = -1
        Me.Defecto.Properties.AutoHeight = False
        Me.Defecto.Properties.AutoWidth = True
        Me.Defecto.Properties.Caption = "Defecto"
        Me.Defecto.Size = New System.Drawing.Size(60, 19)
        Me.Defecto.TabIndex = 14
        Me.Defecto.TabStop = False
        Me.Defecto.ToolTip = "Selecciona este Registro Como Valor por defecto en otros formularios"
        '
        'CiudadDane
        '
        Me.CiudadDane.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.CiudadDane.Enabled = False
        Me.CiudadDane.EnterMoveNextControl = True
        Me.CiudadDane.Location = New System.Drawing.Point(327, 107)
        Me.CiudadDane.Name = "CiudadDane"
        Me.CiudadDane.P_Defecto = CType(0, Byte)
        Me.CiudadDane.P_Edicion = 1
        Me.CiudadDane.P_HgiNavegar = Me.HgiNavegar1
        Me.CiudadDane.P_Muestra = True
        Me.CiudadDane.P_Tabla = ""
        Me.CiudadDane.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CiudadDane.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CiudadDane.Properties.Appearance.Options.UseBackColor = True
        Me.CiudadDane.Properties.Appearance.Options.UseForeColor = True
        Me.CiudadDane.Properties.Appearance.Options.UseTextOptions = True
        Me.CiudadDane.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.CiudadDane.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.CiudadDane.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.CiudadDane.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.CiudadDane.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.CiudadDane.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CiudadDane.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CiudadDane.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CiudadDane.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CiudadDane.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CiudadDane.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CiudadDane.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CiudadDane.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CiudadDane.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.CiudadDane.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.CiudadDane.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CiudadDane.Properties.ValidateOnEnterKey = True
        Me.CiudadDane.Size = New System.Drawing.Size(44, 20)
        Me.CiudadDane.TabIndex = 8
        Me.CiudadDane.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label5.Location = New System.Drawing.Point(3, 161)
        Me.Label5.Name = "Label5"
        Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label5.Size = New System.Drawing.Size(65, 16)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Pais"
        '
        'Descripcion
        '
        Me.Descripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.Descripcion.EnterMoveNextControl = True
        Me.Descripcion.Location = New System.Drawing.Point(80, 25)
        Me.Descripcion.Name = "Descripcion"
        Me.Descripcion.P_Defecto = CType(0, Byte)
        Me.Descripcion.P_Edicion = -1
        Me.Descripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.Descripcion.P_Muestra = True
        Me.Descripcion.P_Tabla = ""
        Me.Descripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Descripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Descripcion.Properties.Appearance.Options.UseBackColor = True
        Me.Descripcion.Properties.Appearance.Options.UseForeColor = True
        Me.Descripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.Descripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Descripcion.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.Descripcion.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.Descripcion.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.Descripcion.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.Descripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Descripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Descripcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Descripcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Descripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Descripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Descripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Descripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Descripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Descripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Descripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Descripcion.Properties.ValidateOnEnterKey = True
        Me.Descripcion.Size = New System.Drawing.Size(375, 20)
        Me.Descripcion.TabIndex = 4
        Me.Descripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(80, 4)
        Me.HgiText1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(1, Byte)
        Me.HgiText1.P_Edicion = -1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = True
        Me.HgiText1.P_Tabla = "TblCiudades"
        Me.HgiText1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiText1.Properties.Appearance.Options.UseFont = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText1.Properties.ValidateOnEnterKey = True
        Me.HgiText1.Size = New System.Drawing.Size(91, 20)
        Me.HgiText1.TabIndex = 2
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        '_LAbel1_1
        '
        Me._LAbel1_1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me._LAbel1_1.BackColor = System.Drawing.Color.Transparent
        Me._LAbel1_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._LAbel1_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._LAbel1_1.Location = New System.Drawing.Point(5, 3)
        Me._LAbel1_1.Name = "_LAbel1_1"
        Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
        Me._LAbel1_1.TabIndex = 1
        Me._LAbel1_1.Text = "*&Ciudad"
        '
        'PaisDane
        '
        Me.PaisDane.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.PaisDane.EnterMoveNextControl = True
        Me.PaisDane.Location = New System.Drawing.Point(80, 153)
        Me.PaisDane.Name = "PaisDane"
        Me.PaisDane.P_Defecto = CType(0, Byte)
        Me.PaisDane.P_Edicion = -1
        Me.PaisDane.P_HgiNavegar = Me.HgiNavegar1
        Me.PaisDane.P_Muestra = True
        Me.PaisDane.P_Tabla = ""
        Me.PaisDane.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.PaisDane.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.PaisDane.Properties.Appearance.Options.UseBackColor = True
        Me.PaisDane.Properties.Appearance.Options.UseForeColor = True
        Me.PaisDane.Properties.Appearance.Options.UseTextOptions = True
        Me.PaisDane.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.PaisDane.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.PaisDane.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.PaisDane.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.PaisDane.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.PaisDane.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.PaisDane.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.PaisDane.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.PaisDane.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.PaisDane.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.PaisDane.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.PaisDane.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.PaisDane.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.PaisDane.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.PaisDane.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.PaisDane.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.PaisDane.Properties.ValidateOnEnterKey = True
        Me.PaisDane.Size = New System.Drawing.Size(91, 20)
        Me.PaisDane.TabIndex = 11
        Me.PaisDane.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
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
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "&Nombre"
        '
        'TblDepartamentos
        '
        Me.TblDepartamentos._EsConsulta = False
        Me.TblDepartamentos._EsGrid = False
        Me.TblDepartamentos._EsPersonaliza = False
        Me.TblDepartamentos._EsTactil = False
        Me.TblDepartamentos.BackColor = System.Drawing.Color.Transparent
        Me.TblDepartamentos.CampoClave1 = Nothing
        Me.TblDepartamentos.CampoDes = Nothing
        Me.TblDepartamentos.Enabled = False
        Me.TblDepartamentos.Location = New System.Drawing.Point(8, 130)
        Me.TblDepartamentos.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblDepartamentos.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblDepartamentos.Name = "TblDepartamentos"
        Me.TblDepartamentos.P_Edicion = -1
        Me.TblDepartamentos.P_STT = Nothing
        Me.TblDepartamentos.P_Tooltip = Nothing
        Me.TblDepartamentos.PReadOnly = False
        Me.TblDepartamentos.Size = New System.Drawing.Size(313, 20)
        Me.TblDepartamentos.TabIndex = 9
        Me.TblDepartamentos.Tabla = "Tbldepartamento"
        Me.TblDepartamentos.titulo = "Departamento"
        '
        'Zona
        '
        Me.Zona._EsConsulta = False
        Me.Zona._EsGrid = False
        Me.Zona._EsPersonaliza = False
        Me.Zona._EsTactil = False
        Me.Zona.BackColor = System.Drawing.Color.Transparent
        Me.Zona.CampoClave1 = Nothing
        Me.Zona.CampoDes = Nothing
        Me.Zona.Location = New System.Drawing.Point(8, 46)
        Me.Zona.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Zona.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Zona.Name = "Zona"
        Me.Zona.P_Edicion = 1
        Me.Zona.P_STT = Nothing
        Me.Zona.P_Tooltip = Nothing
        Me.Zona.PReadOnly = False
        Me.Zona.Size = New System.Drawing.Size(313, 20)
        Me.Zona.TabIndex = 5
        Me.Zona.Tabla = "TblZonas"
        Me.Zona.titulo = "Zonas"
        '
        'TblDivipola
        '
        Me.TblDivipola._EsConsulta = False
        Me.TblDivipola._EsGrid = False
        Me.TblDivipola._EsPersonaliza = False
        Me.TblDivipola._EsTactil = False
        Me.TblDivipola.BackColor = System.Drawing.Color.Transparent
        Me.TblDivipola.CampoClave1 = Nothing
        Me.TblDivipola.CampoDes = Nothing
        Me.TblDivipola.Location = New System.Drawing.Point(8, 107)
        Me.TblDivipola.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblDivipola.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblDivipola.Name = "TblDivipola"
        Me.TblDivipola.P_Edicion = -1
        Me.TblDivipola.P_STT = Nothing
        Me.TblDivipola.P_Tooltip = Nothing
        Me.TblDivipola.PReadOnly = False
        Me.TblDivipola.Size = New System.Drawing.Size(313, 20)
        Me.TblDivipola.TabIndex = 7
        Me.TblDivipola.Tabla = "TblDivipola"
        Me.TblDivipola.titulo = "Ciudad"
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.LineShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(500, 223)
        Me.ShapeContainer1.TabIndex = 0
        Me.ShapeContainer1.TabStop = False
        '
        'LineShape1
        '
        Me.LineShape1.Name = "LineShape1"
        Me.LineShape1.X1 = 11
        Me.LineShape1.X2 = 178
        Me.LineShape1.Y1 = 103
        Me.LineShape1.Y2 = 103
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(8, 89)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(94, 20)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Codigos Dane"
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
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemLookUpEdit1, Me.RepositoryItemSpinEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(500, 223)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemLookUpEdit1
        '
        Me.RepositoryItemLookUpEdit1.AutoHeight = False
        Me.RepositoryItemLookUpEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemLookUpEdit1.Name = "RepositoryItemLookUpEdit1"
        '
        'RepositoryItemSpinEdit1
        '
        Me.RepositoryItemSpinEdit1.AutoHeight = False
        Me.RepositoryItemSpinEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.RepositoryItemSpinEdit1.Name = "RepositoryItemSpinEdit1"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 2)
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
        'FrmCiudades
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(567, 340)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmCiudades"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "ACiudades"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtCodigoISO.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Defecto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CiudadDane.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Descripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PaisDane.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemSpinEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
    Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents Descripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents RepositoryItemSpinEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
    Friend WithEvents PaisDane As FworkHgi.HgiText
    Friend WithEvents CiudadDane As FworkHgi.HgiText
    Public WithEvents Label5 As System.Windows.Forms.Label
    Public WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Zona As FworkHgi.HgiComboTabla
    Friend WithEvents Defecto As FworkHgi.HgiCheck
    Public WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TxtCodigoISO As FworkHgi.HgiText
    Friend WithEvents TblDivipola As FworkHgi.HgiComboTabla
    Friend WithEvents TblDepartamentos As FworkHgi.HgiComboTabla
    Private WithEvents ShapeContainer1 As PowerPacks.ShapeContainer
    Private WithEvents LineShape1 As PowerPacks.LineShape
#End Region
End Class