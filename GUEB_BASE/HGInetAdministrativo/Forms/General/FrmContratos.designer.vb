<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmContratos
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmContratos))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.XtraTabControl1 = New FworkHgi.HgiTab()
		Me.Registro = New DevExpress.XtraTab.XtraTabPage()
		Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
		Me.CboListaPrecios = New FworkHgi.HgiComboMultiple()
		Me.TblVendedorExterno = New FworkHgi.HgiComboTabla()
		Me.TblVendedor = New FworkHgi.HgiComboTabla()
		Me.HgiTextPorcentaje = New FworkHgi.HgiText()
		Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
		Me.HgiComboTablaReferencia = New FworkHgi.HgiComboTabla()
		Me.HgiTextObservaciones = New FworkHgi.HgiText()
		Me.TblProductoPpal = New FworkHgi.HgiComboTabla()
		Me.HgiFechaTermina = New FworkHgi.HgiFecha()
		Me.HgiFechaInicia = New FworkHgi.HgiFecha()
		Me.Label6 = New System.Windows.Forms.Label()
		Me.ChkRenovacion = New FworkHgi.HgiCheck()
		Me.Label10 = New System.Windows.Forms.Label()
		Me.Label9 = New System.Windows.Forms.Label()
		Me.HgiTextMeses = New FworkHgi.HgiText()
		Me.Label8 = New System.Windows.Forms.Label()
		Me.HgiTextCantidad = New FworkHgi.HgiText()
		Me.Label7 = New System.Windows.Forms.Label()
		Me.HgiTextDocumento = New FworkHgi.HgiText()
		Me.Label5 = New System.Windows.Forms.Label()
		Me.Label4 = New System.Windows.Forms.Label()
		Me.Label3 = New System.Windows.Forms.Label()
		Me.HgiTextCodigo = New FworkHgi.HgiText()
		Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
		Me.HgiGrid1 = New FworkHgi.HgiGrid()
		Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
		Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
		Me.PanelFiltro = New System.Windows.Forms.Panel()
		Me.Tercero = New FworkHgi.HgiComboTabla()
		Me.ChkVigentes = New FworkHgi.HgiCheck()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.PanelTitulo.SuspendLayout()
		CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.XtraTabControl1.SuspendLayout()
		Me.Registro.SuspendLayout()
		Me.AlphaGradientPanel1.SuspendLayout()
		CType(Me.CboListaPrecios.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiTextPorcentaje.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiTextObservaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiFechaTermina.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiFechaTermina.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiFechaInicia.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiFechaInicia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkRenovacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiTextMeses.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiTextCantidad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiTextDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiTextCodigo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Detalle.SuspendLayout()
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelFiltro.SuspendLayout()
		CType(Me.ChkVigentes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 4)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(531, 36)
		Me.PanelTitulo.TabIndex = 0
		'
		'XtraTabControl1
		'
		Me.XtraTabControl1.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.XtraTabControl1.Appearance.Options.UseBackColor = True
		Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
		Me.XtraTabControl1.Location = New System.Drawing.Point(16, 76)
		Me.XtraTabControl1.Name = "XtraTabControl1"
		Me.XtraTabControl1.SelectedTabPage = Me.Registro
		Me.XtraTabControl1.Size = New System.Drawing.Size(521, 247)
		Me.XtraTabControl1.TabIndex = 12
		Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
		Me.XtraTabControl1.TabStop = False
		'
		'Registro
		'
		Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
		Me.Registro.Appearance.PageClient.Options.UseBackColor = True
		Me.Registro.Controls.Add(Me.AlphaGradientPanel1)
		Me.Registro.Name = "Registro"
		Me.Registro.Size = New System.Drawing.Size(492, 241)
		Me.Registro.Tag = -1
		Me.Registro.Text = "Registro"
		'
		'AlphaGradientPanel1
		'
		Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
		Me.AlphaGradientPanel1.Border = True
		Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.AlphaGradientPanel1.Controls.Add(Me.Label1)
		Me.AlphaGradientPanel1.Controls.Add(Me.CboListaPrecios)
		Me.AlphaGradientPanel1.Controls.Add(Me.TblVendedorExterno)
		Me.AlphaGradientPanel1.Controls.Add(Me.TblVendedor)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiTextPorcentaje)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiComboTablaReferencia)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiTextObservaciones)
		Me.AlphaGradientPanel1.Controls.Add(Me.TblProductoPpal)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiFechaTermina)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiFechaInicia)
		Me.AlphaGradientPanel1.Controls.Add(Me.Label6)
		Me.AlphaGradientPanel1.Controls.Add(Me.ChkRenovacion)
		Me.AlphaGradientPanel1.Controls.Add(Me.Label10)
		Me.AlphaGradientPanel1.Controls.Add(Me.Label9)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiTextMeses)
		Me.AlphaGradientPanel1.Controls.Add(Me.Label8)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiTextCantidad)
		Me.AlphaGradientPanel1.Controls.Add(Me.Label7)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiTextDocumento)
		Me.AlphaGradientPanel1.Controls.Add(Me.Label5)
		Me.AlphaGradientPanel1.Controls.Add(Me.Label4)
		Me.AlphaGradientPanel1.Controls.Add(Me.Label3)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiTextCodigo)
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
		Me.AlphaGradientPanel1.Size = New System.Drawing.Size(492, 241)
		Me.AlphaGradientPanel1.TabIndex = 0
		'
		'CboListaPrecios
		'
		Me.CboListaPrecios.EnterMoveNextControl = True
		Me.CboListaPrecios.Location = New System.Drawing.Point(319, 139)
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
		Me.CboListaPrecios.Size = New System.Drawing.Size(102, 20)
		Me.CboListaPrecios.TabIndex = 90
		'
		'TblVendedorExterno
		'
		Me.TblVendedorExterno._EsConsulta = False
		Me.TblVendedorExterno._EsGrid = False
		Me.TblVendedorExterno._EsPersonaliza = False
		Me.TblVendedorExterno._EsTactil = False
		Me.TblVendedorExterno.BackColor = System.Drawing.Color.Transparent
		Me.TblVendedorExterno.CampoClave1 = Nothing
		Me.TblVendedorExterno.CampoDes = Nothing
		Me.TblVendedorExterno.Location = New System.Drawing.Point(11, 95)
		Me.TblVendedorExterno.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblVendedorExterno.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblVendedorExterno.Name = "TblVendedorExterno"
		Me.TblVendedorExterno.P_Edicion = 1
		Me.TblVendedorExterno.P_STT = Nothing
		Me.TblVendedorExterno.P_Tooltip = Nothing
		Me.TblVendedorExterno.PReadOnly = False
		Me.TblVendedorExterno.Size = New System.Drawing.Size(324, 20)
		Me.TblVendedorExterno.TabIndex = 7
		Me.TblVendedorExterno.Tabla = "TblTerceros"
		Me.TblVendedorExterno.titulo = "Ven Externo"
		'
		'TblVendedor
		'
		Me.TblVendedor._EsConsulta = False
		Me.TblVendedor._EsGrid = False
		Me.TblVendedor._EsPersonaliza = False
		Me.TblVendedor._EsTactil = False
		Me.TblVendedor.BackColor = System.Drawing.Color.Transparent
		Me.TblVendedor.CampoClave1 = Nothing
		Me.TblVendedor.CampoDes = Nothing
		Me.TblVendedor.Location = New System.Drawing.Point(11, 73)
		Me.TblVendedor.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblVendedor.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblVendedor.Name = "TblVendedor"
		Me.TblVendedor.P_Edicion = 1
		Me.TblVendedor.P_STT = Nothing
		Me.TblVendedor.P_Tooltip = Nothing
		Me.TblVendedor.PReadOnly = False
		Me.TblVendedor.Size = New System.Drawing.Size(362, 22)
		Me.TblVendedor.TabIndex = 6
		Me.TblVendedor.Tabla = "TblVendedores"
		Me.TblVendedor.titulo = "&Vendedor"
		'
		'HgiTextPorcentaje
		'
		Me.HgiTextPorcentaje.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextPorcentaje.EnterMoveNextControl = True
		Me.HgiTextPorcentaje.Location = New System.Drawing.Point(83, 139)
		Me.HgiTextPorcentaje.Name = "HgiTextPorcentaje"
		Me.HgiTextPorcentaje.P_Defecto = CType(0, Byte)
		Me.HgiTextPorcentaje.P_Edicion = 1
		Me.HgiTextPorcentaje.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiTextPorcentaje.P_Muestra = False
		Me.HgiTextPorcentaje.P_Tabla = ""
		Me.HgiTextPorcentaje.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiTextPorcentaje.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextPorcentaje.Properties.Appearance.Options.UseBackColor = True
		Me.HgiTextPorcentaje.Properties.Appearance.Options.UseForeColor = True
		Me.HgiTextPorcentaje.Properties.Appearance.Options.UseTextOptions = True
		Me.HgiTextPorcentaje.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextPorcentaje.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextPorcentaje.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextPorcentaje.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiTextPorcentaje.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiTextPorcentaje.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiTextPorcentaje.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextPorcentaje.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiTextPorcentaje.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiTextPorcentaje.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.HgiTextPorcentaje.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextPorcentaje.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextPorcentaje.Properties.Mask.EditMask = "p4"
		Me.HgiTextPorcentaje.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.HgiTextPorcentaje.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.HgiTextPorcentaje.Properties.ValidateOnEnterKey = True
		Me.HgiTextPorcentaje.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.HgiTextPorcentaje.Size = New System.Drawing.Size(66, 20)
		Me.HgiTextPorcentaje.TabIndex = 9
		Me.HgiTextPorcentaje.TipoDato = FworkHgi.HgiText.TipoDatos.Libre
		'
		'HgiNavegar1
		'
		Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
		Me.HgiNavegar1.Location = New System.Drawing.Point(16, 322)
		Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(480, 60)
		Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(480, 39)
		Me.HgiNavegar1.Name = "HgiNavegar1"
		Me.HgiNavegar1.Size = New System.Drawing.Size(480, 60)
		Me.HgiNavegar1.TabIndex = 2
		'
		'HgiComboTablaReferencia
		'
		Me.HgiComboTablaReferencia._EsConsulta = False
		Me.HgiComboTablaReferencia._EsGrid = False
		Me.HgiComboTablaReferencia._EsPersonaliza = False
		Me.HgiComboTablaReferencia._EsTactil = False
		Me.HgiComboTablaReferencia.BackColor = System.Drawing.Color.Transparent
		Me.HgiComboTablaReferencia.CampoClave1 = Nothing
		Me.HgiComboTablaReferencia.CampoDes = Nothing
		Me.HgiComboTablaReferencia.Location = New System.Drawing.Point(11, 29)
		Me.HgiComboTablaReferencia.MaximumSize = New System.Drawing.Size(500, 20)
		Me.HgiComboTablaReferencia.MinimumSize = New System.Drawing.Size(150, 20)
		Me.HgiComboTablaReferencia.Name = "HgiComboTablaReferencia"
		Me.HgiComboTablaReferencia.P_Edicion = 1
		Me.HgiComboTablaReferencia.P_STT = Nothing
		Me.HgiComboTablaReferencia.P_Tooltip = Nothing
		Me.HgiComboTablaReferencia.PReadOnly = False
		Me.HgiComboTablaReferencia.Size = New System.Drawing.Size(398, 20)
		Me.HgiComboTablaReferencia.TabIndex = 4
		Me.HgiComboTablaReferencia.Tabla = "TblReferencias"
		Me.HgiComboTablaReferencia.titulo = "&Referencia"
		'
		'HgiTextObservaciones
		'
		Me.HgiTextObservaciones.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextObservaciones.EnterMoveNextControl = True
		Me.HgiTextObservaciones.Location = New System.Drawing.Point(83, 205)
		Me.HgiTextObservaciones.Name = "HgiTextObservaciones"
		Me.HgiTextObservaciones.P_Defecto = CType(0, Byte)
		Me.HgiTextObservaciones.P_Edicion = 1
		Me.HgiTextObservaciones.P_HgiNavegar = Nothing
		Me.HgiTextObservaciones.P_Muestra = True
		Me.HgiTextObservaciones.P_Tabla = ""
		Me.HgiTextObservaciones.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiTextObservaciones.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextObservaciones.Properties.Appearance.Options.UseBackColor = True
		Me.HgiTextObservaciones.Properties.Appearance.Options.UseForeColor = True
		Me.HgiTextObservaciones.Properties.Appearance.Options.UseTextOptions = True
		Me.HgiTextObservaciones.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextObservaciones.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextObservaciones.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextObservaciones.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiTextObservaciones.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiTextObservaciones.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiTextObservaciones.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextObservaciones.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiTextObservaciones.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiTextObservaciones.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.HgiTextObservaciones.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextObservaciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextObservaciones.Properties.MaxLength = 50
		Me.HgiTextObservaciones.Properties.ValidateOnEnterKey = True
		Me.HgiTextObservaciones.Size = New System.Drawing.Size(325, 20)
		Me.HgiTextObservaciones.TabIndex = 16
		Me.HgiTextObservaciones.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'TblProductoPpal
		'
		Me.TblProductoPpal._EsConsulta = False
		Me.TblProductoPpal._EsGrid = False
		Me.TblProductoPpal._EsPersonaliza = False
		Me.TblProductoPpal._EsTactil = False
		Me.TblProductoPpal.BackColor = System.Drawing.Color.Transparent
		Me.TblProductoPpal.CampoClave1 = Nothing
		Me.TblProductoPpal.CampoDes = Nothing
		Me.TblProductoPpal.Location = New System.Drawing.Point(11, 51)
		Me.TblProductoPpal.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblProductoPpal.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblProductoPpal.Name = "TblProductoPpal"
		Me.TblProductoPpal.P_Edicion = 1
		Me.TblProductoPpal.P_STT = Nothing
		Me.TblProductoPpal.P_Tooltip = Nothing
		Me.TblProductoPpal.PReadOnly = False
		Me.TblProductoPpal.Size = New System.Drawing.Size(398, 20)
		Me.TblProductoPpal.TabIndex = 5
		Me.TblProductoPpal.Tabla = "TblProductos"
		Me.TblProductoPpal.titulo = "&Producto"
		'
		'HgiFechaTermina
		'
		Me.HgiFechaTermina.EditValue = Nothing
		Me.HgiFechaTermina.EnterMoveNextControl = True
		Me.HgiFechaTermina.Location = New System.Drawing.Point(319, 183)
		Me.HgiFechaTermina.MinimumSize = New System.Drawing.Size(75, 20)
		Me.HgiFechaTermina.Name = "HgiFechaTermina"
		Me.HgiFechaTermina.P_Defecto = CType(1, Byte)
		Me.HgiFechaTermina.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiFechaTermina.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
		Me.HgiFechaTermina.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiFechaTermina.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiFechaTermina.Properties.Appearance.Options.UseBackColor = True
		Me.HgiFechaTermina.Properties.Appearance.Options.UseFont = True
		Me.HgiFechaTermina.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.HgiFechaTermina.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.HgiFechaTermina.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiFechaTermina.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiFechaTermina.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.HgiFechaTermina.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiFechaTermina.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiFechaTermina.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.HgiFechaTermina.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.HgiFechaTermina.Properties.NullValuePrompt = "Null"
		Me.HgiFechaTermina.Size = New System.Drawing.Size(102, 20)
		Me.HgiFechaTermina.TabIndex = 12
		'
		'HgiFechaInicia
		'
		Me.HgiFechaInicia.EditValue = Nothing
		Me.HgiFechaInicia.EnterMoveNextControl = True
		Me.HgiFechaInicia.Location = New System.Drawing.Point(83, 183)
		Me.HgiFechaInicia.MinimumSize = New System.Drawing.Size(75, 20)
		Me.HgiFechaInicia.Name = "HgiFechaInicia"
		Me.HgiFechaInicia.P_Defecto = CType(1, Byte)
		Me.HgiFechaInicia.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiFechaInicia.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
		Me.HgiFechaInicia.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiFechaInicia.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiFechaInicia.Properties.Appearance.Options.UseBackColor = True
		Me.HgiFechaInicia.Properties.Appearance.Options.UseFont = True
		Me.HgiFechaInicia.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.HgiFechaInicia.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.HgiFechaInicia.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiFechaInicia.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiFechaInicia.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.HgiFechaInicia.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiFechaInicia.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiFechaInicia.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.HgiFechaInicia.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.HgiFechaInicia.Properties.NullValuePrompt = "Null"
		Me.HgiFechaInicia.Size = New System.Drawing.Size(91, 20)
		Me.HgiFechaInicia.TabIndex = 11
		'
		'Label6
		'
		Me.Label6.BackColor = System.Drawing.Color.Transparent
		Me.Label6.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label6.Location = New System.Drawing.Point(9, 11)
		Me.Label6.Name = "Label6"
		Me.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label6.Size = New System.Drawing.Size(65, 16)
		Me.Label6.TabIndex = 0
		Me.Label6.Text = "&Cod Lic"
		'
		'ChkRenovacion
		'
		Me.ChkRenovacion.DeshabilitaM = True
		Me.ChkRenovacion.Location = New System.Drawing.Point(244, 160)
		Me.ChkRenovacion.Name = "ChkRenovacion"
		Me.ChkRenovacion.P_Edicion = 1
		Me.ChkRenovacion.Properties.Caption = "&Renovacion"
		Me.ChkRenovacion.Size = New System.Drawing.Size(83, 19)
		ToolTipTitleItem1.Text = "Vendedor en Detalle"
		ToolTipItem1.LeftIndent = 6
		ToolTipItem1.Text = "Indica si los productos que pertenecen a la linea piden vendedor en el detalle de" &
	" los documentos"
		SuperToolTip1.Items.Add(ToolTipTitleItem1)
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.ChkRenovacion.SuperTip = SuperToolTip1
		Me.ChkRenovacion.TabIndex = 19
		'
		'Label10
		'
		Me.Label10.BackColor = System.Drawing.Color.Transparent
		Me.Label10.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label10.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label10.Location = New System.Drawing.Point(8, 208)
		Me.Label10.Name = "Label10"
		Me.Label10.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label10.Size = New System.Drawing.Size(78, 20)
		Me.Label10.TabIndex = 15
		Me.Label10.Text = "&Observaciones"
		'
		'Label9
		'
		Me.Label9.BackColor = System.Drawing.Color.Transparent
		Me.Label9.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label9.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label9.Location = New System.Drawing.Point(9, 144)
		Me.Label9.Name = "Label9"
		Me.Label9.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label9.Size = New System.Drawing.Size(65, 20)
		Me.Label9.TabIndex = 9
		Me.Label9.Text = "&Porcentaje"
		'
		'HgiTextMeses
		'
		Me.HgiTextMeses.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextMeses.EnterMoveNextControl = True
		Me.HgiTextMeses.Location = New System.Drawing.Point(83, 161)
		Me.HgiTextMeses.Name = "HgiTextMeses"
		Me.HgiTextMeses.P_Defecto = CType(0, Byte)
		Me.HgiTextMeses.P_Edicion = 1
		Me.HgiTextMeses.P_HgiNavegar = Nothing
		Me.HgiTextMeses.P_Muestra = True
		Me.HgiTextMeses.P_Tabla = ""
		Me.HgiTextMeses.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiTextMeses.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextMeses.Properties.Appearance.Options.UseBackColor = True
		Me.HgiTextMeses.Properties.Appearance.Options.UseForeColor = True
		Me.HgiTextMeses.Properties.Appearance.Options.UseTextOptions = True
		Me.HgiTextMeses.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextMeses.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextMeses.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextMeses.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiTextMeses.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiTextMeses.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiTextMeses.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextMeses.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiTextMeses.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiTextMeses.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.HgiTextMeses.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextMeses.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextMeses.Properties.ValidateOnEnterKey = True
		Me.HgiTextMeses.Size = New System.Drawing.Size(91, 20)
		Me.HgiTextMeses.TabIndex = 10
		Me.HgiTextMeses.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Label8
		'
		Me.Label8.BackColor = System.Drawing.Color.Transparent
		Me.Label8.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label8.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label8.Location = New System.Drawing.Point(9, 166)
		Me.Label8.Name = "Label8"
		Me.Label8.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label8.Size = New System.Drawing.Size(65, 20)
		Me.Label8.TabIndex = 11
		Me.Label8.Text = "&Meses"
		'
		'HgiTextCantidad
		'
		Me.HgiTextCantidad.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextCantidad.EnterMoveNextControl = True
		Me.HgiTextCantidad.Location = New System.Drawing.Point(83, 117)
		Me.HgiTextCantidad.Name = "HgiTextCantidad"
		Me.HgiTextCantidad.P_Defecto = CType(0, Byte)
		Me.HgiTextCantidad.P_Edicion = 1
		Me.HgiTextCantidad.P_HgiNavegar = Nothing
		Me.HgiTextCantidad.P_Muestra = True
		Me.HgiTextCantidad.P_Tabla = ""
		Me.HgiTextCantidad.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiTextCantidad.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextCantidad.Properties.Appearance.Options.UseBackColor = True
		Me.HgiTextCantidad.Properties.Appearance.Options.UseForeColor = True
		Me.HgiTextCantidad.Properties.Appearance.Options.UseTextOptions = True
		Me.HgiTextCantidad.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextCantidad.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextCantidad.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextCantidad.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiTextCantidad.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiTextCantidad.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiTextCantidad.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextCantidad.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiTextCantidad.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiTextCantidad.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.HgiTextCantidad.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextCantidad.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextCantidad.Properties.ValidateOnEnterKey = True
		Me.HgiTextCantidad.Size = New System.Drawing.Size(91, 20)
		Me.HgiTextCantidad.TabIndex = 8
		Me.HgiTextCantidad.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Label7
		'
		Me.Label7.BackColor = System.Drawing.Color.Transparent
		Me.Label7.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label7.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label7.Location = New System.Drawing.Point(9, 122)
		Me.Label7.Name = "Label7"
		Me.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label7.Size = New System.Drawing.Size(65, 20)
		Me.Label7.TabIndex = 70
		Me.Label7.Text = "&Cantidad"
		'
		'HgiTextDocumento
		'
		Me.HgiTextDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextDocumento.EnterMoveNextControl = True
		Me.HgiTextDocumento.Location = New System.Drawing.Point(305, 8)
		Me.HgiTextDocumento.Name = "HgiTextDocumento"
		Me.HgiTextDocumento.P_Defecto = CType(0, Byte)
		Me.HgiTextDocumento.P_Edicion = 1
		Me.HgiTextDocumento.P_HgiNavegar = Nothing
		Me.HgiTextDocumento.P_Muestra = True
		Me.HgiTextDocumento.P_Tabla = ""
		Me.HgiTextDocumento.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiTextDocumento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextDocumento.Properties.Appearance.Options.UseBackColor = True
		Me.HgiTextDocumento.Properties.Appearance.Options.UseForeColor = True
		Me.HgiTextDocumento.Properties.Appearance.Options.UseTextOptions = True
		Me.HgiTextDocumento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextDocumento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextDocumento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextDocumento.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiTextDocumento.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiTextDocumento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiTextDocumento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextDocumento.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiTextDocumento.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiTextDocumento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.HgiTextDocumento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextDocumento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextDocumento.Properties.ValidateOnEnterKey = True
		Me.HgiTextDocumento.Size = New System.Drawing.Size(103, 20)
		Me.HgiTextDocumento.TabIndex = 3
		Me.HgiTextDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Label5
		'
		Me.Label5.BackColor = System.Drawing.Color.Transparent
		Me.Label5.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label5.Location = New System.Drawing.Point(244, 11)
		Me.Label5.Name = "Label5"
		Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label5.Size = New System.Drawing.Size(65, 20)
		Me.Label5.TabIndex = 2
		Me.Label5.Text = "&Documento"
		'
		'Label4
		'
		Me.Label4.BackColor = System.Drawing.Color.Transparent
		Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label4.Location = New System.Drawing.Point(244, 183)
		Me.Label4.Name = "Label4"
		Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label4.Size = New System.Drawing.Size(65, 20)
		Me.Label4.TabIndex = 17
		Me.Label4.Text = "&Termina"
		'
		'Label3
		'
		Me.Label3.BackColor = System.Drawing.Color.Transparent
		Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label3.Location = New System.Drawing.Point(9, 188)
		Me.Label3.Name = "Label3"
		Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label3.Size = New System.Drawing.Size(65, 20)
		Me.Label3.TabIndex = 13
		Me.Label3.Text = "&Inicia"
		'
		'HgiTextCodigo
		'
		Me.HgiTextCodigo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextCodigo.EnterMoveNextControl = True
		Me.HgiTextCodigo.Location = New System.Drawing.Point(83, 8)
		Me.HgiTextCodigo.Name = "HgiTextCodigo"
		Me.HgiTextCodigo.P_Defecto = CType(0, Byte)
		Me.HgiTextCodigo.P_Edicion = 1
		Me.HgiTextCodigo.P_HgiNavegar = Nothing
		Me.HgiTextCodigo.P_Muestra = True
		Me.HgiTextCodigo.P_Tabla = "TblMonedas"
		Me.HgiTextCodigo.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiTextCodigo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextCodigo.Properties.Appearance.Options.UseBackColor = True
		Me.HgiTextCodigo.Properties.Appearance.Options.UseForeColor = True
		Me.HgiTextCodigo.Properties.Appearance.Options.UseTextOptions = True
		Me.HgiTextCodigo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextCodigo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextCodigo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextCodigo.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiTextCodigo.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiTextCodigo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiTextCodigo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextCodigo.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiTextCodigo.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiTextCodigo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.HgiTextCodigo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextCodigo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextCodigo.Properties.ValidateOnEnterKey = True
		Me.HgiTextCodigo.Size = New System.Drawing.Size(93, 20)
		Me.HgiTextCodigo.TabIndex = 1
		Me.HgiTextCodigo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Detalle
		'
		Me.Detalle.Controls.Add(Me.HgiGrid1)
		Me.Detalle.Name = "Detalle"
		Me.Detalle.Size = New System.Drawing.Size(492, 241)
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
		Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
		Me.HgiGrid1.MuestraGrupo = False
		Me.HgiGrid1.MuestraTitulo = False
		Me.HgiGrid1.Name = "HgiGrid1"
		Me.HgiGrid1.P_Edicion = 1
		Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
		Me.HgiGrid1.Size = New System.Drawing.Size(492, 241)
		Me.HgiGrid1.SoloLectura = True
		Me.HgiGrid1.SoloLecturaW = True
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
		'PanelFiltro
		'
		Me.PanelFiltro.Controls.Add(Me.Tercero)
		Me.PanelFiltro.Controls.Add(Me.ChkVigentes)
		Me.PanelFiltro.Location = New System.Drawing.Point(5, 35)
		Me.PanelFiltro.Name = "PanelFiltro"
		Me.PanelFiltro.Size = New System.Drawing.Size(532, 40)
		Me.PanelFiltro.TabIndex = 1
		'
		'Tercero
		'
		Me.Tercero._EsConsulta = False
		Me.Tercero._EsGrid = False
		Me.Tercero._EsPersonaliza = False
		Me.Tercero._EsTactil = False
		Me.Tercero.BackColor = System.Drawing.Color.Transparent
		Me.Tercero.CampoClave1 = Nothing
		Me.Tercero.CampoDes = Nothing
		Me.Tercero.Location = New System.Drawing.Point(12, 5)
		Me.Tercero.MaximumSize = New System.Drawing.Size(500, 20)
		Me.Tercero.MinimumSize = New System.Drawing.Size(150, 20)
		Me.Tercero.Name = "Tercero"
		Me.Tercero.P_Edicion = 1
		Me.Tercero.P_STT = Nothing
		Me.Tercero.P_Tooltip = Nothing
		Me.Tercero.PReadOnly = False
		Me.Tercero.Size = New System.Drawing.Size(324, 20)
		Me.Tercero.TabIndex = 0
		Me.Tercero.Tabla = "TblTerceros"
		Me.Tercero.titulo = "Tercero"
		'
		'ChkVigentes
		'
		Me.ChkVigentes.DeshabilitaM = True
		Me.ChkVigentes.Location = New System.Drawing.Point(347, 4)
		Me.ChkVigentes.Name = "ChkVigentes"
		Me.ChkVigentes.P_Edicion = 1
		Me.ChkVigentes.Properties.AutoHeight = False
		Me.ChkVigentes.Properties.AutoWidth = True
		Me.ChkVigentes.Properties.Caption = "Vigentes"
		Me.ChkVigentes.Size = New System.Drawing.Size(63, 19)
		Me.ChkVigentes.TabIndex = 1
		'
		'Label1
		'
		Me.Label1.BackColor = System.Drawing.Color.Transparent
		Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1.Location = New System.Drawing.Point(244, 139)
		Me.Label1.Name = "Label1"
		Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label1.Size = New System.Drawing.Size(69, 20)
		Me.Label1.TabIndex = 91
		Me.Label1.Text = "&Lista Precios"
		'
		'FrmContratos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(549, 380)
		Me.Controls.Add(Me.HgiNavegar1)
		Me.Controls.Add(Me.XtraTabControl1)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelFiltro)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmContratos"
		Me.Text = "Contratos"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.XtraTabControl1.ResumeLayout(False)
		Me.Registro.ResumeLayout(False)
		Me.AlphaGradientPanel1.ResumeLayout(False)
		CType(Me.CboListaPrecios.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiTextPorcentaje.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiTextObservaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiFechaTermina.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiFechaTermina.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiFechaInicia.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiFechaInicia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkRenovacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiTextMeses.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiTextCantidad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiTextDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiTextCodigo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Detalle.ResumeLayout(False)
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelFiltro.ResumeLayout(False)
		Me.PanelFiltro.PerformLayout()
		CType(Me.ChkVigentes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
    Public WithEvents HgiTextCodigo As FworkHgi.HgiText
    Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Public WithEvents Label10 As Label
    Public WithEvents Label9 As Label
    Friend WithEvents HgiTextMeses As FworkHgi.HgiText
    Public WithEvents Label8 As Label
    Friend WithEvents HgiTextCantidad As FworkHgi.HgiText
    Public WithEvents Label7 As Label
    Public WithEvents Label5 As Label
    Public WithEvents Label4 As Label
    Public WithEvents Label3 As Label
    Friend WithEvents ChkRenovacion As FworkHgi.HgiCheck
    Public WithEvents Label6 As Label
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Friend WithEvents HgiFechaTermina As FworkHgi.HgiFecha
    Friend WithEvents HgiFechaInicia As FworkHgi.HgiFecha
    Friend WithEvents TblProductoPpal As FworkHgi.HgiComboTabla
    Friend WithEvents HgiTextDocumento As FworkHgi.HgiText
    Friend WithEvents HgiTextObservaciones As FworkHgi.HgiText
    Friend WithEvents HgiComboTablaReferencia As FworkHgi.HgiComboTabla
    Friend WithEvents HgiTextPorcentaje As FworkHgi.HgiText
    Friend WithEvents Tercero As FworkHgi.HgiComboTabla
    Friend WithEvents ChkVigentes As FworkHgi.HgiCheck
    Public WithEvents PanelFiltro As Panel
    Friend WithEvents TblVendedor As FworkHgi.HgiComboTabla
    Friend WithEvents TblVendedorExterno As FworkHgi.HgiComboTabla
	Friend WithEvents CboListaPrecios As FworkHgi.HgiComboMultiple
	Public WithEvents Label1 As Label
End Class
