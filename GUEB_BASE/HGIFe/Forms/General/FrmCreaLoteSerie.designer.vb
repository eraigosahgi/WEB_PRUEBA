Imports System.Drawing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCreaLoteSerie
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCreaLoteSerie))
		Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
		Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
		Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
		Me.Panel1 = New System.Windows.Forms.Panel()
		Me.TxtFactor = New FworkHgi.HgiText()
		Me.HgiLabel6 = New FworkHgi.HgiLabel()
		Me.TxtValor = New FworkHgi.HgiText()
		Me.TxtCantidad = New FworkHgi.HgiText()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.HgiLabel5 = New FworkHgi.HgiLabel()
		Me.lblNProducto = New FworkHgi.HgiLabel()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.DatFechaFin = New FworkHgi.HgiFecha()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.DatFechaIni = New FworkHgi.HgiFecha()
		CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel1.SuspendLayout()
		CType(Me.TxtFactor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtValor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtCantidad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFechaFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFechaIni.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFechaIni.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'BtnAceptar
		'
		Me.BtnAceptar.Location = New System.Drawing.Point(35, 6)
		Me.BtnAceptar.Name = "BtnAceptar"
		Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
		Me.BtnAceptar.TabIndex = 0
		Me.BtnAceptar.Text = "Aceptar"
		'
		'BtnCancelar
		'
		Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
		Me.BtnCancelar.Location = New Point(192, 6)
		Me.BtnCancelar.Name = "BtnCancelar"
		Me.BtnCancelar.Size = New System.Drawing.Size(93, 35)
		Me.BtnCancelar.TabIndex = 4
		Me.BtnCancelar.Text = "Cancelar"
		'
		'LblTitulo
		'
		Me.LblTitulo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
		Me.LblTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LblTitulo.Dock = System.Windows.Forms.DockStyle.Top
		Me.LblTitulo.Location = New System.Drawing.Point(0, 0)
		Me.LblTitulo.Name = "LblTitulo"
		Me.LblTitulo.Size = New System.Drawing.Size(343, 30)
		Me.LblTitulo.TabIndex = 0
		Me.LblTitulo.Text = "CREACIÓN DE LOTES"
		'
		'ImageCollection2
		'
		Me.ImageCollection2.ImageStream = CType(resources.GetObject("ImageCollection2.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
		Me.ImageCollection2.Images.SetKeyName(0, "RibbonUserDesigner_ZoomLarge.png")
		Me.ImageCollection2.Images.SetKeyName(1, "RibbonPrintPreview_PrintDirectLarge.png")
		Me.ImageCollection2.Images.SetKeyName(2, "RibbonPrintPreview_ExportPdfLarge.png")
		Me.ImageCollection2.Images.SetKeyName(3, "RibbonPrintPreview_ExportGraphicLarge.png")
		'
		'FolderBrowserDialog1
		'
		Me.FolderBrowserDialog1.Description = "Selecionar Ruta"
		'
		'Panel1
		'
		Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
		Me.Panel1.Controls.Add(Me.BtnCancelar)
		Me.Panel1.Controls.Add(Me.BtnAceptar)
		Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.Panel1.Location = New System.Drawing.Point(0, 245)
		Me.Panel1.Name = "Panel1"
		Me.Panel1.Size = New System.Drawing.Size(343, 50)
		Me.Panel1.TabIndex = 5
		'
		'TxtFactor
		'
		Me.TxtFactor.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtFactor.EnterMoveNextControl = True
		Me.TxtFactor.Location = New System.Drawing.Point(118, 127)
		Me.TxtFactor.Name = "TxtFactor"
		Me.TxtFactor.P_Defecto = CType(0, Byte)
		Me.TxtFactor.P_Edicion = CType(1, Byte)
		Me.TxtFactor.P_HgiNavegar = Nothing
		Me.TxtFactor.P_Muestra = True
		Me.TxtFactor.P_Tabla = ""
		Me.TxtFactor.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtFactor.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtFactor.Properties.Appearance.Options.UseBackColor = True
		Me.TxtFactor.Properties.Appearance.Options.UseForeColor = True
		Me.TxtFactor.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtFactor.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtFactor.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtFactor.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtFactor.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtFactor.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtFactor.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtFactor.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtFactor.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtFactor.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtFactor.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtFactor.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtFactor.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtFactor.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtFactor.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtFactor.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtFactor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtFactor.Properties.Mask.EditMask = "n"
		Me.TxtFactor.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtFactor.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtFactor.Properties.ValidateOnEnterKey = True
		Me.TxtFactor.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtFactor.Size = New System.Drawing.Size(66, 20)
		Me.TxtFactor.TabIndex = 2
		Me.TxtFactor.TipoDato = FworkHgi.HgiText.TipoDatos.Cantidad
		'
		'HgiLabel6
		'
		Me.HgiLabel6.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel6.Location = New System.Drawing.Point(50, 127)
		Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel6.Name = "HgiLabel6"
		Me.HgiLabel6.P_Defecto = CType(0, Byte)
		Me.HgiLabel6.P_Edicion = CType(1, Byte)
		Me.HgiLabel6.Size = New System.Drawing.Size(35, 20)
		Me.HgiLabel6.TabIndex = 14
		Me.HgiLabel6.Text = "Factor:"
		Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtValor
		'
		Me.TxtValor.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtValor.EnterMoveNextControl = True
		Me.TxtValor.Location = New System.Drawing.Point(118, 101)
		Me.TxtValor.Name = "TxtValor"
		Me.TxtValor.P_Defecto = CType(0, Byte)
		Me.TxtValor.P_Edicion = CType(1, Byte)
		Me.TxtValor.P_HgiNavegar = Nothing
		Me.TxtValor.P_Muestra = True
		Me.TxtValor.P_Tabla = ""
		Me.TxtValor.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtValor.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtValor.Properties.Appearance.Options.UseBackColor = True
		Me.TxtValor.Properties.Appearance.Options.UseForeColor = True
		Me.TxtValor.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtValor.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValor.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtValor.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtValor.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtValor.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtValor.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtValor.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtValor.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtValor.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtValor.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtValor.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtValor.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtValor.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtValor.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtValor.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtValor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtValor.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtValor.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtValor.Properties.ValidateOnEnterKey = True
		Me.TxtValor.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtValor.Size = New System.Drawing.Size(66, 20)
		Me.TxtValor.TabIndex = 1
		Me.TxtValor.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'TxtCantidad
		'
		Me.TxtCantidad.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCantidad.EnterMoveNextControl = True
		Me.TxtCantidad.Location = New System.Drawing.Point(118, 75)
		Me.TxtCantidad.Name = "TxtCantidad"
		Me.TxtCantidad.P_Defecto = CType(0, Byte)
		Me.TxtCantidad.P_Edicion = CType(1, Byte)
		Me.TxtCantidad.P_HgiNavegar = Nothing
		Me.TxtCantidad.P_Muestra = True
		Me.TxtCantidad.P_Tabla = ""
		Me.TxtCantidad.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtCantidad.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtCantidad.Properties.Appearance.Options.UseBackColor = True
		Me.TxtCantidad.Properties.Appearance.Options.UseForeColor = True
		Me.TxtCantidad.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCantidad.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCantidad.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtCantidad.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtCantidad.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtCantidad.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtCantidad.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtCantidad.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtCantidad.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtCantidad.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtCantidad.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtCantidad.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtCantidad.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtCantidad.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtCantidad.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCantidad.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtCantidad.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCantidad.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtCantidad.Properties.Mask.UseMaskAsDisplayFormat = True
		Me.TxtCantidad.Properties.ValidateOnEnterKey = True
		Me.TxtCantidad.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtCantidad.Size = New System.Drawing.Size(66, 20)
		Me.TxtCantidad.TabIndex = 0
		Me.TxtCantidad.TipoDato = FworkHgi.HgiText.TipoDatos.Cantidad
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel4.Location = New System.Drawing.Point(50, 101)
		Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0, Byte)
		Me.HgiLabel4.P_Edicion = CType(1, Byte)
		Me.HgiLabel4.Size = New System.Drawing.Size(54, 20)
		Me.HgiLabel4.TabIndex = 12
		Me.HgiLabel4.Text = "Vr Unitario:"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel5
		'
		Me.HgiLabel5.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel5.Location = New System.Drawing.Point(50, 75)
		Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel5.Name = "HgiLabel5"
		Me.HgiLabel5.P_Defecto = CType(0, Byte)
		Me.HgiLabel5.P_Edicion = CType(1, Byte)
		Me.HgiLabel5.Size = New System.Drawing.Size(47, 20)
		Me.HgiLabel5.TabIndex = 10
		Me.HgiLabel5.Text = "Cantidad:"
		Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'lblNProducto
		'
		Me.lblNProducto.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.lblNProducto.Location = New System.Drawing.Point(118, 53)
		Me.lblNProducto.MinimumSize = New System.Drawing.Size(0, 20)
		Me.lblNProducto.Name = "lblNProducto"
		Me.lblNProducto.P_Defecto = CType(0, Byte)
		Me.lblNProducto.P_Edicion = CType(1, Byte)
		Me.lblNProducto.Size = New System.Drawing.Size(43, 20)
		Me.lblNProducto.TabIndex = 9
		Me.lblNProducto.Text = "Producto"
		Me.lblNProducto.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel2.Location = New System.Drawing.Point(50, 53)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0, Byte)
		Me.HgiLabel2.P_Edicion = CType(1, Byte)
		Me.HgiLabel2.Size = New System.Drawing.Size(47, 20)
		Me.HgiLabel2.TabIndex = 8
		Me.HgiLabel2.Text = "Producto:"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel1.Location = New System.Drawing.Point(50, 203)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = CType(1, Byte)
		Me.HgiLabel1.Size = New System.Drawing.Size(111, 20)
		Me.HgiLabel1.TabIndex = 6
		Me.HgiLabel1.Text = "Fecha de vencimiento: "
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'DatFechaFin
		'
		Me.DatFechaFin.EditValue = Nothing
		Me.DatFechaFin.EnterMoveNextControl = True
		Me.DatFechaFin.Location = New System.Drawing.Point(165, 205)
		Me.DatFechaFin.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFechaFin.Name = "DatFechaFin"
		Me.DatFechaFin.P_Defecto = CType(0, Byte)
		Me.DatFechaFin.P_HgiNavegar = Nothing
		Me.DatFechaFin.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.DatFechaFin.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFechaFin.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.DatFechaFin.Properties.Appearance.Options.UseBackColor = True
		Me.DatFechaFin.Properties.Appearance.Options.UseFont = True
		Me.DatFechaFin.Properties.Appearance.Options.UseForeColor = True
		Me.DatFechaFin.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.DatFechaFin.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.DatFechaFin.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.DatFechaFin.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.DatFechaFin.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.DatFechaFin.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.DatFechaFin.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.DatFechaFin.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.DatFechaFin.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFechaFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFechaFin.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFechaFin.Properties.ValidateOnEnterKey = True
		Me.DatFechaFin.Size = New System.Drawing.Size(86, 20)
		Me.DatFechaFin.TabIndex = 4
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel3.Location = New System.Drawing.Point(50, 160)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0, Byte)
		Me.HgiLabel3.P_Edicion = CType(1, Byte)
		Me.HgiLabel3.Size = New System.Drawing.Size(105, 20)
		Me.HgiLabel3.TabIndex = 2
		Me.HgiLabel3.Text = "Fecha de Fabricación:"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'DatFechaIni
		'
		Me.DatFechaIni.EditValue = Nothing
		Me.DatFechaIni.EnterMoveNextControl = True
		Me.DatFechaIni.Location = New System.Drawing.Point(165, 160)
		Me.DatFechaIni.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFechaIni.Name = "DatFechaIni"
		Me.DatFechaIni.P_Defecto = CType(0, Byte)
		Me.DatFechaIni.P_HgiNavegar = Nothing
		Me.DatFechaIni.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.DatFechaIni.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFechaIni.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.DatFechaIni.Properties.Appearance.Options.UseBackColor = True
		Me.DatFechaIni.Properties.Appearance.Options.UseFont = True
		Me.DatFechaIni.Properties.Appearance.Options.UseForeColor = True
		Me.DatFechaIni.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.DatFechaIni.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.DatFechaIni.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.DatFechaIni.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.DatFechaIni.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.DatFechaIni.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.DatFechaIni.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.DatFechaIni.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.DatFechaIni.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFechaIni.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFechaIni.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFechaIni.Properties.ValidateOnEnterKey = True
		Me.DatFechaIni.Size = New System.Drawing.Size(86, 20)
		Me.DatFechaIni.TabIndex = 3
		'
		'FrmCreaLoteSerie
		'
		Me.AcceptButton = Me.BtnAceptar
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.CancelButton = Me.BtnCancelar
		Me.ClientSize = New System.Drawing.Size(343, 295)
		Me.ControlBox = False
		Me.Controls.Add(Me.TxtFactor)
		Me.Controls.Add(Me.HgiLabel6)
		Me.Controls.Add(Me.TxtValor)
		Me.Controls.Add(Me.TxtCantidad)
		Me.Controls.Add(Me.HgiLabel4)
		Me.Controls.Add(Me.HgiLabel5)
		Me.Controls.Add(Me.lblNProducto)
		Me.Controls.Add(Me.HgiLabel2)
		Me.Controls.Add(Me.HgiLabel1)
		Me.Controls.Add(Me.DatFechaFin)
		Me.Controls.Add(Me.HgiLabel3)
		Me.Controls.Add(Me.DatFechaIni)
		Me.Controls.Add(Me.Panel1)
		Me.Controls.Add(Me.LblTitulo)
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
		Me.KeyPreview = True
		Me.Name = "FrmCreaLoteSerie"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
		CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel1.ResumeLayout(False)
		CType(Me.TxtFactor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtValor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtCantidad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFechaFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFechaIni.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFechaIni.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub
	Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
	Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
	Friend WithEvents Panel1 As System.Windows.Forms.Panel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Public WithEvents DatFechaIni As FworkHgi.HgiFecha
	Public WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Public WithEvents DatFechaFin As FworkHgi.HgiFecha
	Public WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Public WithEvents lblNProducto As FworkHgi.HgiLabel
	Public WithEvents HgiLabel5 As FworkHgi.HgiLabel
	Public WithEvents HgiLabel4 As FworkHgi.HgiLabel
	Public WithEvents TxtCantidad As FworkHgi.HgiText
	Public WithEvents TxtValor As FworkHgi.HgiText
	Public WithEvents TxtFactor As FworkHgi.HgiText
	Public WithEvents HgiLabel6 As FworkHgi.HgiLabel
End Class
