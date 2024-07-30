<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmGestionCaso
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
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGestionCaso))
        Dim SerializableAppearanceObject1 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject2 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject3 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject4 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject5 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject6 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject7 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject8 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.VerDocumentoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.Tiempo = New System.Windows.Forms.Timer(Me.components)
        Me.Tab = New FworkHgi.HgiTab()
        Me.General = New DevExpress.XtraTab.XtraTabPage()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.progressPanel = New System.Windows.Forms.Panel()
        Me.tbProgress = New DevExpress.XtraEditors.TrackBarControl()
        Me.lblPercentCompleteValue = New DevExpress.XtraEditors.LabelControl()
        Me.lblPercentComplete = New DevExpress.XtraEditors.LabelControl()
        Me.Referencia = New FworkHgi.HgiComboTabla()
        Me.TblCrmParametro4 = New FworkHgi.HgiComboTabla()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.DatFechaInicial = New FworkHgi.HgiFecha()
        Me.LblFecha4 = New FworkHgi.HgiLabel()
        Me.DatFecha4 = New FworkHgi.HgiFecha()
        Me.LblFecha3 = New FworkHgi.HgiLabel()
        Me.DatFecha3 = New FworkHgi.HgiFecha()
        Me.BtnCrearCaso = New DevExpress.XtraEditors.SimpleButton()
        Me.TblUsuarioAsignado = New FworkHgi.HgiComboTabla()
        Me.LblFecha2 = New FworkHgi.HgiLabel()
        Me.DatFecha2 = New FworkHgi.HgiFecha()
        Me.ChkSatisfecho = New FworkHgi.HgiCheck()
        Me.TxtAccion = New FworkHgi.HgiText()
        Me.ChkReqAccion1 = New FworkHgi.HgiCheck()
        Me.TblArea = New FworkHgi.HgiComboTabla()
        Me.TblVersion = New FworkHgi.HgiComboTabla()
        Me.LblFecha1 = New FworkHgi.HgiLabel()
        Me.DatFecha1 = New FworkHgi.HgiFecha()
        Me.TblTipoC = New FworkHgi.HgiComboTabla()
        Me.TblNivelC1 = New FworkHgi.HgiComboTabla()
        Me.TxtSintoma = New FworkHgi.HgiMemoText()
        Me.Solucion = New FworkHgi.HgiMemoText()
        Me.TblCausa = New FworkHgi.HgiComboTabla()
        Me.Diagnostico = New FworkHgi.HgiComboTabla()
        Me.TblEstadoC = New FworkHgi.HgiComboTabla()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TblEnviar = New FworkHgi.HgiComboTabla()
        Me.Detalle = New FworkHgi.HgiMemoText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.DgrDet = New FworkHgi.HgiGrid()
        Me.TblActividad = New FworkHgi.HgiComboTabla()
        Me.CmdActualizar = New DevExpress.XtraEditors.SimpleButton()
        Me.CmdNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.Documentos = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrDocumentosCasos = New FworkHgi.HgiGrid()
        Me.RepBoton = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.Casos = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrCasos = New FworkHgi.HgiGrid()
        Me.RepositoryItemButtonEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.LblNumCaso = New FworkHgi.HgiLabel()
        Me.PanelDocumento = New DevExpress.XtraEditors.PanelControl()
        Me.Tercero = New FworkHgi.HgiComboTabla()
        Me.TxtCaso = New FworkHgi.HgiText()
        Me.CboPerfil = New FworkHgi.HgiComboMultiple()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.TxtSolicita = New FworkHgi.HgiText()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.PanelDetalle = New DevExpress.XtraEditors.PanelControl()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tab.SuspendLayout()
        Me.General.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.progressPanel.SuspendLayout()
        CType(Me.tbProgress, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tbProgress.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaInicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha4.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha3.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha2.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSatisfecho.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtAccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkReqAccion1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha1.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSintoma.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Solucion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.Detalle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Documentos.SuspendLayout()
        CType(Me.DgrDocumentosCasos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepBoton, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Casos.SuspendLayout()
        CType(Me.DgrCasos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemButtonEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDocumento.SuspendLayout()
        CType(Me.TxtCaso.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboPerfil.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSolicita.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDetalle.SuspendLayout()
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
        'Tiempo
        '
        Me.Tiempo.Interval = 10000
        '
        'Tab
        '
        Me.Tab.Location = New System.Drawing.Point(3, 8)
        Me.Tab.LookAndFeel.SkinName = "Black"
        Me.Tab.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedTabPage = Me.General
        Me.Tab.Size = New System.Drawing.Size(1064, 451)
        Me.Tab.TabIndex = 0
        Me.Tab.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.General, Me.Documentos, Me.Casos})
        Me.Tab.TabStop = False
        '
        'General
        '
        Me.General.Controls.Add(Me.GroupBox2)
        Me.General.Controls.Add(Me.GroupBox1)
        Me.General.Controls.Add(Me.HgiLabel2)
        Me.General.Controls.Add(Me.HgiLabel3)
        Me.General.Name = "General"
        Me.General.Size = New System.Drawing.Size(1059, 425)
        Me.General.Tag = -1
        Me.General.Text = "General"
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox2.Controls.Add(Me.progressPanel)
        Me.GroupBox2.Controls.Add(Me.Referencia)
        Me.GroupBox2.Controls.Add(Me.TblCrmParametro4)
        Me.GroupBox2.Controls.Add(Me.HgiLabel4)
        Me.GroupBox2.Controls.Add(Me.DatFechaInicial)
        Me.GroupBox2.Controls.Add(Me.LblFecha4)
        Me.GroupBox2.Controls.Add(Me.DatFecha4)
        Me.GroupBox2.Controls.Add(Me.LblFecha3)
        Me.GroupBox2.Controls.Add(Me.DatFecha3)
        Me.GroupBox2.Controls.Add(Me.BtnCrearCaso)
        Me.GroupBox2.Controls.Add(Me.TblUsuarioAsignado)
        Me.GroupBox2.Controls.Add(Me.LblFecha2)
        Me.GroupBox2.Controls.Add(Me.DatFecha2)
        Me.GroupBox2.Controls.Add(Me.ChkSatisfecho)
        Me.GroupBox2.Controls.Add(Me.TxtAccion)
        Me.GroupBox2.Controls.Add(Me.ChkReqAccion1)
        Me.GroupBox2.Controls.Add(Me.TblArea)
        Me.GroupBox2.Controls.Add(Me.TblVersion)
        Me.GroupBox2.Controls.Add(Me.LblFecha1)
        Me.GroupBox2.Controls.Add(Me.DatFecha1)
        Me.GroupBox2.Controls.Add(Me.TblTipoC)
        Me.GroupBox2.Controls.Add(Me.TblNivelC1)
        Me.GroupBox2.Controls.Add(Me.TxtSintoma)
        Me.GroupBox2.Controls.Add(Me.Solucion)
        Me.GroupBox2.Controls.Add(Me.TblCausa)
        Me.GroupBox2.Controls.Add(Me.Diagnostico)
        Me.GroupBox2.Controls.Add(Me.TblEstadoC)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 22)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(578, 366)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        '
        'progressPanel
        '
        Me.progressPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.progressPanel.Controls.Add(Me.tbProgress)
        Me.progressPanel.Controls.Add(Me.lblPercentCompleteValue)
        Me.progressPanel.Controls.Add(Me.lblPercentComplete)
        Me.progressPanel.Location = New System.Drawing.Point(9, 327)
        Me.progressPanel.Name = "progressPanel"
        Me.progressPanel.Size = New System.Drawing.Size(530, 33)
        Me.progressPanel.TabIndex = 26
        Me.progressPanel.TabStop = True
        '
        'tbProgress
        '
        Me.tbProgress.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tbProgress.EditValue = Nothing
        Me.tbProgress.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.tbProgress.Location = New System.Drawing.Point(80, 2)
        Me.tbProgress.Margin = New System.Windows.Forms.Padding(0)
        Me.tbProgress.Name = "tbProgress"
        Me.tbProgress.Properties.AutoSize = False
        Me.tbProgress.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.tbProgress.Properties.Maximum = 100
        Me.tbProgress.Properties.ShowValueToolTip = True
        Me.tbProgress.Properties.TickFrequency = 10
        Me.tbProgress.Size = New System.Drawing.Size(421, 21)
        Me.tbProgress.TabIndex = 22
        '
        'lblPercentCompleteValue
        '
        Me.lblPercentCompleteValue.AccessibleName = "PercentCompleteValue"
        Me.lblPercentCompleteValue.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPercentCompleteValue.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.lblPercentCompleteValue.Appearance.Options.UseBackColor = True
        Me.lblPercentCompleteValue.Location = New System.Drawing.Point(512, 10)
        Me.lblPercentCompleteValue.Name = "lblPercentCompleteValue"
        Me.lblPercentCompleteValue.Size = New System.Drawing.Size(18, 13)
        Me.lblPercentCompleteValue.TabIndex = 23
        Me.lblPercentCompleteValue.Text = "100"
        '
        'lblPercentComplete
        '
        Me.lblPercentComplete.AccessibleName = "PercentComplete"
        Me.lblPercentComplete.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.lblPercentComplete.Appearance.Options.UseBackColor = True
        Me.lblPercentComplete.Location = New System.Drawing.Point(0, 10)
        Me.lblPercentComplete.Name = "lblPercentComplete"
        Me.lblPercentComplete.Size = New System.Drawing.Size(54, 13)
        Me.lblPercentComplete.TabIndex = 21
        Me.lblPercentComplete.Text = "% &Avance:"
        '
        'Referencia
        '
        Me.Referencia._EsConsulta = False
        Me.Referencia._EsGrid = False
        Me.Referencia._EsPersonaliza = False
        Me.Referencia._EsTactil = False
        Me.Referencia.BackColor = System.Drawing.Color.Transparent
        Me.Referencia.CampoClave1 = Nothing
        Me.Referencia.CampoDes = Nothing
        Me.Referencia.Location = New System.Drawing.Point(9, 212)
        Me.Referencia.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Referencia.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Referencia.Name = "Referencia"
        Me.Referencia.P_Edicion = 1
        Me.Referencia.P_STT = Nothing
        Me.Referencia.P_Tooltip = Nothing
        Me.Referencia.PReadOnly = False
        Me.Referencia.Size = New System.Drawing.Size(281, 20)
        Me.Referencia.TabIndex = 7
        Me.Referencia.Tabla = "TblReferenciasTercero"
        Me.Referencia.titulo = "Referencia"
        '
        'TblCrmParametro4
        '
        Me.TblCrmParametro4._EsConsulta = False
        Me.TblCrmParametro4._EsGrid = False
        Me.TblCrmParametro4._EsPersonaliza = False
        Me.TblCrmParametro4._EsTactil = False
        Me.TblCrmParametro4.BackColor = System.Drawing.Color.Transparent
        Me.TblCrmParametro4.CampoClave1 = Nothing
        Me.TblCrmParametro4.CampoDes = Nothing
        Me.TblCrmParametro4.Location = New System.Drawing.Point(9, 301)
        Me.TblCrmParametro4.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCrmParametro4.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCrmParametro4.Name = "TblCrmParametro4"
        Me.TblCrmParametro4.P_Edicion = 1
        Me.TblCrmParametro4.P_STT = Nothing
        Me.TblCrmParametro4.P_Tooltip = Nothing
        Me.TblCrmParametro4.PReadOnly = False
        Me.TblCrmParametro4.Size = New System.Drawing.Size(281, 20)
        Me.TblCrmParametro4.TabIndex = 11
        Me.TblCrmParametro4.Tabla = "TblCrmParametro4"
        Me.TblCrmParametro4.titulo = "Crm"
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(296, 105)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(57, 20)
        Me.HgiLabel4.TabIndex = 12
        Me.HgiLabel4.Text = "Fecha Inicio"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaInicial
        '
        Me.DatFechaInicial.EditValue = Nothing
        Me.DatFechaInicial.EnterMoveNextControl = True
        Me.DatFechaInicial.Location = New System.Drawing.Point(365, 105)
        Me.DatFechaInicial.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaInicial.Name = "DatFechaInicial"
        Me.DatFechaInicial.P_Defecto = CType(0, Byte)
        Me.DatFechaInicial.P_HgiNavegar = Nothing
        Me.DatFechaInicial.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFechaInicial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaInicial.Properties.Appearance.Options.UseFont = True
        Me.DatFechaInicial.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaInicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaInicial.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaInicial.Size = New System.Drawing.Size(116, 20)
        Me.DatFechaInicial.TabIndex = 13
        '
        'LblFecha4
        '
        Me.LblFecha4.Location = New System.Drawing.Point(296, 193)
        Me.LblFecha4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFecha4.Name = "LblFecha4"
        Me.LblFecha4.P_Defecto = CType(0, Byte)
        Me.LblFecha4.P_Edicion = 1
        Me.LblFecha4.Size = New System.Drawing.Size(38, 20)
        Me.LblFecha4.TabIndex = 20
        Me.LblFecha4.Text = "Fecha 4"
        Me.LblFecha4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha4
        '
        Me.DatFecha4.EditValue = Nothing
        Me.DatFecha4.EnterMoveNextControl = True
        Me.DatFecha4.Location = New System.Drawing.Point(365, 193)
        Me.DatFecha4.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha4.Name = "DatFecha4"
        Me.DatFecha4.P_Defecto = CType(0, Byte)
        Me.DatFecha4.P_HgiNavegar = Nothing
        Me.DatFecha4.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFecha4.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha4.Properties.Appearance.Options.UseFont = True
        Me.DatFecha4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha4.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha4.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha4.Size = New System.Drawing.Size(116, 20)
        Me.DatFecha4.TabIndex = 21
        '
        'LblFecha3
        '
        Me.LblFecha3.Location = New System.Drawing.Point(296, 171)
        Me.LblFecha3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFecha3.Name = "LblFecha3"
        Me.LblFecha3.P_Defecto = CType(0, Byte)
        Me.LblFecha3.P_Edicion = 1
        Me.LblFecha3.Size = New System.Drawing.Size(38, 20)
        Me.LblFecha3.TabIndex = 18
        Me.LblFecha3.Text = "Fecha 3"
        Me.LblFecha3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha3
        '
        Me.DatFecha3.EditValue = Nothing
        Me.DatFecha3.EnterMoveNextControl = True
        Me.DatFecha3.Location = New System.Drawing.Point(365, 171)
        Me.DatFecha3.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha3.Name = "DatFecha3"
        Me.DatFecha3.P_Defecto = CType(0, Byte)
        Me.DatFecha3.P_HgiNavegar = Nothing
        Me.DatFecha3.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFecha3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha3.Properties.Appearance.Options.UseFont = True
        Me.DatFecha3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha3.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha3.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha3.Size = New System.Drawing.Size(116, 20)
        Me.DatFecha3.TabIndex = 19
        '
        'BtnCrearCaso
        '
        Me.BtnCrearCaso.Location = New System.Drawing.Point(506, 169)
        Me.BtnCrearCaso.Name = "BtnCrearCaso"
        Me.BtnCrearCaso.Size = New System.Drawing.Size(73, 24)
        Me.BtnCrearCaso.TabIndex = 25
        Me.BtnCrearCaso.Text = "Crear Caso"
        '
        'TblUsuarioAsignado
        '
        Me.TblUsuarioAsignado._EsConsulta = False
        Me.TblUsuarioAsignado._EsGrid = False
        Me.TblUsuarioAsignado._EsPersonaliza = False
        Me.TblUsuarioAsignado._EsTactil = False
        Me.TblUsuarioAsignado.BackColor = System.Drawing.Color.Transparent
        Me.TblUsuarioAsignado.CampoClave1 = Nothing
        Me.TblUsuarioAsignado.CampoDes = Nothing
        Me.TblUsuarioAsignado.Location = New System.Drawing.Point(9, 234)
        Me.TblUsuarioAsignado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblUsuarioAsignado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblUsuarioAsignado.Name = "TblUsuarioAsignado"
        Me.TblUsuarioAsignado.P_Edicion = 1
        Me.TblUsuarioAsignado.P_STT = Nothing
        Me.TblUsuarioAsignado.P_Tooltip = Nothing
        Me.TblUsuarioAsignado.PReadOnly = False
        Me.TblUsuarioAsignado.Size = New System.Drawing.Size(281, 20)
        Me.TblUsuarioAsignado.TabIndex = 8
        Me.TblUsuarioAsignado.Tabla = "TblUsuarios"
        Me.TblUsuarioAsignado.titulo = "Asignado"
        '
        'LblFecha2
        '
        Me.LblFecha2.Location = New System.Drawing.Point(296, 149)
        Me.LblFecha2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFecha2.Name = "LblFecha2"
        Me.LblFecha2.P_Defecto = CType(0, Byte)
        Me.LblFecha2.P_Edicion = 1
        Me.LblFecha2.Size = New System.Drawing.Size(38, 20)
        Me.LblFecha2.TabIndex = 16
        Me.LblFecha2.Text = "Fecha 2"
        Me.LblFecha2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha2
        '
        Me.DatFecha2.EditValue = Nothing
        Me.DatFecha2.EnterMoveNextControl = True
        Me.DatFecha2.Location = New System.Drawing.Point(365, 149)
        Me.DatFecha2.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha2.Name = "DatFecha2"
        Me.DatFecha2.P_Defecto = CType(0, Byte)
        Me.DatFecha2.P_HgiNavegar = Nothing
        Me.DatFecha2.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFecha2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha2.Properties.Appearance.Options.UseFont = True
        Me.DatFecha2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha2.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha2.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha2.Size = New System.Drawing.Size(116, 20)
        Me.DatFecha2.TabIndex = 17
        '
        'ChkSatisfecho
        '
        Me.ChkSatisfecho.DeshabilitaM = True
        Me.ChkSatisfecho.Location = New System.Drawing.Point(433, 217)
        Me.ChkSatisfecho.Name = "ChkSatisfecho"
        Me.ChkSatisfecho.P_Edicion = 1
        Me.ChkSatisfecho.Properties.AutoHeight = False
        Me.ChkSatisfecho.Properties.AutoWidth = True
        Me.ChkSatisfecho.Properties.Caption = "Satisfacción"
        Me.ChkSatisfecho.Size = New System.Drawing.Size(79, 19)
        ToolTipItem1.Text = "Indica si el cliente está Satisfecho con la solución dada"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkSatisfecho.SuperTip = SuperToolTip1
        Me.ChkSatisfecho.TabIndex = 24
        '
        'TxtAccion
        '
        Me.TxtAccion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtAccion.EnterMoveNextControl = True
        Me.TxtAccion.Location = New System.Drawing.Point(371, 216)
        Me.TxtAccion.Name = "TxtAccion"
        Me.TxtAccion.P_Defecto = CType(0, Byte)
        Me.TxtAccion.P_Edicion = 1
        Me.TxtAccion.P_HgiNavegar = Nothing
        Me.TxtAccion.P_Muestra = False
        Me.TxtAccion.P_Tabla = ""
        Me.TxtAccion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtAccion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtAccion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtAccion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtAccion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAccion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtAccion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtAccion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtAccion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtAccion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtAccion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtAccion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtAccion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtAccion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtAccion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAccion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtAccion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAccion.Size = New System.Drawing.Size(56, 20)
        Me.TxtAccion.TabIndex = 23
        Me.TxtAccion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'ChkReqAccion1
        '
        Me.ChkReqAccion1.DeshabilitaM = True
        Me.ChkReqAccion1.Location = New System.Drawing.Point(296, 219)
        Me.ChkReqAccion1.Name = "ChkReqAccion1"
        Me.ChkReqAccion1.P_Edicion = 1
        Me.ChkReqAccion1.Properties.AutoHeight = False
        Me.ChkReqAccion1.Properties.AutoWidth = True
        Me.ChkReqAccion1.Properties.Caption = "Req Accion"
        Me.ChkReqAccion1.Size = New System.Drawing.Size(75, 19)
        ToolTipItem2.Text = "Indica si el Evento Requiere Accion Correctiva"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.ChkReqAccion1.SuperTip = SuperToolTip2
        Me.ChkReqAccion1.TabIndex = 22
        '
        'TblArea
        '
        Me.TblArea._EsConsulta = False
        Me.TblArea._EsGrid = False
        Me.TblArea._EsPersonaliza = False
        Me.TblArea._EsTactil = False
        Me.TblArea.BackColor = System.Drawing.Color.Transparent
        Me.TblArea.CampoClave1 = Nothing
        Me.TblArea.CampoDes = Nothing
        Me.TblArea.Location = New System.Drawing.Point(9, 257)
        Me.TblArea.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblArea.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblArea.Name = "TblArea"
        Me.TblArea.P_Edicion = 1
        Me.TblArea.P_STT = Nothing
        Me.TblArea.P_Tooltip = Nothing
        Me.TblArea.PReadOnly = False
        Me.TblArea.Size = New System.Drawing.Size(281, 20)
        Me.TblArea.TabIndex = 9
        Me.TblArea.Tabla = "TblAreas"
        Me.TblArea.titulo = "Area"
        '
        'TblVersion
        '
        Me.TblVersion._EsConsulta = False
        Me.TblVersion._EsGrid = False
        Me.TblVersion._EsPersonaliza = False
        Me.TblVersion._EsTactil = False
        Me.TblVersion.BackColor = System.Drawing.Color.Transparent
        Me.TblVersion.CampoClave1 = Nothing
        Me.TblVersion.CampoDes = Nothing
        Me.TblVersion.Location = New System.Drawing.Point(9, 279)
        Me.TblVersion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblVersion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblVersion.Name = "TblVersion"
        Me.TblVersion.P_Edicion = 1
        Me.TblVersion.P_STT = Nothing
        Me.TblVersion.P_Tooltip = Nothing
        Me.TblVersion.PReadOnly = False
        Me.TblVersion.Size = New System.Drawing.Size(281, 20)
        Me.TblVersion.TabIndex = 10
        Me.TblVersion.Tabla = "TblVersiones"
        Me.TblVersion.titulo = "Version"
        '
        'LblFecha1
        '
        Me.LblFecha1.Location = New System.Drawing.Point(296, 127)
        Me.LblFecha1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFecha1.Name = "LblFecha1"
        Me.LblFecha1.P_Defecto = CType(0, Byte)
        Me.LblFecha1.P_Edicion = 1
        Me.LblFecha1.Size = New System.Drawing.Size(38, 20)
        Me.LblFecha1.TabIndex = 14
        Me.LblFecha1.Text = "Fecha 1"
        Me.LblFecha1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha1
        '
        Me.DatFecha1.EditValue = Nothing
        Me.DatFecha1.EnterMoveNextControl = True
        Me.DatFecha1.Location = New System.Drawing.Point(365, 127)
        Me.DatFecha1.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha1.Name = "DatFecha1"
        Me.DatFecha1.P_Defecto = CType(0, Byte)
        Me.DatFecha1.P_HgiNavegar = Nothing
        Me.DatFecha1.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFecha1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha1.Properties.Appearance.Options.UseFont = True
        Me.DatFecha1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha1.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha1.Size = New System.Drawing.Size(116, 20)
        Me.DatFecha1.TabIndex = 15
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
        Me.TblTipoC.Location = New System.Drawing.Point(9, 146)
        Me.TblTipoC.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTipoC.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTipoC.Name = "TblTipoC"
        Me.TblTipoC.P_Edicion = 1
        Me.TblTipoC.P_STT = Nothing
        Me.TblTipoC.P_Tooltip = Nothing
        Me.TblTipoC.PReadOnly = False
        Me.TblTipoC.Size = New System.Drawing.Size(281, 20)
        Me.TblTipoC.TabIndex = 4
        Me.TblTipoC.Tabla = "TblTiposEvento"
        Me.TblTipoC.titulo = "Tipo"
        '
        'TblNivelC1
        '
        Me.TblNivelC1._EsConsulta = False
        Me.TblNivelC1._EsGrid = False
        Me.TblNivelC1._EsPersonaliza = False
        Me.TblNivelC1._EsTactil = False
        Me.TblNivelC1.BackColor = System.Drawing.Color.Transparent
        Me.TblNivelC1.CampoClave1 = Nothing
        Me.TblNivelC1.CampoDes = Nothing
        Me.TblNivelC1.Location = New System.Drawing.Point(9, 190)
        Me.TblNivelC1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblNivelC1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblNivelC1.Name = "TblNivelC1"
        Me.TblNivelC1.P_Edicion = 1
        Me.TblNivelC1.P_STT = Nothing
        Me.TblNivelC1.P_Tooltip = Nothing
        Me.TblNivelC1.PReadOnly = False
        Me.TblNivelC1.Size = New System.Drawing.Size(281, 20)
        Me.TblNivelC1.TabIndex = 6
        Me.TblNivelC1.Tabla = "TblNivelEvento"
        Me.TblNivelC1.titulo = "Nivel"
        '
        'TxtSintoma
        '
        Me.TxtSintoma.Location = New System.Drawing.Point(9, 8)
        Me.TxtSintoma.Name = "TxtSintoma"
        Me.TxtSintoma.P_Defecto = CType(0, Byte)
        Me.TxtSintoma.P_HgiNavegar = Nothing
        Me.TxtSintoma.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtSintoma.Properties.LinesCount = 6
        Me.TxtSintoma.Size = New System.Drawing.Size(281, 91)
        Me.TxtSintoma.TabIndex = 0
        '
        'Solucion
        '
        Me.Solucion.Location = New System.Drawing.Point(297, 7)
        Me.Solucion.Name = "Solucion"
        Me.Solucion.P_Defecto = CType(0, Byte)
        Me.Solucion.P_HgiNavegar = Nothing
        Me.Solucion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Solucion.Properties.LinesCount = 6
        Me.Solucion.Size = New System.Drawing.Size(281, 92)
        Me.Solucion.TabIndex = 1
        '
        'TblCausa
        '
        Me.TblCausa._EsConsulta = False
        Me.TblCausa._EsGrid = False
        Me.TblCausa._EsPersonaliza = False
        Me.TblCausa._EsTactil = False
        Me.TblCausa.BackColor = System.Drawing.Color.Transparent
        Me.TblCausa.CampoClave1 = Nothing
        Me.TblCausa.CampoDes = Nothing
        Me.TblCausa.Location = New System.Drawing.Point(9, 123)
        Me.TblCausa.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCausa.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCausa.Name = "TblCausa"
        Me.TblCausa.P_Edicion = 1
        Me.TblCausa.P_STT = Nothing
        Me.TblCausa.P_Tooltip = Nothing
        Me.TblCausa.PReadOnly = False
        Me.TblCausa.Size = New System.Drawing.Size(281, 20)
        Me.TblCausa.TabIndex = 3
        Me.TblCausa.Tabla = "TblCausasCaso"
        Me.TblCausa.titulo = "Causa"
        '
        'Diagnostico
        '
        Me.Diagnostico._EsConsulta = False
        Me.Diagnostico._EsGrid = False
        Me.Diagnostico._EsPersonaliza = False
        Me.Diagnostico._EsTactil = False
        Me.Diagnostico.BackColor = System.Drawing.Color.Transparent
        Me.Diagnostico.CampoClave1 = Nothing
        Me.Diagnostico.CampoDes = Nothing
        Me.Diagnostico.Location = New System.Drawing.Point(9, 101)
        Me.Diagnostico.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Diagnostico.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Diagnostico.Name = "Diagnostico"
        Me.Diagnostico.P_Edicion = 1
        Me.Diagnostico.P_STT = Nothing
        Me.Diagnostico.P_Tooltip = Nothing
        Me.Diagnostico.PReadOnly = False
        Me.Diagnostico.Size = New System.Drawing.Size(281, 20)
        Me.Diagnostico.TabIndex = 2
        Me.Diagnostico.Tabla = "TblDiagnosticosCaso"
        Me.Diagnostico.titulo = "Diagnostico"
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
        Me.TblEstadoC.Location = New System.Drawing.Point(9, 168)
        Me.TblEstadoC.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEstadoC.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEstadoC.Name = "TblEstadoC"
        Me.TblEstadoC.P_Edicion = 1
        Me.TblEstadoC.P_STT = Nothing
        Me.TblEstadoC.P_Tooltip = Nothing
        Me.TblEstadoC.PReadOnly = False
        Me.TblEstadoC.Size = New System.Drawing.Size(281, 20)
        Me.TblEstadoC.TabIndex = 5
        Me.TblEstadoC.Tabla = "TblEstado"
        Me.TblEstadoC.titulo = "Estado"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox1.Controls.Add(Me.TblEnviar)
        Me.GroupBox1.Controls.Add(Me.Detalle)
        Me.GroupBox1.Controls.Add(Me.HgiLabel1)
        Me.GroupBox1.Controls.Add(Me.DgrDet)
        Me.GroupBox1.Controls.Add(Me.TblActividad)
        Me.GroupBox1.Controls.Add(Me.CmdActualizar)
        Me.GroupBox1.Controls.Add(Me.CmdNuevo)
        Me.GroupBox1.Location = New System.Drawing.Point(584, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(470, 348)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Actividades"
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
        Me.TblEnviar.Location = New System.Drawing.Point(8, 314)
        Me.TblEnviar.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEnviar.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEnviar.Name = "TblEnviar"
        Me.TblEnviar.P_Edicion = 1
        Me.TblEnviar.P_STT = Nothing
        Me.TblEnviar.P_Tooltip = Nothing
        Me.TblEnviar.PReadOnly = False
        Me.TblEnviar.Size = New System.Drawing.Size(456, 20)
        Me.TblEnviar.TabIndex = 200
        Me.TblEnviar.Tabla = "TblUsuarios"
        Me.TblEnviar.titulo = "Enviar/Mail"
        '
        'Detalle
        '
        Me.Detalle.Location = New System.Drawing.Point(80, 193)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.P_Defecto = CType(0, Byte)
        Me.Detalle.P_HgiNavegar = Nothing
        Me.Detalle.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Detalle.Properties.LinesCount = 6
        Me.Detalle.Size = New System.Drawing.Size(384, 115)
        Me.Detalle.TabIndex = 4
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(41, 196)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel1.TabIndex = 3
        Me.HgiLabel1.Text = "Detalle"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrDet
        '
        Me.DgrDet.Adicionar = True
        Me.DgrDet.AutoGuardar = False
        Me.DgrDet.CamposAnt = True
        Me.DgrDet.Defecto = True
        Me.DgrDet.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDet.Location = New System.Drawing.Point(4, 15)
        Me.DgrDet.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDet.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDet.MuestraGrupo = False
        Me.DgrDet.MuestraTitulo = False
        Me.DgrDet.Name = "DgrDet"
        Me.DgrDet.P_Edicion = 1
        Me.DgrDet.Size = New System.Drawing.Size(448, 148)
        Me.DgrDet.SoloLectura = True
        Me.DgrDet.SoloLecturaW = False
        Me.DgrDet.TabIndex = 1
        Me.DgrDet.TeclaMaestro = False
        Me.DgrDet.Titulo = Nothing
        Me.DgrDet.ValidaCeros = True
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
        Me.TblActividad.Location = New System.Drawing.Point(9, 169)
        Me.TblActividad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblActividad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblActividad.Name = "TblActividad"
        Me.TblActividad.P_Edicion = 1
        Me.TblActividad.P_STT = Nothing
        Me.TblActividad.P_Tooltip = Nothing
        Me.TblActividad.PReadOnly = False
        Me.TblActividad.Size = New System.Drawing.Size(456, 20)
        Me.TblActividad.TabIndex = 2
        Me.TblActividad.Tabla = "TblActividadesCaso"
        Me.TblActividad.titulo = "Actividad"
        '
        'CmdActualizar
        '
        Me.CmdActualizar.Location = New System.Drawing.Point(0, 270)
        Me.CmdActualizar.Name = "CmdActualizar"
        Me.CmdActualizar.Size = New System.Drawing.Size(74, 41)
        Me.CmdActualizar.TabIndex = 6
        Me.CmdActualizar.Text = "Finalizar/" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Actualizar"
        '
        'CmdNuevo
        '
        Me.CmdNuevo.Location = New System.Drawing.Point(6, 221)
        Me.CmdNuevo.Name = "CmdNuevo"
        Me.CmdNuevo.Size = New System.Drawing.Size(62, 38)
        Me.CmdNuevo.TabIndex = 5
        Me.CmdNuevo.Tag = ""
        Me.CmdNuevo.Text = "Inicio"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(300, 5)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(39, 20)
        Me.HgiLabel2.TabIndex = 2
        Me.HgiLabel2.Text = "Solucion"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(36, 5)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(38, 20)
        Me.HgiLabel3.TabIndex = 0
        Me.HgiLabel3.Text = "Sintoma"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Documentos
        '
        Me.Documentos.Controls.Add(Me.DgrDocumentosCasos)
        Me.Documentos.Name = "Documentos"
        Me.Documentos.PageEnabled = False
        Me.Documentos.Size = New System.Drawing.Size(1059, 425)
        Me.Documentos.Tag = "2"
        Me.Documentos.Text = "Archivos"
        '
        'DgrDocumentosCasos
        '
        Me.DgrDocumentosCasos.Adicionar = True
        Me.DgrDocumentosCasos.AutoGuardar = False
        Me.DgrDocumentosCasos.CamposAnt = True
        Me.DgrDocumentosCasos.Defecto = True
        Me.DgrDocumentosCasos.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDocumentosCasos.Location = New System.Drawing.Point(8, 3)
        Me.DgrDocumentosCasos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDocumentosCasos.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDocumentosCasos.MuestraGrupo = False
        Me.DgrDocumentosCasos.MuestraTitulo = False
        Me.DgrDocumentosCasos.Name = "DgrDocumentosCasos"
        Me.DgrDocumentosCasos.P_Edicion = 1
        Me.DgrDocumentosCasos.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepBoton})
        Me.DgrDocumentosCasos.Size = New System.Drawing.Size(652, 320)
        Me.DgrDocumentosCasos.SoloLectura = False
        Me.DgrDocumentosCasos.SoloLecturaW = False
        Me.DgrDocumentosCasos.TabIndex = 2
        Me.DgrDocumentosCasos.TeclaMaestro = False
        Me.DgrDocumentosCasos.Titulo = Nothing
        Me.DgrDocumentosCasos.ValidaCeros = True
        '
        'RepBoton
        '
        Me.RepBoton.AutoHeight = False
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        Me.RepBoton.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, True, True, True, EditorButtonImageOptions1, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject1, SerializableAppearanceObject2, SerializableAppearanceObject3, SerializableAppearanceObject4, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.RepBoton.Name = "RepBoton"
        '
        'Casos
        '
        Me.Casos.Controls.Add(Me.DgrCasos)
        Me.Casos.Name = "Casos"
        Me.Casos.PageEnabled = False
        Me.Casos.Size = New System.Drawing.Size(1059, 425)
        Me.Casos.Tag = "2"
        Me.Casos.Text = "Casos"
        '
        'DgrCasos
        '
        Me.DgrCasos.Adicionar = True
        Me.DgrCasos.AutoGuardar = False
        Me.DgrCasos.CamposAnt = True
        Me.DgrCasos.Defecto = True
        Me.DgrCasos.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrCasos.Location = New System.Drawing.Point(3, 3)
        Me.DgrCasos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrCasos.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrCasos.MuestraGrupo = False
        Me.DgrCasos.MuestraTitulo = False
        Me.DgrCasos.Name = "DgrCasos"
        Me.DgrCasos.P_Edicion = 1
        Me.DgrCasos.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemButtonEdit1})
        Me.DgrCasos.Size = New System.Drawing.Size(652, 320)
        Me.DgrCasos.SoloLectura = False
        Me.DgrCasos.SoloLecturaW = False
        Me.DgrCasos.TabIndex = 3
        Me.DgrCasos.TeclaMaestro = False
        Me.DgrCasos.Titulo = Nothing
        Me.DgrCasos.ValidaCeros = True
        '
        'RepositoryItemButtonEdit1
        '
        Me.RepositoryItemButtonEdit1.AutoHeight = False
        EditorButtonImageOptions2.Image = CType(resources.GetObject("EditorButtonImageOptions2.Image"), System.Drawing.Image)
        Me.RepositoryItemButtonEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, True, True, True, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject5, SerializableAppearanceObject6, SerializableAppearanceObject7, SerializableAppearanceObject8, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.RepositoryItemButtonEdit1.Name = "RepositoryItemButtonEdit1"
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
        Me.LblNumCaso.Location = New System.Drawing.Point(13, -5)
        Me.LblNumCaso.Margin = New System.Windows.Forms.Padding(0)
        Me.LblNumCaso.MaximumSize = New System.Drawing.Size(0, 80)
        Me.LblNumCaso.MinimumSize = New System.Drawing.Size(0, 38)
        Me.LblNumCaso.Name = "LblNumCaso"
        Me.LblNumCaso.P_Defecto = CType(0, Byte)
        Me.LblNumCaso.P_Edicion = 1
        Me.LblNumCaso.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.LblNumCaso.Size = New System.Drawing.Size(129, 38)
        Me.LblNumCaso.TabIndex = 0
        Me.LblNumCaso.Text = "Caso Número: "
        Me.LblNumCaso.TextAlign = System.Drawing.ContentAlignment.BottomLeft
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
        Me.PanelDocumento.Controls.Add(Me.Tercero)
        Me.PanelDocumento.Controls.Add(Me.TxtCaso)
        Me.PanelDocumento.Controls.Add(Me.LblNumCaso)
        Me.PanelDocumento.Controls.Add(Me.CboPerfil)
        Me.PanelDocumento.Controls.Add(Me.HgiLabel7)
        Me.PanelDocumento.Controls.Add(Me.TxtSolicita)
        Me.PanelDocumento.Controls.Add(Me.HgiLabel6)
        Me.PanelDocumento.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelDocumento.Location = New System.Drawing.Point(0, 0)
        Me.PanelDocumento.Name = "PanelDocumento"
        Me.PanelDocumento.Size = New System.Drawing.Size(1070, 76)
        Me.PanelDocumento.TabIndex = 0
        '
        'Tercero
        '
        Me.Tercero._EsConsulta = False
        Me.Tercero._EsGrid = False
        Me.Tercero._EsPersonaliza = False
        Me.Tercero._EsTactil = False
        Me.Tercero.BackColor = System.Drawing.Color.Transparent
        Me.Tercero.CampoClave1 = Nothing
        Me.Tercero.CampoDes = Nothing
        Me.Tercero.Location = New System.Drawing.Point(540, 4)
        Me.Tercero.MaximumSize = New System.Drawing.Size(500, 24)
        Me.Tercero.MinimumSize = New System.Drawing.Size(334, 20)
        Me.Tercero.Name = "Tercero"
        Me.Tercero.P_Edicion = -1
        Me.Tercero.P_STT = Nothing
        Me.Tercero.P_Tooltip = Nothing
        Me.Tercero.PReadOnly = False
        Me.Tercero.Size = New System.Drawing.Size(408, 22)
        Me.Tercero.TabIndex = 1
        Me.Tercero.Tabla = "TblTerceros"
        Me.Tercero.titulo = "&Tercero"
        '
        'TxtCaso
        '
        Me.TxtCaso.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtCaso.EnterMoveNextControl = True
        Me.TxtCaso.Location = New System.Drawing.Point(145, 3)
        Me.TxtCaso.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtCaso.Name = "TxtCaso"
        Me.TxtCaso.P_Defecto = CType(0, Byte)
        Me.TxtCaso.P_Edicion = -1
        Me.TxtCaso.P_HgiNavegar = Nothing
        Me.TxtCaso.P_Muestra = False
        Me.TxtCaso.P_Tabla = Nothing
        Me.TxtCaso.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtCaso.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCaso.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCaso.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCaso.Properties.Appearance.Options.UseFont = True
        Me.TxtCaso.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCaso.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCaso.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCaso.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtCaso.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtCaso.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtCaso.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtCaso.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.TxtCaso.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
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
        Me.TxtCaso.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtCaso.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtCaso.Size = New System.Drawing.Size(170, 40)
        Me.TxtCaso.TabIndex = 6
        Me.TxtCaso.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'CboPerfil
        '
        Me.CboPerfil.EnterMoveNextControl = True
        Me.CboPerfil.Location = New System.Drawing.Point(615, 48)
        Me.CboPerfil.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboPerfil.Name = "CboPerfil"
        Me.CboPerfil.P_Defecto = CType(0, Byte)
        Me.CboPerfil.P_Edicion = 1
        Me.CboPerfil.P_HgiNavegar = Nothing
        Me.CboPerfil.P_OcultarColumna0 = False
        Me.CboPerfil.P_OcultarColumna2 = True
        Me.CboPerfil.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboPerfil.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPerfil.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboPerfil.Properties.Appearance.Options.UseBackColor = True
        Me.CboPerfil.Properties.Appearance.Options.UseFont = True
        Me.CboPerfil.Properties.Appearance.Options.UseForeColor = True
        Me.CboPerfil.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboPerfil.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboPerfil.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboPerfil.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboPerfil.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboPerfil.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboPerfil.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboPerfil.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboPerfil.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboPerfil.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboPerfil.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboPerfil.Properties.DropDownRows = 2
        Me.CboPerfil.Size = New System.Drawing.Size(192, 20)
        Me.CboPerfil.TabIndex = 5
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(540, 25)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = 1
        Me.HgiLabel7.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel7.TabIndex = 2
        Me.HgiLabel7.Text = "Solicita"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtSolicita
        '
        Me.TxtSolicita.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtSolicita.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TxtSolicita.EnterMoveNextControl = True
        Me.TxtSolicita.Location = New System.Drawing.Point(614, 25)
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
        Me.TxtSolicita.Size = New System.Drawing.Size(334, 20)
        Me.TxtSolicita.TabIndex = 3
        Me.TxtSolicita.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Location = New System.Drawing.Point(540, 47)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(35, 20)
        Me.HgiLabel6.TabIndex = 4
        Me.HgiLabel6.Text = "Perfiles"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PanelDetalle
        '
        Me.PanelDetalle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelDetalle.Controls.Add(Me.Tab)
        Me.PanelDetalle.Location = New System.Drawing.Point(0, 74)
        Me.PanelDetalle.Name = "PanelDetalle"
        Me.PanelDetalle.Size = New System.Drawing.Size(1070, 459)
        Me.PanelDetalle.TabIndex = 1
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'FrmGestionCaso
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1070, 530)
        Me.Controls.Add(Me.PanelDetalle)
        Me.Controls.Add(Me.PanelDocumento)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmGestionCaso"
        Me.Text = "Gestion de Casos"
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tab.ResumeLayout(False)
        Me.General.ResumeLayout(False)
        Me.General.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.progressPanel.ResumeLayout(False)
        Me.progressPanel.PerformLayout()
        CType(Me.tbProgress.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tbProgress, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaInicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha4.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha3.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha2.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSatisfecho.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtAccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkReqAccion1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha1.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSintoma.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Solucion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.Detalle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Documentos.ResumeLayout(False)
        CType(Me.DgrDocumentosCasos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepBoton, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Casos.ResumeLayout(False)
        CType(Me.DgrCasos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemButtonEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDocumento.ResumeLayout(False)
        Me.PanelDocumento.PerformLayout()
        CType(Me.TxtCaso.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboPerfil.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSolicita.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDetalle.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents VerDocumentoToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Friend WithEvents Tiempo As Timer
    Friend WithEvents Tab As FworkHgi.HgiTab
    Friend WithEvents General As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents LblNumCaso As FworkHgi.HgiLabel
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents DatFechaInicial As FworkHgi.HgiFecha
    Friend WithEvents LblFecha4 As FworkHgi.HgiLabel
    Friend WithEvents DatFecha4 As FworkHgi.HgiFecha
    Friend WithEvents LblFecha3 As FworkHgi.HgiLabel
    Friend WithEvents DatFecha3 As FworkHgi.HgiFecha
    Friend WithEvents BtnCrearCaso As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TblUsuarioAsignado As FworkHgi.HgiComboTabla
    Friend WithEvents LblFecha2 As FworkHgi.HgiLabel
    Friend WithEvents DatFecha2 As FworkHgi.HgiFecha
    Friend WithEvents ChkSatisfecho As FworkHgi.HgiCheck
    Friend WithEvents TxtAccion As FworkHgi.HgiText
    Friend WithEvents ChkReqAccion1 As FworkHgi.HgiCheck
    Friend WithEvents TblArea As FworkHgi.HgiComboTabla
    Friend WithEvents TblVersion As FworkHgi.HgiComboTabla
    Friend WithEvents LblFecha1 As FworkHgi.HgiLabel
    Friend WithEvents DatFecha1 As FworkHgi.HgiFecha
    Friend WithEvents TblTipoC As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TblNivelC1 As FworkHgi.HgiComboTabla
    Friend WithEvents TxtSintoma As FworkHgi.HgiMemoText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents Solucion As FworkHgi.HgiMemoText
    Friend WithEvents TblCausa As FworkHgi.HgiComboTabla
    Friend WithEvents Diagnostico As FworkHgi.HgiComboTabla
    Friend WithEvents TblEstadoC As FworkHgi.HgiComboTabla
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TblEnviar As FworkHgi.HgiComboTabla
    Friend WithEvents Detalle As FworkHgi.HgiMemoText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents DgrDet As FworkHgi.HgiGrid
    Friend WithEvents TblActividad As FworkHgi.HgiComboTabla
    Friend WithEvents CmdActualizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents CmdNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Documentos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents Casos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents PanelDocumento As DevExpress.XtraEditors.PanelControl
    Friend WithEvents CboPerfil As FworkHgi.HgiComboMultiple
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents TxtSolicita As FworkHgi.HgiText
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Public WithEvents PanelDetalle As DevExpress.XtraEditors.PanelControl
    Friend WithEvents TblCrmParametro4 As FworkHgi.HgiComboTabla
    Friend WithEvents Referencia As FworkHgi.HgiComboTabla
    Friend WithEvents DgrDocumentosCasos As FworkHgi.HgiGrid
    Friend WithEvents RepBoton As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Protected WithEvents progressPanel As Panel
    Friend WithEvents tbProgress As DevExpress.XtraEditors.TrackBarControl
    Protected WithEvents lblPercentCompleteValue As DevExpress.XtraEditors.LabelControl
    Protected WithEvents lblPercentComplete As DevExpress.XtraEditors.LabelControl
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents DgrCasos As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemButtonEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents TxtCaso As FworkHgi.HgiText
    Friend WithEvents Tercero As FworkHgi.HgiComboTabla
End Class
