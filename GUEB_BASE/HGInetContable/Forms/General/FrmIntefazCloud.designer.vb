<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmIntefazCloud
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
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmIntefazCloud))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.HgiGridMaestros = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit3 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.DgrDocInterfaz = New FworkHgi.HgiGrid()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.txtClave = New FworkHgi.HgiText()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.TabInterfaz = New FworkHgi.HgiTab()
        Me.TabMaestros = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelGeneral = New Dna2.Forms.AlphaGradientPanel()
        Me.CmdSincronizarPlanes = New FworkHgi.HgiBoton()
        Me.HgiChkActualizarExistentes = New FworkHgi.HgiCheck()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiFechaActualizacion = New FworkHgi.HgiFecha()
        Me.CmdActualizar = New FworkHgi.HgiBoton()
        Me.ChkSeleccionar = New FworkHgi.HgiCheck()
        Me.TabDocumentos = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelInfTributaria = New Dna2.Forms.AlphaGradientPanel()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.ChkIncluirExistentes = New FworkHgi.HgiCheck()
        Me.ChkSeleccionarDoc = New FworkHgi.HgiCheck()
        Me.CmdProcesar = New FworkHgi.HgiBoton()
        Me.TxtDocumento = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmdConsulta = New FworkHgi.HgiBoton()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.DatFechaF = New FworkHgi.HgiFecha()
        Me.DatFechaI = New FworkHgi.HgiFecha()
        Me.TabPagos = New DevExpress.XtraTab.XtraTabPage()
        Me.TblTransaccionPago = New FworkHgi.HgiComboTabla()
        Me.ChkSeleccionarDocPago = New FworkHgi.HgiCheck()
        Me.CmdProcesarPagos = New FworkHgi.HgiBoton()
        Me.TxtDocumentoPago = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.DgrDocPagoInterfaz = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit7 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit8 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit9 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.GridView3 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.CmdConsultaPagos = New FworkHgi.HgiBoton()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiFechaF = New FworkHgi.HgiFecha()
        Me.HgiFechaI = New FworkHgi.HgiFecha()
        Me.TabCausaciones = New DevExpress.XtraTab.XtraTabPage()
        Me.ChkIncluirCauExistentes = New FworkHgi.HgiCheck()
        Me.TblTransaccionCausacion = New FworkHgi.HgiComboTabla()
        Me.ChkSeleccionarDocCausacion = New FworkHgi.HgiCheck()
        Me.CmdProcesarCausaciones = New FworkHgi.HgiBoton()
        Me.TxtDocumentoCausacion = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DgrDocCausaInterfaz = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit10 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit11 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit12 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.CmdConsultaCausaciones = New FworkHgi.HgiBoton()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.HgiFechaFin = New FworkHgi.HgiFecha()
        Me.HgiFechaIni = New FworkHgi.HgiFecha()
        Me.LblResultado = New System.Windows.Forms.Label()
        Me.LblRutaServicios = New System.Windows.Forms.Label()
        Me.BtnAutenticar = New DevExpress.XtraEditors.SimpleButton()
        Me.txtUsuario = New System.Windows.Forms.TextBox()
        Me._lblLabels_1 = New System.Windows.Forms.Label()
        Me._lblLabels_0 = New System.Windows.Forms.Label()
        Me.LblUsuario = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiGridMaestros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDocInterfaz, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.txtClave.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TabInterfaz, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabInterfaz.SuspendLayout()
        Me.TabMaestros.SuspendLayout()
        Me.PanelGeneral.SuspendLayout()
        CType(Me.HgiChkActualizarExistentes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaActualizacion.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaActualizacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSeleccionar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabDocumentos.SuspendLayout()
        Me.PanelInfTributaria.SuspendLayout()
        CType(Me.ChkIncluirExistentes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSeleccionarDoc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPagos.SuspendLayout()
        CType(Me.ChkSeleccionarDocPago.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDocPagoInterfaz, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabCausaciones.SuspendLayout()
        CType(Me.ChkIncluirCauExistentes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSeleccionarDocCausacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDocCausaInterfaz, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaIni.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaIni.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GridView2
        '
        Me.GridView2.GridControl = Me.HgiGridMaestros
        Me.GridView2.Name = "GridView2"
        '
        'HgiGridMaestros
        '
        Me.HgiGridMaestros.Adicionar = True
        Me.HgiGridMaestros.AutoGuardar = False
        Me.HgiGridMaestros.CamposAnt = True
        Me.HgiGridMaestros.Cursor = System.Windows.Forms.Cursors.Default
        Me.HgiGridMaestros.Defecto = True
        Me.HgiGridMaestros.DesactivarEvento = False
        Me.HgiGridMaestros.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.HgiGridMaestros.EmbeddedNavigator.Text = "barra de despalzamiento"
        GridLevelNode1.LevelTemplate = Me.GridView2
        GridLevelNode1.RelationName = "detail"
        Me.HgiGridMaestros.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.HgiGridMaestros.Location = New System.Drawing.Point(0, 56)
        Me.HgiGridMaestros.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGridMaestros.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGridMaestros.MuestraGrupo = False
        Me.HgiGridMaestros.MuestraTitulo = False
        Me.HgiGridMaestros.Name = "HgiGridMaestros"
        Me.HgiGridMaestros.P_Edicion = -1
        Me.HgiGridMaestros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemCheckEdit2, Me.RepositoryItemCheckEdit3})
        Me.HgiGridMaestros.Size = New System.Drawing.Size(935, 321)
        Me.HgiGridMaestros.SoloLectura = False
        Me.HgiGridMaestros.SoloLecturaW = False
        Me.HgiGridMaestros.TabIndex = 43
        Me.HgiGridMaestros.TeclaMaestro = False
        Me.HgiGridMaestros.Titulo = Nothing
        Me.HgiGridMaestros.ValidaCeros = True
        Me.HgiGridMaestros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView2})
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'RepositoryItemCheckEdit2
        '
        Me.RepositoryItemCheckEdit2.AutoHeight = False
        Me.RepositoryItemCheckEdit2.Name = "RepositoryItemCheckEdit2"
        '
        'RepositoryItemCheckEdit3
        '
        Me.RepositoryItemCheckEdit3.AutoHeight = False
        Me.RepositoryItemCheckEdit3.Name = "RepositoryItemCheckEdit3"
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.DgrDocInterfaz
        Me.GridView1.Name = "GridView1"
        '
        'DgrDocInterfaz
        '
        Me.DgrDocInterfaz.Adicionar = True
        Me.DgrDocInterfaz.AutoGuardar = False
        Me.DgrDocInterfaz.CamposAnt = True
        Me.DgrDocInterfaz.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDocInterfaz.Defecto = True
        Me.DgrDocInterfaz.DesactivarEvento = False
        Me.DgrDocInterfaz.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDocInterfaz.Location = New System.Drawing.Point(-1, 74)
        Me.DgrDocInterfaz.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDocInterfaz.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDocInterfaz.MuestraGrupo = False
        Me.DgrDocInterfaz.MuestraTitulo = False
        Me.DgrDocInterfaz.Name = "DgrDocInterfaz"
        Me.DgrDocInterfaz.P_Edicion = -1
        Me.DgrDocInterfaz.Size = New System.Drawing.Size(936, 300)
        Me.DgrDocInterfaz.SoloLectura = False
        Me.DgrDocInterfaz.SoloLecturaW = False
        Me.DgrDocInterfaz.TabIndex = 35
        Me.DgrDocInterfaz.TeclaMaestro = False
        Me.DgrDocInterfaz.Titulo = Nothing
        Me.DgrDocInterfaz.ValidaCeros = True
        Me.DgrDocInterfaz.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 12)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(964, 29)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.txtClave)
        Me.PanelPpal.Controls.Add(Me.SimpleButton1)
        Me.PanelPpal.Controls.Add(Me.TabInterfaz)
        Me.PanelPpal.Controls.Add(Me.LblResultado)
        Me.PanelPpal.Controls.Add(Me.LblRutaServicios)
        Me.PanelPpal.Controls.Add(Me.BtnAutenticar)
        Me.PanelPpal.Controls.Add(Me.txtUsuario)
        Me.PanelPpal.Controls.Add(Me._lblLabels_1)
        Me.PanelPpal.Controls.Add(Me._lblLabels_0)
        Me.PanelPpal.Controls.Add(Me.LblUsuario)
        Me.PanelPpal.Controls.Add(Me.Label4)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 41)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(964, 469)
        Me.PanelPpal.TabIndex = 3
        '
        'txtClave
        '
        Me.txtClave.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtClave.EnterMoveNextControl = True
        Me.txtClave.Location = New System.Drawing.Point(463, 22)
        Me.txtClave.Name = "txtClave"
        Me.txtClave.P_Defecto = CType(0, Byte)
        Me.txtClave.P_Edicion = -1
        Me.txtClave.P_HgiNavegar = Nothing
        Me.txtClave.P_Muestra = False
        Me.txtClave.P_Tabla = ""
        Me.txtClave.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtClave.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtClave.Properties.Appearance.Options.UseBackColor = True
        Me.txtClave.Properties.Appearance.Options.UseForeColor = True
        Me.txtClave.Properties.Appearance.Options.UseTextOptions = True
        Me.txtClave.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtClave.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtClave.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtClave.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtClave.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtClave.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtClave.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtClave.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtClave.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtClave.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtClave.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtClave.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.txtClave.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtClave.Properties.ValidateOnEnterKey = True
        Me.txtClave.Size = New System.Drawing.Size(82, 20)
        Me.txtClave.TabIndex = 7
        Me.txtClave.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'SimpleButton1
        '
        Me.SimpleButton1.AllowFocus = False
        Me.SimpleButton1.Appearance.BorderColor = System.Drawing.Color.Black
        Me.SimpleButton1.Appearance.Options.UseBorderColor = True
        Me.SimpleButton1.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SimpleButton1.AppearanceHovered.BorderColor = System.Drawing.Color.Black
        Me.SimpleButton1.AppearanceHovered.Options.UseBackColor = True
        Me.SimpleButton1.AppearanceHovered.Options.UseBorderColor = True
        Me.SimpleButton1.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.SimpleButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton1.Location = New System.Drawing.Point(549, 22)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(23, 21)
        ToolTipTitleItem1.Text = "Mostrar Clave"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        Me.SimpleButton1.SuperTip = SuperToolTip1
        Me.SimpleButton1.TabIndex = 128
        '
        'TabInterfaz
        '
        Me.TabInterfaz.Location = New System.Drawing.Point(13, 54)
        Me.TabInterfaz.LookAndFeel.UseDefaultLookAndFeel = False
        Me.TabInterfaz.Name = "TabInterfaz"
        Me.TabInterfaz.SelectedTabPage = Me.TabMaestros
        Me.TabInterfaz.Size = New System.Drawing.Size(941, 405)
        Me.TabInterfaz.TabIndex = 45
        Me.TabInterfaz.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.TabMaestros, Me.TabDocumentos, Me.TabPagos, Me.TabCausaciones})
        Me.TabInterfaz.TabStop = False
        Me.TabInterfaz.Visible = False
        '
        'TabMaestros
        '
        Me.TabMaestros.Controls.Add(Me.PanelGeneral)
        Me.TabMaestros.Name = "TabMaestros"
        Me.TabMaestros.Size = New System.Drawing.Size(935, 377)
        Me.TabMaestros.Tag = -1
        Me.TabMaestros.Text = "Maestros"
        '
        'PanelGeneral
        '
        Me.PanelGeneral.BackColor = System.Drawing.Color.Transparent
        Me.PanelGeneral.Border = True
        Me.PanelGeneral.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelGeneral.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelGeneral.Controls.Add(Me.CmdSincronizarPlanes)
        Me.PanelGeneral.Controls.Add(Me.HgiChkActualizarExistentes)
        Me.PanelGeneral.Controls.Add(Me.HgiLabel1)
        Me.PanelGeneral.Controls.Add(Me.HgiFechaActualizacion)
        Me.PanelGeneral.Controls.Add(Me.HgiGridMaestros)
        Me.PanelGeneral.Controls.Add(Me.CmdActualizar)
        Me.PanelGeneral.Controls.Add(Me.ChkSeleccionar)
        Me.PanelGeneral.CornerRadius = 20
        Me.PanelGeneral.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelGeneral.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelGeneral.Gradient = True
        Me.PanelGeneral.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelGeneral.GradientOffset = 1.0!
        Me.PanelGeneral.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelGeneral.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelGeneral.Grayscale = False
        Me.PanelGeneral.Image = Nothing
        Me.PanelGeneral.ImageAlpha = 75
        Me.PanelGeneral.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelGeneral.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelGeneral.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelGeneral.Location = New System.Drawing.Point(0, 0)
        Me.PanelGeneral.Name = "PanelGeneral"
        Me.PanelGeneral.Rounded = True
        Me.PanelGeneral.Size = New System.Drawing.Size(935, 377)
        Me.PanelGeneral.TabIndex = 0
        '
        'CmdSincronizarPlanes
        '
        Me.CmdSincronizarPlanes.DeshabilitaM = True
        Me.CmdSincronizarPlanes.Location = New System.Drawing.Point(437, 12)
        Me.CmdSincronizarPlanes.Name = "CmdSincronizarPlanes"
        Me.CmdSincronizarPlanes.Oculta = False
        Me.CmdSincronizarPlanes.P_Edicion = -1
        Me.CmdSincronizarPlanes.Size = New System.Drawing.Size(142, 20)
        Me.CmdSincronizarPlanes.TabIndex = 47
        Me.CmdSincronizarPlanes.Text = "Crear Plan Contable"
        Me.CmdSincronizarPlanes.ToolTip = "Crea el plan contable PCGA Y NIIF"
        '
        'HgiChkActualizarExistentes
        '
        Me.HgiChkActualizarExistentes.DeshabilitaM = True
        Me.HgiChkActualizarExistentes.Location = New System.Drawing.Point(130, 31)
        Me.HgiChkActualizarExistentes.Name = "HgiChkActualizarExistentes"
        Me.HgiChkActualizarExistentes.P_Edicion = -1
        Me.HgiChkActualizarExistentes.Properties.AutoHeight = False
        Me.HgiChkActualizarExistentes.Properties.AutoWidth = True
        Me.HgiChkActualizarExistentes.Properties.Caption = "Actualizar Existentes"
        Me.HgiChkActualizarExistentes.Size = New System.Drawing.Size(122, 19)
        Me.HgiChkActualizarExistentes.TabIndex = 46
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(7, 11)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = -1
        Me.HgiLabel1.Size = New System.Drawing.Size(109, 13)
        Me.HgiLabel1.TabIndex = 45
        Me.HgiLabel1.Text = "Fecha de Actualización"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiFechaActualizacion
        '
        Me.HgiFechaActualizacion.EditValue = Nothing
        Me.HgiFechaActualizacion.EnterMoveNextControl = True
        Me.HgiFechaActualizacion.Location = New System.Drawing.Point(130, 9)
        Me.HgiFechaActualizacion.MinimumSize = New System.Drawing.Size(75, 20)
        Me.HgiFechaActualizacion.Name = "HgiFechaActualizacion"
        Me.HgiFechaActualizacion.P_Defecto = CType(0, Byte)
        Me.HgiFechaActualizacion.P_HgiNavegar = Nothing
        Me.HgiFechaActualizacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiFechaActualizacion.Properties.Appearance.Options.UseFont = True
        Me.HgiFechaActualizacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiFechaActualizacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiFechaActualizacion.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HgiFechaActualizacion.Size = New System.Drawing.Size(90, 20)
        Me.HgiFechaActualizacion.TabIndex = 44
        '
        'CmdActualizar
        '
        Me.CmdActualizar.DeshabilitaM = True
        Me.CmdActualizar.Location = New System.Drawing.Point(256, 9)
        Me.CmdActualizar.Name = "CmdActualizar"
        Me.CmdActualizar.Oculta = False
        Me.CmdActualizar.P_Edicion = -1
        Me.CmdActualizar.Size = New System.Drawing.Size(84, 20)
        Me.CmdActualizar.TabIndex = 42
        Me.CmdActualizar.Text = "Actualizar"
        '
        'ChkSeleccionar
        '
        Me.ChkSeleccionar.DeshabilitaM = True
        Me.ChkSeleccionar.Location = New System.Drawing.Point(6, 31)
        Me.ChkSeleccionar.Name = "ChkSeleccionar"
        Me.ChkSeleccionar.P_Edicion = -1
        Me.ChkSeleccionar.Properties.AutoHeight = False
        Me.ChkSeleccionar.Properties.AutoWidth = True
        Me.ChkSeleccionar.Properties.Caption = "Marcar Todos"
        Me.ChkSeleccionar.Size = New System.Drawing.Size(87, 19)
        Me.ChkSeleccionar.TabIndex = 40
        '
        'TabDocumentos
        '
        Me.TabDocumentos.Controls.Add(Me.PanelInfTributaria)
        Me.TabDocumentos.Name = "TabDocumentos"
        Me.TabDocumentos.Size = New System.Drawing.Size(935, 377)
        Me.TabDocumentos.Tag = -1
        Me.TabDocumentos.Text = "Documentos"
        '
        'PanelInfTributaria
        '
        Me.PanelInfTributaria.BackColor = System.Drawing.Color.Transparent
        Me.PanelInfTributaria.Border = True
        Me.PanelInfTributaria.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelInfTributaria.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelInfTributaria.Controls.Add(Me.TblTransaccion)
        Me.PanelInfTributaria.Controls.Add(Me.ChkIncluirExistentes)
        Me.PanelInfTributaria.Controls.Add(Me.ChkSeleccionarDoc)
        Me.PanelInfTributaria.Controls.Add(Me.CmdProcesar)
        Me.PanelInfTributaria.Controls.Add(Me.TxtDocumento)
        Me.PanelInfTributaria.Controls.Add(Me.Label1)
        Me.PanelInfTributaria.Controls.Add(Me.DgrDocInterfaz)
        Me.PanelInfTributaria.Controls.Add(Me.CmdConsulta)
        Me.PanelInfTributaria.Controls.Add(Me.HgiLabel6)
        Me.PanelInfTributaria.Controls.Add(Me.HgiLabel4)
        Me.PanelInfTributaria.Controls.Add(Me.DatFechaF)
        Me.PanelInfTributaria.Controls.Add(Me.DatFechaI)
        Me.PanelInfTributaria.CornerRadius = 20
        Me.PanelInfTributaria.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelInfTributaria.Gradient = True
        Me.PanelInfTributaria.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelInfTributaria.GradientOffset = 1.0!
        Me.PanelInfTributaria.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelInfTributaria.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelInfTributaria.Grayscale = False
        Me.PanelInfTributaria.Image = Nothing
        Me.PanelInfTributaria.ImageAlpha = 75
        Me.PanelInfTributaria.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelInfTributaria.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelInfTributaria.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelInfTributaria.Location = New System.Drawing.Point(0, 0)
        Me.PanelInfTributaria.Name = "PanelInfTributaria"
        Me.PanelInfTributaria.Rounded = True
        Me.PanelInfTributaria.Size = New System.Drawing.Size(935, 392)
        Me.PanelInfTributaria.TabIndex = 0
        '
        'TblTransaccion
        '
        Me.TblTransaccion._EsConsulta = True
        Me.TblTransaccion._EsGrid = False
        Me.TblTransaccion._EsPersonaliza = False
        Me.TblTransaccion._EsTactil = False
        Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccion.CampoClave1 = Nothing
        Me.TblTransaccion.CampoDes = Nothing
        Me.TblTransaccion.Location = New System.Drawing.Point(4, 27)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = -1
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(363, 20)
        Me.TblTransaccion.TabIndex = 45
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "Transacción"
        '
        'ChkIncluirExistentes
        '
        Me.ChkIncluirExistentes.DeshabilitaM = True
        Me.ChkIncluirExistentes.Location = New System.Drawing.Point(469, 9)
        Me.ChkIncluirExistentes.Name = "ChkIncluirExistentes"
        Me.ChkIncluirExistentes.P_Edicion = 1
        Me.ChkIncluirExistentes.Properties.Caption = "Incluir Existentes"
        Me.ChkIncluirExistentes.Size = New System.Drawing.Size(103, 19)
        Me.ChkIncluirExistentes.TabIndex = 44
        '
        'ChkSeleccionarDoc
        '
        Me.ChkSeleccionarDoc.DeshabilitaM = True
        Me.ChkSeleccionarDoc.EditValue = True
        Me.ChkSeleccionarDoc.Location = New System.Drawing.Point(469, 45)
        Me.ChkSeleccionarDoc.Name = "ChkSeleccionarDoc"
        Me.ChkSeleccionarDoc.P_Edicion = 1
        Me.ChkSeleccionarDoc.Properties.Caption = "Desmarcar todos"
        Me.ChkSeleccionarDoc.Size = New System.Drawing.Size(103, 19)
        Me.ChkSeleccionarDoc.TabIndex = 43
        '
        'CmdProcesar
        '
        Me.CmdProcesar.DeshabilitaM = True
        Me.CmdProcesar.Location = New System.Drawing.Point(379, 44)
        Me.CmdProcesar.Name = "CmdProcesar"
        Me.CmdProcesar.Oculta = False
        Me.CmdProcesar.P_Edicion = -1
        Me.CmdProcesar.Size = New System.Drawing.Size(84, 20)
        Me.CmdProcesar.TabIndex = 42
        Me.CmdProcesar.Text = "Contabilizar"
        '
        'TxtDocumento
        '
        Me.TxtDocumento.AcceptsReturn = True
        Me.TxtDocumento.BackColor = System.Drawing.SystemColors.Window
        Me.TxtDocumento.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TxtDocumento.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TxtDocumento.Location = New System.Drawing.Point(77, 51)
        Me.TxtDocumento.MaxLength = 0
        Me.TxtDocumento.Name = "TxtDocumento"
        Me.TxtDocumento.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDocumento.Size = New System.Drawing.Size(82, 21)
        Me.TxtDocumento.TabIndex = 38
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(2, 55)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(69, 17)
        Me.Label1.TabIndex = 39
        Me.Label1.Text = "Documento"
        '
        'CmdConsulta
        '
        Me.CmdConsulta.DeshabilitaM = True
        Me.CmdConsulta.Location = New System.Drawing.Point(379, 7)
        Me.CmdConsulta.Name = "CmdConsulta"
        Me.CmdConsulta.Oculta = False
        Me.CmdConsulta.P_Edicion = -1
        Me.CmdConsulta.Size = New System.Drawing.Size(84, 20)
        Me.CmdConsulta.TabIndex = 34
        Me.CmdConsulta.Text = "Cargar Datos"
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Location = New System.Drawing.Point(175, 7)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = -1
        Me.HgiLabel6.Size = New System.Drawing.Size(54, 13)
        Me.HgiLabel6.TabIndex = 32
        Me.HgiLabel6.Text = "Fecha Final"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(7, 8)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = -1
        Me.HgiLabel4.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel4.TabIndex = 31
        Me.HgiLabel4.Text = "Fecha Inicial"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaF
        '
        Me.DatFechaF.EditValue = Nothing
        Me.DatFechaF.EnterMoveNextControl = True
        Me.DatFechaF.Location = New System.Drawing.Point(247, 4)
        Me.DatFechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaF.Name = "DatFechaF"
        Me.DatFechaF.P_Defecto = CType(0, Byte)
        Me.DatFechaF.P_HgiNavegar = Nothing
        Me.DatFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaF.Properties.Appearance.Options.UseFont = True
        Me.DatFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaF.Size = New System.Drawing.Size(90, 20)
        Me.DatFechaF.TabIndex = 30
        '
        'DatFechaI
        '
        Me.DatFechaI.EditValue = Nothing
        Me.DatFechaI.EnterMoveNextControl = True
        Me.DatFechaI.Location = New System.Drawing.Point(75, 4)
        Me.DatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaI.Name = "DatFechaI"
        Me.DatFechaI.P_Defecto = CType(0, Byte)
        Me.DatFechaI.P_HgiNavegar = Nothing
        Me.DatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaI.Properties.Appearance.Options.UseFont = True
        Me.DatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaI.Size = New System.Drawing.Size(90, 20)
        Me.DatFechaI.TabIndex = 29
        '
        'TabPagos
        '
        Me.TabPagos.Controls.Add(Me.TblTransaccionPago)
        Me.TabPagos.Controls.Add(Me.ChkSeleccionarDocPago)
        Me.TabPagos.Controls.Add(Me.CmdProcesarPagos)
        Me.TabPagos.Controls.Add(Me.TxtDocumentoPago)
        Me.TabPagos.Controls.Add(Me.Label2)
        Me.TabPagos.Controls.Add(Me.DgrDocPagoInterfaz)
        Me.TabPagos.Controls.Add(Me.CmdConsultaPagos)
        Me.TabPagos.Controls.Add(Me.HgiLabel2)
        Me.TabPagos.Controls.Add(Me.HgiLabel3)
        Me.TabPagos.Controls.Add(Me.HgiFechaF)
        Me.TabPagos.Controls.Add(Me.HgiFechaI)
        Me.TabPagos.Name = "TabPagos"
        Me.TabPagos.Size = New System.Drawing.Size(935, 377)
        Me.TabPagos.Tag = "-1"
        Me.TabPagos.Text = "Pagos"
        '
        'TblTransaccionPago
        '
        Me.TblTransaccionPago._EsConsulta = True
        Me.TblTransaccionPago._EsGrid = False
        Me.TblTransaccionPago._EsPersonaliza = False
        Me.TblTransaccionPago._EsTactil = False
        Me.TblTransaccionPago.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccionPago.CampoClave1 = Nothing
        Me.TblTransaccionPago.CampoDes = Nothing
        Me.TblTransaccionPago.Location = New System.Drawing.Point(7, 26)
        Me.TblTransaccionPago.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccionPago.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccionPago.Name = "TblTransaccionPago"
        Me.TblTransaccionPago.P_Edicion = -1
        Me.TblTransaccionPago.P_STT = Nothing
        Me.TblTransaccionPago.P_Tooltip = Nothing
        Me.TblTransaccionPago.PReadOnly = False
        Me.TblTransaccionPago.Size = New System.Drawing.Size(363, 20)
        Me.TblTransaccionPago.TabIndex = 56
        Me.TblTransaccionPago.Tabla = "TblTransacciones"
        Me.TblTransaccionPago.titulo = "Transacción"
        '
        'ChkSeleccionarDocPago
        '
        Me.ChkSeleccionarDocPago.DeshabilitaM = True
        Me.ChkSeleccionarDocPago.EditValue = True
        Me.ChkSeleccionarDocPago.Location = New System.Drawing.Point(472, 44)
        Me.ChkSeleccionarDocPago.Name = "ChkSeleccionarDocPago"
        Me.ChkSeleccionarDocPago.P_Edicion = 1
        Me.ChkSeleccionarDocPago.Properties.Caption = "Desmarcar todos"
        Me.ChkSeleccionarDocPago.Size = New System.Drawing.Size(103, 19)
        Me.ChkSeleccionarDocPago.TabIndex = 55
        '
        'CmdProcesarPagos
        '
        Me.CmdProcesarPagos.DeshabilitaM = True
        Me.CmdProcesarPagos.Location = New System.Drawing.Point(382, 43)
        Me.CmdProcesarPagos.Name = "CmdProcesarPagos"
        Me.CmdProcesarPagos.Oculta = False
        Me.CmdProcesarPagos.P_Edicion = -1
        Me.CmdProcesarPagos.Size = New System.Drawing.Size(84, 20)
        Me.CmdProcesarPagos.TabIndex = 54
        Me.CmdProcesarPagos.Text = "Contabilizar"
        '
        'TxtDocumentoPago
        '
        Me.TxtDocumentoPago.AcceptsReturn = True
        Me.TxtDocumentoPago.BackColor = System.Drawing.SystemColors.Window
        Me.TxtDocumentoPago.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TxtDocumentoPago.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TxtDocumentoPago.Location = New System.Drawing.Point(80, 50)
        Me.TxtDocumentoPago.MaxLength = 0
        Me.TxtDocumentoPago.Name = "TxtDocumentoPago"
        Me.TxtDocumentoPago.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDocumentoPago.Size = New System.Drawing.Size(82, 21)
        Me.TxtDocumentoPago.TabIndex = 52
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(5, 54)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(69, 17)
        Me.Label2.TabIndex = 53
        Me.Label2.Text = "Documento"
        '
        'DgrDocPagoInterfaz
        '
        Me.DgrDocPagoInterfaz.Adicionar = True
        Me.DgrDocPagoInterfaz.AutoGuardar = False
        Me.DgrDocPagoInterfaz.CamposAnt = True
        Me.DgrDocPagoInterfaz.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDocPagoInterfaz.Defecto = True
        Me.DgrDocPagoInterfaz.DesactivarEvento = False
        Me.DgrDocPagoInterfaz.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDocPagoInterfaz.Location = New System.Drawing.Point(2, 73)
        Me.DgrDocPagoInterfaz.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDocPagoInterfaz.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDocPagoInterfaz.MuestraGrupo = False
        Me.DgrDocPagoInterfaz.MuestraTitulo = False
        Me.DgrDocPagoInterfaz.Name = "DgrDocPagoInterfaz"
        Me.DgrDocPagoInterfaz.P_Edicion = -1
        Me.DgrDocPagoInterfaz.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit7, Me.RepositoryItemCheckEdit8, Me.RepositoryItemCheckEdit9})
        Me.DgrDocPagoInterfaz.Size = New System.Drawing.Size(933, 300)
        Me.DgrDocPagoInterfaz.SoloLectura = False
        Me.DgrDocPagoInterfaz.SoloLecturaW = False
        Me.DgrDocPagoInterfaz.TabIndex = 51
        Me.DgrDocPagoInterfaz.TeclaMaestro = False
        Me.DgrDocPagoInterfaz.Titulo = Nothing
        Me.DgrDocPagoInterfaz.ValidaCeros = True
        Me.DgrDocPagoInterfaz.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView3})
        '
        'RepositoryItemCheckEdit7
        '
        Me.RepositoryItemCheckEdit7.AutoHeight = False
        Me.RepositoryItemCheckEdit7.Name = "RepositoryItemCheckEdit7"
        '
        'RepositoryItemCheckEdit8
        '
        Me.RepositoryItemCheckEdit8.AutoHeight = False
        Me.RepositoryItemCheckEdit8.Name = "RepositoryItemCheckEdit8"
        '
        'RepositoryItemCheckEdit9
        '
        Me.RepositoryItemCheckEdit9.AutoHeight = False
        Me.RepositoryItemCheckEdit9.Name = "RepositoryItemCheckEdit9"
        '
        'GridView3
        '
        Me.GridView3.GridControl = Me.DgrDocPagoInterfaz
        Me.GridView3.Name = "GridView3"
        '
        'CmdConsultaPagos
        '
        Me.CmdConsultaPagos.DeshabilitaM = True
        Me.CmdConsultaPagos.Location = New System.Drawing.Point(382, 6)
        Me.CmdConsultaPagos.Name = "CmdConsultaPagos"
        Me.CmdConsultaPagos.Oculta = False
        Me.CmdConsultaPagos.P_Edicion = -1
        Me.CmdConsultaPagos.Size = New System.Drawing.Size(84, 20)
        Me.CmdConsultaPagos.TabIndex = 50
        Me.CmdConsultaPagos.Text = "Cargar Datos"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(178, 6)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = -1
        Me.HgiLabel2.Size = New System.Drawing.Size(54, 13)
        Me.HgiLabel2.TabIndex = 49
        Me.HgiLabel2.Text = "Fecha Final"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(10, 7)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = -1
        Me.HgiLabel3.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel3.TabIndex = 48
        Me.HgiLabel3.Text = "Fecha Inicial"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiFechaF
        '
        Me.HgiFechaF.EditValue = Nothing
        Me.HgiFechaF.EnterMoveNextControl = True
        Me.HgiFechaF.Location = New System.Drawing.Point(250, 3)
        Me.HgiFechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.HgiFechaF.Name = "HgiFechaF"
        Me.HgiFechaF.P_Defecto = CType(0, Byte)
        Me.HgiFechaF.P_HgiNavegar = Nothing
        Me.HgiFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiFechaF.Properties.Appearance.Options.UseFont = True
        Me.HgiFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HgiFechaF.Size = New System.Drawing.Size(90, 20)
        Me.HgiFechaF.TabIndex = 47
        '
        'HgiFechaI
        '
        Me.HgiFechaI.EditValue = Nothing
        Me.HgiFechaI.EnterMoveNextControl = True
        Me.HgiFechaI.Location = New System.Drawing.Point(78, 3)
        Me.HgiFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.HgiFechaI.Name = "HgiFechaI"
        Me.HgiFechaI.P_Defecto = CType(0, Byte)
        Me.HgiFechaI.P_HgiNavegar = Nothing
        Me.HgiFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiFechaI.Properties.Appearance.Options.UseFont = True
        Me.HgiFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HgiFechaI.Size = New System.Drawing.Size(90, 20)
        Me.HgiFechaI.TabIndex = 46
        '
        'TabCausaciones
        '
        Me.TabCausaciones.Controls.Add(Me.ChkIncluirCauExistentes)
        Me.TabCausaciones.Controls.Add(Me.TblTransaccionCausacion)
        Me.TabCausaciones.Controls.Add(Me.ChkSeleccionarDocCausacion)
        Me.TabCausaciones.Controls.Add(Me.CmdProcesarCausaciones)
        Me.TabCausaciones.Controls.Add(Me.TxtDocumentoCausacion)
        Me.TabCausaciones.Controls.Add(Me.Label3)
        Me.TabCausaciones.Controls.Add(Me.DgrDocCausaInterfaz)
        Me.TabCausaciones.Controls.Add(Me.CmdConsultaCausaciones)
        Me.TabCausaciones.Controls.Add(Me.HgiLabel5)
        Me.TabCausaciones.Controls.Add(Me.HgiLabel7)
        Me.TabCausaciones.Controls.Add(Me.HgiFechaFin)
        Me.TabCausaciones.Controls.Add(Me.HgiFechaIni)
        Me.TabCausaciones.Name = "TabCausaciones"
        Me.TabCausaciones.Size = New System.Drawing.Size(935, 377)
        Me.TabCausaciones.Tag = -1
        Me.TabCausaciones.Text = "Causaciones"
        '
        'ChkIncluirCauExistentes
        '
        Me.ChkIncluirCauExistentes.DeshabilitaM = True
        Me.ChkIncluirCauExistentes.Location = New System.Drawing.Point(474, 6)
        Me.ChkIncluirCauExistentes.Name = "ChkIncluirCauExistentes"
        Me.ChkIncluirCauExistentes.P_Edicion = 1
        Me.ChkIncluirCauExistentes.Properties.Caption = "Incluir Existentes"
        Me.ChkIncluirCauExistentes.Size = New System.Drawing.Size(103, 19)
        Me.ChkIncluirCauExistentes.TabIndex = 68
        '
        'TblTransaccionCausacion
        '
        Me.TblTransaccionCausacion._EsConsulta = True
        Me.TblTransaccionCausacion._EsGrid = False
        Me.TblTransaccionCausacion._EsPersonaliza = False
        Me.TblTransaccionCausacion._EsTactil = False
        Me.TblTransaccionCausacion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccionCausacion.CampoClave1 = Nothing
        Me.TblTransaccionCausacion.CampoDes = Nothing
        Me.TblTransaccionCausacion.Location = New System.Drawing.Point(7, 26)
        Me.TblTransaccionCausacion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccionCausacion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccionCausacion.Name = "TblTransaccionCausacion"
        Me.TblTransaccionCausacion.P_Edicion = -1
        Me.TblTransaccionCausacion.P_STT = Nothing
        Me.TblTransaccionCausacion.P_Tooltip = Nothing
        Me.TblTransaccionCausacion.PReadOnly = False
        Me.TblTransaccionCausacion.Size = New System.Drawing.Size(363, 20)
        Me.TblTransaccionCausacion.TabIndex = 67
        Me.TblTransaccionCausacion.Tabla = "TblTransacciones"
        Me.TblTransaccionCausacion.titulo = "Transacción"
        '
        'ChkSeleccionarDocCausacion
        '
        Me.ChkSeleccionarDocCausacion.DeshabilitaM = True
        Me.ChkSeleccionarDocCausacion.EditValue = True
        Me.ChkSeleccionarDocCausacion.Location = New System.Drawing.Point(472, 44)
        Me.ChkSeleccionarDocCausacion.Name = "ChkSeleccionarDocCausacion"
        Me.ChkSeleccionarDocCausacion.P_Edicion = 1
        Me.ChkSeleccionarDocCausacion.Properties.Caption = "Desmarcar todos"
        Me.ChkSeleccionarDocCausacion.Size = New System.Drawing.Size(103, 19)
        Me.ChkSeleccionarDocCausacion.TabIndex = 66
        '
        'CmdProcesarCausaciones
        '
        Me.CmdProcesarCausaciones.DeshabilitaM = True
        Me.CmdProcesarCausaciones.Location = New System.Drawing.Point(382, 43)
        Me.CmdProcesarCausaciones.Name = "CmdProcesarCausaciones"
        Me.CmdProcesarCausaciones.Oculta = False
        Me.CmdProcesarCausaciones.P_Edicion = -1
        Me.CmdProcesarCausaciones.Size = New System.Drawing.Size(84, 20)
        Me.CmdProcesarCausaciones.TabIndex = 65
        Me.CmdProcesarCausaciones.Text = "Contabilizar"
        '
        'TxtDocumentoCausacion
        '
        Me.TxtDocumentoCausacion.AcceptsReturn = True
        Me.TxtDocumentoCausacion.BackColor = System.Drawing.SystemColors.Window
        Me.TxtDocumentoCausacion.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TxtDocumentoCausacion.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TxtDocumentoCausacion.Location = New System.Drawing.Point(80, 50)
        Me.TxtDocumentoCausacion.MaxLength = 0
        Me.TxtDocumentoCausacion.Name = "TxtDocumentoCausacion"
        Me.TxtDocumentoCausacion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDocumentoCausacion.Size = New System.Drawing.Size(82, 21)
        Me.TxtDocumentoCausacion.TabIndex = 63
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(5, 54)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(69, 17)
        Me.Label3.TabIndex = 64
        Me.Label3.Text = "Documento"
        '
        'DgrDocCausaInterfaz
        '
        Me.DgrDocCausaInterfaz.Adicionar = True
        Me.DgrDocCausaInterfaz.AutoGuardar = False
        Me.DgrDocCausaInterfaz.CamposAnt = True
        Me.DgrDocCausaInterfaz.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDocCausaInterfaz.Defecto = True
        Me.DgrDocCausaInterfaz.DesactivarEvento = False
        Me.DgrDocCausaInterfaz.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDocCausaInterfaz.Location = New System.Drawing.Point(2, 73)
        Me.DgrDocCausaInterfaz.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDocCausaInterfaz.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDocCausaInterfaz.MuestraGrupo = False
        Me.DgrDocCausaInterfaz.MuestraTitulo = False
        Me.DgrDocCausaInterfaz.Name = "DgrDocCausaInterfaz"
        Me.DgrDocCausaInterfaz.P_Edicion = -1
        Me.DgrDocCausaInterfaz.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit10, Me.RepositoryItemCheckEdit11, Me.RepositoryItemCheckEdit12})
        Me.DgrDocCausaInterfaz.Size = New System.Drawing.Size(933, 300)
        Me.DgrDocCausaInterfaz.SoloLectura = False
        Me.DgrDocCausaInterfaz.SoloLecturaW = False
        Me.DgrDocCausaInterfaz.TabIndex = 62
        Me.DgrDocCausaInterfaz.TeclaMaestro = False
        Me.DgrDocCausaInterfaz.Titulo = Nothing
        Me.DgrDocCausaInterfaz.ValidaCeros = True
        Me.DgrDocCausaInterfaz.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView4})
        '
        'RepositoryItemCheckEdit10
        '
        Me.RepositoryItemCheckEdit10.AutoHeight = False
        Me.RepositoryItemCheckEdit10.Name = "RepositoryItemCheckEdit10"
        '
        'RepositoryItemCheckEdit11
        '
        Me.RepositoryItemCheckEdit11.AutoHeight = False
        Me.RepositoryItemCheckEdit11.Name = "RepositoryItemCheckEdit11"
        '
        'RepositoryItemCheckEdit12
        '
        Me.RepositoryItemCheckEdit12.AutoHeight = False
        Me.RepositoryItemCheckEdit12.Name = "RepositoryItemCheckEdit12"
        '
        'GridView4
        '
        Me.GridView4.GridControl = Me.DgrDocCausaInterfaz
        Me.GridView4.Name = "GridView4"
        '
        'CmdConsultaCausaciones
        '
        Me.CmdConsultaCausaciones.DeshabilitaM = True
        Me.CmdConsultaCausaciones.Location = New System.Drawing.Point(382, 6)
        Me.CmdConsultaCausaciones.Name = "CmdConsultaCausaciones"
        Me.CmdConsultaCausaciones.Oculta = False
        Me.CmdConsultaCausaciones.P_Edicion = -1
        Me.CmdConsultaCausaciones.Size = New System.Drawing.Size(84, 20)
        Me.CmdConsultaCausaciones.TabIndex = 61
        Me.CmdConsultaCausaciones.Text = "Cargar Datos"
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(178, 6)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = -1
        Me.HgiLabel5.Size = New System.Drawing.Size(54, 13)
        Me.HgiLabel5.TabIndex = 60
        Me.HgiLabel5.Text = "Fecha Final"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(10, 7)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = -1
        Me.HgiLabel7.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel7.TabIndex = 59
        Me.HgiLabel7.Text = "Fecha Inicial"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiFechaFin
        '
        Me.HgiFechaFin.EditValue = Nothing
        Me.HgiFechaFin.EnterMoveNextControl = True
        Me.HgiFechaFin.Location = New System.Drawing.Point(250, 3)
        Me.HgiFechaFin.MinimumSize = New System.Drawing.Size(75, 20)
        Me.HgiFechaFin.Name = "HgiFechaFin"
        Me.HgiFechaFin.P_Defecto = CType(0, Byte)
        Me.HgiFechaFin.P_HgiNavegar = Nothing
        Me.HgiFechaFin.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiFechaFin.Properties.Appearance.Options.UseFont = True
        Me.HgiFechaFin.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiFechaFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiFechaFin.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HgiFechaFin.Size = New System.Drawing.Size(90, 20)
        Me.HgiFechaFin.TabIndex = 58
        '
        'HgiFechaIni
        '
        Me.HgiFechaIni.EditValue = Nothing
        Me.HgiFechaIni.EnterMoveNextControl = True
        Me.HgiFechaIni.Location = New System.Drawing.Point(78, 3)
        Me.HgiFechaIni.MinimumSize = New System.Drawing.Size(75, 20)
        Me.HgiFechaIni.Name = "HgiFechaIni"
        Me.HgiFechaIni.P_Defecto = CType(0, Byte)
        Me.HgiFechaIni.P_HgiNavegar = Nothing
        Me.HgiFechaIni.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiFechaIni.Properties.Appearance.Options.UseFont = True
        Me.HgiFechaIni.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiFechaIni.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiFechaIni.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HgiFechaIni.Size = New System.Drawing.Size(90, 20)
        Me.HgiFechaIni.TabIndex = 57
        '
        'LblResultado
        '
        Me.LblResultado.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblResultado.Location = New System.Drawing.Point(711, 20)
        Me.LblResultado.Name = "LblResultado"
        Me.LblResultado.Size = New System.Drawing.Size(167, 23)
        Me.LblResultado.TabIndex = 44
        Me.LblResultado.Text = "LblResultado"
        Me.LblResultado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LblResultado.Visible = False
        '
        'LblRutaServicios
        '
        Me.LblRutaServicios.AutoSize = True
        Me.LblRutaServicios.Location = New System.Drawing.Point(16, 7)
        Me.LblRutaServicios.Name = "LblRutaServicios"
        Me.LblRutaServicios.Size = New System.Drawing.Size(85, 13)
        Me.LblRutaServicios.TabIndex = 43
        Me.LblRutaServicios.Text = "LblRutaServicios"
        Me.LblRutaServicios.Visible = False
        '
        'BtnAutenticar
        '
        Me.BtnAutenticar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnAutenticar.Location = New System.Drawing.Point(603, 21)
        Me.BtnAutenticar.Name = "BtnAutenticar"
        Me.BtnAutenticar.Size = New System.Drawing.Size(68, 23)
        Me.BtnAutenticar.TabIndex = 10
        Me.BtnAutenticar.Text = "&Autenticar"
        '
        'txtUsuario
        '
        Me.txtUsuario.AcceptsReturn = True
        Me.txtUsuario.BackColor = System.Drawing.SystemColors.Window
        Me.txtUsuario.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtUsuario.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtUsuario.Location = New System.Drawing.Point(313, 21)
        Me.txtUsuario.MaxLength = 0
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtUsuario.Size = New System.Drawing.Size(82, 21)
        Me.txtUsuario.TabIndex = 6
        '
        '_lblLabels_1
        '
        Me._lblLabels_1.BackColor = System.Drawing.Color.Transparent
        Me._lblLabels_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._lblLabels_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._lblLabels_1.Location = New System.Drawing.Point(417, 25)
        Me._lblLabels_1.Name = "_lblLabels_1"
        Me._lblLabels_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._lblLabels_1.Size = New System.Drawing.Size(44, 13)
        Me._lblLabels_1.TabIndex = 9
        Me._lblLabels_1.Text = "Clave"
        '
        '_lblLabels_0
        '
        Me._lblLabels_0.BackColor = System.Drawing.Color.Transparent
        Me._lblLabels_0.Cursor = System.Windows.Forms.Cursors.Default
        Me._lblLabels_0.ForeColor = System.Drawing.SystemColors.ControlText
        Me._lblLabels_0.Location = New System.Drawing.Point(254, 24)
        Me._lblLabels_0.Name = "_lblLabels_0"
        Me._lblLabels_0.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._lblLabels_0.Size = New System.Drawing.Size(44, 13)
        Me._lblLabels_0.TabIndex = 7
        Me._lblLabels_0.Text = "Usuario"
        '
        'LblUsuario
        '
        Me.LblUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.LblUsuario.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblUsuario.ForeColor = System.Drawing.Color.Black
        Me.LblUsuario.Location = New System.Drawing.Point(17, 20)
        Me.LblUsuario.Name = "LblUsuario"
        Me.LblUsuario.Size = New System.Drawing.Size(294, 27)
        Me.LblUsuario.TabIndex = 47
        Me.LblUsuario.Text = "lblUsuario"
        Me.LblUsuario.Visible = False
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Location = New System.Drawing.Point(13, 11)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(941, 40)
        Me.Label4.TabIndex = 46
        '
        'FrmIntefazCloud
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(988, 512)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmIntefazCloud"
        Me.Text = "Interfaz  Cloud"
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiGridMaestros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDocInterfaz, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.txtClave.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TabInterfaz, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabInterfaz.ResumeLayout(False)
        Me.TabMaestros.ResumeLayout(False)
        Me.PanelGeneral.ResumeLayout(False)
        Me.PanelGeneral.PerformLayout()
        CType(Me.HgiChkActualizarExistentes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaActualizacion.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaActualizacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSeleccionar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabDocumentos.ResumeLayout(False)
        Me.PanelInfTributaria.ResumeLayout(False)
        Me.PanelInfTributaria.PerformLayout()
        CType(Me.ChkIncluirExistentes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSeleccionarDoc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPagos.ResumeLayout(False)
        Me.TabPagos.PerformLayout()
        CType(Me.ChkSeleccionarDocPago.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDocPagoInterfaz, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabCausaciones.ResumeLayout(False)
        Me.TabCausaciones.PerformLayout()
        CType(Me.ChkIncluirCauExistentes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSeleccionarDocCausacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDocCausaInterfaz, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaIni.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaIni.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Public WithEvents txtUsuario As TextBox
    Public WithEvents _lblLabels_1 As Label
    Public WithEvents _lblLabels_0 As Label
	Friend WithEvents BtnAutenticar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents LblRutaServicios As Label
	Friend WithEvents LblResultado As Label
	Friend WithEvents TabInterfaz As FworkHgi.HgiTab
	Friend WithEvents TabMaestros As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents PanelGeneral As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents ChkSeleccionar As FworkHgi.HgiCheck
	Friend WithEvents TabDocumentos As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents PanelInfTributaria As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
	Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
	Friend WithEvents DatFechaF As FworkHgi.HgiFecha
	Friend WithEvents DatFechaI As FworkHgi.HgiFecha
	Friend WithEvents DgrDocInterfaz As FworkHgi.HgiGrid
    Friend WithEvents CmdActualizar As FworkHgi.HgiBoton
    Public WithEvents TxtDocumento As TextBox
	Public WithEvents Label1 As Label
	Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents HgiFechaActualizacion As FworkHgi.HgiFecha
	Friend WithEvents HgiGridMaestros As FworkHgi.HgiGrid
	Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
	Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents RepositoryItemCheckEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents RepositoryItemCheckEdit3 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents HgiChkActualizarExistentes As FworkHgi.HgiCheck
	Friend WithEvents CmdProcesar As FworkHgi.HgiBoton
	Friend WithEvents ChkSeleccionarDoc As FworkHgi.HgiCheck
	Friend WithEvents ChkIncluirExistentes As FworkHgi.HgiCheck
	Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
	Friend WithEvents TabPagos As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents TblTransaccionPago As FworkHgi.HgiComboTabla
	Friend WithEvents ChkSeleccionarDocPago As FworkHgi.HgiCheck
	Friend WithEvents CmdProcesarPagos As FworkHgi.HgiBoton
	Public WithEvents TxtDocumentoPago As TextBox
	Public WithEvents Label2 As Label
	Friend WithEvents DgrDocPagoInterfaz As FworkHgi.HgiGrid
	Friend WithEvents RepositoryItemCheckEdit7 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents RepositoryItemCheckEdit8 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents RepositoryItemCheckEdit9 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents GridView3 As DevExpress.XtraGrid.Views.Grid.GridView
	Friend WithEvents CmdConsultaPagos As FworkHgi.HgiBoton
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents HgiFechaF As FworkHgi.HgiFecha
	Friend WithEvents HgiFechaI As FworkHgi.HgiFecha
	Friend WithEvents CmdSincronizarPlanes As FworkHgi.HgiBoton
	Friend WithEvents TabCausaciones As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents TblTransaccionCausacion As FworkHgi.HgiComboTabla
	Friend WithEvents ChkSeleccionarDocCausacion As FworkHgi.HgiCheck
	Friend WithEvents CmdProcesarCausaciones As FworkHgi.HgiBoton
	Public WithEvents TxtDocumentoCausacion As TextBox
	Public WithEvents Label3 As Label
	Friend WithEvents DgrDocCausaInterfaz As FworkHgi.HgiGrid
	Friend WithEvents RepositoryItemCheckEdit10 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents RepositoryItemCheckEdit11 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents RepositoryItemCheckEdit12 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
	Friend WithEvents CmdConsultaCausaciones As FworkHgi.HgiBoton
	Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
	Friend WithEvents HgiFechaFin As FworkHgi.HgiFecha
	Friend WithEvents HgiFechaIni As FworkHgi.HgiFecha
	Friend WithEvents ChkIncluirCauExistentes As FworkHgi.HgiCheck
    Friend WithEvents Label4 As Label
    Friend WithEvents LblUsuario As Label
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtClave As FworkHgi.HgiText
End Class
