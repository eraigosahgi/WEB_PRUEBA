<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCambioSalario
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCambioSalario))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.HgiGroup1 = New FworkHgi.HgiGroup()
		Me.LTSalarioI = New FworkHgi.HgiLblTxt()
		Me.LTSalarioF = New FworkHgi.HgiLblTxt()
		Me.LtValor = New FworkHgi.HgiLblTxt()
		Me.LtPorcentaje1 = New FworkHgi.HgiLblTxt()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.RgTipoIncremento = New FworkHgi.HgiRadioGrupo()
		Me.TblEmpleado = New FworkHgi.HgiComboTabla()
		Me.TblCargo = New FworkHgi.HgiComboTabla()
		Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
		Me.TblCCosto = New FworkHgi.HgiComboTabla()
		Me.CmdGenerar = New FworkHgi.HgiBoton()
		Me.TblSucursal = New FworkHgi.HgiComboTabla()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		Me.HgiGroup1.SuspendLayout()
		CType(Me.RgTipoIncremento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelTitulo.Location = New System.Drawing.Point(4, 2)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(861, 19)
		Me.PanelTitulo.TabIndex = 0
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.HgiGroup1)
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
		Me.PanelPpal.Location = New System.Drawing.Point(4, 25)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(861, 408)
		Me.PanelPpal.TabIndex = 1
		'
		'HgiGroup1
		'
		Me.HgiGroup1.Controls.Add(Me.LTSalarioI)
		Me.HgiGroup1.Controls.Add(Me.LTSalarioF)
		Me.HgiGroup1.Controls.Add(Me.LtValor)
		Me.HgiGroup1.Controls.Add(Me.LtPorcentaje1)
		Me.HgiGroup1.Controls.Add(Me.HgiLabel1)
		Me.HgiGroup1.Controls.Add(Me.RgTipoIncremento)
		Me.HgiGroup1.Controls.Add(Me.TblEmpleado)
		Me.HgiGroup1.Controls.Add(Me.TblCargo)
		Me.HgiGroup1.Controls.Add(Me.TblSubCCosto)
		Me.HgiGroup1.Controls.Add(Me.TblCCosto)
		Me.HgiGroup1.Controls.Add(Me.CmdGenerar)
		Me.HgiGroup1.Controls.Add(Me.TblSucursal)
		Me.HgiGroup1.Location = New System.Drawing.Point(6, 3)
		Me.HgiGroup1.Name = "HgiGroup1"
		Me.HgiGroup1.P_Edicion = CType(1, Byte)
		Me.HgiGroup1.Size = New System.Drawing.Size(528, 331)
		Me.HgiGroup1.TabIndex = 0
		Me.HgiGroup1.TabStop = False
		Me.HgiGroup1.Text = "Pagos a Generar"
		'
		'LTSalarioI
		'
		Me.LTSalarioI.BackColor = System.Drawing.Color.Transparent
		Me.LTSalarioI.Location = New System.Drawing.Point(6, 125)
		Me.LTSalarioI.Name = "LTSalarioI"
		Me.LTSalarioI.P_Defecto = CType(0, Byte)
		Me.LTSalarioI.Size = New System.Drawing.Size(156, 20)
		Me.LTSalarioI.TabIndex = 5
		Me.LTSalarioI.titulo = "Salario I."
		'
		'LTSalarioF
		'
		Me.LTSalarioF.BackColor = System.Drawing.Color.Transparent
		Me.LTSalarioF.Location = New System.Drawing.Point(6, 145)
		Me.LTSalarioF.Name = "LTSalarioF"
		Me.LTSalarioF.P_Defecto = CType(0, Byte)
		Me.LTSalarioF.Size = New System.Drawing.Size(156, 20)
		Me.LTSalarioF.TabIndex = 6
		Me.LTSalarioF.titulo = "Salario F."
		'
		'LtValor
		'
		Me.LtValor.BackColor = System.Drawing.Color.Transparent
		Me.LtValor.Location = New System.Drawing.Point(268, 162)
		Me.LtValor.Name = "LtValor"
		Me.LtValor.P_Defecto = CType(0, Byte)
		Me.LtValor.Size = New System.Drawing.Size(156, 20)
		Me.LtValor.TabIndex = 10
		Me.LtValor.titulo = "Valor"
		'
		'LtPorcentaje1
		'
		Me.LtPorcentaje1.BackColor = System.Drawing.Color.Transparent
		Me.LtPorcentaje1.Location = New System.Drawing.Point(268, 141)
		Me.LtPorcentaje1.Name = "LtPorcentaje1"
		Me.LtPorcentaje1.P_Defecto = CType(0, Byte)
		Me.LtPorcentaje1.Size = New System.Drawing.Size(122, 20)
		Me.LtPorcentaje1.TabIndex = 9
		Me.LtPorcentaje1.titulo = "Porcentaje"
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(176, 127)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = CType(1, Byte)
		Me.HgiLabel1.Size = New System.Drawing.Size(78, 13)
		Me.HgiLabel1.TabIndex = 7
		Me.HgiLabel1.Text = "Tipo Incremento"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'RgTipoIncremento
		'
		Me.RgTipoIncremento.DeshabilitaM = True
		Me.RgTipoIncremento.EditValue = CType(0, Short)
		Me.RgTipoIncremento.Location = New System.Drawing.Point(177, 142)
		Me.RgTipoIncremento.Name = "RgTipoIncremento"
		Me.RgTipoIncremento.P_Edicion = CType(1, Byte)
		Me.RgTipoIncremento.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgTipoIncremento.Properties.Appearance.Options.UseBackColor = True
		Me.RgTipoIncremento.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(0, Short), "Porcentaje"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(1, Short), "Valor")})
		Me.RgTipoIncremento.Size = New System.Drawing.Size(84, 44)
		Me.RgTipoIncremento.TabIndex = 8
		'
		'TblEmpleado
		'
		Me.TblEmpleado._EsConsulta = True
		Me.TblEmpleado._EsGrid = False
		Me.TblEmpleado._EsPersonaliza = False
		Me.TblEmpleado.BackColor = System.Drawing.Color.Transparent
		Me.TblEmpleado.CampoClave1 = Nothing
		Me.TblEmpleado.CampoDes = Nothing
		Me.TblEmpleado.Location = New System.Drawing.Point(6, 104)
		Me.TblEmpleado.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblEmpleado.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblEmpleado.Name = "TblEmpleado"
		Me.TblEmpleado.P_Edicion = CType(1, Byte)
		Me.TblEmpleado.P_STT = Nothing
		Me.TblEmpleado.P_Tooltip = Nothing
		Me.TblEmpleado.PReadOnly = False
		Me.TblEmpleado.Size = New System.Drawing.Size(422, 20)
		Me.TblEmpleado.TabIndex = 4
		Me.TblEmpleado.Tabla = "TblEmpleados"
		Me.TblEmpleado.titulo = "Empleado"
		'
		'TblCargo
		'
		Me.TblCargo._EsConsulta = True
		Me.TblCargo._EsGrid = False
		Me.TblCargo._EsPersonaliza = False
		Me.TblCargo.BackColor = System.Drawing.Color.Transparent
		Me.TblCargo.CampoClave1 = Nothing
		Me.TblCargo.CampoDes = Nothing
		Me.TblCargo.Location = New System.Drawing.Point(6, 82)
		Me.TblCargo.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCargo.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCargo.Name = "TblCargo"
		Me.TblCargo.P_Edicion = CType(1, Byte)
		Me.TblCargo.P_STT = Nothing
		Me.TblCargo.P_Tooltip = Nothing
		Me.TblCargo.PReadOnly = False
		Me.TblCargo.Size = New System.Drawing.Size(422, 20)
		Me.TblCargo.TabIndex = 3
		Me.TblCargo.Tabla = "TblCargos"
		Me.TblCargo.titulo = "Cargo"
		'
		'TblSubCCosto
		'
		Me.TblSubCCosto._EsConsulta = True
		Me.TblSubCCosto._EsGrid = False
		Me.TblSubCCosto._EsPersonaliza = False
		Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
		Me.TblSubCCosto.CampoClave1 = Nothing
		Me.TblSubCCosto.CampoDes = Nothing
		Me.TblSubCCosto.Location = New System.Drawing.Point(6, 60)
		Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblSubCCosto.Name = "TblSubCCosto"
		Me.TblSubCCosto.P_Edicion = CType(1, Byte)
		Me.TblSubCCosto.P_STT = Nothing
		Me.TblSubCCosto.P_Tooltip = Nothing
		Me.TblSubCCosto.PReadOnly = False
		Me.TblSubCCosto.Size = New System.Drawing.Size(422, 20)
		Me.TblSubCCosto.TabIndex = 2
		Me.TblSubCCosto.Tabla = "TblSubCCosto"
		Me.TblSubCCosto.titulo = "Sub C. Costo"
		'
		'TblCCosto
		'
		Me.TblCCosto._EsConsulta = True
		Me.TblCCosto._EsGrid = False
		Me.TblCCosto._EsPersonaliza = False
		Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
		Me.TblCCosto.CampoClave1 = Nothing
		Me.TblCCosto.CampoDes = Nothing
		Me.TblCCosto.Location = New System.Drawing.Point(6, 39)
		Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCCosto.Name = "TblCCosto"
		Me.TblCCosto.P_Edicion = CType(1, Byte)
		Me.TblCCosto.P_STT = Nothing
		Me.TblCCosto.P_Tooltip = Nothing
		Me.TblCCosto.PReadOnly = False
		Me.TblCCosto.Size = New System.Drawing.Size(422, 20)
		Me.TblCCosto.TabIndex = 1
		Me.TblCCosto.Tabla = "TblCCosto"
		Me.TblCCosto.titulo = "C. Costo"
		'
		'CmdGenerar
		'
		Me.CmdGenerar.DeshabilitaM = True
		Me.CmdGenerar.Location = New System.Drawing.Point(341, 220)
		Me.CmdGenerar.Name = "CmdGenerar"
		Me.CmdGenerar.Oculta = False
		Me.CmdGenerar.P_Edicion = CType(1, Byte)
		Me.CmdGenerar.Size = New System.Drawing.Size(83, 29)
		Me.CmdGenerar.TabIndex = 11
		Me.CmdGenerar.Text = "Generar"
		'
		'TblSucursal
		'
		Me.TblSucursal._EsConsulta = True
		Me.TblSucursal._EsGrid = False
		Me.TblSucursal._EsPersonaliza = False
		Me.TblSucursal.BackColor = System.Drawing.Color.Transparent
		Me.TblSucursal.CampoClave1 = Nothing
		Me.TblSucursal.CampoDes = Nothing
		Me.TblSucursal.Location = New System.Drawing.Point(6, 18)
		Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblSucursal.Name = "TblSucursal"
		Me.TblSucursal.P_Edicion = CType(1, Byte)
		Me.TblSucursal.P_STT = Nothing
		Me.TblSucursal.P_Tooltip = Nothing
		Me.TblSucursal.PReadOnly = False
		Me.TblSucursal.Size = New System.Drawing.Size(422, 20)
		Me.TblSucursal.TabIndex = 0
		Me.TblSucursal.Tabla = "TblSucursales"
		Me.TblSucursal.titulo = "Sucursal"
		'
		'FrmCambioSalario
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(885, 491)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmCambioSalario"
		Me.Text = "Cambio Salarios"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		Me.PanelPpal.ResumeLayout(False)
		Me.HgiGroup1.ResumeLayout(False)
		Me.HgiGroup1.PerformLayout()
		CType(Me.RgTipoIncremento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Public WithEvents TblSucursal As FworkHgi.HgiComboTabla
    Public WithEvents TblEmpleado As FworkHgi.HgiComboTabla
    Public WithEvents TblCargo As FworkHgi.HgiComboTabla
    Public WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Public WithEvents TblCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents RgTipoIncremento As FworkHgi.HgiRadioGrupo
    Friend WithEvents LtPorcentaje1 As FworkHgi.HgiLblTxt
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents LtValor As FworkHgi.HgiLblTxt
    Friend WithEvents LTSalarioI As FworkHgi.HgiLblTxt
    Friend WithEvents LTSalarioF As FworkHgi.HgiLblTxt
End Class
