<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOfertas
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
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblDescuento = New FworkHgi.HgiComboTabla()
        Me.TblProducto = New FworkHgi.HgiComboTabla()
        Me.CmdConsultar = New DevExpress.XtraEditors.SimpleButton()
        Me.DgrOfertas = New FworkHgi.HgiGrid()
        Me.GrPromocion = New FworkHgi.HgiGroup()
        Me.DatPromocionF = New FworkHgi.HgiFecha()
        Me.DatPromocionI = New FworkHgi.HgiFecha()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.DgrOfertas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrPromocion.SuspendLayout()
        CType(Me.DatPromocionF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatPromocionF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatPromocionI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatPromocionI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 8)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(933, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TblDescuento)
        Me.PanelPpal.Controls.Add(Me.TblProducto)
        Me.PanelPpal.Controls.Add(Me.CmdConsultar)
        Me.PanelPpal.Controls.Add(Me.DgrOfertas)
        Me.PanelPpal.Controls.Add(Me.GrPromocion)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPpal.Gradient = True
        Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPpal.GradientOffset = 1.0!
        Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPpal.Grayscale = False
        Me.PanelPpal.Image = Nothing
        Me.PanelPpal.ImageAlpha = 75
        Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPpal.Location = New System.Drawing.Point(12, 46)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(933, 374)
        Me.PanelPpal.TabIndex = 1
        '
        'TblDescuento
        '
        Me.TblDescuento._EsConsulta = True
        Me.TblDescuento._EsGrid = True
        Me.TblDescuento._EsPersonaliza = False
        Me.TblDescuento._EsTactil = False
        Me.TblDescuento.BackColor = System.Drawing.Color.Transparent
        Me.TblDescuento.CampoClave1 = Nothing
        Me.TblDescuento.CampoDes = Nothing
        Me.TblDescuento.Location = New System.Drawing.Point(0, 329)
        Me.TblDescuento.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblDescuento.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblDescuento.Name = "TblDescuento"
        Me.TblDescuento.P_Edicion = 1
        Me.TblDescuento.P_STT = Nothing
        Me.TblDescuento.P_Tooltip = Nothing
        Me.TblDescuento.PReadOnly = False
        Me.TblDescuento.Size = New System.Drawing.Size(298, 20)
        Me.TblDescuento.TabIndex = 51
        Me.TblDescuento.Tabla = "TblDescuentos"
        Me.TblDescuento.titulo = "Descuentos"
        '
        'TblProducto
        '
        Me.TblProducto._EsConsulta = True
        Me.TblProducto._EsGrid = True
        Me.TblProducto._EsPersonaliza = False
        Me.TblProducto._EsTactil = False
        Me.TblProducto.BackColor = System.Drawing.Color.Transparent
        Me.TblProducto.CampoClave1 = Nothing
        Me.TblProducto.CampoDes = Nothing
        Me.TblProducto.Location = New System.Drawing.Point(0, 306)
        Me.TblProducto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.P_Edicion = 1
        Me.TblProducto.P_STT = Nothing
        Me.TblProducto.P_Tooltip = Nothing
        Me.TblProducto.PReadOnly = False
        Me.TblProducto.Size = New System.Drawing.Size(298, 20)
        Me.TblProducto.TabIndex = 50
        Me.TblProducto.Tabla = "TblProductos"
        Me.TblProducto.titulo = "Productos"
        '
        'CmdConsultar
        '
        Me.CmdConsultar.Location = New System.Drawing.Point(499, 15)
        Me.CmdConsultar.Name = "CmdConsultar"
        Me.CmdConsultar.Size = New System.Drawing.Size(58, 24)
        Me.CmdConsultar.TabIndex = 49
        Me.CmdConsultar.Text = "Consultar"
        '
        'DgrOfertas
        '
        Me.DgrOfertas.Adicionar = True
        Me.DgrOfertas.AutoGuardar = False
        Me.DgrOfertas.CamposAnt = True
        Me.DgrOfertas.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrOfertas.Defecto = True
        Me.DgrOfertas.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.DgrOfertas.Location = New System.Drawing.Point(7, 46)
        Me.DgrOfertas.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrOfertas.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrOfertas.MuestraGrupo = False
        Me.DgrOfertas.MuestraTitulo = True
        Me.DgrOfertas.Name = "DgrOfertas"
        Me.DgrOfertas.P_Edicion = 1
        Me.DgrOfertas.Size = New System.Drawing.Size(923, 254)
        Me.DgrOfertas.SoloLectura = False
        Me.DgrOfertas.SoloLecturaW = False
        Me.DgrOfertas.TabIndex = 47
        Me.DgrOfertas.TeclaMaestro = True
        Me.DgrOfertas.Titulo = "Ofertas"
        Me.DgrOfertas.ValidaCeros = True
        '
        'GrPromocion
        '
        Me.GrPromocion.Controls.Add(Me.DatPromocionF)
        Me.GrPromocion.Controls.Add(Me.DatPromocionI)
        Me.GrPromocion.Controls.Add(Me.Label14)
        Me.GrPromocion.Controls.Add(Me.Label13)
        Me.GrPromocion.Location = New System.Drawing.Point(7, 3)
        Me.GrPromocion.Name = "GrPromocion"
        Me.GrPromocion.P_Edicion = 3
        Me.GrPromocion.Size = New System.Drawing.Size(475, 37)
        Me.GrPromocion.TabIndex = 48
        Me.GrPromocion.TabStop = False
        Me.GrPromocion.Text = "Promocion"
        '
        'DatPromocionF
        '
        Me.DatPromocionF.EditValue = Nothing
        Me.DatPromocionF.EnterMoveNextControl = True
        Me.DatPromocionF.Location = New System.Drawing.Point(255, 13)
        Me.DatPromocionF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatPromocionF.Name = "DatPromocionF"
        Me.DatPromocionF.P_Defecto = CType(0, Byte)
        Me.DatPromocionF.P_HgiNavegar = Nothing
        Me.DatPromocionF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatPromocionF.Properties.Appearance.Options.UseFont = True
        Me.DatPromocionF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatPromocionF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatPromocionF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatPromocionF.Size = New System.Drawing.Size(94, 20)
        Me.DatPromocionF.TabIndex = 50
        '
        'DatPromocionI
        '
        Me.DatPromocionI.EditValue = Nothing
        Me.DatPromocionI.EnterMoveNextControl = True
        Me.DatPromocionI.Location = New System.Drawing.Point(81, 13)
        Me.DatPromocionI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatPromocionI.Name = "DatPromocionI"
        Me.DatPromocionI.P_Defecto = CType(0, Byte)
        Me.DatPromocionI.P_HgiNavegar = Nothing
        Me.DatPromocionI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatPromocionI.Properties.Appearance.Options.UseFont = True
        Me.DatPromocionI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatPromocionI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatPromocionI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatPromocionI.Size = New System.Drawing.Size(93, 20)
        Me.DatPromocionI.TabIndex = 49
        '
        'Label14
        '
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label14.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label14.Location = New System.Drawing.Point(180, 14)
        Me.Label14.Name = "Label14"
        Me.Label14.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label14.Size = New System.Drawing.Size(69, 17)
        Me.Label14.TabIndex = 48
        Me.Label14.Text = "Hasta"
        '
        'Label13
        '
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label13.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label13.Location = New System.Drawing.Point(6, 13)
        Me.Label13.Name = "Label13"
        Me.Label13.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label13.Size = New System.Drawing.Size(69, 17)
        Me.Label13.TabIndex = 47
        Me.Label13.Text = "Desde"
        '
        'FrmOfertas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(957, 432)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOfertas"
        Me.Text = "Parametrización de Ofertas"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.DgrOfertas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrPromocion.ResumeLayout(False)
        CType(Me.DatPromocionF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatPromocionF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatPromocionI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatPromocionI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents DgrOfertas As FworkHgi.HgiGrid
	Friend WithEvents GrPromocion As FworkHgi.HgiGroup
	Friend WithEvents DatPromocionF As FworkHgi.HgiFecha
	Friend WithEvents DatPromocionI As FworkHgi.HgiFecha
	Public WithEvents Label14 As System.Windows.Forms.Label
	Public WithEvents Label13 As System.Windows.Forms.Label
	Friend WithEvents CmdConsultar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents TblProducto As FworkHgi.HgiComboTabla
	Friend WithEvents TblDescuento As FworkHgi.HgiComboTabla
End Class
