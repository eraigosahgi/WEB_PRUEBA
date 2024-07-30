<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmConsultaCaso1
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
        Me.components = New System.ComponentModel.Container()
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConsultaCaso1))
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.VerDocumentoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelDetalle = New DevExpress.XtraEditors.PanelControl()
        Me.TxtDP = New FworkHgi.HgiText()
        Me.DgrEvento1 = New FworkHgi.HgiGrid()
        Me.PanelPiedepagina = New DevExpress.XtraEditors.PanelControl()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.CmdConsultasolucion = New FworkHgi.HgiBoton()
        Me.CmdConsultaSintoma = New FworkHgi.HgiBoton()
        Me.ChkActualizar = New System.Windows.Forms.CheckBox()
        Me.LblCasos1 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.BtnImprimir = New FworkHgi.HgiBoton()
        Me.TxtSolicita = New FworkHgi.HgiText()
        Me.TxtSintoma = New FworkHgi.HgiMemoText()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.Solucion = New FworkHgi.HgiMemoText()
        Me.PanelDocumento = New DevExpress.XtraEditors.PanelControl()
        Me.TblPrioridadesEventos = New FworkHgi.HgiComboTabla()
        Me.TblAsignado = New FworkHgi.HgiComboTabla()
        Me.TblCrmParametro4 = New FworkHgi.HgiComboTabla()
        Me.TblVersion = New FworkHgi.HgiComboTabla()
        Me.TblReferencia = New FworkHgi.HgiComboTabla()
        Me.Tercero = New FworkHgi.HgiComboTabla()
        Me.TblNivel = New FworkHgi.HgiComboTabla()
        Me.TxtCaso = New FworkHgi.HgiText()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.TblEstado = New FworkHgi.HgiComboTabla()
        Me.TblTipo1 = New FworkHgi.HgiComboTabla()
        Me.Tiempo = New System.Windows.Forms.Timer(Me.components)
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDetalle.SuspendLayout()
        CType(Me.TxtDP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrEvento1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelPiedepagina, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelPiedepagina.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.TxtSolicita.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSintoma.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Solucion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDocumento.SuspendLayout()
        CType(Me.TxtCaso.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerDocumentoToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(157, 26)
        '
        'VerDocumentoToolStripMenuItem
        '
        Me.VerDocumentoToolStripMenuItem.Name = "VerDocumentoToolStripMenuItem"
        Me.VerDocumentoToolStripMenuItem.Size = New System.Drawing.Size(156, 22)
        Me.VerDocumentoToolStripMenuItem.Text = "Ver Documento"
        '
        'DxErrorProvider1
        '
        Me.DxErrorProvider1.ContainerControl = Me
        '
        'PanelDetalle
        '
        Me.PanelDetalle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelDetalle.Controls.Add(Me.TxtDP)
        Me.PanelDetalle.Controls.Add(Me.DgrEvento1)
        Me.PanelDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelDetalle.Location = New System.Drawing.Point(0, 74)
        Me.PanelDetalle.Name = "PanelDetalle"
        Me.PanelDetalle.Size = New System.Drawing.Size(1056, 311)
        Me.PanelDetalle.TabIndex = 1
        '
        'TxtDP
        '
        Me.TxtDP.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDP.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TxtDP.EnterMoveNextControl = True
        Me.TxtDP.Location = New System.Drawing.Point(580, -84)
        Me.TxtDP.Name = "TxtDP"
        Me.TxtDP.P_Defecto = CType(0, Byte)
        Me.TxtDP.P_Edicion = 1
        Me.TxtDP.P_HgiNavegar = Nothing
        Me.TxtDP.P_Muestra = False
        Me.TxtDP.P_Tabla = ""
        Me.TxtDP.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDP.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDP.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDP.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDP.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDP.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDP.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDP.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDP.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDP.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDP.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDP.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDP.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDP.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDP.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDP.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDP.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDP.Size = New System.Drawing.Size(415, 20)
        Me.TxtDP.TabIndex = 0
        Me.TxtDP.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtDP.Visible = False
        '
        'DgrEvento1
        '
        Me.DgrEvento1.Adicionar = True
        Me.DgrEvento1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DgrEvento1.AutoGuardar = False
        Me.DgrEvento1.CamposAnt = True
        Me.DgrEvento1.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrEvento1.Defecto = True
        Me.DgrEvento1.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrEvento1.Location = New System.Drawing.Point(4, 6)
        Me.DgrEvento1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrEvento1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrEvento1.MuestraGrupo = False
        Me.DgrEvento1.MuestraTitulo = False
        Me.DgrEvento1.Name = "DgrEvento1"
        Me.DgrEvento1.P_Edicion = 1
        Me.DgrEvento1.Size = New System.Drawing.Size(1056, 299)
        Me.DgrEvento1.SoloLectura = False
        Me.DgrEvento1.SoloLecturaW = False
        Me.DgrEvento1.TabIndex = 1
        Me.DgrEvento1.TeclaMaestro = False
        Me.DgrEvento1.Titulo = Nothing
        Me.DgrEvento1.ValidaCeros = True
        '
        'PanelPiedepagina
        '
        Me.PanelPiedepagina.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.PanelPiedepagina.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.PanelPiedepagina.Appearance.Options.UseBackColor = True
        Me.PanelPiedepagina.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelPiedepagina.ContentImageAlignment = System.Drawing.ContentAlignment.BottomCenter
        Me.PanelPiedepagina.Controls.Add(Me.GroupBox2)
        Me.PanelPiedepagina.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelPiedepagina.Location = New System.Drawing.Point(0, 385)
        Me.PanelPiedepagina.Name = "PanelPiedepagina"
        Me.PanelPiedepagina.Size = New System.Drawing.Size(1056, 145)
        Me.PanelPiedepagina.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox2.Controls.Add(Me.CmdConsultasolucion)
        Me.GroupBox2.Controls.Add(Me.CmdConsultaSintoma)
        Me.GroupBox2.Controls.Add(Me.ChkActualizar)
        Me.GroupBox2.Controls.Add(Me.LblCasos1)
        Me.GroupBox2.Controls.Add(Me.HgiLabel2)
        Me.GroupBox2.Controls.Add(Me.HgiLabel7)
        Me.GroupBox2.Controls.Add(Me.BtnImprimir)
        Me.GroupBox2.Controls.Add(Me.TxtSolicita)
        Me.GroupBox2.Controls.Add(Me.TxtSintoma)
        Me.GroupBox2.Controls.Add(Me.HgiLabel3)
        Me.GroupBox2.Controls.Add(Me.Solucion)
        Me.GroupBox2.Location = New System.Drawing.Point(4, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1027, 130)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Caso"
        '
        'CmdConsultasolucion
        '
        Me.CmdConsultasolucion.DeshabilitaM = True
        Me.CmdConsultasolucion.Location = New System.Drawing.Point(545, 14)
        Me.CmdConsultasolucion.Name = "CmdConsultasolucion"
        Me.CmdConsultasolucion.Oculta = False
        Me.CmdConsultasolucion.P_Edicion = 1
        Me.CmdConsultasolucion.Size = New System.Drawing.Size(33, 15)
        ToolTipItem1.Text = "Consulta por Solución"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdConsultasolucion.SuperTip = SuperToolTip1
        Me.CmdConsultasolucion.TabIndex = 23
        '
        'CmdConsultaSintoma
        '
        Me.CmdConsultaSintoma.DeshabilitaM = True
        Me.CmdConsultaSintoma.Location = New System.Drawing.Point(257, 11)
        Me.CmdConsultaSintoma.Name = "CmdConsultaSintoma"
        Me.CmdConsultaSintoma.Oculta = False
        Me.CmdConsultaSintoma.P_Edicion = 1
        Me.CmdConsultaSintoma.Size = New System.Drawing.Size(33, 15)
        ToolTipItem2.Text = "Consulta por sintoma"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.CmdConsultaSintoma.SuperTip = SuperToolTip2
        Me.CmdConsultaSintoma.TabIndex = 14
        '
        'ChkActualizar
        '
        Me.ChkActualizar.AutoSize = True
        Me.ChkActualizar.BackColor = System.Drawing.Color.Transparent
        Me.ChkActualizar.Location = New System.Drawing.Point(602, 57)
        Me.ChkActualizar.Name = "ChkActualizar"
        Me.ChkActualizar.Size = New System.Drawing.Size(148, 17)
        Me.ChkActualizar.TabIndex = 13
        Me.ChkActualizar.Text = "Actualización  Automática"
        Me.ChkActualizar.UseVisualStyleBackColor = False
        '
        'LblCasos1
        '
        Me.LblCasos1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold)
        Me.LblCasos1.Appearance.Options.UseFont = True
        Me.LblCasos1.Location = New System.Drawing.Point(790, 54)
        Me.LblCasos1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblCasos1.Name = "LblCasos1"
        Me.LblCasos1.P_Defecto = CType(0, Byte)
        Me.LblCasos1.P_Edicion = 1
        Me.LblCasos1.Size = New System.Drawing.Size(47, 20)
        Me.LblCasos1.TabIndex = 12
        Me.LblCasos1.Text = "Casos"
        Me.LblCasos1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(297, 9)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(39, 20)
        Me.HgiLabel2.TabIndex = 6
        Me.HgiLabel2.Text = "Solucion"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(602, 31)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = 1
        Me.HgiLabel7.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel7.TabIndex = 4
        Me.HgiLabel7.Text = "Solicita"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'BtnImprimir
        '
        Me.BtnImprimir.DeshabilitaM = True
        Me.BtnImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight
        Me.BtnImprimir.Location = New System.Drawing.Point(602, 80)
        Me.BtnImprimir.Name = "BtnImprimir"
        Me.BtnImprimir.Oculta = False
        Me.BtnImprimir.P_Edicion = 1
        Me.BtnImprimir.Size = New System.Drawing.Size(67, 21)
        Me.BtnImprimir.TabIndex = 10
        Me.BtnImprimir.TabStop = False
        Me.BtnImprimir.Text = "&Imprimir"
        '
        'TxtSolicita
        '
        Me.TxtSolicita.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtSolicita.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TxtSolicita.EnterMoveNextControl = True
        Me.TxtSolicita.Location = New System.Drawing.Point(644, 28)
        Me.TxtSolicita.Name = "TxtSolicita"
        Me.TxtSolicita.P_Defecto = CType(0, Byte)
        Me.TxtSolicita.P_Edicion = 1
        Me.TxtSolicita.P_HgiNavegar = Nothing
        Me.TxtSolicita.P_Muestra = False
        Me.TxtSolicita.P_Tabla = ""
        Me.TxtSolicita.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtSolicita.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtSolicita.Properties.Appearance.Options.UseBackColor = True
        Me.TxtSolicita.Properties.Appearance.Options.UseForeColor = True
        Me.TxtSolicita.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtSolicita.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSolicita.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtSolicita.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtSolicita.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtSolicita.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtSolicita.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtSolicita.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtSolicita.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtSolicita.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtSolicita.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtSolicita.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSolicita.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtSolicita.Size = New System.Drawing.Size(316, 20)
        Me.TxtSolicita.TabIndex = 5
        Me.TxtSolicita.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtSintoma
        '
        Me.TxtSintoma.Location = New System.Drawing.Point(9, 32)
        Me.TxtSintoma.Name = "TxtSintoma"
        Me.TxtSintoma.P_Defecto = CType(0, Byte)
        Me.TxtSintoma.P_HgiNavegar = Nothing
        Me.TxtSintoma.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtSintoma.Properties.LinesCount = 6
        Me.TxtSintoma.Size = New System.Drawing.Size(281, 92)
        Me.TxtSintoma.TabIndex = 2
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 9)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(38, 20)
        Me.HgiLabel3.TabIndex = 1
        Me.HgiLabel3.Text = "Sintoma"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Solucion
        '
        Me.Solucion.Location = New System.Drawing.Point(297, 32)
        Me.Solucion.Name = "Solucion"
        Me.Solucion.P_Defecto = CType(0, Byte)
        Me.Solucion.P_HgiNavegar = Nothing
        Me.Solucion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Solucion.Properties.LinesCount = 6
        Me.Solucion.Size = New System.Drawing.Size(281, 92)
        Me.Solucion.TabIndex = 3
        '
        'PanelDocumento
        '
        Me.PanelDocumento.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.PanelDocumento.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.PanelDocumento.Appearance.BorderColor = System.Drawing.Color.Transparent
        Me.PanelDocumento.Appearance.ForeColor = System.Drawing.Color.Black
        Me.PanelDocumento.Appearance.Options.UseBackColor = True
        Me.PanelDocumento.Appearance.Options.UseBorderColor = True
        Me.PanelDocumento.Appearance.Options.UseForeColor = True
        Me.PanelDocumento.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelDocumento.Controls.Add(Me.TblPrioridadesEventos)
        Me.PanelDocumento.Controls.Add(Me.TblAsignado)
        Me.PanelDocumento.Controls.Add(Me.TblCrmParametro4)
        Me.PanelDocumento.Controls.Add(Me.TblVersion)
        Me.PanelDocumento.Controls.Add(Me.TblReferencia)
        Me.PanelDocumento.Controls.Add(Me.Tercero)
        Me.PanelDocumento.Controls.Add(Me.TblNivel)
        Me.PanelDocumento.Controls.Add(Me.TxtCaso)
        Me.PanelDocumento.Controls.Add(Me.HgiLabel4)
        Me.PanelDocumento.Controls.Add(Me.TblEstado)
        Me.PanelDocumento.Controls.Add(Me.TblTipo1)
        Me.PanelDocumento.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelDocumento.Location = New System.Drawing.Point(0, 0)
        Me.PanelDocumento.Name = "PanelDocumento"
        Me.PanelDocumento.Size = New System.Drawing.Size(1056, 74)
        Me.PanelDocumento.TabIndex = 0
        '
        'TblPrioridadesEventos
        '
        Me.TblPrioridadesEventos._EsConsulta = True
        Me.TblPrioridadesEventos._EsGrid = False
        Me.TblPrioridadesEventos._EsPersonaliza = False
        Me.TblPrioridadesEventos._EsTactil = False
        Me.TblPrioridadesEventos.BackColor = System.Drawing.Color.Transparent
        Me.TblPrioridadesEventos.CampoClave1 = Nothing
        Me.TblPrioridadesEventos.CampoDes = Nothing
        Me.TblPrioridadesEventos.Location = New System.Drawing.Point(648, 46)
        Me.TblPrioridadesEventos.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblPrioridadesEventos.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblPrioridadesEventos.Name = "TblPrioridadesEventos"
        Me.TblPrioridadesEventos.P_Edicion = 1
        Me.TblPrioridadesEventos.P_STT = Nothing
        Me.TblPrioridadesEventos.P_Tooltip = Nothing
        Me.TblPrioridadesEventos.PReadOnly = False
        Me.TblPrioridadesEventos.Size = New System.Drawing.Size(303, 20)
        Me.TblPrioridadesEventos.TabIndex = 11
        Me.TblPrioridadesEventos.Tabla = "TblPrioridadesEventos"
        Me.TblPrioridadesEventos.titulo = "Prioridad"
        '
        'TblAsignado
        '
        Me.TblAsignado._EsConsulta = True
        Me.TblAsignado._EsGrid = False
        Me.TblAsignado._EsPersonaliza = False
        Me.TblAsignado._EsTactil = False
        Me.TblAsignado.BackColor = System.Drawing.Color.Transparent
        Me.TblAsignado.CampoClave1 = Nothing
        Me.TblAsignado.CampoDes = Nothing
        Me.TblAsignado.Location = New System.Drawing.Point(648, 25)
        Me.TblAsignado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblAsignado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblAsignado.Name = "TblAsignado"
        Me.TblAsignado.P_Edicion = 1
        Me.TblAsignado.P_STT = Nothing
        Me.TblAsignado.P_Tooltip = Nothing
        Me.TblAsignado.PReadOnly = False
        Me.TblAsignado.Size = New System.Drawing.Size(303, 20)
        Me.TblAsignado.TabIndex = 10
        Me.TblAsignado.Tabla = "TblUsuarios"
        Me.TblAsignado.titulo = "Asignado"
        '
        'TblCrmParametro4
        '
        Me.TblCrmParametro4._EsConsulta = True
        Me.TblCrmParametro4._EsGrid = False
        Me.TblCrmParametro4._EsPersonaliza = False
        Me.TblCrmParametro4._EsTactil = False
        Me.TblCrmParametro4.BackColor = System.Drawing.Color.Transparent
        Me.TblCrmParametro4.CampoClave1 = Nothing
        Me.TblCrmParametro4.CampoDes = Nothing
        Me.TblCrmParametro4.Location = New System.Drawing.Point(648, 4)
        Me.TblCrmParametro4.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCrmParametro4.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCrmParametro4.Name = "TblCrmParametro4"
        Me.TblCrmParametro4.P_Edicion = 1
        Me.TblCrmParametro4.P_STT = Nothing
        Me.TblCrmParametro4.P_Tooltip = Nothing
        Me.TblCrmParametro4.PReadOnly = False
        Me.TblCrmParametro4.Size = New System.Drawing.Size(303, 20)
        Me.TblCrmParametro4.TabIndex = 7
        Me.TblCrmParametro4.Tabla = "TblCrmParametro4"
        Me.TblCrmParametro4.titulo = "Crm"
        '
        'TblVersion
        '
        Me.TblVersion._EsConsulta = True
        Me.TblVersion._EsGrid = False
        Me.TblVersion._EsPersonaliza = False
        Me.TblVersion._EsTactil = False
        Me.TblVersion.BackColor = System.Drawing.Color.Transparent
        Me.TblVersion.CampoClave1 = Nothing
        Me.TblVersion.CampoDes = Nothing
        Me.TblVersion.Location = New System.Drawing.Point(327, 46)
        Me.TblVersion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblVersion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblVersion.Name = "TblVersion"
        Me.TblVersion.P_Edicion = 1
        Me.TblVersion.P_STT = Nothing
        Me.TblVersion.P_Tooltip = Nothing
        Me.TblVersion.PReadOnly = False
        Me.TblVersion.Size = New System.Drawing.Size(303, 20)
        Me.TblVersion.TabIndex = 6
        Me.TblVersion.Tabla = "TblVersiones"
        Me.TblVersion.titulo = "Versión"
        '
        'TblReferencia
        '
        Me.TblReferencia._EsConsulta = True
        Me.TblReferencia._EsGrid = False
        Me.TblReferencia._EsPersonaliza = False
        Me.TblReferencia._EsTactil = False
        Me.TblReferencia.BackColor = System.Drawing.Color.Transparent
        Me.TblReferencia.CampoClave1 = Nothing
        Me.TblReferencia.CampoDes = Nothing
        Me.TblReferencia.Location = New System.Drawing.Point(327, 25)
        Me.TblReferencia.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblReferencia.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblReferencia.Name = "TblReferencia"
        Me.TblReferencia.P_Edicion = 1
        Me.TblReferencia.P_STT = Nothing
        Me.TblReferencia.P_Tooltip = Nothing
        Me.TblReferencia.PReadOnly = False
        Me.TblReferencia.Size = New System.Drawing.Size(303, 20)
        Me.TblReferencia.TabIndex = 5
        Me.TblReferencia.Tabla = "TblReferencias"
        Me.TblReferencia.titulo = "Referencia"
        '
        'Tercero
        '
        Me.Tercero._EsConsulta = True
        Me.Tercero._EsGrid = False
        Me.Tercero._EsPersonaliza = False
        Me.Tercero._EsTactil = False
        Me.Tercero.BackColor = System.Drawing.Color.Transparent
        Me.Tercero.CampoClave1 = Nothing
        Me.Tercero.CampoDes = Nothing
        Me.Tercero.Location = New System.Drawing.Point(327, 3)
        Me.Tercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Tercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Tercero.Name = "Tercero"
        Me.Tercero.P_Edicion = 1
        Me.Tercero.P_STT = Nothing
        Me.Tercero.P_Tooltip = Nothing
        Me.Tercero.PReadOnly = False
        Me.Tercero.Size = New System.Drawing.Size(303, 20)
        Me.Tercero.TabIndex = 4
        Me.Tercero.Tabla = "TblTerceros"
        Me.Tercero.titulo = "Tercero"
        '
        'TblNivel
        '
        Me.TblNivel._EsConsulta = True
        Me.TblNivel._EsGrid = False
        Me.TblNivel._EsPersonaliza = False
        Me.TblNivel._EsTactil = False
        Me.TblNivel.BackColor = System.Drawing.Color.Transparent
        Me.TblNivel.CampoClave1 = Nothing
        Me.TblNivel.CampoDes = Nothing
        Me.TblNivel.Location = New System.Drawing.Point(4, 46)
        Me.TblNivel.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblNivel.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblNivel.Name = "TblNivel"
        Me.TblNivel.P_Edicion = 1
        Me.TblNivel.P_STT = Nothing
        Me.TblNivel.P_Tooltip = Nothing
        Me.TblNivel.PReadOnly = False
        Me.TblNivel.Size = New System.Drawing.Size(306, 20)
        Me.TblNivel.TabIndex = 3
        Me.TblNivel.Tabla = "TblNivelEvento"
        Me.TblNivel.titulo = "Nivel"
        '
        'TxtCaso
        '
        Me.TxtCaso.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtCaso.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TxtCaso.EnterMoveNextControl = True
        Me.TxtCaso.Location = New System.Drawing.Point(969, 30)
        Me.TxtCaso.Name = "TxtCaso"
        Me.TxtCaso.P_Defecto = CType(0, Byte)
        Me.TxtCaso.P_Edicion = 1
        Me.TxtCaso.P_HgiNavegar = Nothing
        Me.TxtCaso.P_Muestra = False
        Me.TxtCaso.P_Tabla = ""
        Me.TxtCaso.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtCaso.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCaso.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCaso.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCaso.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCaso.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCaso.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtCaso.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtCaso.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtCaso.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtCaso.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtCaso.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtCaso.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtCaso.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtCaso.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtCaso.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCaso.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtCaso.Size = New System.Drawing.Size(67, 20)
        Me.TxtCaso.TabIndex = 9
        Me.TxtCaso.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.HgiLabel4.Appearance.Options.UseFont = True
        Me.HgiLabel4.Location = New System.Drawing.Point(969, 3)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(27, 20)
        Me.HgiLabel4.TabIndex = 8
        Me.HgiLabel4.Text = "Caso"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblEstado
        '
        Me.TblEstado._EsConsulta = True
        Me.TblEstado._EsGrid = False
        Me.TblEstado._EsPersonaliza = False
        Me.TblEstado._EsTactil = False
        Me.TblEstado.BackColor = System.Drawing.Color.Transparent
        Me.TblEstado.CampoClave1 = Nothing
        Me.TblEstado.CampoDes = Nothing
        Me.TblEstado.Location = New System.Drawing.Point(4, 25)
        Me.TblEstado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEstado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEstado.Name = "TblEstado"
        Me.TblEstado.P_Edicion = 1
        Me.TblEstado.P_STT = Nothing
        Me.TblEstado.P_Tooltip = Nothing
        Me.TblEstado.PReadOnly = False
        Me.TblEstado.Size = New System.Drawing.Size(306, 20)
        Me.TblEstado.TabIndex = 2
        Me.TblEstado.Tabla = "TblEstado"
        Me.TblEstado.titulo = "Estado"
        '
        'TblTipo1
        '
        Me.TblTipo1._EsConsulta = True
        Me.TblTipo1._EsGrid = False
        Me.TblTipo1._EsPersonaliza = False
        Me.TblTipo1._EsTactil = False
        Me.TblTipo1.BackColor = System.Drawing.Color.Transparent
        Me.TblTipo1.CampoClave1 = Nothing
        Me.TblTipo1.CampoDes = Nothing
        Me.TblTipo1.Location = New System.Drawing.Point(4, 4)
        Me.TblTipo1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTipo1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTipo1.Name = "TblTipo1"
        Me.TblTipo1.P_Edicion = 1
        Me.TblTipo1.P_STT = Nothing
        Me.TblTipo1.P_Tooltip = Nothing
        Me.TblTipo1.PReadOnly = False
        Me.TblTipo1.Size = New System.Drawing.Size(306, 20)
        Me.TblTipo1.TabIndex = 1
        Me.TblTipo1.Tabla = "TblTiposEvento"
        Me.TblTipo1.titulo = "Tipo"
        '
        'Tiempo
        '
        Me.Tiempo.Interval = 10000
        '
        'FrmConsultaCaso1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1056, 530)
        Me.Controls.Add(Me.PanelDetalle)
        Me.Controls.Add(Me.PanelPiedepagina)
        Me.Controls.Add(Me.PanelDocumento)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmConsultaCaso1"
        Me.Text = "Consulta de Casos"
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDetalle.ResumeLayout(False)
        CType(Me.TxtDP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrEvento1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelPiedepagina, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelPiedepagina.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.TxtSolicita.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSintoma.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Solucion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDocumento.ResumeLayout(False)
        Me.PanelDocumento.PerformLayout()
        CType(Me.TxtCaso.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents VerDocumentoToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelDetalle As DevExpress.XtraEditors.PanelControl
    Friend WithEvents TxtDP As FworkHgi.HgiText
    Friend WithEvents DgrEvento1 As FworkHgi.HgiGrid
    Friend WithEvents PanelPiedepagina As DevExpress.XtraEditors.PanelControl
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TxtSintoma As FworkHgi.HgiMemoText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents Solucion As FworkHgi.HgiMemoText
    Friend WithEvents CmdActualizaCaso As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PanelDocumento As DevExpress.XtraEditors.PanelControl
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents TxtSolicita As FworkHgi.HgiText
    Friend WithEvents BtnImprimir As FworkHgi.HgiBoton
    Friend WithEvents TblNivel As FworkHgi.HgiComboTabla
    Friend WithEvents TxtCaso As FworkHgi.HgiText
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TblEstado As FworkHgi.HgiComboTabla
    Friend WithEvents TblTipo1 As FworkHgi.HgiComboTabla
    Friend WithEvents Tiempo As Timer
    Friend WithEvents Tercero As FworkHgi.HgiComboTabla
    Friend WithEvents TblReferencia As FworkHgi.HgiComboTabla
    Friend WithEvents TblVersion As FworkHgi.HgiComboTabla
    Friend WithEvents TblCrmParametro4 As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents ChkActualizar As CheckBox
    Friend WithEvents LblCasos1 As FworkHgi.HgiLabel
    Friend WithEvents TblPrioridadesEventos As FworkHgi.HgiComboTabla
    Friend WithEvents TblAsignado As FworkHgi.HgiComboTabla
    Friend WithEvents CmdConsultaSintoma As FworkHgi.HgiBoton
    Friend WithEvents CmdConsultasolucion As FworkHgi.HgiBoton
End Class
