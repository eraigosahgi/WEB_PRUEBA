<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPuntos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPuntos))
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.DgrFPago = New FworkHgi.HgiTab()
        Me.Productos = New DevExpress.XtraTab.XtraTabPage()
        Me.CmdConsultar = New DevExpress.XtraEditors.SimpleButton()
        Me.TblGrupo = New FworkHgi.HgiComboTabla()
        Me.TblLinea = New FworkHgi.HgiComboTabla()
        Me.DgrProductos = New FworkHgi.HgiGrid()
        Me.FPago = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrFormaPago = New FworkHgi.HgiGrid()
        Me.VrPuntos = New DevExpress.XtraTab.XtraTabPage()
        Me.btnGrabar = New DevExpress.XtraEditors.SimpleButton()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtVrPuntos = New FworkHgi.HgiText()
        Me.TxtPuntos = New FworkHgi.HgiText()
        Me.TblFPago = New FworkHgi.HgiComboTabla()
        Me.Puntos = New DevExpress.XtraTab.XtraTabPage()
        Me.txtclavesftp = New FworkHgi.HgiText()
        Me.HgiBuscarKeySftp = New FworkHgi.HgiBoton()
        Me.HgiLabel14 = New FworkHgi.HgiLabel()
        Me.txtusuariosftp = New FworkHgi.HgiText()
        Me.HgiLabel13 = New FworkHgi.HgiLabel()
        Me.txtsftp = New FworkHgi.HgiText()
        Me.HgiLabel12 = New FworkHgi.HgiLabel()
        Me.CmdGrabar = New System.Windows.Forms.Button()
        Me.TxtToken = New System.Windows.Forms.Label()
        Me.txturlPc = New FworkHgi.HgiText()
        Me.HgiLabel11 = New FworkHgi.HgiLabel()
        Me.txtclaveCertificado = New FworkHgi.HgiText()
        Me.HgiLabel10 = New FworkHgi.HgiLabel()
        Me.txtScope = New FworkHgi.HgiText()
        Me.HgiLabel9 = New FworkHgi.HgiLabel()
        Me.txtClientSecret = New FworkHgi.HgiText()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.txtClientID = New FworkHgi.HgiText()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.TxtPrefijo = New FworkHgi.HgiText()
        Me.TxtFecha = New DevExpress.XtraEditors.TimeEdit()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.TxtRuta = New FworkHgi.HgiText()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiBtnBuscarRuta = New FworkHgi.HgiBoton()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.DgrFPago, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DgrFPago.SuspendLayout()
        Me.Productos.SuspendLayout()
        CType(Me.DgrProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FPago.SuspendLayout()
        CType(Me.DgrFormaPago, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.VrPuntos.SuspendLayout()
        CType(Me.TxtVrPuntos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPuntos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Puntos.SuspendLayout()
        CType(Me.txtclavesftp.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtusuariosftp.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtsftp.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txturlPc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtclaveCertificado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtScope.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClientSecret.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClientID.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPrefijo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtRuta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 8)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.DgrFPago)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 46)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(571, 325)
        Me.PanelPpal.TabIndex = 1
        '
        'DgrFPago
        '
        Me.DgrFPago.Location = New System.Drawing.Point(3, 3)
        Me.DgrFPago.LookAndFeel.SkinName = "Black"
        Me.DgrFPago.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrFPago.Name = "DgrFPago"
        Me.DgrFPago.SelectedTabPage = Me.Productos
        Me.DgrFPago.Size = New System.Drawing.Size(547, 310)
        Me.DgrFPago.TabIndex = 7
        Me.DgrFPago.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Productos, Me.FPago, Me.VrPuntos, Me.Puntos})
        Me.DgrFPago.TabStop = False
        '
        'Productos
        '
        Me.Productos.Controls.Add(Me.CmdConsultar)
        Me.Productos.Controls.Add(Me.TblGrupo)
        Me.Productos.Controls.Add(Me.TblLinea)
        Me.Productos.Controls.Add(Me.DgrProductos)
        Me.Productos.Name = "Productos"
        Me.Productos.Size = New System.Drawing.Size(542, 284)
        Me.Productos.Text = "Por Productos"
        '
        'CmdConsultar
        '
        Me.CmdConsultar.Location = New System.Drawing.Point(381, 29)
        Me.CmdConsultar.Name = "CmdConsultar"
        Me.CmdConsultar.Size = New System.Drawing.Size(58, 24)
        Me.CmdConsultar.TabIndex = 43
        Me.CmdConsultar.Text = "Consultar"
        '
        'TblGrupo
        '
        Me.TblGrupo._EsConsulta = True
        Me.TblGrupo._EsGrid = False
        Me.TblGrupo._EsPersonaliza = False
        Me.TblGrupo._EsTactil = False
        Me.TblGrupo.BackColor = System.Drawing.Color.Transparent
        Me.TblGrupo.CampoClave1 = Nothing
        Me.TblGrupo.CampoDes = Nothing
        Me.TblGrupo.Location = New System.Drawing.Point(3, 33)
        Me.TblGrupo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblGrupo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblGrupo.Name = "TblGrupo"
        Me.TblGrupo.P_Edicion = CType(1, Byte)
        Me.TblGrupo.P_STT = Nothing
        Me.TblGrupo.P_Tooltip = Nothing
        Me.TblGrupo.PReadOnly = False
        Me.TblGrupo.Size = New System.Drawing.Size(339, 20)
        Me.TblGrupo.TabIndex = 42
        Me.TblGrupo.Tabla = "TblGrupos"
        Me.TblGrupo.titulo = "Grupo"
        '
        'TblLinea
        '
        Me.TblLinea._EsConsulta = True
        Me.TblLinea._EsGrid = False
        Me.TblLinea._EsPersonaliza = False
        Me.TblLinea._EsTactil = False
        Me.TblLinea.BackColor = System.Drawing.Color.Transparent
        Me.TblLinea.CampoClave1 = Nothing
        Me.TblLinea.CampoDes = Nothing
        Me.TblLinea.Location = New System.Drawing.Point(3, 12)
        Me.TblLinea.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblLinea.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblLinea.Name = "TblLinea"
        Me.TblLinea.P_Edicion = CType(1, Byte)
        Me.TblLinea.P_STT = Nothing
        Me.TblLinea.P_Tooltip = Nothing
        Me.TblLinea.PReadOnly = False
        Me.TblLinea.Size = New System.Drawing.Size(339, 20)
        Me.TblLinea.TabIndex = 41
        Me.TblLinea.Tabla = "TblLineas"
        Me.TblLinea.titulo = "Línea"
        '
        'DgrProductos
        '
        Me.DgrProductos.Adicionar = True
        Me.DgrProductos.AutoGuardar = False
        Me.DgrProductos.CamposAnt = True
        Me.DgrProductos.Defecto = True
        Me.DgrProductos.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.DgrProductos.Location = New System.Drawing.Point(0, 68)
        Me.DgrProductos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrProductos.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrProductos.MuestraGrupo = False
        Me.DgrProductos.MuestraTitulo = True
        Me.DgrProductos.Name = "DgrProductos"
        Me.DgrProductos.P_Edicion = CType(1, Byte)
        Me.DgrProductos.Size = New System.Drawing.Size(509, 211)
        Me.DgrProductos.SoloLectura = False
        Me.DgrProductos.SoloLecturaW = False
        Me.DgrProductos.TabIndex = 40
        Me.DgrProductos.TeclaMaestro = True
        Me.DgrProductos.Titulo = "Puntos por Productos"
        Me.DgrProductos.ValidaCeros = True
        '
        'FPago
        '
        Me.FPago.Controls.Add(Me.DgrFormaPago)
        Me.FPago.Name = "FPago"
        Me.FPago.Size = New System.Drawing.Size(542, 284)
        Me.FPago.Text = "Por F.Pago"
        '
        'DgrFormaPago
        '
        Me.DgrFormaPago.Adicionar = True
        Me.DgrFormaPago.AutoGuardar = False
        Me.DgrFormaPago.CamposAnt = True
        Me.DgrFormaPago.Defecto = True
        Me.DgrFormaPago.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrFormaPago.Location = New System.Drawing.Point(14, 18)
        Me.DgrFormaPago.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrFormaPago.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrFormaPago.MuestraGrupo = False
        Me.DgrFormaPago.MuestraTitulo = True
        Me.DgrFormaPago.Name = "DgrFormaPago"
        Me.DgrFormaPago.P_Edicion = CType(3, Byte)
        Me.DgrFormaPago.Size = New System.Drawing.Size(289, 238)
        Me.DgrFormaPago.SoloLectura = False
        Me.DgrFormaPago.SoloLecturaW = False
        Me.DgrFormaPago.TabIndex = 42
        Me.DgrFormaPago.TeclaMaestro = False
        Me.DgrFormaPago.Titulo = "Puntos por Forma de Pago"
        Me.DgrFormaPago.ValidaCeros = True
        '
        'VrPuntos
        '
        Me.VrPuntos.Controls.Add(Me.btnGrabar)
        Me.VrPuntos.Controls.Add(Me.HgiLabel2)
        Me.VrPuntos.Controls.Add(Me.HgiLabel1)
        Me.VrPuntos.Controls.Add(Me.TxtVrPuntos)
        Me.VrPuntos.Controls.Add(Me.TxtPuntos)
        Me.VrPuntos.Controls.Add(Me.TblFPago)
        Me.VrPuntos.Name = "VrPuntos"
        Me.VrPuntos.Size = New System.Drawing.Size(542, 284)
        Me.VrPuntos.Text = "Red. Puntos"
        '
        'btnGrabar
        '
        Me.btnGrabar.Location = New System.Drawing.Point(250, 123)
        Me.btnGrabar.Name = "btnGrabar"
        Me.btnGrabar.Size = New System.Drawing.Size(58, 24)
        Me.btnGrabar.TabIndex = 47
        Me.btnGrabar.Text = "Grabar"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(4, 63)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(94, 20)
        Me.HgiLabel2.TabIndex = 45
        Me.HgiLabel2.Text = "Valor de los  puntos"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(4, 41)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel1.TabIndex = 43
        Me.HgiLabel1.Text = "Puntos"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtVrPuntos
        '
        Me.TxtVrPuntos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtVrPuntos.EnterMoveNextControl = True
        Me.TxtVrPuntos.Location = New System.Drawing.Point(113, 63)
        Me.TxtVrPuntos.Name = "TxtVrPuntos"
        Me.TxtVrPuntos.P_Defecto = CType(0, Byte)
        Me.TxtVrPuntos.P_Edicion = CType(1, Byte)
        Me.TxtVrPuntos.P_HgiNavegar = Nothing
        Me.TxtVrPuntos.P_Muestra = True
        Me.TxtVrPuntos.P_Tabla = ""
        Me.TxtVrPuntos.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtVrPuntos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtVrPuntos.Properties.Appearance.Options.UseBackColor = True
        Me.TxtVrPuntos.Properties.Appearance.Options.UseForeColor = True
        Me.TxtVrPuntos.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrPuntos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrPuntos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtVrPuntos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtVrPuntos.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtVrPuntos.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtVrPuntos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtVrPuntos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtVrPuntos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtVrPuntos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtVrPuntos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtVrPuntos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtVrPuntos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtVrPuntos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtVrPuntos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrPuntos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrPuntos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrPuntos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrPuntos.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrPuntos.Properties.ValidateOnEnterKey = True
        Me.TxtVrPuntos.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrPuntos.Size = New System.Drawing.Size(86, 20)
        Me.TxtVrPuntos.TabIndex = 46
        Me.TxtVrPuntos.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtPuntos
        '
        Me.TxtPuntos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtPuntos.EnterMoveNextControl = True
        Me.TxtPuntos.Location = New System.Drawing.Point(76, 41)
        Me.TxtPuntos.Name = "TxtPuntos"
        Me.TxtPuntos.P_Defecto = CType(0, Byte)
        Me.TxtPuntos.P_Edicion = CType(1, Byte)
        Me.TxtPuntos.P_HgiNavegar = Nothing
        Me.TxtPuntos.P_Muestra = True
        Me.TxtPuntos.P_Tabla = ""
        Me.TxtPuntos.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPuntos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPuntos.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPuntos.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPuntos.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPuntos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPuntos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtPuntos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtPuntos.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtPuntos.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtPuntos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPuntos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPuntos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPuntos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPuntos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPuntos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPuntos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPuntos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPuntos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPuntos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPuntos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPuntos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPuntos.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPuntos.Properties.ValidateOnEnterKey = True
        Me.TxtPuntos.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPuntos.Size = New System.Drawing.Size(66, 20)
        Me.TxtPuntos.TabIndex = 44
        Me.TxtPuntos.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TblFPago
        '
        Me.TblFPago._EsConsulta = False
        Me.TblFPago._EsGrid = False
        Me.TblFPago._EsPersonaliza = False
        Me.TblFPago._EsTactil = False
        Me.TblFPago.BackColor = System.Drawing.Color.Transparent
        Me.TblFPago.CampoClave1 = Nothing
        Me.TblFPago.CampoDes = Nothing
        Me.TblFPago.Location = New System.Drawing.Point(3, 18)
        Me.TblFPago.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblFPago.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblFPago.Name = "TblFPago"
        Me.TblFPago.P_Edicion = CType(1, Byte)
        Me.TblFPago.P_STT = Nothing
        Me.TblFPago.P_Tooltip = Nothing
        Me.TblFPago.PReadOnly = False
        Me.TblFPago.Size = New System.Drawing.Size(339, 20)
        Me.TblFPago.TabIndex = 42
        Me.TblFPago.Tabla = "TblFormasdePago"
        Me.TblFPago.titulo = "Forma Pago"
        '
        'Puntos
        '
        Me.Puntos.Controls.Add(Me.txtclavesftp)
        Me.Puntos.Controls.Add(Me.HgiBuscarKeySftp)
        Me.Puntos.Controls.Add(Me.HgiLabel14)
        Me.Puntos.Controls.Add(Me.txtusuariosftp)
        Me.Puntos.Controls.Add(Me.HgiLabel13)
        Me.Puntos.Controls.Add(Me.txtsftp)
        Me.Puntos.Controls.Add(Me.HgiLabel12)
        Me.Puntos.Controls.Add(Me.CmdGrabar)
        Me.Puntos.Controls.Add(Me.TxtToken)
        Me.Puntos.Controls.Add(Me.txturlPc)
        Me.Puntos.Controls.Add(Me.HgiLabel11)
        Me.Puntos.Controls.Add(Me.txtclaveCertificado)
        Me.Puntos.Controls.Add(Me.HgiLabel10)
        Me.Puntos.Controls.Add(Me.txtScope)
        Me.Puntos.Controls.Add(Me.HgiLabel9)
        Me.Puntos.Controls.Add(Me.txtClientSecret)
        Me.Puntos.Controls.Add(Me.HgiLabel8)
        Me.Puntos.Controls.Add(Me.txtClientID)
        Me.Puntos.Controls.Add(Me.HgiLabel7)
        Me.Puntos.Controls.Add(Me.TxtPrefijo)
        Me.Puntos.Controls.Add(Me.TxtFecha)
        Me.Puntos.Controls.Add(Me.HgiLabel6)
        Me.Puntos.Controls.Add(Me.TxtRuta)
        Me.Puntos.Controls.Add(Me.HgiLabel5)
        Me.Puntos.Controls.Add(Me.HgiBtnBuscarRuta)
        Me.Puntos.Controls.Add(Me.HgiLabel4)
        Me.Puntos.Controls.Add(Me.HgiLabel3)
        Me.Puntos.Name = "Puntos"
        Me.Puntos.Size = New System.Drawing.Size(542, 284)
        Me.Puntos.Text = "Puntos Colombia"
        '
        'txtclavesftp
        '
        Me.txtclavesftp.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtclavesftp.EnterMoveNextControl = True
        Me.txtclavesftp.Location = New System.Drawing.Point(95, 208)
        Me.txtclavesftp.Name = "txtclavesftp"
        Me.txtclavesftp.P_Defecto = CType(0, Byte)
        Me.txtclavesftp.P_Edicion = CType(1, Byte)
        Me.txtclavesftp.P_HgiNavegar = Nothing
        Me.txtclavesftp.P_Muestra = False
        Me.txtclavesftp.P_Tabla = ""
        Me.txtclavesftp.Properties.Appearance.Options.UseTextOptions = True
        Me.txtclavesftp.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtclavesftp.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtclavesftp.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtclavesftp.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtclavesftp.Properties.MaxLength = 200
        Me.txtclavesftp.Size = New System.Drawing.Size(351, 20)
        Me.txtclavesftp.TabIndex = 9
        Me.txtclavesftp.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.txtclavesftp.ToolTip = "Ruta del Certificado de Puntos Colombia"
        '
        'HgiBuscarKeySftp
        '
        Me.HgiBuscarKeySftp.DeshabilitaM = True
        Me.HgiBuscarKeySftp.Location = New System.Drawing.Point(449, 206)
        Me.HgiBuscarKeySftp.Name = "HgiBuscarKeySftp"
        Me.HgiBuscarKeySftp.Oculta = False
        Me.HgiBuscarKeySftp.P_Edicion = CType(1, Byte)
        Me.HgiBuscarKeySftp.Size = New System.Drawing.Size(36, 23)
        ToolTipTitleItem1.Appearance.Image = CType(resources.GetObject("resource.Image"), System.Drawing.Image)
        ToolTipTitleItem1.Appearance.Options.UseImage = True
        ToolTipTitleItem1.ImageOptions.Image = CType(resources.GetObject("resource.Image1"), System.Drawing.Image)
        ToolTipTitleItem1.Text = "Seleccionar Origen o Destino"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Seleccionar la ruta de origen o destino para importar o exportar los datos de la " &
    "tabla seleccionada en el formato elegido."
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.HgiBuscarKeySftp.SuperTip = SuperToolTip1
        Me.HgiBuscarKeySftp.TabIndex = 181
        Me.HgiBuscarKeySftp.Text = "..."
        '
        'HgiLabel14
        '
        Me.HgiLabel14.Location = New System.Drawing.Point(27, 208)
        Me.HgiLabel14.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel14.Name = "HgiLabel14"
        Me.HgiLabel14.P_Defecto = CType(0, Byte)
        Me.HgiLabel14.P_Edicion = CType(1, Byte)
        Me.HgiLabel14.Size = New System.Drawing.Size(67, 20)
        Me.HgiLabel14.TabIndex = 176
        Me.HgiLabel14.Text = "Ruta Key Sftp"
        Me.HgiLabel14.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtusuariosftp
        '
        Me.txtusuariosftp.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtusuariosftp.EnterMoveNextControl = True
        Me.txtusuariosftp.Location = New System.Drawing.Point(95, 187)
        Me.txtusuariosftp.Name = "txtusuariosftp"
        Me.txtusuariosftp.P_Defecto = CType(0, Byte)
        Me.txtusuariosftp.P_Edicion = CType(1, Byte)
        Me.txtusuariosftp.P_HgiNavegar = Nothing
        Me.txtusuariosftp.P_Muestra = True
        Me.txtusuariosftp.P_Tabla = ""
        Me.txtusuariosftp.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtusuariosftp.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtusuariosftp.Properties.Appearance.Options.UseBackColor = True
        Me.txtusuariosftp.Properties.Appearance.Options.UseForeColor = True
        Me.txtusuariosftp.Properties.Appearance.Options.UseTextOptions = True
        Me.txtusuariosftp.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtusuariosftp.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtusuariosftp.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtusuariosftp.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtusuariosftp.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtusuariosftp.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtusuariosftp.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtusuariosftp.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtusuariosftp.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtusuariosftp.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtusuariosftp.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtusuariosftp.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtusuariosftp.Properties.ValidateOnEnterKey = True
        Me.txtusuariosftp.Size = New System.Drawing.Size(150, 20)
        Me.txtusuariosftp.TabIndex = 8
        Me.txtusuariosftp.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.txtusuariosftp.ToolTip = "Url de Puntos Colombia"
        '
        'HgiLabel13
        '
        Me.HgiLabel13.Location = New System.Drawing.Point(28, 187)
        Me.HgiLabel13.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel13.Name = "HgiLabel13"
        Me.HgiLabel13.P_Defecto = CType(0, Byte)
        Me.HgiLabel13.P_Edicion = CType(1, Byte)
        Me.HgiLabel13.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel13.TabIndex = 174
        Me.HgiLabel13.Text = "Usuario Sftp"
        Me.HgiLabel13.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtsftp
        '
        Me.txtsftp.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtsftp.EnterMoveNextControl = True
        Me.txtsftp.Location = New System.Drawing.Point(95, 165)
        Me.txtsftp.Name = "txtsftp"
        Me.txtsftp.P_Defecto = CType(0, Byte)
        Me.txtsftp.P_Edicion = CType(1, Byte)
        Me.txtsftp.P_HgiNavegar = Nothing
        Me.txtsftp.P_Muestra = True
        Me.txtsftp.P_Tabla = ""
        Me.txtsftp.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtsftp.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtsftp.Properties.Appearance.Options.UseBackColor = True
        Me.txtsftp.Properties.Appearance.Options.UseForeColor = True
        Me.txtsftp.Properties.Appearance.Options.UseTextOptions = True
        Me.txtsftp.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtsftp.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtsftp.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtsftp.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtsftp.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtsftp.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtsftp.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtsftp.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtsftp.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtsftp.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtsftp.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtsftp.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtsftp.Properties.ValidateOnEnterKey = True
        Me.txtsftp.Size = New System.Drawing.Size(390, 20)
        Me.txtsftp.TabIndex = 7
        Me.txtsftp.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.txtsftp.ToolTip = "Url de Puntos Colombia"
        '
        'HgiLabel12
        '
        Me.HgiLabel12.Location = New System.Drawing.Point(27, 165)
        Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel12.Name = "HgiLabel12"
        Me.HgiLabel12.P_Defecto = CType(0, Byte)
        Me.HgiLabel12.P_Edicion = CType(1, Byte)
        Me.HgiLabel12.Size = New System.Drawing.Size(46, 20)
        Me.HgiLabel12.TabIndex = 172
        Me.HgiLabel12.Text = "Ruta Sftp"
        Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdGrabar
        '
        Me.CmdGrabar.BackColor = System.Drawing.SystemColors.Window
        Me.CmdGrabar.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdGrabar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdGrabar.Image = Global.HGInetFormularios.My.Resources.Resources.save
        Me.CmdGrabar.Location = New System.Drawing.Point(451, 237)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdGrabar.Size = New System.Drawing.Size(34, 34)
        Me.CmdGrabar.TabIndex = 10
        Me.CmdGrabar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdGrabar.UseVisualStyleBackColor = False
        '
        'TxtToken
        '
        Me.TxtToken.AutoSize = True
        Me.TxtToken.Location = New System.Drawing.Point(95, 235)
        Me.TxtToken.Name = "TxtToken"
        Me.TxtToken.Size = New System.Drawing.Size(36, 13)
        Me.TxtToken.TabIndex = 170
        Me.TxtToken.Text = "Token"
        '
        'txturlPc
        '
        Me.txturlPc.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txturlPc.EnterMoveNextControl = True
        Me.txturlPc.Location = New System.Drawing.Point(95, 13)
        Me.txturlPc.Name = "txturlPc"
        Me.txturlPc.P_Defecto = CType(0, Byte)
        Me.txturlPc.P_Edicion = CType(1, Byte)
        Me.txturlPc.P_HgiNavegar = Nothing
        Me.txturlPc.P_Muestra = True
        Me.txturlPc.P_Tabla = ""
        Me.txturlPc.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txturlPc.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txturlPc.Properties.Appearance.Options.UseBackColor = True
        Me.txturlPc.Properties.Appearance.Options.UseForeColor = True
        Me.txturlPc.Properties.Appearance.Options.UseTextOptions = True
        Me.txturlPc.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txturlPc.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txturlPc.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txturlPc.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txturlPc.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txturlPc.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txturlPc.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txturlPc.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txturlPc.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txturlPc.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txturlPc.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txturlPc.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txturlPc.Properties.ValidateOnEnterKey = True
        Me.txturlPc.Size = New System.Drawing.Size(390, 20)
        Me.txturlPc.TabIndex = 0
        Me.txturlPc.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.txturlPc.ToolTip = "Url de Puntos Colombia"
        '
        'HgiLabel11
        '
        Me.HgiLabel11.Location = New System.Drawing.Point(27, 13)
        Me.HgiLabel11.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel11.Name = "HgiLabel11"
        Me.HgiLabel11.P_Defecto = CType(0, Byte)
        Me.HgiLabel11.P_Edicion = CType(1, Byte)
        Me.HgiLabel11.Size = New System.Drawing.Size(63, 20)
        Me.HgiLabel11.TabIndex = 168
        Me.HgiLabel11.Text = "Url Puntos C."
        Me.HgiLabel11.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtclaveCertificado
        '
        Me.txtclaveCertificado.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtclaveCertificado.EnterMoveNextControl = True
        Me.txtclaveCertificado.Location = New System.Drawing.Point(95, 79)
        Me.txtclaveCertificado.Name = "txtclaveCertificado"
        Me.txtclaveCertificado.P_Defecto = CType(0, Byte)
        Me.txtclaveCertificado.P_Edicion = CType(1, Byte)
        Me.txtclaveCertificado.P_HgiNavegar = Nothing
        Me.txtclaveCertificado.P_Muestra = True
        Me.txtclaveCertificado.P_Tabla = ""
        Me.txtclaveCertificado.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtclaveCertificado.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtclaveCertificado.Properties.Appearance.Options.UseBackColor = True
        Me.txtclaveCertificado.Properties.Appearance.Options.UseForeColor = True
        Me.txtclaveCertificado.Properties.Appearance.Options.UseTextOptions = True
        Me.txtclaveCertificado.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtclaveCertificado.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtclaveCertificado.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtclaveCertificado.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtclaveCertificado.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtclaveCertificado.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtclaveCertificado.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtclaveCertificado.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtclaveCertificado.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtclaveCertificado.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtclaveCertificado.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtclaveCertificado.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtclaveCertificado.Properties.ValidateOnEnterKey = True
        Me.txtclaveCertificado.Size = New System.Drawing.Size(390, 20)
        Me.txtclaveCertificado.TabIndex = 3
        Me.txtclaveCertificado.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.txtclaveCertificado.ToolTip = "Clave del Certificado de Puntos Colombia"
        '
        'HgiLabel10
        '
        Me.HgiLabel10.Location = New System.Drawing.Point(27, 79)
        Me.HgiLabel10.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel10.Name = "HgiLabel10"
        Me.HgiLabel10.P_Defecto = CType(0, Byte)
        Me.HgiLabel10.P_Edicion = CType(1, Byte)
        Me.HgiLabel10.Size = New System.Drawing.Size(55, 20)
        Me.HgiLabel10.TabIndex = 166
        Me.HgiLabel10.Text = "Clave Cert."
        Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtScope
        '
        Me.txtScope.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtScope.EnterMoveNextControl = True
        Me.txtScope.Location = New System.Drawing.Point(95, 143)
        Me.txtScope.Name = "txtScope"
        Me.txtScope.P_Defecto = CType(0, Byte)
        Me.txtScope.P_Edicion = CType(1, Byte)
        Me.txtScope.P_HgiNavegar = Nothing
        Me.txtScope.P_Muestra = True
        Me.txtScope.P_Tabla = ""
        Me.txtScope.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtScope.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtScope.Properties.Appearance.Options.UseBackColor = True
        Me.txtScope.Properties.Appearance.Options.UseForeColor = True
        Me.txtScope.Properties.Appearance.Options.UseTextOptions = True
        Me.txtScope.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtScope.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtScope.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtScope.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtScope.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtScope.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtScope.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtScope.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtScope.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtScope.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtScope.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtScope.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtScope.Properties.ValidateOnEnterKey = True
        Me.txtScope.Size = New System.Drawing.Size(150, 20)
        Me.txtScope.TabIndex = 6
        Me.txtScope.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.txtScope.ToolTip = "Este es un dato que se requiere para la conexión (OOB)"
        '
        'HgiLabel9
        '
        Me.HgiLabel9.Location = New System.Drawing.Point(26, 143)
        Me.HgiLabel9.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel9.Name = "HgiLabel9"
        Me.HgiLabel9.P_Defecto = CType(0, Byte)
        Me.HgiLabel9.P_Edicion = CType(1, Byte)
        Me.HgiLabel9.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel9.TabIndex = 164
        Me.HgiLabel9.Text = "Scope"
        Me.HgiLabel9.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtClientSecret
        '
        Me.txtClientSecret.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtClientSecret.EnterMoveNextControl = True
        Me.txtClientSecret.Location = New System.Drawing.Point(95, 121)
        Me.txtClientSecret.Name = "txtClientSecret"
        Me.txtClientSecret.P_Defecto = CType(0, Byte)
        Me.txtClientSecret.P_Edicion = CType(1, Byte)
        Me.txtClientSecret.P_HgiNavegar = Nothing
        Me.txtClientSecret.P_Muestra = True
        Me.txtClientSecret.P_Tabla = ""
        Me.txtClientSecret.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtClientSecret.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtClientSecret.Properties.Appearance.Options.UseBackColor = True
        Me.txtClientSecret.Properties.Appearance.Options.UseForeColor = True
        Me.txtClientSecret.Properties.Appearance.Options.UseTextOptions = True
        Me.txtClientSecret.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtClientSecret.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtClientSecret.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtClientSecret.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtClientSecret.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtClientSecret.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtClientSecret.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtClientSecret.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtClientSecret.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtClientSecret.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtClientSecret.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtClientSecret.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtClientSecret.Properties.ValidateOnEnterKey = True
        Me.txtClientSecret.Size = New System.Drawing.Size(390, 20)
        Me.txtClientSecret.TabIndex = 5
        Me.txtClientSecret.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.txtClientSecret.ToolTip = "Client Secret, este es un dato que suministra Puntos Colombia, y se puede refresc" &
    "ar desde su cuenta en PC."
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Location = New System.Drawing.Point(26, 121)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = CType(1, Byte)
        Me.HgiLabel8.Size = New System.Drawing.Size(61, 20)
        Me.HgiLabel8.TabIndex = 162
        Me.HgiLabel8.Text = "Client Secret"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtClientID
        '
        Me.txtClientID.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtClientID.EnterMoveNextControl = True
        Me.txtClientID.Location = New System.Drawing.Point(95, 100)
        Me.txtClientID.Name = "txtClientID"
        Me.txtClientID.P_Defecto = CType(0, Byte)
        Me.txtClientID.P_Edicion = CType(1, Byte)
        Me.txtClientID.P_HgiNavegar = Nothing
        Me.txtClientID.P_Muestra = True
        Me.txtClientID.P_Tabla = ""
        Me.txtClientID.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtClientID.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtClientID.Properties.Appearance.Options.UseBackColor = True
        Me.txtClientID.Properties.Appearance.Options.UseForeColor = True
        Me.txtClientID.Properties.Appearance.Options.UseTextOptions = True
        Me.txtClientID.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtClientID.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtClientID.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtClientID.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtClientID.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtClientID.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtClientID.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtClientID.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtClientID.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtClientID.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtClientID.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtClientID.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtClientID.Properties.ValidateOnEnterKey = True
        Me.txtClientID.Size = New System.Drawing.Size(390, 20)
        Me.txtClientID.TabIndex = 4
        Me.txtClientID.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.txtClientID.ToolTip = "Client ID, este es un dato que suministra Puntos Colombia"
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(26, 100)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = CType(1, Byte)
        Me.HgiLabel7.Size = New System.Drawing.Size(41, 20)
        Me.HgiLabel7.TabIndex = 160
        Me.HgiLabel7.Text = "Client ID"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtPrefijo
        '
        Me.TxtPrefijo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPrefijo.EnterMoveNextControl = True
        Me.TxtPrefijo.Location = New System.Drawing.Point(95, 35)
        Me.TxtPrefijo.Name = "TxtPrefijo"
        Me.TxtPrefijo.P_Defecto = CType(0, Byte)
        Me.TxtPrefijo.P_Edicion = CType(1, Byte)
        Me.TxtPrefijo.P_HgiNavegar = Nothing
        Me.TxtPrefijo.P_Muestra = True
        Me.TxtPrefijo.P_Tabla = ""
        Me.TxtPrefijo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPrefijo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPrefijo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPrefijo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPrefijo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPrefijo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPrefijo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPrefijo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPrefijo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPrefijo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPrefijo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPrefijo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPrefijo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPrefijo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPrefijo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPrefijo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPrefijo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPrefijo.Properties.ValidateOnEnterKey = True
        Me.TxtPrefijo.Size = New System.Drawing.Size(390, 20)
        Me.TxtPrefijo.TabIndex = 1
        Me.TxtPrefijo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtPrefijo.ToolTip = "Codigo del Aliado (partnerCode)"
        '
        'TxtFecha
        '
        Me.TxtFecha.EditValue = New Date(2019, 3, 28, 10, 25, 0, 0)
        Me.TxtFecha.EnterMoveNextControl = True
        Me.TxtFecha.Location = New System.Drawing.Point(95, 251)
        Me.TxtFecha.Name = "TxtFecha"
        Me.TxtFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.TxtFecha.Properties.Mask.EditMask = ""
        Me.TxtFecha.Size = New System.Drawing.Size(150, 20)
        Me.TxtFecha.TabIndex = 158
        Me.TxtFecha.Visible = False
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel6.Appearance.Options.UseFont = True
        Me.HgiLabel6.Location = New System.Drawing.Point(26, 251)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = CType(1, Byte)
        Me.HgiLabel6.Size = New System.Drawing.Size(23, 20)
        Me.HgiLabel6.TabIndex = 153
        Me.HgiLabel6.Text = "Hora"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel6.Visible = False
        '
        'TxtRuta
        '
        Me.TxtRuta.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtRuta.EnterMoveNextControl = True
        Me.TxtRuta.Location = New System.Drawing.Point(95, 57)
        Me.TxtRuta.Name = "TxtRuta"
        Me.TxtRuta.P_Defecto = CType(0, Byte)
        Me.TxtRuta.P_Edicion = CType(1, Byte)
        Me.TxtRuta.P_HgiNavegar = Nothing
        Me.TxtRuta.P_Muestra = False
        Me.TxtRuta.P_Tabla = ""
        Me.TxtRuta.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtRuta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtRuta.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtRuta.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtRuta.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtRuta.Properties.MaxLength = 200
        Me.TxtRuta.Size = New System.Drawing.Size(351, 20)
        Me.TxtRuta.TabIndex = 2
        Me.TxtRuta.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtRuta.ToolTip = "Ruta del Certificado de Puntos Colombia"
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(26, 59)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = CType(1, Byte)
        Me.HgiLabel5.Size = New System.Drawing.Size(51, 13)
        Me.HgiLabel5.TabIndex = 109
        Me.HgiLabel5.Text = "Ruta Cert."
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiBtnBuscarRuta
        '
        Me.HgiBtnBuscarRuta.DeshabilitaM = True
        Me.HgiBtnBuscarRuta.Location = New System.Drawing.Point(449, 55)
        Me.HgiBtnBuscarRuta.Name = "HgiBtnBuscarRuta"
        Me.HgiBtnBuscarRuta.Oculta = False
        Me.HgiBtnBuscarRuta.P_Edicion = CType(1, Byte)
        Me.HgiBtnBuscarRuta.Size = New System.Drawing.Size(36, 23)
        ToolTipTitleItem2.Appearance.Image = CType(resources.GetObject("resource.Image2"), System.Drawing.Image)
        ToolTipTitleItem2.Appearance.Options.UseImage = True
        ToolTipTitleItem2.ImageOptions.Image = CType(resources.GetObject("resource.Image3"), System.Drawing.Image)
        ToolTipTitleItem2.Text = "Seleccionar Origen o Destino"
        ToolTipItem2.LeftIndent = 6
        ToolTipItem2.Text = "Seleccionar la ruta de origen o destino para importar o exportar los datos de la " &
    "tabla seleccionada en el formato elegido."
        SuperToolTip2.Items.Add(ToolTipTitleItem2)
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.HgiBtnBuscarRuta.SuperTip = SuperToolTip2
        Me.HgiBtnBuscarRuta.TabIndex = 156
        Me.HgiBtnBuscarRuta.Text = "..."
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(27, 232)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = CType(1, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(55, 20)
        Me.HgiLabel4.TabIndex = 107
        Me.HgiLabel4.Text = "Token Auth"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(26, 35)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(55, 20)
        Me.HgiLabel3.TabIndex = 45
        Me.HgiLabel3.Text = "Cod. Aliado"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'FrmPuntos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(591, 378)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPuntos"
        Me.Text = "Parametrización de Puntos"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.DgrFPago, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DgrFPago.ResumeLayout(False)
        Me.Productos.ResumeLayout(False)
        CType(Me.DgrProductos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FPago.ResumeLayout(False)
        CType(Me.DgrFormaPago, System.ComponentModel.ISupportInitialize).EndInit()
        Me.VrPuntos.ResumeLayout(False)
        Me.VrPuntos.PerformLayout()
        CType(Me.TxtVrPuntos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPuntos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Puntos.ResumeLayout(False)
        Me.Puntos.PerformLayout()
        CType(Me.txtclavesftp.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtusuariosftp.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtsftp.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txturlPc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtclaveCertificado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtScope.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClientSecret.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClientID.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPrefijo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtRuta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrFPago As FworkHgi.HgiTab
    Friend WithEvents Productos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents FPago As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DgrProductos As FworkHgi.HgiGrid
    Friend WithEvents TblGrupo As FworkHgi.HgiComboTabla
    Friend WithEvents TblLinea As FworkHgi.HgiComboTabla
    Friend WithEvents CmdConsultar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents VrPuntos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TblFPago As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtVrPuntos As FworkHgi.HgiText
    Public WithEvents TxtPuntos As FworkHgi.HgiText
    Friend WithEvents DgrFormaPago As FworkHgi.HgiGrid
    Friend WithEvents btnGrabar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Puntos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TxtRuta As FworkHgi.HgiText
    Private WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Public WithEvents HgiBtnBuscarRuta As FworkHgi.HgiBoton
    Friend WithEvents TxtFecha As DevExpress.XtraEditors.TimeEdit
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents TxtPrefijo As FworkHgi.HgiText
    Friend WithEvents txtScope As FworkHgi.HgiText
    Friend WithEvents HgiLabel9 As FworkHgi.HgiLabel
    Friend WithEvents txtClientSecret As FworkHgi.HgiText
    Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
    Friend WithEvents txtClientID As FworkHgi.HgiText
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents txturlPc As FworkHgi.HgiText
    Friend WithEvents HgiLabel11 As FworkHgi.HgiLabel
    Friend WithEvents txtclaveCertificado As FworkHgi.HgiText
    Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
    Friend WithEvents TxtToken As Label
    Public WithEvents CmdGrabar As Button
    Friend WithEvents HgiLabel14 As FworkHgi.HgiLabel
    Friend WithEvents txtusuariosftp As FworkHgi.HgiText
    Friend WithEvents HgiLabel13 As FworkHgi.HgiLabel
    Friend WithEvents txtsftp As FworkHgi.HgiText
    Friend WithEvents HgiLabel12 As FworkHgi.HgiLabel
    Public WithEvents HgiBuscarKeySftp As FworkHgi.HgiBoton
    Friend WithEvents txtclavesftp As FworkHgi.HgiText
End Class
