Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmComprobantes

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmComprobantes))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTransaccion = New FworkHgi.HgiLabel()
        Me.TxtTransaccion = New FworkHgi.HgiText()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.RgTipoInterfaz1 = New FworkHgi.HgiRadioGrupo()
        Me.DgrParInterfaz = New FworkHgi.HgiGrid()
        Me.TxtEmpresa = New FworkHgi.HgiText()
        Me.ChkControlConsecutivo = New FworkHgi.HgiCheck()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiTextDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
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
        CType(Me.TxtTransaccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RgTipoInterfaz1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrParInterfaz, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkControlConsecutivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.HgiNavegar1.Location = New System.Drawing.Point(12, 451)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 63)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.TabIndex = 2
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
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(844, 403)
        Me.XtraTabControl1.TabIndex = 1
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.PanelPpal)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(817, 398)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.LblTransaccion)
        Me.PanelPpal.Controls.Add(Me.TxtTransaccion)
        Me.PanelPpal.Controls.Add(Me.CmdCargar)
        Me.PanelPpal.Controls.Add(Me.RgTipoInterfaz1)
        Me.PanelPpal.Controls.Add(Me.DgrParInterfaz)
        Me.PanelPpal.Controls.Add(Me.TxtEmpresa)
        Me.PanelPpal.Controls.Add(Me.ChkControlConsecutivo)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.HgiTextDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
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
        Me.PanelPpal.Size = New System.Drawing.Size(817, 398)
        Me.PanelPpal.TabIndex = 0
        '
        'LblTransaccion
        '
        Me.LblTransaccion.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTransaccion.Appearance.Options.UseFont = True
        Me.LblTransaccion.Location = New System.Drawing.Point(468, 80)
        Me.LblTransaccion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTransaccion.Name = "LblTransaccion"
        Me.LblTransaccion.P_Defecto = CType(0, Byte)
        Me.LblTransaccion.P_Edicion = 1
        Me.LblTransaccion.Size = New System.Drawing.Size(33, 20)
        Me.LblTransaccion.TabIndex = 10
        Me.LblTransaccion.Text = "&Código"
        Me.LblTransaccion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtTransaccion
        '
        Me.TxtTransaccion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTransaccion.EnterMoveNextControl = True
        Me.TxtTransaccion.Location = New System.Drawing.Point(507, 80)
        Me.TxtTransaccion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtTransaccion.Name = "TxtTransaccion"
        Me.TxtTransaccion.P_Defecto = CType(0, Byte)
        Me.TxtTransaccion.P_Edicion = 1
        Me.TxtTransaccion.P_HgiNavegar = Nothing
        Me.TxtTransaccion.P_Muestra = True
        Me.TxtTransaccion.P_Tabla = ""
        Me.TxtTransaccion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTransaccion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTransaccion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTransaccion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTransaccion.Properties.Appearance.Options.UseFont = True
        Me.TxtTransaccion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTransaccion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTransaccion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTransaccion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtTransaccion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtTransaccion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtTransaccion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtTransaccion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtTransaccion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtTransaccion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtTransaccion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtTransaccion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTransaccion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTransaccion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTransaccion.Properties.ValidateOnEnterKey = True
        Me.TxtTransaccion.Size = New System.Drawing.Size(66, 20)
        Me.TxtTransaccion.TabIndex = 9
        Me.TxtTransaccion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(589, 80)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = -1
        Me.CmdCargar.Size = New System.Drawing.Size(45, 20)
        Me.CmdCargar.TabIndex = 7
        Me.CmdCargar.Text = "Cargar"
        '
        'RgTipoInterfaz1
        '
        Me.RgTipoInterfaz1.DeshabilitaM = False
        Me.RgTipoInterfaz1.EditValue = 1
        Me.RgTipoInterfaz1.Location = New System.Drawing.Point(6, 80)
        Me.RgTipoInterfaz1.Name = "RgTipoInterfaz1"
        Me.RgTipoInterfaz1.P_Edicion = -1
        Me.RgTipoInterfaz1.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgTipoInterfaz1.Properties.Appearance.Options.UseBackColor = True
        Me.RgTipoInterfaz1.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Encabezado"), New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Detalle"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(2, Short), "FPago")})
        Me.RgTipoInterfaz1.Size = New System.Drawing.Size(250, 25)
        Me.RgTipoInterfaz1.TabIndex = 5
        '
        'DgrParInterfaz
        '
        Me.DgrParInterfaz.Adicionar = True
        Me.DgrParInterfaz.AutoGuardar = True
        Me.DgrParInterfaz.CamposAnt = True
        Me.DgrParInterfaz.Defecto = True
        Me.DgrParInterfaz.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrParInterfaz.Location = New System.Drawing.Point(6, 110)
        Me.DgrParInterfaz.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrParInterfaz.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrParInterfaz.MuestraGrupo = False
        Me.DgrParInterfaz.MuestraTitulo = False
        Me.DgrParInterfaz.Name = "DgrParInterfaz"
        Me.DgrParInterfaz.P_Edicion = -1
        Me.DgrParInterfaz.Size = New System.Drawing.Size(179, 71)
        Me.DgrParInterfaz.SoloLectura = False
        Me.DgrParInterfaz.SoloLecturaW = False
        Me.DgrParInterfaz.TabIndex = 8
        Me.DgrParInterfaz.TeclaMaestro = False
        Me.DgrParInterfaz.Titulo = Nothing
        Me.DgrParInterfaz.ValidaCeros = False
        '
        'TxtEmpresa
        '
        Me.TxtEmpresa.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtEmpresa.EnterMoveNextControl = True
        Me.TxtEmpresa.Location = New System.Drawing.Point(401, 4)
        Me.TxtEmpresa.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtEmpresa.Name = "TxtEmpresa"
        Me.TxtEmpresa.P_Defecto = CType(0, Byte)
        Me.TxtEmpresa.P_Edicion = 1
        Me.TxtEmpresa.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtEmpresa.P_Muestra = True
        Me.TxtEmpresa.P_Tabla = ""
        Me.TxtEmpresa.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtEmpresa.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtEmpresa.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtEmpresa.Properties.Appearance.Options.UseBackColor = True
        Me.TxtEmpresa.Properties.Appearance.Options.UseFont = True
        Me.TxtEmpresa.Properties.Appearance.Options.UseForeColor = True
        Me.TxtEmpresa.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtEmpresa.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEmpresa.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtEmpresa.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtEmpresa.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtEmpresa.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtEmpresa.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtEmpresa.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtEmpresa.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtEmpresa.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtEmpresa.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtEmpresa.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEmpresa.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtEmpresa.Properties.ValidateOnEnterKey = True
        Me.TxtEmpresa.Size = New System.Drawing.Size(44, 20)
        Me.TxtEmpresa.TabIndex = 7
        Me.TxtEmpresa.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtEmpresa.Visible = False
        '
        'ChkControlConsecutivo
        '
        Me.ChkControlConsecutivo.DeshabilitaM = True
        Me.ChkControlConsecutivo.Location = New System.Drawing.Point(6, 55)
        Me.ChkControlConsecutivo.Name = "ChkControlConsecutivo"
        Me.ChkControlConsecutivo.P_Edicion = 1
        Me.ChkControlConsecutivo.Properties.Caption = "Control Consecutivo"
        Me.ChkControlConsecutivo.Size = New System.Drawing.Size(124, 19)
        Me.ChkControlConsecutivo.TabIndex = 4
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(5, 6)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel2.TabIndex = 0
        Me.HgiLabel2.Text = "&Código"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(5, 27)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel1.TabIndex = 2
        Me.HgiLabel1.Text = "&Descripción"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiTextDescripcion
        '
        Me.HgiTextDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextDescripcion.EnterMoveNextControl = True
        Me.HgiTextDescripcion.Location = New System.Drawing.Point(76, 27)
        Me.HgiTextDescripcion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
        Me.HgiTextDescripcion.P_Defecto = CType(0, Byte)
        Me.HgiTextDescripcion.P_Edicion = 1
        Me.HgiTextDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiTextDescripcion.P_Muestra = True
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
        Me.HgiTextDescripcion.TabIndex = 3
        Me.HgiTextDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(76, 6)
        Me.HgiText1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = True
        Me.HgiText1.P_Tabla = "TblComprobantes"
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
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(817, 398)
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
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(817, 398)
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
        Me.PanelTitulo.Location = New System.Drawing.Point(6, 1)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(816, 35)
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
        'FrmComprobantes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(880, 523)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmComprobantes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "AComprobantes"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtTransaccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RgTipoInterfaz1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrParInterfaz, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkControlConsecutivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents ChkControlConsecutivo As FworkHgi.HgiCheck
    Public WithEvents TxtEmpresa As FworkHgi.HgiText
    Friend WithEvents CmdCargar As HgiBoton
    Friend WithEvents RgTipoInterfaz1 As HgiRadioGrupo
    Friend WithEvents DgrParInterfaz As HgiGrid
    Friend WithEvents LblTransaccion As HgiLabel
    Public WithEvents TxtTransaccion As HgiText
#End Region
End Class