<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmTransporteDatosCon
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
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTransporteDatosCon))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.HgiTab1 = New FworkHgi.HgiTab()
		Me.Recibir = New DevExpress.XtraTab.XtraTabPage()
		Me.CmdRecibir = New FworkHgi.HgiBoton()
		Me.HgiGroup2 = New FworkHgi.HgiGroup()
		Me.Comprobante = New FworkHgi.HgiComboTabla()
		Me.Intervalo = New FworkHgi.IntervaloReporte()
		Me.ChkComprobantes = New FworkHgi.HgiCheck()
		Me.ChkActualizaExistentes = New FworkHgi.HgiCheck()
		Me.ChkEliminarExistentes = New FworkHgi.HgiCheck()
		Me.CmdEnviar = New FworkHgi.HgiBoton()
		Me.HgiGroup1 = New FworkHgi.HgiGroup()
		Me.ChkPlanContable = New FworkHgi.HgiCheck()
		Me.ChkTerceros = New FworkHgi.HgiCheck()
		Me.ChkActivos = New FworkHgi.HgiCheck()
		Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.HgiTab1.SuspendLayout()
		Me.Recibir.SuspendLayout()
		Me.HgiGroup2.SuspendLayout()
		CType(Me.ChkComprobantes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkActualizaExistentes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkEliminarExistentes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.HgiGroup1.SuspendLayout()
		CType(Me.ChkPlanContable.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkTerceros.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkActivos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 3)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
		Me.PanelTitulo.TabIndex = 23
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.HgiTab1)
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
		Me.PanelPpal.Location = New System.Drawing.Point(3, 39)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(571, 352)
		Me.PanelPpal.TabIndex = 29
		'
		'HgiTab1
		'
		Me.HgiTab1.Location = New System.Drawing.Point(7, 5)
		Me.HgiTab1.LookAndFeel.SkinName = "Black"
		Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
		Me.HgiTab1.Name = "HgiTab1"
		Me.HgiTab1.SelectedTabPage = Me.Recibir
		Me.HgiTab1.Size = New System.Drawing.Size(510, 335)
		Me.HgiTab1.TabIndex = 0
		Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Recibir})
		Me.HgiTab1.TabStop = False
		'
		'Recibir
		'
		Me.Recibir.Controls.Add(Me.CmdRecibir)
		Me.Recibir.Controls.Add(Me.HgiGroup2)
		Me.Recibir.Controls.Add(Me.ChkActualizaExistentes)
		Me.Recibir.Controls.Add(Me.ChkEliminarExistentes)
		Me.Recibir.Controls.Add(Me.CmdEnviar)
		Me.Recibir.Controls.Add(Me.HgiGroup1)
		Me.Recibir.Name = "Recibir"
		Me.Recibir.Size = New System.Drawing.Size(505, 309)
		Me.Recibir.Text = "Datos"
		'
		'CmdRecibir
		'
		Me.CmdRecibir.DeshabilitaM = True
		Me.CmdRecibir.Location = New System.Drawing.Point(381, 254)
		Me.CmdRecibir.Name = "CmdRecibir"
		Me.CmdRecibir.Oculta = False
		Me.CmdRecibir.P_Edicion = CType(1, Byte)
		Me.CmdRecibir.Size = New System.Drawing.Size(53, 30)
		Me.CmdRecibir.TabIndex = 31
		Me.CmdRecibir.Text = "Recibir"
		'
		'HgiGroup2
		'
		Me.HgiGroup2.Controls.Add(Me.Comprobante)
		Me.HgiGroup2.Controls.Add(Me.Intervalo)
		Me.HgiGroup2.Controls.Add(Me.ChkComprobantes)
		Me.HgiGroup2.Location = New System.Drawing.Point(4, 79)
		Me.HgiGroup2.Name = "HgiGroup2"
		Me.HgiGroup2.P_Edicion = CType(1, Byte)
		Me.HgiGroup2.Size = New System.Drawing.Size(308, 205)
		Me.HgiGroup2.TabIndex = 30
		Me.HgiGroup2.TabStop = False
		Me.HgiGroup2.Text = "Movimiento"
		'
		'Comprobante
		'
		Me.Comprobante._EsConsulta = True
		Me.Comprobante._EsGrid = False
		Me.Comprobante._EsPersonaliza = False
		Me.Comprobante._EsTactil = False
		Me.Comprobante.BackColor = System.Drawing.Color.Transparent
		Me.Comprobante.CampoClave1 = Nothing
		Me.Comprobante.CampoDes = Nothing
		Me.Comprobante.Location = New System.Drawing.Point(7, 18)
		Me.Comprobante.MaximumSize = New System.Drawing.Size(500, 20)
		Me.Comprobante.MinimumSize = New System.Drawing.Size(150, 20)
		Me.Comprobante.Name = "Comprobante"
		Me.Comprobante.P_Edicion = CType(1, Byte)
		Me.Comprobante.P_STT = Nothing
		Me.Comprobante.P_Tooltip = Nothing
		Me.Comprobante.PReadOnly = False
		Me.Comprobante.Size = New System.Drawing.Size(301, 20)
		Me.Comprobante.TabIndex = 32
		Me.Comprobante.Tabla = "TblComprobantes"
		Me.Comprobante.titulo = "Comprobante"
		'
		'Intervalo
		'
		Me.Intervalo.Location = New System.Drawing.Point(6, 40)
		Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MuestraHora = False
		Me.Intervalo.Name = "Intervalo"
		Me.Intervalo.Size = New System.Drawing.Size(178, 85)
		Me.Intervalo.TabIndex = 31
		'
		'ChkComprobantes
		'
		Me.ChkComprobantes.DeshabilitaM = True
		Me.ChkComprobantes.Location = New System.Drawing.Point(190, 38)
		Me.ChkComprobantes.Name = "ChkComprobantes"
		Me.ChkComprobantes.P_Edicion = CType(1, Byte)
		Me.ChkComprobantes.Properties.AutoHeight = False
		Me.ChkComprobantes.Properties.AutoWidth = True
		Me.ChkComprobantes.Properties.Caption = "Comprobantes"
		Me.ChkComprobantes.Size = New System.Drawing.Size(92, 19)
		Me.ChkComprobantes.TabIndex = 29
		'
		'ChkActualizaExistentes
		'
		Me.ChkActualizaExistentes.DeshabilitaM = True
		Me.ChkActualizaExistentes.Location = New System.Drawing.Point(316, 224)
		Me.ChkActualizaExistentes.Name = "ChkActualizaExistentes"
		Me.ChkActualizaExistentes.P_Edicion = CType(1, Byte)
		Me.ChkActualizaExistentes.Properties.AutoHeight = False
		Me.ChkActualizaExistentes.Properties.AutoWidth = True
		Me.ChkActualizaExistentes.Properties.Caption = "Actualiza Existentes"
		Me.ChkActualizaExistentes.Size = New System.Drawing.Size(118, 19)
		ToolTipItem1.Text = "Actualiza los registros ya existentes en la tabla remota con los datos actuales"
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.ChkActualizaExistentes.SuperTip = SuperToolTip1
		Me.ChkActualizaExistentes.TabIndex = 28
		'
		'ChkEliminarExistentes
		'
		Me.ChkEliminarExistentes.DeshabilitaM = True
		Me.ChkEliminarExistentes.Location = New System.Drawing.Point(316, 204)
		Me.ChkEliminarExistentes.Name = "ChkEliminarExistentes"
		Me.ChkEliminarExistentes.P_Edicion = CType(1, Byte)
		Me.ChkEliminarExistentes.Properties.AutoHeight = False
		Me.ChkEliminarExistentes.Properties.AutoWidth = True
		Me.ChkEliminarExistentes.Properties.Caption = "Eliminar Existentes"
		Me.ChkEliminarExistentes.Size = New System.Drawing.Size(111, 19)
		ToolTipItem2.Text = "Elimina Datos existentes de lo enviado en la Bd. Remota"
		SuperToolTip2.Items.Add(ToolTipItem2)
		Me.ChkEliminarExistentes.SuperTip = SuperToolTip2
		Me.ChkEliminarExistentes.TabIndex = 27
		'
		'CmdEnviar
		'
		Me.CmdEnviar.DeshabilitaM = True
		Me.CmdEnviar.Location = New System.Drawing.Point(322, 254)
		Me.CmdEnviar.Name = "CmdEnviar"
		Me.CmdEnviar.Oculta = False
		Me.CmdEnviar.P_Edicion = CType(1, Byte)
		Me.CmdEnviar.Size = New System.Drawing.Size(53, 30)
		Me.CmdEnviar.TabIndex = 19
		Me.CmdEnviar.Text = "Enviar"
		'
		'HgiGroup1
		'
		Me.HgiGroup1.Controls.Add(Me.ChkPlanContable)
		Me.HgiGroup1.Controls.Add(Me.ChkTerceros)
		Me.HgiGroup1.Controls.Add(Me.ChkActivos)
		Me.HgiGroup1.Location = New System.Drawing.Point(4, 2)
		Me.HgiGroup1.Name = "HgiGroup1"
		Me.HgiGroup1.P_Edicion = CType(1, Byte)
		Me.HgiGroup1.Size = New System.Drawing.Size(308, 71)
		Me.HgiGroup1.TabIndex = 18
		Me.HgiGroup1.TabStop = False
		Me.HgiGroup1.Text = "Maestros"
		'
		'ChkPlanContable
		'
		Me.ChkPlanContable.DeshabilitaM = True
		Me.ChkPlanContable.Location = New System.Drawing.Point(7, 11)
		Me.ChkPlanContable.Name = "ChkPlanContable"
		Me.ChkPlanContable.P_Edicion = CType(1, Byte)
		Me.ChkPlanContable.Properties.AutoHeight = False
		Me.ChkPlanContable.Properties.AutoWidth = True
		Me.ChkPlanContable.Properties.Caption = "Plan Contable"
		Me.ChkPlanContable.Size = New System.Drawing.Size(88, 19)
		Me.ChkPlanContable.TabIndex = 3
		'
		'ChkTerceros
		'
		Me.ChkTerceros.DeshabilitaM = True
		Me.ChkTerceros.Location = New System.Drawing.Point(6, 46)
		Me.ChkTerceros.Name = "ChkTerceros"
		Me.ChkTerceros.P_Edicion = CType(1, Byte)
		Me.ChkTerceros.Properties.AutoHeight = False
		Me.ChkTerceros.Properties.AutoWidth = True
		Me.ChkTerceros.Properties.Caption = "Terceros"
		Me.ChkTerceros.Size = New System.Drawing.Size(64, 19)
		Me.ChkTerceros.TabIndex = 2
		'
		'ChkActivos
		'
		Me.ChkActivos.DeshabilitaM = True
		Me.ChkActivos.Location = New System.Drawing.Point(7, 28)
		Me.ChkActivos.Name = "ChkActivos"
		Me.ChkActivos.P_Edicion = CType(1, Byte)
		Me.ChkActivos.Properties.AutoHeight = False
		Me.ChkActivos.Properties.AutoWidth = True
		Me.ChkActivos.Properties.Caption = "Activos"
		Me.ChkActivos.Size = New System.Drawing.Size(57, 19)
		Me.ChkActivos.TabIndex = 1
		'
		'FrmTransporteDatosCon
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(587, 491)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmTransporteDatosCon"
		Me.Text = "Transporte de Datos"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		Me.PanelPpal.ResumeLayout(False)
		CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.HgiTab1.ResumeLayout(False)
		Me.Recibir.ResumeLayout(False)
		Me.HgiGroup2.ResumeLayout(False)
		CType(Me.ChkComprobantes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkActualizaExistentes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkEliminarExistentes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.HgiGroup1.ResumeLayout(False)
		CType(Me.ChkPlanContable.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkTerceros.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkActivos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
	Friend WithEvents HgiTab1 As FworkHgi.HgiTab
	Friend WithEvents Recibir As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents CmdEnviar As FworkHgi.HgiBoton
	Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
	Friend WithEvents ChkTerceros As FworkHgi.HgiCheck
	Friend WithEvents ChkActivos As FworkHgi.HgiCheck
	Friend WithEvents ChkEliminarExistentes As FworkHgi.HgiCheck
	Friend WithEvents ChkActualizaExistentes As FworkHgi.HgiCheck
	Friend WithEvents ChkComprobantes As FworkHgi.HgiCheck
	Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
	Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
	Friend WithEvents ChkPlanContable As FworkHgi.HgiCheck
	Friend WithEvents CmdRecibir As FworkHgi.HgiBoton
	Friend WithEvents Comprobante As FworkHgi.HgiComboTabla
End Class
