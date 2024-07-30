<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmITributarios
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
		Me.components = New System.ComponentModel.Container()
		Dim DxPopupMenu1 As DevExpress.Utils.Menu.DXPopupMenu = New DevExpress.Utils.Menu.DXPopupMenu()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmITributarios))
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.Intervalo = New FworkHgi.IntervaloReporte()
		Me.HgiImprimir = New FworkHgi.HgiImprimir()
		Me.ChkFiltro1 = New FworkHgi.HgiCheck()
		Me.GBInforme = New System.Windows.Forms.GroupBox()
		Me.Informe = New FworkHgi.HgiInforme()
		Me.GroupBox1 = New System.Windows.Forms.GroupBox()
		Me.TblCuentaF = New FworkHgi.HgiComboTabla()
		Me.TblCuentaI = New FworkHgi.HgiComboTabla()
		Me.TxtCiudadYFecha = New FworkHgi.HgiMemoText()
		Me.LblFirma = New FworkHgi.HgiLabel()
		Me.TxtTexto3 = New FworkHgi.HgiMemoText()
		Me.GroupBox2 = New System.Windows.Forms.GroupBox()
		Me.TxtTexto2 = New FworkHgi.HgiMemoText()
		Me.TxtTexto1 = New FworkHgi.HgiMemoText()
		Me.GrupoReporte = New FworkHgi.GruposReporte()
		Me.ColeccionImagenes = New DevExpress.Utils.ImageCollection(Me.components)
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GBInforme.SuspendLayout()
		Me.GroupBox1.SuspendLayout()
		CType(Me.TxtCiudadYFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTexto3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GroupBox2.SuspendLayout()
		CType(Me.TxtTexto2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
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
		Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(720, 35)
		Me.PanelTitulo.TabIndex = 2
		'
		'LblTitulo
		'
		Me.LblTitulo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LblTitulo.Location = New System.Drawing.Point(290, 10)
		Me.LblTitulo.Name = "LblTitulo"
		Me.LblTitulo.Size = New System.Drawing.Size(247, 13)
		Me.LblTitulo.TabIndex = 0
		Me.LblTitulo.Text = "Titulo"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.Intervalo)
		Me.PanelPpal.Controls.Add(Me.HgiImprimir)
		Me.PanelPpal.Controls.Add(Me.ChkFiltro1)
		Me.PanelPpal.Controls.Add(Me.GBInforme)
		Me.PanelPpal.Controls.Add(Me.GroupBox1)
		Me.PanelPpal.Controls.Add(Me.GroupBox2)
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
		Me.PanelPpal.Location = New System.Drawing.Point(0, 35)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(720, 380)
		Me.PanelPpal.TabIndex = 3
		'
		'Intervalo
		'
		Me.Intervalo.Location = New System.Drawing.Point(8, 275)
		Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MuestraHora = False
		Me.Intervalo.Name = "Intervalo"
		Me.Intervalo.Size = New System.Drawing.Size(178, 85)
		Me.Intervalo.TabIndex = 7
		'
		'HgiImprimir
		'
		Me.HgiImprimir.AllowDrop = True
		DxPopupMenu1.BeginGroup = False
		DxPopupMenu1.Caption = ""
		DxPopupMenu1.Enabled = True
		DxPopupMenu1.Image = Nothing
		DxPopupMenu1.ImageDisabled = Nothing
		DxPopupMenu1.IsRightToLeft = False
		DxPopupMenu1.LargeImage = Nothing
		DxPopupMenu1.LargeImageDisabled = Nothing
		DxPopupMenu1.OwnerPopup = Nothing
		DxPopupMenu1.Priority = DevExpress.Utils.Menu.DXMenuItemPriority.Normal
		DxPopupMenu1.Shortcut = System.Windows.Forms.Shortcut.None
		DxPopupMenu1.SuperTip = Nothing
		DxPopupMenu1.Tag = Nothing
		DxPopupMenu1.Visible = True
        Me.HgiImprimir.Image = CType(resources.GetObject("HgiImprimir.Image"), System.Drawing.Image)
		Me.HgiImprimir.ImeMode = System.Windows.Forms.ImeMode.Close
		Me.HgiImprimir.Location = New System.Drawing.Point(608, 324)
		Me.HgiImprimir.Name = "HgiImprimir"
		Me.HgiImprimir.Size = New System.Drawing.Size(97, 30)
		Me.HgiImprimir.TabIndex = 6
		Me.HgiImprimir.Text = "Generar"
		'
		'ChkFiltro1
		'
		Me.ChkFiltro1.DeshabilitaM = True
		Me.ChkFiltro1.Location = New System.Drawing.Point(600, 275)
		Me.ChkFiltro1.Name = "ChkFiltro1"
		Me.ChkFiltro1.P_Edicion = CType(1, Byte)
		Me.ChkFiltro1.Properties.AutoHeight = False
		Me.ChkFiltro1.Properties.AutoWidth = True
		Me.ChkFiltro1.Properties.Caption = "Filtro 1"
		Me.ChkFiltro1.Size = New System.Drawing.Size(55, 19)
		Me.ChkFiltro1.TabIndex = 5
		Me.ChkFiltro1.Visible = False
		'
		'GBInforme
		'
		Me.GBInforme.Controls.Add(Me.Informe)
		Me.GBInforme.Location = New System.Drawing.Point(10, 3)
		Me.GBInforme.Name = "GBInforme"
		Me.GBInforme.Size = New System.Drawing.Size(700, 88)
		Me.GBInforme.TabIndex = 0
		Me.GBInforme.TabStop = False
		Me.GBInforme.Text = "Seleccion del informe"
		'
		'Informe
		'
		Me.Informe.Dock = System.Windows.Forms.DockStyle.Fill
		Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Informe.Location = New System.Drawing.Point(3, 17)
		Me.Informe.Name = "Informe"
		Me.Informe.P_Funcion = CType(0, Byte)
		Me.Informe.Size = New System.Drawing.Size(694, 68)
		Me.Informe.TabIndex = 0
		'
		'GroupBox1
		'
		Me.GroupBox1.Controls.Add(Me.TblCuentaF)
		Me.GroupBox1.Controls.Add(Me.TblCuentaI)
		Me.GroupBox1.Controls.Add(Me.TxtCiudadYFecha)
		Me.GroupBox1.Controls.Add(Me.LblFirma)
		Me.GroupBox1.Controls.Add(Me.TxtTexto3)
		Me.GroupBox1.Location = New System.Drawing.Point(187, 270)
		Me.GroupBox1.Name = "GroupBox1"
		Me.GroupBox1.Size = New System.Drawing.Size(412, 90)
		Me.GroupBox1.TabIndex = 2
		Me.GroupBox1.TabStop = False
		Me.GroupBox1.Text = "Opciones"
		'
		'TblCuentaF
		'
		Me.TblCuentaF._EsConsulta = True
		Me.TblCuentaF._EsGrid = False
		Me.TblCuentaF._EsPersonaliza = False
		Me.TblCuentaF._EsTactil = False
		Me.TblCuentaF.BackColor = System.Drawing.Color.Transparent
		Me.TblCuentaF.CampoClave1 = Nothing
		Me.TblCuentaF.CampoDes = Nothing
		Me.TblCuentaF.Location = New System.Drawing.Point(9, 64)
		Me.TblCuentaF.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCuentaF.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCuentaF.Name = "TblCuentaF"
		Me.TblCuentaF.P_Edicion = CType(1, Byte)
		Me.TblCuentaF.P_STT = Nothing
		Me.TblCuentaF.P_Tooltip = Nothing
		Me.TblCuentaF.PReadOnly = False
		Me.TblCuentaF.Size = New System.Drawing.Size(399, 20)
		Me.TblCuentaF.TabIndex = 6
		Me.TblCuentaF.Tabla = "TblPlanContable"
		Me.TblCuentaF.titulo = "Hasta"
		Me.TblCuentaF.Visible = False
		'
		'TblCuentaI
		'
		Me.TblCuentaI._EsConsulta = True
		Me.TblCuentaI._EsGrid = False
		Me.TblCuentaI._EsPersonaliza = False
		Me.TblCuentaI._EsTactil = False
		Me.TblCuentaI.BackColor = System.Drawing.Color.Transparent
		Me.TblCuentaI.CampoClave1 = Nothing
		Me.TblCuentaI.CampoDes = Nothing
		Me.TblCuentaI.Location = New System.Drawing.Point(9, 44)
		Me.TblCuentaI.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCuentaI.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCuentaI.Name = "TblCuentaI"
		Me.TblCuentaI.P_Edicion = CType(1, Byte)
		Me.TblCuentaI.P_STT = Nothing
		Me.TblCuentaI.P_Tooltip = Nothing
		Me.TblCuentaI.PReadOnly = False
		Me.TblCuentaI.Size = New System.Drawing.Size(400, 20)
		Me.TblCuentaI.TabIndex = 5
		Me.TblCuentaI.Tabla = "TblPlanContable"
		Me.TblCuentaI.titulo = "Desde"
		Me.TblCuentaI.Visible = False
		'
		'TxtCiudadYFecha
		'
		Me.TxtCiudadYFecha.Location = New System.Drawing.Point(218, 16)
		Me.TxtCiudadYFecha.Name = "TxtCiudadYFecha"
		Me.TxtCiudadYFecha.P_Defecto = CType(0, Byte)
		Me.TxtCiudadYFecha.P_HgiNavegar = Nothing
		Me.TxtCiudadYFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCiudadYFecha.Properties.LinesCount = 6
		Me.TxtCiudadYFecha.Size = New System.Drawing.Size(189, 24)
		Me.TxtCiudadYFecha.TabIndex = 4
		Me.TxtCiudadYFecha.Visible = False
		'
		'LblFirma
		'
		Me.LblFirma.Location = New System.Drawing.Point(6, 16)
		Me.LblFirma.Name = "LblFirma"
		Me.LblFirma.P_Defecto = CType(0, Byte)
		Me.LblFirma.P_Edicion = CType(1, Byte)
		Me.LblFirma.Size = New System.Drawing.Size(33, 13)
		Me.LblFirma.TabIndex = 3
		Me.LblFirma.Text = "Textos"
		Me.LblFirma.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblFirma.Visible = False
		'
		'TxtTexto3
		'
		Me.TxtTexto3.Location = New System.Drawing.Point(51, 16)
		Me.TxtTexto3.Name = "TxtTexto3"
		Me.TxtTexto3.P_Defecto = CType(0, Byte)
		Me.TxtTexto3.P_HgiNavegar = Nothing
		Me.TxtTexto3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTexto3.Properties.LinesCount = 6
		Me.TxtTexto3.Size = New System.Drawing.Size(153, 24)
		Me.TxtTexto3.TabIndex = 2
		Me.TxtTexto3.Visible = False
		'
		'GroupBox2
		'
		Me.GroupBox2.Controls.Add(Me.TxtTexto2)
		Me.GroupBox2.Controls.Add(Me.TxtTexto1)
		Me.GroupBox2.Controls.Add(Me.GrupoReporte)
		Me.GroupBox2.Location = New System.Drawing.Point(10, 96)
		Me.GroupBox2.Name = "GroupBox2"
		Me.GroupBox2.Size = New System.Drawing.Size(700, 168)
		Me.GroupBox2.TabIndex = 1
		Me.GroupBox2.TabStop = False
		Me.GroupBox2.Text = "Filtros y Agrupamiento"
		'
		'TxtTexto2
		'
		Me.TxtTexto2.Location = New System.Drawing.Point(6, 123)
		Me.TxtTexto2.Name = "TxtTexto2"
		Me.TxtTexto2.P_Defecto = CType(0, Byte)
		Me.TxtTexto2.P_HgiNavegar = Nothing
		Me.TxtTexto2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTexto2.Properties.LinesCount = 6
		Me.TxtTexto2.Size = New System.Drawing.Size(505, 40)
		Me.TxtTexto2.TabIndex = 2
		Me.TxtTexto2.Visible = False
		'
		'TxtTexto1
		'
		Me.TxtTexto1.Location = New System.Drawing.Point(6, 79)
		Me.TxtTexto1.Name = "TxtTexto1"
		Me.TxtTexto1.P_Defecto = CType(0, Byte)
		Me.TxtTexto1.P_HgiNavegar = Nothing
		Me.TxtTexto1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTexto1.Properties.LinesCount = 6
		Me.TxtTexto1.Size = New System.Drawing.Size(505, 40)
		Me.TxtTexto1.TabIndex = 1
		Me.TxtTexto1.Visible = False
		'
		'GrupoReporte
		'
		Me.GrupoReporte.AutoScroll = True
		Me.GrupoReporte.Dock = System.Windows.Forms.DockStyle.Fill
		Me.GrupoReporte.Location = New System.Drawing.Point(3, 17)
		Me.GrupoReporte.Name = "GrupoReporte"
		Me.GrupoReporte.Size = New System.Drawing.Size(694, 148)
		Me.GrupoReporte.TabIndex = 0
		'
		'ColeccionImagenes
		'
		Me.ColeccionImagenes.ImageSize = New System.Drawing.Size(48, 48)
		Me.ColeccionImagenes.ImageStream = CType(resources.GetObject("ColeccionImagenes.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
		Me.ColeccionImagenes.Images.SetKeyName(0, "HGIlineas.png")
		Me.ColeccionImagenes.Images.SetKeyName(1, "HGIgrupos.png")
		Me.ColeccionImagenes.Images.SetKeyName(2, "HGIclases.png")
		Me.ColeccionImagenes.Images.SetKeyName(3, "HGItipos.png")
		Me.ColeccionImagenes.Images.SetKeyName(4, "HGIproductos.png")
		Me.ColeccionImagenes.Images.SetKeyName(5, "HGIensambles.png")
		Me.ColeccionImagenes.Images.SetKeyName(6, "HGItipostercero.png")
		Me.ColeccionImagenes.Images.SetKeyName(7, "HGIterceros.png")
		Me.ColeccionImagenes.Images.SetKeyName(8, "HGIvendedores.png")
		Me.ColeccionImagenes.Images.SetKeyName(9, "HGIbodegas.png")
		Me.ColeccionImagenes.Images.SetKeyName(10, "HGIzonas.png")
		Me.ColeccionImagenes.Images.SetKeyName(11, "HGIciudades.png")
		Me.ColeccionImagenes.Images.SetKeyName(12, "HGItarivasIVA.png")
		Me.ColeccionImagenes.Images.SetKeyName(13, "HGIRteFte.png")
		Me.ColeccionImagenes.Images.SetKeyName(14, "HGIformasdepago.png")
		Me.ColeccionImagenes.Images.SetKeyName(15, "HGIconceptosdepago.png")
		Me.ColeccionImagenes.Images.SetKeyName(16, "HGImonedas.png")
		Me.ColeccionImagenes.Images.SetKeyName(17, "HGIcambiomoneda.png")
		Me.ColeccionImagenes.Images.SetKeyName(18, "HGIunidades.png")
		Me.ColeccionImagenes.Images.SetKeyName(19, "HGIentidadesfinancieras.png")
		Me.ColeccionImagenes.Images.SetKeyName(20, "HGIbancos.png")
		Me.ColeccionImagenes.Images.SetKeyName(21, "HGIempresas.png")
		Me.ColeccionImagenes.Images.SetKeyName(22, "HGIcalendario.png")
		Me.ColeccionImagenes.Images.SetKeyName(23, "HGItransacciones.png")
		Me.ColeccionImagenes.Images.SetKeyName(24, "HGIdocumentos.png")
		Me.ColeccionImagenes.Images.SetKeyName(25, "HGIpagos.png")
		Me.ColeccionImagenes.Images.SetKeyName(26, "HGIcausaciones.png")
		Me.ColeccionImagenes.Images.SetKeyName(27, "HGItomafisica.png")
		Me.ColeccionImagenes.Images.SetKeyName(28, "HGIinventarios.png")
		Me.ColeccionImagenes.Images.SetKeyName(29, "HGIcartera.png")
		Me.ColeccionImagenes.Images.SetKeyName(30, "HGIpedidos.png")
		Me.ColeccionImagenes.Images.SetKeyName(31, "HGIdocumentos.png")
		Me.ColeccionImagenes.Images.SetKeyName(32, "HGIcartera.png")
		Me.ColeccionImagenes.Images.SetKeyName(33, "HGIinventarios.png")
		Me.ColeccionImagenes.Images.SetKeyName(34, "HGIcrm.png")
		Me.ColeccionImagenes.Images.SetKeyName(35, "HGIph.png")
		Me.ColeccionImagenes.Images.SetKeyName(36, "HGIusuarios.png")
		Me.ColeccionImagenes.Images.SetKeyName(37, "HGIpermisos.png")
		Me.ColeccionImagenes.Images.SetKeyName(38, "HGIcambioclave.png")
		Me.ColeccionImagenes.Images.SetKeyName(39, "HGIperfiles.png")
		Me.ColeccionImagenes.Images.SetKeyName(40, "HGIpermisosxperfil.png")
		Me.ColeccionImagenes.Images.SetKeyName(41, "HGIusuariosxperfil.png")
		Me.ColeccionImagenes.Images.SetKeyName(42, "HGIcerrarperiodo.png")
		Me.ColeccionImagenes.Images.SetKeyName(43, "HGIparametros.png")
		Me.ColeccionImagenes.Images.SetKeyName(44, "HGIparametrosaño.png")
		Me.ColeccionImagenes.Images.SetKeyName(45, "HGIformatos.png")
		Me.ColeccionImagenes.Images.SetKeyName(46, "HGIauditorias.png")
		Me.ColeccionImagenes.Images.SetKeyName(47, "HGIicontable.png")
		Me.ColeccionImagenes.Images.SetKeyName(48, "HGIextractos.png")
		Me.ColeccionImagenes.Images.SetKeyName(49, "HGIconciliación.png")
		Me.ColeccionImagenes.Images.SetKeyName(50, "HGIpagoselectronicos.png")
		Me.ColeccionImagenes.Images.SetKeyName(51, "HGIcontratos.png")
		Me.ColeccionImagenes.Images.SetKeyName(52, "HGIcasos.png")
		Me.ColeccionImagenes.Images.SetKeyName(53, "HGIconsultacasos.png")
		Me.ColeccionImagenes.Images.SetKeyName(54, "HGIagenda.png")
		Me.ColeccionImagenes.Images.SetKeyName(55, "HGIoportunidades.png")
		Me.ColeccionImagenes.Images.SetKeyName(56, "HGIestadisticas.png")
		Me.ColeccionImagenes.Images.SetKeyName(57, "HGIinmuebles.png")
		Me.ColeccionImagenes.Images.SetKeyName(58, "HGIhorarios.png")
		Me.ColeccionImagenes.Images.SetKeyName(59, "HGIfacturacion.png")
		Me.ColeccionImagenes.Images.SetKeyName(60, "HGInovedades.png")
		Me.ColeccionImagenes.Images.SetKeyName(61, "HGIgenerardocumento.png")
		Me.ColeccionImagenes.Images.SetKeyName(62, "HGIayudaGeneral.png")
		Me.ColeccionImagenes.Images.SetKeyName(63, "HGIsoporteRemoto.png")
		Me.ColeccionImagenes.Images.SetKeyName(64, "HGIacercade.png")
		Me.ColeccionImagenes.Images.SetKeyName(65, "Calculadora.png")
		Me.ColeccionImagenes.Images.SetKeyName(66, "Excell.png")
		Me.ColeccionImagenes.Images.SetKeyName(67, "IE.png")
		Me.ColeccionImagenes.Images.SetKeyName(68, "PowerPoint.png")
		Me.ColeccionImagenes.Images.SetKeyName(69, "Word.png")
		Me.ColeccionImagenes.Images.SetKeyName(70, "Conectado_.png")
		Me.ColeccionImagenes.Images.SetKeyName(71, "Fechayhora.png")
		Me.ColeccionImagenes.Images.SetKeyName(72, "UsuarioActivo.png")
		Me.ColeccionImagenes.Images.SetKeyName(73, "Version.png")
		Me.ColeccionImagenes.Images.SetKeyName(74, "IconoHGINETadmin.png")
		Me.ColeccionImagenes.Images.SetKeyName(75, "IconoHGINETCont2.png")
		Me.ColeccionImagenes.Images.SetKeyName(76, "Salir.png")
		Me.ColeccionImagenes.Images.SetKeyName(77, "Excell.png")
		Me.ColeccionImagenes.Images.SetKeyName(78, "PowerPoint.png")
		Me.ColeccionImagenes.Images.SetKeyName(79, "Word.png")
		Me.ColeccionImagenes.Images.SetKeyName(80, "CambioPeriodo.png")
		Me.ColeccionImagenes.Images.SetKeyName(81, "CerrarPeriodo.png")
		Me.ColeccionImagenes.Images.SetKeyName(82, "AbrirPeriodo.png")
		Me.ColeccionImagenes.Images.SetKeyName(83, "HGIcerrarperiodo.png")
		Me.ColeccionImagenes.Images.SetKeyName(84, "IconoHGINETnomi.png")
		Me.ColeccionImagenes.Images.SetKeyName(85, "HGIestaciones.png")
		Me.ColeccionImagenes.Images.SetKeyName(86, "LogoCompanias.png")
		Me.ColeccionImagenes.Images.SetKeyName(87, "HGImaestros.png")
		Me.ColeccionImagenes.Images.SetKeyName(88, "HGIcasos.png")
		Me.ColeccionImagenes.Images.SetKeyName(89, "HGIconsultacasos.png")
		Me.ColeccionImagenes.Images.SetKeyName(90, "HGIagenda.png")
		Me.ColeccionImagenes.Images.SetKeyName(91, "HGIareas.png")
		Me.ColeccionImagenes.Images.SetKeyName(92, "HGItiposdeevento.png")
		Me.ColeccionImagenes.Images.SetKeyName(93, "HGIactividades.png")
		Me.ColeccionImagenes.Images.SetKeyName(94, "HGIdiagnostico.png")
		Me.ColeccionImagenes.Images.SetKeyName(95, "HGIestado.png")
		Me.ColeccionImagenes.Images.SetKeyName(96, "HGIreferencias.png")
		Me.ColeccionImagenes.Images.SetKeyName(97, "HGIcausa.png")
		Me.ColeccionImagenes.Images.SetKeyName(98, "HGIterceros.png")
		Me.ColeccionImagenes.Images.SetKeyName(99, "HGIcopiaBD.png")
		Me.ColeccionImagenes.Images.SetKeyName(100, "HGICerrarPeriodo.png")
		Me.ColeccionImagenes.Images.SetKeyName(101, "HGIiconsultas.png")
		Me.ColeccionImagenes.Images.SetKeyName(102, "hammer.ico")
		Me.ColeccionImagenes.Images.SetKeyName(103, "16 (Edit).ico")
		Me.ColeccionImagenes.Images.SetKeyName(104, "HGImovimiento.png")
		Me.ColeccionImagenes.Images.SetKeyName(105, "HGIarchivos.png")
		Me.ColeccionImagenes.Images.SetKeyName(106, "HGItransportedatos.png")
		Me.ColeccionImagenes.Images.SetKeyName(107, "HGIactivardocumentos_.png")
		Me.ColeccionImagenes.Images.SetKeyName(108, "HGIasignarprecios.png")
		Me.ColeccionImagenes.Images.SetKeyName(109, "HGIgenerapedido.png")
		Me.ColeccionImagenes.Images.SetKeyName(110, "HGIadmonturno.png")
		Me.ColeccionImagenes.Images.SetKeyName(111, "HGIacciones.png")
		Me.ColeccionImagenes.Images.SetKeyName(112, "HGIversiones.png")
		Me.ColeccionImagenes.Images.SetKeyName(113, "HGIcompetidores.png")
		Me.ColeccionImagenes.Images.SetKeyName(114, "HGIfuentes.png")
		Me.ColeccionImagenes.Images.SetKeyName(115, "HGIresultados.png")
		Me.ColeccionImagenes.Images.SetKeyName(116, "HGImarcas_ref.png")
		Me.ColeccionImagenes.Images.SetKeyName(117, "HGIlineas_ref.png")
		Me.ColeccionImagenes.Images.SetKeyName(118, "HGIniveles.png")
		Me.ColeccionImagenes.Images.SetKeyName(119, "HGIexcel.png")
		Me.ColeccionImagenes.Images.SetKeyName(120, "HGIgestion_doc3.png")
		Me.ColeccionImagenes.Images.SetKeyName(121, "HGIclases.png")
		Me.ColeccionImagenes.Images.SetKeyName(122, "HGItipos.png")
		Me.ColeccionImagenes.Images.SetKeyName(123, "HGICRM.png")
		Me.ColeccionImagenes.Images.SetKeyName(124, "HGIcargarpagos.png")
		Me.ColeccionImagenes.Images.SetKeyName(125, "HGIparametros1_maestros.png")
		Me.ColeccionImagenes.Images.SetKeyName(126, "HGIparametros1_terceros.png")
		Me.ColeccionImagenes.Images.SetKeyName(127, "HGIparametros2_canal.png")
		Me.ColeccionImagenes.Images.SetKeyName(128, "HGIpresupuesto.png")
		Me.ColeccionImagenes.Images.SetKeyName(129, "HGIbarrios.png")
		Me.ColeccionImagenes.Images.SetKeyName(130, "HGIsectores.png")
		Me.ColeccionImagenes.Images.SetKeyName(131, "HGIcargos.png")
		Me.ColeccionImagenes.Images.SetKeyName(132, "HGIactividad_economica.png")
		Me.ColeccionImagenes.Images.SetKeyName(133, "HGIparametrosT.png")
		Me.ColeccionImagenes.Images.SetKeyName(134, "HGIparametrosM.png")
		Me.ColeccionImagenes.Images.SetKeyName(135, "HGIindicadores.png")
		Me.ColeccionImagenes.Images.SetKeyName(136, "HGImediciones.png")
		Me.ColeccionImagenes.Images.SetKeyName(138, "hgitesoreria.png")
		Me.ColeccionImagenes.Images.SetKeyName(139, "HGIcostos.png")
		Me.ColeccionImagenes.Images.SetKeyName(140, "HGIgestioncorreos.png")
		Me.ColeccionImagenes.Images.SetKeyName(141, "HGImovimientosdecaja.png")
		Me.ColeccionImagenes.Images.SetKeyName(142, "HGIprogramacionPagos.png")
		Me.ColeccionImagenes.Images.SetKeyName(143, "HGIrangoIntereses.png")
		Me.ColeccionImagenes.Images.SetKeyName(144, "HGIformatos.png")
		Me.ColeccionImagenes.Images.SetKeyName(145, "HGIimpuesto1.png")
		Me.ColeccionImagenes.Images.SetKeyName(146, "HGIgenerales.png")
		Me.ColeccionImagenes.Images.SetKeyName(147, "HGIAbrirPeriodo.png")
		Me.ColeccionImagenes.Images.SetKeyName(148, "040-scaner.ico")
		Me.ColeccionImagenes.Images.SetKeyName(149, "16 (Print preview).ico")
		'
		'FrmITributarios
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(730, 496)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Name = "FrmITributarios"
		Me.Text = "Informes Tributarios"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelPpal.ResumeLayout(False)
		CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GBInforme.ResumeLayout(False)
		Me.GroupBox1.ResumeLayout(False)
		Me.GroupBox1.PerformLayout()
		CType(Me.TxtCiudadYFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTexto3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GroupBox2.ResumeLayout(False)
		CType(Me.TxtTexto2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTexto1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
    Public WithEvents Informe As FworkHgi.HgiInforme
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TblCuentaF As FworkHgi.HgiComboTabla
    Friend WithEvents TblCuentaI As FworkHgi.HgiComboTabla
    Friend WithEvents TxtCiudadYFecha As FworkHgi.HgiMemoText
    Friend WithEvents LblFirma As FworkHgi.HgiLabel
	Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Public WithEvents GrupoReporte As FworkHgi.GruposReporte
    Public WithEvents TxtTexto2 As FworkHgi.HgiMemoText
    Public WithEvents TxtTexto1 As FworkHgi.HgiMemoText
    Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
    Public WithEvents ColeccionImagenes As DevExpress.Utils.ImageCollection
	Friend WithEvents HgiImprimir As FworkHgi.HgiImprimir
	Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
	Public WithEvents TxtTexto3 As FworkHgi.HgiMemoText

End Class
