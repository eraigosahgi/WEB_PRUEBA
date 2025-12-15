Imports FworkHgi

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmCategorias

#Region "Código generado por el Diseñador de Windows Forms "
	<System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
		MyBase.New()
		'Llamada necesaria para el Diseñador de Windows Forms.
		InitializeComponent()
	End Sub
	'Form reemplaza a Dispose para limpiar la lista de componentes.
	<System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
		If Disposing Then
			If Not components Is Nothing Then
				components.Dispose()
			End If
		End If
		MyBase.Dispose(Disposing)
	End Sub
	'Requerido por el Diseñador de Windows Forms
	Private components As System.ComponentModel.IContainer
	'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
	'Se puede modificar mediante el Diseñador de Windows Forms.
	'No lo modifique con el editor de código.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
        Me.ChkMenu = New FworkHgi.HgiCheck()
        Me.ChkEstado = New FworkHgi.HgiCheck()
        Me.TblPadre = New FworkHgi.HgiComboTabla()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.txtCodCategoria = New FworkHgi.HgiText()
        Me.txtDescripcion = New FworkHgi.HgiText()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.RepositoryItemSpinEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
        Me.RepositoryItemLookUpEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.AlphaGradientPanel1.SuspendLayout()
        CType(Me.ChkMenu.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkEstado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCodCategoria.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemSpinEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'ColorFondo3
        '
        Me.ColorFondo3.Alpha = 255
        Me.ColorFondo3.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo3.Parent = Nothing
        '
        'ColorFondo4
        '
        Me.ColorFondo4.Alpha = 255
        Me.ColorFondo4.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo4.Parent = Nothing
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.XtraTabControl1.Location = New System.Drawing.Point(3, 37)
        Me.XtraTabControl1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(495, 228)
        Me.XtraTabControl1.TabIndex = 1
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.AlphaGradientPanel1)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(466, 222)
        Me.Registro.Text = "Registro"
        '
        'AlphaGradientPanel1
        '
        Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
        Me.AlphaGradientPanel1.Border = True
        Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.AlphaGradientPanel1.Controls.Add(Me.ChkMenu)
        Me.AlphaGradientPanel1.Controls.Add(Me.ChkEstado)
        Me.AlphaGradientPanel1.Controls.Add(Me.TblPadre)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel1)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel2)
        Me.AlphaGradientPanel1.Controls.Add(Me.txtCodCategoria)
        Me.AlphaGradientPanel1.Controls.Add(Me.txtDescripcion)
        Me.AlphaGradientPanel1.CornerRadius = 20
        Me.AlphaGradientPanel1.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.AlphaGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AlphaGradientPanel1.Gradient = True
        Me.AlphaGradientPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.AlphaGradientPanel1.GradientOffset = 1.0!
        Me.AlphaGradientPanel1.GradientSize = New System.Drawing.Size(0, 0)
        Me.AlphaGradientPanel1.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.AlphaGradientPanel1.Grayscale = False
        Me.AlphaGradientPanel1.Image = Nothing
        Me.AlphaGradientPanel1.ImageAlpha = 75
        Me.AlphaGradientPanel1.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.AlphaGradientPanel1.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.AlphaGradientPanel1.ImageSize = New System.Drawing.Size(48, 48)
        Me.AlphaGradientPanel1.Location = New System.Drawing.Point(0, 0)
        Me.AlphaGradientPanel1.Name = "AlphaGradientPanel1"
        Me.AlphaGradientPanel1.Rounded = True
        Me.AlphaGradientPanel1.Size = New System.Drawing.Size(466, 222)
        Me.AlphaGradientPanel1.TabIndex = 0
        '
        'ChkMenu
        '
        Me.ChkMenu.DeshabilitaM = True
        Me.ChkMenu.Location = New System.Drawing.Point(11, 93)
        Me.ChkMenu.Name = "ChkMenu"
        Me.ChkMenu.P_Edicion = CType(1, Byte)
        Me.ChkMenu.Properties.AutoHeight = False
        Me.ChkMenu.Properties.AutoWidth = True
        Me.ChkMenu.Properties.Caption = "En Menú"
        Me.ChkMenu.Size = New System.Drawing.Size(63, 19)
        ToolTipItem1.Text = "Se Incluye en el menú principal"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkMenu.SuperTip = SuperToolTip1
        Me.ChkMenu.TabIndex = 7
        '
        'ChkEstado
        '
        Me.ChkEstado.DeshabilitaM = True
        Me.ChkEstado.Location = New System.Drawing.Point(11, 77)
        Me.ChkEstado.Name = "ChkEstado"
        Me.ChkEstado.P_Edicion = CType(1, Byte)
        Me.ChkEstado.Properties.AutoHeight = False
        Me.ChkEstado.Properties.AutoWidth = True
        Me.ChkEstado.Properties.Caption = "Activo"
        Me.ChkEstado.Size = New System.Drawing.Size(52, 19)
        ToolTipItem2.Text = "Habilita o inhabilita la categoría para que se pueda asignar a un producto"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.ChkEstado.SuperTip = SuperToolTip2
        Me.ChkEstado.TabIndex = 6
        '
        'TblPadre
        '
        Me.TblPadre._EsConsulta = False
        Me.TblPadre._EsGrid = False
        Me.TblPadre._EsPersonaliza = False
        Me.TblPadre.BackColor = System.Drawing.Color.Transparent
        Me.TblPadre.CampoClave1 = Nothing
        Me.TblPadre.CampoDes = Nothing
        Me.TblPadre.Location = New System.Drawing.Point(11, 53)
        Me.TblPadre.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblPadre.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblPadre.Name = "TblPadre"
        Me.TblPadre.P_Edicion = CType(1, Byte)
        Me.TblPadre.P_STT = Nothing
        Me.TblPadre.P_Tooltip = Nothing
        Me.TblPadre.PReadOnly = False
        Me.TblPadre.Size = New System.Drawing.Size(313, 20)
        Me.TblPadre.TabIndex = 5
        Me.TblPadre.Tabla = "TblCategoriasProd"
        Me.TblPadre.titulo = "Código Padre"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(11, 13)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 13)
        Me.HgiLabel1.TabIndex = 1
        Me.HgiLabel1.Text = "Código"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(11, 32)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(54, 13)
        Me.HgiLabel2.TabIndex = 3
        Me.HgiLabel2.Text = "Descripción"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtCodCategoria
        '
        Me.txtCodCategoria.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtCodCategoria.EnterMoveNextControl = True
        Me.txtCodCategoria.Location = New System.Drawing.Point(83, 6)
        Me.txtCodCategoria.MinimumSize = New System.Drawing.Size(0, 20)
        Me.txtCodCategoria.Name = "txtCodCategoria"
        Me.txtCodCategoria.P_Defecto = CType(0, Byte)
        Me.txtCodCategoria.P_Edicion = CType(1, Byte)
        Me.txtCodCategoria.P_HgiNavegar = Nothing
        Me.txtCodCategoria.P_Muestra = False
        Me.txtCodCategoria.P_Tabla = "TblCategoriasProd"
        Me.txtCodCategoria.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtCodCategoria.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodCategoria.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtCodCategoria.Properties.Appearance.Options.UseBackColor = True
        Me.txtCodCategoria.Properties.Appearance.Options.UseFont = True
        Me.txtCodCategoria.Properties.Appearance.Options.UseForeColor = True
        Me.txtCodCategoria.Properties.Appearance.Options.UseTextOptions = True
        Me.txtCodCategoria.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtCodCategoria.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtCodCategoria.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtCodCategoria.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtCodCategoria.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtCodCategoria.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtCodCategoria.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtCodCategoria.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtCodCategoria.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtCodCategoria.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtCodCategoria.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtCodCategoria.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtCodCategoria.Properties.ValidateOnEnterKey = True
        Me.txtCodCategoria.Size = New System.Drawing.Size(91, 20)
        Me.txtCodCategoria.TabIndex = 2
        Me.txtCodCategoria.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'txtDescripcion
        '
        Me.txtDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtDescripcion.EnterMoveNextControl = True
        Me.txtDescripcion.Location = New System.Drawing.Point(83, 29)
        Me.txtDescripcion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.txtDescripcion.Name = "txtDescripcion"
        Me.txtDescripcion.P_Defecto = CType(0, Byte)
        Me.txtDescripcion.P_Edicion = CType(1, Byte)
        Me.txtDescripcion.P_HgiNavegar = Nothing
        Me.txtDescripcion.P_Muestra = False
        Me.txtDescripcion.P_Tabla = ""
        Me.txtDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.txtDescripcion.Properties.Appearance.Options.UseFont = True
        Me.txtDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.txtDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.txtDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtDescripcion.Properties.ValidateOnEnterKey = True
        Me.txtDescripcion.Size = New System.Drawing.Size(241, 20)
        Me.txtDescripcion.TabIndex = 4
        Me.txtDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(466, 222)
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = CType(1, Byte)
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemLookUpEdit1, Me.RepositoryItemSpinEdit1, Me.RepositoryItemLookUpEdit2})
        Me.HgiGrid1.Size = New System.Drawing.Size(466, 222)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemLookUpEdit1
        '
        Me.RepositoryItemLookUpEdit1.AutoHeight = False
        Me.RepositoryItemLookUpEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemLookUpEdit1.Name = "RepositoryItemLookUpEdit1"
        '
        'RepositoryItemSpinEdit1
        '
        Me.RepositoryItemSpinEdit1.AutoHeight = False
        Me.RepositoryItemSpinEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.RepositoryItemSpinEdit1.Name = "RepositoryItemSpinEdit1"
        '
        'RepositoryItemLookUpEdit2
        '
        Me.RepositoryItemLookUpEdit2.AutoHeight = False
        Me.RepositoryItemLookUpEdit2.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemLookUpEdit2.Name = "RepositoryItemLookUpEdit2"
        '
        'DxErrorProvider1
        '
        Me.DxErrorProvider1.ContainerControl = Me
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
        Me.PanelTitulo.Location = New System.Drawing.Point(5, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(493, 30)
        Me.PanelTitulo.TabIndex = 0
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(5, 266)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.TabIndex = 3
        '
        'FrmCategorias
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(501, 326)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmCategorias"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "ACategoria"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.AlphaGradientPanel1.ResumeLayout(False)
        Me.AlphaGradientPanel1.PerformLayout()
        CType(Me.ChkMenu.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkEstado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCodCategoria.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemSpinEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
	'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
	'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
	Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
	Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
	Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
	Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
	Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
	Friend WithEvents RepositoryItemLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Friend WithEvents RepositoryItemSpinEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
	Friend WithEvents RepositoryItemLookUpEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
	Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents TblPadre As FworkHgi.HgiComboTabla
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Public WithEvents txtCodCategoria As FworkHgi.HgiText
	Friend WithEvents txtDescripcion As FworkHgi.HgiText
	Friend WithEvents ChkMenu As FworkHgi.HgiCheck
    Friend WithEvents ChkEstado As FworkHgi.HgiCheck
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
#End Region
End Class