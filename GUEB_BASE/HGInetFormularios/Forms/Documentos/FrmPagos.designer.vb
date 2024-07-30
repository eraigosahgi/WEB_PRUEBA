<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPagos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPagos))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.CmdImprimir = New FworkHgi.HgiBoton()
        Me.CmdEliminar1 = New FworkHgi.HgiBoton()
        Me.CmdGrabar = New FworkHgi.HgiBoton()
        Me.TxtDiferencia = New FworkHgi.HgiText()
        Me.TxtTotalPago1 = New FworkHgi.HgiText()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.DatFechaPago = New FworkHgi.HgiFecha()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.Observaciones = New FworkHgi.HgiMemoText()
        Me.DgrDetallePago = New FworkHgi.HgiGrid()
        Me.LookUpEditCuenta = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.LookUpEditTercero = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.GridLookUpEditCuenta = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.RepositoryItemGridLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.DgrBanco = New FworkHgi.HgiGrid()
        Me.DgrCartera = New FworkHgi.HgiGrid()
        Me.LblVencimiento = New FworkHgi.HgiLabel()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.TxtDocumento = New FworkHgi.HgiText()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.LbLTituloTransaccion = New FworkHgi.HgiLabel()
        Me.PanelControl2 = New DevExpress.XtraEditors.PanelControl()
        Me.LblAnulado = New FworkHgi.HgiLabel()
        Me.LblNumDoc = New FworkHgi.HgiLabel()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.PanelBotones1 = New DevExpress.XtraEditors.PanelControl()
        Me.CmdGestion = New FworkHgi.HgiBoton()
        Me.CmdImportar = New FworkHgi.HgiBoton()
        Me.CmdIntereses = New FworkHgi.HgiBoton()
        Me.CmdManejo = New FworkHgi.HgiBoton()
        Me.CmdImprimirLote = New FworkHgi.HgiBoton()
        Me.CmdAnular = New FworkHgi.HgiBoton()
        Me.PanelTotales = New DevExpress.XtraEditors.PanelControl()
        Me.LblUsuarioCrea = New FworkHgi.HgiLabel()
        Me.TblTerceroDet = New FworkHgi.HgiComboTabla()
        Me.TblCuenta = New FworkHgi.HgiComboTabla()
        Me.TblConceptos = New FworkHgi.HgiComboTabla()
        Me.GrupoCuadre = New DevExpress.XtraEditors.GroupControl()
        Me.TxtTotalBanco1 = New FworkHgi.HgiText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.PanelEncabezado = New DevExpress.XtraEditors.PanelControl()
        Me.TblVendedor = New FworkHgi.HgiComboTabla()
        Me.TblParametro1 = New FworkHgi.HgiComboTabla()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtBeneficiario = New FworkHgi.HgiText()
        Me.TblMoneda = New FworkHgi.HgiComboTabla()
        Me.TblDependencia = New FworkHgi.HgiComboTabla()
        Me.CboPosFechados = New FworkHgi.HgiCombo()
        Me.LblPosfechados = New FworkHgi.HgiLabel()
        Me.PanelPagos = New DevExpress.XtraEditors.GroupControl()
        Me.PanelBanco = New DevExpress.XtraEditors.GroupControl()
        Me.PanelCartera = New DevExpress.XtraEditors.GroupControl()
        Me.TabPagoCartera = New FworkHgi.HgiTab()
        Me.Cartera = New DevExpress.XtraTab.XtraTabPage()
        Me.TxtPeriodoCartera = New FworkHgi.HgiText()
        Me.LblPeriodoCartera = New FworkHgi.HgiLabel()
        Me.TbAnexos = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrAnexos = New FworkHgi.HgiGrid()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.VerDocumentosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        CType(Me.TxtDiferencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTotalPago1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaPago.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaPago.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Observaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetallePago, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LookUpEditCuenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LookUpEditTercero, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridLookUpEditCuenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemGridLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrBanco, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrCartera, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl2.SuspendLayout()
        CType(Me.PanelBotones1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBotones1.SuspendLayout()
        CType(Me.PanelTotales, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTotales.SuspendLayout()
        CType(Me.GrupoCuadre, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrupoCuadre.SuspendLayout()
        CType(Me.TxtTotalBanco1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelEncabezado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelEncabezado.SuspendLayout()
        CType(Me.TxtBeneficiario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboPosFechados.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelPagos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelPagos.SuspendLayout()
        CType(Me.PanelBanco, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBanco.SuspendLayout()
        CType(Me.PanelCartera, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelCartera.SuspendLayout()
        CType(Me.TabPagoCartera, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPagoCartera.SuspendLayout()
        Me.Cartera.SuspendLayout()
        CType(Me.TxtPeriodoCartera.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TbAnexos.SuspendLayout()
        CType(Me.DgrAnexos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmdImprimir
        '
        Me.CmdImprimir.DeshabilitaM = True
        Me.CmdImprimir.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdImprimir.Enabled = False
        Me.CmdImprimir.ImageOptions.Image = Global.HGInetFormularios.PrintRibbonControllerResource.RibbonPrintPreview_PrintDirectLarge
        Me.CmdImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdImprimir.Location = New System.Drawing.Point(0, 162)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.Oculta = False
        Me.CmdImprimir.P_Edicion = 1
        Me.CmdImprimir.Size = New System.Drawing.Size(48, 69)
        Me.CmdImprimir.TabIndex = 3
        Me.CmdImprimir.TabStop = False
        Me.CmdImprimir.Text = "&Imprimir" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Finalizar"
        '
        'CmdEliminar1
        '
        Me.CmdEliminar1.DeshabilitaM = True
        Me.CmdEliminar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdEliminar1.Enabled = False
        Me.CmdEliminar1.ImageOptions.Image = Global.HGInetFormularios.XRDesignRibbonControllerResource.RibbonUserDesigner_HtmlStopLarge
        Me.CmdEliminar1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdEliminar1.Location = New System.Drawing.Point(0, 54)
        Me.CmdEliminar1.Name = "CmdEliminar1"
        Me.CmdEliminar1.Oculta = False
        Me.CmdEliminar1.P_Edicion = 1
        Me.CmdEliminar1.Size = New System.Drawing.Size(48, 54)
        Me.CmdEliminar1.TabIndex = 1
        Me.CmdEliminar1.TabStop = False
        Me.CmdEliminar1.Text = "&Eliminar"
        '
        'CmdGrabar
        '
        Me.CmdGrabar.DeshabilitaM = True
        Me.CmdGrabar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdGrabar.Enabled = False
        Me.CmdGrabar.ImageOptions.Image = Global.HGInetFormularios.XRDesignRibbonControllerResource.RibbonUserDesigner_SaveFileAsLarge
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
        Me.TxtDiferencia.Location = New System.Drawing.Point(146, 45)
        Me.TxtDiferencia.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDiferencia.Name = "TxtDiferencia"
        Me.TxtDiferencia.P_Defecto = CType(0, Byte)
        Me.TxtDiferencia.P_Edicion = 1
        Me.TxtDiferencia.P_HgiNavegar = Nothing
        Me.TxtDiferencia.P_Muestra = False
        Me.TxtDiferencia.P_Tabla = ""
        Me.TxtDiferencia.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiferencia.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDiferencia.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiferencia.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiferencia.Properties.Appearance.Options.UseFont = True
        Me.TxtDiferencia.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiferencia.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiferencia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDiferencia.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtDiferencia.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiferencia.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtDiferencia.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtDiferencia.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiferencia.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiferencia.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiferencia.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiferencia.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiferencia.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiferencia.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiferencia.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiferencia.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiferencia.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDiferencia.Properties.AutoHeight = False
        Me.TxtDiferencia.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiferencia.Size = New System.Drawing.Size(91, 20)
        Me.TxtDiferencia.TabIndex = 18
        Me.TxtDiferencia.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtTotalPago1
        '
        Me.TxtTotalPago1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTotalPago1.EnterMoveNextControl = True
        Me.TxtTotalPago1.Location = New System.Drawing.Point(51, 45)
        Me.TxtTotalPago1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtTotalPago1.Name = "TxtTotalPago1"
        Me.TxtTotalPago1.P_Defecto = CType(0, Byte)
        Me.TxtTotalPago1.P_Edicion = 1
        Me.TxtTotalPago1.P_HgiNavegar = Nothing
        Me.TxtTotalPago1.P_Muestra = False
        Me.TxtTotalPago1.P_Tabla = ""
        Me.TxtTotalPago1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTotalPago1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTotalPago1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTotalPago1.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTotalPago1.Properties.Appearance.Options.UseFont = True
        Me.TxtTotalPago1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTotalPago1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTotalPago1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTotalPago1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtTotalPago1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtTotalPago1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtTotalPago1.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtTotalPago1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtTotalPago1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtTotalPago1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtTotalPago1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtTotalPago1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtTotalPago1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtTotalPago1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtTotalPago1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtTotalPago1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTotalPago1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTotalPago1.Properties.AutoHeight = False
        Me.TxtTotalPago1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTotalPago1.Size = New System.Drawing.Size(91, 20)
        Me.TxtTotalPago1.TabIndex = 16
        Me.TxtTotalPago1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel6.Appearance.Options.UseBackColor = True
        Me.HgiLabel6.Appearance.Options.UseFont = True
        Me.HgiLabel6.Location = New System.Drawing.Point(148, 22)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(57, 20)
        Me.HgiLabel6.TabIndex = 17
        Me.HgiLabel6.Text = "Diferencia"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel5.Appearance.Options.UseBackColor = True
        Me.HgiLabel5.Appearance.Options.UseFont = True
        Me.HgiLabel5.Location = New System.Drawing.Point(8, 46)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(28, 20)
        Me.HgiLabel5.TabIndex = 15
        Me.HgiLabel5.Text = "Pago"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaPago
        '
        Me.DatFechaPago.EditValue = Nothing
        Me.DatFechaPago.EnterMoveNextControl = True
        Me.DatFechaPago.Location = New System.Drawing.Point(474, 27)
        Me.DatFechaPago.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaPago.Name = "DatFechaPago"
        Me.DatFechaPago.P_Defecto = CType(0, Byte)
        Me.DatFechaPago.P_HgiNavegar = Nothing
        Me.DatFechaPago.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFechaPago.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaPago.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFechaPago.Properties.Appearance.Options.UseBackColor = True
        Me.DatFechaPago.Properties.Appearance.Options.UseFont = True
        Me.DatFechaPago.Properties.Appearance.Options.UseForeColor = True
        Me.DatFechaPago.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFechaPago.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFechaPago.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFechaPago.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFechaPago.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFechaPago.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFechaPago.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFechaPago.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFechaPago.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaPago.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaPago.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaPago.Properties.ValidateOnEnterKey = True
        Me.DatFechaPago.Size = New System.Drawing.Size(81, 20)
        Me.DatFechaPago.TabIndex = 4
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(474, 6)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecha.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Properties.ValidateOnEnterKey = True
        Me.DatFecha.Size = New System.Drawing.Size(81, 20)
        Me.DatFecha.TabIndex = 3
        '
        'Observaciones
        '
        Me.Observaciones.Location = New System.Drawing.Point(254, 23)
        Me.Observaciones.Name = "Observaciones"
        Me.Observaciones.P_Defecto = CType(0, Byte)
        Me.Observaciones.P_HgiNavegar = Nothing
        Me.Observaciones.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Observaciones.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Observaciones.Properties.Appearance.Options.UseBackColor = True
        Me.Observaciones.Properties.Appearance.Options.UseForeColor = True
        Me.Observaciones.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Observaciones.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Observaciones.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Observaciones.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Observaciones.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Observaciones.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.Observaciones.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Observaciones.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Observaciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Observaciones.Properties.LinesCount = 6
        Me.Observaciones.Size = New System.Drawing.Size(290, 45)
        Me.Observaciones.TabIndex = 23
        '
        'DgrDetallePago
        '
        Me.DgrDetallePago.Adicionar = True
        Me.DgrDetallePago.AllowDrop = True
        Me.DgrDetallePago.AutoGuardar = True
        Me.DgrDetallePago.CamposAnt = True
        Me.DgrDetallePago.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetallePago.Defecto = True
        Me.DgrDetallePago.DesactivarEvento = False
        Me.DgrDetallePago.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgrDetallePago.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetallePago.Location = New System.Drawing.Point(2, 23)
        Me.DgrDetallePago.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetallePago.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetallePago.MuestraGrupo = False
        Me.DgrDetallePago.MuestraTitulo = False
        Me.DgrDetallePago.Name = "DgrDetallePago"
        Me.DgrDetallePago.P_Edicion = 1
        Me.DgrDetallePago.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.LookUpEditCuenta, Me.LookUpEditTercero, Me.GridLookUpEditCuenta})
        Me.DgrDetallePago.Size = New System.Drawing.Size(1114, 168)
        Me.DgrDetallePago.SoloLectura = False
        Me.DgrDetallePago.SoloLecturaW = False
        Me.DgrDetallePago.TabIndex = 0
        Me.DgrDetallePago.TeclaMaestro = False
        Me.DgrDetallePago.Titulo = "Documentos del Pago"
        Me.DgrDetallePago.ValidaCeros = True
        '
        'LookUpEditCuenta
        '
        Me.LookUpEditCuenta.AutoHeight = False
        Me.LookUpEditCuenta.AutoSearchColumnIndex = 1
        Me.LookUpEditCuenta.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.LookUpEditCuenta.CaseSensitiveSearch = True
        Me.LookUpEditCuenta.ExportMode = DevExpress.XtraEditors.Repository.ExportMode.Value
        Me.LookUpEditCuenta.ImmediatePopup = True
        Me.LookUpEditCuenta.Name = "LookUpEditCuenta"
        Me.LookUpEditCuenta.PopupWidth = 400
        '
        'LookUpEditTercero
        '
        Me.LookUpEditTercero.AutoHeight = False
        Me.LookUpEditTercero.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit
        Me.LookUpEditTercero.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.LookUpEditTercero.ImmediatePopup = True
        Me.LookUpEditTercero.Name = "LookUpEditTercero"
        '
        'GridLookUpEditCuenta
        '
        Me.GridLookUpEditCuenta.AutoHeight = False
        Me.GridLookUpEditCuenta.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit
        Me.GridLookUpEditCuenta.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.GridLookUpEditCuenta.ImmediatePopup = True
        Me.GridLookUpEditCuenta.Name = "GridLookUpEditCuenta"
        Me.GridLookUpEditCuenta.PopupView = Me.RepositoryItemGridLookUpEdit1View
        '
        'RepositoryItemGridLookUpEdit1View
        '
        Me.RepositoryItemGridLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.RepositoryItemGridLookUpEdit1View.Name = "RepositoryItemGridLookUpEdit1View"
        Me.RepositoryItemGridLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.RepositoryItemGridLookUpEdit1View.OptionsView.EnableAppearanceOddRow = True
        Me.RepositoryItemGridLookUpEdit1View.OptionsView.ShowAutoFilterRow = True
        Me.RepositoryItemGridLookUpEdit1View.OptionsView.ShowGroupPanel = False
        '
        'DgrBanco
        '
        Me.DgrBanco.Adicionar = True
        Me.DgrBanco.AutoGuardar = False
        Me.DgrBanco.CamposAnt = True
        Me.DgrBanco.Defecto = True
        Me.DgrBanco.DesactivarEvento = False
        Me.DgrBanco.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgrBanco.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrBanco.Location = New System.Drawing.Point(2, 23)
        Me.DgrBanco.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrBanco.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrBanco.MuestraGrupo = False
        Me.DgrBanco.MuestraTitulo = False
        Me.DgrBanco.Name = "DgrBanco"
        Me.DgrBanco.P_Edicion = 1
        Me.DgrBanco.Size = New System.Drawing.Size(493, 203)
        Me.DgrBanco.SoloLectura = False
        Me.DgrBanco.SoloLecturaW = False
        Me.DgrBanco.TabIndex = 0
        Me.DgrBanco.TeclaMaestro = False
        Me.DgrBanco.Titulo = "Movimiento Bancario"
        Me.DgrBanco.ValidaCeros = True
        '
        'DgrCartera
        '
        Me.DgrCartera.Adicionar = True
        Me.DgrCartera.AllowDrop = True
        Me.DgrCartera.AutoGuardar = False
        Me.DgrCartera.CamposAnt = True
        Me.DgrCartera.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrCartera.Defecto = True
        Me.DgrCartera.DesactivarEvento = True
        Me.DgrCartera.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgrCartera.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrCartera.Location = New System.Drawing.Point(0, 0)
        Me.DgrCartera.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrCartera.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrCartera.MuestraGrupo = False
        Me.DgrCartera.MuestraTitulo = False
        Me.DgrCartera.Name = "DgrCartera"
        Me.DgrCartera.P_Edicion = 1
        Me.DgrCartera.Size = New System.Drawing.Size(611, 175)
        Me.DgrCartera.SoloLectura = True
        Me.DgrCartera.SoloLecturaW = False
        Me.DgrCartera.TabIndex = 0
        Me.DgrCartera.TeclaMaestro = True
        Me.DgrCartera.Titulo = "Cartera"
        Me.DgrCartera.ValidaCeros = True
        '
        'LblVencimiento
        '
        Me.LblVencimiento.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblVencimiento.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVencimiento.Appearance.Options.UseBackColor = True
        Me.LblVencimiento.Appearance.Options.UseFont = True
        Me.LblVencimiento.Location = New System.Drawing.Point(432, 27)
        Me.LblVencimiento.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblVencimiento.Name = "LblVencimiento"
        Me.LblVencimiento.P_Defecto = CType(0, Byte)
        Me.LblVencimiento.P_Edicion = 1
        Me.LblVencimiento.Size = New System.Drawing.Size(37, 20)
        Me.LblVencimiento.TabIndex = 6
        Me.LblVencimiento.Text = "F. Pago"
        Me.LblVencimiento.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseBackColor = True
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Location = New System.Drawing.Point(432, 6)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel3.TabIndex = 4
        Me.HgiLabel3.Text = "Fecha"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDocumento
        '
        Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtDocumento.Dock = System.Windows.Forms.DockStyle.Right
        Me.TxtDocumento.EnterMoveNextControl = True
        Me.TxtDocumento.Location = New System.Drawing.Point(996, 0)
        Me.TxtDocumento.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDocumento.Name = "TxtDocumento"
        Me.TxtDocumento.P_Defecto = CType(0, Byte)
        Me.TxtDocumento.P_Edicion = 1
        Me.TxtDocumento.P_HgiNavegar = Nothing
        Me.TxtDocumento.P_Muestra = False
        Me.TxtDocumento.P_Tabla = ""
        Me.TxtDocumento.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDocumento.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDocumento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumento.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDocumento.Properties.Appearance.Options.UseFont = True
        Me.TxtDocumento.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDocumento.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumento.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtDocumento.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtDocumento.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtDocumento.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtDocumento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDocumento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumento.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDocumento.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDocumento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocumento.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDocumento.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDocumento.Size = New System.Drawing.Size(170, 40)
        Me.TxtDocumento.TabIndex = 1
        Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblTercero
        '
        Me.TblTercero._EsConsulta = False
        Me.TblTercero._EsGrid = False
        Me.TblTercero._EsPersonaliza = False
        Me.TblTercero._EsTactil = False
        Me.TblTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTercero.CampoClave1 = Nothing
        Me.TblTercero.CampoDes = Nothing
        Me.TblTercero.Location = New System.Drawing.Point(5, 6)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = 1
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(408, 20)
        Me.TblTercero.TabIndex = 0
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "Tercero"
        '
        'TblTransaccion
        '
        Me.TblTransaccion._EsConsulta = False
        Me.TblTransaccion._EsGrid = False
        Me.TblTransaccion._EsPersonaliza = False
        Me.TblTransaccion._EsTactil = False
        Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccion.CampoClave1 = Nothing
        Me.TblTransaccion.CampoDes = Nothing
        Me.TblTransaccion.Location = New System.Drawing.Point(5, 6)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = 1
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(408, 20)
        Me.TblTransaccion.TabIndex = 0
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "Transacción"
        '
        'PanelControl1
        '
        Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl1.Controls.Add(Me.LbLTituloTransaccion)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(1166, 38)
        Me.PanelControl1.TabIndex = 2
        Me.PanelControl1.Visible = False
        '
        'LbLTituloTransaccion
        '
        Me.LbLTituloTransaccion.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LbLTituloTransaccion.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!)
        Me.LbLTituloTransaccion.Appearance.Options.UseBackColor = True
        Me.LbLTituloTransaccion.Appearance.Options.UseFont = True
        Me.LbLTituloTransaccion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LbLTituloTransaccion.Location = New System.Drawing.Point(0, 0)
        Me.LbLTituloTransaccion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LbLTituloTransaccion.Name = "LbLTituloTransaccion"
        Me.LbLTituloTransaccion.P_Defecto = CType(0, Byte)
        Me.LbLTituloTransaccion.P_Edicion = 1
        Me.LbLTituloTransaccion.Size = New System.Drawing.Size(264, 33)
        Me.LbLTituloTransaccion.TabIndex = 0
        Me.LbLTituloTransaccion.Text = "Documentos de Pagos"
        Me.LbLTituloTransaccion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelControl2
        '
        Me.PanelControl2.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.PanelControl2.Appearance.Options.UseBackColor = True
        Me.PanelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl2.Controls.Add(Me.LblAnulado)
        Me.PanelControl2.Controls.Add(Me.LblNumDoc)
        Me.PanelControl2.Controls.Add(Me.HgiLabel8)
        Me.PanelControl2.Controls.Add(Me.TblTransaccion)
        Me.PanelControl2.Controls.Add(Me.TxtDocumento)
        Me.PanelControl2.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelControl2.Location = New System.Drawing.Point(0, 38)
        Me.PanelControl2.Name = "PanelControl2"
        Me.PanelControl2.Size = New System.Drawing.Size(1166, 38)
        Me.PanelControl2.TabIndex = 0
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
        Me.LblAnulado.Location = New System.Drawing.Point(391, 0)
        Me.LblAnulado.Margin = New System.Windows.Forms.Padding(0)
        Me.LblAnulado.MaximumSize = New System.Drawing.Size(0, 33)
        Me.LblAnulado.MinimumSize = New System.Drawing.Size(0, 38)
        Me.LblAnulado.Name = "LblAnulado"
        Me.LblAnulado.P_Defecto = CType(0, Byte)
        Me.LblAnulado.P_Edicion = -1
        Me.LblAnulado.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.LblAnulado.Size = New System.Drawing.Size(339, 38)
        Me.LblAnulado.TabIndex = 9
        Me.LblAnulado.Text = "Documento Anulado"
        Me.LblAnulado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LblAnulado.Visible = False
        '
        'LblNumDoc
        '
        Me.LblNumDoc.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblNumDoc.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNumDoc.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LblNumDoc.Appearance.Options.UseBackColor = True
        Me.LblNumDoc.Appearance.Options.UseFont = True
        Me.LblNumDoc.Appearance.Options.UseForeColor = True
        Me.LblNumDoc.Appearance.Options.UseTextOptions = True
        Me.LblNumDoc.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.LblNumDoc.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
        Me.LblNumDoc.Dock = System.Windows.Forms.DockStyle.Right
        Me.LblNumDoc.Location = New System.Drawing.Point(730, 0)
        Me.LblNumDoc.Margin = New System.Windows.Forms.Padding(0)
        Me.LblNumDoc.MaximumSize = New System.Drawing.Size(0, 38)
        Me.LblNumDoc.MinimumSize = New System.Drawing.Size(0, 33)
        Me.LblNumDoc.Name = "LblNumDoc"
        Me.LblNumDoc.P_Defecto = CType(0, Byte)
        Me.LblNumDoc.P_Edicion = 1
        Me.LblNumDoc.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.LblNumDoc.Size = New System.Drawing.Size(130, 33)
        Me.LblNumDoc.TabIndex = 8
        Me.LblNumDoc.Text = "00000000"
        Me.LblNumDoc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LblNumDoc.Visible = False
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel8.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel8.Appearance.Options.UseBackColor = True
        Me.HgiLabel8.Appearance.Options.UseFont = True
        Me.HgiLabel8.Dock = System.Windows.Forms.DockStyle.Right
        Me.HgiLabel8.Location = New System.Drawing.Point(860, 0)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = 1
        Me.HgiLabel8.Size = New System.Drawing.Size(136, 33)
        Me.HgiLabel8.TabIndex = 1
        Me.HgiLabel8.Text = "Documento"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PanelBotones1
        '
        Me.PanelBotones1.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.PanelBotones1.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.PanelBotones1.Appearance.Options.UseBackColor = True
        Me.PanelBotones1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelBotones1.ContentImageAlignment = System.Drawing.ContentAlignment.BottomCenter
        Me.PanelBotones1.Controls.Add(Me.CmdGestion)
        Me.PanelBotones1.Controls.Add(Me.CmdImportar)
        Me.PanelBotones1.Controls.Add(Me.CmdIntereses)
        Me.PanelBotones1.Controls.Add(Me.CmdManejo)
        Me.PanelBotones1.Controls.Add(Me.CmdImprimirLote)
        Me.PanelBotones1.Controls.Add(Me.CmdImprimir)
        Me.PanelBotones1.Controls.Add(Me.CmdAnular)
        Me.PanelBotones1.Controls.Add(Me.CmdEliminar1)
        Me.PanelBotones1.Controls.Add(Me.CmdGrabar)
        Me.PanelBotones1.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelBotones1.Location = New System.Drawing.Point(1118, 76)
        Me.PanelBotones1.Name = "PanelBotones1"
        Me.PanelBotones1.Size = New System.Drawing.Size(48, 569)
        Me.PanelBotones1.TabIndex = 2
        '
        'CmdGestion
        '
        Me.CmdGestion.AllowHtmlTextInToolTip = DevExpress.Utils.DefaultBoolean.[True]
        Me.CmdGestion.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdGestion.Appearance.Options.UseFont = True
        Me.CmdGestion.AppearanceHovered.BorderColor = System.Drawing.Color.Green
        Me.CmdGestion.AppearanceHovered.Image = CType(resources.GetObject("CmdGestion.AppearanceHovered.Image"), System.Drawing.Image)
        Me.CmdGestion.AppearanceHovered.Options.UseBorderColor = True
        Me.CmdGestion.AppearanceHovered.Options.UseImage = True
        Me.CmdGestion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CmdGestion.DeshabilitaM = True
        Me.CmdGestion.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdGestion.Enabled = False
        Me.CmdGestion.ImageOptions.Image = CType(resources.GetObject("CmdGestion.ImageOptions.Image"), System.Drawing.Image)
        Me.CmdGestion.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdGestion.Location = New System.Drawing.Point(0, 393)
        Me.CmdGestion.Name = "CmdGestion"
        Me.CmdGestion.Oculta = False
        Me.CmdGestion.P_Edicion = 2
        Me.CmdGestion.Size = New System.Drawing.Size(48, 54)
        ToolTipTitleItem1.Text = "Aprobar"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Permite cambiar el estado del pago entre aprobado y no aprobado. Los pagos aproba" &
    "dos estarán habilitados para la dispersión de pagos."
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdGestion.SuperTip = SuperToolTip1
        Me.CmdGestion.TabIndex = 185
        Me.CmdGestion.Text = "Aprobar"
        Me.CmdGestion.Visible = False
        '
        'CmdImportar
        '
        Me.CmdImportar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdImportar.Appearance.Options.UseFont = True
        Me.CmdImportar.DeshabilitaM = True
        Me.CmdImportar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdImportar.Enabled = False
        Me.CmdImportar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdImportar.Location = New System.Drawing.Point(0, 339)
        Me.CmdImportar.Name = "CmdImportar"
        Me.CmdImportar.Oculta = False
        Me.CmdImportar.P_Edicion = 2
        Me.CmdImportar.Size = New System.Drawing.Size(48, 54)
        Me.CmdImportar.TabIndex = 184
        Me.CmdImportar.Text = "I&mportar"
        '
        'CmdIntereses
        '
        Me.CmdIntereses.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdIntereses.Appearance.Options.UseFont = True
        Me.CmdIntereses.DeshabilitaM = True
        Me.CmdIntereses.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdIntereses.Enabled = False
        Me.CmdIntereses.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdIntereses.Location = New System.Drawing.Point(0, 285)
        Me.CmdIntereses.Name = "CmdIntereses"
        Me.CmdIntereses.Oculta = True
        Me.CmdIntereses.P_Edicion = 1
        Me.CmdIntereses.Size = New System.Drawing.Size(48, 54)
        Me.CmdIntereses.TabIndex = 182
        Me.CmdIntereses.TabStop = False
        Me.CmdIntereses.Text = "I&ntereses"
        '
        'CmdManejo
        '
        Me.CmdManejo.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdManejo.Appearance.Options.UseFont = True
        Me.CmdManejo.DeshabilitaM = True
        Me.CmdManejo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.CmdManejo.Enabled = False
        Me.CmdManejo.ImageOptions.Image = Global.HGInetFormularios.PrintRibbonControllerResource.RibbonPrintPreview_CustomizeLarge
        Me.CmdManejo.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdManejo.Location = New System.Drawing.Point(0, 515)
        Me.CmdManejo.Name = "CmdManejo"
        Me.CmdManejo.Oculta = False
        Me.CmdManejo.P_Edicion = 1
        Me.CmdManejo.Size = New System.Drawing.Size(48, 54)
        Me.CmdManejo.TabIndex = 181
        Me.CmdManejo.TabStop = False
        Me.CmdManejo.Text = "Proceso"
        '
        'CmdImprimirLote
        '
        Me.CmdImprimirLote.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdImprimirLote.Appearance.Options.UseFont = True
        Me.CmdImprimirLote.DeshabilitaM = True
        Me.CmdImprimirLote.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdImprimirLote.Enabled = False
        Me.CmdImprimirLote.ImageOptions.Image = Global.HGInetFormularios.PrintRibbonControllerResource.RibbonPrintPreview_PrintLarge
        Me.CmdImprimirLote.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdImprimirLote.Location = New System.Drawing.Point(0, 231)
        Me.CmdImprimirLote.Name = "CmdImprimirLote"
        Me.CmdImprimirLote.Oculta = False
        Me.CmdImprimirLote.P_Edicion = 2
        Me.CmdImprimirLote.Size = New System.Drawing.Size(48, 54)
        Me.CmdImprimirLote.TabIndex = 4
        Me.CmdImprimirLote.Text = "&Lote"
        '
        'CmdAnular
        '
        Me.CmdAnular.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdAnular.Appearance.Options.UseFont = True
        Me.CmdAnular.DeshabilitaM = True
        Me.CmdAnular.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdAnular.Enabled = False
        Me.CmdAnular.ImageOptions.Image = Global.HGInetFormularios.XRDesignRibbonControllerResource.RibbonUserDesigner_CutLarge
        Me.CmdAnular.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdAnular.Location = New System.Drawing.Point(0, 108)
        Me.CmdAnular.Name = "CmdAnular"
        Me.CmdAnular.Oculta = False
        Me.CmdAnular.P_Edicion = 1
        Me.CmdAnular.Size = New System.Drawing.Size(48, 54)
        Me.CmdAnular.TabIndex = 2
        Me.CmdAnular.Text = "&Anular"
        '
        'PanelTotales
        '
        Me.PanelTotales.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.PanelTotales.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.PanelTotales.Appearance.Options.UseBackColor = True
        Me.PanelTotales.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelTotales.Controls.Add(Me.LblUsuarioCrea)
        Me.PanelTotales.Controls.Add(Me.TblTerceroDet)
        Me.PanelTotales.Controls.Add(Me.TblCuenta)
        Me.PanelTotales.Controls.Add(Me.TblConceptos)
        Me.PanelTotales.Controls.Add(Me.GrupoCuadre)
        Me.PanelTotales.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelTotales.Location = New System.Drawing.Point(0, 570)
        Me.PanelTotales.Name = "PanelTotales"
        Me.PanelTotales.Size = New System.Drawing.Size(1118, 75)
        Me.PanelTotales.TabIndex = 5
        '
        'LblUsuarioCrea
        '
        Me.LblUsuarioCrea.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblUsuarioCrea.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblUsuarioCrea.Appearance.Options.UseBackColor = True
        Me.LblUsuarioCrea.Appearance.Options.UseFont = True
        Me.LblUsuarioCrea.Location = New System.Drawing.Point(420, 6)
        Me.LblUsuarioCrea.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblUsuarioCrea.Name = "LblUsuarioCrea"
        Me.LblUsuarioCrea.P_Defecto = CType(0, Byte)
        Me.LblUsuarioCrea.P_Edicion = 1
        Me.LblUsuarioCrea.Size = New System.Drawing.Size(0, 20)
        Me.LblUsuarioCrea.TabIndex = 15
        Me.LblUsuarioCrea.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblTerceroDet
        '
        Me.TblTerceroDet._EsConsulta = True
        Me.TblTerceroDet._EsGrid = True
        Me.TblTerceroDet._EsPersonaliza = False
        Me.TblTerceroDet._EsTactil = False
        Me.TblTerceroDet.BackColor = System.Drawing.Color.Transparent
        Me.TblTerceroDet.CampoClave1 = Nothing
        Me.TblTerceroDet.CampoDes = Nothing
        Me.TblTerceroDet.Location = New System.Drawing.Point(6, 48)
        Me.TblTerceroDet.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerceroDet.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerceroDet.Name = "TblTerceroDet"
        Me.TblTerceroDet.P_Edicion = 1
        Me.TblTerceroDet.P_STT = Nothing
        Me.TblTerceroDet.P_Tooltip = Nothing
        Me.TblTerceroDet.PReadOnly = False
        Me.TblTerceroDet.Size = New System.Drawing.Size(408, 20)
        Me.TblTerceroDet.TabIndex = 14
        Me.TblTerceroDet.Tabla = "TblTerceros"
        Me.TblTerceroDet.titulo = "Tercero"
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
        Me.TblCuenta.Location = New System.Drawing.Point(6, 27)
        Me.TblCuenta.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuenta.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuenta.Name = "TblCuenta"
        Me.TblCuenta.P_Edicion = 1
        Me.TblCuenta.P_STT = Nothing
        Me.TblCuenta.P_Tooltip = Nothing
        Me.TblCuenta.PReadOnly = False
        Me.TblCuenta.Size = New System.Drawing.Size(408, 20)
        Me.TblCuenta.TabIndex = 13
        Me.TblCuenta.Tabla = "TblPlanContable"
        Me.TblCuenta.titulo = "Cuenta"
        '
        'TblConceptos
        '
        Me.TblConceptos._EsConsulta = True
        Me.TblConceptos._EsGrid = True
        Me.TblConceptos._EsPersonaliza = False
        Me.TblConceptos._EsTactil = False
        Me.TblConceptos.BackColor = System.Drawing.Color.Transparent
        Me.TblConceptos.CampoClave1 = Nothing
        Me.TblConceptos.CampoDes = Nothing
        Me.TblConceptos.Location = New System.Drawing.Point(6, 6)
        Me.TblConceptos.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblConceptos.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblConceptos.Name = "TblConceptos"
        Me.TblConceptos.P_Edicion = 1
        Me.TblConceptos.P_STT = Nothing
        Me.TblConceptos.P_Tooltip = Nothing
        Me.TblConceptos.PReadOnly = False
        Me.TblConceptos.Size = New System.Drawing.Size(408, 20)
        Me.TblConceptos.TabIndex = 12
        Me.TblConceptos.Tabla = "TblConceptosPago"
        Me.TblConceptos.titulo = "Concepto"
        '
        'GrupoCuadre
        '
        Me.GrupoCuadre.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.GrupoCuadre.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.GrupoCuadre.Appearance.Options.UseBackColor = True
        Me.GrupoCuadre.AppearanceCaption.BackColor = System.Drawing.Color.SlateGray
        Me.GrupoCuadre.AppearanceCaption.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.GrupoCuadre.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GrupoCuadre.AppearanceCaption.ForeColor = System.Drawing.Color.Black
        Me.GrupoCuadre.AppearanceCaption.Options.UseBackColor = True
        Me.GrupoCuadre.AppearanceCaption.Options.UseFont = True
        Me.GrupoCuadre.AppearanceCaption.Options.UseForeColor = True
        Me.GrupoCuadre.AppearanceCaption.Options.UseTextOptions = True
        Me.GrupoCuadre.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.GrupoCuadre.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.GrupoCuadre.Controls.Add(Me.TxtTotalBanco1)
        Me.GrupoCuadre.Controls.Add(Me.HgiLabel2)
        Me.GrupoCuadre.Controls.Add(Me.Observaciones)
        Me.GrupoCuadre.Controls.Add(Me.TxtDiferencia)
        Me.GrupoCuadre.Controls.Add(Me.HgiLabel6)
        Me.GrupoCuadre.Controls.Add(Me.TxtTotalPago1)
        Me.GrupoCuadre.Controls.Add(Me.HgiLabel5)
        Me.GrupoCuadre.Dock = System.Windows.Forms.DockStyle.Right
        Me.GrupoCuadre.Location = New System.Drawing.Point(569, 0)
        Me.GrupoCuadre.LookAndFeel.UseDefaultLookAndFeel = False
        Me.GrupoCuadre.LookAndFeel.UseWindowsXPTheme = True
        Me.GrupoCuadre.Name = "GrupoCuadre"
        Me.GrupoCuadre.Size = New System.Drawing.Size(549, 75)
        Me.GrupoCuadre.TabIndex = 4
        Me.GrupoCuadre.Text = "Cuadre del Documento                            Observaciones"
        '
        'TxtTotalBanco1
        '
        Me.TxtTotalBanco1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTotalBanco1.EnterMoveNextControl = True
        Me.TxtTotalBanco1.Location = New System.Drawing.Point(51, 24)
        Me.TxtTotalBanco1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtTotalBanco1.Name = "TxtTotalBanco1"
        Me.TxtTotalBanco1.P_Defecto = CType(0, Byte)
        Me.TxtTotalBanco1.P_Edicion = 1
        Me.TxtTotalBanco1.P_HgiNavegar = Nothing
        Me.TxtTotalBanco1.P_Muestra = False
        Me.TxtTotalBanco1.P_Tabla = ""
        Me.TxtTotalBanco1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTotalBanco1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTotalBanco1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTotalBanco1.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTotalBanco1.Properties.Appearance.Options.UseFont = True
        Me.TxtTotalBanco1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTotalBanco1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTotalBanco1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTotalBanco1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtTotalBanco1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtTotalBanco1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtTotalBanco1.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtTotalBanco1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtTotalBanco1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtTotalBanco1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtTotalBanco1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtTotalBanco1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtTotalBanco1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtTotalBanco1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtTotalBanco1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtTotalBanco1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTotalBanco1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTotalBanco1.Properties.AutoHeight = False
        Me.TxtTotalBanco1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTotalBanco1.Size = New System.Drawing.Size(91, 20)
        Me.TxtTotalBanco1.TabIndex = 20
        Me.TxtTotalBanco1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseBackColor = True
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(7, 22)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(34, 20)
        Me.HgiLabel2.TabIndex = 19
        Me.HgiLabel2.Text = "Banco"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PanelEncabezado
        '
        Me.PanelEncabezado.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.PanelEncabezado.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.PanelEncabezado.Appearance.Options.UseBackColor = True
        Me.PanelEncabezado.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelEncabezado.Controls.Add(Me.TblVendedor)
        Me.PanelEncabezado.Controls.Add(Me.TblParametro1)
        Me.PanelEncabezado.Controls.Add(Me.HgiLabel1)
        Me.PanelEncabezado.Controls.Add(Me.TxtBeneficiario)
        Me.PanelEncabezado.Controls.Add(Me.TblMoneda)
        Me.PanelEncabezado.Controls.Add(Me.TblDependencia)
        Me.PanelEncabezado.Controls.Add(Me.CboPosFechados)
        Me.PanelEncabezado.Controls.Add(Me.LblPosfechados)
        Me.PanelEncabezado.Controls.Add(Me.DatFecha)
        Me.PanelEncabezado.Controls.Add(Me.TblTercero)
        Me.PanelEncabezado.Controls.Add(Me.HgiLabel3)
        Me.PanelEncabezado.Controls.Add(Me.LblVencimiento)
        Me.PanelEncabezado.Controls.Add(Me.DatFechaPago)
        Me.PanelEncabezado.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelEncabezado.Location = New System.Drawing.Point(0, 76)
        Me.PanelEncabezado.Name = "PanelEncabezado"
        Me.PanelEncabezado.Size = New System.Drawing.Size(1118, 73)
        Me.PanelEncabezado.TabIndex = 1
        '
        'TblVendedor
        '
        Me.TblVendedor._EsConsulta = False
        Me.TblVendedor._EsGrid = False
        Me.TblVendedor._EsPersonaliza = False
        Me.TblVendedor._EsTactil = False
        Me.TblVendedor.BackColor = System.Drawing.Color.Transparent
        Me.TblVendedor.CampoClave1 = Nothing
        Me.TblVendedor.CampoDes = Nothing
        Me.TblVendedor.Location = New System.Drawing.Point(568, 50)
        Me.TblVendedor.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblVendedor.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblVendedor.Name = "TblVendedor"
        Me.TblVendedor.P_Edicion = 1
        Me.TblVendedor.P_STT = Nothing
        Me.TblVendedor.P_Tooltip = Nothing
        Me.TblVendedor.PReadOnly = False
        Me.TblVendedor.Size = New System.Drawing.Size(292, 20)
        Me.TblVendedor.TabIndex = 38
        Me.TblVendedor.Tabla = "TblVendedores"
        Me.TblVendedor.Tag = ""
        Me.TblVendedor.titulo = "&Recaudador"
        '
        'TblParametro1
        '
        Me.TblParametro1._EsConsulta = False
        Me.TblParametro1._EsGrid = False
        Me.TblParametro1._EsPersonaliza = False
        Me.TblParametro1._EsTactil = False
        Me.TblParametro1.BackColor = System.Drawing.Color.Transparent
        Me.TblParametro1.CampoClave1 = Nothing
        Me.TblParametro1.CampoDes = Nothing
        Me.TblParametro1.Location = New System.Drawing.Point(568, 29)
        Me.TblParametro1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblParametro1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblParametro1.Name = "TblParametro1"
        Me.TblParametro1.P_Edicion = 1
        Me.TblParametro1.P_STT = Nothing
        Me.TblParametro1.P_Tooltip = Nothing
        Me.TblParametro1.PReadOnly = False
        Me.TblParametro1.Size = New System.Drawing.Size(292, 20)
        Me.TblParametro1.TabIndex = 37
        Me.TblParametro1.Tabla = "TblDocParametro1"
        Me.TblParametro1.titulo = "&Parametro1"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseBackColor = True
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(566, 8)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(55, 20)
        Me.HgiLabel1.TabIndex = 10
        Me.HgiLabel1.Text = "Beneficiario"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtBeneficiario
        '
        Me.TxtBeneficiario.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtBeneficiario.EnterMoveNextControl = True
        Me.TxtBeneficiario.Location = New System.Drawing.Point(640, 8)
        Me.TxtBeneficiario.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtBeneficiario.Name = "TxtBeneficiario"
        Me.TxtBeneficiario.P_Defecto = CType(0, Byte)
        Me.TxtBeneficiario.P_Edicion = 1
        Me.TxtBeneficiario.P_HgiNavegar = Nothing
        Me.TxtBeneficiario.P_Muestra = False
        Me.TxtBeneficiario.P_Tabla = ""
        Me.TxtBeneficiario.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtBeneficiario.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtBeneficiario.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtBeneficiario.Properties.Appearance.Options.UseBackColor = True
        Me.TxtBeneficiario.Properties.Appearance.Options.UseFont = True
        Me.TxtBeneficiario.Properties.Appearance.Options.UseForeColor = True
        Me.TxtBeneficiario.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtBeneficiario.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtBeneficiario.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtBeneficiario.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtBeneficiario.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtBeneficiario.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtBeneficiario.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtBeneficiario.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtBeneficiario.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtBeneficiario.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtBeneficiario.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtBeneficiario.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtBeneficiario.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtBeneficiario.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtBeneficiario.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtBeneficiario.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtBeneficiario.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtBeneficiario.Size = New System.Drawing.Size(290, 20)
        Me.TxtBeneficiario.TabIndex = 5
        Me.TxtBeneficiario.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblMoneda
        '
        Me.TblMoneda._EsConsulta = False
        Me.TblMoneda._EsGrid = False
        Me.TblMoneda._EsPersonaliza = False
        Me.TblMoneda._EsTactil = False
        Me.TblMoneda.BackColor = System.Drawing.Color.Transparent
        Me.TblMoneda.CampoClave1 = Nothing
        Me.TblMoneda.CampoDes = Nothing
        Me.TblMoneda.Location = New System.Drawing.Point(5, 48)
        Me.TblMoneda.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblMoneda.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblMoneda.Name = "TblMoneda"
        Me.TblMoneda.P_Edicion = 3
        Me.TblMoneda.P_STT = Nothing
        Me.TblMoneda.P_Tooltip = Nothing
        Me.TblMoneda.PReadOnly = False
        Me.TblMoneda.Size = New System.Drawing.Size(334, 20)
        Me.TblMoneda.TabIndex = 2
        Me.TblMoneda.Tabla = "TblMonedas"
        Me.TblMoneda.titulo = "Moneda"
        '
        'TblDependencia
        '
        Me.TblDependencia._EsConsulta = False
        Me.TblDependencia._EsGrid = False
        Me.TblDependencia._EsPersonaliza = False
        Me.TblDependencia._EsTactil = False
        Me.TblDependencia.BackColor = System.Drawing.Color.Transparent
        Me.TblDependencia.CampoClave1 = Nothing
        Me.TblDependencia.CampoDes = Nothing
        Me.TblDependencia.Location = New System.Drawing.Point(5, 27)
        Me.TblDependencia.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblDependencia.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblDependencia.Name = "TblDependencia"
        Me.TblDependencia.P_Edicion = 1
        Me.TblDependencia.P_STT = Nothing
        Me.TblDependencia.P_Tooltip = Nothing
        Me.TblDependencia.PReadOnly = False
        Me.TblDependencia.Size = New System.Drawing.Size(362, 20)
        Me.TblDependencia.TabIndex = 1
        Me.TblDependencia.Tabla = "TblVinculados"
        Me.TblDependencia.titulo = "&Dependencia"
        '
        'CboPosFechados
        '
        Me.CboPosFechados.EnterMoveNextControl = True
        Me.CboPosFechados.Location = New System.Drawing.Point(474, 48)
        Me.CboPosFechados.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboPosFechados.Name = "CboPosFechados"
        Me.CboPosFechados.P_Defecto = CType(1, Byte)
        Me.CboPosFechados.P_Edicion = 1
        Me.CboPosFechados.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboPosFechados.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPosFechados.Properties.Appearance.Options.UseBackColor = True
        Me.CboPosFechados.Properties.Appearance.Options.UseFont = True
        Me.CboPosFechados.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.CboPosFechados.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.CboPosFechados.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboPosFechados.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboPosFechados.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.CboPosFechados.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboPosFechados.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboPosFechados.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboPosFechados.Size = New System.Drawing.Size(81, 20)
        Me.CboPosFechados.TabIndex = 6
        Me.CboPosFechados.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LblPosfechados
        '
        Me.LblPosfechados.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblPosfechados.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPosfechados.Appearance.Options.UseBackColor = True
        Me.LblPosfechados.Appearance.Options.UseFont = True
        Me.LblPosfechados.Location = New System.Drawing.Point(432, 48)
        Me.LblPosfechados.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblPosfechados.Name = "LblPosfechados"
        Me.LblPosfechados.P_Defecto = CType(0, Byte)
        Me.LblPosfechados.P_Edicion = 1
        Me.LblPosfechados.Size = New System.Drawing.Size(27, 20)
        Me.LblPosfechados.TabIndex = 8
        Me.LblPosfechados.Text = "PosF."
        Me.LblPosfechados.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PanelPagos
        '
        Me.PanelPagos.AllowDrop = True
        Me.PanelPagos.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelPagos.AppearanceCaption.ForeColor = System.Drawing.Color.Black
        Me.PanelPagos.AppearanceCaption.Options.UseFont = True
        Me.PanelPagos.AppearanceCaption.Options.UseForeColor = True
        Me.PanelPagos.AppearanceCaption.Options.UseTextOptions = True
        Me.PanelPagos.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.PanelPagos.Controls.Add(Me.DgrDetallePago)
        Me.PanelPagos.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelPagos.Location = New System.Drawing.Point(0, 377)
        Me.PanelPagos.Name = "PanelPagos"
        Me.PanelPagos.Size = New System.Drawing.Size(1118, 193)
        Me.PanelPagos.TabIndex = 8
        Me.PanelPagos.Text = "Documentos del Pago"
        '
        'PanelBanco
        '
        Me.PanelBanco.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelBanco.AppearanceCaption.ForeColor = System.Drawing.Color.Black
        Me.PanelBanco.AppearanceCaption.Options.UseFont = True
        Me.PanelBanco.AppearanceCaption.Options.UseForeColor = True
        Me.PanelBanco.AppearanceCaption.Options.UseTextOptions = True
        Me.PanelBanco.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.PanelBanco.CaptionLocation = DevExpress.Utils.Locations.Top
        Me.PanelBanco.Controls.Add(Me.DgrBanco)
        Me.PanelBanco.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelBanco.Location = New System.Drawing.Point(0, 149)
        Me.PanelBanco.Name = "PanelBanco"
        Me.PanelBanco.Size = New System.Drawing.Size(497, 228)
        Me.PanelBanco.TabIndex = 6
        Me.PanelBanco.Text = "Movimiento Bancario"
        '
        'PanelCartera
        '
        Me.PanelCartera.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelCartera.AppearanceCaption.ForeColor = System.Drawing.Color.Black
        Me.PanelCartera.AppearanceCaption.Options.UseFont = True
        Me.PanelCartera.AppearanceCaption.Options.UseForeColor = True
        Me.PanelCartera.AppearanceCaption.Options.UseTextOptions = True
        Me.PanelCartera.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.PanelCartera.Controls.Add(Me.TabPagoCartera)
        Me.PanelCartera.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelCartera.Location = New System.Drawing.Point(497, 149)
        Me.PanelCartera.Name = "PanelCartera"
        Me.PanelCartera.Size = New System.Drawing.Size(621, 228)
        Me.PanelCartera.TabIndex = 7
        Me.PanelCartera.Text = "Cartera"
        '
        'TabPagoCartera
        '
        Me.TabPagoCartera.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.TabPagoCartera.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.TabPagoCartera.Appearance.Options.UseBackColor = True
        Me.TabPagoCartera.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.TabPagoCartera.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabPagoCartera.Location = New System.Drawing.Point(2, 23)
        Me.TabPagoCartera.LookAndFeel.SkinName = "Black"
        Me.TabPagoCartera.LookAndFeel.UseDefaultLookAndFeel = False
        Me.TabPagoCartera.Name = "TabPagoCartera"
        Me.TabPagoCartera.PaintStyleName = "Skin"
        Me.TabPagoCartera.SelectedTabPage = Me.Cartera
        Me.TabPagoCartera.ShowHeaderFocus = DevExpress.Utils.DefaultBoolean.[True]
        Me.TabPagoCartera.ShowTabHeader = DevExpress.Utils.DefaultBoolean.[True]
        Me.TabPagoCartera.Size = New System.Drawing.Size(617, 203)
        Me.TabPagoCartera.TabIndex = 2
        Me.TabPagoCartera.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Cartera, Me.TbAnexos})
        Me.TabPagoCartera.TabStop = False
        '
        'Cartera
        '
        Me.Cartera.Appearance.Header.BackColor = System.Drawing.Color.Transparent
        Me.Cartera.Appearance.Header.BackColor2 = System.Drawing.Color.Transparent
        Me.Cartera.Appearance.Header.Options.UseBackColor = True
        Me.Cartera.Appearance.HeaderActive.BackColor = System.Drawing.Color.White
        Me.Cartera.Appearance.HeaderActive.Options.UseBackColor = True
        Me.Cartera.Appearance.PageClient.BackColor = System.Drawing.Color.DarkRed
        Me.Cartera.Appearance.PageClient.Options.UseBackColor = True
        Me.Cartera.Controls.Add(Me.DgrCartera)
        Me.Cartera.Controls.Add(Me.TxtPeriodoCartera)
        Me.Cartera.Controls.Add(Me.LblPeriodoCartera)
        Me.Cartera.Name = "Cartera"
        Me.Cartera.Size = New System.Drawing.Size(611, 175)
        Me.Cartera.Tag = -1
        Me.Cartera.Text = "General"
        '
        'TxtPeriodoCartera
        '
        Me.TxtPeriodoCartera.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPeriodoCartera.EnterMoveNextControl = True
        Me.TxtPeriodoCartera.Location = New System.Drawing.Point(824, 66)
        Me.TxtPeriodoCartera.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtPeriodoCartera.Name = "TxtPeriodoCartera"
        Me.TxtPeriodoCartera.P_Defecto = CType(1, Byte)
        Me.TxtPeriodoCartera.P_Edicion = 1
        Me.TxtPeriodoCartera.P_HgiNavegar = Nothing
        Me.TxtPeriodoCartera.P_Muestra = False
        Me.TxtPeriodoCartera.P_Tabla = Nothing
        Me.TxtPeriodoCartera.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPeriodoCartera.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPeriodoCartera.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPeriodoCartera.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPeriodoCartera.Properties.Appearance.Options.UseFont = True
        Me.TxtPeriodoCartera.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPeriodoCartera.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPeriodoCartera.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPeriodoCartera.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtPeriodoCartera.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtPeriodoCartera.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtPeriodoCartera.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtPeriodoCartera.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPeriodoCartera.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
        Me.TxtPeriodoCartera.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPeriodoCartera.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPeriodoCartera.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPeriodoCartera.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPeriodoCartera.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPeriodoCartera.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPeriodoCartera.Size = New System.Drawing.Size(43, 20)
        Me.TxtPeriodoCartera.TabIndex = 29
        Me.TxtPeriodoCartera.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'LblPeriodoCartera
        '
        Me.LblPeriodoCartera.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPeriodoCartera.Appearance.Options.UseFont = True
        Me.LblPeriodoCartera.Location = New System.Drawing.Point(786, 69)
        Me.LblPeriodoCartera.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblPeriodoCartera.Name = "LblPeriodoCartera"
        Me.LblPeriodoCartera.P_Defecto = CType(0, Byte)
        Me.LblPeriodoCartera.P_Edicion = 1
        Me.LblPeriodoCartera.Size = New System.Drawing.Size(36, 20)
        Me.LblPeriodoCartera.TabIndex = 28
        Me.LblPeriodoCartera.Text = "Periodo"
        Me.LblPeriodoCartera.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TbAnexos
        '
        Me.TbAnexos.Controls.Add(Me.DgrAnexos)
        Me.TbAnexos.Name = "TbAnexos"
        Me.TbAnexos.PageVisible = False
        Me.TbAnexos.Size = New System.Drawing.Size(611, 175)
        Me.TbAnexos.Tag = "1"
        Me.TbAnexos.Text = "Anexos"
        '
        'DgrAnexos
        '
        Me.DgrAnexos.Adicionar = True
        Me.DgrAnexos.AutoGuardar = True
        Me.DgrAnexos.CamposAnt = True
        Me.DgrAnexos.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrAnexos.Defecto = True
        Me.DgrAnexos.DesactivarEvento = False
        Me.DgrAnexos.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrAnexos.Location = New System.Drawing.Point(2, 3)
        Me.DgrAnexos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrAnexos.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrAnexos.MuestraGrupo = False
        Me.DgrAnexos.MuestraTitulo = False
        Me.DgrAnexos.Name = "DgrAnexos"
        Me.DgrAnexos.P_Edicion = 1
        Me.DgrAnexos.Size = New System.Drawing.Size(607, 167)
        Me.DgrAnexos.SoloLectura = False
        Me.DgrAnexos.SoloLecturaW = False
        Me.DgrAnexos.TabIndex = 6
        Me.DgrAnexos.TeclaMaestro = False
        Me.DgrAnexos.Titulo = Nothing
        Me.DgrAnexos.ValidaCeros = True
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerDocumentosToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(157, 26)
        '
        'VerDocumentosToolStripMenuItem
        '
        Me.VerDocumentosToolStripMenuItem.Name = "VerDocumentosToolStripMenuItem"
        Me.VerDocumentosToolStripMenuItem.Size = New System.Drawing.Size(156, 22)
        Me.VerDocumentosToolStripMenuItem.Text = "Ver Documento"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'FrmPagos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1166, 645)
        Me.Controls.Add(Me.PanelCartera)
        Me.Controls.Add(Me.PanelBanco)
        Me.Controls.Add(Me.PanelPagos)
        Me.Controls.Add(Me.PanelEncabezado)
        Me.Controls.Add(Me.PanelTotales)
        Me.Controls.Add(Me.PanelBotones1)
        Me.Controls.Add(Me.PanelControl2)
        Me.Controls.Add(Me.PanelControl1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPagos"
        Me.Text = "Documentos de Pago"
        CType(Me.TxtDiferencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTotalPago1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaPago.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaPago.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Observaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetallePago, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LookUpEditCuenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LookUpEditTercero, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridLookUpEditCuenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemGridLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrBanco, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrCartera, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        Me.PanelControl1.PerformLayout()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl2.ResumeLayout(False)
        Me.PanelControl2.PerformLayout()
        CType(Me.PanelBotones1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBotones1.ResumeLayout(False)
        CType(Me.PanelTotales, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTotales.ResumeLayout(False)
        Me.PanelTotales.PerformLayout()
        CType(Me.GrupoCuadre, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrupoCuadre.ResumeLayout(False)
        Me.GrupoCuadre.PerformLayout()
        CType(Me.TxtTotalBanco1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelEncabezado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelEncabezado.ResumeLayout(False)
        Me.PanelEncabezado.PerformLayout()
        CType(Me.TxtBeneficiario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboPosFechados.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelPagos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelPagos.ResumeLayout(False)
        CType(Me.PanelBanco, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBanco.ResumeLayout(False)
        CType(Me.PanelCartera, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelCartera.ResumeLayout(False)
        CType(Me.TabPagoCartera, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPagoCartera.ResumeLayout(False)
        Me.Cartera.ResumeLayout(False)
        Me.Cartera.PerformLayout()
        CType(Me.TxtPeriodoCartera.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TbAnexos.ResumeLayout(False)
        CType(Me.DgrAnexos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DgrBanco As FworkHgi.HgiGrid
	Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
	Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
	Friend WithEvents TxtDocumento As FworkHgi.HgiText
	Friend WithEvents LblVencimiento As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents DgrCartera As FworkHgi.HgiGrid
	Friend WithEvents DgrDetallePago As FworkHgi.HgiGrid
	Friend WithEvents Observaciones As FworkHgi.HgiMemoText
	Friend WithEvents DatFecha As FworkHgi.HgiFecha
	Friend WithEvents DatFechaPago As FworkHgi.HgiFecha
	Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
	Friend WithEvents TxtDiferencia As FworkHgi.HgiText
	Friend WithEvents TxtTotalPago1 As FworkHgi.HgiText
	Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
	Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
	Friend WithEvents CmdEliminar1 As FworkHgi.HgiBoton
	Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents LbLTituloTransaccion As FworkHgi.HgiLabel
	Friend WithEvents PanelControl2 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
	Friend WithEvents PanelBotones1 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents PanelTotales As DevExpress.XtraEditors.PanelControl
	Friend WithEvents PanelEncabezado As DevExpress.XtraEditors.PanelControl
	Friend WithEvents PanelPagos As DevExpress.XtraEditors.GroupControl
	Friend WithEvents PanelBanco As DevExpress.XtraEditors.GroupControl
	Friend WithEvents PanelCartera As DevExpress.XtraEditors.GroupControl
	Friend WithEvents GrupoCuadre As DevExpress.XtraEditors.GroupControl
	Friend WithEvents CmdAnular As FworkHgi.HgiBoton
	Friend WithEvents CmdImprimirLote As FworkHgi.HgiBoton
	Friend WithEvents TxtTotalBanco1 As FworkHgi.HgiText
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Public WithEvents LookUpEditCuenta As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Public WithEvents LookUpEditTercero As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Friend WithEvents RepositoryItemGridLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
	Public WithEvents GridLookUpEditCuenta As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
	Friend WithEvents TblTerceroDet As FworkHgi.HgiComboTabla
	Friend WithEvents TblCuenta As FworkHgi.HgiComboTabla
	Friend WithEvents TblConceptos As FworkHgi.HgiComboTabla
	Friend WithEvents CmdManejo As FworkHgi.HgiBoton
	Friend WithEvents CboPosFechados As FworkHgi.HgiCombo
	Friend WithEvents LblPosfechados As FworkHgi.HgiLabel
	Friend WithEvents TblDependencia As FworkHgi.HgiComboTabla
	Friend WithEvents CmdIntereses As FworkHgi.HgiBoton
	Friend WithEvents CmdImportar As FworkHgi.HgiBoton
	Friend WithEvents TblMoneda As FworkHgi.HgiComboTabla
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents TxtBeneficiario As FworkHgi.HgiText
	Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
	Friend WithEvents VerDocumentosToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
	Friend WithEvents TblParametro1 As FworkHgi.HgiComboTabla
	Friend WithEvents TblVendedor As FworkHgi.HgiComboTabla
    Friend WithEvents LblAnulado As FworkHgi.HgiLabel
    Friend WithEvents LblNumDoc As FworkHgi.HgiLabel
	Friend WithEvents TabPagoCartera As FworkHgi.HgiTab
	Friend WithEvents Cartera As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents TxtPeriodoCartera As FworkHgi.HgiText
	Friend WithEvents LblPeriodoCartera As FworkHgi.HgiLabel
	Friend WithEvents TbAnexos As DevExpress.XtraTab.XtraTabPage
	Public WithEvents DgrAnexos As FworkHgi.HgiGrid
	Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents CmdGestion As FworkHgi.HgiBoton
    Friend WithEvents LblUsuarioCrea As FworkHgi.HgiLabel
End Class
