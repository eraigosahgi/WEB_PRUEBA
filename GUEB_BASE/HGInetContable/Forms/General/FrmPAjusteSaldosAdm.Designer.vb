<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPAjusteSaldosAdm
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
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.TblComprobante = New FworkHgi.HgiComboTabla()
		Me.DgrDetalle = New FworkHgi.HgiGrid()
		Me.TblGrupo = New FworkHgi.HgiComboTabla()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.CmdGenerar = New FworkHgi.HgiBoton()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.TxtDetalle = New FworkHgi.HgiText()
		Me.DatFecha = New FworkHgi.HgiFecha()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.TxtDocumento = New FworkHgi.HgiText()
		Me.PanelTitulo.SuspendLayout
		CType(Me.DgrDetalle,System.ComponentModel.ISupportInitialize).BeginInit
		Me.PanelPpal.SuspendLayout
		CType(Me.TxtDetalle.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFecha.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFecha.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtDocumento.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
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
		Me.PanelTitulo.Location = New System.Drawing.Point(12, 6)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = true
		Me.PanelTitulo.Size = New System.Drawing.Size(568, 35)
		Me.PanelTitulo.TabIndex = 2
		'
		'LblTitulo
		'
		Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
		Me.LblTitulo.Name = "LblTitulo"
		Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
		Me.LblTitulo.TabIndex = 0
		Me.LblTitulo.Text = "LabelControl1"
		'
		'TblComprobante
		'
		Me.TblComprobante._EsConsulta = false
		Me.TblComprobante._EsGrid = false
		Me.TblComprobante._EsPersonaliza = false
		Me.TblComprobante._EsTactil = false
		Me.TblComprobante.BackColor = System.Drawing.Color.Transparent
		Me.TblComprobante.CampoClave1 = Nothing
		Me.TblComprobante.CampoDes = Nothing
		Me.TblComprobante.Location = New System.Drawing.Point(14, 277)
		Me.TblComprobante.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblComprobante.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblComprobante.Name = "TblComprobante"
		Me.TblComprobante.P_Edicion = 1
		Me.TblComprobante.P_STT = Nothing
		Me.TblComprobante.P_Tooltip = Nothing
		Me.TblComprobante.PReadOnly = false
		Me.TblComprobante.Size = New System.Drawing.Size(432, 20)
		Me.TblComprobante.TabIndex = 2
		Me.TblComprobante.Tabla = "TblComprobantes"
		Me.TblComprobante.titulo = "Comprobante"
		'
		'DgrDetalle
		'
		Me.DgrDetalle.Adicionar = true
		Me.DgrDetalle.AutoGuardar = false
		Me.DgrDetalle.CamposAnt = true
		Me.DgrDetalle.Defecto = true
		Me.DgrDetalle.DesactivarEvento = false
		Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrDetalle.Location = New System.Drawing.Point(0, 29)
		Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = false
		Me.DgrDetalle.MuestraGrupo = false
		Me.DgrDetalle.MuestraTitulo = false
		Me.DgrDetalle.Name = "DgrDetalle"
		Me.DgrDetalle.P_Edicion = 1
		Me.DgrDetalle.Size = New System.Drawing.Size(550, 186)
		Me.DgrDetalle.SoloLectura = false
		Me.DgrDetalle.SoloLecturaW = false
		Me.DgrDetalle.TabIndex = 1
		Me.DgrDetalle.TeclaMaestro = false
		Me.DgrDetalle.Titulo = Nothing
		Me.DgrDetalle.ValidaCeros = true
		'
		'TblGrupo
		'
		Me.TblGrupo._EsConsulta = false
		Me.TblGrupo._EsGrid = false
		Me.TblGrupo._EsPersonaliza = false
		Me.TblGrupo._EsTactil = false
		Me.TblGrupo.BackColor = System.Drawing.Color.Transparent
		Me.TblGrupo.CampoClave1 = Nothing
		Me.TblGrupo.CampoDes = Nothing
		Me.TblGrupo.Location = New System.Drawing.Point(14, 3)
		Me.TblGrupo.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblGrupo.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblGrupo.Name = "TblGrupo"
		Me.TblGrupo.P_Edicion = 1
		Me.TblGrupo.P_STT = Nothing
		Me.TblGrupo.P_Tooltip = Nothing
		Me.TblGrupo.PReadOnly = false
		Me.TblGrupo.Size = New System.Drawing.Size(432, 20)
		Me.TblGrupo.TabIndex = 0
		Me.TblGrupo.Tabla = "TblConGrupos"
		Me.TblGrupo.titulo = "Grupo"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = true
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.CmdGenerar)
		Me.PanelPpal.Controls.Add(Me.HgiLabel2)
		Me.PanelPpal.Controls.Add(Me.TxtDetalle)
		Me.PanelPpal.Controls.Add(Me.DatFecha)
		Me.PanelPpal.Controls.Add(Me.HgiLabel1)
		Me.PanelPpal.Controls.Add(Me.HgiLabel3)
		Me.PanelPpal.Controls.Add(Me.TxtDocumento)
		Me.PanelPpal.Controls.Add(Me.TblComprobante)
		Me.PanelPpal.Controls.Add(Me.DgrDetalle)
		Me.PanelPpal.Controls.Add(Me.TblGrupo)
		Me.PanelPpal.CornerRadius = 20
		Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelPpal.Gradient = true
		Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelPpal.GradientOffset = 1!
		Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelPpal.Grayscale = false
		Me.PanelPpal.Image = Nothing
		Me.PanelPpal.ImageAlpha = 75
		Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelPpal.Location = New System.Drawing.Point(12, 42)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = true
		Me.PanelPpal.Size = New System.Drawing.Size(568, 386)
		Me.PanelPpal.TabIndex = 3
		'
		'CmdGenerar
		'
		Me.CmdGenerar.DeshabilitaM = true
		Me.CmdGenerar.Location = New System.Drawing.Point(458, 334)
		Me.CmdGenerar.Name = "CmdGenerar"
		Me.CmdGenerar.Oculta = false
		Me.CmdGenerar.P_Edicion = 1
		Me.CmdGenerar.Size = New System.Drawing.Size(68, 26)
		Me.CmdGenerar.TabIndex = 26
		Me.CmdGenerar.Text = "Generar"
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiLabel2.Appearance.Options.UseFont = true
		Me.HgiLabel2.Location = New System.Drawing.Point(14, 340)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0,Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(33, 20)
		Me.HgiLabel2.TabIndex = 9
		Me.HgiLabel2.Text = "&Detalle"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtDetalle
		'
		Me.TxtDetalle.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDetalle.EnterMoveNextControl = true
		Me.TxtDetalle.Location = New System.Drawing.Point(86, 340)
		Me.TxtDetalle.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDetalle.Name = "TxtDetalle"
		Me.TxtDetalle.P_Defecto = CType(1,Byte)
		Me.TxtDetalle.P_Edicion = 1
		Me.TxtDetalle.P_HgiNavegar = Nothing
		Me.TxtDetalle.P_Muestra = true
		Me.TxtDetalle.P_Tabla = ""
		Me.TxtDetalle.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TxtDetalle.Properties.Appearance.Options.UseFont = true
		Me.TxtDetalle.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtDetalle.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDetalle.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtDetalle.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDetalle.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDetalle.Size = New System.Drawing.Size(360, 20)
		Me.TxtDetalle.TabIndex = 10
		Me.TxtDetalle.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'DatFecha
		'
		Me.DatFecha.EditValue = Nothing
		Me.DatFecha.EnterMoveNextControl = true
		Me.DatFecha.Location = New System.Drawing.Point(86, 319)
		Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFecha.Name = "DatFecha"
		Me.DatFecha.P_Defecto = CType(0,Byte)
		Me.DatFecha.P_HgiNavegar = Nothing
		Me.DatFecha.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.DatFecha.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.DatFecha.Properties.Appearance.Options.UseBackColor = true
		Me.DatFecha.Properties.Appearance.Options.UseFont = true
		Me.DatFecha.Properties.Appearance.Options.UseForeColor = true
		Me.DatFecha.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.DatFecha.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.DatFecha.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.DatFecha.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.DatFecha.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.DatFecha.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.DatFecha.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.DatFecha.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFecha.Properties.ValidateOnEnterKey = true
		Me.DatFecha.Size = New System.Drawing.Size(88, 20)
		Me.DatFecha.TabIndex = 6
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiLabel1.Appearance.Options.UseFont = true
		Me.HgiLabel1.Location = New System.Drawing.Point(14, 320)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0,Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(29, 20)
		Me.HgiLabel1.TabIndex = 5
		Me.HgiLabel1.Text = "Fecha"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiLabel3.Appearance.Options.UseFont = true
		Me.HgiLabel3.Location = New System.Drawing.Point(14, 299)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0,Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(54, 20)
		Me.HgiLabel3.TabIndex = 3
		Me.HgiLabel3.Text = "&Documento"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtDocumento
		'
		Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDocumento.EnterMoveNextControl = true
		Me.TxtDocumento.Location = New System.Drawing.Point(86, 298)
		Me.TxtDocumento.Name = "TxtDocumento"
		Me.TxtDocumento.P_Defecto = CType(0,Byte)
		Me.TxtDocumento.P_Edicion = 1
		Me.TxtDocumento.P_HgiNavegar = Nothing
		Me.TxtDocumento.P_Muestra = true
		Me.TxtDocumento.P_Tabla = ""
		Me.TxtDocumento.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDocumento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtDocumento.Properties.Appearance.Options.UseBackColor = true
		Me.TxtDocumento.Properties.Appearance.Options.UseForeColor = true
		Me.TxtDocumento.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtDocumento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDocumento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtDocumento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtDocumento.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtDocumento.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtDocumento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtDocumento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtDocumento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDocumento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDocumento.Size = New System.Drawing.Size(66, 20)
		Me.TxtDocumento.TabIndex = 4
		Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'FrmPAjusteSaldosAdm
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(584, 435)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Name = "FrmPAjusteSaldosAdm"
		Me.Text = "Ajuste Saldos Adm"
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelTitulo.PerformLayout
		CType(Me.DgrDetalle,System.ComponentModel.ISupportInitialize).EndInit
		Me.PanelPpal.ResumeLayout(false)
		Me.PanelPpal.PerformLayout
		CType(Me.TxtDetalle.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFecha.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFecha.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtDocumento.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub

	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Friend WithEvents TblComprobante As FworkHgi.HgiComboTabla
	Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
	Friend WithEvents TblGrupo As FworkHgi.HgiComboTabla
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Friend WithEvents TxtDetalle As FworkHgi.HgiText
	Friend WithEvents DatFecha As FworkHgi.HgiFecha
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents TxtDocumento As FworkHgi.HgiText
End Class
