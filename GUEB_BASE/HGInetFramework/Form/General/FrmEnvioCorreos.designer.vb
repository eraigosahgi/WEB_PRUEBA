<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmEnvioCorreos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEnvioCorreos))
        Me.BtnEnviar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiTab1 = New FworkHgi.HgiTab()
        Me.Bloqueos = New DevExpress.XtraTab.XtraTabPage()
        Me.TblTerceros = New FworkHgi.HgiComboTabla()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.DgrBloqueados = New FworkHgi.HgiGrid()
        Me.Envio = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.CboTipoEnvio = New FworkHgi.HgiCombo()
        Me.CboFormatoCaso = New FworkHgi.HgiComboMultiple()
        Me.HgiLabel57 = New FworkHgi.HgiLabel()
        Me.WebBrowserEmail = New System.Windows.Forms.WebBrowser()
        Me.DgrEnvios = New FworkHgi.HgiGrid()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.VerToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TblProceso = New FworkHgi.HgiComboTabla()
        Me.TblCampania = New FworkHgi.HgiComboTabla()
        Me.TxtAsunto = New FworkHgi.HgiText()
        Me.TxtMailsPorHora = New FworkHgi.HgiText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.CmdPara = New DevExpress.XtraEditors.SimpleButton()
        Me.TxtAnexos = New FworkHgi.HgiText()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.BtnAnexar = New DevExpress.XtraEditors.SimpleButton()
        Me.TxtCuerpo = New FworkHgi.HgiMemoText()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.SwitchToSimpleViewItem1 = New DevExpress.XtraRichEdit.UI.SwitchToSimpleViewItem()
        Me.SwitchToDraftViewItem1 = New DevExpress.XtraRichEdit.UI.SwitchToDraftViewItem()
        Me.SwitchToPrintLayoutViewItem1 = New DevExpress.XtraRichEdit.UI.SwitchToPrintLayoutViewItem()
        Me.ToggleShowHorizontalRulerItem1 = New DevExpress.XtraRichEdit.UI.ToggleShowHorizontalRulerItem()
        Me.ZoomInItem1 = New DevExpress.XtraRichEdit.UI.ZoomInItem()
        Me.BtnCargar = New FworkHgi.HgiBoton()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiTab1.SuspendLayout()
        Me.Bloqueos.SuspendLayout()
        CType(Me.DgrBloqueados, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Envio.SuspendLayout()
        CType(Me.CboTipoEnvio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboFormatoCaso.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrEnvios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.TxtAsunto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMailsPorHora.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtAnexos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtCuerpo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnEnviar
        '
        Me.BtnEnviar.Location = New System.Drawing.Point(378, 94)
        Me.BtnEnviar.Name = "BtnEnviar"
        Me.BtnEnviar.Size = New System.Drawing.Size(63, 48)
        Me.BtnEnviar.TabIndex = 0
        Me.BtnEnviar.Text = "Enviar"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 4)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(982, 35)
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
        Me.PanelPpal.Location = New System.Drawing.Point(1, 40)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(982, 548)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiTab1
        '
        Me.HgiTab1.Location = New System.Drawing.Point(3, 5)
        Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiTab1.Name = "HgiTab1"
        Me.HgiTab1.SelectedTabPage = Me.Bloqueos
        Me.HgiTab1.Size = New System.Drawing.Size(976, 540)
        Me.HgiTab1.TabIndex = 12
        Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Envio, Me.Bloqueos})
        Me.HgiTab1.TabStop = False
        '
        'Bloqueos
        '
        Me.Bloqueos.Controls.Add(Me.TblTerceros)
        Me.Bloqueos.Controls.Add(Me.HgiLabel2)
        Me.Bloqueos.Controls.Add(Me.CmdCargar)
        Me.Bloqueos.Controls.Add(Me.DgrBloqueados)
        Me.Bloqueos.Name = "Bloqueos"
        Me.Bloqueos.Size = New System.Drawing.Size(970, 512)
        Me.Bloqueos.Tag = -1
        Me.Bloqueos.Text = "Bloqueos"
        '
        'TblTerceros
        '
        Me.TblTerceros._EsConsulta = False
        Me.TblTerceros._EsGrid = False
        Me.TblTerceros._EsPersonaliza = False
        Me.TblTerceros._EsTactil = False
        Me.TblTerceros.BackColor = System.Drawing.Color.Transparent
        Me.TblTerceros.CampoClave1 = Nothing
        Me.TblTerceros.CampoDes = Nothing
        Me.TblTerceros.Location = New System.Drawing.Point(7, 375)
        Me.TblTerceros.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerceros.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerceros.Name = "TblTerceros"
        Me.TblTerceros.P_Edicion = 1
        Me.TblTerceros.P_STT = Nothing
        Me.TblTerceros.P_Tooltip = Nothing
        Me.TblTerceros.PReadOnly = False
        Me.TblTerceros.Size = New System.Drawing.Size(432, 20)
        Me.TblTerceros.TabIndex = 12
        Me.TblTerceros.Tabla = "TblTerceros"
        Me.TblTerceros.titulo = "Tercero"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(7, 6)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(156, 20)
        Me.HgiLabel2.TabIndex = 11
        Me.HgiLabel2.Text = "Correos Electrónicos Bloqueados"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(439, 3)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = 1
        Me.CmdCargar.Size = New System.Drawing.Size(75, 23)
        Me.CmdCargar.TabIndex = 2
        Me.CmdCargar.Text = "Cargar"
        '
        'DgrBloqueados
        '
        Me.DgrBloqueados.Adicionar = True
        Me.DgrBloqueados.AutoGuardar = False
        Me.DgrBloqueados.CamposAnt = True
        Me.DgrBloqueados.Defecto = True
        Me.DgrBloqueados.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrBloqueados.Location = New System.Drawing.Point(7, 32)
        Me.DgrBloqueados.LookAndFeel.SkinName = "Black"
        Me.DgrBloqueados.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrBloqueados.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrBloqueados.MuestraGrupo = False
        Me.DgrBloqueados.MuestraTitulo = False
        Me.DgrBloqueados.Name = "DgrBloqueados"
        Me.DgrBloqueados.P_Edicion = 1
        Me.DgrBloqueados.Size = New System.Drawing.Size(507, 122)
        Me.DgrBloqueados.SoloLectura = False
        Me.DgrBloqueados.SoloLecturaW = False
        Me.DgrBloqueados.TabIndex = 10
        Me.DgrBloqueados.TeclaMaestro = False
        Me.DgrBloqueados.Titulo = Nothing
        Me.DgrBloqueados.ValidaCeros = True
        '
        'Envio
        '
        Me.Envio.Controls.Add(Me.BtnCargar)
        Me.Envio.Controls.Add(Me.HgiLabel4)
        Me.Envio.Controls.Add(Me.CboTipoEnvio)
        Me.Envio.Controls.Add(Me.CboFormatoCaso)
        Me.Envio.Controls.Add(Me.HgiLabel57)
        Me.Envio.Controls.Add(Me.WebBrowserEmail)
        Me.Envio.Controls.Add(Me.DgrEnvios)
        Me.Envio.Controls.Add(Me.TblProceso)
        Me.Envio.Controls.Add(Me.TblCampania)
        Me.Envio.Controls.Add(Me.TxtAsunto)
        Me.Envio.Controls.Add(Me.TxtMailsPorHora)
        Me.Envio.Controls.Add(Me.BtnEnviar)
        Me.Envio.Controls.Add(Me.HgiLabel1)
        Me.Envio.Controls.Add(Me.CmdPara)
        Me.Envio.Controls.Add(Me.TxtAnexos)
        Me.Envio.Controls.Add(Me.HgiLabel3)
        Me.Envio.Controls.Add(Me.BtnAnexar)
        Me.Envio.Controls.Add(Me.TxtCuerpo)
        Me.Envio.Name = "Envio"
        Me.Envio.Size = New System.Drawing.Size(970, 512)
        Me.Envio.Tag = -1
        Me.Envio.Text = "Envio"
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(308, 53)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(20, 13)
        Me.HgiLabel4.TabIndex = 138
        Me.HgiLabel4.Text = "Tipo"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboTipoEnvio
        '
        Me.CboTipoEnvio.EditValue = "Vacío"
        Me.CboTipoEnvio.EnterMoveNextControl = True
        Me.CboTipoEnvio.Location = New System.Drawing.Point(334, 49)
        Me.CboTipoEnvio.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboTipoEnvio.Name = "CboTipoEnvio"
        Me.CboTipoEnvio.P_Defecto = CType(0, Byte)
        Me.CboTipoEnvio.P_Edicion = 1
        Me.CboTipoEnvio.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboTipoEnvio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboTipoEnvio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboTipoEnvio.Properties.Appearance.Options.UseBackColor = True
        Me.CboTipoEnvio.Properties.Appearance.Options.UseFont = True
        Me.CboTipoEnvio.Properties.Appearance.Options.UseForeColor = True
        Me.CboTipoEnvio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboTipoEnvio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboTipoEnvio.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboTipoEnvio.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboTipoEnvio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboTipoEnvio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboTipoEnvio.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboTipoEnvio.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboTipoEnvio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboTipoEnvio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboTipoEnvio.Properties.Items.AddRange(New Object() {"Texto", "Html", "Formato"})
        Me.CboTipoEnvio.Size = New System.Drawing.Size(107, 20)
        Me.CboTipoEnvio.TabIndex = 137
        Me.CboTipoEnvio.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'CboFormatoCaso
        '
        Me.CboFormatoCaso.EnterMoveNextControl = True
        Me.CboFormatoCaso.Location = New System.Drawing.Point(82, 48)
        Me.CboFormatoCaso.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboFormatoCaso.Name = "CboFormatoCaso"
        Me.CboFormatoCaso.P_Defecto = CType(0, Byte)
        Me.CboFormatoCaso.P_Edicion = 1
        Me.CboFormatoCaso.P_HgiNavegar = Nothing
        Me.CboFormatoCaso.P_OcultarColumna0 = True
        Me.CboFormatoCaso.P_OcultarColumna2 = True
        Me.CboFormatoCaso.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboFormatoCaso.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboFormatoCaso.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboFormatoCaso.Properties.Appearance.Options.UseBackColor = True
        Me.CboFormatoCaso.Properties.Appearance.Options.UseFont = True
        Me.CboFormatoCaso.Properties.Appearance.Options.UseForeColor = True
        Me.CboFormatoCaso.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboFormatoCaso.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboFormatoCaso.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboFormatoCaso.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboFormatoCaso.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboFormatoCaso.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboFormatoCaso.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboFormatoCaso.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboFormatoCaso.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboFormatoCaso.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboFormatoCaso.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboFormatoCaso.Size = New System.Drawing.Size(107, 20)
        ToolTipItem1.Text = "Formato Para Impresion de Casos"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CboFormatoCaso.SuperTip = SuperToolTip1
        Me.CboFormatoCaso.TabIndex = 135
        '
        'HgiLabel57
        '
        Me.HgiLabel57.Location = New System.Drawing.Point(7, 52)
        Me.HgiLabel57.Name = "HgiLabel57"
        Me.HgiLabel57.P_Defecto = CType(0, Byte)
        Me.HgiLabel57.P_Edicion = 1
        Me.HgiLabel57.Size = New System.Drawing.Size(40, 13)
        Me.HgiLabel57.TabIndex = 136
        Me.HgiLabel57.Text = "Formato"
        Me.HgiLabel57.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'WebBrowserEmail
        '
        Me.WebBrowserEmail.Location = New System.Drawing.Point(447, 3)
        Me.WebBrowserEmail.MinimumSize = New System.Drawing.Size(20, 20)
        Me.WebBrowserEmail.Name = "WebBrowserEmail"
        Me.WebBrowserEmail.Size = New System.Drawing.Size(520, 505)
        Me.WebBrowserEmail.TabIndex = 134
        '
        'DgrEnvios
        '
        Me.DgrEnvios.Adicionar = True
        Me.DgrEnvios.AutoGuardar = True
        Me.DgrEnvios.CamposAnt = True
        Me.DgrEnvios.ContextMenuStrip = Me.ContextMenuStrip1
        Me.DgrEnvios.Defecto = True
        Me.DgrEnvios.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrEnvios.Location = New System.Drawing.Point(0, 148)
        Me.DgrEnvios.LookAndFeel.SkinName = "Black"
        Me.DgrEnvios.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrEnvios.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrEnvios.MuestraGrupo = False
        Me.DgrEnvios.MuestraTitulo = False
        Me.DgrEnvios.Name = "DgrEnvios"
        Me.DgrEnvios.P_Edicion = 1
        Me.DgrEnvios.Size = New System.Drawing.Size(441, 360)
        Me.DgrEnvios.SoloLectura = False
        Me.DgrEnvios.SoloLecturaW = False
        Me.DgrEnvios.TabIndex = 13
        Me.DgrEnvios.TeclaMaestro = False
        Me.DgrEnvios.Titulo = Nothing
        Me.DgrEnvios.ValidaCeros = True
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(170, 26)
        '
        'VerToolStripMenuItem
        '
        Me.VerToolStripMenuItem.Name = "VerToolStripMenuItem"
        Me.VerToolStripMenuItem.Size = New System.Drawing.Size(169, 22)
        Me.VerToolStripMenuItem.Text = "Ver traza del envio"
        '
        'TblProceso
        '
        Me.TblProceso._EsConsulta = True
        Me.TblProceso._EsGrid = False
        Me.TblProceso._EsPersonaliza = False
        Me.TblProceso._EsTactil = False
        Me.TblProceso.BackColor = System.Drawing.Color.Transparent
        Me.TblProceso.CampoClave1 = Nothing
        Me.TblProceso.CampoDes = Nothing
        Me.TblProceso.Location = New System.Drawing.Point(7, 27)
        Me.TblProceso.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProceso.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProceso.Name = "TblProceso"
        Me.TblProceso.P_Edicion = 1
        Me.TblProceso.P_STT = Nothing
        Me.TblProceso.P_Tooltip = Nothing
        Me.TblProceso.PReadOnly = False
        Me.TblProceso.Size = New System.Drawing.Size(434, 20)
        Me.TblProceso.TabIndex = 131
        Me.TblProceso.Tabla = "TblTiposCorreo"
        Me.TblProceso.titulo = "Cuenta Correo"
        '
        'TblCampania
        '
        Me.TblCampania._EsConsulta = False
        Me.TblCampania._EsGrid = False
        Me.TblCampania._EsPersonaliza = False
        Me.TblCampania._EsTactil = False
        Me.TblCampania.BackColor = System.Drawing.Color.Transparent
        Me.TblCampania.CampoClave1 = Nothing
        Me.TblCampania.CampoDes = Nothing
        Me.TblCampania.Location = New System.Drawing.Point(7, 3)
        Me.TblCampania.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblCampania.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblCampania.Name = "TblCampania"
        Me.TblCampania.P_Edicion = 1
        Me.TblCampania.P_STT = Nothing
        Me.TblCampania.P_Tooltip = Nothing
        Me.TblCampania.PReadOnly = False
        Me.TblCampania.Size = New System.Drawing.Size(434, 22)
        Me.TblCampania.TabIndex = 12
        Me.TblCampania.Tabla = "TblCorreosCampanias"
        Me.TblCampania.titulo = "&Campaña"
        '
        'TxtAsunto
        '
        Me.TxtAsunto.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAsunto.EditValue = ""
        Me.TxtAsunto.EnterMoveNextControl = True
        Me.TxtAsunto.Location = New System.Drawing.Point(82, 70)
        Me.TxtAsunto.Name = "TxtAsunto"
        Me.TxtAsunto.P_Defecto = CType(0, Byte)
        Me.TxtAsunto.P_Edicion = 1
        Me.TxtAsunto.P_HgiNavegar = Nothing
        Me.TxtAsunto.P_Muestra = False
        Me.TxtAsunto.P_Tabla = ""
        Me.TxtAsunto.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAsunto.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAsunto.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAsunto.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAsunto.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAsunto.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtAsunto.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAsunto.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAsunto.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAsunto.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAsunto.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAsunto.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAsunto.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAsunto.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAsunto.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAsunto.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtAsunto.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAsunto.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtAsunto.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtAsunto.Size = New System.Drawing.Size(287, 20)
        Me.TxtAsunto.TabIndex = 6
        Me.TxtAsunto.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtMailsPorHora
        '
        Me.TxtMailsPorHora.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtMailsPorHora.EditValue = "0"
        Me.TxtMailsPorHora.EnterMoveNextControl = True
        Me.TxtMailsPorHora.Location = New System.Drawing.Point(251, 121)
        Me.TxtMailsPorHora.Name = "TxtMailsPorHora"
        Me.TxtMailsPorHora.P_Defecto = CType(0, Byte)
        Me.TxtMailsPorHora.P_Edicion = 1
        Me.TxtMailsPorHora.P_HgiNavegar = Nothing
        Me.TxtMailsPorHora.P_Muestra = False
        Me.TxtMailsPorHora.P_Tabla = ""
        Me.TxtMailsPorHora.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtMailsPorHora.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtMailsPorHora.Properties.Appearance.Options.UseBackColor = True
        Me.TxtMailsPorHora.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMailsPorHora.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMailsPorHora.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMailsPorHora.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtMailsPorHora.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtMailsPorHora.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtMailsPorHora.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtMailsPorHora.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMailsPorHora.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtMailsPorHora.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMailsPorHora.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtMailsPorHora.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMailsPorHora.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMailsPorHora.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMailsPorHora.Properties.Mask.EditMask = "d"
        Me.TxtMailsPorHora.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMailsPorHora.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMailsPorHora.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMailsPorHora.Size = New System.Drawing.Size(42, 20)
        Me.TxtMailsPorHora.TabIndex = 11
        Me.TxtMailsPorHora.TipoDato = FworkHgi.HgiText.TipoDatos.NumSf
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(167, 120)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(78, 20)
        Me.HgiLabel1.TabIndex = 10
        Me.HgiLabel1.Text = "Cantidad X Hora"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdPara
        '
        Me.CmdPara.Location = New System.Drawing.Point(7, 120)
        Me.CmdPara.Name = "CmdPara"
        Me.CmdPara.Size = New System.Drawing.Size(63, 20)
        Me.CmdPara.TabIndex = 1
        Me.CmdPara.Text = "Para..."
        '
        'TxtAnexos
        '
        Me.TxtAnexos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAnexos.EditValue = ""
        Me.TxtAnexos.EnterMoveNextControl = True
        Me.TxtAnexos.Location = New System.Drawing.Point(82, 95)
        Me.TxtAnexos.Name = "TxtAnexos"
        Me.TxtAnexos.P_Defecto = CType(0, Byte)
        Me.TxtAnexos.P_Edicion = 1
        Me.TxtAnexos.P_HgiNavegar = Nothing
        Me.TxtAnexos.P_Muestra = False
        Me.TxtAnexos.P_Tabla = ""
        Me.TxtAnexos.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAnexos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAnexos.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAnexos.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAnexos.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAnexos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtAnexos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAnexos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAnexos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAnexos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAnexos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAnexos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAnexos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAnexos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAnexos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAnexos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtAnexos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAnexos.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtAnexos.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtAnexos.Size = New System.Drawing.Size(287, 20)
        Me.TxtAnexos.TabIndex = 7
        Me.TxtAnexos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(7, 72)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(34, 20)
        Me.HgiLabel3.TabIndex = 2
        Me.HgiLabel3.Text = "Asunto"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'BtnAnexar
        '
        Me.BtnAnexar.Location = New System.Drawing.Point(7, 94)
        Me.BtnAnexar.Name = "BtnAnexar"
        Me.BtnAnexar.Size = New System.Drawing.Size(63, 20)
        Me.BtnAnexar.TabIndex = 3
        Me.BtnAnexar.Text = "Anexar"
        '
        'TxtCuerpo
        '
        Me.TxtCuerpo.Location = New System.Drawing.Point(447, 3)
        Me.TxtCuerpo.Name = "TxtCuerpo"
        Me.TxtCuerpo.P_Defecto = CType(0, Byte)
        Me.TxtCuerpo.P_HgiNavegar = Nothing
        Me.TxtCuerpo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtCuerpo.Properties.LinesCount = 6
        Me.TxtCuerpo.Size = New System.Drawing.Size(520, 471)
        Me.TxtCuerpo.TabIndex = 133
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.SwitchToSimpleViewItem1, Me.SwitchToDraftViewItem1, Me.SwitchToPrintLayoutViewItem1, Me.ToggleShowHorizontalRulerItem1, Me.ZoomInItem1})
        Me.BarManager1.MaxItemId = 7
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Me.BarManager1
        Me.barDockControlTop.Size = New System.Drawing.Size(995, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 588)
        Me.barDockControlBottom.Manager = Me.BarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(995, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Me.BarManager1
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 588)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(995, 0)
        Me.barDockControlRight.Manager = Me.BarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 588)
        '
        'SwitchToSimpleViewItem1
        '
        Me.SwitchToSimpleViewItem1.Caption = "Vista Simple"
        Me.SwitchToSimpleViewItem1.Enabled = False
        Me.SwitchToSimpleViewItem1.Id = 0
        Me.SwitchToSimpleViewItem1.Name = "SwitchToSimpleViewItem1"
        '
        'SwitchToDraftViewItem1
        '
        Me.SwitchToDraftViewItem1.Caption = "Vista Borrador"
        Me.SwitchToDraftViewItem1.Enabled = False
        Me.SwitchToDraftViewItem1.Id = 1
        Me.SwitchToDraftViewItem1.Name = "SwitchToDraftViewItem1"
        '
        'SwitchToPrintLayoutViewItem1
        '
        Me.SwitchToPrintLayoutViewItem1.Caption = "Distribución de Impresión"
        Me.SwitchToPrintLayoutViewItem1.Enabled = False
        Me.SwitchToPrintLayoutViewItem1.Id = 2
        Me.SwitchToPrintLayoutViewItem1.Name = "SwitchToPrintLayoutViewItem1"
        '
        'ToggleShowHorizontalRulerItem1
        '
        Me.ToggleShowHorizontalRulerItem1.Caption = "Regla Horizontal"
        Me.ToggleShowHorizontalRulerItem1.Enabled = False
        Me.ToggleShowHorizontalRulerItem1.Id = 3
        Me.ToggleShowHorizontalRulerItem1.Name = "ToggleShowHorizontalRulerItem1"
        '
        'ZoomInItem1
        '
        Me.ZoomInItem1.Caption = "Acercar"
        Me.ZoomInItem1.Enabled = False
        Me.ZoomInItem1.Id = 6
        Me.ZoomInItem1.Name = "ZoomInItem1"
        '
        'BtnCargar
        '
        Me.BtnCargar.DeshabilitaM = True
        Me.BtnCargar.Location = New System.Drawing.Point(76, 119)
        Me.BtnCargar.Name = "BtnCargar"
        Me.BtnCargar.Oculta = False
        Me.BtnCargar.P_Edicion = 1
        Me.BtnCargar.Size = New System.Drawing.Size(75, 21)
        Me.BtnCargar.TabIndex = 139
        Me.BtnCargar.Text = "Cargar"
        '
        'FrmEnvioCorreos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(995, 588)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEnvioCorreos"
        Me.Text = "Admon de Correos"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiTab1.ResumeLayout(False)
        Me.Bloqueos.ResumeLayout(False)
        Me.Bloqueos.PerformLayout()
        CType(Me.DgrBloqueados, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Envio.ResumeLayout(False)
        Me.Envio.PerformLayout()
        CType(Me.CboTipoEnvio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboFormatoCaso.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrEnvios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.TxtAsunto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMailsPorHora.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtAnexos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtCuerpo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BtnEnviar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtAnexos As FworkHgi.HgiText
    Friend WithEvents TxtAsunto As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents BtnAnexar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents CmdPara As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TxtMailsPorHora As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiTab1 As FworkHgi.HgiTab
    Friend WithEvents Bloqueos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents Envio As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DgrBloqueados As FworkHgi.HgiGrid
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents SwitchToSimpleViewItem1 As DevExpress.XtraRichEdit.UI.SwitchToSimpleViewItem
    Friend WithEvents SwitchToDraftViewItem1 As DevExpress.XtraRichEdit.UI.SwitchToDraftViewItem
    Friend WithEvents SwitchToPrintLayoutViewItem1 As DevExpress.XtraRichEdit.UI.SwitchToPrintLayoutViewItem
    Friend WithEvents ToggleShowHorizontalRulerItem1 As DevExpress.XtraRichEdit.UI.ToggleShowHorizontalRulerItem
    Friend WithEvents ZoomInItem1 As DevExpress.XtraRichEdit.UI.ZoomInItem
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents TblTerceros As FworkHgi.HgiComboTabla
    Friend WithEvents TblCampania As FworkHgi.HgiComboTabla
    Friend WithEvents TblProceso As FworkHgi.HgiComboTabla
    Friend WithEvents DgrEnvios As FworkHgi.HgiGrid
    Friend WithEvents WebBrowserEmail As System.Windows.Forms.WebBrowser
    Friend WithEvents TxtCuerpo As FworkHgi.HgiMemoText
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents VerToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CboFormatoCaso As HgiComboMultiple
    Friend WithEvents HgiLabel57 As HgiLabel
    Public WithEvents CboTipoEnvio As HgiCombo
    Friend WithEvents HgiLabel4 As HgiLabel
    Friend WithEvents BtnCargar As HgiBoton
End Class
