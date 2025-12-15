Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmDescuentos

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
		Me.components = New System.ComponentModel.Container()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDescuentos))
		Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
		Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
		Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.HgiTab1 = New FworkHgi.HgiTab()
		Me.Registro = New DevExpress.XtraTab.XtraTabPage()
		Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.HgiLabel5 = New FworkHgi.HgiLabel()
		Me.HgiLabel6 = New FworkHgi.HgiLabel()
		Me.TxtDescuento = New FworkHgi.HgiText()
		Me.HgiTextDescripcion = New FworkHgi.HgiText()
		Me.HgiText1 = New FworkHgi.HgiText()
		Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
		Me.HgiGrid1 = New FworkHgi.HgiGrid()
		Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
		Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelTitulo.SuspendLayout()
		CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.HgiTab1.SuspendLayout()
		Me.Registro.SuspendLayout()
		Me.AlphaGradientPanel1.SuspendLayout()
		CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Detalle.SuspendLayout()
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'HgiNavegar1
		'
		Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
		Me.HgiNavegar1.Location = New System.Drawing.Point(6, 268)
		Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 63)
		Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
		Me.HgiNavegar1.Name = "HgiNavegar1"
		Me.HgiNavegar1.Size = New System.Drawing.Size(520, 63)
		Me.HgiNavegar1.TabIndex = 1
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
		Me.PanelTitulo.Location = New System.Drawing.Point(6, 1)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(529, 35)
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
		'HgiTab1
		'
		Me.HgiTab1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
		Me.HgiTab1.Location = New System.Drawing.Point(6, 41)
		Me.HgiTab1.LookAndFeel.SkinName = "Black"
		Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
		Me.HgiTab1.Name = "HgiTab1"
		Me.HgiTab1.SelectedTabPage = Me.Registro
		Me.HgiTab1.Size = New System.Drawing.Size(529, 225)
		Me.HgiTab1.TabIndex = 1
		Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
		Me.HgiTab1.TabStop = False
		'
		'Registro
		'
		Me.Registro.Controls.Add(Me.AlphaGradientPanel1)
		Me.Registro.Name = "Registro"
		Me.Registro.Size = New System.Drawing.Size(500, 219)
		Me.Registro.Text = "Registro"
		'
		'AlphaGradientPanel1
		'
		Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
		Me.AlphaGradientPanel1.Border = True
		Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel4)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel5)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel6)
		Me.AlphaGradientPanel1.Controls.Add(Me.TxtDescuento)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiTextDescripcion)
		Me.AlphaGradientPanel1.Controls.Add(Me.HgiText1)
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
		Me.AlphaGradientPanel1.Size = New System.Drawing.Size(500, 219)
		Me.AlphaGradientPanel1.TabIndex = 0
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel4.Location = New System.Drawing.Point(5, 46)
		Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0, Byte)
		Me.HgiLabel4.P_Edicion = CType(1, Byte)
		Me.HgiLabel4.Size = New System.Drawing.Size(51, 20)
		Me.HgiLabel4.TabIndex = 4
		Me.HgiLabel4.Text = "&Descuento"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel5
		'
		Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel5.Location = New System.Drawing.Point(5, 4)
		Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel5.Name = "HgiLabel5"
		Me.HgiLabel5.P_Defecto = CType(0, Byte)
		Me.HgiLabel5.P_Edicion = CType(1, Byte)
		Me.HgiLabel5.Size = New System.Drawing.Size(33, 20)
		Me.HgiLabel5.TabIndex = 0
		Me.HgiLabel5.Text = "&Código"
		Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel6
		'
		Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel6.Location = New System.Drawing.Point(5, 25)
		Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel6.Name = "HgiLabel6"
		Me.HgiLabel6.P_Defecto = CType(0, Byte)
		Me.HgiLabel6.P_Edicion = CType(1, Byte)
		Me.HgiLabel6.Size = New System.Drawing.Size(54, 20)
		Me.HgiLabel6.TabIndex = 2
		Me.HgiLabel6.Text = "&Descripción"
		Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtDescuento
		'
		Me.TxtDescuento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDescuento.EnterMoveNextControl = True
		Me.TxtDescuento.Location = New System.Drawing.Point(76, 46)
		Me.TxtDescuento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDescuento.Name = "TxtDescuento"
		Me.TxtDescuento.P_Defecto = CType(0, Byte)
		Me.TxtDescuento.P_Edicion = CType(1, Byte)
		Me.TxtDescuento.P_HgiNavegar = Me.HgiNavegar1
		Me.TxtDescuento.P_Muestra = True
		Me.TxtDescuento.P_Tabla = ""
		Me.TxtDescuento.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDescuento.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtDescuento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtDescuento.Properties.Appearance.Options.UseBackColor = True
		Me.TxtDescuento.Properties.Appearance.Options.UseFont = True
		Me.TxtDescuento.Properties.Appearance.Options.UseForeColor = True
		Me.TxtDescuento.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtDescuento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDescuento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtDescuento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtDescuento.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtDescuento.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtDescuento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtDescuento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtDescuento.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtDescuento.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtDescuento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtDescuento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtDescuento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDescuento.Properties.Mask.EditMask = "p2"
		Me.TxtDescuento.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtDescuento.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtDescuento.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtDescuento.Size = New System.Drawing.Size(66, 20)
		Me.TxtDescuento.TabIndex = 5
		Me.TxtDescuento.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
		'
		'HgiTextDescripcion
		'
		Me.HgiTextDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextDescripcion.EnterMoveNextControl = True
		Me.HgiTextDescripcion.Location = New System.Drawing.Point(76, 25)
		Me.HgiTextDescripcion.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
		Me.HgiTextDescripcion.P_Defecto = CType(0, Byte)
		Me.HgiTextDescripcion.P_Edicion = CType(1, Byte)
		Me.HgiTextDescripcion.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiTextDescripcion.P_Muestra = True
		Me.HgiTextDescripcion.P_Tabla = ""
		Me.HgiTextDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiTextDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiTextDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextDescripcion.Properties.Appearance.Options.UseBackColor = True
		Me.HgiTextDescripcion.Properties.Appearance.Options.UseFont = True
		Me.HgiTextDescripcion.Properties.Appearance.Options.UseForeColor = True
		Me.HgiTextDescripcion.Properties.Appearance.Options.UseTextOptions = True
		Me.HgiTextDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.HgiTextDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiTextDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextDescripcion.Properties.ValidateOnEnterKey = True
		Me.HgiTextDescripcion.Size = New System.Drawing.Size(387, 20)
		Me.HgiTextDescripcion.TabIndex = 3
		Me.HgiTextDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiText1
		'
		Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiText1.EnterMoveNextControl = True
		Me.HgiText1.Location = New System.Drawing.Point(76, 4)
		Me.HgiText1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiText1.Name = "HgiText1"
		Me.HgiText1.P_Defecto = CType(0, Byte)
		Me.HgiText1.P_Edicion = CType(1, Byte)
		Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
		Me.HgiText1.P_Muestra = True
		Me.HgiText1.P_Tabla = "TblLineas"
		Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiText1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
		Me.HgiText1.Properties.Appearance.Options.UseFont = True
		Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
		Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
		Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiText1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiText1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiText1.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiText1.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiText1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiText1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiText1.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiText1.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiText1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.HgiText1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.HgiText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiText1.Properties.ValidateOnEnterKey = True
		Me.HgiText1.Size = New System.Drawing.Size(66, 20)
		Me.HgiText1.TabIndex = 1
		Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Detalle
		'
		Me.Detalle.Controls.Add(Me.HgiGrid1)
		Me.Detalle.Name = "Detalle"
		Me.Detalle.Size = New System.Drawing.Size(500, 219)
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
		Me.HgiGrid1.LookAndFeel.SkinName = "Black"
		Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
		Me.HgiGrid1.MuestraGrupo = False
		Me.HgiGrid1.MuestraTitulo = False
		Me.HgiGrid1.Name = "HgiGrid1"
		Me.HgiGrid1.P_Edicion = CType(1, Byte)
		Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
		Me.HgiGrid1.Size = New System.Drawing.Size(500, 219)
		Me.HgiGrid1.SoloLectura = True
		Me.HgiGrid1.SoloLecturaW = False
		Me.HgiGrid1.TabIndex = 1
		Me.HgiGrid1.TeclaMaestro = False
		Me.HgiGrid1.Titulo = Nothing
		Me.HgiGrid1.ValidaCeros = True
		'
		'RepositoryItemCheckEdit1
		'
		Me.RepositoryItemCheckEdit1.AutoHeight = False
		Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
		'
		'RepositoryItemTimeEdit1
		'
		Me.RepositoryItemTimeEdit1.AutoHeight = False
		Me.RepositoryItemTimeEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.RepositoryItemTimeEdit1.Name = "RepositoryItemTimeEdit1"
		'
		'FrmDescuentos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(555, 340)
		Me.Controls.Add(Me.HgiTab1)
		Me.Controls.Add(Me.HgiNavegar1)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Cursor = System.Windows.Forms.Cursors.Default
		Me.HelpButton = True
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MinimumSize = New System.Drawing.Size(16, 248)
		Me.Name = "FrmDescuentos"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
		Me.Tag = "ALineas"
		Me.Text = "Titulo"
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.HgiTab1.ResumeLayout(False)
		Me.Registro.ResumeLayout(False)
		Me.AlphaGradientPanel1.ResumeLayout(False)
		Me.AlphaGradientPanel1.PerformLayout()
		CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Detalle.ResumeLayout(False)
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
	'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
	Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
	Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
	Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Friend WithEvents HgiTab1 As FworkHgi.HgiTab
	Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
	Friend WithEvents HgiTextDescripcion As FworkHgi.HgiText
	Public WithEvents HgiText1 As FworkHgi.HgiText
	Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
	Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
	Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
	Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
	Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
	Friend WithEvents TxtDescuento As FworkHgi.HgiText
#End Region
End Class