Imports FworkHgi

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmBancos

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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmBancos))
		Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
		Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
		Me.XtraTabControl1 = New FworkHgi.HgiTab()
		Me.Registro = New DevExpress.XtraTab.XtraTabPage()
		Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.HgiText1 = New FworkHgi.HgiText()
		Me.HgiText2 = New FworkHgi.HgiText()
		Me.HgiTab1 = New FworkHgi.HgiTab()
		Me.Datos = New DevExpress.XtraTab.XtraTabPage()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.TblCCosto = New FworkHgi.HgiComboTabla()
		Me.TblCuentaNIIF = New FworkHgi.HgiComboTabla()
		Me.LblId = New FworkHgi.HgiLabel()
		Me.TxtId = New FworkHgi.HgiText()
		Me.HgiLabel7 = New FworkHgi.HgiLabel()
		Me.TxtOficina = New FworkHgi.HgiText()
		Me.TblTercero = New FworkHgi.HgiComboTabla()
		Me.Label26 = New System.Windows.Forms.Label()
		Me.RgrRed = New DevExpress.XtraEditors.RadioGroup()
		Me.ChkAutoincremento = New FworkHgi.HgiCheck()
		Me.HgiLabel6 = New FworkHgi.HgiLabel()
		Me.HgiLabel5 = New FworkHgi.HgiLabel()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.CbmTipoCuenta = New FworkHgi.HgiComboMultiple()
		Me.CboFormatoConsignacion = New FworkHgi.HgiComboMultiple()
		Me.TblEntidadF = New FworkHgi.HgiComboTabla()
		Me.TblCuentaPCGA = New FworkHgi.HgiComboTabla()
		Me.TxtConsecutivo = New FworkHgi.HgiText()
		Me.TxtNroCuenta = New FworkHgi.HgiText()
		Me.Saldos = New DevExpress.XtraTab.XtraTabPage()
		Me.DgrSaldos = New FworkHgi.HgiGrid()
		Me.Pasarela = New DevExpress.XtraTab.XtraTabPage()
		Me.AlphaGradientPanel2 = New Dna2.Forms.AlphaGradientPanel()
		Me.txtDescripcion = New FworkHgi.HgiText()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.CboComercioIdPasarela = New FworkHgi.HgiComboMultiple()
		Me.Label11 = New System.Windows.Forms.Label()
		Me.TxtConfiguracionPasarela = New FworkHgi.HgiText()
		Me.lblClave = New System.Windows.Forms.Label()
		Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
		Me.HgiGrid1 = New FworkHgi.HgiGrid()
		Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
		Me.RepositoryItemSpinEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
		Me.RepositoryItemLookUpEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
		Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.XtraTabControl1.SuspendLayout()
		Me.Registro.SuspendLayout()
		Me.AlphaGradientPanel1.SuspendLayout()
		CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiText2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.HgiTab1.SuspendLayout()
		Me.Datos.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		CType(Me.TxtId.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtOficina.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RgrRed.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkAutoincremento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CbmTipoCuenta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboFormatoConsignacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtConsecutivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtNroCuenta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Saldos.SuspendLayout()
		CType(Me.DgrSaldos, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Pasarela.SuspendLayout()
		Me.AlphaGradientPanel2.SuspendLayout()
		CType(Me.txtDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboComercioIdPasarela.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtConfiguracionPasarela.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Detalle.SuspendLayout()
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RepositoryItemSpinEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RepositoryItemLookUpEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelTitulo.SuspendLayout()
		Me.SuspendLayout()
		'
		'HgiNavegar1
		'
		Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
		Me.HgiNavegar1.Location = New System.Drawing.Point(5, 329)
		Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 60)
		Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
		Me.HgiNavegar1.Name = "HgiNavegar1"
		Me.HgiNavegar1.Size = New System.Drawing.Size(520, 60)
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
		Me.XtraTabControl1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.XtraTabControl1.Name = "XtraTabControl1"
		Me.XtraTabControl1.SelectedTabPage = Me.Registro
		Me.XtraTabControl1.Size = New System.Drawing.Size(612, 280)
		Me.XtraTabControl1.TabIndex = 1
		Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
		Me.XtraTabControl1.TabStop = False
		'
		'Registro
		'
		Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
		Me.Registro.Appearance.PageClient.Options.UseBackColor = True
		Me.Registro.Controls.Add(Me.AlphaGradientPanel1)
		Me.Registro.Name = "Registro"
		Me.Registro.Size = New System.Drawing.Size(583, 274)
		Me.Registro.Tag = -1
		Me.Registro.Text = "Registro"
		'
		'AlphaGradientPanel1
		'
		Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
		Me.AlphaGradientPanel1.Border = True
		Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel1)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel2)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiText1)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiText2)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiTab1)
		Me.AlphaGradientPanel1.CornerRadius = 20
		Me.AlphaGradientPanel1.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
			Or Dna2.Forms.Corner.BottomLeft) _
			Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
		Me.AlphaGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill
		Me.AlphaGradientPanel1.Gradient = True
		Me.AlphaGradientPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.AlphaGradientPanel1.GradientOffset = 1.0!
		Me.AlphaGradientPanel1.GradientSize = New System.Drawing.Size(0, 0)
		Me.AlphaGradientPanel1.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.AlphaGradientPanel1.Grayscale = False
		Me.AlphaGradientPanel1.Image = Nothing
		Me.AlphaGradientPanel1.ImageAlpha = 75
		Me.AlphaGradientPanel1.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.AlphaGradientPanel1.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.AlphaGradientPanel1.ImageSize = New System.Drawing.Size(48, 48)
		Me.AlphaGradientPanel1.Location = New System.Drawing.Point(0, 0)
		Me.AlphaGradientPanel1.Name = "AlphaGradientPanel1"
		Me.AlphaGradientPanel1.Rounded = True
		Me.AlphaGradientPanel1.Size = New System.Drawing.Size(583, 274)
		Me.AlphaGradientPanel1.TabIndex = 0
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(21, 6)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(33, 13)
		Me.HgiLabel1.TabIndex = 0
		Me.HgiLabel1.Text = "Código"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Location = New System.Drawing.Point(21, 36)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0, Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(54, 13)
		Me.HgiLabel2.TabIndex = 2
		Me.HgiLabel2.Text = "Descripción"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiText1
		'
		Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiText1.EnterMoveNextControl = True
		Me.HgiText1.Location = New System.Drawing.Point(93, 6)
		Me.HgiText1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiText1.Name = "HgiText1"
		Me.HgiText1.P_Defecto = CType(0, Byte)
		Me.HgiText1.P_Edicion = 1
		Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiText1.P_Muestra = False
		Me.HgiText1.P_Tabla = "TblBancos"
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
		Me.HgiText1.Size = New System.Drawing.Size(91, 20)
		Me.HgiText1.TabIndex = 1
		Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiText2
		'
		Me.HgiText2.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiText2.EnterMoveNextControl = True
		Me.HgiText2.Location = New System.Drawing.Point(93, 29)
		Me.HgiText2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiText2.Name = "HgiText2"
		Me.HgiText2.P_Defecto = CType(0, Byte)
		Me.HgiText2.P_Edicion = 1
		Me.HgiText2.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiText2.P_Muestra = False
		Me.HgiText2.P_Tabla = ""
		Me.HgiText2.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiText2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiText2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiText2.Properties.Appearance.Options.UseBackColor = True
		Me.HgiText2.Properties.Appearance.Options.UseFont = True
		Me.HgiText2.Properties.Appearance.Options.UseForeColor = True
		Me.HgiText2.Properties.Appearance.Options.UseTextOptions = True
		Me.HgiText2.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiText2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiText2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiText2.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiText2.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiText2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiText2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiText2.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiText2.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiText2.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.HgiText2.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiText2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiText2.Properties.ValidateOnEnterKey = True
		Me.HgiText2.Size = New System.Drawing.Size(375, 20)
		Me.HgiText2.TabIndex = 3
		Me.HgiText2.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiTab1
		'
		Me.HgiTab1.Location = New System.Drawing.Point(21, 51)
		Me.HgiTab1.LookAndFeel.SkinName = "Black"
		Me.HgiTab1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiTab1.Name = "HgiTab1"
		Me.HgiTab1.SelectedTabPage = Me.Datos
		Me.HgiTab1.Size = New System.Drawing.Size(469, 216)
		Me.HgiTab1.TabIndex = 4
		Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Datos, Me.Saldos, Me.Pasarela})
		Me.HgiTab1.TabStop = False
		'
		'Datos
		'
		Me.Datos.Controls.Add(Me.PanelPpal)
		Me.Datos.Name = "Datos"
		Me.Datos.Size = New System.Drawing.Size(463, 188)
		Me.Datos.Tag = -1
		Me.Datos.Text = "Datos"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.TblCCosto)
		Me.PanelPpal.Controls.Add(Me.TblCuentaNIIF)
		Me.PanelPpal.Controls.Add(Me.LblId)
		Me.PanelPpal.Controls.Add(Me.TxtId)
		Me.PanelPpal.Controls.Add(Me.HgiLabel7)
		Me.PanelPpal.Controls.Add(Me.TxtOficina)
		Me.PanelPpal.Controls.Add(Me.TblTercero)
		Me.PanelPpal.Controls.Add(Me.Label26)
		Me.PanelPpal.Controls.Add(Me.RgrRed)
		Me.PanelPpal.Controls.Add(Me.ChkAutoincremento)
		Me.PanelPpal.Controls.Add(Me.HgiLabel6)
		Me.PanelPpal.Controls.Add(Me.HgiLabel5)
		Me.PanelPpal.Controls.Add(Me.HgiLabel4)
		Me.PanelPpal.Controls.Add(Me.HgiLabel3)
		Me.PanelPpal.Controls.Add(Me.CbmTipoCuenta)
		Me.PanelPpal.Controls.Add(Me.CboFormatoConsignacion)
		Me.PanelPpal.Controls.Add(Me.TblEntidadF)
		Me.PanelPpal.Controls.Add(Me.TblCuentaPCGA)
		Me.PanelPpal.Controls.Add(Me.TxtConsecutivo)
		Me.PanelPpal.Controls.Add(Me.TxtNroCuenta)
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
		Me.PanelPpal.Size = New System.Drawing.Size(463, 188)
		Me.PanelPpal.TabIndex = 0
		'
		'TblCCosto
		'
		Me.TblCCosto._EsConsulta = False
		Me.TblCCosto._EsGrid = False
		Me.TblCCosto._EsPersonaliza = False
		Me.TblCCosto._EsTactil = False
		Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
		Me.TblCCosto.CampoClave1 = Nothing
		Me.TblCCosto.CampoDes = Nothing
		Me.TblCCosto.Location = New System.Drawing.Point(155, 140)
		Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCCosto.Name = "TblCCosto"
		Me.TblCCosto.P_Edicion = 1
		Me.TblCCosto.P_STT = Nothing
		Me.TblCCosto.P_Tooltip = Nothing
		Me.TblCCosto.PReadOnly = False
		Me.TblCCosto.Size = New System.Drawing.Size(237, 20)
		Me.TblCCosto.TabIndex = 20
		Me.TblCCosto.Tabla = "TblCCosto"
		Me.TblCCosto.titulo = "C. Costo"
		'
		'TblCuentaNIIF
		'
		Me.TblCuentaNIIF._EsConsulta = False
		Me.TblCuentaNIIF._EsGrid = False
		Me.TblCuentaNIIF._EsPersonaliza = False
		Me.TblCuentaNIIF._EsTactil = False
		Me.TblCuentaNIIF.BackColor = System.Drawing.Color.Transparent
		Me.TblCuentaNIIF.CampoClave1 = Nothing
		Me.TblCuentaNIIF.CampoDes = Nothing
		Me.TblCuentaNIIF.Location = New System.Drawing.Point(6, 56)
		Me.TblCuentaNIIF.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCuentaNIIF.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCuentaNIIF.Name = "TblCuentaNIIF"
		Me.TblCuentaNIIF.P_Edicion = 1
		Me.TblCuentaNIIF.P_STT = Nothing
		Me.TblCuentaNIIF.P_Tooltip = Nothing
		Me.TblCuentaNIIF.PReadOnly = False
		Me.TblCuentaNIIF.Size = New System.Drawing.Size(313, 20)
		Me.TblCuentaNIIF.TabIndex = 19
		Me.TblCuentaNIIF.Tabla = "TblPlanContableNIIF"
		Me.TblCuentaNIIF.titulo = "Cta NIIF"
		'
		'LblId
		'
		Me.LblId.Location = New System.Drawing.Point(6, 168)
		Me.LblId.Name = "LblId"
		Me.LblId.P_Defecto = CType(0, Byte)
		Me.LblId.P_Edicion = 1
		Me.LblId.Size = New System.Drawing.Size(64, 13)
		Me.LblId.TabIndex = 17
		Me.LblId.Text = "Identificacion"
		Me.LblId.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtId
		'
		Me.TxtId.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtId.EnterMoveNextControl = True
		Me.TxtId.Location = New System.Drawing.Point(78, 161)
		Me.TxtId.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtId.Name = "TxtId"
		Me.TxtId.P_Defecto = CType(0, Byte)
		Me.TxtId.P_Edicion = 1
		Me.TxtId.P_HgiNavegar = Me.HgiNavegar1
		Me.TxtId.P_Muestra = False
		Me.TxtId.P_Tabla = ""
		Me.TxtId.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtId.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtId.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtId.Properties.Appearance.Options.UseBackColor = True
		Me.TxtId.Properties.Appearance.Options.UseFont = True
		Me.TxtId.Properties.Appearance.Options.UseForeColor = True
		Me.TxtId.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtId.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtId.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtId.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtId.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtId.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtId.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtId.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtId.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtId.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtId.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtId.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtId.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtId.Properties.ValidateOnEnterKey = True
		Me.TxtId.Size = New System.Drawing.Size(71, 20)
		Me.TxtId.TabIndex = 18
		Me.TxtId.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel7
		'
		Me.HgiLabel7.Location = New System.Drawing.Point(6, 147)
		Me.HgiLabel7.Name = "HgiLabel7"
		Me.HgiLabel7.P_Defecto = CType(0, Byte)
		Me.HgiLabel7.P_Edicion = 1
		Me.HgiLabel7.Size = New System.Drawing.Size(33, 13)
		Me.HgiLabel7.TabIndex = 15
		Me.HgiLabel7.Text = "Oficina"
		Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtOficina
		'
		Me.TxtOficina.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtOficina.EnterMoveNextControl = True
		Me.TxtOficina.Location = New System.Drawing.Point(78, 140)
		Me.TxtOficina.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtOficina.Name = "TxtOficina"
		Me.TxtOficina.P_Defecto = CType(0, Byte)
		Me.TxtOficina.P_Edicion = 1
		Me.TxtOficina.P_HgiNavegar = Me.HgiNavegar1
		Me.TxtOficina.P_Muestra = False
		Me.TxtOficina.P_Tabla = ""
		Me.TxtOficina.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtOficina.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtOficina.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtOficina.Properties.Appearance.Options.UseBackColor = True
		Me.TxtOficina.Properties.Appearance.Options.UseFont = True
		Me.TxtOficina.Properties.Appearance.Options.UseForeColor = True
		Me.TxtOficina.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtOficina.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtOficina.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtOficina.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtOficina.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtOficina.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtOficina.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtOficina.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtOficina.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtOficina.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtOficina.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtOficina.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtOficina.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtOficina.Properties.ValidateOnEnterKey = True
		Me.TxtOficina.Size = New System.Drawing.Size(71, 20)
		Me.TxtOficina.TabIndex = 16
		Me.TxtOficina.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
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
		Me.TblTercero.Location = New System.Drawing.Point(6, 119)
		Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblTercero.Name = "TblTercero"
		Me.TblTercero.P_Edicion = 1
		Me.TblTercero.P_STT = Nothing
		Me.TblTercero.P_Tooltip = Nothing
		Me.TblTercero.PReadOnly = False
		Me.TblTercero.Size = New System.Drawing.Size(313, 20)
		Me.TblTercero.TabIndex = 14
		Me.TblTercero.Tabla = "TblTerceros"
		Me.TblTercero.titulo = "Tercero"
		'
		'Label26
		'
		Me.Label26.BackColor = System.Drawing.Color.Transparent
		Me.Label26.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label26.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label26.Location = New System.Drawing.Point(325, 43)
		Me.Label26.Name = "Label26"
		Me.Label26.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label26.Size = New System.Drawing.Size(44, 12)
		Me.Label26.TabIndex = 12
		Me.Label26.Text = "Red"
		'
		'RgrRed
		'
		Me.RgrRed.Location = New System.Drawing.Point(325, 56)
		Me.RgrRed.Name = "RgrRed"
		Me.RgrRed.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgrRed.Properties.Appearance.Options.UseBackColor = True
		Me.RgrRed.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "ACH Cenit"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "ACH Colombia")})
		Me.RgrRed.Size = New System.Drawing.Size(95, 42)
		Me.RgrRed.TabIndex = 13
		'
		'ChkAutoincremento
		'
		Me.ChkAutoincremento.DeshabilitaM = True
		Me.ChkAutoincremento.Location = New System.Drawing.Point(140, 16)
		Me.ChkAutoincremento.Name = "ChkAutoincremento"
		Me.ChkAutoincremento.P_Edicion = 1
		Me.ChkAutoincremento.Properties.AutoHeight = False
		Me.ChkAutoincremento.Properties.AutoWidth = True
		Me.ChkAutoincremento.Properties.Caption = "AutoIncremento"
		Me.ChkAutoincremento.Size = New System.Drawing.Size(100, 19)
		Me.ChkAutoincremento.TabIndex = 2
		'
		'HgiLabel6
		'
		Me.HgiLabel6.Location = New System.Drawing.Point(325, 100)
		Me.HgiLabel6.Name = "HgiLabel6"
		Me.HgiLabel6.P_Defecto = CType(0, Byte)
		Me.HgiLabel6.P_Edicion = 1
		Me.HgiLabel6.Size = New System.Drawing.Size(40, 13)
		Me.HgiLabel6.TabIndex = 10
		Me.HgiLabel6.Text = "Formato"
		Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel5
		'
		Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel5.Appearance.Options.UseFont = True
		Me.HgiLabel5.Location = New System.Drawing.Point(211, 78)
		Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel5.Name = "HgiLabel5"
		Me.HgiLabel5.P_Defecto = CType(0, Byte)
		Me.HgiLabel5.P_Edicion = 1
		Me.HgiLabel5.Size = New System.Drawing.Size(20, 20)
		Me.HgiLabel5.TabIndex = 6
		Me.HgiLabel5.Text = "Tipo"
		Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Location = New System.Drawing.Point(6, 84)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0, Byte)
		Me.HgiLabel4.P_Edicion = 1
		Me.HgiLabel4.Size = New System.Drawing.Size(55, 13)
		Me.HgiLabel4.TabIndex = 4
		Me.HgiLabel4.Text = "Nro Cuenta"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Location = New System.Drawing.Point(6, 14)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0, Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(59, 13)
		Me.HgiLabel3.TabIndex = 0
		Me.HgiLabel3.Text = "Consecutivo"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CbmTipoCuenta
		'
		Me.CbmTipoCuenta.EnterMoveNextControl = True
		Me.CbmTipoCuenta.Location = New System.Drawing.Point(251, 77)
		Me.CbmTipoCuenta.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CbmTipoCuenta.Name = "CbmTipoCuenta"
		Me.CbmTipoCuenta.P_Defecto = CType(0, Byte)
		Me.CbmTipoCuenta.P_Edicion = 1
		Me.CbmTipoCuenta.P_HgiNavegar = Nothing
		Me.CbmTipoCuenta.P_OcultarColumna0 = True
		Me.CbmTipoCuenta.P_OcultarColumna2 = True
		Me.CbmTipoCuenta.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CbmTipoCuenta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CbmTipoCuenta.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CbmTipoCuenta.Properties.Appearance.Options.UseBackColor = True
		Me.CbmTipoCuenta.Properties.Appearance.Options.UseFont = True
		Me.CbmTipoCuenta.Properties.Appearance.Options.UseForeColor = True
		Me.CbmTipoCuenta.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CbmTipoCuenta.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CbmTipoCuenta.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CbmTipoCuenta.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CbmTipoCuenta.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CbmTipoCuenta.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CbmTipoCuenta.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CbmTipoCuenta.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CbmTipoCuenta.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.CbmTipoCuenta.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CbmTipoCuenta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CbmTipoCuenta.Size = New System.Drawing.Size(67, 20)
		Me.CbmTipoCuenta.TabIndex = 7
		'
		'CboFormatoConsignacion
		'
		Me.CboFormatoConsignacion.EnterMoveNextControl = True
		Me.CboFormatoConsignacion.Location = New System.Drawing.Point(328, 119)
		Me.CboFormatoConsignacion.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboFormatoConsignacion.Name = "CboFormatoConsignacion"
		Me.CboFormatoConsignacion.P_Defecto = CType(0, Byte)
		Me.CboFormatoConsignacion.P_Edicion = 1
		Me.CboFormatoConsignacion.P_HgiNavegar = Nothing
		Me.CboFormatoConsignacion.P_OcultarColumna0 = True
		Me.CboFormatoConsignacion.P_OcultarColumna2 = True
		Me.CboFormatoConsignacion.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboFormatoConsignacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboFormatoConsignacion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboFormatoConsignacion.Properties.Appearance.Options.UseBackColor = True
		Me.CboFormatoConsignacion.Properties.Appearance.Options.UseFont = True
		Me.CboFormatoConsignacion.Properties.Appearance.Options.UseForeColor = True
		Me.CboFormatoConsignacion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboFormatoConsignacion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboFormatoConsignacion.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboFormatoConsignacion.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CboFormatoConsignacion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboFormatoConsignacion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboFormatoConsignacion.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboFormatoConsignacion.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CboFormatoConsignacion.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.CboFormatoConsignacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboFormatoConsignacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboFormatoConsignacion.Size = New System.Drawing.Size(100, 20)
		Me.CboFormatoConsignacion.TabIndex = 11
		'
		'TblEntidadF
		'
		Me.TblEntidadF._EsConsulta = False
		Me.TblEntidadF._EsGrid = False
		Me.TblEntidadF._EsPersonaliza = False
		Me.TblEntidadF._EsTactil = False
		Me.TblEntidadF.BackColor = System.Drawing.Color.Transparent
		Me.TblEntidadF.CampoClave1 = Nothing
		Me.TblEntidadF.CampoDes = Nothing
		Me.TblEntidadF.Location = New System.Drawing.Point(6, 98)
		Me.TblEntidadF.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblEntidadF.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblEntidadF.Name = "TblEntidadF"
		Me.TblEntidadF.P_Edicion = 1
		Me.TblEntidadF.P_STT = Nothing
		Me.TblEntidadF.P_Tooltip = Nothing
		Me.TblEntidadF.PReadOnly = False
		Me.TblEntidadF.Size = New System.Drawing.Size(313, 20)
		Me.TblEntidadF.TabIndex = 8
		Me.TblEntidadF.Tabla = "TblEntidades"
		Me.TblEntidadF.titulo = "Entidad Fin"
		'
		'TblCuentaPCGA
		'
		Me.TblCuentaPCGA._EsConsulta = False
		Me.TblCuentaPCGA._EsGrid = False
		Me.TblCuentaPCGA._EsPersonaliza = False
		Me.TblCuentaPCGA._EsTactil = False
		Me.TblCuentaPCGA.BackColor = System.Drawing.Color.Transparent
		Me.TblCuentaPCGA.CampoClave1 = Nothing
		Me.TblCuentaPCGA.CampoDes = Nothing
		Me.TblCuentaPCGA.Location = New System.Drawing.Point(6, 35)
		Me.TblCuentaPCGA.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCuentaPCGA.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCuentaPCGA.Name = "TblCuentaPCGA"
		Me.TblCuentaPCGA.P_Edicion = 1
		Me.TblCuentaPCGA.P_STT = Nothing
		Me.TblCuentaPCGA.P_Tooltip = Nothing
		Me.TblCuentaPCGA.PReadOnly = False
		Me.TblCuentaPCGA.Size = New System.Drawing.Size(313, 20)
		Me.TblCuentaPCGA.TabIndex = 3
		Me.TblCuentaPCGA.Tabla = "TblPlanContablePCGA"
		Me.TblCuentaPCGA.titulo = "Cta PCGA"
		'
		'TxtConsecutivo
		'
		Me.TxtConsecutivo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtConsecutivo.EnterMoveNextControl = True
		Me.TxtConsecutivo.Location = New System.Drawing.Point(78, 14)
		Me.TxtConsecutivo.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtConsecutivo.Name = "TxtConsecutivo"
		Me.TxtConsecutivo.P_Defecto = CType(0, Byte)
		Me.TxtConsecutivo.P_Edicion = 1
		Me.TxtConsecutivo.P_HgiNavegar = Me.HgiNavegar1
		Me.TxtConsecutivo.P_Muestra = False
		Me.TxtConsecutivo.P_Tabla = ""
		Me.TxtConsecutivo.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtConsecutivo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtConsecutivo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtConsecutivo.Properties.Appearance.Options.UseBackColor = True
		Me.TxtConsecutivo.Properties.Appearance.Options.UseFont = True
		Me.TxtConsecutivo.Properties.Appearance.Options.UseForeColor = True
		Me.TxtConsecutivo.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtConsecutivo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtConsecutivo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtConsecutivo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtConsecutivo.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtConsecutivo.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtConsecutivo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtConsecutivo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtConsecutivo.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtConsecutivo.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtConsecutivo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtConsecutivo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtConsecutivo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtConsecutivo.Properties.ValidateOnEnterKey = True
		Me.TxtConsecutivo.Size = New System.Drawing.Size(56, 20)
		Me.TxtConsecutivo.TabIndex = 1
		Me.TxtConsecutivo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'TxtNroCuenta
		'
		Me.TxtNroCuenta.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtNroCuenta.EnterMoveNextControl = True
		Me.TxtNroCuenta.Location = New System.Drawing.Point(78, 77)
		Me.TxtNroCuenta.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtNroCuenta.Name = "TxtNroCuenta"
		Me.TxtNroCuenta.P_Defecto = CType(0, Byte)
		Me.TxtNroCuenta.P_Edicion = 1
		Me.TxtNroCuenta.P_HgiNavegar = Me.HgiNavegar1
		Me.TxtNroCuenta.P_Muestra = False
		Me.TxtNroCuenta.P_Tabla = ""
		Me.TxtNroCuenta.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtNroCuenta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtNroCuenta.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtNroCuenta.Properties.Appearance.Options.UseBackColor = True
		Me.TxtNroCuenta.Properties.Appearance.Options.UseFont = True
		Me.TxtNroCuenta.Properties.Appearance.Options.UseForeColor = True
		Me.TxtNroCuenta.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtNroCuenta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtNroCuenta.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtNroCuenta.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtNroCuenta.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtNroCuenta.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtNroCuenta.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtNroCuenta.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtNroCuenta.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtNroCuenta.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtNroCuenta.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtNroCuenta.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtNroCuenta.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtNroCuenta.Properties.ValidateOnEnterKey = True
		Me.TxtNroCuenta.Size = New System.Drawing.Size(126, 20)
		Me.TxtNroCuenta.TabIndex = 5
		Me.TxtNroCuenta.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Saldos
		'
		Me.Saldos.Controls.Add(Me.DgrSaldos)
		Me.Saldos.Name = "Saldos"
		Me.Saldos.Size = New System.Drawing.Size(463, 188)
		Me.Saldos.Tag = -1
		Me.Saldos.Text = "Saldos"
		'
		'DgrSaldos
		'
		Me.DgrSaldos.Adicionar = True
		Me.DgrSaldos.AutoGuardar = False
		Me.DgrSaldos.CamposAnt = True
		Me.DgrSaldos.Defecto = True
		Me.DgrSaldos.Dock = System.Windows.Forms.DockStyle.Fill
		Me.DgrSaldos.EmbeddedNavigator.Text = "Barra de desplazamiento"
		Me.DgrSaldos.Location = New System.Drawing.Point(0, 0)
		Me.DgrSaldos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrSaldos.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrSaldos.MuestraGrupo = False
		Me.DgrSaldos.MuestraTitulo = False
		Me.DgrSaldos.Name = "DgrSaldos"
		Me.DgrSaldos.P_Edicion = 1
		Me.DgrSaldos.Size = New System.Drawing.Size(463, 188)
		Me.DgrSaldos.SoloLectura = False
		Me.DgrSaldos.SoloLecturaW = False
		Me.DgrSaldos.TabIndex = 0
		Me.DgrSaldos.TeclaMaestro = False
		Me.DgrSaldos.Titulo = Nothing
		Me.DgrSaldos.ValidaCeros = True
		'
		'Pasarela
		'
		Me.Pasarela.Controls.Add(Me.AlphaGradientPanel2)
		Me.Pasarela.Name = "Pasarela"
		Me.Pasarela.Size = New System.Drawing.Size(463, 188)
		Me.Pasarela.Tag = -1
		Me.Pasarela.Text = "Pasarela"
		'
		'AlphaGradientPanel2
		'
		Me.AlphaGradientPanel2.BackColor = System.Drawing.Color.Transparent
		Me.AlphaGradientPanel2.Border = True
		Me.AlphaGradientPanel2.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.AlphaGradientPanel2.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.AlphaGradientPanel2.Controls.Add(Me.txtDescripcion)
		Me.AlphaGradientPanel2.Controls.Add(Me.Label1)
		Me.AlphaGradientPanel2.Controls.Add(Me.CboComercioIdPasarela)
		Me.AlphaGradientPanel2.Controls.Add(Me.Label11)
		Me.AlphaGradientPanel2.Controls.Add(Me.TxtConfiguracionPasarela)
		Me.AlphaGradientPanel2.Controls.Add(Me.lblClave)
		Me.AlphaGradientPanel2.CornerRadius = 20
		Me.AlphaGradientPanel2.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
			Or Dna2.Forms.Corner.BottomLeft) _
			Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
		Me.AlphaGradientPanel2.Dock = System.Windows.Forms.DockStyle.Fill
		Me.AlphaGradientPanel2.Gradient = True
		Me.AlphaGradientPanel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.AlphaGradientPanel2.GradientOffset = 1.0!
		Me.AlphaGradientPanel2.GradientSize = New System.Drawing.Size(0, 0)
		Me.AlphaGradientPanel2.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.AlphaGradientPanel2.Grayscale = False
		Me.AlphaGradientPanel2.Image = Nothing
		Me.AlphaGradientPanel2.ImageAlpha = 75
		Me.AlphaGradientPanel2.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.AlphaGradientPanel2.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.AlphaGradientPanel2.ImageSize = New System.Drawing.Size(48, 48)
		Me.AlphaGradientPanel2.Location = New System.Drawing.Point(0, 0)
		Me.AlphaGradientPanel2.Name = "AlphaGradientPanel2"
		Me.AlphaGradientPanel2.Rounded = True
		Me.AlphaGradientPanel2.Size = New System.Drawing.Size(463, 188)
		Me.AlphaGradientPanel2.TabIndex = 1
		'
		'txtDescripcion
		'
		Me.txtDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.txtDescripcion.EnterMoveNextControl = True
		Me.txtDescripcion.Location = New System.Drawing.Point(102, 58)
		Me.txtDescripcion.MinimumSize = New System.Drawing.Size(0, 20)
		Me.txtDescripcion.Name = "txtDescripcion"
		Me.txtDescripcion.P_Defecto = CType(0, Byte)
		Me.txtDescripcion.P_Edicion = 1
		Me.txtDescripcion.P_HgiNavegar = Nothing
		Me.txtDescripcion.P_Muestra = False
		Me.txtDescripcion.P_Tabla = ""
		Me.txtDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.txtDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.txtDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.txtDescripcion.Properties.Appearance.Options.UseBackColor = True
		Me.txtDescripcion.Properties.Appearance.Options.UseFont = True
		Me.txtDescripcion.Properties.Appearance.Options.UseForeColor = True
		Me.txtDescripcion.Properties.Appearance.Options.UseTextOptions = True
		Me.txtDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtDescripcion.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.txtDescripcion.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.txtDescripcion.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.txtDescripcion.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.txtDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.txtDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.txtDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.txtDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.txtDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.txtDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.txtDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.txtDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.txtDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.txtDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.txtDescripcion.Size = New System.Drawing.Size(257, 20)
		Me.txtDescripcion.TabIndex = 146
		Me.txtDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Label1
		'
		Me.Label1.AutoSize = True
		Me.Label1.BackColor = System.Drawing.Color.Transparent
		Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1.Location = New System.Drawing.Point(8, 62)
		Me.Label1.Name = "Label1"
		Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label1.Size = New System.Drawing.Size(61, 13)
		Me.Label1.TabIndex = 147
		Me.Label1.Text = "Descripción"
		'
		'CboComercioIdPasarela
		'
		Me.CboComercioIdPasarela.EnterMoveNextControl = True
		Me.CboComercioIdPasarela.Location = New System.Drawing.Point(102, 37)
		Me.CboComercioIdPasarela.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboComercioIdPasarela.Name = "CboComercioIdPasarela"
		Me.CboComercioIdPasarela.P_Defecto = CType(0, Byte)
		Me.CboComercioIdPasarela.P_Edicion = 1
		Me.CboComercioIdPasarela.P_HgiNavegar = Nothing
		Me.CboComercioIdPasarela.P_OcultarColumna0 = True
		Me.CboComercioIdPasarela.P_OcultarColumna2 = True
		Me.CboComercioIdPasarela.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboComercioIdPasarela.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboComercioIdPasarela.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboComercioIdPasarela.Properties.Appearance.Options.UseBackColor = True
		Me.CboComercioIdPasarela.Properties.Appearance.Options.UseFont = True
		Me.CboComercioIdPasarela.Properties.Appearance.Options.UseForeColor = True
		Me.CboComercioIdPasarela.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboComercioIdPasarela.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboComercioIdPasarela.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboComercioIdPasarela.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CboComercioIdPasarela.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboComercioIdPasarela.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboComercioIdPasarela.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboComercioIdPasarela.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CboComercioIdPasarela.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.CboComercioIdPasarela.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboComercioIdPasarela.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboComercioIdPasarela.Size = New System.Drawing.Size(325, 20)
		Me.CboComercioIdPasarela.TabIndex = 145
		'
		'Label11
		'
		Me.Label11.BackColor = System.Drawing.Color.Transparent
		Me.Label11.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label11.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label11.Location = New System.Drawing.Point(8, 39)
		Me.Label11.Name = "Label11"
		Me.Label11.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label11.Size = New System.Drawing.Size(65, 17)
		Me.Label11.TabIndex = 144
		Me.Label11.Text = "Pasarelas"
		'
		'TxtConfiguracionPasarela
		'
		Me.TxtConfiguracionPasarela.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtConfiguracionPasarela.EnterMoveNextControl = True
		Me.TxtConfiguracionPasarela.Location = New System.Drawing.Point(102, 79)
		Me.TxtConfiguracionPasarela.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtConfiguracionPasarela.Name = "TxtConfiguracionPasarela"
		Me.TxtConfiguracionPasarela.P_Defecto = CType(0, Byte)
		Me.TxtConfiguracionPasarela.P_Edicion = 1
		Me.TxtConfiguracionPasarela.P_HgiNavegar = Nothing
		Me.TxtConfiguracionPasarela.P_Muestra = False
		Me.TxtConfiguracionPasarela.P_Tabla = ""
		Me.TxtConfiguracionPasarela.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtConfiguracionPasarela.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtConfiguracionPasarela.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtConfiguracionPasarela.Properties.Appearance.Options.UseBackColor = True
		Me.TxtConfiguracionPasarela.Properties.Appearance.Options.UseFont = True
		Me.TxtConfiguracionPasarela.Properties.Appearance.Options.UseForeColor = True
		Me.TxtConfiguracionPasarela.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtConfiguracionPasarela.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtConfiguracionPasarela.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtConfiguracionPasarela.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtConfiguracionPasarela.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtConfiguracionPasarela.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtConfiguracionPasarela.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtConfiguracionPasarela.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtConfiguracionPasarela.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtConfiguracionPasarela.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtConfiguracionPasarela.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtConfiguracionPasarela.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtConfiguracionPasarela.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtConfiguracionPasarela.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtConfiguracionPasarela.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtConfiguracionPasarela.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtConfiguracionPasarela.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtConfiguracionPasarela.Size = New System.Drawing.Size(257, 20)
		Me.TxtConfiguracionPasarela.TabIndex = 147
		Me.TxtConfiguracionPasarela.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'lblClave
		'
		Me.lblClave.AutoSize = True
		Me.lblClave.BackColor = System.Drawing.Color.Transparent
		Me.lblClave.Cursor = System.Windows.Forms.Cursors.Default
		Me.lblClave.ForeColor = System.Drawing.SystemColors.ControlText
		Me.lblClave.Location = New System.Drawing.Point(8, 81)
		Me.lblClave.Name = "lblClave"
		Me.lblClave.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.lblClave.Size = New System.Drawing.Size(87, 13)
		Me.lblClave.TabIndex = 141
		Me.lblClave.Text = "ID Configuración"
		'
		'Detalle
		'
		Me.Detalle.Controls.Add(Me.HgiGrid1)
		Me.Detalle.Name = "Detalle"
		Me.Detalle.Size = New System.Drawing.Size(583, 274)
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
		Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemLookUpEdit1, Me.RepositoryItemSpinEdit1, Me.RepositoryItemLookUpEdit2})
		Me.HgiGrid1.Size = New System.Drawing.Size(583, 274)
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
		'RepositoryItemLookUpEdit2
		'
		Me.RepositoryItemLookUpEdit2.AutoHeight = False
		Me.RepositoryItemLookUpEdit2.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.RepositoryItemLookUpEdit2.Name = "RepositoryItemLookUpEdit2"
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
		Me.PanelTitulo.Size = New System.Drawing.Size(603, 35)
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
		'FrmBancos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(621, 401)
		Me.Controls.Add(Me.HgiNavegar1)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.XtraTabControl1)
		Me.Cursor = System.Windows.Forms.Cursors.Default
		Me.HelpButton = True
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MinimumSize = New System.Drawing.Size(16, 248)
		Me.Name = "FrmBancos"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
		Me.Tag = "ABancos"
		Me.Text = "Titulo"
		CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.XtraTabControl1.ResumeLayout(False)
		Me.Registro.ResumeLayout(False)
		Me.AlphaGradientPanel1.ResumeLayout(False)
		Me.AlphaGradientPanel1.PerformLayout()
		CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiText2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.HgiTab1.ResumeLayout(False)
		Me.Datos.ResumeLayout(False)
		Me.PanelPpal.ResumeLayout(False)
		Me.PanelPpal.PerformLayout()
		CType(Me.TxtId.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtOficina.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RgrRed.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkAutoincremento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CbmTipoCuenta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboFormatoConsignacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtConsecutivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtNroCuenta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Saldos.ResumeLayout(False)
		CType(Me.DgrSaldos, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Pasarela.ResumeLayout(False)
		Me.AlphaGradientPanel2.ResumeLayout(False)
		Me.AlphaGradientPanel2.PerformLayout()
		CType(Me.txtDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboComercioIdPasarela.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtConfiguracionPasarela.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Detalle.ResumeLayout(False)
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RepositoryItemSpinEdit1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RepositoryItemLookUpEdit2, System.ComponentModel.ISupportInitialize).EndInit()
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
	Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
	Friend WithEvents RepositoryItemLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Friend WithEvents RepositoryItemSpinEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
	Friend WithEvents RepositoryItemLookUpEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Public WithEvents HgiText1 As FworkHgi.HgiText
	Friend WithEvents HgiTab1 As FworkHgi.HgiTab
	Friend WithEvents Datos As DevExpress.XtraTab.XtraTabPage
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents CbmTipoCuenta As FworkHgi.HgiComboMultiple
	Friend WithEvents CboFormatoConsignacion As FworkHgi.HgiComboMultiple
	Friend WithEvents TblEntidadF As FworkHgi.HgiComboTabla
	Friend WithEvents TblCuentaPCGA As FworkHgi.HgiComboTabla
	Friend WithEvents TxtConsecutivo As FworkHgi.HgiText
	Friend WithEvents TxtNroCuenta As FworkHgi.HgiText
	Friend WithEvents Saldos As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents DgrSaldos As FworkHgi.HgiGrid
	Friend WithEvents HgiText2 As FworkHgi.HgiText
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Friend WithEvents ChkAutoincremento As FworkHgi.HgiCheck
	Public WithEvents Label26 As System.Windows.Forms.Label
	Friend WithEvents RgrRed As DevExpress.XtraEditors.RadioGroup
	Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
	Friend WithEvents LblId As FworkHgi.HgiLabel
	Friend WithEvents TxtId As FworkHgi.HgiText
	Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
	Friend WithEvents TxtOficina As FworkHgi.HgiText
	Friend WithEvents TblCuentaNIIF As FworkHgi.HgiComboTabla
	Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
	Friend WithEvents Pasarela As DevExpress.XtraTab.XtraTabPage
	Public WithEvents AlphaGradientPanel2 As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents CboComercioIdPasarela As FworkHgi.HgiComboMultiple
	Public WithEvents Label11 As System.Windows.Forms.Label
	Friend WithEvents TxtConfiguracionPasarela As FworkHgi.HgiText
	Public WithEvents lblClave As System.Windows.Forms.Label
	Friend WithEvents txtDescripcion As HgiText
	Public WithEvents Label1 As Label
#End Region
End Class