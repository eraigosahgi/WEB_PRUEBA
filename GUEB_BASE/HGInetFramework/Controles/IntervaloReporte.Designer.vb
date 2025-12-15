<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class IntervaloReporte
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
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
        Me.GrIntervalo = New System.Windows.Forms.GroupBox
        Me.FechaF = New FworkHgi.HgiFecha
        Me.FechaI = New FworkHgi.HgiFecha
        Me.LblFechaFf = New FworkHgi.HgiLabel
        Me.OptIntervalo = New FworkHgi.HgiRadioGrupo
        Me.LblFechaI = New FworkHgi.HgiLabel
        Me.HgiRadioGrupo1 = New FworkHgi.HgiRadioGrupo
        Me.GrIntervalo.SuspendLayout()
        CType(Me.FechaF.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FechaI.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OptIntervalo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiRadioGrupo1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GrIntervalo
        '
        Me.GrIntervalo.Controls.Add(Me.FechaF)
        Me.GrIntervalo.Controls.Add(Me.FechaI)
        Me.GrIntervalo.Controls.Add(Me.LblFechaFf)
        Me.GrIntervalo.Controls.Add(Me.OptIntervalo)
        Me.GrIntervalo.Controls.Add(Me.LblFechaI)
        Me.GrIntervalo.Location = New System.Drawing.Point(3, -3)
        Me.GrIntervalo.Name = "GrIntervalo"
        Me.GrIntervalo.Size = New System.Drawing.Size(163, 86)
        Me.GrIntervalo.TabIndex = 0
        Me.GrIntervalo.TabStop = False
        '
        'FechaF
        '
        Me.FechaF.EditValue = Nothing
        Me.FechaF.EnterMoveNextControl = True
        Me.FechaF.Location = New System.Drawing.Point(50, 62)
        Me.FechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.FechaF.Name = "FechaF"
        Me.FechaF.P_Defecto = CType(0, Byte)
        Me.FechaF.P_HgiNavegar = Nothing
        Me.FechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FechaF.Properties.Appearance.Options.UseFont = True
        Me.FechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.FechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.FechaF.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.FechaF.Size = New System.Drawing.Size(105, 20)
        Me.FechaF.TabIndex = 4
        '
        'FechaI
        '
        Me.FechaI.EditValue = Nothing
        Me.FechaI.EnterMoveNextControl = True
        Me.FechaI.Location = New System.Drawing.Point(50, 40)
        Me.FechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.FechaI.Name = "FechaI"
        Me.FechaI.P_Defecto = CType(0, Byte)
        Me.FechaI.P_HgiNavegar = Nothing
        Me.FechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FechaI.Properties.Appearance.Options.UseFont = True
        Me.FechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.FechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.FechaI.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.FechaI.Size = New System.Drawing.Size(105, 20)
        Me.FechaI.TabIndex = 2
        '
        'LblFechaFf
        '
        Me.LblFechaFf.AutoSize = True
        Me.LblFechaFf.Location = New System.Drawing.Point(4, 62)
        Me.LblFechaFf.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFechaFf.Name = "LblFechaFf"
        Me.LblFechaFf.P_Defecto = CType(0, Byte)
        Me.LblFechaFf.P_Edicion = CType(1, Byte)
        Me.LblFechaFf.Size = New System.Drawing.Size(35, 20)
        Me.LblFechaFf.TabIndex = 3
        Me.LblFechaFf.Text = "Hasta"

        '
        'OptIntervalo
        '
        Me.OptIntervalo.EditValue = "Periodo"
        Me.OptIntervalo.Location = New System.Drawing.Point(1, 9)
        Me.OptIntervalo.Name = "OptIntervalo"
        Me.OptIntervalo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.OptIntervalo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OptIntervalo.Properties.Appearance.Options.UseBackColor = True
        Me.OptIntervalo.Properties.Appearance.Options.UseFont = True
        Me.OptIntervalo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.OptIntervalo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem("Periodo", "Periodo"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Rango", "Rango"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Fecha", "Fecha")})
        Me.OptIntervalo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.OptIntervalo.Size = New System.Drawing.Size(171, 22)
        Me.OptIntervalo.TabIndex = 0
        '
        'LblFechaI
        '
        Me.LblFechaI.AutoSize = True
        Me.LblFechaI.Location = New System.Drawing.Point(4, 40)
        Me.LblFechaI.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFechaI.Name = "LblFechaI"
        Me.LblFechaI.P_Defecto = CType(0, Byte)
        Me.LblFechaI.P_Edicion = CType(1, Byte)
        Me.LblFechaI.Size = New System.Drawing.Size(38, 20)
        Me.LblFechaI.TabIndex = 1
        Me.LblFechaI.Text = "Desde"

        '
        'HgiRadioGrupo1
        '
        Me.HgiRadioGrupo1.EditValue = "Periodo"
        Me.HgiRadioGrupo1.Location = New System.Drawing.Point(164, 6)
        Me.HgiRadioGrupo1.Name = "HgiRadioGrupo1"
        Me.HgiRadioGrupo1.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiRadioGrupo1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiRadioGrupo1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiRadioGrupo1.Properties.Appearance.Options.UseFont = True
        Me.HgiRadioGrupo1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.HgiRadioGrupo1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.HgiRadioGrupo1.Size = New System.Drawing.Size(2, 22)
        Me.HgiRadioGrupo1.TabIndex = 1
        '
        'IntervaloReporte
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.HgiRadioGrupo1)
        Me.Controls.Add(Me.GrIntervalo)
        Me.MaximumSize = New System.Drawing.Size(178, 85)
        Me.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Name = "IntervaloReporte"
        Me.Size = New System.Drawing.Size(178, 85)
        Me.GrIntervalo.ResumeLayout(False)
        Me.GrIntervalo.PerformLayout()
        CType(Me.FechaF.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FechaI.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OptIntervalo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiRadioGrupo1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents OptIntervalo As FworkHgi.HgiRadioGrupo
    Public WithEvents GrIntervalo As System.Windows.Forms.GroupBox
    Public WithEvents LblFechaFf As FworkHgi.HgiLabel
    Public WithEvents LblFechaI As FworkHgi.HgiLabel
    Public WithEvents FechaI As FworkHgi.HgiFecha
    Public WithEvents FechaF As FworkHgi.HgiFecha
    Public WithEvents HgiRadioGrupo1 As FworkHgi.HgiRadioGrupo

End Class
