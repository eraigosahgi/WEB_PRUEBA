Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmListaChequeo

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmListaChequeo))
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.TxtReferencia = New FworkHgi.HgiText()
        Me.LblReferencia = New FworkHgi.HgiLabel()
        Me.HgiGroup4 = New FworkHgi.HgiGroup()
        Me.TblProdParametro1 = New FworkHgi.HgiComboTabla()
        Me.TxtNotas = New FworkHgi.HgiMemoText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtOtrasCarac = New FworkHgi.HgiMemoText()
        Me.HgiLabel24 = New FworkHgi.HgiLabel()
        Me.LblReferencia1 = New FworkHgi.HgiLabel()
        Me.TxtReferencia2 = New FworkHgi.HgiText()
        Me.PanelBotones = New DevExpress.XtraEditors.PanelControl()
        Me.CmdImprimirTraslado = New FworkHgi.HgiBoton()
        Me.CmdImprimir = New FworkHgi.HgiBoton()
        Me.CmdEliminar = New FworkHgi.HgiBoton()
        Me.CmdGrabar = New FworkHgi.HgiBoton()
        Me.DgrListaChequeo = New FworkHgi.HgiGrid()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.DgrDetCasos = New FworkHgi.HgiGrid()
        Me.LblNumCaso = New FworkHgi.HgiLabel()
        Me.Group2Casos = New System.Windows.Forms.GroupBox()
        Me.TblEnviar = New FworkHgi.HgiComboTabla()
        Me.Detalle = New FworkHgi.HgiMemoText()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.TblActividad = New FworkHgi.HgiComboTabla()
        Me.CmdActualizar = New DevExpress.XtraEditors.SimpleButton()
        Me.CmdNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.Group1Casos = New System.Windows.Forms.GroupBox()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.CboEnvio = New FworkHgi.HgiComboMultiple()
        Me.CmdActualizaCaso = New DevExpress.XtraEditors.SimpleButton()
        Me.TblTipoC = New FworkHgi.HgiComboTabla()
        Me.TblNivelC = New FworkHgi.HgiComboTabla()
        Me.TblEstadoC = New FworkHgi.HgiComboTabla()
        Me.TblTrasportador = New FworkHgi.HgiComboTabla()
        Me.TblBodega = New FworkHgi.HgiComboTabla()
        Me.TxtNGuia = New FworkHgi.HgiText()
        Me.LblNGuia = New FworkHgi.HgiLabel()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.LblFecha = New FworkHgi.HgiLabel()
        Me.LblContacto = New FworkHgi.HgiLabel()
        Me.TxtContacto = New FworkHgi.HgiText()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtReferencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup4.SuspendLayout()
        CType(Me.TxtNotas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtOtrasCarac.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtReferencia2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBotones.SuspendLayout()
        CType(Me.DgrListaChequeo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.DgrDetCasos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Group2Casos.SuspendLayout()
        CType(Me.Detalle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Group1Casos.SuspendLayout()
        CType(Me.CboEnvio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNGuia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtContacto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        'DxErrorProvider1
        '
        Me.DxErrorProvider1.ContainerControl = Me
        '
        'TxtReferencia
        '
        Me.TxtReferencia.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtReferencia.EnterMoveNextControl = True
        Me.TxtReferencia.Location = New System.Drawing.Point(84, 44)
        Me.TxtReferencia.Name = "TxtReferencia"
        Me.TxtReferencia.P_Defecto = CType(0, Byte)
        Me.TxtReferencia.P_Edicion = 1
        Me.TxtReferencia.P_HgiNavegar = Nothing
        Me.TxtReferencia.P_Muestra = True
        Me.TxtReferencia.P_Tabla = ""
        Me.TxtReferencia.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtReferencia.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtReferencia.Properties.Appearance.Options.UseBackColor = True
        Me.TxtReferencia.Properties.Appearance.Options.UseForeColor = True
        Me.TxtReferencia.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtReferencia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtReferencia.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtReferencia.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtReferencia.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtReferencia.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtReferencia.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtReferencia.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtReferencia.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtReferencia.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtReferencia.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtReferencia.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtReferencia.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtReferencia.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtReferencia.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtReferencia.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtReferencia.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtReferencia.Properties.ValidateOnEnterKey = True
        Me.TxtReferencia.Size = New System.Drawing.Size(212, 20)
        Me.TxtReferencia.TabIndex = 2
        Me.TxtReferencia.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'LblReferencia
        '
        Me.LblReferencia.Location = New System.Drawing.Point(12, 45)
        Me.LblReferencia.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblReferencia.Name = "LblReferencia"
        Me.LblReferencia.P_Defecto = CType(0, Byte)
        Me.LblReferencia.P_Edicion = 1
        Me.LblReferencia.Size = New System.Drawing.Size(52, 20)
        Me.LblReferencia.TabIndex = 1
        Me.LblReferencia.Text = "Referencia"
        Me.LblReferencia.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGroup4
        '
        Me.HgiGroup4.Controls.Add(Me.TblProdParametro1)
        Me.HgiGroup4.Controls.Add(Me.TxtNotas)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel1)
        Me.HgiGroup4.Controls.Add(Me.TxtOtrasCarac)
        Me.HgiGroup4.Controls.Add(Me.HgiLabel24)
        Me.HgiGroup4.Controls.Add(Me.LblReferencia1)
        Me.HgiGroup4.Controls.Add(Me.TxtReferencia2)
        Me.HgiGroup4.Controls.Add(Me.LblReferencia)
        Me.HgiGroup4.Controls.Add(Me.TxtReferencia)
        Me.HgiGroup4.Dock = System.Windows.Forms.DockStyle.Top
        Me.HgiGroup4.Location = New System.Drawing.Point(0, 0)
        Me.HgiGroup4.Name = "HgiGroup4"
        Me.HgiGroup4.P_Edicion = 1
        Me.HgiGroup4.Size = New System.Drawing.Size(796, 100)
        Me.HgiGroup4.TabIndex = 0
        Me.HgiGroup4.TabStop = False
        Me.HgiGroup4.Text = "Descripcion  Linea"
        '
        'TblProdParametro1
        '
        Me.TblProdParametro1._EsConsulta = False
        Me.TblProdParametro1._EsGrid = False
        Me.TblProdParametro1._EsPersonaliza = False
        Me.TblProdParametro1._EsTactil = False
        Me.TblProdParametro1.BackColor = System.Drawing.Color.Transparent
        Me.TblProdParametro1.CampoClave1 = Nothing
        Me.TblProdParametro1.CampoDes = Nothing
        Me.TblProdParametro1.Location = New System.Drawing.Point(12, 20)
        Me.TblProdParametro1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProdParametro1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProdParametro1.Name = "TblProdParametro1"
        Me.TblProdParametro1.P_Edicion = 1
        Me.TblProdParametro1.P_STT = Nothing
        Me.TblProdParametro1.P_Tooltip = Nothing
        Me.TblProdParametro1.PReadOnly = False
        Me.TblProdParametro1.Size = New System.Drawing.Size(285, 20)
        Me.TblProdParametro1.TabIndex = 0
        Me.TblProdParametro1.Tabla = "TblProdParametro1"
        Me.TblProdParametro1.titulo = "Parametro 1"
        '
        'TxtNotas
        '
        Me.TxtNotas.Location = New System.Drawing.Point(549, 27)
        Me.TxtNotas.Name = "TxtNotas"
        Me.TxtNotas.P_Defecto = CType(0, Byte)
        Me.TxtNotas.P_HgiNavegar = Nothing
        Me.TxtNotas.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtNotas.Properties.LinesCount = 6
        Me.TxtNotas.Size = New System.Drawing.Size(200, 68)
        Me.TxtNotas.TabIndex = 8
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(549, 5)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(28, 20)
        Me.HgiLabel1.TabIndex = 7
        Me.HgiLabel1.Text = "Notas"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtOtrasCarac
        '
        Me.TxtOtrasCarac.Location = New System.Drawing.Point(319, 27)
        Me.TxtOtrasCarac.Name = "TxtOtrasCarac"
        Me.TxtOtrasCarac.P_Defecto = CType(0, Byte)
        Me.TxtOtrasCarac.P_HgiNavegar = Nothing
        Me.TxtOtrasCarac.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtOtrasCarac.Properties.LinesCount = 6
        Me.TxtOtrasCarac.Size = New System.Drawing.Size(196, 68)
        Me.TxtOtrasCarac.TabIndex = 6
        '
        'HgiLabel24
        '
        Me.HgiLabel24.Location = New System.Drawing.Point(319, 5)
        Me.HgiLabel24.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel24.Name = "HgiLabel24"
        Me.HgiLabel24.P_Defecto = CType(0, Byte)
        Me.HgiLabel24.P_Edicion = 1
        Me.HgiLabel24.Size = New System.Drawing.Size(104, 20)
        Me.HgiLabel24.TabIndex = 5
        Me.HgiLabel24.Text = "Otras Características "
        Me.HgiLabel24.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblReferencia1
        '
        Me.LblReferencia1.Location = New System.Drawing.Point(12, 69)
        Me.LblReferencia1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblReferencia1.Name = "LblReferencia1"
        Me.LblReferencia1.P_Defecto = CType(0, Byte)
        Me.LblReferencia1.P_Edicion = 1
        Me.LblReferencia1.Size = New System.Drawing.Size(58, 20)
        Me.LblReferencia1.TabIndex = 3
        Me.LblReferencia1.Text = "Referencia2"
        Me.LblReferencia1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtReferencia2
        '
        Me.TxtReferencia2.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtReferencia2.EnterMoveNextControl = True
        Me.TxtReferencia2.Location = New System.Drawing.Point(84, 69)
        Me.TxtReferencia2.Name = "TxtReferencia2"
        Me.TxtReferencia2.P_Defecto = CType(0, Byte)
        Me.TxtReferencia2.P_Edicion = 1
        Me.TxtReferencia2.P_HgiNavegar = Nothing
        Me.TxtReferencia2.P_Muestra = True
        Me.TxtReferencia2.P_Tabla = ""
        Me.TxtReferencia2.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtReferencia2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtReferencia2.Properties.Appearance.Options.UseBackColor = True
        Me.TxtReferencia2.Properties.Appearance.Options.UseForeColor = True
        Me.TxtReferencia2.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtReferencia2.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtReferencia2.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtReferencia2.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtReferencia2.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtReferencia2.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtReferencia2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtReferencia2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtReferencia2.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtReferencia2.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtReferencia2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtReferencia2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtReferencia2.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtReferencia2.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtReferencia2.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtReferencia2.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtReferencia2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtReferencia2.Properties.ValidateOnEnterKey = True
        Me.TxtReferencia2.Size = New System.Drawing.Size(212, 20)
        Me.TxtReferencia2.TabIndex = 4
        Me.TxtReferencia2.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'PanelBotones
        '
        Me.PanelBotones.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.PanelBotones.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.PanelBotones.Appearance.Options.UseBackColor = True
        Me.PanelBotones.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelBotones.Controls.Add(Me.CmdImprimirTraslado)
        Me.PanelBotones.Controls.Add(Me.CmdImprimir)
        Me.PanelBotones.Controls.Add(Me.CmdEliminar)
        Me.PanelBotones.Controls.Add(Me.CmdGrabar)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelBotones.Location = New System.Drawing.Point(796, 0)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Size = New System.Drawing.Size(49, 589)
        Me.PanelBotones.TabIndex = 51
        Me.PanelBotones.TabStop = True
        '
        'CmdImprimirTraslado
        '
        Me.CmdImprimirTraslado.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdImprimirTraslado.Appearance.Options.UseFont = True
        Me.CmdImprimirTraslado.DeshabilitaM = True
        Me.CmdImprimirTraslado.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdImprimirTraslado.Enabled = False
        Me.CmdImprimirTraslado.ImageOptions.Image = Global.HGInetFormularios.My.Resources.Resources.printtitles_32x32
        Me.CmdImprimirTraslado.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdImprimirTraslado.Location = New System.Drawing.Point(0, 162)
        Me.CmdImprimirTraslado.Name = "CmdImprimirTraslado"
        Me.CmdImprimirTraslado.Oculta = False
        Me.CmdImprimirTraslado.P_Edicion = 1
        Me.CmdImprimirTraslado.Size = New System.Drawing.Size(49, 58)
        Me.CmdImprimirTraslado.TabIndex = 3
        Me.CmdImprimirTraslado.Text = "&Traslado"
        '
        'CmdImprimir
        '
        Me.CmdImprimir.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdImprimir.Appearance.Options.UseFont = True
        Me.CmdImprimir.DeshabilitaM = True
        Me.CmdImprimir.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdImprimir.Enabled = False
        Me.CmdImprimir.ImageOptions.Image = Global.HGInetFormularios.My.Resources.Resources.defaultprinter_32x32
        Me.CmdImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdImprimir.Location = New System.Drawing.Point(0, 108)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.Oculta = False
        Me.CmdImprimir.P_Edicion = 1
        Me.CmdImprimir.Size = New System.Drawing.Size(49, 54)
        Me.CmdImprimir.TabIndex = 2
        Me.CmdImprimir.Text = "&Imprimir"
        '
        'CmdEliminar
        '
        Me.CmdEliminar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdEliminar.Appearance.Options.UseFont = True
        Me.CmdEliminar.DeshabilitaM = True
        Me.CmdEliminar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdEliminar.Enabled = False
        Me.CmdEliminar.ImageOptions.Image = Global.HGInetFormularios.My.Resources.Resources.cancel_32x32
        Me.CmdEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdEliminar.Location = New System.Drawing.Point(0, 54)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Oculta = False
        Me.CmdEliminar.P_Edicion = 1
        Me.CmdEliminar.Size = New System.Drawing.Size(49, 54)
        Me.CmdEliminar.TabIndex = 1
        Me.CmdEliminar.TabStop = False
        Me.CmdEliminar.Text = "&Eliminar"
        '
        'CmdGrabar
        '
        Me.CmdGrabar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdGrabar.Appearance.Options.UseFont = True
        Me.CmdGrabar.DeshabilitaM = True
        Me.CmdGrabar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdGrabar.Enabled = False
        Me.CmdGrabar.ImageOptions.Image = Global.HGInetFormularios.My.Resources.Resources.saveall_32x32
        Me.CmdGrabar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdGrabar.Location = New System.Drawing.Point(0, 0)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Oculta = False
        Me.CmdGrabar.P_Edicion = 1
        Me.CmdGrabar.Size = New System.Drawing.Size(49, 54)
        Me.CmdGrabar.TabIndex = 0
        Me.CmdGrabar.Text = "&Grabar"
        '
        'DgrListaChequeo
        '
        Me.DgrListaChequeo.Adicionar = True
        Me.DgrListaChequeo.AutoGuardar = False
        Me.DgrListaChequeo.CamposAnt = True
        Me.DgrListaChequeo.Defecto = True
        Me.DgrListaChequeo.Dock = System.Windows.Forms.DockStyle.Top
        Me.DgrListaChequeo.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrListaChequeo.Location = New System.Drawing.Point(0, 100)
        Me.DgrListaChequeo.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrListaChequeo.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrListaChequeo.MuestraGrupo = False
        Me.DgrListaChequeo.MuestraTitulo = False
        Me.DgrListaChequeo.Name = "DgrListaChequeo"
        Me.DgrListaChequeo.P_Edicion = 1
        Me.DgrListaChequeo.Size = New System.Drawing.Size(796, 248)
        Me.DgrListaChequeo.SoloLectura = False
        Me.DgrListaChequeo.SoloLecturaW = False
        Me.DgrListaChequeo.TabIndex = 1
        Me.DgrListaChequeo.TeclaMaestro = False
        Me.DgrListaChequeo.Titulo = Nothing
        Me.DgrListaChequeo.ValidaCeros = True
        '
        'PanelControl1
        '
        Me.PanelControl1.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.PanelControl1.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.PanelControl1.Appearance.Options.UseBackColor = True
        Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl1.Controls.Add(Me.DgrDetCasos)
        Me.PanelControl1.Controls.Add(Me.LblNumCaso)
        Me.PanelControl1.Controls.Add(Me.Group2Casos)
        Me.PanelControl1.Controls.Add(Me.Group1Casos)
        Me.PanelControl1.Controls.Add(Me.TblTrasportador)
        Me.PanelControl1.Controls.Add(Me.TblBodega)
        Me.PanelControl1.Controls.Add(Me.TxtNGuia)
        Me.PanelControl1.Controls.Add(Me.LblNGuia)
        Me.PanelControl1.Controls.Add(Me.DatFecha)
        Me.PanelControl1.Controls.Add(Me.LblFecha)
        Me.PanelControl1.Controls.Add(Me.LblContacto)
        Me.PanelControl1.Controls.Add(Me.TxtContacto)
        Me.PanelControl1.Controls.Add(Me.DgrListaChequeo)
        Me.PanelControl1.Controls.Add(Me.HgiGroup4)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(796, 589)
        Me.PanelControl1.TabIndex = 176
        Me.PanelControl1.TabStop = True
        '
        'DgrDetCasos
        '
        Me.DgrDetCasos.Adicionar = True
        Me.DgrDetCasos.AutoGuardar = False
        Me.DgrDetCasos.CamposAnt = True
        Me.DgrDetCasos.Defecto = True
        Me.DgrDetCasos.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetCasos.Location = New System.Drawing.Point(648, 346)
        Me.DgrDetCasos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetCasos.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetCasos.MuestraGrupo = False
        Me.DgrDetCasos.MuestraTitulo = False
        Me.DgrDetCasos.Name = "DgrDetCasos"
        Me.DgrDetCasos.P_Edicion = 1
        Me.DgrDetCasos.Size = New System.Drawing.Size(142, 89)
        Me.DgrDetCasos.SoloLectura = True
        Me.DgrDetCasos.SoloLecturaW = False
        Me.DgrDetCasos.TabIndex = 13
        Me.DgrDetCasos.TeclaMaestro = False
        Me.DgrDetCasos.Titulo = Nothing
        Me.DgrDetCasos.ValidaCeros = True
        Me.DgrDetCasos.Visible = False
        '
        'LblNumCaso
        '
        Me.LblNumCaso.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblNumCaso.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNumCaso.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LblNumCaso.Appearance.Options.UseBackColor = True
        Me.LblNumCaso.Appearance.Options.UseFont = True
        Me.LblNumCaso.Appearance.Options.UseForeColor = True
        Me.LblNumCaso.Appearance.Options.UseTextOptions = True
        Me.LblNumCaso.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.LblNumCaso.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
        Me.LblNumCaso.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LblNumCaso.Location = New System.Drawing.Point(475, 373)
        Me.LblNumCaso.Margin = New System.Windows.Forms.Padding(0)
        Me.LblNumCaso.MaximumSize = New System.Drawing.Size(0, 80)
        Me.LblNumCaso.MinimumSize = New System.Drawing.Size(0, 38)
        Me.LblNumCaso.Name = "LblNumCaso"
        Me.LblNumCaso.P_Defecto = CType(0, Byte)
        Me.LblNumCaso.P_Edicion = 1
        Me.LblNumCaso.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.LblNumCaso.Size = New System.Drawing.Size(129, 38)
        Me.LblNumCaso.TabIndex = 12
        Me.LblNumCaso.Text = "Caso Número: "
        Me.LblNumCaso.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblNumCaso.Visible = False
        '
        'Group2Casos
        '
        Me.Group2Casos.BackColor = System.Drawing.Color.Transparent
        Me.Group2Casos.Controls.Add(Me.TblEnviar)
        Me.Group2Casos.Controls.Add(Me.Detalle)
        Me.Group2Casos.Controls.Add(Me.HgiLabel3)
        Me.Group2Casos.Controls.Add(Me.TblActividad)
        Me.Group2Casos.Controls.Add(Me.CmdActualizar)
        Me.Group2Casos.Controls.Add(Me.CmdNuevo)
        Me.Group2Casos.Enabled = False
        Me.Group2Casos.Location = New System.Drawing.Point(329, 448)
        Me.Group2Casos.Name = "Group2Casos"
        Me.Group2Casos.Size = New System.Drawing.Size(358, 129)
        Me.Group2Casos.TabIndex = 11
        Me.Group2Casos.TabStop = False
        Me.Group2Casos.Text = "Actividades"
        '
        'TblEnviar
        '
        Me.TblEnviar._EsConsulta = False
        Me.TblEnviar._EsGrid = False
        Me.TblEnviar._EsPersonaliza = False
        Me.TblEnviar._EsTactil = False
        Me.TblEnviar.BackColor = System.Drawing.Color.Transparent
        Me.TblEnviar.CampoClave1 = Nothing
        Me.TblEnviar.CampoDes = Nothing
        Me.TblEnviar.Location = New System.Drawing.Point(10, 88)
        Me.TblEnviar.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEnviar.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEnviar.Name = "TblEnviar"
        Me.TblEnviar.P_Edicion = 1
        Me.TblEnviar.P_STT = Nothing
        Me.TblEnviar.P_Tooltip = Nothing
        Me.TblEnviar.PReadOnly = False
        Me.TblEnviar.Size = New System.Drawing.Size(261, 20)
        Me.TblEnviar.TabIndex = 4
        Me.TblEnviar.Tabla = "TblUsuarios"
        Me.TblEnviar.titulo = "Enviar/Mail"
        '
        'Detalle
        '
        Me.Detalle.Location = New System.Drawing.Point(81, 39)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.P_Defecto = CType(0, Byte)
        Me.Detalle.P_HgiNavegar = Nothing
        Me.Detalle.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Detalle.Properties.LinesCount = 6
        Me.Detalle.Size = New System.Drawing.Size(189, 46)
        Me.Detalle.TabIndex = 3
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(9, 37)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel3.TabIndex = 2
        Me.HgiLabel3.Text = "Detalle"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblActividad
        '
        Me.TblActividad._EsConsulta = False
        Me.TblActividad._EsGrid = False
        Me.TblActividad._EsPersonaliza = False
        Me.TblActividad._EsTactil = False
        Me.TblActividad.BackColor = System.Drawing.Color.Transparent
        Me.TblActividad.CampoClave1 = Nothing
        Me.TblActividad.CampoDes = Nothing
        Me.TblActividad.Location = New System.Drawing.Point(9, 15)
        Me.TblActividad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblActividad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblActividad.Name = "TblActividad"
        Me.TblActividad.P_Edicion = 1
        Me.TblActividad.P_STT = Nothing
        Me.TblActividad.P_Tooltip = Nothing
        Me.TblActividad.PReadOnly = False
        Me.TblActividad.Size = New System.Drawing.Size(261, 20)
        Me.TblActividad.TabIndex = 1
        Me.TblActividad.Tabla = "TblActividadesCaso"
        Me.TblActividad.titulo = "Actividad"
        '
        'CmdActualizar
        '
        Me.CmdActualizar.Location = New System.Drawing.Point(276, 85)
        Me.CmdActualizar.Name = "CmdActualizar"
        Me.CmdActualizar.Size = New System.Drawing.Size(82, 24)
        Me.CmdActualizar.TabIndex = 5
        Me.CmdActualizar.Text = "Finalizar"
        '
        'CmdNuevo
        '
        Me.CmdNuevo.Location = New System.Drawing.Point(9, 62)
        Me.CmdNuevo.Name = "CmdNuevo"
        Me.CmdNuevo.Size = New System.Drawing.Size(47, 24)
        Me.CmdNuevo.TabIndex = 0
        Me.CmdNuevo.Tag = ""
        Me.CmdNuevo.Text = "Iniciar"
        '
        'Group1Casos
        '
        Me.Group1Casos.BackColor = System.Drawing.Color.Transparent
        Me.Group1Casos.Controls.Add(Me.HgiLabel5)
        Me.Group1Casos.Controls.Add(Me.CboEnvio)
        Me.Group1Casos.Controls.Add(Me.CmdActualizaCaso)
        Me.Group1Casos.Controls.Add(Me.TblTipoC)
        Me.Group1Casos.Controls.Add(Me.TblNivelC)
        Me.Group1Casos.Controls.Add(Me.TblEstadoC)
        Me.Group1Casos.Enabled = False
        Me.Group1Casos.Location = New System.Drawing.Point(12, 448)
        Me.Group1Casos.Name = "Group1Casos"
        Me.Group1Casos.Size = New System.Drawing.Size(311, 129)
        Me.Group1Casos.TabIndex = 10
        Me.Group1Casos.TabStop = False
        Me.Group1Casos.Text = "Caso"
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(7, 78)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(53, 20)
        Me.HgiLabel5.TabIndex = 3
        Me.HgiLabel5.Text = "Envió Email"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboEnvio
        '
        Me.CboEnvio.EnterMoveNextControl = True
        Me.CboEnvio.Location = New System.Drawing.Point(79, 76)
        Me.CboEnvio.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboEnvio.Name = "CboEnvio"
        Me.CboEnvio.P_Defecto = CType(0, Byte)
        Me.CboEnvio.P_Edicion = 1
        Me.CboEnvio.P_HgiNavegar = Nothing
        Me.CboEnvio.P_OcultarColumna0 = False
        Me.CboEnvio.P_OcultarColumna2 = True
        Me.CboEnvio.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboEnvio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboEnvio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboEnvio.Properties.Appearance.Options.UseBackColor = True
        Me.CboEnvio.Properties.Appearance.Options.UseFont = True
        Me.CboEnvio.Properties.Appearance.Options.UseForeColor = True
        Me.CboEnvio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboEnvio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboEnvio.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboEnvio.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboEnvio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboEnvio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboEnvio.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboEnvio.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboEnvio.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboEnvio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboEnvio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboEnvio.Properties.DropDownRows = 3
        Me.CboEnvio.Size = New System.Drawing.Size(137, 20)
        Me.CboEnvio.TabIndex = 4
        Me.CboEnvio.TabStop = False
        '
        'CmdActualizaCaso
        '
        Me.CmdActualizaCaso.Location = New System.Drawing.Point(232, 77)
        Me.CmdActualizaCaso.Name = "CmdActualizaCaso"
        Me.CmdActualizaCaso.Size = New System.Drawing.Size(58, 24)
        Me.CmdActualizaCaso.TabIndex = 5
        Me.CmdActualizaCaso.Text = "Actualizar"
        Me.CmdActualizaCaso.Visible = False
        '
        'TblTipoC
        '
        Me.TblTipoC._EsConsulta = False
        Me.TblTipoC._EsGrid = False
        Me.TblTipoC._EsPersonaliza = False
        Me.TblTipoC._EsTactil = False
        Me.TblTipoC.BackColor = System.Drawing.Color.Transparent
        Me.TblTipoC.CampoClave1 = Nothing
        Me.TblTipoC.CampoDes = Nothing
        Me.TblTipoC.Location = New System.Drawing.Point(7, 12)
        Me.TblTipoC.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTipoC.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTipoC.Name = "TblTipoC"
        Me.TblTipoC.P_Edicion = 1
        Me.TblTipoC.P_STT = Nothing
        Me.TblTipoC.P_Tooltip = Nothing
        Me.TblTipoC.PReadOnly = False
        Me.TblTipoC.Size = New System.Drawing.Size(298, 20)
        Me.TblTipoC.TabIndex = 0
        Me.TblTipoC.Tabla = "TblTiposEvento"
        Me.TblTipoC.titulo = "Tipo"
        '
        'TblNivelC
        '
        Me.TblNivelC._EsConsulta = False
        Me.TblNivelC._EsGrid = False
        Me.TblNivelC._EsPersonaliza = False
        Me.TblNivelC._EsTactil = False
        Me.TblNivelC.BackColor = System.Drawing.Color.Transparent
        Me.TblNivelC.CampoClave1 = Nothing
        Me.TblNivelC.CampoDes = Nothing
        Me.TblNivelC.Location = New System.Drawing.Point(7, 33)
        Me.TblNivelC.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblNivelC.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblNivelC.Name = "TblNivelC"
        Me.TblNivelC.P_Edicion = 1
        Me.TblNivelC.P_STT = Nothing
        Me.TblNivelC.P_Tooltip = Nothing
        Me.TblNivelC.PReadOnly = False
        Me.TblNivelC.Size = New System.Drawing.Size(298, 20)
        Me.TblNivelC.TabIndex = 1
        Me.TblNivelC.Tabla = "TblNivelEvento"
        Me.TblNivelC.titulo = "Nivel"
        '
        'TblEstadoC
        '
        Me.TblEstadoC._EsConsulta = False
        Me.TblEstadoC._EsGrid = False
        Me.TblEstadoC._EsPersonaliza = False
        Me.TblEstadoC._EsTactil = False
        Me.TblEstadoC.BackColor = System.Drawing.Color.Transparent
        Me.TblEstadoC.CampoClave1 = Nothing
        Me.TblEstadoC.CampoDes = Nothing
        Me.TblEstadoC.Location = New System.Drawing.Point(7, 54)
        Me.TblEstadoC.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEstadoC.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEstadoC.Name = "TblEstadoC"
        Me.TblEstadoC.P_Edicion = 1
        Me.TblEstadoC.P_STT = Nothing
        Me.TblEstadoC.P_Tooltip = Nothing
        Me.TblEstadoC.PReadOnly = False
        Me.TblEstadoC.Size = New System.Drawing.Size(298, 20)
        Me.TblEstadoC.TabIndex = 2
        Me.TblEstadoC.Tabla = "TblEstado"
        Me.TblEstadoC.titulo = "Estado"
        '
        'TblTrasportador
        '
        Me.TblTrasportador._EsConsulta = False
        Me.TblTrasportador._EsGrid = False
        Me.TblTrasportador._EsPersonaliza = False
        Me.TblTrasportador._EsTactil = False
        Me.TblTrasportador.BackColor = System.Drawing.Color.Transparent
        Me.TblTrasportador.CampoClave1 = Nothing
        Me.TblTrasportador.CampoDes = Nothing
        Me.TblTrasportador.Location = New System.Drawing.Point(11, 393)
        Me.TblTrasportador.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTrasportador.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTrasportador.Name = "TblTrasportador"
        Me.TblTrasportador.P_Edicion = 1
        Me.TblTrasportador.P_STT = Nothing
        Me.TblTrasportador.P_Tooltip = Nothing
        Me.TblTrasportador.PReadOnly = False
        Me.TblTrasportador.Size = New System.Drawing.Size(285, 20)
        Me.TblTrasportador.TabIndex = 3
        Me.TblTrasportador.Tabla = "TblTerceros"
        Me.TblTrasportador.titulo = "Trasportador"
        '
        'TblBodega
        '
        Me.TblBodega._EsConsulta = False
        Me.TblBodega._EsGrid = False
        Me.TblBodega._EsPersonaliza = False
        Me.TblBodega._EsTactil = False
        Me.TblBodega.BackColor = System.Drawing.Color.Transparent
        Me.TblBodega.CampoClave1 = Nothing
        Me.TblBodega.CampoDes = Nothing
        Me.TblBodega.Location = New System.Drawing.Point(11, 371)
        Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblBodega.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblBodega.Name = "TblBodega"
        Me.TblBodega.P_Edicion = 1
        Me.TblBodega.P_STT = Nothing
        Me.TblBodega.P_Tooltip = Nothing
        Me.TblBodega.PReadOnly = False
        Me.TblBodega.Size = New System.Drawing.Size(285, 20)
        Me.TblBodega.TabIndex = 2
        Me.TblBodega.Tabla = "TblBodegas"
        Me.TblBodega.titulo = "Bodega"
        '
        'TxtNGuia
        '
        Me.TxtNGuia.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtNGuia.EnterMoveNextControl = True
        Me.TxtNGuia.Location = New System.Drawing.Point(363, 371)
        Me.TxtNGuia.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtNGuia.Name = "TxtNGuia"
        Me.TxtNGuia.P_Defecto = CType(1, Byte)
        Me.TxtNGuia.P_Edicion = 1
        Me.TxtNGuia.P_HgiNavegar = Nothing
        Me.TxtNGuia.P_Muestra = False
        Me.TxtNGuia.P_Tabla = Nothing
        Me.TxtNGuia.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtNGuia.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtNGuia.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtNGuia.Properties.Appearance.Options.UseBackColor = True
        Me.TxtNGuia.Properties.Appearance.Options.UseFont = True
        Me.TxtNGuia.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNGuia.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtNGuia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNGuia.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtNGuia.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtNGuia.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtNGuia.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtNGuia.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtNGuia.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
        Me.TxtNGuia.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtNGuia.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtNGuia.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.TxtNGuia.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtNGuia.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtNGuia.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtNGuia.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtNGuia.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNGuia.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtNGuia.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtNGuia.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtNGuia.Size = New System.Drawing.Size(43, 20)
        Me.TxtNGuia.TabIndex = 7
        Me.TxtNGuia.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'LblNGuia
        '
        Me.LblNGuia.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNGuia.Appearance.Options.UseFont = True
        Me.LblNGuia.Location = New System.Drawing.Point(321, 374)
        Me.LblNGuia.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblNGuia.Name = "LblNGuia"
        Me.LblNGuia.P_Defecto = CType(0, Byte)
        Me.LblNGuia.P_Edicion = 1
        Me.LblNGuia.Size = New System.Drawing.Size(36, 20)
        Me.LblNGuia.TabIndex = 6
        Me.LblNGuia.Text = "Nº Guia"
        Me.LblNGuia.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(363, 394)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Properties.ValidateOnEnterKey = True
        Me.DatFecha.Size = New System.Drawing.Size(76, 20)
        Me.DatFecha.TabIndex = 9
        '
        'LblFecha
        '
        Me.LblFecha.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblFecha.Appearance.Options.UseFont = True
        Me.LblFecha.Location = New System.Drawing.Point(321, 394)
        Me.LblFecha.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFecha.Name = "LblFecha"
        Me.LblFecha.P_Defecto = CType(0, Byte)
        Me.LblFecha.P_Edicion = 1
        Me.LblFecha.Size = New System.Drawing.Size(29, 20)
        Me.LblFecha.TabIndex = 8
        Me.LblFecha.Text = "Fecha"
        Me.LblFecha.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblContacto
        '
        Me.LblContacto.Location = New System.Drawing.Point(11, 415)
        Me.LblContacto.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblContacto.Name = "LblContacto"
        Me.LblContacto.P_Defecto = CType(0, Byte)
        Me.LblContacto.P_Edicion = 1
        Me.LblContacto.Size = New System.Drawing.Size(44, 20)
        Me.LblContacto.TabIndex = 4
        Me.LblContacto.Text = "Contacto"
        Me.LblContacto.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtContacto
        '
        Me.TxtContacto.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtContacto.EnterMoveNextControl = True
        Me.TxtContacto.Location = New System.Drawing.Point(83, 415)
        Me.TxtContacto.Name = "TxtContacto"
        Me.TxtContacto.P_Defecto = CType(0, Byte)
        Me.TxtContacto.P_Edicion = 1
        Me.TxtContacto.P_HgiNavegar = Nothing
        Me.TxtContacto.P_Muestra = True
        Me.TxtContacto.P_Tabla = ""
        Me.TxtContacto.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtContacto.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtContacto.Properties.Appearance.Options.UseBackColor = True
        Me.TxtContacto.Properties.Appearance.Options.UseForeColor = True
        Me.TxtContacto.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtContacto.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtContacto.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtContacto.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtContacto.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtContacto.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtContacto.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtContacto.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtContacto.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtContacto.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtContacto.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtContacto.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtContacto.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtContacto.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtContacto.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtContacto.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtContacto.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtContacto.Properties.ValidateOnEnterKey = True
        Me.TxtContacto.Size = New System.Drawing.Size(212, 20)
        Me.TxtContacto.TabIndex = 5
        Me.TxtContacto.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'FrmListaChequeo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(845, 589)
        Me.Controls.Add(Me.PanelControl1)
        Me.Controls.Add(Me.PanelBotones)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmListaChequeo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "ABarrios"
        Me.Text = "Lista Chequeo"
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtReferencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup4.ResumeLayout(False)
        Me.HgiGroup4.PerformLayout()
        CType(Me.TxtNotas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtOtrasCarac.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtReferencia2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBotones.ResumeLayout(False)
        CType(Me.DgrListaChequeo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        Me.PanelControl1.PerformLayout()
        CType(Me.DgrDetCasos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Group2Casos.ResumeLayout(False)
        Me.Group2Casos.PerformLayout()
        CType(Me.Detalle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Group1Casos.ResumeLayout(False)
        Me.Group1Casos.PerformLayout()
        CType(Me.CboEnvio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNGuia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtContacto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
	Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
	Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
	Friend WithEvents LblReferencia As FworkHgi.HgiLabel
	Friend WithEvents TxtReferencia As FworkHgi.HgiText
	Friend WithEvents HgiGroup4 As FworkHgi.HgiGroup
	Friend WithEvents LblReferencia1 As FworkHgi.HgiLabel
	Friend WithEvents TxtReferencia2 As FworkHgi.HgiText
	Friend WithEvents PanelBotones As DevExpress.XtraEditors.PanelControl
	Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
	Friend WithEvents CmdEliminar As FworkHgi.HgiBoton
	Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
	Friend WithEvents DgrListaChequeo As FworkHgi.HgiGrid
	Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents TxtNotas As FworkHgi.HgiMemoText
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents TxtOtrasCarac As FworkHgi.HgiMemoText
	Friend WithEvents HgiLabel24 As FworkHgi.HgiLabel
	Friend WithEvents TblProdParametro1 As FworkHgi.HgiComboTabla
	Friend WithEvents DatFecha As FworkHgi.HgiFecha
	Friend WithEvents LblFecha As FworkHgi.HgiLabel
	Friend WithEvents TxtNGuia As FworkHgi.HgiText
	Friend WithEvents LblNGuia As FworkHgi.HgiLabel
	Friend WithEvents TblBodega As FworkHgi.HgiComboTabla
	Friend WithEvents LblContacto As FworkHgi.HgiLabel
	Friend WithEvents TxtContacto As FworkHgi.HgiText
	Friend WithEvents TblTrasportador As FworkHgi.HgiComboTabla
    Friend WithEvents LblNumCaso As HgiLabel
    Friend WithEvents Group2Casos As GroupBox
    Friend WithEvents Detalle As HgiMemoText
    Friend WithEvents HgiLabel3 As HgiLabel
    Friend WithEvents TblActividad As HgiComboTabla
    Friend WithEvents CmdActualizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents CmdNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Group1Casos As GroupBox
    Friend WithEvents HgiLabel5 As HgiLabel
    Friend WithEvents CboEnvio As HgiComboMultiple
    Friend WithEvents CmdActualizaCaso As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TblTipoC As HgiComboTabla
    Friend WithEvents TblNivelC As HgiComboTabla
    Friend WithEvents TblEstadoC As HgiComboTabla
    Friend WithEvents DgrDetCasos As HgiGrid
    Friend WithEvents TblEnviar As HgiComboTabla
    Friend WithEvents CmdImprimirTraslado As HgiBoton
#End Region
End Class