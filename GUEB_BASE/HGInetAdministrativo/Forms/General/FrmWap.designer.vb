<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmWap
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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmWap))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiTab1 = New FworkHgi.HgiTab()
        Me.Recibir = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiTab2 = New FworkHgi.HgiTab()
        Me.RecRemoto = New DevExpress.XtraTab.XtraTabPage()
        Me.LblRegistros1 = New FworkHgi.HgiLabel()
        Me.LstDato = New System.Windows.Forms.ListView()
        Me.Fecha = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Usuario = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Cantidad = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Valor = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.CmdConsulta = New FworkHgi.HgiBoton()
        Me.RecDatos = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrWap1 = New FworkHgi.HgiGrid()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.ChkDocDetalle = New FworkHgi.HgiCheck()
        Me.ChkFechaDetalle = New FworkHgi.HgiCheck()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.cmdProcesar = New FworkHgi.HgiBoton()
        Me.ChkExistencias = New FworkHgi.HgiCheck()
        Me.LblFecha = New FworkHgi.HgiLabel()
        Me.TblBodega = New FworkHgi.HgiComboTabla()
        Me.TxtConsecutivo = New FworkHgi.HgiText()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.CmdRecibir = New FworkHgi.HgiBoton()
        Me.Enviar = New DevExpress.XtraTab.XtraTabPage()
        Me.ChkEliminarExistentes = New FworkHgi.HgiCheck()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.SpnDocF = New FworkHgi.HgiSpn()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.SpnDocI = New FworkHgi.HgiSpn()
        Me.DatFechaEnv = New FworkHgi.HgiFecha()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TblTransaccionEnv = New FworkHgi.HgiComboTabla()
        Me.CmdEnviar = New FworkHgi.HgiBoton()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.ChkInventario = New FworkHgi.HgiCheck()
        Me.ChkVentas = New FworkHgi.HgiCheck()
        Me.ChkHistorico = New FworkHgi.HgiCheck()
        Me.ChkCartera = New FworkHgi.HgiCheck()
        Me.ChkLineas = New FworkHgi.HgiCheck()
        Me.ChkZonas = New FworkHgi.HgiCheck()
        Me.ChkClientes = New FworkHgi.HgiCheck()
        Me.ChkProductos = New FworkHgi.HgiCheck()
        Me.ChkVendedores = New FworkHgi.HgiCheck()
        Me.DirectoryEntry1 = New System.DirectoryServices.DirectoryEntry()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiTab1.SuspendLayout()
        Me.Recibir.SuspendLayout()
        CType(Me.HgiTab2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiTab2.SuspendLayout()
        Me.RecRemoto.SuspendLayout()
        Me.RecDatos.SuspendLayout()
        CType(Me.DgrWap1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.ChkDocDetalle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFechaDetalle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkExistencias.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtConsecutivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Enviar.SuspendLayout()
        CType(Me.ChkEliminarExistentes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnDocF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnDocI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaEnv.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaEnv.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.ChkInventario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkVentas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkHistorico.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkCartera.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkLineas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkZonas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkClientes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkProductos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkVendedores.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
        Me.PanelTitulo.TabIndex = 23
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
        Me.PanelPpal.Location = New System.Drawing.Point(3, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(571, 425)
        Me.PanelPpal.TabIndex = 29
        '
        'HgiTab1
        '
        Me.HgiTab1.Location = New System.Drawing.Point(3, 3)
        Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiTab1.Name = "HgiTab1"
        Me.HgiTab1.SelectedTabPage = Me.Recibir
        Me.HgiTab1.Size = New System.Drawing.Size(565, 422)
        Me.HgiTab1.TabIndex = 0
        Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Recibir, Me.Enviar})
        Me.HgiTab1.TabStop = False
        '
        'Recibir
        '
        Me.Recibir.Controls.Add(Me.HgiTab2)
        Me.Recibir.Controls.Add(Me.HgiGroup2)
        Me.Recibir.Controls.Add(Me.CmdRecibir)
        Me.Recibir.Name = "Recibir"
        Me.Recibir.Size = New System.Drawing.Size(559, 394)
        Me.Recibir.Text = "Recibir"
        '
        'HgiTab2
        '
        Me.HgiTab2.Location = New System.Drawing.Point(6, 6)
        Me.HgiTab2.LookAndFeel.SkinName = "Black"
        Me.HgiTab2.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiTab2.Name = "HgiTab2"
        Me.HgiTab2.SelectedTabPage = Me.RecRemoto
        Me.HgiTab2.Size = New System.Drawing.Size(551, 251)
        Me.HgiTab2.TabIndex = 14
        Me.HgiTab2.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.RecRemoto, Me.RecDatos})
        Me.HgiTab2.TabStop = False
        '
        'RecRemoto
        '
        Me.RecRemoto.Controls.Add(Me.LblRegistros1)
        Me.RecRemoto.Controls.Add(Me.LstDato)
        Me.RecRemoto.Controls.Add(Me.CmdConsulta)
        Me.RecRemoto.Name = "RecRemoto"
        Me.RecRemoto.Size = New System.Drawing.Size(546, 225)
        Me.RecRemoto.Text = "Remoto"
        '
        'LblRegistros1
        '
        Me.LblRegistros1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRegistros1.Location = New System.Drawing.Point(451, 6)
        Me.LblRegistros1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblRegistros1.Name = "LblRegistros1"
        Me.LblRegistros1.P_Defecto = CType(0, Byte)
        Me.LblRegistros1.P_Edicion = CType(1, Byte)
        Me.LblRegistros1.Size = New System.Drawing.Size(45, 20)
        Me.LblRegistros1.TabIndex = 21
        Me.LblRegistros1.Text = "Registros"
        Me.LblRegistros1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LstDato
        '
        Me.LstDato.Activation = System.Windows.Forms.ItemActivation.OneClick
        Me.LstDato.Alignment = System.Windows.Forms.ListViewAlignment.Left
        Me.LstDato.AllowDrop = True
        Me.LstDato.BackColor = System.Drawing.SystemColors.Window
        Me.LstDato.CheckBoxes = True
        Me.LstDato.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.Fecha, Me.Usuario, Me.Cantidad, Me.Valor})
        Me.LstDato.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LstDato.FullRowSelect = True
        Me.LstDato.GridLines = True
        Me.LstDato.HideSelection = False
        Me.LstDato.LabelWrap = False
        Me.LstDato.Location = New System.Drawing.Point(8, 6)
        Me.LstDato.Name = "LstDato"
        Me.LstDato.Size = New System.Drawing.Size(377, 215)
        Me.LstDato.TabIndex = 9
        Me.LstDato.UseCompatibleStateImageBehavior = False
        Me.LstDato.View = System.Windows.Forms.View.Details
        '
        'Fecha
        '
        Me.Fecha.Text = "Fecha"
        Me.Fecha.Width = 85
        '
        'Usuario
        '
        Me.Usuario.Text = "Usuario"
        Me.Usuario.Width = 108
        '
        'Cantidad
        '
        Me.Cantidad.Text = "Cantidad"
        Me.Cantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Cantidad.Width = 80
        '
        'Valor
        '
        Me.Valor.Text = "Valor"
        Me.Valor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Valor.Width = 80
        '
        'CmdConsulta
        '
        Me.CmdConsulta.Location = New System.Drawing.Point(391, 7)
        Me.CmdConsulta.Name = "CmdConsulta"
        Me.CmdConsulta.Oculta = False
        Me.CmdConsulta.P_Edicion = CType(1, Byte)
        Me.CmdConsulta.Size = New System.Drawing.Size(56, 23)
        Me.CmdConsulta.TabIndex = 10
        Me.CmdConsulta.Text = "Consultar"
        '
        'RecDatos
        '
        Me.RecDatos.Controls.Add(Me.DgrWap1)
        Me.RecDatos.Name = "RecDatos"
        Me.RecDatos.Size = New System.Drawing.Size(546, 225)
        Me.RecDatos.Text = "Datos"
        '
        'DgrWap1
        '
        Me.DgrWap1.Adicionar = True
        Me.DgrWap1.CamposAnt = True
        Me.DgrWap1.Defecto = True
        Me.DgrWap1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.DgrWap1.Location = New System.Drawing.Point(5, 3)
        Me.DgrWap1.LookAndFeel.SkinName = "Black"
        Me.DgrWap1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrWap1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrWap1.MuestraGrupo = False
        Me.DgrWap1.MuestraTitulo = False
        Me.DgrWap1.Name = "DgrWap1"
        Me.DgrWap1.P_Edicion = CType(1, Byte)
        Me.DgrWap1.Size = New System.Drawing.Size(525, 147)
        Me.DgrWap1.SoloLectura = False
        Me.DgrWap1.SoloLecturaW = False
        Me.DgrWap1.TabIndex = 38
        Me.DgrWap1.TeclaMaestro = False
        Me.DgrWap1.Titulo = Nothing
        Me.DgrWap1.ValidaCeros = True
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.ChkDocDetalle)
        Me.HgiGroup2.Controls.Add(Me.ChkFechaDetalle)
        Me.HgiGroup2.Controls.Add(Me.DatFecha)
        Me.HgiGroup2.Controls.Add(Me.cmdProcesar)
        Me.HgiGroup2.Controls.Add(Me.ChkExistencias)
        Me.HgiGroup2.Controls.Add(Me.LblFecha)
        Me.HgiGroup2.Controls.Add(Me.TblBodega)
        Me.HgiGroup2.Controls.Add(Me.TxtConsecutivo)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel4)
        Me.HgiGroup2.Controls.Add(Me.TblTransaccion)
        Me.HgiGroup2.Location = New System.Drawing.Point(6, 256)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = CType(1, Byte)
        Me.HgiGroup2.Size = New System.Drawing.Size(485, 107)
        Me.HgiGroup2.TabIndex = 13
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Datos Locales"
        '
        'ChkDocDetalle
        '
        Me.ChkDocDetalle.Location = New System.Drawing.Point(161, 79)
        Me.ChkDocDetalle.Name = "ChkDocDetalle"
        Me.ChkDocDetalle.P_Edicion = CType(1, Byte)
        Me.ChkDocDetalle.Properties.AutoHeight = False
        Me.ChkDocDetalle.Properties.AutoWidth = True
        Me.ChkDocDetalle.Properties.Caption = "Doc Detalle"
        Me.ChkDocDetalle.Size = New System.Drawing.Size(76, 19)
        Me.ChkDocDetalle.TabIndex = 23
        '
        'ChkFechaDetalle
        '
        Me.ChkFechaDetalle.Location = New System.Drawing.Point(161, 63)
        Me.ChkFechaDetalle.Name = "ChkFechaDetalle"
        Me.ChkFechaDetalle.P_Edicion = CType(1, Byte)
        Me.ChkFechaDetalle.Properties.AutoHeight = False
        Me.ChkFechaDetalle.Properties.AutoWidth = True
        Me.ChkFechaDetalle.Properties.Caption = "Fecha Detalle"
        Me.ChkFechaDetalle.Size = New System.Drawing.Size(87, 19)
        Me.ChkFechaDetalle.TabIndex = 22
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(79, 62)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.ValidateOnEnterKey = True
        Me.DatFecha.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Size = New System.Drawing.Size(76, 20)
        Me.DatFecha.TabIndex = 21
        '
        'cmdProcesar
        '
        Me.cmdProcesar.Location = New System.Drawing.Point(423, 74)
        Me.cmdProcesar.Name = "cmdProcesar"
        Me.cmdProcesar.Oculta = False
        Me.cmdProcesar.P_Edicion = CType(1, Byte)
        Me.cmdProcesar.Size = New System.Drawing.Size(56, 23)
        Me.cmdProcesar.TabIndex = 12
        Me.cmdProcesar.Text = "Procesar"
        '
        'ChkExistencias
        '
        Me.ChkExistencias.Location = New System.Drawing.Point(272, 72)
        Me.ChkExistencias.Name = "ChkExistencias"
        Me.ChkExistencias.P_Edicion = CType(1, Byte)
        Me.ChkExistencias.Properties.AutoHeight = False
        Me.ChkExistencias.Properties.AutoWidth = True
        Me.ChkExistencias.Properties.Caption = "Control Existencias"
        Me.ChkExistencias.Size = New System.Drawing.Size(113, 19)
        Me.ChkExistencias.TabIndex = 19
        Me.ChkExistencias.Visible = False
        '
        'LblFecha
        '
        Me.LblFecha.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblFecha.Location = New System.Drawing.Point(6, 67)
        Me.LblFecha.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFecha.Name = "LblFecha"
        Me.LblFecha.P_Defecto = CType(0, Byte)
        Me.LblFecha.P_Edicion = CType(1, Byte)
        Me.LblFecha.Size = New System.Drawing.Size(29, 20)
        Me.LblFecha.TabIndex = 20
        Me.LblFecha.Text = "Fecha"
        Me.LblFecha.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblBodega
        '
        Me.TblBodega._EsConsulta = False
        Me.TblBodega._EsGrid = False
        Me.TblBodega._EsPersonaliza = False
        Me.TblBodega.BackColor = System.Drawing.Color.Transparent
        Me.TblBodega.CampoClave1 = Nothing
        Me.TblBodega.CampoDes = Nothing
        Me.TblBodega.Location = New System.Drawing.Point(6, 41)
        Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblBodega.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblBodega.Name = "TblBodega"
        Me.TblBodega.P_Edicion = CType(1, Byte)
        Me.TblBodega.P_STT = Nothing
        Me.TblBodega.P_Tooltip = Nothing
        Me.TblBodega.PReadOnly = False
        Me.TblBodega.Size = New System.Drawing.Size(328, 20)
        Me.TblBodega.TabIndex = 3
        Me.TblBodega.Tabla = "TblBodegas"
        Me.TblBodega.titulo = "Bodega"
        '
        'TxtConsecutivo
        '
        Me.TxtConsecutivo.EnterMoveNextControl = True
        Me.TxtConsecutivo.Location = New System.Drawing.Point(380, 20)
        Me.TxtConsecutivo.Name = "TxtConsecutivo"
        Me.TxtConsecutivo.P_Defecto = CType(0, Byte)
        Me.TxtConsecutivo.P_Edicion = CType(1, Byte)
        Me.TxtConsecutivo.P_HgiNavegar = Nothing
        Me.TxtConsecutivo.P_Muestra = False
        Me.TxtConsecutivo.P_Tabla = Nothing
        Me.TxtConsecutivo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtConsecutivo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtConsecutivo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtConsecutivo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtConsecutivo.Size = New System.Drawing.Size(79, 20)
        Me.TxtConsecutivo.TabIndex = 2
        Me.TxtConsecutivo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(346, 24)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = CType(1, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(21, 13)
        Me.HgiLabel4.TabIndex = 1
        Me.HgiLabel4.Text = "Nro."
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblTransaccion
        '
        Me.TblTransaccion._EsConsulta = False
        Me.TblTransaccion._EsGrid = False
        Me.TblTransaccion._EsPersonaliza = False
        Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccion.CampoClave1 = Nothing
        Me.TblTransaccion.CampoDes = Nothing
        Me.TblTransaccion.Location = New System.Drawing.Point(6, 20)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = CType(1, Byte)
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(328, 20)
        Me.TblTransaccion.TabIndex = 0
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "Transacción"
        '
        'CmdRecibir
        '
        Me.CmdRecibir.Location = New System.Drawing.Point(497, 263)
        Me.CmdRecibir.Name = "CmdRecibir"
        Me.CmdRecibir.Oculta = False
        Me.CmdRecibir.P_Edicion = CType(1, Byte)
        Me.CmdRecibir.Size = New System.Drawing.Size(56, 23)
        Me.CmdRecibir.TabIndex = 11
        Me.CmdRecibir.Text = "Recibir"
        '
        'Enviar
        '
        Me.Enviar.Controls.Add(Me.ChkEliminarExistentes)
        Me.Enviar.Controls.Add(Me.HgiLabel3)
        Me.Enviar.Controls.Add(Me.SpnDocF)
        Me.Enviar.Controls.Add(Me.HgiLabel2)
        Me.Enviar.Controls.Add(Me.SpnDocI)
        Me.Enviar.Controls.Add(Me.DatFechaEnv)
        Me.Enviar.Controls.Add(Me.HgiLabel1)
        Me.Enviar.Controls.Add(Me.TblTransaccionEnv)
        Me.Enviar.Controls.Add(Me.CmdEnviar)
        Me.Enviar.Controls.Add(Me.HgiGroup1)
        Me.Enviar.Name = "Enviar"
        Me.Enviar.Size = New System.Drawing.Size(559, 394)
        Me.Enviar.Text = "Enviar"
        '
        'ChkEliminarExistentes
        '
        Me.ChkEliminarExistentes.Location = New System.Drawing.Point(258, 220)
        Me.ChkEliminarExistentes.Name = "ChkEliminarExistentes"
        Me.ChkEliminarExistentes.P_Edicion = CType(1, Byte)
        Me.ChkEliminarExistentes.Properties.AutoHeight = False
        Me.ChkEliminarExistentes.Properties.AutoWidth = True
        Me.ChkEliminarExistentes.Properties.Caption = "Eliminar Existentes"
        Me.ChkEliminarExistentes.Size = New System.Drawing.Size(111, 19)
        ToolTipItem1.Text = "Elimina Datos existentes de lo enviado en la Bd. Remota"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkEliminarExistentes.SuperTip = SuperToolTip1
        Me.ChkEliminarExistentes.TabIndex = 7
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(9, 197)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(63, 13)
        Me.HgiLabel3.TabIndex = 8
        Me.HgiLabel3.Text = "Documento F"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'SpnDocF
        '
        Me.SpnDocF.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnDocF.Location = New System.Drawing.Point(85, 194)
        Me.SpnDocF.Name = "SpnDocF"
        Me.SpnDocF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnDocF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        Me.SpnDocF.Size = New System.Drawing.Size(85, 20)
        Me.SpnDocF.TabIndex = 7
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(9, 173)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(61, 13)
        Me.HgiLabel2.TabIndex = 6
        Me.HgiLabel2.Text = "Documento I"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'SpnDocI
        '
        Me.SpnDocI.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnDocI.Location = New System.Drawing.Point(85, 170)
        Me.SpnDocI.Name = "SpnDocI"
        Me.SpnDocI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnDocI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        Me.SpnDocI.Size = New System.Drawing.Size(85, 20)
        Me.SpnDocI.TabIndex = 5
        '
        'DatFechaEnv
        '
        Me.DatFechaEnv.EditValue = Nothing
        Me.DatFechaEnv.EnterMoveNextControl = True
        Me.DatFechaEnv.Location = New System.Drawing.Point(85, 144)
        Me.DatFechaEnv.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaEnv.Name = "DatFechaEnv"
        Me.DatFechaEnv.P_Defecto = CType(0, Byte)
        Me.DatFechaEnv.P_HgiNavegar = Nothing
        Me.DatFechaEnv.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaEnv.Properties.Appearance.Options.UseFont = True
        Me.DatFechaEnv.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaEnv.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaEnv.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaEnv.Size = New System.Drawing.Size(83, 20)
        Me.DatFechaEnv.TabIndex = 4
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(9, 143)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 13)
        Me.HgiLabel1.TabIndex = 3
        Me.HgiLabel1.Text = "Fecha:"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblTransaccionEnv
        '
        Me.TblTransaccionEnv._EsConsulta = False
        Me.TblTransaccionEnv._EsGrid = False
        Me.TblTransaccionEnv._EsPersonaliza = False
        Me.TblTransaccionEnv.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccionEnv.CampoClave1 = Nothing
        Me.TblTransaccionEnv.CampoDes = Nothing
        Me.TblTransaccionEnv.Location = New System.Drawing.Point(11, 120)
        Me.TblTransaccionEnv.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccionEnv.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccionEnv.Name = "TblTransaccionEnv"
        Me.TblTransaccionEnv.P_Edicion = CType(1, Byte)
        Me.TblTransaccionEnv.P_STT = Nothing
        Me.TblTransaccionEnv.P_Tooltip = Nothing
        Me.TblTransaccionEnv.PReadOnly = False
        Me.TblTransaccionEnv.Size = New System.Drawing.Size(299, 20)
        Me.TblTransaccionEnv.TabIndex = 2
        Me.TblTransaccionEnv.Tabla = "TblTransacciones"
        Me.TblTransaccionEnv.titulo = "Transaccion"
        '
        'CmdEnviar
        '
        Me.CmdEnviar.Location = New System.Drawing.Point(260, 184)
        Me.CmdEnviar.Name = "CmdEnviar"
        Me.CmdEnviar.Oculta = False
        Me.CmdEnviar.P_Edicion = CType(1, Byte)
        Me.CmdEnviar.Size = New System.Drawing.Size(53, 30)
        Me.CmdEnviar.TabIndex = 1
        Me.CmdEnviar.Text = "Enviar"
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.ChkInventario)
        Me.HgiGroup1.Controls.Add(Me.ChkVentas)
        Me.HgiGroup1.Controls.Add(Me.ChkHistorico)
        Me.HgiGroup1.Controls.Add(Me.ChkCartera)
        Me.HgiGroup1.Controls.Add(Me.ChkLineas)
        Me.HgiGroup1.Controls.Add(Me.ChkZonas)
        Me.HgiGroup1.Controls.Add(Me.ChkClientes)
        Me.HgiGroup1.Controls.Add(Me.ChkProductos)
        Me.HgiGroup1.Controls.Add(Me.ChkVendedores)
        Me.HgiGroup1.Location = New System.Drawing.Point(3, 3)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = CType(1, Byte)
        Me.HgiGroup1.Size = New System.Drawing.Size(308, 117)
        Me.HgiGroup1.TabIndex = 0
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Datos Locales"
        '
        'ChkInventario
        '
        Me.ChkInventario.Location = New System.Drawing.Point(117, 56)
        Me.ChkInventario.Name = "ChkInventario"
        Me.ChkInventario.P_Edicion = CType(1, Byte)
        Me.ChkInventario.Properties.AutoHeight = False
        Me.ChkInventario.Properties.AutoWidth = True
        Me.ChkInventario.Properties.Caption = "Inventario"
        Me.ChkInventario.Size = New System.Drawing.Size(72, 19)
        Me.ChkInventario.TabIndex = 8
        '
        'ChkVentas
        '
        Me.ChkVentas.Location = New System.Drawing.Point(117, 20)
        Me.ChkVentas.Name = "ChkVentas"
        Me.ChkVentas.P_Edicion = CType(1, Byte)
        Me.ChkVentas.Properties.AutoHeight = False
        Me.ChkVentas.Properties.AutoWidth = True
        Me.ChkVentas.Properties.Caption = "Ventas"
        Me.ChkVentas.Size = New System.Drawing.Size(55, 19)
        Me.ChkVentas.TabIndex = 7
        '
        'ChkHistorico
        '
        Me.ChkHistorico.Location = New System.Drawing.Point(227, 20)
        Me.ChkHistorico.Name = "ChkHistorico"
        Me.ChkHistorico.P_Edicion = CType(1, Byte)
        Me.ChkHistorico.Properties.AutoHeight = False
        Me.ChkHistorico.Properties.AutoWidth = True
        Me.ChkHistorico.Properties.Caption = "Historico"
        Me.ChkHistorico.Size = New System.Drawing.Size(63, 19)
        Me.ChkHistorico.TabIndex = 6
        '
        'ChkCartera
        '
        Me.ChkCartera.Location = New System.Drawing.Point(117, 38)
        Me.ChkCartera.Name = "ChkCartera"
        Me.ChkCartera.P_Edicion = CType(1, Byte)
        Me.ChkCartera.Properties.AutoHeight = False
        Me.ChkCartera.Properties.AutoWidth = True
        Me.ChkCartera.Properties.Caption = "Cartera"
        Me.ChkCartera.Size = New System.Drawing.Size(59, 19)
        Me.ChkCartera.TabIndex = 5
        '
        'ChkLineas
        '
        Me.ChkLineas.Location = New System.Drawing.Point(6, 74)
        Me.ChkLineas.Name = "ChkLineas"
        Me.ChkLineas.P_Edicion = CType(1, Byte)
        Me.ChkLineas.Properties.AutoHeight = False
        Me.ChkLineas.Properties.AutoWidth = True
        Me.ChkLineas.Properties.Caption = "Lineas"
        Me.ChkLineas.Size = New System.Drawing.Size(52, 19)
        Me.ChkLineas.TabIndex = 4
        '
        'ChkZonas
        '
        Me.ChkZonas.Location = New System.Drawing.Point(6, 92)
        Me.ChkZonas.Name = "ChkZonas"
        Me.ChkZonas.P_Edicion = CType(1, Byte)
        Me.ChkZonas.Properties.AutoHeight = False
        Me.ChkZonas.Properties.AutoWidth = True
        Me.ChkZonas.Properties.Caption = "Zonas"
        Me.ChkZonas.Size = New System.Drawing.Size(51, 19)
        Me.ChkZonas.TabIndex = 3
        '
        'ChkClientes
        '
        Me.ChkClientes.Location = New System.Drawing.Point(6, 20)
        Me.ChkClientes.Name = "ChkClientes"
        Me.ChkClientes.P_Edicion = CType(1, Byte)
        Me.ChkClientes.Properties.AutoHeight = False
        Me.ChkClientes.Properties.AutoWidth = True
        Me.ChkClientes.Properties.Caption = "Clientes"
        Me.ChkClientes.Size = New System.Drawing.Size(60, 19)
        Me.ChkClientes.TabIndex = 2
        '
        'ChkProductos
        '
        Me.ChkProductos.Location = New System.Drawing.Point(6, 38)
        Me.ChkProductos.Name = "ChkProductos"
        Me.ChkProductos.P_Edicion = CType(1, Byte)
        Me.ChkProductos.Properties.AutoHeight = False
        Me.ChkProductos.Properties.AutoWidth = True
        Me.ChkProductos.Properties.Caption = "Productos"
        Me.ChkProductos.Size = New System.Drawing.Size(70, 19)
        Me.ChkProductos.TabIndex = 1
        '
        'ChkVendedores
        '
        Me.ChkVendedores.Location = New System.Drawing.Point(6, 56)
        Me.ChkVendedores.Name = "ChkVendedores"
        Me.ChkVendedores.P_Edicion = CType(1, Byte)
        Me.ChkVendedores.Properties.AutoHeight = False
        Me.ChkVendedores.Properties.AutoWidth = True
        Me.ChkVendedores.Properties.Caption = "Vendedores"
        Me.ChkVendedores.Size = New System.Drawing.Size(79, 19)
        Me.ChkVendedores.TabIndex = 0
        '
        'FrmWap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(581, 463)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmWap"
        Me.Text = "WAP"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiTab1.ResumeLayout(False)
        Me.Recibir.ResumeLayout(False)
        CType(Me.HgiTab2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiTab2.ResumeLayout(False)
        Me.RecRemoto.ResumeLayout(False)
        Me.RecRemoto.PerformLayout()
        Me.RecDatos.ResumeLayout(False)
        CType(Me.DgrWap1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup2.ResumeLayout(False)
        Me.HgiGroup2.PerformLayout()
        CType(Me.ChkDocDetalle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFechaDetalle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkExistencias.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtConsecutivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Enviar.ResumeLayout(False)
        Me.Enviar.PerformLayout()
        CType(Me.ChkEliminarExistentes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnDocF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnDocI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaEnv.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaEnv.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup1.PerformLayout()
        CType(Me.ChkInventario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkVentas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkHistorico.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkCartera.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkLineas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkZonas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkClientes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkProductos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkVendedores.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DirectoryEntry1 As System.DirectoryServices.DirectoryEntry
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents HgiTab1 As FworkHgi.HgiTab
    Friend WithEvents Recibir As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents Enviar As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents ChkClientes As FworkHgi.HgiCheck
    Friend WithEvents ChkProductos As FworkHgi.HgiCheck
    Friend WithEvents ChkVendedores As FworkHgi.HgiCheck
    Friend WithEvents ChkLineas As FworkHgi.HgiCheck
    Friend WithEvents ChkZonas As FworkHgi.HgiCheck
    Friend WithEvents CmdEnviar As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents SpnDocF As FworkHgi.HgiSpn
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents SpnDocI As FworkHgi.HgiSpn
    Friend WithEvents DatFechaEnv As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TblTransaccionEnv As FworkHgi.HgiComboTabla
    Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
    Public WithEvents LstDato As System.Windows.Forms.ListView
    Public WithEvents Fecha As System.Windows.Forms.ColumnHeader
    Public WithEvents Usuario As System.Windows.Forms.ColumnHeader
    Public WithEvents Cantidad As System.Windows.Forms.ColumnHeader
    Public WithEvents Valor As System.Windows.Forms.ColumnHeader
    Friend WithEvents CmdRecibir As FworkHgi.HgiBoton
    Friend WithEvents cmdProcesar As FworkHgi.HgiBoton
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents TxtConsecutivo As FworkHgi.HgiText
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents TblBodega As FworkHgi.HgiComboTabla
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents ChkExistencias As FworkHgi.HgiCheck
    Friend WithEvents LblFecha As FworkHgi.HgiLabel
    Friend WithEvents ChkCartera As FworkHgi.HgiCheck
    Friend WithEvents ChkHistorico As FworkHgi.HgiCheck
    Friend WithEvents ChkEliminarExistentes As FworkHgi.HgiCheck
    Friend WithEvents ChkInventario As FworkHgi.HgiCheck
    Friend WithEvents ChkVentas As FworkHgi.HgiCheck
    Friend WithEvents HgiTab2 As FworkHgi.HgiTab
    Friend WithEvents RecRemoto As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents RecDatos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents LblRegistros1 As FworkHgi.HgiLabel
    Friend WithEvents DgrWap1 As FworkHgi.HgiGrid
    Friend WithEvents ChkDocDetalle As FworkHgi.HgiCheck
    Friend WithEvents ChkFechaDetalle As FworkHgi.HgiCheck
End Class
