<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConDocumentos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConDocumentos))
        Me.CmdImprimir = New FworkHgi.HgiBoton()
        Me.CmdEliminar = New FworkHgi.HgiBoton()
        Me.CmdGrabar = New FworkHgi.HgiBoton()
        Me.TxtDiferencia = New FworkHgi.HgiText()
        Me.TxtTotalCredito = New FworkHgi.HgiText()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.DatFecha1 = New FworkHgi.HgiFecha()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.Documento = New FworkHgi.HgiText()
        Me.Comprobante = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo = New DevExpress.XtraEditors.PanelControl()
        Me.LbLTituloTransaccion = New FworkHgi.HgiLabel()
        Me.PanelDocumento = New DevExpress.XtraEditors.PanelControl()
        Me.LblAnulado = New FworkHgi.HgiLabel()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.PanelBotones = New DevExpress.XtraEditors.PanelControl()
        Me.CmdImprimirLote = New FworkHgi.HgiBoton()
        Me.CmdGestion = New FworkHgi.HgiBoton()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.CmdCambiar = New FworkHgi.HgiBoton()
        Me.CmdAnular = New FworkHgi.HgiBoton()
        Me.PanelTotales = New DevExpress.XtraEditors.GroupControl()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtObservaciones = New FworkHgi.HgiMemoText()
        Me.TblActivo = New FworkHgi.HgiComboTabla()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCuenta = New FworkHgi.HgiComboTabla()
        Me.CboTercero = New FworkHgi.HgiComboTabla()
        Me.TxtTotalDebito = New FworkHgi.HgiText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.PanelDetalle = New DevExpress.XtraEditors.GroupControl()
        CType(Me.TxtDiferencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTotalCredito.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha1.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Documento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDocumento.SuspendLayout()
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBotones.SuspendLayout()
        CType(Me.PanelTotales, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTotales.SuspendLayout()
        CType(Me.TxtObservaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTotalDebito.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDetalle.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmdImprimir
        '
        Me.CmdImprimir.DeshabilitaM = True
        Me.CmdImprimir.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdImprimir.Enabled = False
        Me.CmdImprimir.ImageOptions.Image = Global.HgiNetContable.PrintRibbonControllerResources.RibbonPrintPreview_PrintDirectLarge
        Me.CmdImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdImprimir.Location = New System.Drawing.Point(0, 162)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.Oculta = False
        Me.CmdImprimir.P_Edicion = 1
        Me.CmdImprimir.Size = New System.Drawing.Size(48, 54)
        Me.CmdImprimir.TabIndex = 21
        Me.CmdImprimir.TabStop = False
        Me.CmdImprimir.Text = "&Imprimir"
        '
        'CmdEliminar
        '
        Me.CmdEliminar.DeshabilitaM = True
        Me.CmdEliminar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdEliminar.Enabled = False
        Me.CmdEliminar.ImageOptions.Image = Global.HgiNetContable.XRDesignRibbonControllerResources.RibbonUserDesigner_HtmlStopLarge
        Me.CmdEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdEliminar.Location = New System.Drawing.Point(0, 54)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Oculta = False
        Me.CmdEliminar.P_Edicion = 1
        Me.CmdEliminar.Size = New System.Drawing.Size(48, 54)
        Me.CmdEliminar.TabIndex = 20
        Me.CmdEliminar.TabStop = False
        Me.CmdEliminar.Text = "&Eliminar"
        '
        'CmdGrabar
        '
        Me.CmdGrabar.DeshabilitaM = True
        Me.CmdGrabar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdGrabar.Enabled = False
        Me.CmdGrabar.ImageOptions.Image = Global.HgiNetContable.XRDesignRibbonControllerResources.RibbonUserDesigner_SaveFileAsLarge
        Me.CmdGrabar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdGrabar.Location = New System.Drawing.Point(0, 0)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Oculta = False
        Me.CmdGrabar.P_Edicion = 1
        Me.CmdGrabar.Size = New System.Drawing.Size(48, 54)
        Me.CmdGrabar.TabIndex = 0
        Me.CmdGrabar.Text = "&Grabar"
        '
        'TxtDiferencia
        '
        Me.TxtDiferencia.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiferencia.EnterMoveNextControl = True
        Me.TxtDiferencia.Location = New System.Drawing.Point(663, 26)
        Me.TxtDiferencia.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDiferencia.Name = "TxtDiferencia"
        Me.TxtDiferencia.P_Defecto = CType(1, Byte)
        Me.TxtDiferencia.P_Edicion = 1
        Me.TxtDiferencia.P_HgiNavegar = Nothing
        Me.TxtDiferencia.P_Muestra = False
        Me.TxtDiferencia.P_Tabla = ""
        Me.TxtDiferencia.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDiferencia.Properties.Appearance.ForeColor = System.Drawing.Color.Red
        Me.TxtDiferencia.Properties.Appearance.Options.UseFont = True
        Me.TxtDiferencia.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiferencia.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiferencia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiferencia.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiferencia.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiferencia.Properties.AutoHeight = False
        Me.TxtDiferencia.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiferencia.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiferencia.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiferencia.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiferencia.Size = New System.Drawing.Size(114, 20)
        Me.TxtDiferencia.TabIndex = 18
        Me.TxtDiferencia.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtTotalCredito
        '
        Me.TxtTotalCredito.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTotalCredito.EnterMoveNextControl = True
        Me.TxtTotalCredito.Location = New System.Drawing.Point(466, 50)
        Me.TxtTotalCredito.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtTotalCredito.Name = "TxtTotalCredito"
        Me.TxtTotalCredito.P_Defecto = CType(1, Byte)
        Me.TxtTotalCredito.P_Edicion = 1
        Me.TxtTotalCredito.P_HgiNavegar = Nothing
        Me.TxtTotalCredito.P_Muestra = False
        Me.TxtTotalCredito.P_Tabla = ""
        Me.TxtTotalCredito.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTotalCredito.Properties.Appearance.Options.UseFont = True
        Me.TxtTotalCredito.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTotalCredito.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTotalCredito.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTotalCredito.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTotalCredito.Properties.AutoHeight = False
        Me.TxtTotalCredito.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTotalCredito.Properties.Mask.EditMask = "n0"
        Me.TxtTotalCredito.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtTotalCredito.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtTotalCredito.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtTotalCredito.Size = New System.Drawing.Size(114, 20)
        Me.TxtTotalCredito.TabIndex = 16
        Me.TxtTotalCredito.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel6.Appearance.Options.UseBackColor = True
        Me.HgiLabel6.Appearance.Options.UseFont = True
        Me.HgiLabel6.Location = New System.Drawing.Point(594, 24)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(48, 20)
        Me.HgiLabel6.TabIndex = 17
        Me.HgiLabel6.Text = "Diferencia"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel5.Appearance.Options.UseBackColor = True
        Me.HgiLabel5.Appearance.Options.UseFont = True
        Me.HgiLabel5.Location = New System.Drawing.Point(413, 48)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(35, 20)
        Me.HgiLabel5.TabIndex = 15
        Me.HgiLabel5.Text = "Credito"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha1
        '
        Me.DatFecha1.EditValue = Nothing
        Me.DatFecha1.EnterMoveNextControl = True
        Me.DatFecha1.Location = New System.Drawing.Point(78, 32)
        Me.DatFecha1.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha1.Name = "DatFecha1"
        Me.DatFecha1.P_Defecto = CType(0, Byte)
        Me.DatFecha1.P_HgiNavegar = Nothing
        Me.DatFecha1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecha1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecha1.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecha1.Properties.Appearance.Options.UseFont = True
        Me.DatFecha1.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecha1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecha1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecha1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecha1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecha1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecha1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecha1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecha1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecha1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha1.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha1.Properties.ValidateOnEnterKey = True
        Me.DatFecha1.Size = New System.Drawing.Size(108, 20)
        Me.DatFecha1.TabIndex = 4
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.DesactivarEvento = False
        Me.DgrDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(2, 23)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(1246, 311)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 0
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = "Documentos del Pago"
        Me.DgrDetalle.ValidaCeros = True
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseBackColor = True
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 32)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel3.TabIndex = 3
        Me.HgiLabel3.Text = "Fecha"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Documento
        '
        Me.Documento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.Documento.Dock = System.Windows.Forms.DockStyle.Right
        Me.Documento.EnterMoveNextControl = True
        Me.Documento.Location = New System.Drawing.Point(1128, 0)
        Me.Documento.MinimumSize = New System.Drawing.Size(0, 20)
        Me.Documento.Name = "Documento"
        Me.Documento.P_Defecto = CType(0, Byte)
        Me.Documento.P_Edicion = 1
        Me.Documento.P_HgiNavegar = Nothing
        Me.Documento.P_Muestra = False
        Me.Documento.P_Tabla = ""
        Me.Documento.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Documento.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Documento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Documento.Properties.Appearance.Options.UseBackColor = True
        Me.Documento.Properties.Appearance.Options.UseFont = True
        Me.Documento.Properties.Appearance.Options.UseForeColor = True
        Me.Documento.Properties.Appearance.Options.UseTextOptions = True
        Me.Documento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Documento.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.Documento.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.Documento.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.Documento.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.Documento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Documento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Documento.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Documento.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Documento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Documento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Documento.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Documento.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Documento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Documento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Documento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Documento.Size = New System.Drawing.Size(170, 40)
        Me.Documento.TabIndex = 2
        Me.Documento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Comprobante
        '
        Me.Comprobante._EsConsulta = False
        Me.Comprobante._EsGrid = False
        Me.Comprobante._EsPersonaliza = False
        Me.Comprobante._EsTactil = False
        Me.Comprobante.BackColor = System.Drawing.Color.Transparent
        Me.Comprobante.CampoClave1 = Nothing
        Me.Comprobante.CampoDes = Nothing
        Me.Comprobante.Location = New System.Drawing.Point(5, 10)
        Me.Comprobante.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Comprobante.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Comprobante.Name = "Comprobante"
        Me.Comprobante.P_Edicion = 1
        Me.Comprobante.P_STT = Nothing
        Me.Comprobante.P_Tooltip = Nothing
        Me.Comprobante.PReadOnly = False
        Me.Comprobante.Size = New System.Drawing.Size(408, 20)
        Me.Comprobante.TabIndex = 0
        Me.Comprobante.Tabla = "TblComprobantes"
        Me.Comprobante.titulo = "Comprobante"
        '
        'PanelTitulo
        '
        Me.PanelTitulo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelTitulo.ContentImage = Global.HgiNetContable.My.Resources.Resources.untitled
        Me.PanelTitulo.Controls.Add(Me.LbLTituloTransaccion)
        Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Size = New System.Drawing.Size(1298, 38)
        Me.PanelTitulo.TabIndex = 2
        Me.PanelTitulo.Visible = False
        '
        'LbLTituloTransaccion
        '
        Me.LbLTituloTransaccion.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LbLTituloTransaccion.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbLTituloTransaccion.Appearance.Options.UseBackColor = True
        Me.LbLTituloTransaccion.Appearance.Options.UseFont = True
        Me.LbLTituloTransaccion.Appearance.Options.UseTextOptions = True
        Me.LbLTituloTransaccion.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LbLTituloTransaccion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LbLTituloTransaccion.Location = New System.Drawing.Point(0, 0)
        Me.LbLTituloTransaccion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LbLTituloTransaccion.Name = "LbLTituloTransaccion"
        Me.LbLTituloTransaccion.P_Defecto = CType(0, Byte)
        Me.LbLTituloTransaccion.P_Edicion = 1
        Me.LbLTituloTransaccion.Size = New System.Drawing.Size(110, 20)
        Me.LbLTituloTransaccion.TabIndex = 3
        Me.LbLTituloTransaccion.Text = "Documentos Contables"
        Me.LbLTituloTransaccion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PanelDocumento
        '
        Me.PanelDocumento.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.PanelDocumento.Appearance.Options.UseBackColor = True
        Me.PanelDocumento.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelDocumento.Controls.Add(Me.LblAnulado)
        Me.PanelDocumento.Controls.Add(Me.DatFecha1)
        Me.PanelDocumento.Controls.Add(Me.HgiLabel8)
        Me.PanelDocumento.Controls.Add(Me.HgiLabel3)
        Me.PanelDocumento.Controls.Add(Me.Comprobante)
        Me.PanelDocumento.Controls.Add(Me.Documento)
        Me.PanelDocumento.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelDocumento.Location = New System.Drawing.Point(0, 38)
        Me.PanelDocumento.Name = "PanelDocumento"
        Me.PanelDocumento.Size = New System.Drawing.Size(1298, 59)
        Me.PanelDocumento.TabIndex = 0
        '
        'LblAnulado
        '
        Me.LblAnulado.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblAnulado.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblAnulado.Appearance.ForeColor = System.Drawing.Color.Red
        Me.LblAnulado.Appearance.Options.UseBackColor = True
        Me.LblAnulado.Appearance.Options.UseFont = True
        Me.LblAnulado.Appearance.Options.UseForeColor = True
        Me.LblAnulado.Appearance.Options.UseTextOptions = True
        Me.LblAnulado.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.LblAnulado.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
        Me.LblAnulado.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LblAnulado.Dock = System.Windows.Forms.DockStyle.Right
        Me.LblAnulado.Location = New System.Drawing.Point(708, 0)
        Me.LblAnulado.Margin = New System.Windows.Forms.Padding(0)
        Me.LblAnulado.MaximumSize = New System.Drawing.Size(0, 80)
        Me.LblAnulado.MinimumSize = New System.Drawing.Size(0, 38)
        Me.LblAnulado.Name = "LblAnulado"
        Me.LblAnulado.P_Defecto = CType(0, Byte)
        Me.LblAnulado.P_Edicion = -1
        Me.LblAnulado.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.LblAnulado.Size = New System.Drawing.Size(339, 45)
        Me.LblAnulado.TabIndex = 8
        Me.LblAnulado.Text = "Documento Anulado"
        Me.LblAnulado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LblAnulado.Visible = False
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel8.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel8.Appearance.Options.UseBackColor = True
        Me.HgiLabel8.Appearance.Options.UseFont = True
        Me.HgiLabel8.Appearance.Options.UseTextOptions = True
        Me.HgiLabel8.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiLabel8.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
        Me.HgiLabel8.Dock = System.Windows.Forms.DockStyle.Right
        Me.HgiLabel8.Location = New System.Drawing.Point(1047, 0)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 40)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = 1
        Me.HgiLabel8.Size = New System.Drawing.Size(81, 40)
        Me.HgiLabel8.TabIndex = 1
        Me.HgiLabel8.Text = "Documento"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PanelBotones
        '
        Me.PanelBotones.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelBotones.ContentImageAlignment = System.Drawing.ContentAlignment.BottomCenter
        Me.PanelBotones.Controls.Add(Me.CmdImprimirLote)
        Me.PanelBotones.Controls.Add(Me.CmdGestion)
        Me.PanelBotones.Controls.Add(Me.CmdCargar)
        Me.PanelBotones.Controls.Add(Me.CmdCambiar)
        Me.PanelBotones.Controls.Add(Me.CmdImprimir)
        Me.PanelBotones.Controls.Add(Me.CmdAnular)
        Me.PanelBotones.Controls.Add(Me.CmdEliminar)
        Me.PanelBotones.Controls.Add(Me.CmdGrabar)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelBotones.Location = New System.Drawing.Point(1250, 97)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Size = New System.Drawing.Size(48, 464)
        Me.PanelBotones.TabIndex = 1
        '
        'CmdImprimirLote
        '
        Me.CmdImprimirLote.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdImprimirLote.Appearance.Options.UseFont = True
        Me.CmdImprimirLote.DeshabilitaM = True
        Me.CmdImprimirLote.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdImprimirLote.Enabled = False
        Me.CmdImprimirLote.ImageOptions.Image = Global.HgiNetContable.PrintRibbonControllerResources.RibbonPrintPreview_PrintLarge
        Me.CmdImprimirLote.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdImprimirLote.Location = New System.Drawing.Point(0, 382)
        Me.CmdImprimirLote.Name = "CmdImprimirLote"
        Me.CmdImprimirLote.Oculta = False
        Me.CmdImprimirLote.P_Edicion = 2
        Me.CmdImprimirLote.Size = New System.Drawing.Size(48, 54)
        Me.CmdImprimirLote.TabIndex = 22
        Me.CmdImprimirLote.Text = "&Lote"
        '
        'CmdGestion
        '
        Me.CmdGestion.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdGestion.Appearance.Options.UseFont = True
        Me.CmdGestion.DeshabilitaM = True
        Me.CmdGestion.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdGestion.Enabled = False
        Me.CmdGestion.ImageOptions.Image = Global.HgiNetContable.PrintRibbonControllerResources.RibbonPrintPreview_PrintSetupLarge
        Me.CmdGestion.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdGestion.Location = New System.Drawing.Point(0, 328)
        Me.CmdGestion.Name = "CmdGestion"
        Me.CmdGestion.Oculta = False
        Me.CmdGestion.P_Edicion = 1
        Me.CmdGestion.Size = New System.Drawing.Size(48, 54)
        Me.CmdGestion.TabIndex = 181
        Me.CmdGestion.TabStop = False
        Me.CmdGestion.Text = "&Gestion"
        Me.CmdGestion.Visible = False
        '
        'CmdCargar
        '
        Me.CmdCargar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdCargar.Appearance.Options.UseFont = True
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdCargar.Enabled = False
        Me.CmdCargar.ImageOptions.Image = Global.HgiNetContable.XRDesignRibbonControllerResources.RibbonUserDesigner_CopyLarge
        Me.CmdCargar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdCargar.Location = New System.Drawing.Point(0, 274)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = 1
        Me.CmdCargar.Size = New System.Drawing.Size(48, 54)
        Me.CmdCargar.TabIndex = 180
        Me.CmdCargar.TabStop = False
        Me.CmdCargar.Text = "&Cargar"
        Me.CmdCargar.Visible = False
        '
        'CmdCambiar
        '
        Me.CmdCambiar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdCambiar.Appearance.Options.UseFont = True
        Me.CmdCambiar.DeshabilitaM = True
        Me.CmdCambiar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdCambiar.Enabled = False
        Me.CmdCambiar.ImageOptions.Image = Global.HgiNetContable.PrintRibbonControllerResources.RibbonPrintPreview_PrintSetupLarge
        Me.CmdCambiar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdCambiar.Location = New System.Drawing.Point(0, 216)
        Me.CmdCambiar.Name = "CmdCambiar"
        Me.CmdCambiar.Oculta = False
        Me.CmdCambiar.P_Edicion = 1
        Me.CmdCambiar.Size = New System.Drawing.Size(48, 58)
        Me.CmdCambiar.TabIndex = 179
        Me.CmdCambiar.TabStop = False
        Me.CmdCambiar.Text = "&Cambiar"
        Me.CmdCambiar.Visible = False
        '
        'CmdAnular
        '
        Me.CmdAnular.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdAnular.Appearance.Options.UseFont = True
        Me.CmdAnular.DeshabilitaM = True
        Me.CmdAnular.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdAnular.Enabled = False
        Me.CmdAnular.ImageOptions.Image = Global.HgiNetContable.XRDesignRibbonControllerResources.RibbonUserDesigner_CutLarge
        Me.CmdAnular.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdAnular.Location = New System.Drawing.Point(0, 108)
        Me.CmdAnular.Name = "CmdAnular"
        Me.CmdAnular.Oculta = False
        Me.CmdAnular.P_Edicion = 1
        Me.CmdAnular.Size = New System.Drawing.Size(48, 54)
        Me.CmdAnular.TabIndex = 178
        Me.CmdAnular.TabStop = False
        Me.CmdAnular.Text = "&Anular"
        '
        'PanelTotales
        '
        Me.PanelTotales.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelTotales.AppearanceCaption.ForeColor = System.Drawing.Color.Black
        Me.PanelTotales.AppearanceCaption.Options.UseFont = True
        Me.PanelTotales.AppearanceCaption.Options.UseForeColor = True
        Me.PanelTotales.AppearanceCaption.Options.UseTextOptions = True
        Me.PanelTotales.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.PanelTotales.Controls.Add(Me.HgiLabel1)
        Me.PanelTotales.Controls.Add(Me.TxtObservaciones)
        Me.PanelTotales.Controls.Add(Me.TblActivo)
        Me.PanelTotales.Controls.Add(Me.TblSubCCosto)
        Me.PanelTotales.Controls.Add(Me.TblCCosto)
        Me.PanelTotales.Controls.Add(Me.TblCuenta)
        Me.PanelTotales.Controls.Add(Me.CboTercero)
        Me.PanelTotales.Controls.Add(Me.TxtTotalDebito)
        Me.PanelTotales.Controls.Add(Me.HgiLabel2)
        Me.PanelTotales.Controls.Add(Me.TxtDiferencia)
        Me.PanelTotales.Controls.Add(Me.HgiLabel6)
        Me.PanelTotales.Controls.Add(Me.TxtTotalCredito)
        Me.PanelTotales.Controls.Add(Me.HgiLabel5)
        Me.PanelTotales.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelTotales.Location = New System.Drawing.Point(0, 433)
        Me.PanelTotales.LookAndFeel.UseDefaultLookAndFeel = False
        Me.PanelTotales.LookAndFeel.UseWindowsXPTheme = True
        Me.PanelTotales.Name = "PanelTotales"
        Me.PanelTotales.Size = New System.Drawing.Size(1250, 128)
        Me.PanelTotales.TabIndex = 11
        Me.PanelTotales.Text = "Cuadre del Documento"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseBackColor = True
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(950, 26)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(71, 20)
        Me.HgiLabel1.TabIndex = 30
        Me.HgiLabel1.Text = "Observaciones"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtObservaciones
        '
        Me.TxtObservaciones.Location = New System.Drawing.Point(948, 50)
        Me.TxtObservaciones.Name = "TxtObservaciones"
        Me.TxtObservaciones.P_Defecto = CType(0, Byte)
        Me.TxtObservaciones.P_HgiNavegar = Nothing
        Me.TxtObservaciones.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtObservaciones.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtObservaciones.Properties.Appearance.Options.UseBackColor = True
        Me.TxtObservaciones.Properties.Appearance.Options.UseForeColor = True
        Me.TxtObservaciones.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtObservaciones.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtObservaciones.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtObservaciones.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtObservaciones.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtObservaciones.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtObservaciones.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtObservaciones.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtObservaciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtObservaciones.Properties.LinesCount = 6
        Me.TxtObservaciones.Size = New System.Drawing.Size(451, 69)
        Me.TxtObservaciones.TabIndex = 29
        '
        'TblActivo
        '
        Me.TblActivo._EsConsulta = True
        Me.TblActivo._EsGrid = True
        Me.TblActivo._EsPersonaliza = False
        Me.TblActivo._EsTactil = False
        Me.TblActivo.BackColor = System.Drawing.Color.Transparent
        Me.TblActivo.CampoClave1 = Nothing
        Me.TblActivo.CampoDes = Nothing
        Me.TblActivo.Location = New System.Drawing.Point(10, 104)
        Me.TblActivo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblActivo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblActivo.Name = "TblActivo"
        Me.TblActivo.P_Edicion = 1
        Me.TblActivo.P_STT = Nothing
        Me.TblActivo.P_Tooltip = Nothing
        Me.TblActivo.PReadOnly = False
        Me.TblActivo.Size = New System.Drawing.Size(388, 20)
        Me.TblActivo.TabIndex = 25
        Me.TblActivo.Tabla = "TblConActivos"
        Me.TblActivo.titulo = "Activo"
        '
        'TblSubCCosto
        '
        Me.TblSubCCosto._EsConsulta = True
        Me.TblSubCCosto._EsGrid = True
        Me.TblSubCCosto._EsPersonaliza = False
        Me.TblSubCCosto._EsTactil = False
        Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblSubCCosto.CampoClave1 = Nothing
        Me.TblSubCCosto.CampoDes = Nothing
        Me.TblSubCCosto.Location = New System.Drawing.Point(10, 83)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = 1
        Me.TblSubCCosto.P_STT = Nothing
        Me.TblSubCCosto.P_Tooltip = Nothing
        Me.TblSubCCosto.PReadOnly = False
        Me.TblSubCCosto.Size = New System.Drawing.Size(388, 20)
        Me.TblSubCCosto.TabIndex = 24
        Me.TblSubCCosto.Tabla = "TblSubCCosto"
        Me.TblSubCCosto.titulo = "Sub C.Costo"
        '
        'TblCCosto
        '
        Me.TblCCosto._EsConsulta = True
        Me.TblCCosto._EsGrid = True
        Me.TblCCosto._EsPersonaliza = False
        Me.TblCCosto._EsTactil = False
        Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblCCosto.CampoClave1 = Nothing
        Me.TblCCosto.CampoDes = Nothing
        Me.TblCCosto.Location = New System.Drawing.Point(10, 62)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = 1
        Me.TblCCosto.P_STT = Nothing
        Me.TblCCosto.P_Tooltip = Nothing
        Me.TblCCosto.PReadOnly = False
        Me.TblCCosto.Size = New System.Drawing.Size(388, 20)
        Me.TblCCosto.TabIndex = 23
        Me.TblCCosto.Tabla = "TblCCosto"
        Me.TblCCosto.titulo = "C.Costo"
        '
        'TblCuenta
        '
        Me.TblCuenta._EsConsulta = True
        Me.TblCuenta._EsGrid = True
        Me.TblCuenta._EsPersonaliza = False
        Me.TblCuenta._EsTactil = False
        Me.TblCuenta.BackColor = System.Drawing.Color.Transparent
        Me.TblCuenta.CampoClave1 = Nothing
        Me.TblCuenta.CampoDes = Nothing
        Me.TblCuenta.Location = New System.Drawing.Point(10, 20)
        Me.TblCuenta.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuenta.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuenta.Name = "TblCuenta"
        Me.TblCuenta.P_Edicion = 1
        Me.TblCuenta.P_STT = Nothing
        Me.TblCuenta.P_Tooltip = Nothing
        Me.TblCuenta.PReadOnly = False
        Me.TblCuenta.Size = New System.Drawing.Size(388, 20)
        Me.TblCuenta.TabIndex = 22
        Me.TblCuenta.Tabla = "TblPlanContable"
        Me.TblCuenta.titulo = "Cuenta"
        '
        'CboTercero
        '
        Me.CboTercero._EsConsulta = True
        Me.CboTercero._EsGrid = True
        Me.CboTercero._EsPersonaliza = False
        Me.CboTercero._EsTactil = False
        Me.CboTercero.BackColor = System.Drawing.Color.Transparent
        Me.CboTercero.CampoClave1 = Nothing
        Me.CboTercero.CampoDes = Nothing
        Me.CboTercero.Location = New System.Drawing.Point(10, 41)
        Me.CboTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.CboTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.CboTercero.Name = "CboTercero"
        Me.CboTercero.P_Edicion = 1
        Me.CboTercero.P_STT = Nothing
        Me.CboTercero.P_Tooltip = Nothing
        Me.CboTercero.PReadOnly = False
        Me.CboTercero.Size = New System.Drawing.Size(388, 20)
        Me.CboTercero.TabIndex = 21
        Me.CboTercero.Tabla = "TblTerceros"
        Me.CboTercero.titulo = "Tercero"
        '
        'TxtTotalDebito
        '
        Me.TxtTotalDebito.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTotalDebito.EnterMoveNextControl = True
        Me.TxtTotalDebito.Location = New System.Drawing.Point(466, 26)
        Me.TxtTotalDebito.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtTotalDebito.Name = "TxtTotalDebito"
        Me.TxtTotalDebito.P_Defecto = CType(1, Byte)
        Me.TxtTotalDebito.P_Edicion = 1
        Me.TxtTotalDebito.P_HgiNavegar = Nothing
        Me.TxtTotalDebito.P_Muestra = False
        Me.TxtTotalDebito.P_Tabla = ""
        Me.TxtTotalDebito.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTotalDebito.Properties.Appearance.Options.UseFont = True
        Me.TxtTotalDebito.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTotalDebito.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTotalDebito.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTotalDebito.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTotalDebito.Properties.AutoHeight = False
        Me.TxtTotalDebito.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTotalDebito.Properties.Mask.EditMask = "n0"
        Me.TxtTotalDebito.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtTotalDebito.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtTotalDebito.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtTotalDebito.Size = New System.Drawing.Size(114, 20)
        Me.TxtTotalDebito.TabIndex = 20
        Me.TxtTotalDebito.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseBackColor = True
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(413, 24)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(31, 20)
        Me.HgiLabel2.TabIndex = 19
        Me.HgiLabel2.Text = "Debito"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PanelDetalle
        '
        Me.PanelDetalle.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelDetalle.AppearanceCaption.ForeColor = System.Drawing.Color.Black
        Me.PanelDetalle.AppearanceCaption.Options.UseFont = True
        Me.PanelDetalle.AppearanceCaption.Options.UseForeColor = True
        Me.PanelDetalle.AppearanceCaption.Options.UseTextOptions = True
        Me.PanelDetalle.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.PanelDetalle.Controls.Add(Me.DgrDetalle)
        Me.PanelDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelDetalle.Location = New System.Drawing.Point(0, 97)
        Me.PanelDetalle.Name = "PanelDetalle"
        Me.PanelDetalle.Size = New System.Drawing.Size(1250, 336)
        Me.PanelDetalle.TabIndex = 2
        Me.PanelDetalle.Text = "Detalle de Documento"
        '
        'FrmConDocumentos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1298, 561)
        Me.Controls.Add(Me.PanelDetalle)
        Me.Controls.Add(Me.PanelTotales)
        Me.Controls.Add(Me.PanelBotones)
        Me.Controls.Add(Me.PanelDocumento)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmConDocumentos"
        Me.Text = "Documentos Contables"
        CType(Me.TxtDiferencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTotalCredito.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha1.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Documento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDocumento.ResumeLayout(False)
        Me.PanelDocumento.PerformLayout()
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBotones.ResumeLayout(False)
        CType(Me.PanelTotales, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTotales.ResumeLayout(False)
        Me.PanelTotales.PerformLayout()
        CType(Me.TxtObservaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTotalDebito.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDetalle.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Comprobante As FworkHgi.HgiComboTabla
    Friend WithEvents Documento As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents DatFecha1 As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents TxtDiferencia As FworkHgi.HgiText
    Friend WithEvents TxtTotalCredito As FworkHgi.HgiText
    Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
    Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
    Friend WithEvents CmdEliminar As FworkHgi.HgiBoton
    Friend WithEvents PanelTitulo As DevExpress.XtraEditors.PanelControl
    Friend WithEvents LbLTituloTransaccion As FworkHgi.HgiLabel
    Friend WithEvents PanelDocumento As DevExpress.XtraEditors.PanelControl
    Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
    Friend WithEvents PanelBotones As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelDetalle As DevExpress.XtraEditors.GroupControl
    Friend WithEvents PanelTotales As DevExpress.XtraEditors.GroupControl
    Friend WithEvents CmdAnular As FworkHgi.HgiBoton
    Friend WithEvents CmdCambiar As FworkHgi.HgiBoton
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents TxtTotalDebito As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents CboTercero As FworkHgi.HgiComboTabla
    Friend WithEvents TblCuenta As FworkHgi.HgiComboTabla
    Friend WithEvents CmdGestion As FworkHgi.HgiBoton
    Friend WithEvents TblActivo As FworkHgi.HgiComboTabla
    Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
	Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
	Friend WithEvents CmdImprimirLote As FworkHgi.HgiBoton
    Friend WithEvents LblAnulado As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtObservaciones As FworkHgi.HgiMemoText
End Class
