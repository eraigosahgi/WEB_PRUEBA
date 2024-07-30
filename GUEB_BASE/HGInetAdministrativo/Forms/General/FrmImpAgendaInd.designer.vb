<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmImpAgendaInd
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
Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton
Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton
Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
Me.Panel1 = New System.Windows.Forms.Panel
Me.RadioGroupTipoCita = New DevExpress.XtraEditors.RadioGroup
Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
Me.HFin = New DevExpress.XtraEditors.TimeEdit
Me.HInicio = New DevExpress.XtraEditors.TimeEdit
Me.Finicio = New DevExpress.XtraEditors.DateEdit
Me.FFin = New DevExpress.XtraEditors.DateEdit
Me.Panel1.SuspendLayout()
CType(Me.RadioGroupTipoCita.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
CType(Me.HFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
CType(Me.HInicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
CType(Me.Finicio.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
CType(Me.Finicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
CType(Me.FFin.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
CType(Me.FFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'BtnAceptar
'
Me.BtnAceptar.Location = New System.Drawing.Point(116, 3)
Me.BtnAceptar.Name = "BtnAceptar"
Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
Me.BtnAceptar.TabIndex = 6
Me.BtnAceptar.Text = "Aceptar"
'
'BtnCancelar
'
Me.BtnCancelar.Location = New System.Drawing.Point(272, 3)
Me.BtnCancelar.Name = "BtnCancelar"
Me.BtnCancelar.Size = New System.Drawing.Size(93, 35)
Me.BtnCancelar.TabIndex = 7
Me.BtnCancelar.Text = "Cancelar"
'
'LabelControl1
'
Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.LabelControl1.Appearance.Options.UseFont = True
Me.LabelControl1.Location = New System.Drawing.Point(113, 50)
Me.LabelControl1.Name = "LabelControl1"
Me.LabelControl1.Size = New System.Drawing.Size(35, 16)
Me.LabelControl1.TabIndex = 4
Me.LabelControl1.Text = "Desde"
'
'LabelControl2
'
Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.LabelControl2.Appearance.Options.UseFont = True
Me.LabelControl2.Location = New System.Drawing.Point(116, 76)
Me.LabelControl2.Name = "LabelControl2"
Me.LabelControl2.Size = New System.Drawing.Size(32, 16)
Me.LabelControl2.TabIndex = 5
Me.LabelControl2.Text = "Hasta"
'
'LabelControl3
'
Me.LabelControl3.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.LabelControl3.Appearance.Options.UseBackColor = True
Me.LabelControl3.Appearance.Options.UseFont = True
Me.LabelControl3.Appearance.Options.UseTextOptions = True
Me.LabelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
Me.LabelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
Me.LabelControl3.Dock = System.Windows.Forms.DockStyle.Top
Me.LabelControl3.Location = New System.Drawing.Point(0, 0)
Me.LabelControl3.Name = "LabelControl3"
Me.LabelControl3.Size = New System.Drawing.Size(454, 30)
Me.LabelControl3.TabIndex = 6
Me.LabelControl3.Text = "IMPRESIÓN AGENDA INDIVIDUAL"
'
'Panel1
'
Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
Me.Panel1.Controls.Add(Me.BtnCancelar)
Me.Panel1.Controls.Add(Me.BtnAceptar)
Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel1.Location = New System.Drawing.Point(0, 179)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(454, 50)
Me.Panel1.TabIndex = 63
'
'RadioGroupTipoCita
'
Me.RadioGroupTipoCita.EditValue = 0
Me.RadioGroupTipoCita.Location = New System.Drawing.Point(90, 140)
Me.RadioGroupTipoCita.Name = "RadioGroupTipoCita"
Me.RadioGroupTipoCita.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
Me.RadioGroupTipoCita.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.RadioGroupTipoCita.Properties.Appearance.Options.UseBackColor = True
Me.RadioGroupTipoCita.Properties.Appearance.Options.UseFont = True
Me.RadioGroupTipoCita.Properties.Columns = 2
Me.RadioGroupTipoCita.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.[Default]
Me.RadioGroupTipoCita.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "General"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Oportunidad")})
Me.RadioGroupTipoCita.Size = New System.Drawing.Size(288, 33)
Me.RadioGroupTipoCita.TabIndex = 66
'
'LabelControl4
'
Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.LabelControl4.Appearance.Options.UseFont = True
Me.LabelControl4.Location = New System.Drawing.Point(90, 118)
Me.LabelControl4.Name = "LabelControl4"
Me.LabelControl4.Size = New System.Drawing.Size(69, 16)
Me.LabelControl4.TabIndex = 67
Me.LabelControl4.Text = "Tipo de Cita"
'
'HFin
'
Me.HFin.EditValue = New Date(2006, 3, 28, 0, 0, 0, 0)
Me.HFin.EnterMoveNextControl = True
Me.HFin.Location = New System.Drawing.Point(253, 75)
Me.HFin.Name = "HFin"
Me.HFin.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.HFin.Properties.Appearance.Options.UseFont = True
Me.HFin.Properties.Appearance.Options.UseTextOptions = True
Me.HFin.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
Me.HFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
Me.HFin.Size = New System.Drawing.Size(112, 22)
Me.HFin.TabIndex = 71
'
'HInicio
'
Me.HInicio.EditValue = New Date(2006, 3, 28, 0, 0, 0, 0)
Me.HInicio.EnterMoveNextControl = True
Me.HInicio.Location = New System.Drawing.Point(256, 49)
Me.HInicio.Name = "HInicio"
Me.HInicio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.HInicio.Properties.Appearance.Options.UseFont = True
Me.HInicio.Properties.Appearance.Options.UseTextOptions = True
Me.HInicio.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
Me.HInicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
Me.HInicio.Size = New System.Drawing.Size(109, 22)
Me.HInicio.TabIndex = 69
'
'Finicio
'
Me.Finicio.EditValue = New Date(2008, 11, 25, 0, 0, 0, 0)
Me.Finicio.EnterMoveNextControl = True
Me.Finicio.Location = New System.Drawing.Point(154, 49)
Me.Finicio.Name = "Finicio"
Me.Finicio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Finicio.Properties.Appearance.Options.UseFont = True
Me.Finicio.Properties.Appearance.Options.UseTextOptions = True
Me.Finicio.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
Me.Finicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
Me.Finicio.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
Me.Finicio.Size = New System.Drawing.Size(96, 22)
Me.Finicio.TabIndex = 68
'
'FFin
'
Me.FFin.EditValue = New Date(2008, 11, 25, 0, 0, 0, 0)
Me.FFin.EnterMoveNextControl = True
Me.FFin.Location = New System.Drawing.Point(154, 75)
Me.FFin.Name = "FFin"
Me.FFin.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FFin.Properties.Appearance.Options.UseFont = True
Me.FFin.Properties.Appearance.Options.UseTextOptions = True
Me.FFin.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
Me.FFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
Me.FFin.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
Me.FFin.Size = New System.Drawing.Size(96, 22)
Me.FFin.TabIndex = 70
'
'FrmImpAgendaInd
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(454, 229)
Me.ControlBox = False
Me.Controls.Add(Me.HFin)
Me.Controls.Add(Me.HInicio)
Me.Controls.Add(Me.Finicio)
Me.Controls.Add(Me.FFin)
Me.Controls.Add(Me.LabelControl4)
Me.Controls.Add(Me.RadioGroupTipoCita)
Me.Controls.Add(Me.Panel1)
Me.Controls.Add(Me.LabelControl3)
Me.Controls.Add(Me.LabelControl2)
Me.Controls.Add(Me.LabelControl1)
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
Me.Name = "FrmImpAgendaInd"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
Me.Panel1.ResumeLayout(False)
CType(Me.RadioGroupTipoCita.Properties, System.ComponentModel.ISupportInitialize).EndInit()
CType(Me.HFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
CType(Me.HInicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
CType(Me.Finicio.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
CType(Me.Finicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
CType(Me.FFin.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
CType(Me.FFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)
Me.PerformLayout()

End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents RadioGroupTipoCita As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Private WithEvents HFin As DevExpress.XtraEditors.TimeEdit
    Private WithEvents HInicio As DevExpress.XtraEditors.TimeEdit
    Private WithEvents Finicio As DevExpress.XtraEditors.DateEdit
    Private WithEvents FFin As DevExpress.XtraEditors.DateEdit
End Class
