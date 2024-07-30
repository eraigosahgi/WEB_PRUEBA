<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAplicativos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAplicativos))
        Me.HgiGridAplicativos = New FworkHgi.HgiGrid()
        Me.RepositoryItemGridLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.RepositoryItemGridLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.Tercero = New FworkHgi.HgiComboTabla()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.HgiBtnGeneraLicencia = New FworkHgi.HgiBoton()
        Me.HgiBTnGeneraSerial = New FworkHgi.HgiBoton()
        Me.HgiTextPIN = New FworkHgi.HgiText()
        Me.LabelSerial = New DevExpress.XtraEditors.LabelControl()
        Me.RepositoryItemMemoExEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit()
        Me.Tab = New FworkHgi.HgiTab()
        Me.Estaciones = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGridEstaciones = New FworkHgi.HgiGrid()
        Me.RepositoryItemTextEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.Servidores = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGridServidores = New FworkHgi.HgiGrid()
        Me.RepositoryItemTextEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.BtnSincronizar = New FworkHgi.HgiBoton()
        Me.CboOpcion = New FworkHgi.HgiCombo()
        CType(Me.HgiGridAplicativos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemGridLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemGridLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.HgiTextPIN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemMemoExEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tab.SuspendLayout()
        Me.Estaciones.SuspendLayout()
        CType(Me.HgiGridEstaciones, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Servidores.SuspendLayout()
        CType(Me.HgiGridServidores, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboOpcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HgiGridAplicativos
        '
        Me.HgiGridAplicativos.Adicionar = True
        Me.HgiGridAplicativos.AutoGuardar = False
        Me.HgiGridAplicativos.CamposAnt = True
        Me.HgiGridAplicativos.Defecto = True
        Me.HgiGridAplicativos.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.HgiGridAplicativos.Location = New System.Drawing.Point(12, 75)
        Me.HgiGridAplicativos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGridAplicativos.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGridAplicativos.MuestraGrupo = False
        Me.HgiGridAplicativos.MuestraTitulo = False
        Me.HgiGridAplicativos.Name = "HgiGridAplicativos"
        Me.HgiGridAplicativos.P_Edicion = 1
        Me.HgiGridAplicativos.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemGridLookUpEdit1})
        Me.HgiGridAplicativos.Size = New System.Drawing.Size(817, 152)
        Me.HgiGridAplicativos.SoloLectura = False
        Me.HgiGridAplicativos.SoloLecturaW = False
        Me.HgiGridAplicativos.TabIndex = 1
        Me.HgiGridAplicativos.TeclaMaestro = False
        Me.HgiGridAplicativos.Titulo = Nothing
        Me.HgiGridAplicativos.ValidaCeros = True
        '
        'RepositoryItemGridLookUpEdit1
        '
        Me.RepositoryItemGridLookUpEdit1.AutoHeight = False
        Me.RepositoryItemGridLookUpEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemGridLookUpEdit1.Name = "RepositoryItemGridLookUpEdit1"
        Me.RepositoryItemGridLookUpEdit1.PopupView = Me.RepositoryItemGridLookUpEdit1View
        '
        'RepositoryItemGridLookUpEdit1View
        '
        Me.RepositoryItemGridLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.RepositoryItemGridLookUpEdit1View.Name = "RepositoryItemGridLookUpEdit1View"
        Me.RepositoryItemGridLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.RepositoryItemGridLookUpEdit1View.OptionsView.ShowGroupPanel = False
        '
        'LblTitulo
        '
        Me.LblTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo.Appearance.Options.UseFont = True
        Me.LblTitulo.Location = New System.Drawing.Point(393, 12)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(402, 19)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "REGISTRO DE LICENCIAS Y ESTACIONES HGINET"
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
        Me.Tercero.Location = New System.Drawing.Point(8, 49)
        Me.Tercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Tercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Tercero.Name = "Tercero"
        Me.Tercero.P_Edicion = 1
        Me.Tercero.P_STT = Nothing
        Me.Tercero.P_Tooltip = Nothing
        Me.Tercero.PReadOnly = False
        Me.Tercero.Size = New System.Drawing.Size(427, 20)
        Me.Tercero.TabIndex = 0
        Me.Tercero.Tabla = "TblTerceros"
        Me.Tercero.titulo = "Tercero"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.Controls.Add(Me.LblTitulo)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1073, 43)
        Me.Panel1.TabIndex = 3
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(12, 233)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(151, 16)
        Me.LabelControl1.TabIndex = 6
        Me.LabelControl1.Text = "Estaciones Registradas"
        '
        'HgiBtnGeneraLicencia
        '
        Me.HgiBtnGeneraLicencia.DeshabilitaM = True
        Me.HgiBtnGeneraLicencia.Location = New System.Drawing.Point(835, 49)
        Me.HgiBtnGeneraLicencia.Name = "HgiBtnGeneraLicencia"
        Me.HgiBtnGeneraLicencia.Oculta = False
        Me.HgiBtnGeneraLicencia.P_Edicion = 1
        Me.HgiBtnGeneraLicencia.Size = New System.Drawing.Size(131, 23)
        Me.HgiBtnGeneraLicencia.TabIndex = 8
        Me.HgiBtnGeneraLicencia.Text = "Generar Licencia >>"
        '
        'HgiBTnGeneraSerial
        '
        Me.HgiBTnGeneraSerial.DeshabilitaM = True
        Me.HgiBTnGeneraSerial.Location = New System.Drawing.Point(672, 248)
        Me.HgiBTnGeneraSerial.Name = "HgiBTnGeneraSerial"
        Me.HgiBTnGeneraSerial.Oculta = False
        Me.HgiBTnGeneraSerial.P_Edicion = 1
        Me.HgiBTnGeneraSerial.Size = New System.Drawing.Size(157, 26)
        Me.HgiBTnGeneraSerial.TabIndex = 9
        Me.HgiBTnGeneraSerial.Text = "Generar Serial Activación >>"
        '
        'HgiTextPIN
        '
        Me.HgiTextPIN.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextPIN.EnterMoveNextControl = True
        Me.HgiTextPIN.Location = New System.Drawing.Point(618, 322)
        Me.HgiTextPIN.Name = "HgiTextPIN"
        Me.HgiTextPIN.P_Defecto = CType(0, Byte)
        Me.HgiTextPIN.P_Edicion = 1
        Me.HgiTextPIN.P_HgiNavegar = Nothing
        Me.HgiTextPIN.P_Muestra = True
        Me.HgiTextPIN.P_Tabla = ""
        Me.HgiTextPIN.Properties.Appearance.BackColor = System.Drawing.Color.Blue
        Me.HgiTextPIN.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextPIN.Properties.Appearance.ForeColor = System.Drawing.Color.White
        Me.HgiTextPIN.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextPIN.Properties.Appearance.Options.UseFont = True
        Me.HgiTextPIN.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextPIN.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextPIN.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextPIN.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextPIN.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextPIN.Properties.ReadOnly = True
        Me.HgiTextPIN.Size = New System.Drawing.Size(233, 46)
        Me.HgiTextPIN.TabIndex = 10
        Me.HgiTextPIN.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.HgiTextPIN.Visible = False
        '
        'LabelSerial
        '
        Me.LabelSerial.Appearance.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelSerial.Appearance.ForeColor = System.Drawing.Color.Blue
        Me.LabelSerial.Appearance.Options.UseFont = True
        Me.LabelSerial.Appearance.Options.UseForeColor = True
        Me.LabelSerial.Location = New System.Drawing.Point(698, 277)
        Me.LabelSerial.Name = "LabelSerial"
        Me.LabelSerial.Size = New System.Drawing.Size(104, 39)
        Me.LabelSerial.TabIndex = 11
        Me.LabelSerial.Text = "SERIAL"
        Me.LabelSerial.Visible = False
        '
        'RepositoryItemMemoExEdit1
        '
        Me.RepositoryItemMemoExEdit1.AutoHeight = False
        Me.RepositoryItemMemoExEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemMemoExEdit1.Name = "RepositoryItemMemoExEdit1"
        '
        'Tab
        '
        Me.Tab.Location = New System.Drawing.Point(12, 255)
        Me.Tab.LookAndFeel.SkinName = "Black"
        Me.Tab.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedTabPage = Me.Estaciones
        Me.Tab.Size = New System.Drawing.Size(509, 263)
        Me.Tab.TabIndex = 81
        Me.Tab.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Estaciones, Me.Servidores})
        Me.Tab.TabStop = False
        '
        'Estaciones
        '
        Me.Estaciones.Controls.Add(Me.HgiGridEstaciones)
        Me.Estaciones.Name = "Estaciones"
        Me.Estaciones.Size = New System.Drawing.Size(503, 235)
        Me.Estaciones.Tag = -1
        Me.Estaciones.Text = "Estaciones"
        '
        'HgiGridEstaciones
        '
        Me.HgiGridEstaciones.Adicionar = True
        Me.HgiGridEstaciones.AutoGuardar = False
        Me.HgiGridEstaciones.CamposAnt = True
        Me.HgiGridEstaciones.Defecto = True
        Me.HgiGridEstaciones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGridEstaciones.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.HgiGridEstaciones.Location = New System.Drawing.Point(0, 0)
        Me.HgiGridEstaciones.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGridEstaciones.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGridEstaciones.MuestraGrupo = False
        Me.HgiGridEstaciones.MuestraTitulo = False
        Me.HgiGridEstaciones.Name = "HgiGridEstaciones"
        Me.HgiGridEstaciones.P_Edicion = 1
        Me.HgiGridEstaciones.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemTextEdit1})
        Me.HgiGridEstaciones.Size = New System.Drawing.Size(503, 235)
        Me.HgiGridEstaciones.SoloLectura = False
        Me.HgiGridEstaciones.SoloLecturaW = False
        Me.HgiGridEstaciones.TabIndex = 3
        Me.HgiGridEstaciones.TeclaMaestro = False
        Me.HgiGridEstaciones.Titulo = Nothing
        Me.HgiGridEstaciones.ValidaCeros = True
        '
        'RepositoryItemTextEdit1
        '
        Me.RepositoryItemTextEdit1.AutoHeight = False
        Me.RepositoryItemTextEdit1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.RepositoryItemTextEdit1.Name = "RepositoryItemTextEdit1"
        '
        'Servidores
        '
        Me.Servidores.Controls.Add(Me.HgiGridServidores)
        Me.Servidores.Name = "Servidores"
        Me.Servidores.PageEnabled = False
        Me.Servidores.Size = New System.Drawing.Size(503, 235)
        Me.Servidores.Tag = "2"
        Me.Servidores.Text = "Servidores"
        '
        'HgiGridServidores
        '
        Me.HgiGridServidores.Adicionar = True
        Me.HgiGridServidores.AutoGuardar = True
        Me.HgiGridServidores.CamposAnt = True
        Me.HgiGridServidores.Defecto = True
        Me.HgiGridServidores.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGridServidores.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.HgiGridServidores.Location = New System.Drawing.Point(0, 0)
        Me.HgiGridServidores.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGridServidores.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGridServidores.MuestraGrupo = False
        Me.HgiGridServidores.MuestraTitulo = False
        Me.HgiGridServidores.Name = "HgiGridServidores"
        Me.HgiGridServidores.P_Edicion = 1
        Me.HgiGridServidores.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemTextEdit2})
        Me.HgiGridServidores.Size = New System.Drawing.Size(503, 235)
        Me.HgiGridServidores.SoloLectura = False
        Me.HgiGridServidores.SoloLecturaW = False
        Me.HgiGridServidores.TabIndex = 4
        Me.HgiGridServidores.TeclaMaestro = False
        Me.HgiGridServidores.Titulo = Nothing
        Me.HgiGridServidores.ValidaCeros = True
        '
        'RepositoryItemTextEdit2
        '
        Me.RepositoryItemTextEdit2.AutoHeight = False
        Me.RepositoryItemTextEdit2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.RepositoryItemTextEdit2.Name = "RepositoryItemTextEdit2"
        '
        'BtnSincronizar
        '
        Me.BtnSincronizar.DeshabilitaM = True
        Me.BtnSincronizar.Location = New System.Drawing.Point(835, 92)
        Me.BtnSincronizar.Name = "BtnSincronizar"
        Me.BtnSincronizar.Oculta = False
        Me.BtnSincronizar.P_Edicion = 1
        Me.BtnSincronizar.Size = New System.Drawing.Size(131, 23)
        Me.BtnSincronizar.TabIndex = 82
        Me.BtnSincronizar.Text = "Sincronizar a Portal >>"
        '
        'CboOpcion
        '
        Me.CboOpcion.EditValue = ""
        Me.CboOpcion.EnterMoveNextControl = True
        Me.CboOpcion.Location = New System.Drawing.Point(835, 121)
        Me.CboOpcion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboOpcion.Name = "CboOpcion"
        Me.CboOpcion.P_Defecto = CType(0, Byte)
        Me.CboOpcion.P_Edicion = -1
        Me.CboOpcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboOpcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboOpcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboOpcion.Properties.Appearance.Options.UseBackColor = True
        Me.CboOpcion.Properties.Appearance.Options.UseFont = True
        Me.CboOpcion.Properties.Appearance.Options.UseForeColor = True
        Me.CboOpcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboOpcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboOpcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboOpcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboOpcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboOpcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboOpcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboOpcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboOpcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboOpcion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboOpcion.Properties.Items.AddRange(New Object() {""})
        Me.CboOpcion.Size = New System.Drawing.Size(131, 20)
        Me.CboOpcion.TabIndex = 83
        Me.CboOpcion.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'FrmAplicativos
        '
        Me.Appearance.BackColor = System.Drawing.Color.LightGray
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch
        Me.BackgroundImageStore = Global.FworkHgi.My.Resources.Resources.HGIcompañias
        Me.ClientSize = New System.Drawing.Size(1073, 539)
        Me.Controls.Add(Me.CboOpcion)
        Me.Controls.Add(Me.BtnSincronizar)
        Me.Controls.Add(Me.Tab)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.HgiGridAplicativos)
        Me.Controls.Add(Me.Tercero)
        Me.Controls.Add(Me.LabelSerial)
        Me.Controls.Add(Me.HgiTextPIN)
        Me.Controls.Add(Me.HgiBTnGeneraSerial)
        Me.Controls.Add(Me.HgiBtnGeneraLicencia)
        Me.Controls.Add(Me.Panel1)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAplicativos"
        Me.Text = "Registro de Aplicativos"
        CType(Me.HgiGridAplicativos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemGridLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemGridLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.HgiTextPIN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemMemoExEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tab.ResumeLayout(False)
        Me.Estaciones.ResumeLayout(False)
        CType(Me.HgiGridEstaciones, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Servidores.ResumeLayout(False)
        CType(Me.HgiGridServidores, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboOpcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Tercero As FworkHgi.HgiComboTabla
    Public WithEvents HgiGridAplicativos As FworkHgi.HgiGrid
    Public WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents HgiBtnGeneraLicencia As FworkHgi.HgiBoton
    Friend WithEvents HgiBTnGeneraSerial As FworkHgi.HgiBoton
    Friend WithEvents RepositoryItemGridLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents RepositoryItemGridLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
    Public WithEvents HgiTextPIN As FworkHgi.HgiText
    Public WithEvents LabelSerial As DevExpress.XtraEditors.LabelControl
    Friend WithEvents RepositoryItemMemoExEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Tab As HgiTab
    Friend WithEvents Estaciones As DevExpress.XtraTab.XtraTabPage
    Public WithEvents HgiGridEstaciones As HgiGrid
    Friend WithEvents RepositoryItemTextEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents Servidores As DevExpress.XtraTab.XtraTabPage
    Public WithEvents HgiGridServidores As HgiGrid
    Friend WithEvents RepositoryItemTextEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents BtnSincronizar As HgiBoton
    Public WithEvents CboOpcion As HgiCombo
End Class
