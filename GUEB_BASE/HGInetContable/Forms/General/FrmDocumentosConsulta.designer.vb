<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDocumentosConsulta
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDocumentosConsulta))
        Me.CmdImprimir = New FworkHgi.HgiBoton()
        Me.CmdEliminar = New FworkHgi.HgiBoton()
        Me.CmdGrabar = New FworkHgi.HgiBoton()
        Me.Diferencia1 = New FworkHgi.HgiText()
        Me.TotalCredito = New FworkHgi.HgiText()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.DgrDetallePago = New FworkHgi.HgiGrid()
        Me.PanelTitulo = New DevExpress.XtraEditors.PanelControl()
        Me.LbLTituloTransaccion = New FworkHgi.HgiLabel()
        Me.PanelBotones = New DevExpress.XtraEditors.PanelControl()
        Me.CmdGestion = New FworkHgi.HgiBoton()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.CmdCambiar = New FworkHgi.HgiBoton()
        Me.CmdAnular = New FworkHgi.HgiBoton()
        Me.PanelTotales = New DevExpress.XtraEditors.GroupControl()
        Me.TblActivo = New FworkHgi.HgiComboTabla()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCuenta1 = New FworkHgi.HgiComboTabla()
        Me.CboTercero = New FworkHgi.HgiComboTabla()
        Me.TxtDebito1 = New FworkHgi.HgiText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.PanelDetalle = New DevExpress.XtraEditors.GroupControl()
        CType(Me.Diferencia1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TotalCredito.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetallePago, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBotones.SuspendLayout()
        CType(Me.PanelTotales, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTotales.SuspendLayout()
        CType(Me.TxtDebito1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDetalle.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmdImprimir
        '
        Me.CmdImprimir.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdImprimir.Enabled = False
        Me.CmdImprimir.Image = Global.HgiNetContable.PrintRibbonControllerResources.RibbonPrintPreview_PrintDirectLarge
        Me.CmdImprimir.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdImprimir.Location = New System.Drawing.Point(0, 162)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.Oculta = False
        Me.CmdImprimir.P_Edicion = CType(1, Byte)
        Me.CmdImprimir.Size = New System.Drawing.Size(48, 54)
        Me.CmdImprimir.TabIndex = 21
        Me.CmdImprimir.TabStop = False
        Me.CmdImprimir.Text = "&Imprimir"
        '
        'CmdEliminar
        '
        Me.CmdEliminar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdEliminar.Enabled = False
        Me.CmdEliminar.Image = Global.HgiNetContable.XRDesignRibbonControllerResources.RibbonUserDesigner_HtmlStopLarge
        Me.CmdEliminar.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdEliminar.Location = New System.Drawing.Point(0, 54)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Oculta = False
        Me.CmdEliminar.P_Edicion = CType(1, Byte)
        Me.CmdEliminar.Size = New System.Drawing.Size(48, 54)
        Me.CmdEliminar.TabIndex = 20
        Me.CmdEliminar.TabStop = False
        Me.CmdEliminar.Text = "&Eliminar"
        '
        'CmdGrabar
        '
        Me.CmdGrabar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdGrabar.Enabled = False
        Me.CmdGrabar.Image = Global.HgiNetContable.XRDesignRibbonControllerResources.RibbonUserDesigner_SaveFileAsLarge
        Me.CmdGrabar.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdGrabar.Location = New System.Drawing.Point(0, 0)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Oculta = False
        Me.CmdGrabar.P_Edicion = CType(1, Byte)
        Me.CmdGrabar.Size = New System.Drawing.Size(48, 54)
        Me.CmdGrabar.TabIndex = 10
        Me.CmdGrabar.Text = "&Grabar"
        '
        'Diferencia1
        '
        Me.Diferencia1.EnterMoveNextControl = True
        Me.Diferencia1.Location = New System.Drawing.Point(833, 25)
        Me.Diferencia1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.Diferencia1.Name = "Diferencia1"
        Me.Diferencia1.P_Defecto = CType(1, Byte)
        Me.Diferencia1.P_Edicion = CType(1, Byte)
        Me.Diferencia1.P_HgiNavegar = Nothing
        Me.Diferencia1.P_Muestra = True
        Me.Diferencia1.P_Tabla = ""
        Me.Diferencia1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Diferencia1.Properties.Appearance.ForeColor = System.Drawing.Color.Red
        Me.Diferencia1.Properties.Appearance.Options.UseFont = True
        Me.Diferencia1.Properties.Appearance.Options.UseForeColor = True
        Me.Diferencia1.Properties.Appearance.Options.UseTextOptions = True
        Me.Diferencia1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.Diferencia1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Diferencia1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.Diferencia1.Properties.AutoHeight = False
        Me.Diferencia1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Diferencia1.Properties.Mask.EditMask = "n"
        Me.Diferencia1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.Diferencia1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.Diferencia1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Diferencia1.Size = New System.Drawing.Size(114, 20)
        Me.Diferencia1.TabIndex = 18
        Me.Diferencia1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TotalCredito
        '
        Me.TotalCredito.EnterMoveNextControl = True
        Me.TotalCredito.Location = New System.Drawing.Point(615, 49)
        Me.TotalCredito.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TotalCredito.Name = "TotalCredito"
        Me.TotalCredito.P_Defecto = CType(1, Byte)
        Me.TotalCredito.P_Edicion = CType(1, Byte)
        Me.TotalCredito.P_HgiNavegar = Nothing
        Me.TotalCredito.P_Muestra = True
        Me.TotalCredito.P_Tabla = ""
        Me.TotalCredito.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TotalCredito.Properties.Appearance.Options.UseFont = True
        Me.TotalCredito.Properties.Appearance.Options.UseTextOptions = True
        Me.TotalCredito.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TotalCredito.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TotalCredito.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TotalCredito.Properties.AutoHeight = False
        Me.TotalCredito.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TotalCredito.Properties.Mask.EditMask = "n"
        Me.TotalCredito.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TotalCredito.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TotalCredito.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TotalCredito.Size = New System.Drawing.Size(114, 20)
        Me.TotalCredito.TabIndex = 16
        Me.TotalCredito.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel6.Location = New System.Drawing.Point(764, 23)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = CType(1, Byte)
        Me.HgiLabel6.Size = New System.Drawing.Size(57, 20)
        Me.HgiLabel6.TabIndex = 17
        Me.HgiLabel6.Text = "Diferencia"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel5.Location = New System.Drawing.Point(562, 47)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = CType(1, Byte)
        Me.HgiLabel5.Size = New System.Drawing.Size(41, 20)
        Me.HgiLabel5.TabIndex = 15
        Me.HgiLabel5.Text = "Credito"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrDetallePago
        '
        Me.DgrDetallePago.Adicionar = True
        Me.DgrDetallePago.CamposAnt = True
        Me.DgrDetallePago.Defecto = True
        Me.DgrDetallePago.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgrDetallePago.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetallePago.Location = New System.Drawing.Point(2, 24)
        Me.DgrDetallePago.LookAndFeel.SkinName = "Black"
        Me.DgrDetallePago.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetallePago.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetallePago.MuestraGrupo = False
        Me.DgrDetallePago.MuestraTitulo = False
        Me.DgrDetallePago.Name = "DgrDetallePago"
        Me.DgrDetallePago.P_Edicion = CType(1, Byte)
        Me.DgrDetallePago.Size = New System.Drawing.Size(963, 369)
        Me.DgrDetallePago.SoloLectura = False
        Me.DgrDetallePago.SoloLecturaW = False
        Me.DgrDetallePago.TabIndex = 0
        Me.DgrDetallePago.TeclaMaestro = False
        Me.DgrDetallePago.Titulo = "Documentos del Pago"
        Me.DgrDetallePago.ValidaCeros = True
        '
        'PanelTitulo
        '
        Me.PanelTitulo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelTitulo.ContentImage = Global.HgiNetContable.My.Resources.Resources.untitled
        Me.PanelTitulo.Controls.Add(Me.LbLTituloTransaccion)
        Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Size = New System.Drawing.Size(1015, 38)
        Me.PanelTitulo.TabIndex = 2
        Me.PanelTitulo.Visible = False
        '
        'LbLTituloTransaccion
        '
        Me.LbLTituloTransaccion.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LbLTituloTransaccion.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!)
        Me.LbLTituloTransaccion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LbLTituloTransaccion.Location = New System.Drawing.Point(0, 0)
        Me.LbLTituloTransaccion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LbLTituloTransaccion.Name = "LbLTituloTransaccion"
        Me.LbLTituloTransaccion.P_Defecto = CType(0, Byte)
        Me.LbLTituloTransaccion.P_Edicion = CType(1, Byte)
        Me.LbLTituloTransaccion.Size = New System.Drawing.Size(272, 33)
        Me.LbLTituloTransaccion.TabIndex = 3
        Me.LbLTituloTransaccion.Text = "Documentos Contables"
        Me.LbLTituloTransaccion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PanelBotones
        '
        Me.PanelBotones.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelBotones.ContentImageAlignment = System.Drawing.ContentAlignment.BottomCenter
        Me.PanelBotones.Controls.Add(Me.CmdGestion)
        Me.PanelBotones.Controls.Add(Me.CmdCargar)
        Me.PanelBotones.Controls.Add(Me.CmdCambiar)
        Me.PanelBotones.Controls.Add(Me.CmdImprimir)
        Me.PanelBotones.Controls.Add(Me.CmdAnular)
        Me.PanelBotones.Controls.Add(Me.CmdEliminar)
        Me.PanelBotones.Controls.Add(Me.CmdGrabar)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelBotones.Location = New System.Drawing.Point(967, 38)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Size = New System.Drawing.Size(48, 523)
        Me.PanelBotones.TabIndex = 4
        Me.PanelBotones.Visible = False
        '
        'CmdGestion
        '
        Me.CmdGestion.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdGestion.Appearance.Options.UseFont = True
        Me.CmdGestion.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdGestion.Enabled = False
        Me.CmdGestion.Image = Global.HgiNetContable.PrintRibbonControllerResources.RibbonPrintPreview_PrintSetupLarge
        Me.CmdGestion.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdGestion.Location = New System.Drawing.Point(0, 324)
        Me.CmdGestion.Name = "CmdGestion"
        Me.CmdGestion.Oculta = False
        Me.CmdGestion.P_Edicion = CType(1, Byte)
        Me.CmdGestion.Size = New System.Drawing.Size(48, 54)
        Me.CmdGestion.TabIndex = 181
        Me.CmdGestion.Text = "&Gestion"
        Me.CmdGestion.Visible = False
        '
        'CmdCargar
        '
        Me.CmdCargar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdCargar.Appearance.Options.UseFont = True
        Me.CmdCargar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdCargar.Enabled = False
        Me.CmdCargar.Image = Global.HgiNetContable.XRDesignRibbonControllerResources.RibbonUserDesigner_CopyLarge
        Me.CmdCargar.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdCargar.Location = New System.Drawing.Point(0, 270)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = CType(1, Byte)
        Me.CmdCargar.Size = New System.Drawing.Size(48, 54)
        Me.CmdCargar.TabIndex = 180
        Me.CmdCargar.Text = "&Cargar"
        Me.CmdCargar.Visible = False
        '
        'CmdCambiar
        '
        Me.CmdCambiar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdCambiar.Appearance.Options.UseFont = True
        Me.CmdCambiar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdCambiar.Enabled = False
        Me.CmdCambiar.Image = Global.HgiNetContable.PrintRibbonControllerResources.RibbonPrintPreview_PrintSetupLarge
        Me.CmdCambiar.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdCambiar.Location = New System.Drawing.Point(0, 216)
        Me.CmdCambiar.Name = "CmdCambiar"
        Me.CmdCambiar.Oculta = False
        Me.CmdCambiar.P_Edicion = CType(1, Byte)
        Me.CmdCambiar.Size = New System.Drawing.Size(48, 54)
        Me.CmdCambiar.TabIndex = 179
        Me.CmdCambiar.Text = "&Cambiar"
        Me.CmdCambiar.Visible = False
        '
        'CmdAnular
        '
        Me.CmdAnular.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdAnular.Appearance.Options.UseFont = True
        Me.CmdAnular.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdAnular.Enabled = False
        Me.CmdAnular.Image = Global.HgiNetContable.XRDesignRibbonControllerResources.RibbonUserDesigner_CutLarge
        Me.CmdAnular.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdAnular.Location = New System.Drawing.Point(0, 108)
        Me.CmdAnular.Name = "CmdAnular"
        Me.CmdAnular.Oculta = False
        Me.CmdAnular.P_Edicion = CType(1, Byte)
        Me.CmdAnular.Size = New System.Drawing.Size(48, 54)
        Me.CmdAnular.TabIndex = 178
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
        Me.PanelTotales.Controls.Add(Me.TblActivo)
        Me.PanelTotales.Controls.Add(Me.TblSubCCosto)
        Me.PanelTotales.Controls.Add(Me.TblCCosto)
        Me.PanelTotales.Controls.Add(Me.TblCuenta1)
        Me.PanelTotales.Controls.Add(Me.CboTercero)
        Me.PanelTotales.Controls.Add(Me.TxtDebito1)
        Me.PanelTotales.Controls.Add(Me.HgiLabel2)
        Me.PanelTotales.Controls.Add(Me.Diferencia1)
        Me.PanelTotales.Controls.Add(Me.HgiLabel6)
        Me.PanelTotales.Controls.Add(Me.TotalCredito)
        Me.PanelTotales.Controls.Add(Me.HgiLabel5)
        Me.PanelTotales.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelTotales.Location = New System.Drawing.Point(0, 433)
        Me.PanelTotales.LookAndFeel.UseDefaultLookAndFeel = False
        Me.PanelTotales.LookAndFeel.UseWindowsXPTheme = True
        Me.PanelTotales.Name = "PanelTotales"
        Me.PanelTotales.Size = New System.Drawing.Size(967, 128)
        Me.PanelTotales.TabIndex = 11
        Me.PanelTotales.Text = "Cuadre del Movimiento"
        '
        'TblActivo
        '
        Me.TblActivo._EsConsulta = True
        Me.TblActivo._EsGrid = True
        Me.TblActivo._EsPersonaliza = False
        Me.TblActivo.BackColor = System.Drawing.Color.Transparent
        Me.TblActivo.CampoClave1 = Nothing
        Me.TblActivo.CampoDes = Nothing
        Me.TblActivo.Location = New System.Drawing.Point(10, 104)
        Me.TblActivo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblActivo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblActivo.Name = "TblActivo"
        Me.TblActivo.P_Edicion = CType(1, Byte)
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
        Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblSubCCosto.CampoClave1 = Nothing
        Me.TblSubCCosto.CampoDes = Nothing
        Me.TblSubCCosto.Location = New System.Drawing.Point(10, 83)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = CType(1, Byte)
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
        Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblCCosto.CampoClave1 = Nothing
        Me.TblCCosto.CampoDes = Nothing
        Me.TblCCosto.Location = New System.Drawing.Point(10, 62)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = CType(1, Byte)
        Me.TblCCosto.P_STT = Nothing
        Me.TblCCosto.P_Tooltip = Nothing
        Me.TblCCosto.PReadOnly = False
        Me.TblCCosto.Size = New System.Drawing.Size(388, 20)
        Me.TblCCosto.TabIndex = 23
        Me.TblCCosto.Tabla = "TblCCosto"
        Me.TblCCosto.titulo = "C.Costo"
        '
        'TblCuenta1
        '
        Me.TblCuenta1._EsConsulta = True
        Me.TblCuenta1._EsGrid = True
        Me.TblCuenta1._EsPersonaliza = False
        Me.TblCuenta1.BackColor = System.Drawing.Color.Transparent
        Me.TblCuenta1.CampoClave1 = Nothing
        Me.TblCuenta1.CampoDes = Nothing
        Me.TblCuenta1.Location = New System.Drawing.Point(10, 20)
        Me.TblCuenta1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuenta1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuenta1.Name = "TblCuenta1"
        Me.TblCuenta1.P_Edicion = CType(1, Byte)
        Me.TblCuenta1.P_STT = Nothing
        Me.TblCuenta1.P_Tooltip = Nothing
        Me.TblCuenta1.PReadOnly = False
        Me.TblCuenta1.Size = New System.Drawing.Size(388, 20)
        Me.TblCuenta1.TabIndex = 22
        Me.TblCuenta1.Tabla = "TblPlanContable"
        Me.TblCuenta1.titulo = "Cuenta"
        '
        'CboTercero
        '
        Me.CboTercero._EsConsulta = True
        Me.CboTercero._EsGrid = True
        Me.CboTercero._EsPersonaliza = False
        Me.CboTercero.BackColor = System.Drawing.Color.Transparent
        Me.CboTercero.CampoClave1 = Nothing
        Me.CboTercero.CampoDes = Nothing
        Me.CboTercero.Location = New System.Drawing.Point(10, 41)
        Me.CboTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.CboTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.CboTercero.Name = "CboTercero"
        Me.CboTercero.P_Edicion = CType(1, Byte)
        Me.CboTercero.P_STT = Nothing
        Me.CboTercero.P_Tooltip = Nothing
        Me.CboTercero.PReadOnly = False
        Me.CboTercero.Size = New System.Drawing.Size(388, 20)
        Me.CboTercero.TabIndex = 21
        Me.CboTercero.Tabla = "TblTerceros"
        Me.CboTercero.titulo = "Tercero"
        '
        'TxtDebito1
        '
        Me.TxtDebito1.EnterMoveNextControl = True
        Me.TxtDebito1.Location = New System.Drawing.Point(615, 25)
        Me.TxtDebito1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDebito1.Name = "TxtDebito1"
        Me.TxtDebito1.P_Defecto = CType(1, Byte)
        Me.TxtDebito1.P_Edicion = CType(1, Byte)
        Me.TxtDebito1.P_HgiNavegar = Nothing
        Me.TxtDebito1.P_Muestra = True
        Me.TxtDebito1.P_Tabla = ""
        Me.TxtDebito1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDebito1.Properties.Appearance.Options.UseFont = True
        Me.TxtDebito1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDebito1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDebito1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDebito1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDebito1.Properties.AutoHeight = False
        Me.TxtDebito1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDebito1.Properties.Mask.EditMask = "n"
        Me.TxtDebito1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDebito1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDebito1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDebito1.Size = New System.Drawing.Size(114, 20)
        Me.TxtDebito1.TabIndex = 20
        Me.TxtDebito1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Location = New System.Drawing.Point(562, 23)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(36, 20)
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
        Me.PanelDetalle.Controls.Add(Me.DgrDetallePago)
        Me.PanelDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelDetalle.Location = New System.Drawing.Point(0, 38)
        Me.PanelDetalle.Name = "PanelDetalle"
        Me.PanelDetalle.Size = New System.Drawing.Size(967, 395)
        Me.PanelDetalle.TabIndex = 7
        Me.PanelDetalle.Text = "Movimiento"
        '
        'FrmDocumentosConsulta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1015, 561)
        Me.Controls.Add(Me.PanelDetalle)
        Me.Controls.Add(Me.PanelTotales)
        Me.Controls.Add(Me.PanelBotones)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmDocumentosConsulta"
        Me.Text = "Documentos Contables"
        CType(Me.Diferencia1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TotalCredito.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetallePago, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBotones.ResumeLayout(False)
        CType(Me.PanelTotales, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTotales.ResumeLayout(False)
        Me.PanelTotales.PerformLayout()
        CType(Me.TxtDebito1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDetalle.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DgrDetallePago As FworkHgi.HgiGrid
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents Diferencia1 As FworkHgi.HgiText
    Friend WithEvents TotalCredito As FworkHgi.HgiText
    Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
    Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
    Friend WithEvents CmdEliminar As FworkHgi.HgiBoton
    Friend WithEvents PanelTitulo As DevExpress.XtraEditors.PanelControl
    Friend WithEvents LbLTituloTransaccion As FworkHgi.HgiLabel
    Friend WithEvents PanelBotones As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelDetalle As DevExpress.XtraEditors.GroupControl
    Friend WithEvents PanelTotales As DevExpress.XtraEditors.GroupControl
    Friend WithEvents CmdAnular As FworkHgi.HgiBoton
    Friend WithEvents CmdCambiar As FworkHgi.HgiBoton
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents TxtDebito1 As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents CboTercero As FworkHgi.HgiComboTabla
    Friend WithEvents TblCuenta1 As FworkHgi.HgiComboTabla
    Friend WithEvents CmdGestion As FworkHgi.HgiBoton
    Friend WithEvents TblActivo As FworkHgi.HgiComboTabla
    Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
End Class
