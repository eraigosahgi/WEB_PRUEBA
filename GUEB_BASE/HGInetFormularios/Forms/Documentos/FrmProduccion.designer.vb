Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProduccion

	<System.Diagnostics.DebuggerNonUserCode()>
	Protected Overrides Sub Dispose(ByVal disposing As Boolean)
		Try
			If disposing AndAlso components IsNot Nothing Then
				components.Dispose()
			End If
		Finally
			MyBase.Dispose(disposing)
		End Try
	End Sub

	'Requerido por el Diseñador de Windows Forms
	Private components As System.ComponentModel.IContainer

	'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
	'Se puede modificar usando el Diseñador de Windows Forms.  
	'No lo modifique con el editor de código.
	<System.Diagnostics.DebuggerStepThrough()>
	Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProduccion))
		Me.TblTransaccion = New FworkHgi.HgiComboTabla()
		Me.CmdEliminar = New FworkHgi.HgiBoton()
		Me.CmdGrabar = New FworkHgi.HgiBoton()
		Me.CmdImprimir = New FworkHgi.HgiBoton()
		Me.TxtValorPar1 = New FworkHgi.HgiText()
		Me.TabEncabezado1 = New FworkHgi.HgiTab()
		Me.Datos1A = New DevExpress.XtraTab.XtraTabPage()
		Me.TblDependencia1 = New FworkHgi.HgiComboTabla()
		Me.TxtTransRef = New FworkHgi.HgiText()
		Me.DocRef1 = New FworkHgi.HgiText()
		Me.CboPedido = New FworkHgi.HgiCombo()
		Me.TblClase = New FworkHgi.HgiComboTabla()
		Me.DatVence = New FworkHgi.HgiFecha()
		Me.DatFecha = New FworkHgi.HgiFecha()
		Me.LblVence = New FworkHgi.HgiLabel()
		Me.LblFecha = New FworkHgi.HgiLabel()
		Me.LblPedido = New FworkHgi.HgiLabel()
		Me.LblDocRef = New FworkHgi.HgiLabel()
		Me.TblBodegaD = New FworkHgi.HgiComboTabla()
		Me.TblBodega = New FworkHgi.HgiComboTabla()
		Me.TblTercero = New FworkHgi.HgiComboTabla()
		Me.Datos3 = New DevExpress.XtraTab.XtraTabPage()
		Me.TblProductoP = New FworkHgi.HgiComboTabla()
		Me.TxtCantidadProd = New FworkHgi.HgiText()
		Me.TblLoteP = New FworkHgi.HgiComboTabla()
		Me.CmdProductoP = New FworkHgi.HgiBoton()
		Me.LblCantidadProd = New FworkHgi.HgiLabel()
		Me.TxtDocumento = New FworkHgi.HgiText()
		Me.PanelTitulo = New DevExpress.XtraEditors.PanelControl()
		Me.LbLTituloTransaccion = New FworkHgi.HgiLabel()
		Me.PanelDocumento = New DevExpress.XtraEditors.PanelControl()
		Me.LblAnulado = New FworkHgi.HgiLabel()
		Me.LblNumDoc = New FworkHgi.HgiLabel()
		Me.HgiLabel12 = New FworkHgi.HgiLabel()
		Me.TxtCostoAgregado = New FworkHgi.HgiText()
		Me.TxtValorPar4 = New FworkHgi.HgiText()
		Me.TxtValorPar3 = New FworkHgi.HgiText()
		Me.TxtValorPar2 = New FworkHgi.HgiText()
		Me.PanelTotales1 = New DevExpress.XtraEditors.PanelControl()
		Me.HgiLabel15 = New FworkHgi.HgiLabel()
		Me.Observaciones = New FworkHgi.HgiMemoText()
		Me.LblValorPar4 = New FworkHgi.HgiLabel()
		Me.LblValorPar2 = New FworkHgi.HgiLabel()
		Me.LblValorPar1 = New FworkHgi.HgiLabel()
		Me.LblValorPar3 = New FworkHgi.HgiLabel()
		Me.LblCostoAgregado = New FworkHgi.HgiLabel()
		Me.PanelBotones = New DevExpress.XtraEditors.PanelControl()
		Me.BtnLiquidar = New FworkHgi.HgiBoton()
		Me.CmdImprimirLote = New FworkHgi.HgiBoton()
		Me.CmdAnular = New FworkHgi.HgiBoton()
		Me.PanelEncabezado = New DevExpress.XtraEditors.PanelControl()
		Me.DgrCuotas = New FworkHgi.HgiGrid()
		Me.DgrDetalle = New FworkHgi.HgiGrid()
		Me.DxErrorProvider = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
		Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
		Me.SaldosPorBodegaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
		Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
		Me.VerDocumentoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
		Me.DgrSuma = New FworkHgi.HgiGrid()
		Me.DgrResta = New FworkHgi.HgiGrid()
		Me.HgiGrid2 = New FworkHgi.HgiGrid()
		Me.PanelCostos = New DevExpress.XtraEditors.PanelControl()
		Me.SplitCostos = New System.Windows.Forms.SplitContainer()
		Me.LblSumaAlCosto = New FworkHgi.HgiLabel()
		Me.LblRestaAlCosto = New FworkHgi.HgiLabel()
		Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.TxtTotal = New FworkHgi.HgiText()
		Me.SplitPanelPrincipal = New System.Windows.Forms.SplitContainer()
		Me.PanelDetalle = New DevExpress.XtraEditors.PanelControl()
		Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
		Me.HgiGrid4 = New FworkHgi.HgiGrid()
		Me.ContextMenuStrip3 = New System.Windows.Forms.ContextMenuStrip(Me.components)
		Me.VerDocumentoToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
		CType(Me.TxtValorPar1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TabEncabezado1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.TabEncabezado1.SuspendLayout()
		Me.Datos1A.SuspendLayout()
		CType(Me.TxtTransRef.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DocRef1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboPedido.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatVence.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatVence.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Datos3.SuspendLayout()
		CType(Me.TxtCantidadProd.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelTitulo.SuspendLayout()
		CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelDocumento.SuspendLayout()
		CType(Me.TxtCostoAgregado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValorPar4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValorPar3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValorPar2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelTotales1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelTotales1.SuspendLayout()
		CType(Me.Observaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelBotones.SuspendLayout()
		CType(Me.PanelEncabezado, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelEncabezado.SuspendLayout()
		CType(Me.DgrCuotas, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DxErrorProvider, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.ContextMenuStrip1.SuspendLayout()
		Me.ContextMenuStrip2.SuspendLayout()
		CType(Me.DgrSuma, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DgrResta, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiGrid2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelCostos, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelCostos.SuspendLayout()
		CType(Me.SplitCostos, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SplitCostos.Panel1.SuspendLayout()
		Me.SplitCostos.Panel2.SuspendLayout()
		Me.SplitCostos.SuspendLayout()
		CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelControl1.SuspendLayout()
		CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.SplitPanelPrincipal, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SplitPanelPrincipal.Panel1.SuspendLayout()
		Me.SplitPanelPrincipal.Panel2.SuspendLayout()
		Me.SplitPanelPrincipal.SuspendLayout()
		CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelDetalle.SuspendLayout()
		CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SplitContainer1.Panel1.SuspendLayout()
		Me.SplitContainer1.Panel2.SuspendLayout()
		Me.SplitContainer1.SuspendLayout()
		CType(Me.HgiGrid4, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.ContextMenuStrip3.SuspendLayout()
		Me.SuspendLayout()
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
		Me.TblTransaccion.Location = New System.Drawing.Point(3, 8)
		Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblTransaccion.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblTransaccion.Name = "TblTransaccion"
		Me.TblTransaccion.P_Edicion = -1
		Me.TblTransaccion.P_STT = Nothing
		Me.TblTransaccion.P_Tooltip = Nothing
		Me.TblTransaccion.PReadOnly = False
		Me.TblTransaccion.Size = New System.Drawing.Size(381, 24)
		Me.TblTransaccion.TabIndex = 0
		Me.TblTransaccion.Tabla = "TblTransacciones"
		Me.TblTransaccion.titulo = "&Transacción"
		'
		'CmdEliminar
		'
		Me.CmdEliminar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdEliminar.Appearance.Options.UseFont = True
		Me.CmdEliminar.DeshabilitaM = True
		Me.CmdEliminar.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdEliminar.Enabled = False
		Me.CmdEliminar.ImageOptions.Image = CType(resources.GetObject("CmdEliminar.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdEliminar.Location = New System.Drawing.Point(0, 96)
		Me.CmdEliminar.Name = "CmdEliminar"
		Me.CmdEliminar.Oculta = False
		Me.CmdEliminar.P_Edicion = -1
		Me.CmdEliminar.Size = New System.Drawing.Size(48, 48)
		Me.CmdEliminar.TabIndex = 2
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
		Me.CmdGrabar.ImageOptions.Image = CType(resources.GetObject("CmdGrabar.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdGrabar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdGrabar.Location = New System.Drawing.Point(0, 0)
		Me.CmdGrabar.Name = "CmdGrabar"
		Me.CmdGrabar.Oculta = False
		Me.CmdGrabar.P_Edicion = -1
		Me.CmdGrabar.Size = New System.Drawing.Size(48, 48)
		Me.CmdGrabar.TabIndex = 0
		Me.CmdGrabar.Text = "&Grabar"
		'
		'CmdImprimir
		'
		Me.CmdImprimir.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.CmdImprimir.Appearance.Options.UseFont = True
		Me.CmdImprimir.DeshabilitaM = True
		Me.CmdImprimir.Dock = System.Windows.Forms.DockStyle.Top
		Me.CmdImprimir.Enabled = False
		Me.CmdImprimir.ImageOptions.Image = CType(resources.GetObject("CmdImprimir.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdImprimir.Location = New System.Drawing.Point(0, 144)
		Me.CmdImprimir.Name = "CmdImprimir"
		Me.CmdImprimir.Oculta = False
		Me.CmdImprimir.P_Edicion = -1
		Me.CmdImprimir.Size = New System.Drawing.Size(48, 59)
		Me.CmdImprimir.TabIndex = 3
		Me.CmdImprimir.Text = "&Imprimir" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Finalizar"
		'
		'TxtValorPar1
		'
		Me.TxtValorPar1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValorPar1.EnterMoveNextControl = True
		Me.TxtValorPar1.Location = New System.Drawing.Point(449, 32)
		Me.TxtValorPar1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValorPar1.Name = "TxtValorPar1"
		Me.TxtValorPar1.P_Defecto = CType(0, Byte)
		Me.TxtValorPar1.P_Edicion = 3
		Me.TxtValorPar1.P_HgiNavegar = Nothing
		Me.TxtValorPar1.P_Muestra = False
		Me.TxtValorPar1.P_Tabla = Nothing
		Me.TxtValorPar1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValorPar1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValorPar1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar1.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.Appearance.Options.UseFont = True
		Me.TxtValorPar1.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValorPar1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValorPar1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtValorPar1.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtValorPar1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValorPar1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtValorPar1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValorPar1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValorPar1.Properties.Mask.EditMask = "n"
		Me.TxtValorPar1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValorPar1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValorPar1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValorPar1.Size = New System.Drawing.Size(85, 20)
		Me.TxtValorPar1.TabIndex = 5
		Me.TxtValorPar1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TabEncabezado1
		'
		Me.TabEncabezado1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.TabEncabezado1.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
		Me.TabEncabezado1.Appearance.Options.UseBackColor = True
		Me.TabEncabezado1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.TabEncabezado1.Dock = System.Windows.Forms.DockStyle.Fill
		Me.TabEncabezado1.Location = New System.Drawing.Point(0, 0)
		Me.TabEncabezado1.LookAndFeel.SkinName = "Black"
		Me.TabEncabezado1.LookAndFeel.UseDefaultLookAndFeel = False
		Me.TabEncabezado1.Name = "TabEncabezado1"
		Me.TabEncabezado1.PaintStyleName = "Skin"
		Me.TabEncabezado1.SelectedTabPage = Me.Datos1A
		Me.TabEncabezado1.ShowHeaderFocus = DevExpress.Utils.DefaultBoolean.[True]
		Me.TabEncabezado1.ShowTabHeader = DevExpress.Utils.DefaultBoolean.[True]
		Me.TabEncabezado1.Size = New System.Drawing.Size(1212, 96)
		Me.TabEncabezado1.TabIndex = 0
		Me.TabEncabezado1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Datos1A, Me.Datos3})
		Me.TabEncabezado1.TabStop = False
		'
		'Datos1A
		'
		Me.Datos1A.Appearance.Header.BackColor = System.Drawing.Color.Transparent
		Me.Datos1A.Appearance.Header.BackColor2 = System.Drawing.Color.Transparent
		Me.Datos1A.Appearance.Header.Options.UseBackColor = True
		Me.Datos1A.Appearance.HeaderActive.BackColor = System.Drawing.Color.White
		Me.Datos1A.Appearance.HeaderActive.Options.UseBackColor = True
		Me.Datos1A.Appearance.PageClient.BackColor = System.Drawing.Color.DarkRed
		Me.Datos1A.Appearance.PageClient.Options.UseBackColor = True
		Me.Datos1A.Controls.Add(Me.TblDependencia1)
		Me.Datos1A.Controls.Add(Me.TxtTransRef)
		Me.Datos1A.Controls.Add(Me.DocRef1)
		Me.Datos1A.Controls.Add(Me.CboPedido)
		Me.Datos1A.Controls.Add(Me.TblClase)
		Me.Datos1A.Controls.Add(Me.DatVence)
		Me.Datos1A.Controls.Add(Me.DatFecha)
		Me.Datos1A.Controls.Add(Me.LblVence)
		Me.Datos1A.Controls.Add(Me.LblFecha)
		Me.Datos1A.Controls.Add(Me.LblPedido)
		Me.Datos1A.Controls.Add(Me.LblDocRef)
		Me.Datos1A.Controls.Add(Me.TblBodegaD)
		Me.Datos1A.Controls.Add(Me.TblBodega)
		Me.Datos1A.Controls.Add(Me.TblTercero)
		Me.Datos1A.Name = "Datos1A"
		Me.Datos1A.Size = New System.Drawing.Size(1207, 70)
		Me.Datos1A.Tag = -1
		Me.Datos1A.Text = "General"
		'
		'TblDependencia1
		'
		Me.TblDependencia1._EsConsulta = False
		Me.TblDependencia1._EsGrid = False
		Me.TblDependencia1._EsPersonaliza = False
		Me.TblDependencia1._EsTactil = False
		Me.TblDependencia1.BackColor = System.Drawing.Color.Transparent
		Me.TblDependencia1.CampoClave1 = Nothing
		Me.TblDependencia1.CampoDes = Nothing
		Me.TblDependencia1.Location = New System.Drawing.Point(2, 24)
		Me.TblDependencia1.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblDependencia1.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblDependencia1.Name = "TblDependencia1"
		Me.TblDependencia1.P_Edicion = 1
		Me.TblDependencia1.P_STT = Nothing
		Me.TblDependencia1.P_Tooltip = Nothing
		Me.TblDependencia1.PReadOnly = False
		Me.TblDependencia1.Size = New System.Drawing.Size(362, 20)
		Me.TblDependencia1.TabIndex = 1
		Me.TblDependencia1.Tabla = "TblVinculados"
		Me.TblDependencia1.titulo = "&Dependencia"
		'
		'TxtTransRef
		'
		Me.TxtTransRef.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTransRef.EnterMoveNextControl = True
		Me.TxtTransRef.Location = New System.Drawing.Point(803, 24)
		Me.TxtTransRef.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtTransRef.Name = "TxtTransRef"
		Me.TxtTransRef.P_Defecto = CType(1, Byte)
		Me.TxtTransRef.P_Edicion = 1
		Me.TxtTransRef.P_HgiNavegar = Nothing
		Me.TxtTransRef.P_Muestra = False
		Me.TxtTransRef.P_Tabla = Nothing
		Me.TxtTransRef.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtTransRef.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtTransRef.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtTransRef.Properties.Appearance.Options.UseBackColor = True
		Me.TxtTransRef.Properties.Appearance.Options.UseFont = True
		Me.TxtTransRef.Properties.Appearance.Options.UseForeColor = True
		Me.TxtTransRef.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTransRef.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTransRef.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtTransRef.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtTransRef.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtTransRef.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtTransRef.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtTransRef.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtTransRef.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtTransRef.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtTransRef.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtTransRef.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtTransRef.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtTransRef.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtTransRef.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtTransRef.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTransRef.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtTransRef.Size = New System.Drawing.Size(25, 20)
		Me.TxtTransRef.TabIndex = 9
		Me.TxtTransRef.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'DocRef1
		'
		Me.DocRef1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.DocRef1.EnterMoveNextControl = True
		Me.DocRef1.Location = New System.Drawing.Point(759, 24)
		Me.DocRef1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.DocRef1.Name = "DocRef1"
		Me.DocRef1.P_Defecto = CType(1, Byte)
		Me.DocRef1.P_Edicion = -1
		Me.DocRef1.P_HgiNavegar = Nothing
		Me.DocRef1.P_Muestra = False
		Me.DocRef1.P_Tabla = Nothing
		Me.DocRef1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.DocRef1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DocRef1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.DocRef1.Properties.Appearance.Options.UseBackColor = True
		Me.DocRef1.Properties.Appearance.Options.UseFont = True
		Me.DocRef1.Properties.Appearance.Options.UseForeColor = True
		Me.DocRef1.Properties.Appearance.Options.UseTextOptions = True
		Me.DocRef1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.DocRef1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.DocRef1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.DocRef1.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.DocRef1.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.DocRef1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.DocRef1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.DocRef1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.DocRef1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.DocRef1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.DocRef1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.DocRef1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.DocRef1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.DocRef1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.DocRef1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.DocRef1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DocRef1.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.DocRef1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.DocRef1.Size = New System.Drawing.Size(43, 20)
		Me.DocRef1.TabIndex = 8
		Me.DocRef1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'CboPedido
		'
		Me.CboPedido.EnterMoveNextControl = True
		Me.CboPedido.Location = New System.Drawing.Point(759, 3)
		Me.CboPedido.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboPedido.Name = "CboPedido"
		Me.CboPedido.P_Defecto = CType(1, Byte)
		Me.CboPedido.P_Edicion = 1
		Me.CboPedido.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboPedido.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboPedido.Properties.Appearance.Options.UseBackColor = True
		Me.CboPedido.Properties.Appearance.Options.UseFont = True
		Me.CboPedido.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.CboPedido.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.CboPedido.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboPedido.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboPedido.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.CboPedido.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboPedido.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboPedido.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboPedido.Size = New System.Drawing.Size(69, 20)
		Me.CboPedido.TabIndex = 6
		Me.CboPedido.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'TblClase
		'
		Me.TblClase._EsConsulta = False
		Me.TblClase._EsGrid = False
		Me.TblClase._EsPersonaliza = False
		Me.TblClase._EsTactil = False
		Me.TblClase.BackColor = System.Drawing.Color.Transparent
		Me.TblClase.CampoClave1 = Nothing
		Me.TblClase.CampoDes = Nothing
		Me.TblClase.Location = New System.Drawing.Point(373, 48)
		Me.TblClase.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblClase.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblClase.Name = "TblClase"
		Me.TblClase.P_Edicion = 1
		Me.TblClase.P_STT = Nothing
		Me.TblClase.P_Tooltip = Nothing
		Me.TblClase.PReadOnly = False
		Me.TblClase.Size = New System.Drawing.Size(334, 22)
		Me.TblClase.TabIndex = 4
		Me.TblClase.Tabla = "TblClases"
		Me.TblClase.titulo = "&Clase"
		'
		'DatVence
		'
		Me.DatVence.EditValue = Nothing
		Me.DatVence.EnterMoveNextControl = True
		Me.DatVence.Location = New System.Drawing.Point(876, 24)
		Me.DatVence.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatVence.Name = "DatVence"
		Me.DatVence.P_Defecto = CType(0, Byte)
		Me.DatVence.P_HgiNavegar = Nothing
		Me.DatVence.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatVence.Properties.Appearance.Options.UseFont = True
		Me.DatVence.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatVence.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatVence.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatVence.Properties.ValidateOnEnterKey = True
		Me.DatVence.Size = New System.Drawing.Size(76, 20)
		Me.DatVence.TabIndex = 13
		'
		'DatFecha
		'
		Me.DatFecha.EditValue = Nothing
		Me.DatFecha.EnterMoveNextControl = True
		Me.DatFecha.Location = New System.Drawing.Point(876, 3)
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
		Me.DatFecha.TabIndex = 11
		'
		'LblVence
		'
		Me.LblVence.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblVence.Appearance.Options.UseFont = True
		Me.LblVence.Location = New System.Drawing.Point(832, 24)
		Me.LblVence.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblVence.Name = "LblVence"
		Me.LblVence.P_Defecto = CType(0, Byte)
		Me.LblVence.P_Edicion = 1
		Me.LblVence.Size = New System.Drawing.Size(29, 20)
		Me.LblVence.TabIndex = 12
		Me.LblVence.Text = "Vence"
		Me.LblVence.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblFecha
		'
		Me.LblFecha.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblFecha.Appearance.Options.UseFont = True
		Me.LblFecha.Location = New System.Drawing.Point(832, 3)
		Me.LblFecha.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblFecha.Name = "LblFecha"
		Me.LblFecha.P_Defecto = CType(0, Byte)
		Me.LblFecha.P_Edicion = 1
		Me.LblFecha.Size = New System.Drawing.Size(29, 20)
		Me.LblFecha.TabIndex = 10
		Me.LblFecha.Text = "Fecha"
		Me.LblFecha.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblPedido
		'
		Me.LblPedido.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblPedido.Appearance.Options.UseFont = True
		Me.LblPedido.Location = New System.Drawing.Point(710, 3)
		Me.LblPedido.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblPedido.Name = "LblPedido"
		Me.LblPedido.P_Defecto = CType(0, Byte)
		Me.LblPedido.P_Edicion = 1
		Me.LblPedido.Size = New System.Drawing.Size(32, 20)
		Me.LblPedido.TabIndex = 5
		Me.LblPedido.Text = "Pedido"
		Me.LblPedido.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblDocRef
		'
		Me.LblDocRef.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblDocRef.Appearance.Options.UseFont = True
		Me.LblDocRef.Location = New System.Drawing.Point(710, 24)
		Me.LblDocRef.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblDocRef.Name = "LblDocRef"
		Me.LblDocRef.P_Defecto = CType(0, Byte)
		Me.LblDocRef.P_Edicion = -1
		Me.LblDocRef.Size = New System.Drawing.Size(39, 20)
		Me.LblDocRef.TabIndex = 7
		Me.LblDocRef.Text = "Doc Ref"
		Me.LblDocRef.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TblBodegaD
		'
		Me.TblBodegaD._EsConsulta = False
		Me.TblBodegaD._EsGrid = False
		Me.TblBodegaD._EsPersonaliza = False
		Me.TblBodegaD._EsTactil = False
		Me.TblBodegaD.BackColor = System.Drawing.Color.Transparent
		Me.TblBodegaD.CampoClave1 = Nothing
		Me.TblBodegaD.CampoDes = Nothing
		Me.TblBodegaD.Enabled = False
		Me.TblBodegaD.Location = New System.Drawing.Point(373, 24)
		Me.TblBodegaD.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblBodegaD.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblBodegaD.Name = "TblBodegaD"
		Me.TblBodegaD.P_Edicion = 1
		Me.TblBodegaD.P_STT = Nothing
		Me.TblBodegaD.P_Tooltip = Nothing
		Me.TblBodegaD.PReadOnly = False
		Me.TblBodegaD.Size = New System.Drawing.Size(334, 22)
		Me.TblBodegaD.TabIndex = 3
		Me.TblBodegaD.Tabla = "TblBodegas"
		Me.TblBodegaD.titulo = "&Bodega D"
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
		Me.TblBodega.Enabled = False
		Me.TblBodega.Location = New System.Drawing.Point(373, 3)
		Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblBodega.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblBodega.Name = "TblBodega"
		Me.TblBodega.P_Edicion = 1
		Me.TblBodega.P_STT = Nothing
		Me.TblBodega.P_Tooltip = Nothing
		Me.TblBodega.PReadOnly = False
		Me.TblBodega.Size = New System.Drawing.Size(334, 22)
		Me.TblBodega.TabIndex = 2
		Me.TblBodega.Tabla = "TblBodegas"
		Me.TblBodega.titulo = "&Bodega"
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
		Me.TblTercero.Location = New System.Drawing.Point(2, 3)
		Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblTercero.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblTercero.Name = "TblTercero"
		Me.TblTercero.P_Edicion = -1
		Me.TblTercero.P_STT = Nothing
		Me.TblTercero.P_Tooltip = Nothing
		Me.TblTercero.PReadOnly = False
		Me.TblTercero.Size = New System.Drawing.Size(362, 22)
		Me.TblTercero.TabIndex = 0
		Me.TblTercero.Tabla = "TblTerceros"
		Me.TblTercero.titulo = "&Tercero"
		'
		'Datos3
		'
		Me.Datos3.Appearance.PageClient.BackColor = System.Drawing.Color.Black
		Me.Datos3.Appearance.PageClient.Options.UseBackColor = True
		Me.Datos3.Controls.Add(Me.TblProductoP)
		Me.Datos3.Controls.Add(Me.TxtCantidadProd)
		Me.Datos3.Controls.Add(Me.TblLoteP)
		Me.Datos3.Controls.Add(Me.CmdProductoP)
		Me.Datos3.Controls.Add(Me.LblCantidadProd)
		Me.Datos3.Name = "Datos3"
		Me.Datos3.Size = New System.Drawing.Size(1207, 70)
		Me.Datos3.Tag = "1"
		Me.Datos3.Text = "Produccion"
		'
		'TblProductoP
		'
		Me.TblProductoP._EsConsulta = False
		Me.TblProductoP._EsGrid = False
		Me.TblProductoP._EsPersonaliza = False
		Me.TblProductoP._EsTactil = False
		Me.TblProductoP.BackColor = System.Drawing.Color.Transparent
		Me.TblProductoP.CampoClave1 = Nothing
		Me.TblProductoP.CampoDes = Nothing
		Me.TblProductoP.Location = New System.Drawing.Point(11, 1)
		Me.TblProductoP.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblProductoP.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblProductoP.Name = "TblProductoP"
		Me.TblProductoP.P_Edicion = 1
		Me.TblProductoP.P_STT = Nothing
		Me.TblProductoP.P_Tooltip = Nothing
		Me.TblProductoP.PReadOnly = False
		Me.TblProductoP.Size = New System.Drawing.Size(292, 20)
		Me.TblProductoP.TabIndex = 62
		Me.TblProductoP.Tabla = "TblProductos"
		Me.TblProductoP.titulo = "&ProductoP"
		'
		'TxtCantidadProd
		'
		Me.TxtCantidadProd.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCantidadProd.EnterMoveNextControl = True
		Me.TxtCantidadProd.Location = New System.Drawing.Point(83, 44)
		Me.TxtCantidadProd.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtCantidadProd.Name = "TxtCantidadProd"
		Me.TxtCantidadProd.P_Defecto = CType(1, Byte)
		Me.TxtCantidadProd.P_Edicion = 1
		Me.TxtCantidadProd.P_HgiNavegar = Nothing
		Me.TxtCantidadProd.P_Muestra = False
		Me.TxtCantidadProd.P_Tabla = Nothing
		Me.TxtCantidadProd.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtCantidadProd.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtCantidadProd.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtCantidadProd.Properties.Appearance.Options.UseBackColor = True
		Me.TxtCantidadProd.Properties.Appearance.Options.UseFont = True
		Me.TxtCantidadProd.Properties.Appearance.Options.UseForeColor = True
		Me.TxtCantidadProd.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCantidadProd.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCantidadProd.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtCantidadProd.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtCantidadProd.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtCantidadProd.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtCantidadProd.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtCantidadProd.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtCantidadProd.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtCantidadProd.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCantidadProd.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCantidadProd.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCantidadProd.Properties.Mask.EditMask = "d"
		Me.TxtCantidadProd.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtCantidadProd.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtCantidadProd.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtCantidadProd.Size = New System.Drawing.Size(79, 20)
		Me.TxtCantidadProd.TabIndex = 66
		Me.TxtCantidadProd.TipoDato = FworkHgi.HgiText.TipoDatos.Cantidad
		'
		'TblLoteP
		'
		Me.TblLoteP._EsConsulta = False
		Me.TblLoteP._EsGrid = False
		Me.TblLoteP._EsPersonaliza = False
		Me.TblLoteP._EsTactil = False
		Me.TblLoteP.BackColor = System.Drawing.Color.Transparent
		Me.TblLoteP.CampoClave1 = Nothing
		Me.TblLoteP.CampoDes = Nothing
		Me.TblLoteP.Location = New System.Drawing.Point(11, 22)
		Me.TblLoteP.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblLoteP.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblLoteP.Name = "TblLoteP"
		Me.TblLoteP.P_Edicion = 1
		Me.TblLoteP.P_STT = Nothing
		Me.TblLoteP.P_Tooltip = Nothing
		Me.TblLoteP.PReadOnly = False
		Me.TblLoteP.Size = New System.Drawing.Size(292, 20)
		Me.TblLoteP.TabIndex = 64
		Me.TblLoteP.Tabla = "QryLotes"
		Me.TblLoteP.Tag = ""
		Me.TblLoteP.titulo = "&Lote"
		'
		'CmdProductoP
		'
		Me.CmdProductoP.DeshabilitaM = True
		Me.CmdProductoP.Enabled = False
		Me.CmdProductoP.Location = New System.Drawing.Point(309, 1)
		Me.CmdProductoP.Name = "CmdProductoP"
		Me.CmdProductoP.Oculta = False
		Me.CmdProductoP.P_Edicion = 1
		Me.CmdProductoP.Size = New System.Drawing.Size(34, 23)
		Me.CmdProductoP.TabIndex = 63
		Me.CmdProductoP.TabStop = False
		Me.CmdProductoP.Text = "..."
		Me.CmdProductoP.Visible = False
		'
		'LblCantidadProd
		'
		Me.LblCantidadProd.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblCantidadProd.Appearance.Options.UseFont = True
		Me.LblCantidadProd.Location = New System.Drawing.Point(11, 47)
		Me.LblCantidadProd.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblCantidadProd.Name = "LblCantidadProd"
		Me.LblCantidadProd.P_Defecto = CType(0, Byte)
		Me.LblCantidadProd.P_Edicion = 1
		Me.LblCantidadProd.Size = New System.Drawing.Size(43, 20)
		Me.LblCantidadProd.TabIndex = 65
		Me.LblCantidadProd.Text = "Cantidad"
		Me.LblCantidadProd.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtDocumento
		'
		Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
		Me.TxtDocumento.Dock = System.Windows.Forms.DockStyle.Right
		Me.TxtDocumento.EnterMoveNextControl = True
		Me.TxtDocumento.Location = New System.Drawing.Point(1090, 0)
		Me.TxtDocumento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDocumento.Name = "TxtDocumento"
		Me.TxtDocumento.P_Defecto = CType(0, Byte)
		Me.TxtDocumento.P_Edicion = -1
		Me.TxtDocumento.P_HgiNavegar = Nothing
		Me.TxtDocumento.P_Muestra = False
		Me.TxtDocumento.P_Tabla = Nothing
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
		Me.TxtDocumento.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtDocumento.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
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
		Me.TxtDocumento.TabIndex = 4
		Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'PanelTitulo
		'
		Me.PanelTitulo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelTitulo.Controls.Add(Me.LbLTituloTransaccion)
		Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Size = New System.Drawing.Size(1260, 10)
		Me.PanelTitulo.TabIndex = 0
		Me.PanelTitulo.Visible = False
		'
		'LbLTituloTransaccion
		'
		Me.LbLTituloTransaccion.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LbLTituloTransaccion.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LbLTituloTransaccion.Appearance.Options.UseBackColor = True
		Me.LbLTituloTransaccion.Appearance.Options.UseFont = True
		Me.LbLTituloTransaccion.Dock = System.Windows.Forms.DockStyle.Fill
		Me.LbLTituloTransaccion.Location = New System.Drawing.Point(0, 0)
		Me.LbLTituloTransaccion.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LbLTituloTransaccion.Name = "LbLTituloTransaccion"
		Me.LbLTituloTransaccion.P_Defecto = CType(0, Byte)
		Me.LbLTituloTransaccion.P_Edicion = 1
		Me.LbLTituloTransaccion.Size = New System.Drawing.Size(59, 20)
		Me.LbLTituloTransaccion.TabIndex = 0
		Me.LbLTituloTransaccion.Text = "Documentos"
		Me.LbLTituloTransaccion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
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
		Me.PanelDocumento.Controls.Add(Me.LblAnulado)
		Me.PanelDocumento.Controls.Add(Me.LblNumDoc)
		Me.PanelDocumento.Controls.Add(Me.HgiLabel12)
		Me.PanelDocumento.Controls.Add(Me.TxtDocumento)
		Me.PanelDocumento.Controls.Add(Me.TblTransaccion)
		Me.PanelDocumento.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelDocumento.Location = New System.Drawing.Point(0, 10)
		Me.PanelDocumento.Name = "PanelDocumento"
		Me.PanelDocumento.Size = New System.Drawing.Size(1260, 39)
		Me.PanelDocumento.TabIndex = 1
		'
		'LblAnulado
		'
		Me.LblAnulado.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblAnulado.Appearance.Font = New System.Drawing.Font("Tahoma", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblAnulado.Appearance.ForeColor = System.Drawing.Color.Red
		Me.LblAnulado.Appearance.Options.UseBackColor = True
		Me.LblAnulado.Appearance.Options.UseFont = True
		Me.LblAnulado.Appearance.Options.UseForeColor = True
		Me.LblAnulado.Appearance.Options.UseTextOptions = True
		Me.LblAnulado.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.LblAnulado.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.LblAnulado.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
		Me.LblAnulado.Dock = System.Windows.Forms.DockStyle.Right
		Me.LblAnulado.Location = New System.Drawing.Point(539, 0)
		Me.LblAnulado.Margin = New System.Windows.Forms.Padding(0)
		Me.LblAnulado.MaximumSize = New System.Drawing.Size(0, 80)
		Me.LblAnulado.MinimumSize = New System.Drawing.Size(0, 38)
		Me.LblAnulado.Name = "LblAnulado"
		Me.LblAnulado.P_Defecto = CType(0, Byte)
		Me.LblAnulado.P_Edicion = 1
		Me.LblAnulado.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
		Me.LblAnulado.Size = New System.Drawing.Size(323, 42)
		Me.LblAnulado.TabIndex = 1
		Me.LblAnulado.Text = "Documento Anulado"
		Me.LblAnulado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.LblAnulado.Visible = False
		'
		'LblNumDoc
		'
		Me.LblNumDoc.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblNumDoc.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblNumDoc.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblNumDoc.Appearance.Options.UseBackColor = True
		Me.LblNumDoc.Appearance.Options.UseFont = True
		Me.LblNumDoc.Appearance.Options.UseForeColor = True
		Me.LblNumDoc.Appearance.Options.UseTextOptions = True
		Me.LblNumDoc.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.LblNumDoc.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.LblNumDoc.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
		Me.LblNumDoc.Dock = System.Windows.Forms.DockStyle.Right
		Me.LblNumDoc.Location = New System.Drawing.Point(862, 0)
		Me.LblNumDoc.Margin = New System.Windows.Forms.Padding(0)
		Me.LblNumDoc.MaximumSize = New System.Drawing.Size(0, 38)
		Me.LblNumDoc.MinimumSize = New System.Drawing.Size(0, 38)
		Me.LblNumDoc.Name = "LblNumDoc"
		Me.LblNumDoc.P_Defecto = CType(0, Byte)
		Me.LblNumDoc.P_Edicion = 1
		Me.LblNumDoc.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
		Me.LblNumDoc.Size = New System.Drawing.Size(98, 38)
		Me.LblNumDoc.TabIndex = 2
		Me.LblNumDoc.Text = "00000000"
		Me.LblNumDoc.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblNumDoc.Visible = False
		'
		'HgiLabel12
		'
		Me.HgiLabel12.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel12.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel12.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel12.Appearance.Options.UseBackColor = True
		Me.HgiLabel12.Appearance.Options.UseFont = True
		Me.HgiLabel12.Appearance.Options.UseForeColor = True
		Me.HgiLabel12.Appearance.Options.UseTextOptions = True
		Me.HgiLabel12.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiLabel12.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.HgiLabel12.Dock = System.Windows.Forms.DockStyle.Right
		Me.HgiLabel12.Location = New System.Drawing.Point(960, 0)
		Me.HgiLabel12.Margin = New System.Windows.Forms.Padding(0)
		Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 38)
		Me.HgiLabel12.Name = "HgiLabel12"
		Me.HgiLabel12.P_Defecto = CType(0, Byte)
		Me.HgiLabel12.P_Edicion = 1
		Me.HgiLabel12.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
		Me.HgiLabel12.Size = New System.Drawing.Size(130, 38)
		Me.HgiLabel12.TabIndex = 3
		Me.HgiLabel12.Text = "Documento"
		Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtCostoAgregado
		'
		Me.TxtCostoAgregado.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCostoAgregado.EnterMoveNextControl = True
		Me.TxtCostoAgregado.Location = New System.Drawing.Point(449, 10)
		Me.TxtCostoAgregado.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtCostoAgregado.Name = "TxtCostoAgregado"
		Me.TxtCostoAgregado.P_Defecto = CType(1, Byte)
		Me.TxtCostoAgregado.P_Edicion = 1
		Me.TxtCostoAgregado.P_HgiNavegar = Nothing
		Me.TxtCostoAgregado.P_Muestra = False
		Me.TxtCostoAgregado.P_Tabla = Nothing
		Me.TxtCostoAgregado.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtCostoAgregado.Properties.Appearance.Options.UseFont = True
		Me.TxtCostoAgregado.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCostoAgregado.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCostoAgregado.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtCostoAgregado.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCostoAgregado.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCostoAgregado.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCostoAgregado.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCostoAgregado.Properties.Mask.EditMask = "n"
		Me.TxtCostoAgregado.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtCostoAgregado.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtCostoAgregado.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtCostoAgregado.Size = New System.Drawing.Size(85, 20)
		Me.TxtCostoAgregado.TabIndex = 3
		Me.TxtCostoAgregado.TabStop = False
		Me.TxtCostoAgregado.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtValorPar4
		'
		Me.TxtValorPar4.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValorPar4.EnterMoveNextControl = True
		Me.TxtValorPar4.Location = New System.Drawing.Point(596, 32)
		Me.TxtValorPar4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValorPar4.Name = "TxtValorPar4"
		Me.TxtValorPar4.P_Defecto = CType(0, Byte)
		Me.TxtValorPar4.P_Edicion = 3
		Me.TxtValorPar4.P_HgiNavegar = Nothing
		Me.TxtValorPar4.P_Muestra = False
		Me.TxtValorPar4.P_Tabla = ""
		Me.TxtValorPar4.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValorPar4.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValorPar4.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar4.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValorPar4.Properties.Appearance.Options.UseFont = True
		Me.TxtValorPar4.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValorPar4.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValorPar4.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar4.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValorPar4.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar4.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValorPar4.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValorPar4.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtValorPar4.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtValorPar4.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValorPar4.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar4.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValorPar4.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValorPar4.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtValorPar4.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar4.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValorPar4.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValorPar4.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValorPar4.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValorPar4.Properties.Mask.EditMask = "n"
		Me.TxtValorPar4.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValorPar4.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValorPar4.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValorPar4.Size = New System.Drawing.Size(85, 20)
		Me.TxtValorPar4.TabIndex = 11
		Me.TxtValorPar4.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtValorPar3
		'
		Me.TxtValorPar3.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValorPar3.EnterMoveNextControl = True
		Me.TxtValorPar3.Location = New System.Drawing.Point(596, 11)
		Me.TxtValorPar3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValorPar3.Name = "TxtValorPar3"
		Me.TxtValorPar3.P_Defecto = CType(0, Byte)
		Me.TxtValorPar3.P_Edicion = 3
		Me.TxtValorPar3.P_HgiNavegar = Nothing
		Me.TxtValorPar3.P_Muestra = False
		Me.TxtValorPar3.P_Tabla = Nothing
		Me.TxtValorPar3.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValorPar3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValorPar3.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar3.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValorPar3.Properties.Appearance.Options.UseFont = True
		Me.TxtValorPar3.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValorPar3.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValorPar3.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar3.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValorPar3.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar3.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValorPar3.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValorPar3.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtValorPar3.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtValorPar3.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValorPar3.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar3.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValorPar3.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValorPar3.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtValorPar3.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar3.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValorPar3.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValorPar3.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValorPar3.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValorPar3.Properties.Mask.EditMask = "n"
		Me.TxtValorPar3.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValorPar3.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValorPar3.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValorPar3.Size = New System.Drawing.Size(85, 20)
		Me.TxtValorPar3.TabIndex = 9
		Me.TxtValorPar3.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtValorPar2
		'
		Me.TxtValorPar2.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValorPar2.EnterMoveNextControl = True
		Me.TxtValorPar2.Location = New System.Drawing.Point(449, 54)
		Me.TxtValorPar2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtValorPar2.Name = "TxtValorPar2"
		Me.TxtValorPar2.P_Defecto = CType(0, Byte)
		Me.TxtValorPar2.P_Edicion = 3
		Me.TxtValorPar2.P_HgiNavegar = Nothing
		Me.TxtValorPar2.P_Muestra = False
		Me.TxtValorPar2.P_Tabla = Nothing
		Me.TxtValorPar2.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValorPar2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtValorPar2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar2.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValorPar2.Properties.Appearance.Options.UseFont = True
		Me.TxtValorPar2.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValorPar2.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValorPar2.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar2.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValorPar2.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar2.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValorPar2.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValorPar2.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtValorPar2.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtValorPar2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValorPar2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtValorPar2.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValorPar2.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValorPar2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtValorPar2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValorPar2.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValorPar2.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValorPar2.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValorPar2.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValorPar2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValorPar2.Properties.Mask.EditMask = "n"
		Me.TxtValorPar2.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValorPar2.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValorPar2.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValorPar2.Size = New System.Drawing.Size(85, 20)
		Me.TxtValorPar2.TabIndex = 7
		Me.TxtValorPar2.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'PanelTotales1
		'
		Me.PanelTotales1.Appearance.BackColor = System.Drawing.Color.SlateGray
		Me.PanelTotales1.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.PanelTotales1.Appearance.Options.UseBackColor = True
		Me.PanelTotales1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelTotales1.Controls.Add(Me.HgiLabel15)
		Me.PanelTotales1.Controls.Add(Me.Observaciones)
		Me.PanelTotales1.Controls.Add(Me.TxtValorPar4)
		Me.PanelTotales1.Controls.Add(Me.TxtCostoAgregado)
		Me.PanelTotales1.Controls.Add(Me.TxtValorPar1)
		Me.PanelTotales1.Controls.Add(Me.LblValorPar4)
		Me.PanelTotales1.Controls.Add(Me.LblValorPar2)
		Me.PanelTotales1.Controls.Add(Me.TxtValorPar3)
		Me.PanelTotales1.Controls.Add(Me.LblValorPar1)
		Me.PanelTotales1.Controls.Add(Me.LblValorPar3)
		Me.PanelTotales1.Controls.Add(Me.LblCostoAgregado)
		Me.PanelTotales1.Controls.Add(Me.TxtValorPar2)
		Me.PanelTotales1.Dock = System.Windows.Forms.DockStyle.Fill
		Me.PanelTotales1.Location = New System.Drawing.Point(0, 0)
		Me.PanelTotales1.Name = "PanelTotales1"
		Me.PanelTotales1.Size = New System.Drawing.Size(694, 103)
		Me.PanelTotales1.TabIndex = 2
		'
		'HgiLabel15
		'
		Me.HgiLabel15.Location = New System.Drawing.Point(13, 10)
		Me.HgiLabel15.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel15.Name = "HgiLabel15"
		Me.HgiLabel15.P_Defecto = CType(0, Byte)
		Me.HgiLabel15.P_Edicion = 1
		Me.HgiLabel15.Size = New System.Drawing.Size(71, 20)
		Me.HgiLabel15.TabIndex = 0
		Me.HgiLabel15.Text = "Observaciones"
		Me.HgiLabel15.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'Observaciones
		'
		Me.Observaciones.Location = New System.Drawing.Point(90, 11)
		Me.Observaciones.Name = "Observaciones"
		Me.Observaciones.P_Defecto = CType(1, Byte)
		Me.Observaciones.P_HgiNavegar = Nothing
		Me.Observaciones.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.Observaciones.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.Observaciones.Properties.Appearance.Options.UseBackColor = True
		Me.Observaciones.Properties.Appearance.Options.UseForeColor = True
		Me.Observaciones.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.Observaciones.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.Observaciones.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.Observaciones.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.Observaciones.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.Observaciones.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.Observaciones.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.Observaciones.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.Observaciones.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.Observaciones.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.Observaciones.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.Observaciones.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.Observaciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.Observaciones.Properties.LinesCount = 6
		Me.Observaciones.Properties.MaxLength = 500
		Me.Observaciones.Size = New System.Drawing.Size(244, 72)
		Me.Observaciones.TabIndex = 1
		'
		'LblValorPar4
		'
		Me.LblValorPar4.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblValorPar4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblValorPar4.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblValorPar4.Appearance.Options.UseBackColor = True
		Me.LblValorPar4.Appearance.Options.UseFont = True
		Me.LblValorPar4.Appearance.Options.UseForeColor = True
		Me.LblValorPar4.Location = New System.Drawing.Point(541, 32)
		Me.LblValorPar4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblValorPar4.Name = "LblValorPar4"
		Me.LblValorPar4.P_Defecto = CType(0, Byte)
		Me.LblValorPar4.P_Edicion = 3
		Me.LblValorPar4.Size = New System.Drawing.Size(49, 20)
		Me.LblValorPar4.TabIndex = 10
		Me.LblValorPar4.Text = "Valor Par4"
		Me.LblValorPar4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblValorPar2
		'
		Me.LblValorPar2.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblValorPar2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblValorPar2.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblValorPar2.Appearance.Options.UseBackColor = True
		Me.LblValorPar2.Appearance.Options.UseFont = True
		Me.LblValorPar2.Appearance.Options.UseForeColor = True
		Me.LblValorPar2.Location = New System.Drawing.Point(392, 54)
		Me.LblValorPar2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblValorPar2.Name = "LblValorPar2"
		Me.LblValorPar2.P_Defecto = CType(0, Byte)
		Me.LblValorPar2.P_Edicion = 3
		Me.LblValorPar2.Size = New System.Drawing.Size(49, 20)
		Me.LblValorPar2.TabIndex = 6
		Me.LblValorPar2.Text = "Valor Par2"
		Me.LblValorPar2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblValorPar1
		'
		Me.LblValorPar1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblValorPar1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblValorPar1.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblValorPar1.Appearance.Options.UseBackColor = True
		Me.LblValorPar1.Appearance.Options.UseFont = True
		Me.LblValorPar1.Appearance.Options.UseForeColor = True
		Me.LblValorPar1.Location = New System.Drawing.Point(392, 33)
		Me.LblValorPar1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblValorPar1.Name = "LblValorPar1"
		Me.LblValorPar1.P_Defecto = CType(0, Byte)
		Me.LblValorPar1.P_Edicion = 3
		Me.LblValorPar1.Size = New System.Drawing.Size(49, 20)
		Me.LblValorPar1.TabIndex = 4
		Me.LblValorPar1.Text = "Valor Par1"
		Me.LblValorPar1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblValorPar3
		'
		Me.LblValorPar3.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblValorPar3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblValorPar3.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblValorPar3.Appearance.Options.UseBackColor = True
		Me.LblValorPar3.Appearance.Options.UseFont = True
		Me.LblValorPar3.Appearance.Options.UseForeColor = True
		Me.LblValorPar3.Location = New System.Drawing.Point(541, 11)
		Me.LblValorPar3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblValorPar3.Name = "LblValorPar3"
		Me.LblValorPar3.P_Defecto = CType(0, Byte)
		Me.LblValorPar3.P_Edicion = 3
		Me.LblValorPar3.Size = New System.Drawing.Size(49, 20)
		Me.LblValorPar3.TabIndex = 8
		Me.LblValorPar3.Text = "Valor Par3"
		Me.LblValorPar3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblCostoAgregado
		'
		Me.LblCostoAgregado.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblCostoAgregado.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblCostoAgregado.Appearance.ForeColor = System.Drawing.Color.Black
		Me.LblCostoAgregado.Appearance.Options.UseBackColor = True
		Me.LblCostoAgregado.Appearance.Options.UseFont = True
		Me.LblCostoAgregado.Appearance.Options.UseForeColor = True
		Me.LblCostoAgregado.Location = New System.Drawing.Point(392, 10)
		Me.LblCostoAgregado.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblCostoAgregado.Name = "LblCostoAgregado"
		Me.LblCostoAgregado.P_Defecto = CType(0, Byte)
		Me.LblCostoAgregado.P_Edicion = 1
		Me.LblCostoAgregado.Size = New System.Drawing.Size(52, 20)
		Me.LblCostoAgregado.TabIndex = 2
		Me.LblCostoAgregado.Text = "Costo Agr."
		Me.LblCostoAgregado.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'PanelBotones
		'
		Me.PanelBotones.Appearance.BackColor = System.Drawing.Color.SlateGray
		Me.PanelBotones.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.PanelBotones.Appearance.Options.UseBackColor = True
		Me.PanelBotones.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelBotones.Controls.Add(Me.BtnLiquidar)
		Me.PanelBotones.Controls.Add(Me.CmdImprimirLote)
		Me.PanelBotones.Controls.Add(Me.CmdImprimir)
		Me.PanelBotones.Controls.Add(Me.CmdEliminar)
		Me.PanelBotones.Controls.Add(Me.CmdAnular)
		Me.PanelBotones.Controls.Add(Me.CmdGrabar)
		Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Right
		Me.PanelBotones.Location = New System.Drawing.Point(1212, 49)
		Me.PanelBotones.Name = "PanelBotones"
		Me.PanelBotones.Size = New System.Drawing.Size(48, 662)
		Me.PanelBotones.TabIndex = 29
		Me.PanelBotones.TabStop = True
		'
		'BtnLiquidar
		'
		Me.BtnLiquidar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
		Me.BtnLiquidar.Appearance.Options.UseFont = True
		Me.BtnLiquidar.DeshabilitaM = True
		Me.BtnLiquidar.Dock = System.Windows.Forms.DockStyle.Top
		Me.BtnLiquidar.Enabled = False
		Me.BtnLiquidar.ImageOptions.Image = CType(resources.GetObject("BtnLiquidar.ImageOptions.Image"), System.Drawing.Image)
		Me.BtnLiquidar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnLiquidar.Location = New System.Drawing.Point(0, 251)
		Me.BtnLiquidar.Name = "BtnLiquidar"
		Me.BtnLiquidar.Oculta = False
		Me.BtnLiquidar.P_Edicion = -1
		Me.BtnLiquidar.Size = New System.Drawing.Size(48, 48)
		Me.BtnLiquidar.TabIndex = 5
		Me.BtnLiquidar.Text = "&Liquidar"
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
		Me.CmdImprimirLote.Location = New System.Drawing.Point(0, 203)
		Me.CmdImprimirLote.Name = "CmdImprimirLote"
		Me.CmdImprimirLote.Oculta = False
		Me.CmdImprimirLote.P_Edicion = 2
		Me.CmdImprimirLote.Size = New System.Drawing.Size(48, 48)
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
		Me.CmdAnular.Location = New System.Drawing.Point(0, 48)
		Me.CmdAnular.Name = "CmdAnular"
		Me.CmdAnular.Oculta = False
		Me.CmdAnular.P_Edicion = -1
		Me.CmdAnular.Size = New System.Drawing.Size(48, 48)
		Me.CmdAnular.TabIndex = 1
		Me.CmdAnular.Text = "&Anular"
		'
		'PanelEncabezado
		'
		Me.PanelEncabezado.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
		Me.PanelEncabezado.Appearance.Options.UseBackColor = True
		Me.PanelEncabezado.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelEncabezado.Controls.Add(Me.TabEncabezado1)
		Me.PanelEncabezado.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelEncabezado.Location = New System.Drawing.Point(0, 49)
		Me.PanelEncabezado.Name = "PanelEncabezado"
		Me.PanelEncabezado.Size = New System.Drawing.Size(1212, 96)
		Me.PanelEncabezado.TabIndex = 30
		'
		'DgrCuotas
		'
		Me.DgrCuotas.Adicionar = True
		Me.DgrCuotas.AutoGuardar = False
		Me.DgrCuotas.CamposAnt = True
		Me.DgrCuotas.Defecto = True
		Me.DgrCuotas.DesactivarEvento = False
		Me.DgrCuotas.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrCuotas.Location = New System.Drawing.Point(0, 0)
		Me.DgrCuotas.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrCuotas.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrCuotas.MuestraGrupo = False
		Me.DgrCuotas.MuestraTitulo = False
		Me.DgrCuotas.Name = "DgrCuotas"
		Me.DgrCuotas.P_Edicion = 1
		Me.DgrCuotas.Size = New System.Drawing.Size(201, 125)
		Me.DgrCuotas.SoloLectura = False
		Me.DgrCuotas.SoloLecturaW = False
		Me.DgrCuotas.TabIndex = 177
		Me.DgrCuotas.TeclaMaestro = True
		Me.DgrCuotas.Titulo = Nothing
		Me.DgrCuotas.ValidaCeros = True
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
		Me.DgrDetalle.Location = New System.Drawing.Point(0, 0)
		Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrDetalle.MuestraGrupo = False
		Me.DgrDetalle.MuestraTitulo = False
		Me.DgrDetalle.Name = "DgrDetalle"
		Me.DgrDetalle.P_Edicion = 1
		Me.DgrDetalle.Size = New System.Drawing.Size(694, 459)
		Me.DgrDetalle.SoloLectura = False
		Me.DgrDetalle.SoloLecturaW = False
		Me.DgrDetalle.TabIndex = 0
		Me.DgrDetalle.TeclaMaestro = False
		Me.DgrDetalle.Titulo = Nothing
		Me.DgrDetalle.ValidaCeros = True
		'
		'DxErrorProvider
		'
		Me.DxErrorProvider.ContainerControl = Me
		'
		'OpenFileDialog1
		'
		Me.OpenFileDialog1.FileName = "OpenFileDialog1"
		'
		'ContextMenuStrip1
		'
		Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
		Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SaldosPorBodegaToolStripMenuItem})
		Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
		Me.ContextMenuStrip1.Size = New System.Drawing.Size(173, 26)
		'
		'SaldosPorBodegaToolStripMenuItem
		'
		Me.SaldosPorBodegaToolStripMenuItem.Name = "SaldosPorBodegaToolStripMenuItem"
		Me.SaldosPorBodegaToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
		Me.SaldosPorBodegaToolStripMenuItem.Text = "Saldos por Bodega"
		'
		'ContextMenuStrip2
		'
		Me.ContextMenuStrip2.BackColor = System.Drawing.SystemColors.Control
		Me.ContextMenuStrip2.ImageScalingSize = New System.Drawing.Size(20, 20)
		Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerDocumentoToolStripMenuItem})
		Me.ContextMenuStrip2.Name = "ContextMenuStrip1"
		Me.ContextMenuStrip2.Size = New System.Drawing.Size(161, 30)
		'
		'VerDocumentoToolStripMenuItem
		'
		Me.VerDocumentoToolStripMenuItem.BackColor = System.Drawing.SystemColors.ControlLight
		Me.VerDocumentoToolStripMenuItem.Image = Global.HGInetFormularios.My.Resources.Resources.importmap_32x32
		Me.VerDocumentoToolStripMenuItem.Name = "VerDocumentoToolStripMenuItem"
		Me.VerDocumentoToolStripMenuItem.Size = New System.Drawing.Size(160, 26)
		Me.VerDocumentoToolStripMenuItem.Text = "Ver Documento"
		'
		'DgrSuma
		'
		Me.DgrSuma.Adicionar = True
		Me.DgrSuma.AutoGuardar = False
		Me.DgrSuma.CamposAnt = True
		Me.DgrSuma.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrSuma.Defecto = True
		Me.DgrSuma.DesactivarEvento = True
		Me.DgrSuma.Dock = System.Windows.Forms.DockStyle.Fill
		Me.DgrSuma.EmbeddedNavigator.Text = "Barra de despalzamiento"
		Me.DgrSuma.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DgrSuma.Location = New System.Drawing.Point(0, 20)
		Me.DgrSuma.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrSuma.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrSuma.MuestraGrupo = False
		Me.DgrSuma.MuestraTitulo = False
		Me.DgrSuma.Name = "DgrSuma"
		Me.DgrSuma.P_Edicion = 1
		Me.DgrSuma.Size = New System.Drawing.Size(514, 244)
		Me.DgrSuma.SoloLectura = True
		Me.DgrSuma.SoloLecturaW = False
		Me.DgrSuma.TabIndex = 0
		Me.DgrSuma.TeclaMaestro = True
		Me.DgrSuma.Titulo = "Suma Al Costo"
		Me.DgrSuma.ValidaCeros = True
		'
		'DgrResta
		'
		Me.DgrResta.Adicionar = True
		Me.DgrResta.AutoGuardar = False
		Me.DgrResta.CamposAnt = True
		Me.DgrResta.Defecto = True
		Me.DgrResta.DesactivarEvento = True
		Me.DgrResta.Dock = System.Windows.Forms.DockStyle.Fill
		Me.DgrResta.EmbeddedNavigator.Text = "Barra de despalzamiento"
		Me.DgrResta.Location = New System.Drawing.Point(0, 20)
		Me.DgrResta.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrResta.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrResta.MuestraGrupo = False
		Me.DgrResta.MuestraTitulo = False
		Me.DgrResta.Name = "DgrResta"
		Me.DgrResta.P_Edicion = 1
		Me.DgrResta.Size = New System.Drawing.Size(514, 245)
		Me.DgrResta.SoloLectura = True
		Me.DgrResta.SoloLecturaW = False
		Me.DgrResta.TabIndex = 0
		Me.DgrResta.TeclaMaestro = True
		Me.DgrResta.Titulo = "Resta Al Costo"
		Me.DgrResta.ValidaCeros = True
		'
		'HgiGrid2
		'
		Me.HgiGrid2.Adicionar = True
		Me.HgiGrid2.Anchor = System.Windows.Forms.AnchorStyles.None
		Me.HgiGrid2.AutoGuardar = False
		Me.HgiGrid2.CamposAnt = True
		Me.HgiGrid2.Defecto = True
		Me.HgiGrid2.DesactivarEvento = False
		Me.HgiGrid2.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.HgiGrid2.Location = New System.Drawing.Point(-237, -205)
		Me.HgiGrid2.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiGrid2.LookAndFeel.UseDefaultLookAndFeel = False
		Me.HgiGrid2.MuestraGrupo = False
		Me.HgiGrid2.MuestraTitulo = False
		Me.HgiGrid2.Name = "HgiGrid2"
		Me.HgiGrid2.P_Edicion = 1
		Me.HgiGrid2.Size = New System.Drawing.Size(201, 125)
		Me.HgiGrid2.SoloLectura = False
		Me.HgiGrid2.SoloLecturaW = False
		Me.HgiGrid2.TabIndex = 177
		Me.HgiGrid2.TeclaMaestro = True
		Me.HgiGrid2.Titulo = Nothing
		Me.HgiGrid2.ValidaCeros = True
		'
		'PanelCostos
		'
		Me.PanelCostos.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelCostos.Controls.Add(Me.SplitCostos)
		Me.PanelCostos.Controls.Add(Me.HgiGrid2)
		Me.PanelCostos.Controls.Add(Me.PanelControl1)
		Me.PanelCostos.Dock = System.Windows.Forms.DockStyle.Fill
		Me.PanelCostos.Location = New System.Drawing.Point(0, 0)
		Me.PanelCostos.Name = "PanelCostos"
		Me.PanelCostos.Size = New System.Drawing.Size(514, 566)
		Me.PanelCostos.TabIndex = 34
		'
		'SplitCostos
		'
		Me.SplitCostos.Dock = System.Windows.Forms.DockStyle.Fill
		Me.SplitCostos.Location = New System.Drawing.Point(0, 0)
		Me.SplitCostos.Name = "SplitCostos"
		Me.SplitCostos.Orientation = System.Windows.Forms.Orientation.Horizontal
		'
		'SplitCostos.Panel1
		'
		Me.SplitCostos.Panel1.Controls.Add(Me.DgrSuma)
		Me.SplitCostos.Panel1.Controls.Add(Me.LblSumaAlCosto)
		'
		'SplitCostos.Panel2
		'
		Me.SplitCostos.Panel2.Controls.Add(Me.DgrResta)
		Me.SplitCostos.Panel2.Controls.Add(Me.LblRestaAlCosto)
		Me.SplitCostos.Size = New System.Drawing.Size(514, 533)
		Me.SplitCostos.SplitterDistance = 264
		Me.SplitCostos.TabIndex = 178
		'
		'LblSumaAlCosto
		'
		Me.LblSumaAlCosto.Appearance.BackColor = System.Drawing.Color.WhiteSmoke
		Me.LblSumaAlCosto.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblSumaAlCosto.Appearance.Options.UseBackColor = True
		Me.LblSumaAlCosto.Appearance.Options.UseFont = True
		Me.LblSumaAlCosto.Appearance.Options.UseTextOptions = True
		Me.LblSumaAlCosto.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.LblSumaAlCosto.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LblSumaAlCosto.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
		Me.LblSumaAlCosto.Dock = System.Windows.Forms.DockStyle.Top
		Me.LblSumaAlCosto.Location = New System.Drawing.Point(0, 0)
		Me.LblSumaAlCosto.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblSumaAlCosto.Name = "LblSumaAlCosto"
		Me.LblSumaAlCosto.P_Defecto = CType(0, Byte)
		Me.LblSumaAlCosto.P_Edicion = 1
		Me.LblSumaAlCosto.Size = New System.Drawing.Size(514, 20)
		Me.LblSumaAlCosto.TabIndex = 6
		Me.LblSumaAlCosto.Text = "Suma Al Costo"
		Me.LblSumaAlCosto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'LblRestaAlCosto
		'
		Me.LblRestaAlCosto.Appearance.BackColor = System.Drawing.Color.WhiteSmoke
		Me.LblRestaAlCosto.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblRestaAlCosto.Appearance.Options.UseBackColor = True
		Me.LblRestaAlCosto.Appearance.Options.UseFont = True
		Me.LblRestaAlCosto.Appearance.Options.UseTextOptions = True
		Me.LblRestaAlCosto.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.LblRestaAlCosto.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LblRestaAlCosto.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
		Me.LblRestaAlCosto.Dock = System.Windows.Forms.DockStyle.Top
		Me.LblRestaAlCosto.Location = New System.Drawing.Point(0, 0)
		Me.LblRestaAlCosto.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblRestaAlCosto.Name = "LblRestaAlCosto"
		Me.LblRestaAlCosto.P_Defecto = CType(0, Byte)
		Me.LblRestaAlCosto.P_Edicion = 1
		Me.LblRestaAlCosto.Size = New System.Drawing.Size(514, 20)
		Me.LblRestaAlCosto.TabIndex = 7
		Me.LblRestaAlCosto.Text = "Resta Al Costo"
		Me.LblRestaAlCosto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'PanelControl1
		'
		Me.PanelControl1.Appearance.BackColor = System.Drawing.Color.SlateGray
		Me.PanelControl1.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.PanelControl1.Appearance.Options.UseBackColor = True
		Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelControl1.Controls.Add(Me.HgiLabel2)
		Me.PanelControl1.Controls.Add(Me.TxtTotal)
		Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.PanelControl1.Location = New System.Drawing.Point(0, 533)
		Me.PanelControl1.Name = "PanelControl1"
		Me.PanelControl1.Size = New System.Drawing.Size(514, 33)
		Me.PanelControl1.TabIndex = 179
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel2.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel2.Appearance.Options.UseBackColor = True
		Me.HgiLabel2.Appearance.Options.UseFont = True
		Me.HgiLabel2.Appearance.Options.UseForeColor = True
		Me.HgiLabel2.Location = New System.Drawing.Point(313, 4)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0, Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(44, 20)
		Me.HgiLabel2.TabIndex = 12
		Me.HgiLabel2.Text = "TOTAL"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtTotal
		'
		Me.TxtTotal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTotal.Enabled = False
		Me.TxtTotal.EnterMoveNextControl = True
		Me.TxtTotal.Location = New System.Drawing.Point(363, 3)
		Me.TxtTotal.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtTotal.Name = "TxtTotal"
		Me.TxtTotal.P_Defecto = CType(1, Byte)
		Me.TxtTotal.P_Edicion = 1
		Me.TxtTotal.P_HgiNavegar = Nothing
		Me.TxtTotal.P_Muestra = False
		Me.TxtTotal.P_Tabla = ""
		Me.TxtTotal.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtTotal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtTotal.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtTotal.Properties.Appearance.Options.UseBackColor = True
		Me.TxtTotal.Properties.Appearance.Options.UseFont = True
		Me.TxtTotal.Properties.Appearance.Options.UseForeColor = True
		Me.TxtTotal.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTotal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtTotal.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtTotal.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtTotal.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtTotal.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtTotal.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtTotal.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtTotal.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtTotal.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtTotal.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtTotal.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtTotal.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtTotal.Properties.AutoHeight = False
		Me.TxtTotal.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D
		Me.TxtTotal.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtTotal.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtTotal.Properties.Mask.EditMask = "n"
		Me.TxtTotal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtTotal.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtTotal.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtTotal.Size = New System.Drawing.Size(126, 23)
		Me.TxtTotal.TabIndex = 13
		Me.TxtTotal.TabStop = False
		Me.TxtTotal.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'SplitPanelPrincipal
		'
		Me.SplitPanelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill
		Me.SplitPanelPrincipal.Location = New System.Drawing.Point(0, 145)
		Me.SplitPanelPrincipal.Name = "SplitPanelPrincipal"
		'
		'SplitPanelPrincipal.Panel1
		'
		Me.SplitPanelPrincipal.Panel1.Controls.Add(Me.PanelDetalle)
		'
		'SplitPanelPrincipal.Panel2
		'
		Me.SplitPanelPrincipal.Panel2.Controls.Add(Me.PanelCostos)
		Me.SplitPanelPrincipal.Size = New System.Drawing.Size(1212, 566)
		Me.SplitPanelPrincipal.SplitterDistance = 694
		Me.SplitPanelPrincipal.TabIndex = 178
		'
		'PanelDetalle
		'
		Me.PanelDetalle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelDetalle.Controls.Add(Me.SplitContainer1)
		Me.PanelDetalle.Controls.Add(Me.DgrCuotas)
		Me.PanelDetalle.Controls.Add(Me.HgiGrid4)
		Me.PanelDetalle.Dock = System.Windows.Forms.DockStyle.Fill
		Me.PanelDetalle.Location = New System.Drawing.Point(0, 0)
		Me.PanelDetalle.Name = "PanelDetalle"
		Me.PanelDetalle.Size = New System.Drawing.Size(694, 566)
		Me.PanelDetalle.TabIndex = 178
		'
		'SplitContainer1
		'
		Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
		Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
		Me.SplitContainer1.Name = "SplitContainer1"
		Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
		'
		'SplitContainer1.Panel1
		'
		Me.SplitContainer1.Panel1.Controls.Add(Me.DgrDetalle)
		'
		'SplitContainer1.Panel2
		'
		Me.SplitContainer1.Panel2.Controls.Add(Me.PanelTotales1)
		Me.SplitContainer1.Size = New System.Drawing.Size(694, 566)
		Me.SplitContainer1.SplitterDistance = 459
		Me.SplitContainer1.TabIndex = 178
		'
		'HgiGrid4
		'
		Me.HgiGrid4.Adicionar = True
		Me.HgiGrid4.Anchor = System.Windows.Forms.AnchorStyles.None
		Me.HgiGrid4.AutoGuardar = False
		Me.HgiGrid4.CamposAnt = True
		Me.HgiGrid4.Defecto = True
		Me.HgiGrid4.DesactivarEvento = False
		Me.HgiGrid4.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.HgiGrid4.Location = New System.Drawing.Point(-147, -181)
		Me.HgiGrid4.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiGrid4.LookAndFeel.UseDefaultLookAndFeel = False
		Me.HgiGrid4.MuestraGrupo = False
		Me.HgiGrid4.MuestraTitulo = False
		Me.HgiGrid4.Name = "HgiGrid4"
		Me.HgiGrid4.P_Edicion = 1
		Me.HgiGrid4.Size = New System.Drawing.Size(201, 125)
		Me.HgiGrid4.SoloLectura = False
		Me.HgiGrid4.SoloLecturaW = False
		Me.HgiGrid4.TabIndex = 177
		Me.HgiGrid4.TeclaMaestro = True
		Me.HgiGrid4.Titulo = Nothing
		Me.HgiGrid4.ValidaCeros = True
		'
		'ContextMenuStrip3
		'
		Me.ContextMenuStrip3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.ContextMenuStrip3.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerDocumentoToolStripMenuItem1})
		Me.ContextMenuStrip3.Name = "ContextMenuStrip3"
		Me.ContextMenuStrip3.Size = New System.Drawing.Size(159, 26)
		'
		'VerDocumentoToolStripMenuItem1
		'
		Me.VerDocumentoToolStripMenuItem1.BackColor = System.Drawing.SystemColors.ControlLight
		Me.VerDocumentoToolStripMenuItem1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.VerDocumentoToolStripMenuItem1.Image = Global.HGInetFormularios.My.Resources.Resources.importmap_32x32
		Me.VerDocumentoToolStripMenuItem1.Name = "VerDocumentoToolStripMenuItem1"
		Me.VerDocumentoToolStripMenuItem1.Size = New System.Drawing.Size(158, 22)
		Me.VerDocumentoToolStripMenuItem1.Text = "Ver Documento"
		'
		'FrmProduccion
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(1260, 711)
		Me.Controls.Add(Me.SplitPanelPrincipal)
		Me.Controls.Add(Me.PanelEncabezado)
		Me.Controls.Add(Me.PanelBotones)
		Me.Controls.Add(Me.PanelDocumento)
		Me.Controls.Add(Me.PanelTitulo)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmProduccion"
		Me.Opacity = 0R
		Me.Text = "Documentos"
		Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
		CType(Me.TxtValorPar1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TabEncabezado1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.TabEncabezado1.ResumeLayout(False)
		Me.Datos1A.ResumeLayout(False)
		Me.Datos1A.PerformLayout()
		CType(Me.TxtTransRef.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DocRef1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboPedido.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatVence.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatVence.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Datos3.ResumeLayout(False)
		Me.Datos3.PerformLayout()
		CType(Me.TxtCantidadProd.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelDocumento.ResumeLayout(False)
		Me.PanelDocumento.PerformLayout()
		CType(Me.TxtCostoAgregado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValorPar4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValorPar3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValorPar2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelTotales1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelTotales1.ResumeLayout(False)
		Me.PanelTotales1.PerformLayout()
		CType(Me.Observaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelBotones.ResumeLayout(False)
		CType(Me.PanelEncabezado, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelEncabezado.ResumeLayout(False)
		CType(Me.DgrCuotas, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DxErrorProvider, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ContextMenuStrip1.ResumeLayout(False)
		Me.ContextMenuStrip2.ResumeLayout(False)
		CType(Me.DgrSuma, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DgrResta, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiGrid2, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelCostos, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelCostos.ResumeLayout(False)
		Me.SplitCostos.Panel1.ResumeLayout(False)
		Me.SplitCostos.Panel2.ResumeLayout(False)
		CType(Me.SplitCostos, System.ComponentModel.ISupportInitialize).EndInit()
		Me.SplitCostos.ResumeLayout(False)
		CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelControl1.ResumeLayout(False)
		Me.PanelControl1.PerformLayout()
		CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.SplitPanelPrincipal.Panel1.ResumeLayout(False)
		Me.SplitPanelPrincipal.Panel2.ResumeLayout(False)
		CType(Me.SplitPanelPrincipal, System.ComponentModel.ISupportInitialize).EndInit()
		Me.SplitPanelPrincipal.ResumeLayout(False)
		CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelDetalle.ResumeLayout(False)
		Me.SplitContainer1.Panel1.ResumeLayout(False)
		Me.SplitContainer1.Panel2.ResumeLayout(False)
		CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.SplitContainer1.ResumeLayout(False)
		CType(Me.HgiGrid4, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ContextMenuStrip3.ResumeLayout(False)
		Me.ResumeLayout(False)

	End Sub
	Friend WithEvents TblTransaccion As HgiComboTabla
	Friend WithEvents TxtDocumento As FworkHgi.HgiText
	Friend WithEvents TabEncabezado1 As FworkHgi.HgiTab
	Friend WithEvents TxtValorPar1 As FworkHgi.HgiText
	Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
	Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
	Friend WithEvents CmdEliminar As FworkHgi.HgiBoton
	Friend WithEvents PanelTitulo As DevExpress.XtraEditors.PanelControl
	Friend WithEvents PanelDocumento As DevExpress.XtraEditors.PanelControl
	Friend WithEvents HgiLabel12 As FworkHgi.HgiLabel
	Friend WithEvents PanelBotones As DevExpress.XtraEditors.PanelControl
	Friend WithEvents PanelEncabezado As DevExpress.XtraEditors.PanelControl
	Friend WithEvents CmdAnular As FworkHgi.HgiBoton
	Friend WithEvents CmdImprimirLote As FworkHgi.HgiBoton
	Friend WithEvents PanelTotales1 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents TblProductoP As FworkHgi.HgiComboTabla
	Friend WithEvents TxtValorPar4 As FworkHgi.HgiText
	Friend WithEvents TxtValorPar3 As FworkHgi.HgiText
	Friend WithEvents TxtValorPar2 As FworkHgi.HgiText
	Friend WithEvents DgrCuotas As FworkHgi.HgiGrid
	Friend WithEvents DxErrorProvider As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
	Friend WithEvents TxtCostoAgregado As FworkHgi.HgiText
	Friend WithEvents LblNumDoc As FworkHgi.HgiLabel
	Friend WithEvents LbLTituloTransaccion As FworkHgi.HgiLabel
	Friend WithEvents Datos3 As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents CmdProductoP As FworkHgi.HgiBoton
	Friend WithEvents TxtCantidadProd As FworkHgi.HgiText
	Friend WithEvents LblCantidadProd As FworkHgi.HgiLabel
	Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
	Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
	Friend WithEvents SaldosPorBodegaToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
	Public WithEvents DgrDetalle As FworkHgi.HgiGrid
	Friend WithEvents ContextMenuStrip2 As System.Windows.Forms.ContextMenuStrip
	Friend WithEvents VerDocumentoToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
	Friend WithEvents TblLoteP As FworkHgi.HgiComboTabla
	Friend WithEvents LblAnulado As HgiLabel
	Friend WithEvents Datos1A As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents TblDependencia1 As HgiComboTabla
	Friend WithEvents TxtTransRef As HgiText
	Friend WithEvents DocRef1 As HgiText
	Friend WithEvents CboPedido As HgiCombo
	Friend WithEvents TblClase As HgiComboTabla
	Friend WithEvents DatVence As HgiFecha
	Friend WithEvents DatFecha As HgiFecha
	Friend WithEvents LblVence As HgiLabel
	Friend WithEvents LblFecha As HgiLabel
	Friend WithEvents LblPedido As HgiLabel
	Friend WithEvents LblDocRef As HgiLabel
	Friend WithEvents TblBodegaD As HgiComboTabla
	Friend WithEvents TblBodega As HgiComboTabla
	Friend WithEvents TblTercero As HgiComboTabla
	Friend WithEvents Observaciones As HgiMemoText
	Friend WithEvents HgiLabel15 As HgiLabel
	Friend WithEvents DgrResta As HgiGrid
	Friend WithEvents DgrSuma As HgiGrid
	Friend WithEvents BtnLiquidar As HgiBoton
	Friend WithEvents SplitPanelPrincipal As SplitContainer
	Public WithEvents PanelCostos As DevExpress.XtraEditors.PanelControl
	Friend WithEvents SplitCostos As SplitContainer
	Friend WithEvents HgiGrid2 As HgiGrid
	Public WithEvents PanelDetalle As DevExpress.XtraEditors.PanelControl
	Friend WithEvents HgiGrid4 As HgiGrid
	Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents HgiLabel2 As HgiLabel
	Friend WithEvents TxtTotal As HgiText
	Friend WithEvents LblValorPar4 As HgiLabel
	Friend WithEvents LblValorPar3 As HgiLabel
	Friend WithEvents LblCostoAgregado As HgiLabel
	Friend WithEvents LblValorPar1 As HgiLabel
	Friend WithEvents LblValorPar2 As HgiLabel
	Friend WithEvents LblSumaAlCosto As HgiLabel
	Friend WithEvents LblRestaAlCosto As HgiLabel
	Friend WithEvents SplitContainer1 As SplitContainer
	Friend WithEvents ContextMenuStrip3 As ContextMenuStrip
	Friend WithEvents VerDocumentoToolStripMenuItem1 As ToolStripMenuItem
End Class
