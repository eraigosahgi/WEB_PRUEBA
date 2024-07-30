<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCalculoRet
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCalculoRet))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.HgiGroup1 = New FworkHgi.HgiGroup()
		Me.HgiGroup2 = New FworkHgi.HgiGroup()
		Me.CbProcedimento = New System.Windows.Forms.ComboBox()
		Me.lblProcedimento = New FworkHgi.HgiLabel()
		Me.DatFechaI = New FworkHgi.HgiFecha()
		Me.CmdDatos = New FworkHgi.HgiBoton()
		Me.DatFechaF = New FworkHgi.HgiFecha()
		Me.LblFecha = New FworkHgi.HgiLabel()
		Me.LblVence = New FworkHgi.HgiLabel()
		Me.TblEmpleado = New FworkHgi.HgiComboTabla()
		Me.CmdGenerar = New FworkHgi.HgiBoton()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		Me.HgiGroup1.SuspendLayout()
		Me.HgiGroup2.SuspendLayout()
		CType(Me.DatFechaI.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFechaF.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelTitulo.Location = New System.Drawing.Point(12, 2)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(545, 19)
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
		Me.PanelPpal.Location = New System.Drawing.Point(12, 25)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(545, 269)
		Me.PanelPpal.TabIndex = 1
		'
		'HgiGroup1
		'
		Me.HgiGroup1.Controls.Add(Me.HgiGroup2)
		Me.HgiGroup1.Controls.Add(Me.TblEmpleado)
		Me.HgiGroup1.Controls.Add(Me.CmdGenerar)
		Me.HgiGroup1.Location = New System.Drawing.Point(6, 3)
		Me.HgiGroup1.Name = "HgiGroup1"
		Me.HgiGroup1.P_Edicion = CType(1, Byte)
		Me.HgiGroup1.Size = New System.Drawing.Size(528, 256)
		Me.HgiGroup1.TabIndex = 0
		Me.HgiGroup1.TabStop = False
		'
		'HgiGroup2
		'
		Me.HgiGroup2.Controls.Add(Me.CbProcedimento)
		Me.HgiGroup2.Controls.Add(Me.lblProcedimento)
		Me.HgiGroup2.Controls.Add(Me.DatFechaI)
		Me.HgiGroup2.Controls.Add(Me.CmdDatos)
		Me.HgiGroup2.Controls.Add(Me.DatFechaF)
		Me.HgiGroup2.Controls.Add(Me.LblFecha)
		Me.HgiGroup2.Controls.Add(Me.LblVence)
		Me.HgiGroup2.Location = New System.Drawing.Point(6, 46)
		Me.HgiGroup2.Name = "HgiGroup2"
		Me.HgiGroup2.P_Edicion = CType(1, Byte)
		Me.HgiGroup2.Size = New System.Drawing.Size(343, 109)
		Me.HgiGroup2.TabIndex = 25
		Me.HgiGroup2.TabStop = False
		Me.HgiGroup2.Text = "Actualiza Datos"
		'
		'CbProcedimento
		'
		Me.CbProcedimento.FormattingEnabled = True
		Me.CbProcedimento.Items.AddRange(New Object() {"1", "2"})
		Me.CbProcedimento.Location = New System.Drawing.Point(229, 27)
		Me.CbProcedimento.Name = "CbProcedimento"
		Me.CbProcedimento.Size = New System.Drawing.Size(47, 21)
		Me.CbProcedimento.TabIndex = 26
		'
		'lblProcedimento
		'
		Me.lblProcedimento.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lblProcedimento.Location = New System.Drawing.Point(154, 28)
		Me.lblProcedimento.MinimumSize = New System.Drawing.Size(0, 20)
		Me.lblProcedimento.Name = "lblProcedimento"
		Me.lblProcedimento.P_Defecto = CType(0, Byte)
		Me.lblProcedimento.P_Edicion = CType(1, Byte)
		Me.lblProcedimento.Size = New System.Drawing.Size(69, 20)
		Me.lblProcedimento.TabIndex = 25
		Me.lblProcedimento.Text = "Procedimento:"
		Me.lblProcedimento.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'DatFechaI
		'
		Me.DatFechaI.EditValue = Nothing
		Me.DatFechaI.EnterMoveNextControl = True
		Me.DatFechaI.Location = New System.Drawing.Point(59, 25)
		Me.DatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFechaI.Name = "DatFechaI"
		Me.DatFechaI.P_Defecto = CType(0, Byte)
		Me.DatFechaI.P_HgiNavegar = Nothing
		Me.DatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFechaI.Properties.Appearance.Options.UseFont = True
		Me.DatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFechaI.Properties.ValidateOnEnterKey = True
		Me.DatFechaI.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFechaI.Size = New System.Drawing.Size(76, 20)
		Me.DatFechaI.TabIndex = 22
		'
		'CmdDatos
		'
		Me.CmdDatos.DeshabilitaM = True
		Me.CmdDatos.Location = New System.Drawing.Point(154, 69)
		Me.CmdDatos.Name = "CmdDatos"
		Me.CmdDatos.Oculta = False
		Me.CmdDatos.P_Edicion = CType(1, Byte)
		Me.CmdDatos.Size = New System.Drawing.Size(83, 29)
		Me.CmdDatos.TabIndex = 12
		Me.CmdDatos.Text = "Datos"
		'
		'DatFechaF
		'
		Me.DatFechaF.EditValue = Nothing
		Me.DatFechaF.EnterMoveNextControl = True
		Me.DatFechaF.Location = New System.Drawing.Point(59, 46)
		Me.DatFechaF.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFechaF.Name = "DatFechaF"
		Me.DatFechaF.P_Defecto = CType(0, Byte)
		Me.DatFechaF.P_HgiNavegar = Nothing
		Me.DatFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFechaF.Properties.Appearance.Options.UseFont = True
		Me.DatFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFechaF.Properties.ValidateOnEnterKey = True
		Me.DatFechaF.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFechaF.Size = New System.Drawing.Size(76, 20)
		Me.DatFechaF.TabIndex = 24
		'
		'LblFecha
		'
		Me.LblFecha.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblFecha.Location = New System.Drawing.Point(15, 25)
		Me.LblFecha.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblFecha.Name = "LblFecha"
		Me.LblFecha.P_Defecto = CType(0, Byte)
		Me.LblFecha.P_Edicion = CType(1, Byte)
		Me.LblFecha.Size = New System.Drawing.Size(30, 20)
		Me.LblFecha.TabIndex = 21
		Me.LblFecha.Text = "Desde"
		Me.LblFecha.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblVence
		'
		Me.LblVence.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblVence.Location = New System.Drawing.Point(15, 46)
		Me.LblVence.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblVence.Name = "LblVence"
		Me.LblVence.P_Defecto = CType(0, Byte)
		Me.LblVence.P_Edicion = CType(1, Byte)
		Me.LblVence.Size = New System.Drawing.Size(28, 20)
		Me.LblVence.TabIndex = 23
		Me.LblVence.Text = "Hasta"
		Me.LblVence.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TblEmpleado
		'
		Me.TblEmpleado._EsConsulta = True
		Me.TblEmpleado._EsGrid = False
		Me.TblEmpleado._EsPersonaliza = False
		Me.TblEmpleado.BackColor = System.Drawing.Color.Transparent
		Me.TblEmpleado.CampoClave1 = Nothing
		Me.TblEmpleado.CampoDes = Nothing
		Me.TblEmpleado.Location = New System.Drawing.Point(6, 20)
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
		'CmdGenerar
		'
		Me.CmdGenerar.DeshabilitaM = True
		Me.CmdGenerar.Location = New System.Drawing.Point(389, 115)
		Me.CmdGenerar.Name = "CmdGenerar"
		Me.CmdGenerar.Oculta = False
		Me.CmdGenerar.P_Edicion = CType(1, Byte)
		Me.CmdGenerar.Size = New System.Drawing.Size(83, 29)
		Me.CmdGenerar.TabIndex = 11
		Me.CmdGenerar.Text = "Generar"
		Me.CmdGenerar.ToolTip = "Calculo de Porcentajes de Retención en la Fuente para el Procedimiento 2"
		Me.CmdGenerar.Visible = False
		'
		'FrmCalculoRet
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(563, 295)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmCalculoRet"
		Me.Text = "Procedimiento de Retencion en la Fuente"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		Me.PanelPpal.ResumeLayout(False)
		Me.HgiGroup1.ResumeLayout(False)
		Me.HgiGroup2.ResumeLayout(False)
		Me.HgiGroup2.PerformLayout()
		CType(Me.DatFechaI.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFechaF.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Public WithEvents TblEmpleado As FworkHgi.HgiComboTabla
    Friend WithEvents CmdDatos As FworkHgi.HgiBoton
    Friend WithEvents DatFechaF As FworkHgi.HgiFecha
    Friend WithEvents DatFechaI As FworkHgi.HgiFecha
    Friend WithEvents LblVence As FworkHgi.HgiLabel
    Friend WithEvents LblFecha As FworkHgi.HgiLabel
	Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
	Friend WithEvents CbProcedimento As System.Windows.Forms.ComboBox
	Friend WithEvents lblProcedimento As FworkHgi.HgiLabel
End Class
