<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOrdenCompra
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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOrdenCompra))
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.VerDocumentoToolStripMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.PanelTitulo = New DevExpress.XtraEditors.PanelControl()
        Me.LbLTituloTransaccion = New FworkHgi.HgiLabel()
        Me.PanelDocumento = New DevExpress.XtraEditors.PanelControl()
        Me.CmdGenerar = New FworkHgi.HgiBoton()
        Me.ChkSeleccionar = New FworkHgi.HgiCheck()
        Me.TblTransacion = New FworkHgi.HgiComboTabla()
        Me.PanelDetalle = New DevExpress.XtraEditors.PanelControl()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckedComboBoxEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.DgrCuotas = New FworkHgi.HgiGrid()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDocumento.SuspendLayout()
        CType(Me.ChkSeleccionar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDetalle.SuspendLayout()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckedComboBoxEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrCuotas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerDocumentoToolStripMenu})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(157, 26)
        '
        'VerDocumentoToolStripMenu
        '
        Me.VerDocumentoToolStripMenu.Name = "VerDocumentoToolStripMenu"
        Me.VerDocumentoToolStripMenu.Size = New System.Drawing.Size(156, 22)
        Me.VerDocumentoToolStripMenu.Text = "Ver Documento"
        '
        'PanelTitulo
        '
        Me.PanelTitulo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelTitulo.Controls.Add(Me.LbLTituloTransaccion)
        Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Size = New System.Drawing.Size(1146, 38)
        Me.PanelTitulo.TabIndex = 27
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
        Me.PanelDocumento.Controls.Add(Me.CmdGenerar)
        Me.PanelDocumento.Controls.Add(Me.ChkSeleccionar)
        Me.PanelDocumento.Controls.Add(Me.TblTransacion)
        Me.PanelDocumento.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelDocumento.Location = New System.Drawing.Point(0, 38)
        Me.PanelDocumento.Name = "PanelDocumento"
        Me.PanelDocumento.Size = New System.Drawing.Size(1146, 39)
        Me.PanelDocumento.TabIndex = 28
        '
        'CmdGenerar
        '
        Me.CmdGenerar.DeshabilitaM = True
        Me.CmdGenerar.Location = New System.Drawing.Point(521, 8)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.P_Edicion = -1
        Me.CmdGenerar.Size = New System.Drawing.Size(123, 26)
        ToolTipItem1.Text = "Cambia de proceso los documentos."
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdGenerar.SuperTip = SuperToolTip1
        Me.CmdGenerar.TabIndex = 42
        Me.CmdGenerar.Text = "Pasar A Recepción"
        '
        'ChkSeleccionar
        '
        Me.ChkSeleccionar.DeshabilitaM = True
        Me.ChkSeleccionar.Location = New System.Drawing.Point(407, 13)
        Me.ChkSeleccionar.Name = "ChkSeleccionar"
        Me.ChkSeleccionar.P_Edicion = -1
        Me.ChkSeleccionar.Properties.AutoHeight = False
        Me.ChkSeleccionar.Properties.AutoWidth = True
        Me.ChkSeleccionar.Properties.Caption = "Marcar Todos"
        Me.ChkSeleccionar.Size = New System.Drawing.Size(87, 19)
        Me.ChkSeleccionar.TabIndex = 41
        '
        'TblTransacion
        '
        Me.TblTransacion._EsConsulta = False
        Me.TblTransacion._EsGrid = False
        Me.TblTransacion._EsPersonaliza = False
        Me.TblTransacion._EsTactil = False
        Me.TblTransacion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransacion.CampoClave1 = Nothing
        Me.TblTransacion.CampoDes = Nothing
        Me.TblTransacion.Location = New System.Drawing.Point(3, 8)
        Me.TblTransacion.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTransacion.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTransacion.Name = "TblTransacion"
        Me.TblTransacion.P_Edicion = -1
        Me.TblTransacion.P_STT = Nothing
        Me.TblTransacion.P_Tooltip = Nothing
        Me.TblTransacion.PReadOnly = False
        Me.TblTransacion.Size = New System.Drawing.Size(381, 24)
        Me.TblTransacion.TabIndex = 0
        Me.TblTransacion.Tabla = "TblTransacciones"
        Me.TblTransacion.titulo = "&Transacción"
        '
        'PanelDetalle
        '
        Me.PanelDetalle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelDetalle.Controls.Add(Me.DgrDetalle)
        Me.PanelDetalle.Controls.Add(Me.DgrCuotas)
        Me.PanelDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelDetalle.Location = New System.Drawing.Point(0, 77)
        Me.PanelDetalle.Name = "PanelDetalle"
        Me.PanelDetalle.Size = New System.Drawing.Size(1146, 443)
        Me.PanelDetalle.TabIndex = 32
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, -1)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckedComboBoxEdit1, Me.RepositoryItemCheckEdit1})
        Me.DgrDetalle.Size = New System.Drawing.Size(422, 238)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 53
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'RepositoryItemCheckedComboBoxEdit1
        '
        Me.RepositoryItemCheckedComboBoxEdit1.AutoHeight = False
        Me.RepositoryItemCheckedComboBoxEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemCheckedComboBoxEdit1.Name = "RepositoryItemCheckedComboBoxEdit1"
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'DgrCuotas
        '
        Me.DgrCuotas.Adicionar = True
        Me.DgrCuotas.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.DgrCuotas.AutoGuardar = False
        Me.DgrCuotas.CamposAnt = True
        Me.DgrCuotas.Defecto = True
        Me.DgrCuotas.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrCuotas.Location = New System.Drawing.Point(79, -243)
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
        'FrmOrdenCompra
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1146, 520)
        Me.Controls.Add(Me.PanelDetalle)
        Me.Controls.Add(Me.PanelDocumento)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOrdenCompra"
        Me.Text = "Orden de Compra"
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.PanelTitulo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(Me.PanelDocumento, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDocumento.ResumeLayout(False)
        Me.PanelDocumento.PerformLayout()
        CType(Me.ChkSeleccionar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDetalle.ResumeLayout(False)
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckedComboBoxEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrCuotas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents VerDocumentoToolStripMenu As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PanelTitulo As DevExpress.XtraEditors.PanelControl
    Friend WithEvents LbLTituloTransaccion As FworkHgi.HgiLabel
    Friend WithEvents PanelDocumento As DevExpress.XtraEditors.PanelControl
    Friend WithEvents TblTransacion As FworkHgi.HgiComboTabla
    Public WithEvents PanelDetalle As DevExpress.XtraEditors.PanelControl
    Public WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents DgrCuotas As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemCheckedComboBoxEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents ChkSeleccionar As FworkHgi.HgiCheck
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
End Class
