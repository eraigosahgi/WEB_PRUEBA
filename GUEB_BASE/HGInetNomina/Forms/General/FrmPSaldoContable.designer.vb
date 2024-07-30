Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPSaldoContable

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
		Dim DxPopupMenu1 As DevExpress.Utils.Menu.DXPopupMenu = New DevExpress.Utils.Menu.DXPopupMenu()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPSaldoContable))
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
		Me.XmCCosto = New FworkHgi.HgiComboTabla()
		Me.XmSucursal = New FworkHgi.HgiComboTabla()
		Me.TblConcepto = New FworkHgi.HgiComboTabla()
		Me.CmdNovedad = New FworkHgi.HgiBoton()
		Me.HgiGrid1 = New FworkHgi.HgiGrid()
		Me.TblEmpleados = New FworkHgi.HgiComboTabla()
		Me.CmdCargar = New FworkHgi.HgiBoton()
		Me.TblCuenta = New FworkHgi.HgiComboTabla()
		Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
		Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.HgiImprimir = New FworkHgi.HgiImprimir()
		Me.PanelPpal.SuspendLayout()
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelTitulo.SuspendLayout()
		Me.SuspendLayout()
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.HgiImprimir)
		Me.PanelPpal.Controls.Add(Me.TblSubCCosto)
		Me.PanelPpal.Controls.Add(Me.XmCCosto)
		Me.PanelPpal.Controls.Add(Me.XmSucursal)
		Me.PanelPpal.Controls.Add(Me.TblConcepto)
		Me.PanelPpal.Controls.Add(Me.CmdNovedad)
		Me.PanelPpal.Controls.Add(Me.HgiGrid1)
		Me.PanelPpal.Controls.Add(Me.TblEmpleados)
		Me.PanelPpal.Controls.Add(Me.CmdCargar)
		Me.PanelPpal.Controls.Add(Me.TblCuenta)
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
		Me.PanelPpal.Location = New System.Drawing.Point(1, 37)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(523, 311)
		Me.PanelPpal.TabIndex = 17
		'
		'TblSubCCosto
		'
		Me.TblSubCCosto._EsConsulta = True
		Me.TblSubCCosto._EsGrid = False
		Me.TblSubCCosto._EsPersonaliza = False
		Me.TblSubCCosto._EsTactil = False
		Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
		Me.TblSubCCosto.CampoClave1 = Nothing
		Me.TblSubCCosto.CampoDes = Nothing
		Me.TblSubCCosto.Location = New System.Drawing.Point(3, 87)
		Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblSubCCosto.Name = "TblSubCCosto"
		Me.TblSubCCosto.P_Edicion = CType(1, Byte)
		Me.TblSubCCosto.P_STT = Nothing
		Me.TblSubCCosto.P_Tooltip = Nothing
		Me.TblSubCCosto.PReadOnly = False
		Me.TblSubCCosto.Size = New System.Drawing.Size(328, 20)
		Me.TblSubCCosto.TabIndex = 12
		Me.TblSubCCosto.Tabla = "TblSubCCosto"
		Me.TblSubCCosto.titulo = "Sub CCosto"
		'
		'XmCCosto
		'
		Me.XmCCosto._EsConsulta = True
		Me.XmCCosto._EsGrid = False
		Me.XmCCosto._EsPersonaliza = False
		Me.XmCCosto._EsTactil = False
		Me.XmCCosto.BackColor = System.Drawing.Color.Transparent
		Me.XmCCosto.CampoClave1 = Nothing
		Me.XmCCosto.CampoDes = Nothing
		Me.XmCCosto.Location = New System.Drawing.Point(3, 66)
		Me.XmCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.XmCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.XmCCosto.Name = "XmCCosto"
		Me.XmCCosto.P_Edicion = CType(1, Byte)
		Me.XmCCosto.P_STT = Nothing
		Me.XmCCosto.P_Tooltip = Nothing
		Me.XmCCosto.PReadOnly = False
		Me.XmCCosto.Size = New System.Drawing.Size(328, 20)
		Me.XmCCosto.TabIndex = 11
		Me.XmCCosto.Tabla = "TblCCosto"
		Me.XmCCosto.titulo = "CCosto"
		'
		'XmSucursal
		'
		Me.XmSucursal._EsConsulta = True
		Me.XmSucursal._EsGrid = False
		Me.XmSucursal._EsPersonaliza = False
		Me.XmSucursal._EsTactil = False
		Me.XmSucursal.BackColor = System.Drawing.Color.Transparent
		Me.XmSucursal.CampoClave1 = Nothing
		Me.XmSucursal.CampoDes = Nothing
		Me.XmSucursal.Location = New System.Drawing.Point(3, 45)
		Me.XmSucursal.MaximumSize = New System.Drawing.Size(500, 20)
		Me.XmSucursal.MinimumSize = New System.Drawing.Size(150, 20)
		Me.XmSucursal.Name = "XmSucursal"
		Me.XmSucursal.P_Edicion = CType(1, Byte)
		Me.XmSucursal.P_STT = Nothing
		Me.XmSucursal.P_Tooltip = Nothing
		Me.XmSucursal.PReadOnly = False
		Me.XmSucursal.Size = New System.Drawing.Size(328, 20)
		Me.XmSucursal.TabIndex = 10
		Me.XmSucursal.Tabla = "TblSucursales"
		Me.XmSucursal.titulo = "Sucursal"
		'
		'TblConcepto
		'
		Me.TblConcepto._EsConsulta = False
		Me.TblConcepto._EsGrid = False
		Me.TblConcepto._EsPersonaliza = False
		Me.TblConcepto._EsTactil = False
		Me.TblConcepto.BackColor = System.Drawing.Color.Transparent
		Me.TblConcepto.CampoClave1 = Nothing
		Me.TblConcepto.CampoDes = Nothing
		Me.TblConcepto.Location = New System.Drawing.Point(3, 268)
		Me.TblConcepto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblConcepto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblConcepto.Name = "TblConcepto"
		Me.TblConcepto.P_Edicion = CType(1, Byte)
		Me.TblConcepto.P_STT = Nothing
		Me.TblConcepto.P_Tooltip = Nothing
		Me.TblConcepto.PReadOnly = False
		Me.TblConcepto.Size = New System.Drawing.Size(328, 20)
		Me.TblConcepto.TabIndex = 8
		Me.TblConcepto.Tabla = "TblConceptosNom"
		Me.TblConcepto.titulo = "Concepto"
		'
		'CmdNovedad
		'
		Me.CmdNovedad.DeshabilitaM = True
		Me.CmdNovedad.Location = New System.Drawing.Point(365, 268)
		Me.CmdNovedad.Name = "CmdNovedad"
		Me.CmdNovedad.Oculta = False
		Me.CmdNovedad.P_Edicion = CType(1, Byte)
		Me.CmdNovedad.Size = New System.Drawing.Size(108, 25)
		Me.CmdNovedad.TabIndex = 9
		Me.CmdNovedad.Text = "Crea Novedad"
		'
		'HgiGrid1
		'
		Me.HgiGrid1.Adicionar = True
		Me.HgiGrid1.AutoGuardar = False
		Me.HgiGrid1.CamposAnt = True
		Me.HgiGrid1.Defecto = True
		Me.HgiGrid1.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.HgiGrid1.Location = New System.Drawing.Point(11, 127)
		Me.HgiGrid1.LookAndFeel.SkinName = "Black"
		Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
		Me.HgiGrid1.MuestraGrupo = False
		Me.HgiGrid1.MuestraTitulo = False
		Me.HgiGrid1.Name = "HgiGrid1"
		Me.HgiGrid1.P_Edicion = CType(1, Byte)
		Me.HgiGrid1.Size = New System.Drawing.Size(222, 135)
		Me.HgiGrid1.SoloLectura = False
		Me.HgiGrid1.SoloLecturaW = False
		Me.HgiGrid1.TabIndex = 7
		Me.HgiGrid1.TeclaMaestro = False
		Me.HgiGrid1.Titulo = Nothing
		Me.HgiGrid1.ValidaCeros = True
		'
		'TblEmpleados
		'
		Me.TblEmpleados._EsConsulta = True
		Me.TblEmpleados._EsGrid = False
		Me.TblEmpleados._EsPersonaliza = False
		Me.TblEmpleados._EsTactil = False
		Me.TblEmpleados.BackColor = System.Drawing.Color.Transparent
		Me.TblEmpleados.CampoClave1 = Nothing
		Me.TblEmpleados.CampoDes = Nothing
		Me.TblEmpleados.Location = New System.Drawing.Point(3, 24)
		Me.TblEmpleados.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblEmpleados.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblEmpleados.Name = "TblEmpleados"
		Me.TblEmpleados.P_Edicion = CType(1, Byte)
		Me.TblEmpleados.P_STT = Nothing
		Me.TblEmpleados.P_Tooltip = Nothing
		Me.TblEmpleados.PReadOnly = False
		Me.TblEmpleados.Size = New System.Drawing.Size(328, 20)
		Me.TblEmpleados.TabIndex = 5
		Me.TblEmpleados.Tabla = "TblEmpleados"
		Me.TblEmpleados.titulo = "Empleado"
		'
		'CmdCargar
		'
		Me.CmdCargar.DeshabilitaM = True
		Me.CmdCargar.Location = New System.Drawing.Point(365, 5)
		Me.CmdCargar.Name = "CmdCargar"
		Me.CmdCargar.Oculta = False
		Me.CmdCargar.P_Edicion = CType(1, Byte)
		Me.CmdCargar.Size = New System.Drawing.Size(108, 25)
		Me.CmdCargar.TabIndex = 6
		Me.CmdCargar.Text = "Cargar"
		'
		'TblCuenta
		'
		Me.TblCuenta._EsConsulta = False
		Me.TblCuenta._EsGrid = False
		Me.TblCuenta._EsPersonaliza = False
		Me.TblCuenta._EsTactil = False
		Me.TblCuenta.BackColor = System.Drawing.Color.Transparent
		Me.TblCuenta.CampoClave1 = Nothing
		Me.TblCuenta.CampoDes = Nothing
		Me.TblCuenta.Location = New System.Drawing.Point(3, 3)
		Me.TblCuenta.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCuenta.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCuenta.Name = "TblCuenta"
		Me.TblCuenta.P_Edicion = CType(1, Byte)
		Me.TblCuenta.P_STT = Nothing
		Me.TblCuenta.P_Tooltip = Nothing
		Me.TblCuenta.PReadOnly = False
		Me.TblCuenta.Size = New System.Drawing.Size(328, 20)
		Me.TblCuenta.TabIndex = 0
		Me.TblCuenta.Tabla = "TblPlanContable"
		Me.TblCuenta.titulo = "Cuenta"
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
		Me.PanelTitulo.Location = New System.Drawing.Point(1, 1)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(523, 35)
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
		'HgiImprimir
		'
		DxPopupMenu1.BeginGroup = False
		DxPopupMenu1.Caption = ""
		DxPopupMenu1.Enabled = True
		DxPopupMenu1.Image = Nothing
		DxPopupMenu1.ImageDisabled = Nothing
		DxPopupMenu1.IsRightToLeft = False
		DxPopupMenu1.LargeImage = Nothing
		DxPopupMenu1.LargeImageDisabled = Nothing
		DxPopupMenu1.OwnerPopup = Nothing
		DxPopupMenu1.Priority = DevExpress.Utils.Menu.DXMenuItemPriority.Normal
		DxPopupMenu1.Shortcut = System.Windows.Forms.Shortcut.None
		DxPopupMenu1.SuperTip = Nothing
		DxPopupMenu1.Tag = Nothing
		DxPopupMenu1.Visible = True
		'Me.HgiImprimir.DropDownControl = DxPopupMenu1
		Me.HgiImprimir.Image = CType(resources.GetObject("HgiImprimir.Image"), System.Drawing.Image)
		Me.HgiImprimir.Location = New System.Drawing.Point(365, 236)
		Me.HgiImprimir.Name = "HgiImprimir"
		Me.HgiImprimir.Size = New System.Drawing.Size(101, 26)
		Me.HgiImprimir.TabIndex = 18
		Me.HgiImprimir.Text = "Generar"
		'
		'FrmPSaldoContable
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(527, 350)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmPSaldoContable"
		Me.Opacity = 0.0R
		Me.Text = "Proceso de Saldo Contable"
		Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
		Me.PanelPpal.ResumeLayout(False)
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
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
	Friend WithEvents TblCuenta As FworkHgi.HgiComboTabla
	Friend WithEvents CmdCargar As FworkHgi.HgiBoton
	Friend WithEvents TblEmpleados As FworkHgi.HgiComboTabla
	Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
	Friend WithEvents CmdNovedad As FworkHgi.HgiBoton
	Friend WithEvents TblConcepto As FworkHgi.HgiComboTabla
	Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
	Friend WithEvents XmCCosto As FworkHgi.HgiComboTabla
	Friend WithEvents XmSucursal As FworkHgi.HgiComboTabla
	Friend WithEvents HgiImprimir As FworkHgi.HgiImprimir


End Class
