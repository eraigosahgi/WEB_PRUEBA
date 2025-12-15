<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProgramacionPagos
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
		Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProgramacionPagos))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.ChkOrdenRazonS = New FworkHgi.HgiCheck()
		Me.ChkSeleccionar = New FworkHgi.HgiCheck()
		Me.TblParametro1 = New FworkHgi.HgiComboTabla()
		Me.DatFechaCorte = New FworkHgi.HgiFecha()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.ChkSoloFecha = New FworkHgi.HgiCheck()
		Me.CmdFinalizar = New FworkHgi.HgiBoton()
		Me.CmdCargar = New FworkHgi.HgiBoton()
		Me.DatFechaPago = New FworkHgi.HgiFecha()
		Me.HgiLabel7 = New FworkHgi.HgiLabel()
		Me.DgrDetalle = New FworkHgi.HgiGrid()
		Me.PanelTitulo.SuspendLayout
		Me.PanelPpal.SuspendLayout
		CType(Me.ChkOrdenRazonS.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkSeleccionar.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFechaCorte.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFechaCorte.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkSoloFecha.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFechaPago.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFechaPago.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DgrDetalle,System.ComponentModel.ISupportInitialize).BeginInit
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
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 4)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = true
		Me.PanelTitulo.Size = New System.Drawing.Size(879, 35)
		Me.PanelTitulo.TabIndex = 0
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = true
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.ChkOrdenRazonS)
		Me.PanelPpal.Controls.Add(Me.ChkSeleccionar)
		Me.PanelPpal.Controls.Add(Me.TblParametro1)
		Me.PanelPpal.Controls.Add(Me.DatFechaCorte)
		Me.PanelPpal.Controls.Add(Me.HgiLabel1)
		Me.PanelPpal.Controls.Add(Me.ChkSoloFecha)
		Me.PanelPpal.Controls.Add(Me.CmdFinalizar)
		Me.PanelPpal.Controls.Add(Me.CmdCargar)
		Me.PanelPpal.Controls.Add(Me.DatFechaPago)
		Me.PanelPpal.Controls.Add(Me.HgiLabel7)
		Me.PanelPpal.Controls.Add(Me.DgrDetalle)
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
		Me.PanelPpal.Size = New System.Drawing.Size(879, 425)
		Me.PanelPpal.TabIndex = 1
		'
		'ChkOrdenRazonS
		'
		Me.ChkOrdenRazonS.DeshabilitaM = true
		Me.ChkOrdenRazonS.Location = New System.Drawing.Point(366, 21)
		Me.ChkOrdenRazonS.Name = "ChkOrdenRazonS"
		Me.ChkOrdenRazonS.P_Edicion = 1
		Me.ChkOrdenRazonS.Properties.AutoHeight = false
		Me.ChkOrdenRazonS.Properties.AutoWidth = true
		Me.ChkOrdenRazonS.Properties.Caption = "Por Razón Social"
		Me.ChkOrdenRazonS.Size = New System.Drawing.Size(101, 19)
		ToolTipItem1.Text = "Genera el proceso ordenado por la Razon Social del Tercero"
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.ChkOrdenRazonS.SuperTip = SuperToolTip1
		Me.ChkOrdenRazonS.TabIndex = 42
		'
		'ChkSeleccionar
		'
		Me.ChkSeleccionar.DeshabilitaM = true
		Me.ChkSeleccionar.EditValue = true
		Me.ChkSeleccionar.Location = New System.Drawing.Point(365, 40)
		Me.ChkSeleccionar.Name = "ChkSeleccionar"
		Me.ChkSeleccionar.P_Edicion = 1
		Me.ChkSeleccionar.Properties.AutoHeight = false
		Me.ChkSeleccionar.Properties.AutoWidth = true
		Me.ChkSeleccionar.Properties.Caption = "Desmarcar Todas"
		Me.ChkSeleccionar.Size = New System.Drawing.Size(105, 19)
		Me.ChkSeleccionar.TabIndex = 41
		'
		'TblParametro1
		'
		Me.TblParametro1._EsConsulta = true
		Me.TblParametro1._EsGrid = false
		Me.TblParametro1._EsPersonaliza = false
		Me.TblParametro1._EsTactil = false
		Me.TblParametro1.BackColor = System.Drawing.Color.Transparent
		Me.TblParametro1.CampoClave1 = Nothing
		Me.TblParametro1.CampoDes = Nothing
		Me.TblParametro1.Location = New System.Drawing.Point(24, 28)
		Me.TblParametro1.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblParametro1.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblParametro1.Name = "TblParametro1"
		Me.TblParametro1.P_Edicion = 1
		Me.TblParametro1.P_STT = Nothing
		Me.TblParametro1.P_Tooltip = Nothing
		Me.TblParametro1.PReadOnly = false
		Me.TblParametro1.Size = New System.Drawing.Size(334, 20)
		Me.TblParametro1.TabIndex = 4
		Me.TblParametro1.Tabla = "TblDocParametro1"
		Me.TblParametro1.titulo = "&Parametro1"
		'
		'DatFechaCorte
		'
		Me.DatFechaCorte.EditValue = Nothing
		Me.DatFechaCorte.EnterMoveNextControl = true
		Me.DatFechaCorte.Location = New System.Drawing.Point(272, 3)
		Me.DatFechaCorte.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFechaCorte.Name = "DatFechaCorte"
		Me.DatFechaCorte.P_Defecto = CType(0,Byte)
		Me.DatFechaCorte.P_HgiNavegar = Nothing
		Me.DatFechaCorte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.DatFechaCorte.Properties.Appearance.Options.UseFont = true
		Me.DatFechaCorte.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFechaCorte.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFechaCorte.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFechaCorte.Size = New System.Drawing.Size(86, 20)
		Me.DatFechaCorte.TabIndex = 3
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(207, 3)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0,Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(59, 20)
		Me.HgiLabel1.TabIndex = 2
		Me.HgiLabel1.Text = "Fecha Corte"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'ChkSoloFecha
		'
		Me.ChkSoloFecha.DeshabilitaM = true
		Me.ChkSoloFecha.Location = New System.Drawing.Point(366, 2)
		Me.ChkSoloFecha.Name = "ChkSoloFecha"
		Me.ChkSoloFecha.P_Edicion = 1
		Me.ChkSoloFecha.Properties.AutoHeight = false
		Me.ChkSoloFecha.Properties.AutoWidth = true
		Me.ChkSoloFecha.Properties.Caption = "Solo Fecha"
		Me.ChkSoloFecha.Size = New System.Drawing.Size(74, 20)
		Me.ChkSoloFecha.TabIndex = 5
		'
		'CmdFinalizar
		'
		Me.CmdFinalizar.DeshabilitaM = true
		Me.CmdFinalizar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdFinalizar.Location = New System.Drawing.Point(614, 15)
		Me.CmdFinalizar.Name = "CmdFinalizar"
		Me.CmdFinalizar.Oculta = false
		Me.CmdFinalizar.P_Edicion = 1
		Me.CmdFinalizar.Size = New System.Drawing.Size(96, 27)
		ToolTipItem2.Text = "Carga las Cuentas por pagar"
		SuperToolTip2.Items.Add(ToolTipItem2)
		Me.CmdFinalizar.SuperTip = SuperToolTip2
		Me.CmdFinalizar.TabIndex = 7
		Me.CmdFinalizar.Text = "Finalizar"
		'
		'CmdCargar
		'
		Me.CmdCargar.DeshabilitaM = true
		Me.CmdCargar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdCargar.Location = New System.Drawing.Point(499, 14)
		Me.CmdCargar.Name = "CmdCargar"
		Me.CmdCargar.Oculta = false
		Me.CmdCargar.P_Edicion = 1
		Me.CmdCargar.Size = New System.Drawing.Size(96, 27)
		ToolTipItem3.Text = "Carga las Cuentas por pagar"
		SuperToolTip3.Items.Add(ToolTipItem3)
		Me.CmdCargar.SuperTip = SuperToolTip3
		Me.CmdCargar.TabIndex = 6
		Me.CmdCargar.Text = "Cargar"
		'
		'DatFechaPago
		'
		Me.DatFechaPago.EditValue = Nothing
		Me.DatFechaPago.EnterMoveNextControl = true
		Me.DatFechaPago.Location = New System.Drawing.Point(96, 4)
		Me.DatFechaPago.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFechaPago.Name = "DatFechaPago"
		Me.DatFechaPago.P_Defecto = CType(0,Byte)
		Me.DatFechaPago.P_HgiNavegar = Nothing
		Me.DatFechaPago.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.DatFechaPago.Properties.Appearance.Options.UseFont = true
		Me.DatFechaPago.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFechaPago.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFechaPago.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFechaPago.Size = New System.Drawing.Size(86, 20)
		Me.DatFechaPago.TabIndex = 1
		'
		'HgiLabel7
		'
		Me.HgiLabel7.Location = New System.Drawing.Point(24, 4)
		Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel7.Name = "HgiLabel7"
		Me.HgiLabel7.P_Defecto = CType(0,Byte)
		Me.HgiLabel7.P_Edicion = 1
		Me.HgiLabel7.Size = New System.Drawing.Size(56, 20)
		Me.HgiLabel7.TabIndex = 0
		Me.HgiLabel7.Text = "Fecha Pago"
		Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'DgrDetalle
		'
		Me.DgrDetalle.Adicionar = true
		Me.DgrDetalle.AutoGuardar = false
		Me.DgrDetalle.CamposAnt = true
		Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
		Me.DgrDetalle.Defecto = true
		Me.DgrDetalle.DesactivarEvento = false
		Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrDetalle.Location = New System.Drawing.Point(3, 62)
		Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = false
		Me.DgrDetalle.MuestraGrupo = false
		Me.DgrDetalle.MuestraTitulo = false
		Me.DgrDetalle.Name = "DgrDetalle"
		Me.DgrDetalle.P_Edicion = 1
		Me.DgrDetalle.Size = New System.Drawing.Size(861, 348)
		Me.DgrDetalle.SoloLectura = false
		Me.DgrDetalle.SoloLecturaW = false
		Me.DgrDetalle.TabIndex = 8
		Me.DgrDetalle.TeclaMaestro = false
		Me.DgrDetalle.Titulo = Nothing
		Me.DgrDetalle.ValidaCeros = true
		'
		'FrmProgramacionPagos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(894, 490)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.MaximizeBox = false
		Me.MinimizeBox = false
		Me.Name = "FrmProgramacionPagos"
		Me.Text = "Programación de Pagos"
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelTitulo.PerformLayout
		Me.PanelPpal.ResumeLayout(false)
		Me.PanelPpal.PerformLayout
		CType(Me.ChkOrdenRazonS.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkSeleccionar.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFechaCorte.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFechaCorte.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkSoloFecha.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFechaPago.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFechaPago.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DgrDetalle,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Public WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents DatFechaPago As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents CmdFinalizar As FworkHgi.HgiBoton
    Friend WithEvents ChkSoloFecha As FworkHgi.HgiCheck
    Friend WithEvents DatFechaCorte As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TblParametro1 As FworkHgi.HgiComboTabla
    Friend WithEvents ChkSeleccionar As FworkHgi.HgiCheck
	Friend WithEvents ChkOrdenRazonS As FworkHgi.HgiCheck
End Class
