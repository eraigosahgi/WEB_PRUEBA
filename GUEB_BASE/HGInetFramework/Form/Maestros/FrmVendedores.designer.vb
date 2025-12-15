Imports FworkHgi
Imports Microsoft.VisualBasic
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmVendedores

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
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Tab = New FworkHgi.HgiTab()
        Me.General = New DevExpress.XtraTab.XtraTabPage()
        Me.TblSucursal = New FworkHgi.HgiComboTabla()
        Me.TxtDato1 = New FworkHgi.HgiText()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.Supervisor = New FworkHgi.HgiComboTabla()
        Me.TxtClave = New FworkHgi.HgiText()
        Me.ChkEstado = New FworkHgi.HgiCheck()
        Me.Cargo = New FworkHgi.HgiComboTabla()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.ListaPr = New FworkHgi.HgiText()
        Me.TblReferencia = New FworkHgi.HgiComboTabla()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.ComVentas = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrComVentas = New FworkHgi.HgiGrid()
        Me.ReposCartera = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.ComisionFPago = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrComFpago = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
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
        Me.RectangleShape6 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape5 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape4 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape3 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape2 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape10 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape9 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape8 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape7 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tab.SuspendLayout()
        Me.General.SuspendLayout()
        CType(Me.TxtDato1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtClave.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkEstado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ListaPr.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ComVentas.SuspendLayout()
        CType(Me.DgrComVentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ReposCartera, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ComisionFPago.SuspendLayout()
        CType(Me.DgrComFpago, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.HgiNavegar1.Lector = Nothing
        Me.HgiNavegar1.Location = New System.Drawing.Point(3, 285)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(490, 55)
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
        Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.XtraTabControl1.Location = New System.Drawing.Point(2, 42)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(529, 246)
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
        Me.Registro.Size = New System.Drawing.Size(500, 240)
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
        Me.PanelPpal.Size = New System.Drawing.Size(500, 240)
        Me.PanelPpal.TabIndex = 0
        '
        'Tab
        '
        Me.Tab.Location = New System.Drawing.Point(3, 51)
        Me.Tab.LookAndFeel.SkinName = "Black"
        Me.Tab.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedTabPage = Me.General
        Me.Tab.Size = New System.Drawing.Size(453, 185)
        Me.Tab.TabIndex = 18
        Me.Tab.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.General, Me.ComVentas, Me.ComisionFPago})
        Me.Tab.TabStop = False
        '
        'General
        '
        Me.General.Controls.Add(Me.TblSucursal)
        Me.General.Controls.Add(Me.TxtDato1)
        Me.General.Controls.Add(Me.HgiLabel5)
        Me.General.Controls.Add(Me.Supervisor)
        Me.General.Controls.Add(Me.TxtClave)
        Me.General.Controls.Add(Me.ChkEstado)
        Me.General.Controls.Add(Me.Cargo)
        Me.General.Controls.Add(Me.HgiLabel4)
        Me.General.Controls.Add(Me.ListaPr)
        Me.General.Controls.Add(Me.TblReferencia)
        Me.General.Controls.Add(Me.HgiLabel3)
        Me.General.Name = "General"
        Me.General.Size = New System.Drawing.Size(447, 157)
        Me.General.Tag = -1
        Me.General.Text = "General"
        '
        'TblSucursal
        '
        Me.TblSucursal._EsConsulta = False
        Me.TblSucursal._EsGrid = False
        Me.TblSucursal._EsPersonaliza = False
        Me.TblSucursal._EsTactil = False
        Me.TblSucursal.BackColor = System.Drawing.Color.Transparent
        Me.TblSucursal.CampoClave1 = Nothing
        Me.TblSucursal.CampoDes = Nothing
        Me.TblSucursal.Location = New System.Drawing.Point(3, 109)
        Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSucursal.Name = "TblSucursal"
        Me.TblSucursal.P_Edicion = 1
        Me.TblSucursal.P_STT = Nothing
        Me.TblSucursal.P_Tooltip = Nothing
        Me.TblSucursal.PReadOnly = False
        Me.TblSucursal.Size = New System.Drawing.Size(303, 20)
        Me.TblSucursal.TabIndex = 10
        Me.TblSucursal.Tabla = "TblSucursales"
        Me.TblSucursal.titulo = "Sucursal"
        '
        'TxtDato1
        '
        Me.TxtDato1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDato1.EnterMoveNextControl = True
        Me.TxtDato1.Location = New System.Drawing.Point(75, 88)
        Me.TxtDato1.Name = "TxtDato1"
        Me.TxtDato1.P_Defecto = CType(0, Byte)
        Me.TxtDato1.P_Edicion = 1
        Me.TxtDato1.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDato1.P_Muestra = False
        Me.TxtDato1.P_Tabla = ""
        Me.TxtDato1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDato1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDato1.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDato1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDato1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDato1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDato1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtDato1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtDato1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtDato1.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtDato1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDato1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDato1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDato1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDato1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDato1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDato1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDato1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDato1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDato1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDato1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDato1.Properties.ValidateOnEnterKey = True
        Me.TxtDato1.Size = New System.Drawing.Size(80, 20)
        Me.TxtDato1.TabIndex = 9
        Me.TxtDato1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(3, 86)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(23, 20)
        Me.HgiLabel5.TabIndex = 12
        Me.HgiLabel5.Text = "Dato"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Supervisor
        '
        Me.Supervisor._EsConsulta = False
        Me.Supervisor._EsGrid = False
        Me.Supervisor._EsPersonaliza = False
        Me.Supervisor._EsTactil = False
        Me.Supervisor.BackColor = System.Drawing.Color.Transparent
        Me.Supervisor.CampoClave1 = Nothing
        Me.Supervisor.CampoDes = Nothing
        Me.Supervisor.Location = New System.Drawing.Point(3, 25)
        Me.Supervisor.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Supervisor.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Supervisor.Name = "Supervisor"
        Me.Supervisor.P_Edicion = 1
        Me.Supervisor.P_STT = Nothing
        Me.Supervisor.P_Tooltip = Nothing
        Me.Supervisor.PReadOnly = False
        Me.Supervisor.Size = New System.Drawing.Size(303, 20)
        Me.Supervisor.TabIndex = 5
        Me.Supervisor.Tabla = "TblVendedores"
        Me.Supervisor.titulo = "Reporta a"
        '
        'TxtClave
        '
        Me.TxtClave.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtClave.EnterMoveNextControl = True
        Me.TxtClave.Location = New System.Drawing.Point(361, 8)
        Me.TxtClave.Name = "TxtClave"
        Me.TxtClave.P_Defecto = CType(0, Byte)
        Me.TxtClave.P_Edicion = 1
        Me.TxtClave.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtClave.P_Muestra = False
        Me.TxtClave.P_Tabla = ""
        Me.TxtClave.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtClave.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtClave.Properties.Appearance.Options.UseBackColor = True
        Me.TxtClave.Properties.Appearance.Options.UseForeColor = True
        Me.TxtClave.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtClave.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtClave.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtClave.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtClave.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtClave.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtClave.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtClave.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtClave.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtClave.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtClave.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtClave.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtClave.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtClave.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtClave.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtClave.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtClave.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtClave.Properties.ValidateOnEnterKey = True
        Me.TxtClave.Size = New System.Drawing.Size(80, 20)
        Me.TxtClave.TabIndex = 4
        Me.TxtClave.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'ChkEstado
        '
        Me.ChkEstado.DeshabilitaM = True
        Me.ChkEstado.Location = New System.Drawing.Point(316, 25)
        Me.ChkEstado.Name = "ChkEstado"
        Me.ChkEstado.P_Edicion = 1
        Me.ChkEstado.Properties.AutoHeight = False
        Me.ChkEstado.Properties.AutoWidth = True
        Me.ChkEstado.Properties.Caption = "Activo"
        Me.ChkEstado.Size = New System.Drawing.Size(52, 19)
        Me.ChkEstado.TabIndex = 6
        '
        'Cargo
        '
        Me.Cargo._EsConsulta = False
        Me.Cargo._EsGrid = False
        Me.Cargo._EsPersonaliza = False
        Me.Cargo._EsTactil = False
        Me.Cargo.BackColor = System.Drawing.Color.Transparent
        Me.Cargo.CampoClave1 = Nothing
        Me.Cargo.CampoDes = Nothing
        Me.Cargo.Location = New System.Drawing.Point(3, 4)
        Me.Cargo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Cargo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Cargo.Name = "Cargo"
        Me.Cargo.P_Edicion = 1
        Me.Cargo.P_STT = Nothing
        Me.Cargo.P_Tooltip = Nothing
        Me.Cargo.PReadOnly = False
        Me.Cargo.Size = New System.Drawing.Size(303, 20)
        Me.Cargo.TabIndex = 3
        Me.Cargo.Tabla = "TblCargos"
        Me.Cargo.titulo = "Cargo"
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(315, 4)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(27, 20)
        Me.HgiLabel4.TabIndex = 9
        Me.HgiLabel4.Text = "Clave"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ListaPr
        '
        Me.ListaPr.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.ListaPr.EnterMoveNextControl = True
        Me.ListaPr.Location = New System.Drawing.Point(75, 46)
        Me.ListaPr.Name = "ListaPr"
        Me.ListaPr.P_Defecto = CType(0, Byte)
        Me.ListaPr.P_Edicion = 1
        Me.ListaPr.P_HgiNavegar = Me.HgiNavegar1
        Me.ListaPr.P_Muestra = False
        Me.ListaPr.P_Tabla = ""
        Me.ListaPr.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.ListaPr.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.ListaPr.Properties.Appearance.Options.UseBackColor = True
        Me.ListaPr.Properties.Appearance.Options.UseForeColor = True
        Me.ListaPr.Properties.Appearance.Options.UseTextOptions = True
        Me.ListaPr.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.ListaPr.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.ListaPr.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.ListaPr.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.ListaPr.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.ListaPr.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.ListaPr.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.ListaPr.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.ListaPr.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.ListaPr.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.ListaPr.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.ListaPr.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.ListaPr.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.ListaPr.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.ListaPr.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.ListaPr.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.ListaPr.Properties.ValidateOnEnterKey = True
        Me.ListaPr.Size = New System.Drawing.Size(26, 20)
        Me.ListaPr.TabIndex = 7
        Me.ListaPr.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblReferencia
        '
        Me.TblReferencia._EsConsulta = False
        Me.TblReferencia._EsGrid = False
        Me.TblReferencia._EsPersonaliza = False
        Me.TblReferencia._EsTactil = False
        Me.TblReferencia.BackColor = System.Drawing.Color.Transparent
        Me.TblReferencia.CampoClave1 = Nothing
        Me.TblReferencia.CampoDes = Nothing
        Me.TblReferencia.Location = New System.Drawing.Point(3, 67)
        Me.TblReferencia.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblReferencia.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblReferencia.Name = "TblReferencia"
        Me.TblReferencia.P_Edicion = 1
        Me.TblReferencia.P_STT = Nothing
        Me.TblReferencia.P_Tooltip = Nothing
        Me.TblReferencia.PReadOnly = False
        Me.TblReferencia.Size = New System.Drawing.Size(303, 20)
        Me.TblReferencia.TabIndex = 8
        Me.TblReferencia.Tabla = "TblReferencias"
        Me.TblReferencia.titulo = "Referencia"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(3, 46)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(32, 20)
        Me.HgiLabel3.TabIndex = 6
        Me.HgiLabel3.Text = "ListaPr"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ComVentas
        '
        Me.ComVentas.Controls.Add(Me.DgrComVentas)
        Me.ComVentas.Name = "ComVentas"
        Me.ComVentas.PageEnabled = False
        Me.ComVentas.Size = New System.Drawing.Size(447, 157)
        Me.ComVentas.Tag = "2"
        Me.ComVentas.Text = "Comision General"
        '
        'DgrComVentas
        '
        Me.DgrComVentas.Adicionar = True
        Me.DgrComVentas.AutoGuardar = False
        Me.DgrComVentas.CamposAnt = True
        Me.DgrComVentas.Defecto = True
        Me.DgrComVentas.DesactivarEvento = False
        Me.DgrComVentas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgrComVentas.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrComVentas.Location = New System.Drawing.Point(0, 0)
        Me.DgrComVentas.LookAndFeel.SkinName = "Office 2016 Dark"
        Me.DgrComVentas.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrComVentas.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrComVentas.MuestraGrupo = False
        Me.DgrComVentas.MuestraTitulo = False
        Me.DgrComVentas.Name = "DgrComVentas"
        Me.DgrComVentas.P_Edicion = 1
        Me.DgrComVentas.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ReposCartera})
        Me.DgrComVentas.Size = New System.Drawing.Size(447, 157)
        Me.DgrComVentas.SoloLectura = False
        Me.DgrComVentas.SoloLecturaW = False
        Me.DgrComVentas.TabIndex = 1
        Me.DgrComVentas.TeclaMaestro = False
        Me.DgrComVentas.Titulo = Nothing
        Me.DgrComVentas.ValidaCeros = True
        '
        'ReposCartera
        '
        Me.ReposCartera.AutoHeight = False
        Me.ReposCartera.Name = "ReposCartera"
        Me.ReposCartera.ValueChecked = "1"
        Me.ReposCartera.ValueGrayed = "*"
        Me.ReposCartera.ValueUnchecked = "0"
        '
        'ComisionFPago
        '
        Me.ComisionFPago.Controls.Add(Me.DgrComFpago)
        Me.ComisionFPago.Name = "ComisionFPago"
        Me.ComisionFPago.PageEnabled = False
        Me.ComisionFPago.Size = New System.Drawing.Size(447, 157)
        Me.ComisionFPago.Tag = "2"
        Me.ComisionFPago.Text = "Comision F.Pago"
        '
        'DgrComFpago
        '
        Me.DgrComFpago.Adicionar = True
        Me.DgrComFpago.AutoGuardar = False
        Me.DgrComFpago.CamposAnt = True
        Me.DgrComFpago.Defecto = True
        Me.DgrComFpago.DesactivarEvento = False
        Me.DgrComFpago.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgrComFpago.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrComFpago.Location = New System.Drawing.Point(0, 0)
        Me.DgrComFpago.LookAndFeel.SkinName = "Office 2016 Dark"
        Me.DgrComFpago.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrComFpago.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrComFpago.MuestraGrupo = False
        Me.DgrComFpago.MuestraTitulo = False
        Me.DgrComFpago.Name = "DgrComFpago"
        Me.DgrComFpago.P_Edicion = 1
        Me.DgrComFpago.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit2})
        Me.DgrComFpago.Size = New System.Drawing.Size(447, 157)
        Me.DgrComFpago.SoloLectura = False
        Me.DgrComFpago.SoloLecturaW = False
        Me.DgrComFpago.TabIndex = 2
        Me.DgrComFpago.TeclaMaestro = False
        Me.DgrComFpago.Titulo = Nothing
        Me.DgrComFpago.ValidaCeros = True
        '
        'RepositoryItemCheckEdit2
        '
        Me.RepositoryItemCheckEdit2.AutoHeight = False
        Me.RepositoryItemCheckEdit2.Name = "RepositoryItemCheckEdit2"
        Me.RepositoryItemCheckEdit2.ValueChecked = "1"
        Me.RepositoryItemCheckEdit2.ValueGrayed = "*"
        Me.RepositoryItemCheckEdit2.ValueUnchecked = "0"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(5, 4)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel2.TabIndex = 0
        Me.HgiLabel2.Text = "Código"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(5, 25)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(37, 20)
        Me.HgiLabel1.TabIndex = 2
        Me.HgiLabel1.Text = "Nombre"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiTextDescripcion
        '
        Me.HgiTextDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextDescripcion.EnterMoveNextControl = True
        Me.HgiTextDescripcion.Location = New System.Drawing.Point(77, 25)
        Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
        Me.HgiTextDescripcion.P_Defecto = CType(0, Byte)
        Me.HgiTextDescripcion.P_Edicion = 1
        Me.HgiTextDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiTextDescripcion.P_Muestra = False
        Me.HgiTextDescripcion.P_Tabla = ""
        Me.HgiTextDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiTextDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDescripcion.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.HgiTextDescripcion.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextDescripcion.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.AppearanceDisabled.Options.UseForeColor = True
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
        Me.HgiText1.Location = New System.Drawing.Point(77, 4)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = "TblVendedores"
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.HgiText1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.HgiText1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceDisabled.Options.UseForeColor = True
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
        Me.Detalle.Size = New System.Drawing.Size(500, 240)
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
        Me.HgiGrid1.Size = New System.Drawing.Size(500, 240)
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
        Me.PanelTitulo.Size = New System.Drawing.Size(528, 35)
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
        'RectangleShape6
        '
        Me.RectangleShape6.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape6.Location = New System.Drawing.Point(494, 119)
        Me.RectangleShape6.Name = "RectangleShape6"
        Me.RectangleShape6.Size = New System.Drawing.Size(114, 42)
        '
        'RectangleShape5
        '
        Me.RectangleShape5.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape5.Location = New System.Drawing.Point(371, 119)
        Me.RectangleShape5.Name = "RectangleShape5"
        Me.RectangleShape5.Size = New System.Drawing.Size(114, 43)
        '
        'RectangleShape4
        '
        Me.RectangleShape4.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape4.Location = New System.Drawing.Point(248, 119)
        Me.RectangleShape4.Name = "RectangleShape4"
        Me.RectangleShape4.Size = New System.Drawing.Size(114, 44)
        '
        'RectangleShape3
        '
        Me.RectangleShape3.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape3.Location = New System.Drawing.Point(372, 15)
        Me.RectangleShape3.Name = "RectangleShape3"
        Me.RectangleShape3.Size = New System.Drawing.Size(208, 86)
        '
        'RectangleShape1
        '
        Me.RectangleShape1.BorderColor = System.Drawing.SystemColors.ButtonHighlight
        Me.RectangleShape1.CornerRadius = 5
        Me.RectangleShape1.FillColor = System.Drawing.SystemColors.ButtonHighlight
        Me.RectangleShape1.Location = New System.Drawing.Point(137, 14)
        Me.RectangleShape1.Name = "RectangleShape1"
        Me.RectangleShape1.Size = New System.Drawing.Size(208, 86)
        '
        'RectangleShape2
        '
        Me.RectangleShape2.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape2.Location = New System.Drawing.Point(125, 119)
        Me.RectangleShape2.Name = "RectangleShape2"
        Me.RectangleShape2.Size = New System.Drawing.Size(114, 44)
        '
        'RectangleShape10
        '
        Me.RectangleShape10.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape10.Location = New System.Drawing.Point(188, 105)
        Me.RectangleShape10.Name = "RectangleShape10"
        Me.RectangleShape10.Size = New System.Drawing.Size(147, 65)
        '
        'RectangleShape9
        '
        Me.RectangleShape9.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape9.Location = New System.Drawing.Point(11, 105)
        Me.RectangleShape9.Name = "RectangleShape9"
        Me.RectangleShape9.Size = New System.Drawing.Size(168, 71)
        '
        'RectangleShape8
        '
        Me.RectangleShape8.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape8.Location = New System.Drawing.Point(461, 26)
        Me.RectangleShape8.Name = "RectangleShape8"
        Me.RectangleShape8.Size = New System.Drawing.Size(147, 169)
        '
        'RectangleShape7
        '
        Me.RectangleShape7.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape7.Location = New System.Drawing.Point(10, 26)
        Me.RectangleShape7.Name = "RectangleShape7"
        Me.RectangleShape7.Size = New System.Drawing.Size(147, 58)
        '
        'FrmVendedores
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(691, 409)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmVendedores"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "AVendedores"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tab.ResumeLayout(False)
        Me.General.ResumeLayout(False)
        Me.General.PerformLayout()
        CType(Me.TxtDato1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtClave.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkEstado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ListaPr.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ComVentas.ResumeLayout(False)
        CType(Me.DgrComVentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ReposCartera, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ComisionFPago.ResumeLayout(False)
        CType(Me.DgrComFpago, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit2, System.ComponentModel.ISupportInitialize).EndInit()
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
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiTextDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Friend WithEvents Cargo As FworkHgi.HgiComboTabla
    Friend WithEvents Supervisor As FworkHgi.HgiComboTabla
    Friend WithEvents TblReferencia As FworkHgi.HgiComboTabla
    Friend WithEvents ListaPr As FworkHgi.HgiText
    Friend WithEvents ChkEstado As FworkHgi.HgiCheck
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TxtClave As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents Tab As FworkHgi.HgiTab
    Friend WithEvents General As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents ComVentas As DevExpress.XtraTab.XtraTabPage
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Friend WithEvents TxtDato1 As FworkHgi.HgiText
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents ComisionFPago As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DgrComFpago As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemCheckEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents DgrComVentas As FworkHgi.HgiGrid
    Friend WithEvents ReposCartera As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents TblSucursal As FworkHgi.HgiComboTabla
    Private WithEvents RectangleShape6 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape5 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape4 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape3 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape1 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape2 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape10 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape9 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape8 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape7 As PowerPacks.RectangleShape
#End Region
End Class