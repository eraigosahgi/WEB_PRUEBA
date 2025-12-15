Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmInterfazBiometrico

	<System.Diagnostics.DebuggerNonUserCode()> _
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
	<System.Diagnostics.DebuggerStepThrough()> _
	Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmInterfazBiometrico))
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.TblDispositivo = New FworkHgi.HgiComboTabla()
		Me.CmdCrearEmpleados = New DevExpress.XtraEditors.SimpleButton()
		Me.CmdConectar = New DevExpress.XtraEditors.SimpleButton()
		Me.CmdCargarEmpleados = New DevExpress.XtraEditors.SimpleButton()
		Me.DgrEmpleados = New FworkHgi.HgiGrid()
		Me.CboPerfil = New FworkHgi.HgiComboMultiple()
		Me.HgiLabel68 = New FworkHgi.HgiLabel()
		Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelPpal.SuspendLayout()
		CType(Me.DgrEmpleados, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboPerfil.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelTitulo.SuspendLayout()
		Me.SuspendLayout()
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.TblDispositivo)
		Me.PanelPpal.Controls.Add(Me.CmdCrearEmpleados)
		Me.PanelPpal.Controls.Add(Me.CmdConectar)
		Me.PanelPpal.Controls.Add(Me.CmdCargarEmpleados)
		Me.PanelPpal.Controls.Add(Me.DgrEmpleados)
		Me.PanelPpal.Controls.Add(Me.CboPerfil)
		Me.PanelPpal.Controls.Add(Me.HgiLabel68)
		Me.PanelPpal.CornerRadius = 20
		Me.PanelPpal.Corners = Dna2.Forms.Corner.None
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
		Me.PanelPpal.Location = New System.Drawing.Point(12, 53)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(500, 252)
		Me.PanelPpal.TabIndex = 0
		'
		'TblDispositivo
		'
		Me.TblDispositivo._EsConsulta = False
		Me.TblDispositivo._EsGrid = False
		Me.TblDispositivo._EsPersonaliza = False
		Me.TblDispositivo.BackColor = System.Drawing.Color.Transparent
		Me.TblDispositivo.CampoClave1 = Nothing
		Me.TblDispositivo.CampoDes = Nothing
		Me.TblDispositivo.Location = New System.Drawing.Point(3, 3)
		Me.TblDispositivo.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblDispositivo.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblDispositivo.Name = "TblDispositivo"
		Me.TblDispositivo.P_Edicion = CType(1, Byte)
		Me.TblDispositivo.P_STT = Nothing
		Me.TblDispositivo.P_Tooltip = Nothing
		Me.TblDispositivo.PReadOnly = False
		Me.TblDispositivo.Size = New System.Drawing.Size(350, 20)
		Me.TblDispositivo.TabIndex = 0
		Me.TblDispositivo.Tabla = "TblDispositivos"
		Me.TblDispositivo.titulo = "Biometrico"
		'
		'CmdCrearEmpleados
		'
		Me.CmdCrearEmpleados.Location = New System.Drawing.Point(381, 77)
		Me.CmdCrearEmpleados.Name = "CmdCrearEmpleados"
		Me.CmdCrearEmpleados.Size = New System.Drawing.Size(99, 31)
		Me.CmdCrearEmpleados.TabIndex = 4
		Me.CmdCrearEmpleados.Tag = ""
		Me.CmdCrearEmpleados.Text = "Crear Empleados"
		'
		'CmdConectar
		'
		Me.CmdConectar.Location = New System.Drawing.Point(381, 40)
		Me.CmdConectar.Name = "CmdConectar"
		Me.CmdConectar.Size = New System.Drawing.Size(99, 31)
		Me.CmdConectar.TabIndex = 3
		Me.CmdConectar.Tag = ""
		Me.CmdConectar.Text = "Conectar"
		'
		'CmdCargarEmpleados
		'
		Me.CmdCargarEmpleados.Location = New System.Drawing.Point(381, 3)
		Me.CmdCargarEmpleados.Name = "CmdCargarEmpleados"
		Me.CmdCargarEmpleados.Size = New System.Drawing.Size(99, 31)
		Me.CmdCargarEmpleados.TabIndex = 2
		Me.CmdCargarEmpleados.Tag = ""
		Me.CmdCargarEmpleados.Text = "Cargar Empleados"
		'
		'DgrEmpleados
		'
		Me.DgrEmpleados.Adicionar = True
		Me.DgrEmpleados.AutoGuardar = False
		Me.DgrEmpleados.CamposAnt = True
		Me.DgrEmpleados.Defecto = True
		Me.DgrEmpleados.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrEmpleados.Location = New System.Drawing.Point(13, 40)
		Me.DgrEmpleados.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrEmpleados.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrEmpleados.MuestraGrupo = False
		Me.DgrEmpleados.MuestraTitulo = False
		Me.DgrEmpleados.Name = "DgrEmpleados"
		Me.DgrEmpleados.P_Edicion = CType(1, Byte)
		Me.DgrEmpleados.Size = New System.Drawing.Size(194, 135)
		Me.DgrEmpleados.SoloLectura = False
		Me.DgrEmpleados.SoloLecturaW = False
		Me.DgrEmpleados.TabIndex = 5
		Me.DgrEmpleados.TeclaMaestro = False
		Me.DgrEmpleados.Titulo = Nothing
		Me.DgrEmpleados.ValidaCeros = True
		'
		'CboPerfil
		'
		Me.CboPerfil.EnterMoveNextControl = True
		Me.CboPerfil.Location = New System.Drawing.Point(52, 211)
		Me.CboPerfil.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboPerfil.Name = "CboPerfil"
		Me.CboPerfil.P_Defecto = CType(0, Byte)
		Me.CboPerfil.P_Edicion = CType(1, Byte)
		Me.CboPerfil.P_HgiNavegar = Nothing
		Me.CboPerfil.P_OcultarColumna0 = True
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
		Me.CboPerfil.Size = New System.Drawing.Size(132, 20)
		Me.CboPerfil.TabIndex = 1
		'
		'HgiLabel68
		'
		Me.HgiLabel68.Location = New System.Drawing.Point(13, 211)
		Me.HgiLabel68.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel68.Name = "HgiLabel68"
		Me.HgiLabel68.P_Defecto = CType(0, Byte)
		Me.HgiLabel68.P_Edicion = CType(1, Byte)
		Me.HgiLabel68.Size = New System.Drawing.Size(24, 20)
		Me.HgiLabel68.TabIndex = 56
		Me.HgiLabel68.Text = "Perfil"
		Me.HgiLabel68.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'ColorWithAlpha1
		'
		Me.ColorWithAlpha1.Alpha = 255
		Me.ColorWithAlpha1.Color = System.Drawing.SystemColors.Control
		Me.ColorWithAlpha1.Parent = Nothing
		'
		'ColorWithAlpha2
		'
		Me.ColorWithAlpha2.Alpha = 255
		Me.ColorWithAlpha2.Color = System.Drawing.SystemColors.Control
		Me.ColorWithAlpha2.Parent = Nothing
		'
		'ColorWithAlpha3
		'
		Me.ColorWithAlpha3.Alpha = 255
		Me.ColorWithAlpha3.Color = System.Drawing.SystemColors.Control
		Me.ColorWithAlpha3.Parent = Nothing
		'
		'ColorWithAlpha4
		'
		Me.ColorWithAlpha4.Alpha = 255
		Me.ColorWithAlpha4.Color = System.Drawing.SystemColors.Control
		Me.ColorWithAlpha4.Parent = Nothing
		'
		'ColorWithAlpha5
		'
		Me.ColorWithAlpha5.Alpha = 255
		Me.ColorWithAlpha5.Color = System.Drawing.SystemColors.Control
		Me.ColorWithAlpha5.Parent = Nothing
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
		Me.PanelTitulo.Location = New System.Drawing.Point(12, 12)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(500, 35)
		Me.PanelTitulo.TabIndex = 23
		'
		'LblTitulo
		'
		Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
		Me.LblTitulo.Name = "LblTitulo"
		Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
		Me.LblTitulo.TabIndex = 0
		Me.LblTitulo.Text = "LabelControl1"
		'
		'FrmInterfazBiometrico
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(520, 397)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmInterfazBiometrico"
		Me.Opacity = 0.0R
		Me.Text = "Interfaz Biometrico"
		Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
		Me.PanelPpal.ResumeLayout(False)
		Me.PanelPpal.PerformLayout()
		CType(Me.DgrEmpleados, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboPerfil.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		Me.ResumeLayout(False)

	End Sub
	Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
	Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
	Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
	Friend WithEvents ColorWithAlpha4 As Dna2.Forms.ColorWithAlpha
	Friend WithEvents ColorWithAlpha5 As Dna2.Forms.ColorWithAlpha
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents HgiLabel68 As FworkHgi.HgiLabel
	Friend WithEvents CboPerfil As FworkHgi.HgiComboMultiple
	Friend WithEvents DgrEmpleados As FworkHgi.HgiGrid
	Friend WithEvents CmdCargarEmpleados As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents CmdConectar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents CmdCrearEmpleados As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents TblDispositivo As FworkHgi.HgiComboTabla


End Class
