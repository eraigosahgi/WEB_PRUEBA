<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmTransporteDatos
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTransporteDatos))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.HgiTab1 = New FworkHgi.HgiTab()
		Me.Recibir = New DevExpress.XtraTab.XtraTabPage()
		Me.CmdRecibir = New FworkHgi.HgiBoton()
		Me.HgiGroup2 = New FworkHgi.HgiGroup()
		Me.TblCajasEnv = New FworkHgi.HgiComboTabla()
		Me.ChkMovCaja = New FworkHgi.HgiCheck()
		Me.Intervalo = New FworkHgi.IntervaloReporte()
		Me.ChkPagos = New FworkHgi.HgiCheck()
		Me.TblTransaccionEnv = New FworkHgi.HgiComboTabla()
		Me.ChkDocumentos = New FworkHgi.HgiCheck()
		Me.ChkActualizaExistentes = New FworkHgi.HgiCheck()
		Me.ChkEliminarExistentes = New FworkHgi.HgiCheck()
		Me.CmdEnviar = New FworkHgi.HgiBoton()
		Me.HgiGroup1 = New FworkHgi.HgiGroup()
		Me.ChkTransacciones = New FworkHgi.HgiCheck()
		Me.ChkTerceros = New FworkHgi.HgiCheck()
		Me.ChkProductos = New FworkHgi.HgiCheck()
		Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
		Me.PanelTitulo.SuspendLayout
		Me.PanelPpal.SuspendLayout
		CType(Me.HgiTab1,System.ComponentModel.ISupportInitialize).BeginInit
		Me.HgiTab1.SuspendLayout
		Me.Recibir.SuspendLayout
		Me.HgiGroup2.SuspendLayout
		CType(Me.ChkMovCaja.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkPagos.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkDocumentos.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkActualizaExistentes.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkEliminarExistentes.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.HgiGroup1.SuspendLayout
		CType(Me.ChkTransacciones.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkTerceros.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkProductos.Properties,System.ComponentModel.ISupportInitialize).BeginInit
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
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 3)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = true
		Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
		Me.PanelTitulo.TabIndex = 23
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = true
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.HgiTab1)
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
		Me.PanelPpal.Location = New System.Drawing.Point(3, 39)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = true
		Me.PanelPpal.Size = New System.Drawing.Size(571, 352)
		Me.PanelPpal.TabIndex = 29
		'
		'HgiTab1
		'
		Me.HgiTab1.Location = New System.Drawing.Point(7, 5)
		Me.HgiTab1.LookAndFeel.SkinName = "Black"
		Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = false
		Me.HgiTab1.Name = "HgiTab1"
		Me.HgiTab1.SelectedTabPage = Me.Recibir
		Me.HgiTab1.Size = New System.Drawing.Size(510, 335)
		Me.HgiTab1.TabIndex = 0
		Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Recibir})
		Me.HgiTab1.TabStop = false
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
		Me.Recibir.Tag = -1
		Me.Recibir.Text = "Datos"
		'
		'CmdRecibir
		'
		Me.CmdRecibir.DeshabilitaM = true
		Me.CmdRecibir.Location = New System.Drawing.Point(381, 254)
		Me.CmdRecibir.Name = "CmdRecibir"
		Me.CmdRecibir.Oculta = false
		Me.CmdRecibir.P_Edicion = 1
		Me.CmdRecibir.Size = New System.Drawing.Size(53, 30)
		Me.CmdRecibir.TabIndex = 31
		Me.CmdRecibir.Text = "Recibir"
		'
		'HgiGroup2
		'
		Me.HgiGroup2.Controls.Add(Me.TblCajasEnv)
		Me.HgiGroup2.Controls.Add(Me.ChkMovCaja)
		Me.HgiGroup2.Controls.Add(Me.Intervalo)
		Me.HgiGroup2.Controls.Add(Me.ChkPagos)
		Me.HgiGroup2.Controls.Add(Me.TblTransaccionEnv)
		Me.HgiGroup2.Controls.Add(Me.ChkDocumentos)
		Me.HgiGroup2.Location = New System.Drawing.Point(4, 79)
		Me.HgiGroup2.Name = "HgiGroup2"
		Me.HgiGroup2.P_Edicion = 1
		Me.HgiGroup2.Size = New System.Drawing.Size(308, 205)
		Me.HgiGroup2.TabIndex = 30
		Me.HgiGroup2.TabStop = false
		Me.HgiGroup2.Text = "Movimiento"
		'
		'TblCajasEnv
		'
		Me.TblCajasEnv._EsConsulta = true
		Me.TblCajasEnv._EsGrid = false
		Me.TblCajasEnv._EsPersonaliza = false
		Me.TblCajasEnv._EsTactil = false
		Me.TblCajasEnv.BackColor = System.Drawing.Color.Transparent
		Me.TblCajasEnv.CampoClave1 = Nothing
		Me.TblCajasEnv.CampoDes = Nothing
		Me.TblCajasEnv.Enabled = false
		Me.TblCajasEnv.Location = New System.Drawing.Point(6, 133)
		Me.TblCajasEnv.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCajasEnv.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCajasEnv.Name = "TblCajasEnv"
		Me.TblCajasEnv.P_Edicion = 1
		Me.TblCajasEnv.P_STT = Nothing
		Me.TblCajasEnv.P_Tooltip = Nothing
		Me.TblCajasEnv.PReadOnly = false
		Me.TblCajasEnv.Size = New System.Drawing.Size(299, 20)
		Me.TblCajasEnv.TabIndex = 33
		Me.TblCajasEnv.Tabla = "TblCajas"
		Me.TblCajasEnv.titulo = "Cajas"
		'
		'ChkMovCaja
		'
		Me.ChkMovCaja.DeshabilitaM = true
		Me.ChkMovCaja.Location = New System.Drawing.Point(190, 100)
		Me.ChkMovCaja.Name = "ChkMovCaja"
		Me.ChkMovCaja.P_Edicion = 1
		Me.ChkMovCaja.Properties.AutoHeight = false
		Me.ChkMovCaja.Properties.AutoWidth = true
		Me.ChkMovCaja.Properties.Caption = "Mov Cajas"
		Me.ChkMovCaja.Size = New System.Drawing.Size(72, 19)
		Me.ChkMovCaja.TabIndex = 32
		'
		'Intervalo
		'
		Me.Intervalo.Location = New System.Drawing.Point(6, 40)
		Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MuestraHora = false
		Me.Intervalo.Name = "Intervalo"
		Me.Intervalo.Size = New System.Drawing.Size(178, 85)
		Me.Intervalo.TabIndex = 31
		'
		'ChkPagos
		'
		Me.ChkPagos.DeshabilitaM = true
		Me.ChkPagos.Location = New System.Drawing.Point(190, 58)
		Me.ChkPagos.Name = "ChkPagos"
		Me.ChkPagos.P_Edicion = 1
		Me.ChkPagos.Properties.AutoHeight = false
		Me.ChkPagos.Properties.AutoWidth = true
		Me.ChkPagos.Properties.Caption = "Pagos"
		Me.ChkPagos.Size = New System.Drawing.Size(51, 19)
		Me.ChkPagos.TabIndex = 30
		'
		'TblTransaccionEnv
		'
		Me.TblTransaccionEnv._EsConsulta = true
		Me.TblTransaccionEnv._EsGrid = false
		Me.TblTransaccionEnv._EsPersonaliza = false
		Me.TblTransaccionEnv._EsTactil = false
		Me.TblTransaccionEnv.BackColor = System.Drawing.Color.Transparent
		Me.TblTransaccionEnv.CampoClave1 = Nothing
		Me.TblTransaccionEnv.CampoDes = Nothing
		Me.TblTransaccionEnv.Location = New System.Drawing.Point(6, 15)
		Me.TblTransaccionEnv.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblTransaccionEnv.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblTransaccionEnv.Name = "TblTransaccionEnv"
		Me.TblTransaccionEnv.P_Edicion = 1
		Me.TblTransaccionEnv.P_STT = Nothing
		Me.TblTransaccionEnv.P_Tooltip = Nothing
		Me.TblTransaccionEnv.PReadOnly = false
		Me.TblTransaccionEnv.Size = New System.Drawing.Size(299, 20)
		Me.TblTransaccionEnv.TabIndex = 20
		Me.TblTransaccionEnv.Tabla = "TblTransacciones"
		Me.TblTransaccionEnv.titulo = "Transaccion"
		'
		'ChkDocumentos
		'
		Me.ChkDocumentos.DeshabilitaM = true
		Me.ChkDocumentos.Location = New System.Drawing.Point(190, 38)
		Me.ChkDocumentos.Name = "ChkDocumentos"
		Me.ChkDocumentos.P_Edicion = 1
		Me.ChkDocumentos.Properties.AutoHeight = false
		Me.ChkDocumentos.Properties.AutoWidth = true
		Me.ChkDocumentos.Properties.Caption = "Documentos"
		Me.ChkDocumentos.Size = New System.Drawing.Size(81, 19)
		Me.ChkDocumentos.TabIndex = 29
		'
		'ChkActualizaExistentes
		'
		Me.ChkActualizaExistentes.DeshabilitaM = true
		Me.ChkActualizaExistentes.Location = New System.Drawing.Point(316, 224)
		Me.ChkActualizaExistentes.Name = "ChkActualizaExistentes"
		Me.ChkActualizaExistentes.P_Edicion = 1
		Me.ChkActualizaExistentes.Properties.AutoHeight = false
		Me.ChkActualizaExistentes.Properties.AutoWidth = true
		Me.ChkActualizaExistentes.Properties.Caption = "Actualiza Existentes"
		Me.ChkActualizaExistentes.Size = New System.Drawing.Size(118, 19)
		ToolTipItem1.Text = "Actualiza los registros ya existentes en la tabla remota con los datos actuales"
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.ChkActualizaExistentes.SuperTip = SuperToolTip1
		Me.ChkActualizaExistentes.TabIndex = 28
		'
		'ChkEliminarExistentes
		'
		Me.ChkEliminarExistentes.DeshabilitaM = true
		Me.ChkEliminarExistentes.Location = New System.Drawing.Point(316, 204)
		Me.ChkEliminarExistentes.Name = "ChkEliminarExistentes"
		Me.ChkEliminarExistentes.P_Edicion = 1
		Me.ChkEliminarExistentes.Properties.AutoHeight = false
		Me.ChkEliminarExistentes.Properties.AutoWidth = true
		Me.ChkEliminarExistentes.Properties.Caption = "Eliminar Existentes"
		Me.ChkEliminarExistentes.Size = New System.Drawing.Size(111, 19)
		ToolTipItem2.Text = "Elimina Datos existentes de lo enviado en la Bd. Remota"
		SuperToolTip2.Items.Add(ToolTipItem2)
		Me.ChkEliminarExistentes.SuperTip = SuperToolTip2
		Me.ChkEliminarExistentes.TabIndex = 27
		'
		'CmdEnviar
		'
		Me.CmdEnviar.DeshabilitaM = true
		Me.CmdEnviar.Location = New System.Drawing.Point(322, 254)
		Me.CmdEnviar.Name = "CmdEnviar"
		Me.CmdEnviar.Oculta = false
		Me.CmdEnviar.P_Edicion = 1
		Me.CmdEnviar.Size = New System.Drawing.Size(53, 30)
		Me.CmdEnviar.TabIndex = 19
		Me.CmdEnviar.Text = "Enviar"
		'
		'HgiGroup1
		'
		Me.HgiGroup1.Controls.Add(Me.ChkTransacciones)
		Me.HgiGroup1.Controls.Add(Me.ChkTerceros)
		Me.HgiGroup1.Controls.Add(Me.ChkProductos)
		Me.HgiGroup1.Location = New System.Drawing.Point(4, 2)
		Me.HgiGroup1.Name = "HgiGroup1"
		Me.HgiGroup1.P_Edicion = 1
		Me.HgiGroup1.Size = New System.Drawing.Size(308, 71)
		Me.HgiGroup1.TabIndex = 18
		Me.HgiGroup1.TabStop = false
		Me.HgiGroup1.Text = "Maestros"
		'
		'ChkTransacciones
		'
		Me.ChkTransacciones.DeshabilitaM = true
		Me.ChkTransacciones.Location = New System.Drawing.Point(7, 11)
		Me.ChkTransacciones.Name = "ChkTransacciones"
		Me.ChkTransacciones.P_Edicion = 1
		Me.ChkTransacciones.Properties.AutoHeight = false
		Me.ChkTransacciones.Properties.AutoWidth = true
		Me.ChkTransacciones.Properties.Caption = "Transacciones"
		Me.ChkTransacciones.Size = New System.Drawing.Size(90, 19)
		Me.ChkTransacciones.TabIndex = 3
		'
		'ChkTerceros
		'
		Me.ChkTerceros.DeshabilitaM = true
		Me.ChkTerceros.Location = New System.Drawing.Point(6, 28)
		Me.ChkTerceros.Name = "ChkTerceros"
		Me.ChkTerceros.P_Edicion = 1
		Me.ChkTerceros.Properties.AutoHeight = false
		Me.ChkTerceros.Properties.AutoWidth = true
		Me.ChkTerceros.Properties.Caption = "Terceros"
		Me.ChkTerceros.Size = New System.Drawing.Size(64, 19)
		Me.ChkTerceros.TabIndex = 2
		'
		'ChkProductos
		'
		Me.ChkProductos.DeshabilitaM = true
		Me.ChkProductos.Location = New System.Drawing.Point(6, 46)
		Me.ChkProductos.Name = "ChkProductos"
		Me.ChkProductos.P_Edicion = 1
		Me.ChkProductos.Properties.AutoHeight = false
		Me.ChkProductos.Properties.AutoWidth = true
		Me.ChkProductos.Properties.Caption = "Productos"
		Me.ChkProductos.Size = New System.Drawing.Size(70, 19)
		Me.ChkProductos.TabIndex = 1
		'
		'FrmTransporteDatos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(587, 491)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.MaximizeBox = false
		Me.MinimizeBox = false
		Me.Name = "FrmTransporteDatos"
		Me.Text = "Transporte de Datos"
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelTitulo.PerformLayout
		Me.PanelPpal.ResumeLayout(false)
		CType(Me.HgiTab1,System.ComponentModel.ISupportInitialize).EndInit
		Me.HgiTab1.ResumeLayout(false)
		Me.Recibir.ResumeLayout(false)
		Me.Recibir.PerformLayout
		Me.HgiGroup2.ResumeLayout(false)
		Me.HgiGroup2.PerformLayout
		CType(Me.ChkMovCaja.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkPagos.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkDocumentos.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkActualizaExistentes.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkEliminarExistentes.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.HgiGroup1.ResumeLayout(false)
		Me.HgiGroup1.PerformLayout
		CType(Me.ChkTransacciones.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkTerceros.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkProductos.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents HgiTab1 As FworkHgi.HgiTab
    Friend WithEvents Recibir As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TblTransaccionEnv As FworkHgi.HgiComboTabla
    Friend WithEvents CmdEnviar As FworkHgi.HgiBoton
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents ChkTerceros As FworkHgi.HgiCheck
    Friend WithEvents ChkProductos As FworkHgi.HgiCheck
    Friend WithEvents ChkEliminarExistentes As FworkHgi.HgiCheck
    Friend WithEvents ChkActualizaExistentes As FworkHgi.HgiCheck
    Friend WithEvents ChkDocumentos As FworkHgi.HgiCheck
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents ChkPagos As FworkHgi.HgiCheck
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
	Friend WithEvents ChkTransacciones As FworkHgi.HgiCheck
	Friend WithEvents CmdRecibir As FworkHgi.HgiBoton
	Friend WithEvents TblCajasEnv As FworkHgi.HgiComboTabla
	Friend WithEvents ChkMovCaja As FworkHgi.HgiCheck
End Class
