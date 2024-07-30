<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEdi
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEdi))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiTab1 = New FworkHgi.HgiTab()
        Me.Pedidos = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.Transaccion = New FworkHgi.HgiComboTabla()
        Me.TblBodega = New FworkHgi.HgiComboTabla()
        Me.TxtDocumentoI = New FworkHgi.HgiText()
        Me.CmdGenerar = New FworkHgi.HgiBoton()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.CmdImportar = New DevExpress.XtraEditors.SimpleButton()
        Me.Pricat = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiArchivoPriCat = New FworkHgi.HgiArchivo()
        Me.CmdGeneraProcat = New FworkHgi.HgiBoton()
        Me.TblLineas = New FworkHgi.HgiComboTabla()
        Me.Factura = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.TxtFDocF = New FworkHgi.HgiText()
        Me.HgiArchivoFactura = New FworkHgi.HgiArchivo()
        Me.CmdGeneraFactura = New FworkHgi.HgiBoton()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.TxtFDocI = New FworkHgi.HgiText()
        Me.TblTransaccionF = New FworkHgi.HgiComboTabla()
        Me.AvisoDespacho = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.HgiText3 = New FworkHgi.HgiText()
        Me.HgiArchivoAD = New FworkHgi.HgiArchivo()
        Me.CmdGeneraAd = New FworkHgi.HgiBoton()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiText4 = New FworkHgi.HgiText()
        Me.HgiComboTabla2 = New FworkHgi.HgiComboTabla()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiTab1.SuspendLayout()
        Me.Pedidos.SuspendLayout()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.TxtDocumentoI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Pricat.SuspendLayout()
        Me.Factura.SuspendLayout()
        CType(Me.TxtFDocF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFDocI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.AvisoDespacho.SuspendLayout()
        CType(Me.HgiText3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 12)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(687, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiTab1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 59)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(687, 427)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiTab1
        '
        Me.HgiTab1.Location = New System.Drawing.Point(3, 3)
        Me.HgiTab1.LookAndFeel.SkinName = "Black"
        Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiTab1.Name = "HgiTab1"
        Me.HgiTab1.SelectedTabPage = Me.Pedidos
        Me.HgiTab1.Size = New System.Drawing.Size(681, 412)
        Me.HgiTab1.TabIndex = 0
        Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Pricat, Me.Pedidos, Me.Factura, Me.AvisoDespacho})
        Me.HgiTab1.TabStop = False
        '
        'Pedidos
        '
        Me.Pedidos.Controls.Add(Me.HgiGroup1)
        Me.Pedidos.Controls.Add(Me.DgrDetalle)
        Me.Pedidos.Controls.Add(Me.CmdImportar)
        Me.Pedidos.Name = "Pedidos"
        Me.Pedidos.Size = New System.Drawing.Size(676, 386)
        Me.Pedidos.Text = "Pedidos"
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.Transaccion)
        Me.HgiGroup1.Controls.Add(Me.TblBodega)
        Me.HgiGroup1.Controls.Add(Me.TxtDocumentoI)
        Me.HgiGroup1.Controls.Add(Me.CmdGenerar)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel1)
        Me.HgiGroup1.Location = New System.Drawing.Point(3, 310)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = CType(1, Byte)
        Me.HgiGroup1.Size = New System.Drawing.Size(670, 73)
        Me.HgiGroup1.TabIndex = 7
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Generar Documentos"
        '
        'Transaccion
        '
        Me.Transaccion._EsConsulta = False
        Me.Transaccion._EsGrid = False
        Me.Transaccion._EsPersonaliza = False
        Me.Transaccion.BackColor = System.Drawing.Color.Transparent
        Me.Transaccion.CampoClave1 = Nothing
        Me.Transaccion.CampoDes = Nothing
        Me.Transaccion.Location = New System.Drawing.Point(6, 20)
        Me.Transaccion.MaximumSize = New System.Drawing.Size(500, 24)
        Me.Transaccion.MinimumSize = New System.Drawing.Size(150, 24)
        Me.Transaccion.Name = "Transaccion"
        Me.Transaccion.P_Edicion = CType(1, Byte)
        Me.Transaccion.P_STT = Nothing
        Me.Transaccion.P_Tooltip = Nothing
        Me.Transaccion.PReadOnly = False
        Me.Transaccion.Size = New System.Drawing.Size(389, 24)
        Me.Transaccion.TabIndex = 2
        Me.Transaccion.Tabla = "TblTransacciones"
        Me.Transaccion.titulo = "Transaccion"
        '
        'TblBodega
        '
        Me.TblBodega._EsConsulta = False
        Me.TblBodega._EsGrid = False
        Me.TblBodega._EsPersonaliza = False
        Me.TblBodega.BackColor = System.Drawing.Color.Transparent
        Me.TblBodega.CampoClave1 = Nothing
        Me.TblBodega.CampoDes = Nothing
        Me.TblBodega.Location = New System.Drawing.Point(6, 43)
        Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblBodega.MinimumSize = New System.Drawing.Size(150, 24)
        Me.TblBodega.Name = "TblBodega"
        Me.TblBodega.P_Edicion = CType(1, Byte)
        Me.TblBodega.P_STT = Nothing
        Me.TblBodega.P_Tooltip = Nothing
        Me.TblBodega.PReadOnly = False
        Me.TblBodega.Size = New System.Drawing.Size(389, 24)
        Me.TblBodega.TabIndex = 3
        Me.TblBodega.Tabla = "TblBodegas"
        Me.TblBodega.titulo = "Bodega"
        '
        'TxtDocumentoI
        '
        Me.TxtDocumentoI.EnterMoveNextControl = True
        Me.TxtDocumentoI.Location = New System.Drawing.Point(456, 20)
        Me.TxtDocumentoI.Name = "TxtDocumentoI"
        Me.TxtDocumentoI.P_Defecto = CType(0, Byte)
        Me.TxtDocumentoI.P_Edicion = CType(1, Byte)
        Me.TxtDocumentoI.P_HgiNavegar = Nothing
        Me.TxtDocumentoI.P_Muestra = True
        Me.TxtDocumentoI.P_Tabla = ""
        Me.TxtDocumentoI.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDocumentoI.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumentoI.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDocumentoI.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDocumentoI.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumentoI.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoI.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDocumentoI.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumentoI.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDocumentoI.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocumentoI.Size = New System.Drawing.Size(65, 20)
        Me.TxtDocumentoI.TabIndex = 5
        Me.TxtDocumentoI.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'CmdGenerar
        '
        Me.CmdGenerar.Location = New System.Drawing.Point(437, 46)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.P_Edicion = CType(1, Byte)
        Me.CmdGenerar.Size = New System.Drawing.Size(84, 25)
        Me.CmdGenerar.TabIndex = 6
        Me.CmdGenerar.Text = "Generar"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(398, 20)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(37, 20)
        Me.HgiLabel1.TabIndex = 4
        Me.HgiLabel1.Text = "Doc. Ini"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 3)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(503, 140)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 0
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'CmdImportar
        '
        Me.CmdImportar.Location = New System.Drawing.Point(564, 280)
        Me.CmdImportar.Name = "CmdImportar"
        Me.CmdImportar.Size = New System.Drawing.Size(109, 24)
        Me.CmdImportar.TabIndex = 1
        Me.CmdImportar.Text = "Importar Pedidos"
        '
        'Pricat
        '
        Me.Pricat.Controls.Add(Me.HgiArchivoPriCat)
        Me.Pricat.Controls.Add(Me.CmdGeneraProcat)
        Me.Pricat.Controls.Add(Me.TblLineas)
        Me.Pricat.Name = "Pricat"
        Me.Pricat.Size = New System.Drawing.Size(676, 386)
        Me.Pricat.Text = "PriCat"
        '
        'HgiArchivoPriCat
        '
        Me.HgiArchivoPriCat.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (" & _
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
        Me.HgiArchivoPriCat.EsCopia = False
        Me.HgiArchivoPriCat.Location = New System.Drawing.Point(6, 44)
        Me.HgiArchivoPriCat.Name = "HgiArchivoPriCat"
        Me.HgiArchivoPriCat.Size = New System.Drawing.Size(280, 20)
        Me.HgiArchivoPriCat.TabIndex = 49
        Me.HgiArchivoPriCat.TipoDialogo = CType(1, Byte)
        Me.HgiArchivoPriCat.Titulo = "Archivo"
        '
        'CmdGeneraProcat
        '
        Me.CmdGeneraProcat.Location = New System.Drawing.Point(311, 44)
        Me.CmdGeneraProcat.Name = "CmdGeneraProcat"
        Me.CmdGeneraProcat.Oculta = False
        Me.CmdGeneraProcat.P_Edicion = CType(1, Byte)
        Me.CmdGeneraProcat.Size = New System.Drawing.Size(84, 28)
        Me.CmdGeneraProcat.TabIndex = 48
        Me.CmdGeneraProcat.Text = "Generar"
        '
        'TblLineas
        '
        Me.TblLineas._EsConsulta = True
        Me.TblLineas._EsGrid = False
        Me.TblLineas._EsPersonaliza = False
        Me.TblLineas.BackColor = System.Drawing.Color.Transparent
        Me.TblLineas.CampoClave1 = Nothing
        Me.TblLineas.CampoDes = Nothing
        Me.TblLineas.Location = New System.Drawing.Point(6, 18)
        Me.TblLineas.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblLineas.MinimumSize = New System.Drawing.Size(150, 24)
        Me.TblLineas.Name = "TblLineas"
        Me.TblLineas.P_Edicion = CType(1, Byte)
        Me.TblLineas.P_STT = Nothing
        Me.TblLineas.P_Tooltip = Nothing
        Me.TblLineas.PReadOnly = False
        Me.TblLineas.Size = New System.Drawing.Size(389, 24)
        Me.TblLineas.TabIndex = 45
        Me.TblLineas.Tabla = "TblLineas"
        Me.TblLineas.titulo = "Linea"
        '
        'Factura
        '
        Me.Factura.Controls.Add(Me.HgiLabel3)
        Me.Factura.Controls.Add(Me.TxtFDocF)
        Me.Factura.Controls.Add(Me.HgiArchivoFactura)
        Me.Factura.Controls.Add(Me.CmdGeneraFactura)
        Me.Factura.Controls.Add(Me.HgiLabel2)
        Me.Factura.Controls.Add(Me.TxtFDocI)
        Me.Factura.Controls.Add(Me.TblTransaccionF)
        Me.Factura.Name = "Factura"
        Me.Factura.Size = New System.Drawing.Size(676, 386)
        Me.Factura.Text = "Factura"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(395, 42)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(39, 20)
        Me.HgiLabel3.TabIndex = 53
        Me.HgiLabel3.Text = "Doc. Fin"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtFDocF
        '
        Me.TxtFDocF.EnterMoveNextControl = True
        Me.TxtFDocF.Location = New System.Drawing.Point(453, 42)
        Me.TxtFDocF.Name = "TxtFDocF"
        Me.TxtFDocF.P_Defecto = CType(0, Byte)
        Me.TxtFDocF.P_Edicion = CType(1, Byte)
        Me.TxtFDocF.P_HgiNavegar = Nothing
        Me.TxtFDocF.P_Muestra = True
        Me.TxtFDocF.P_Tabla = ""
        Me.TxtFDocF.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtFDocF.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtFDocF.Properties.Appearance.Options.UseBackColor = True
        Me.TxtFDocF.Properties.Appearance.Options.UseForeColor = True
        Me.TxtFDocF.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtFDocF.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFDocF.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtFDocF.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtFDocF.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtFDocF.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtFDocF.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtFDocF.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtFDocF.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtFDocF.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtFDocF.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtFDocF.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFDocF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtFDocF.Size = New System.Drawing.Size(65, 20)
        Me.TxtFDocF.TabIndex = 54
        Me.TxtFDocF.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiArchivoFactura
        '
        Me.HgiArchivoFactura.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (" & _
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
        Me.HgiArchivoFactura.EsCopia = False
        Me.HgiArchivoFactura.Location = New System.Drawing.Point(3, 42)
        Me.HgiArchivoFactura.Name = "HgiArchivoFactura"
        Me.HgiArchivoFactura.Size = New System.Drawing.Size(280, 20)
        Me.HgiArchivoFactura.TabIndex = 52
        Me.HgiArchivoFactura.TipoDialogo = CType(1, Byte)
        Me.HgiArchivoFactura.Titulo = "Archivo"
        '
        'CmdGeneraFactura
        '
        Me.CmdGeneraFactura.Location = New System.Drawing.Point(434, 78)
        Me.CmdGeneraFactura.Name = "CmdGeneraFactura"
        Me.CmdGeneraFactura.Oculta = False
        Me.CmdGeneraFactura.P_Edicion = CType(1, Byte)
        Me.CmdGeneraFactura.Size = New System.Drawing.Size(84, 28)
        Me.CmdGeneraFactura.TabIndex = 48
        Me.CmdGeneraFactura.Text = "Generar"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(395, 18)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(37, 20)
        Me.HgiLabel2.TabIndex = 46
        Me.HgiLabel2.Text = "Doc. Ini"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtFDocI
        '
        Me.TxtFDocI.EnterMoveNextControl = True
        Me.TxtFDocI.Location = New System.Drawing.Point(453, 18)
        Me.TxtFDocI.Name = "TxtFDocI"
        Me.TxtFDocI.P_Defecto = CType(0, Byte)
        Me.TxtFDocI.P_Edicion = CType(1, Byte)
        Me.TxtFDocI.P_HgiNavegar = Nothing
        Me.TxtFDocI.P_Muestra = True
        Me.TxtFDocI.P_Tabla = ""
        Me.TxtFDocI.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtFDocI.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtFDocI.Properties.Appearance.Options.UseBackColor = True
        Me.TxtFDocI.Properties.Appearance.Options.UseForeColor = True
        Me.TxtFDocI.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtFDocI.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFDocI.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtFDocI.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtFDocI.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtFDocI.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtFDocI.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtFDocI.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtFDocI.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtFDocI.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtFDocI.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtFDocI.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFDocI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtFDocI.Size = New System.Drawing.Size(65, 20)
        Me.TxtFDocI.TabIndex = 47
        Me.TxtFDocI.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblTransaccionF
        '
        Me.TblTransaccionF._EsConsulta = False
        Me.TblTransaccionF._EsGrid = False
        Me.TblTransaccionF._EsPersonaliza = False
        Me.TblTransaccionF.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccionF.CampoClave1 = Nothing
        Me.TblTransaccionF.CampoDes = Nothing
        Me.TblTransaccionF.Location = New System.Drawing.Point(3, 18)
        Me.TblTransaccionF.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTransaccionF.MinimumSize = New System.Drawing.Size(150, 24)
        Me.TblTransaccionF.Name = "TblTransaccionF"
        Me.TblTransaccionF.P_Edicion = CType(1, Byte)
        Me.TblTransaccionF.P_STT = Nothing
        Me.TblTransaccionF.P_Tooltip = Nothing
        Me.TblTransaccionF.PReadOnly = False
        Me.TblTransaccionF.Size = New System.Drawing.Size(389, 24)
        Me.TblTransaccionF.TabIndex = 45
        Me.TblTransaccionF.Tabla = "TblTransacciones"
        Me.TblTransaccionF.titulo = "Transaccion"
        '
        'AvisoDespacho
        '
        Me.AvisoDespacho.Controls.Add(Me.HgiLabel4)
        Me.AvisoDespacho.Controls.Add(Me.HgiText3)
        Me.AvisoDespacho.Controls.Add(Me.HgiArchivoAD)
        Me.AvisoDespacho.Controls.Add(Me.CmdGeneraAd)
        Me.AvisoDespacho.Controls.Add(Me.HgiLabel5)
        Me.AvisoDespacho.Controls.Add(Me.HgiText4)
        Me.AvisoDespacho.Controls.Add(Me.HgiComboTabla2)
        Me.AvisoDespacho.Name = "AvisoDespacho"
        Me.AvisoDespacho.PageVisible = False
        Me.AvisoDespacho.Size = New System.Drawing.Size(676, 386)
        Me.AvisoDespacho.Text = "Aviso de Despacho"
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(399, 30)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = CType(1, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(39, 20)
        Me.HgiLabel4.TabIndex = 60
        Me.HgiLabel4.Text = "Doc. Fin"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiText3
        '
        Me.HgiText3.EnterMoveNextControl = True
        Me.HgiText3.Location = New System.Drawing.Point(457, 30)
        Me.HgiText3.Name = "HgiText3"
        Me.HgiText3.P_Defecto = CType(0, Byte)
        Me.HgiText3.P_Edicion = CType(1, Byte)
        Me.HgiText3.P_HgiNavegar = Nothing
        Me.HgiText3.P_Muestra = True
        Me.HgiText3.P_Tabla = ""
        Me.HgiText3.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText3.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText3.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText3.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText3.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText3.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText3.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText3.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText3.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText3.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText3.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText3.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText3.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText3.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText3.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText3.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText3.Size = New System.Drawing.Size(65, 20)
        Me.HgiText3.TabIndex = 61
        Me.HgiText3.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiArchivoAD
        '
        Me.HgiArchivoAD.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (" & _
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
        Me.HgiArchivoAD.EsCopia = False
        Me.HgiArchivoAD.Location = New System.Drawing.Point(7, 30)
        Me.HgiArchivoAD.Name = "HgiArchivoAD"
        Me.HgiArchivoAD.Size = New System.Drawing.Size(280, 20)
        Me.HgiArchivoAD.TabIndex = 59
        Me.HgiArchivoAD.TipoDialogo = CType(1, Byte)
        Me.HgiArchivoAD.Titulo = "Archivo"
        '
        'CmdGeneraAd
        '
        Me.CmdGeneraAd.Location = New System.Drawing.Point(438, 66)
        Me.CmdGeneraAd.Name = "CmdGeneraAd"
        Me.CmdGeneraAd.Oculta = False
        Me.CmdGeneraAd.P_Edicion = CType(1, Byte)
        Me.CmdGeneraAd.Size = New System.Drawing.Size(84, 28)
        Me.CmdGeneraAd.TabIndex = 58
        Me.CmdGeneraAd.Text = "Generar"
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(399, 6)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = CType(1, Byte)
        Me.HgiLabel5.Size = New System.Drawing.Size(37, 20)
        Me.HgiLabel5.TabIndex = 56
        Me.HgiLabel5.Text = "Doc. Ini"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiText4
        '
        Me.HgiText4.EnterMoveNextControl = True
        Me.HgiText4.Location = New System.Drawing.Point(457, 6)
        Me.HgiText4.Name = "HgiText4"
        Me.HgiText4.P_Defecto = CType(0, Byte)
        Me.HgiText4.P_Edicion = CType(1, Byte)
        Me.HgiText4.P_HgiNavegar = Nothing
        Me.HgiText4.P_Muestra = True
        Me.HgiText4.P_Tabla = ""
        Me.HgiText4.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText4.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText4.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText4.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText4.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText4.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText4.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText4.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText4.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText4.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText4.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText4.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText4.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText4.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText4.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText4.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText4.Size = New System.Drawing.Size(65, 20)
        Me.HgiText4.TabIndex = 57
        Me.HgiText4.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiComboTabla2
        '
        Me.HgiComboTabla2._EsConsulta = False
        Me.HgiComboTabla2._EsGrid = False
        Me.HgiComboTabla2._EsPersonaliza = False
        Me.HgiComboTabla2.BackColor = System.Drawing.Color.Transparent
        Me.HgiComboTabla2.CampoClave1 = Nothing
        Me.HgiComboTabla2.CampoDes = Nothing
        Me.HgiComboTabla2.Location = New System.Drawing.Point(7, 6)
        Me.HgiComboTabla2.MaximumSize = New System.Drawing.Size(500, 24)
        Me.HgiComboTabla2.MinimumSize = New System.Drawing.Size(150, 24)
        Me.HgiComboTabla2.Name = "HgiComboTabla2"
        Me.HgiComboTabla2.P_Edicion = CType(1, Byte)
        Me.HgiComboTabla2.P_STT = Nothing
        Me.HgiComboTabla2.P_Tooltip = Nothing
        Me.HgiComboTabla2.PReadOnly = False
        Me.HgiComboTabla2.Size = New System.Drawing.Size(389, 24)
        Me.HgiComboTabla2.TabIndex = 55
        Me.HgiComboTabla2.Tabla = "TblTransacciones"
        Me.HgiComboTabla2.titulo = "Transaccion"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'FrmEdi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEdi"
        Me.Text = "EDI"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiTab1.ResumeLayout(False)
        Me.Pedidos.ResumeLayout(False)
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup1.PerformLayout()
        CType(Me.TxtDocumentoI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Pricat.ResumeLayout(False)
        Me.Factura.ResumeLayout(False)
        Me.Factura.PerformLayout()
        CType(Me.TxtFDocF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFDocI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.AvisoDespacho.ResumeLayout(False)
        Me.AvisoDespacho.PerformLayout()
        CType(Me.HgiText3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents CmdImportar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents HgiTab1 As FworkHgi.HgiTab
    Friend WithEvents Pedidos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents Factura As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents AvisoDespacho As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents Pricat As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtDocumentoI As FworkHgi.HgiText
    Friend WithEvents Transaccion As FworkHgi.HgiComboTabla
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Friend WithEvents CmdGeneraProcat As FworkHgi.HgiBoton
    Friend WithEvents TblLineas As FworkHgi.HgiComboTabla
    Friend WithEvents CmdGeneraFactura As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtFDocI As FworkHgi.HgiText
    Friend WithEvents TblTransaccionF As FworkHgi.HgiComboTabla
    Friend WithEvents HgiArchivoPriCat As FworkHgi.HgiArchivo
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents TxtFDocF As FworkHgi.HgiText
    Friend WithEvents HgiArchivoFactura As FworkHgi.HgiArchivo
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents HgiText3 As FworkHgi.HgiText
    Friend WithEvents HgiArchivoAD As FworkHgi.HgiArchivo
    Friend WithEvents CmdGeneraAd As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents HgiText4 As FworkHgi.HgiText
    Friend WithEvents HgiComboTabla2 As FworkHgi.HgiComboTabla
    Friend WithEvents TblBodega As FworkHgi.HgiComboTabla
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
End Class
