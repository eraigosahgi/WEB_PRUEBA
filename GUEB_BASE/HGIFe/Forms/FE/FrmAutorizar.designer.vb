<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAutorizar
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAutorizar))
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
		Me.VerDocumentoToolStripMenu = New System.Windows.Forms.ToolStripMenuItem()
		Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
		Me.Tab = New FworkHgi.HgiTab()
		Me.TabGestion = New DevExpress.XtraTab.XtraTabPage()
		Me.PanelInfTributaria = New Dna2.Forms.AlphaGradientPanel()
		Me.SidePanel1 = New DevExpress.XtraEditors.SidePanel()
		Me.BtnSolicitarAprobacion = New FworkHgi.HgiBoton()
		Me.BtnMArcarProcesado = New FworkHgi.HgiBoton()
		Me.BtnAprobar = New FworkHgi.HgiBoton()
		Me.CmdConsulta = New FworkHgi.HgiBoton()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.CboTipoDoc1 = New FworkHgi.HgiComboMultiple()
		Me.DgrGestion = New FworkHgi.HgiGrid()
		Me.RepositoryItemCheckEdit7 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
		Me.RepositoryItemCheckEdit8 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
		Me.RepositoryItemCheckEdit9 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
		Me.ChkSeleccionarConsultados = New FworkHgi.HgiCheck()
		Me.PanelTitulo.SuspendLayout
		Me.ContextMenuStrip1.SuspendLayout
		Me.AlphaGradientPanel1.SuspendLayout
		CType(Me.Tab,System.ComponentModel.ISupportInitialize).BeginInit
		Me.Tab.SuspendLayout
		Me.TabGestion.SuspendLayout
		Me.PanelInfTributaria.SuspendLayout
		Me.SidePanel1.SuspendLayout
		CType(Me.CboTipoDoc1.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DgrGestion,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemCheckEdit7,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemCheckEdit8,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RepositoryItemCheckEdit9,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkSeleccionarConsultados.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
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
		Me.PanelTitulo.Border = true
		Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelTitulo.Controls.Add(Me.LblTitulo)
		Me.PanelTitulo.CornerRadius = 20
		Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelTitulo.Gradient = true
		Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelTitulo.GradientOffset = 1!
		Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelTitulo.Grayscale = false
		Me.PanelTitulo.Image = Nothing
		Me.PanelTitulo.ImageAlpha = 75
		Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 6)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = true
		Me.PanelTitulo.Size = New System.Drawing.Size(832, 35)
		Me.PanelTitulo.TabIndex = 0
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
		'AlphaGradientPanel1
		'
		Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
		Me.AlphaGradientPanel1.Border = true
		Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.AlphaGradientPanel1.Controls.Add(Me.Tab)
		Me.AlphaGradientPanel1.CornerRadius = 20
		Me.AlphaGradientPanel1.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.AlphaGradientPanel1.Gradient = true
		Me.AlphaGradientPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.AlphaGradientPanel1.GradientOffset = 1!
		Me.AlphaGradientPanel1.GradientSize = New System.Drawing.Size(0, 0)
		Me.AlphaGradientPanel1.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.AlphaGradientPanel1.Grayscale = false
		Me.AlphaGradientPanel1.Image = Nothing
		Me.AlphaGradientPanel1.ImageAlpha = 75
		Me.AlphaGradientPanel1.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.AlphaGradientPanel1.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.AlphaGradientPanel1.ImageSize = New System.Drawing.Size(48, 48)
		Me.AlphaGradientPanel1.Location = New System.Drawing.Point(4, 47)
		Me.AlphaGradientPanel1.Name = "AlphaGradientPanel1"
		Me.AlphaGradientPanel1.Rounded = true
		Me.AlphaGradientPanel1.Size = New System.Drawing.Size(855, 483)
		Me.AlphaGradientPanel1.TabIndex = 30
		'
		'Tab
		'
		Me.Tab.Location = New System.Drawing.Point(2, 7)
		Me.Tab.LookAndFeel.UseDefaultLookAndFeel = false
		Me.Tab.Name = "Tab"
		Me.Tab.SelectedTabPage = Me.TabGestion
		Me.Tab.Size = New System.Drawing.Size(850, 473)
		Me.Tab.TabIndex = 30
		Me.Tab.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.TabGestion})
		Me.Tab.TabStop = false
		'
		'TabGestion
		'
		Me.TabGestion.Controls.Add(Me.PanelInfTributaria)
		Me.TabGestion.Name = "TabGestion"
		Me.TabGestion.Size = New System.Drawing.Size(844, 445)
		Me.TabGestion.Tag = -1
		Me.TabGestion.Text = "Gestionar"
		'
		'PanelInfTributaria
		'
		Me.PanelInfTributaria.BackColor = System.Drawing.Color.Transparent
		Me.PanelInfTributaria.Border = true
		Me.PanelInfTributaria.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelInfTributaria.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelInfTributaria.Controls.Add(Me.ChkSeleccionarConsultados)
		Me.PanelInfTributaria.Controls.Add(Me.SidePanel1)
		Me.PanelInfTributaria.Controls.Add(Me.HgiLabel2)
		Me.PanelInfTributaria.Controls.Add(Me.CboTipoDoc1)
		Me.PanelInfTributaria.Controls.Add(Me.DgrGestion)
		Me.PanelInfTributaria.CornerRadius = 20
		Me.PanelInfTributaria.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelInfTributaria.Dock = System.Windows.Forms.DockStyle.Fill
		Me.PanelInfTributaria.Gradient = true
		Me.PanelInfTributaria.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelInfTributaria.GradientOffset = 1!
		Me.PanelInfTributaria.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelInfTributaria.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelInfTributaria.Grayscale = false
		Me.PanelInfTributaria.Image = Nothing
		Me.PanelInfTributaria.ImageAlpha = 75
		Me.PanelInfTributaria.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelInfTributaria.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelInfTributaria.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelInfTributaria.Location = New System.Drawing.Point(0, 0)
		Me.PanelInfTributaria.Name = "PanelInfTributaria"
		Me.PanelInfTributaria.Rounded = true
		Me.PanelInfTributaria.Size = New System.Drawing.Size(844, 445)
		Me.PanelInfTributaria.TabIndex = 0
		'
		'SidePanel1
		'
		Me.SidePanel1.BorderThickness = 4
		Me.SidePanel1.Controls.Add(Me.BtnSolicitarAprobacion)
		Me.SidePanel1.Controls.Add(Me.BtnMArcarProcesado)
		Me.SidePanel1.Controls.Add(Me.BtnAprobar)
		Me.SidePanel1.Controls.Add(Me.CmdConsulta)
		Me.SidePanel1.Dock = System.Windows.Forms.DockStyle.Right
		Me.SidePanel1.Location = New System.Drawing.Point(760, 0)
		Me.SidePanel1.Name = "SidePanel1"
		Me.SidePanel1.Size = New System.Drawing.Size(84, 445)
		Me.SidePanel1.TabIndex = 13
		Me.SidePanel1.Text = "SidePanel1"
		'
		'BtnSolicitarAprobacion
		'
		Me.BtnSolicitarAprobacion.DeshabilitaM = true
		Me.BtnSolicitarAprobacion.ImageOptions.Image = Global.HGIFe.My.Resources.Resources.emailtemplate_32x32
		Me.BtnSolicitarAprobacion.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnSolicitarAprobacion.Location = New System.Drawing.Point(7, 139)
		Me.BtnSolicitarAprobacion.Name = "BtnSolicitarAprobacion"
		Me.BtnSolicitarAprobacion.Oculta = false
		Me.BtnSolicitarAprobacion.P_Edicion = 1
		Me.BtnSolicitarAprobacion.Size = New System.Drawing.Size(74, 67)
		Me.BtnSolicitarAprobacion.TabIndex = 19
		Me.BtnSolicitarAprobacion.Text = "Solicitar"&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&"Aprobación"
		Me.BtnSolicitarAprobacion.Visible = false
		'
		'BtnMArcarProcesado
		'
		Me.BtnMArcarProcesado.DeshabilitaM = true
		Me.BtnMArcarProcesado.ImageOptions.Image = CType(resources.GetObject("BtnMArcarProcesado.ImageOptions.Image"),System.Drawing.Image)
		Me.BtnMArcarProcesado.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnMArcarProcesado.Location = New System.Drawing.Point(7, 71)
		Me.BtnMArcarProcesado.Name = "BtnMArcarProcesado"
		Me.BtnMArcarProcesado.Oculta = false
		Me.BtnMArcarProcesado.P_Edicion = 1
		Me.BtnMArcarProcesado.Size = New System.Drawing.Size(74, 67)
		Me.BtnMArcarProcesado.TabIndex = 18
		Me.BtnMArcarProcesado.Text = "Eliminar de "&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&"Consultados"
		'
		'BtnAprobar
		'
		Me.BtnAprobar.DeshabilitaM = true
		Me.BtnAprobar.ImageOptions.Image = Global.HGIFe.My.Resources.Resources.iconsetsymbols3_32x32
		Me.BtnAprobar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnAprobar.Location = New System.Drawing.Point(7, 208)
		Me.BtnAprobar.Name = "BtnAprobar"
		Me.BtnAprobar.Oculta = false
		Me.BtnAprobar.P_Edicion = 1
		Me.BtnAprobar.Size = New System.Drawing.Size(74, 67)
		Me.BtnAprobar.TabIndex = 17
		Me.BtnAprobar.Text = "Aprobar"
		Me.BtnAprobar.Visible = false
		'
		'CmdConsulta
		'
		Me.CmdConsulta.DeshabilitaM = true
		Me.CmdConsulta.ImageOptions.Image = Global.HGIFe.My.Resources.Resources.insert_32x32
		Me.CmdConsulta.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdConsulta.Location = New System.Drawing.Point(7, 3)
		Me.CmdConsulta.Name = "CmdConsulta"
		Me.CmdConsulta.Oculta = false
		Me.CmdConsulta.P_Edicion = 1
		Me.CmdConsulta.Size = New System.Drawing.Size(74, 67)
		Me.CmdConsulta.TabIndex = 16
		Me.CmdConsulta.Text = "Consultar"&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&"Doc. FE"
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Location = New System.Drawing.Point(6, 6)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0,Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(45, 13)
		Me.HgiLabel2.TabIndex = 10
		Me.HgiLabel2.Text = "Tipo Doc."
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CboTipoDoc1
		'
		Me.CboTipoDoc1.EnterMoveNextControl = true
		Me.CboTipoDoc1.Location = New System.Drawing.Point(79, 3)
		Me.CboTipoDoc1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboTipoDoc1.Name = "CboTipoDoc1"
		Me.CboTipoDoc1.P_Defecto = CType(0,Byte)
		Me.CboTipoDoc1.P_Edicion = 1
		Me.CboTipoDoc1.P_HgiNavegar = Nothing
		Me.CboTipoDoc1.P_OcultarColumna0 = true
		Me.CboTipoDoc1.P_OcultarColumna2 = true
		Me.CboTipoDoc1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboTipoDoc1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.CboTipoDoc1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboTipoDoc1.Properties.Appearance.Options.UseBackColor = true
		Me.CboTipoDoc1.Properties.Appearance.Options.UseFont = true
		Me.CboTipoDoc1.Properties.Appearance.Options.UseForeColor = true
		Me.CboTipoDoc1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboTipoDoc1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboTipoDoc1.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.CboTipoDoc1.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.CboTipoDoc1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboTipoDoc1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboTipoDoc1.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.CboTipoDoc1.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.CboTipoDoc1.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.CboTipoDoc1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboTipoDoc1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboTipoDoc1.Size = New System.Drawing.Size(106, 20)
		Me.CboTipoDoc1.TabIndex = 11
		'
		'DgrGestion
		'
		Me.DgrGestion.Adicionar = true
		Me.DgrGestion.AutoGuardar = false
		Me.DgrGestion.CamposAnt = true
		Me.DgrGestion.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrGestion.Defecto = true
		Me.DgrGestion.DesactivarEvento = false
		Me.DgrGestion.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrGestion.Location = New System.Drawing.Point(3, 54)
		Me.DgrGestion.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrGestion.LookAndFeel.UseDefaultLookAndFeel = false
		Me.DgrGestion.MuestraGrupo = false
		Me.DgrGestion.MuestraTitulo = false
		Me.DgrGestion.Name = "DgrGestion"
		Me.DgrGestion.P_Edicion = 1
		Me.DgrGestion.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit7, Me.RepositoryItemCheckEdit8, Me.RepositoryItemCheckEdit9})
		Me.DgrGestion.Size = New System.Drawing.Size(753, 386)
		Me.DgrGestion.SoloLectura = false
		Me.DgrGestion.SoloLecturaW = false
		Me.DgrGestion.TabIndex = 2
		Me.DgrGestion.TeclaMaestro = false
		Me.DgrGestion.Titulo = Nothing
		Me.DgrGestion.ValidaCeros = true
		'
		'RepositoryItemCheckEdit7
		'
		Me.RepositoryItemCheckEdit7.AutoHeight = false
		Me.RepositoryItemCheckEdit7.Name = "RepositoryItemCheckEdit7"
		'
		'RepositoryItemCheckEdit8
		'
		Me.RepositoryItemCheckEdit8.AutoHeight = false
		Me.RepositoryItemCheckEdit8.Name = "RepositoryItemCheckEdit8"
		'
		'RepositoryItemCheckEdit9
		'
		Me.RepositoryItemCheckEdit9.AutoHeight = false
		Me.RepositoryItemCheckEdit9.Name = "RepositoryItemCheckEdit9"
		'
		'ChkSeleccionarConsultados
		'
		Me.ChkSeleccionarConsultados.Cursor = System.Windows.Forms.Cursors.Hand
		Me.ChkSeleccionarConsultados.DeshabilitaM = true
		Me.ChkSeleccionarConsultados.Location = New System.Drawing.Point(439, 29)
		Me.ChkSeleccionarConsultados.Name = "ChkSeleccionarConsultados"
		Me.ChkSeleccionarConsultados.P_Edicion = -1
		Me.ChkSeleccionarConsultados.Properties.AutoHeight = false
		Me.ChkSeleccionarConsultados.Properties.AutoWidth = true
		Me.ChkSeleccionarConsultados.Properties.Caption = "Seleccionar Todos"
		Me.ChkSeleccionarConsultados.Size = New System.Drawing.Size(108, 19)
		ToolTipItem1.Text = "Selecciona todos los documentos"
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.ChkSeleccionarConsultados.SuperTip = SuperToolTip1
		Me.ChkSeleccionarConsultados.TabIndex = 49
		'
		'FrmAutorizar
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(878, 555)
		Me.Controls.Add(Me.AlphaGradientPanel1)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.MaximizeBox = false
		Me.MinimizeBox = false
		Me.Name = "FrmAutorizar"
		Me.Text = "Consulta de Documentos por Adquiriente"
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelTitulo.PerformLayout
		Me.ContextMenuStrip1.ResumeLayout(false)
		Me.AlphaGradientPanel1.ResumeLayout(false)
		CType(Me.Tab,System.ComponentModel.ISupportInitialize).EndInit
		Me.Tab.ResumeLayout(false)
		Me.TabGestion.ResumeLayout(false)
		Me.PanelInfTributaria.ResumeLayout(false)
		Me.PanelInfTributaria.PerformLayout
		Me.SidePanel1.ResumeLayout(false)
		CType(Me.CboTipoDoc1.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DgrGestion,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemCheckEdit7,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemCheckEdit8,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RepositoryItemCheckEdit9,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkSeleccionarConsultados.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents VerDocumentoToolStripMenu As System.Windows.Forms.ToolStripMenuItem
    Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents Tab As FworkHgi.HgiTab
    Friend WithEvents TabGestion As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents PanelInfTributaria As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrGestion As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemCheckEdit7 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemCheckEdit8 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemCheckEdit9 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents CboTipoDoc1 As FworkHgi.HgiComboMultiple
    Friend WithEvents SidePanel1 As DevExpress.XtraEditors.SidePanel
    Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
    Friend WithEvents BtnAprobar As FworkHgi.HgiBoton
    Friend WithEvents BtnMArcarProcesado As FworkHgi.HgiBoton
    Friend WithEvents BtnSolicitarAprobacion As FworkHgi.HgiBoton
	Friend WithEvents ChkSeleccionarConsultados As FworkHgi.HgiCheck
End Class
