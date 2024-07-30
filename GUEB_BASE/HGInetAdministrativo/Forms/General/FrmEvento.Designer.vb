Imports DevExpress.XtraScheduler.UI

Partial Class FrmEvento
	''' <summary>
	''' Clean up any resources being used.
	''' </summary>
	Protected Overrides Sub Dispose(ByVal disposing As Boolean)
		If disposing Then
			If components IsNot Nothing Then
				components.Dispose()
			End If
		End If
		MyBase.Dispose(disposing)
	End Sub

#Region "Designer generated code"
	''' <summary>
	''' Required method for Designer support - do not modify
	''' the contents of this method with the code editor.
	''' </summary>
	Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEvento))
		Me.lblFin = New DevExpress.XtraEditors.LabelControl()
		Me.edtStartDate = New DevExpress.XtraEditors.DateEdit()
		Me.edtEndDate = New DevExpress.XtraEditors.DateEdit()
		Me.progressPanel = New System.Windows.Forms.Panel()
		Me.tbProgress = New DevExpress.XtraEditors.TrackBarControl()
		Me.lblPercentCompleteValue = New DevExpress.XtraEditors.LabelControl()
		Me.lblPercentComplete = New DevExpress.XtraEditors.LabelControl()
		Me.edtStartTime = New DevExpress.XtraEditors.TimeEdit()
		Me.edtEndTime = New DevExpress.XtraEditors.TimeEdit()
		Me.lblInicio = New DevExpress.XtraEditors.LabelControl()
		Me.tbSubject = New DevExpress.XtraEditors.MemoEdit()
		Me.lblDescripcion = New System.Windows.Forms.Label()
		Me.btnGuardar = New DevExpress.XtraEditors.SimpleButton()
		Me.btnCancelar = New DevExpress.XtraEditors.SimpleButton()
		CType(Me.edtStartDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.edtStartDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.edtEndDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.edtEndDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.progressPanel.SuspendLayout()
		CType(Me.tbProgress, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.tbProgress.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.edtStartTime.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.edtEndTime.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.tbSubject.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'lblFin
		'
		resources.ApplyResources(Me.lblFin, "lblFin")
		Me.lblFin.Name = "lblFin"
		'
		'edtStartDate
		'
		resources.ApplyResources(Me.edtStartDate, "edtStartDate")
		Me.edtStartDate.Name = "edtStartDate"
		Me.edtStartDate.Properties.AccessibleName = resources.GetString("edtStartDate.Properties.AccessibleName")
		Me.edtStartDate.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(CType(resources.GetObject("edtStartDate.Properties.Buttons"), DevExpress.XtraEditors.Controls.ButtonPredefines))})
		Me.edtStartDate.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.edtStartDate.Properties.MaxValue = New Date(4000, 1, 1, 0, 0, 0, 0)
		'
		'edtEndDate
		'
		resources.ApplyResources(Me.edtEndDate, "edtEndDate")
		Me.edtEndDate.Name = "edtEndDate"
		Me.edtEndDate.Properties.AccessibleName = resources.GetString("edtEndDate.Properties.AccessibleName")
		Me.edtEndDate.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(CType(resources.GetObject("edtEndDate.Properties.Buttons"), DevExpress.XtraEditors.Controls.ButtonPredefines))})
		Me.edtEndDate.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.edtEndDate.Properties.MaxValue = New Date(4000, 1, 1, 0, 0, 0, 0)
		'
		'progressPanel
		'
		resources.ApplyResources(Me.progressPanel, "progressPanel")
		Me.progressPanel.Controls.Add(Me.tbProgress)
		Me.progressPanel.Controls.Add(Me.lblPercentCompleteValue)
		Me.progressPanel.Controls.Add(Me.lblPercentComplete)
		Me.progressPanel.Name = "progressPanel"
		Me.progressPanel.TabStop = True
		'
		'tbProgress
		'
		resources.ApplyResources(Me.tbProgress, "tbProgress")
		Me.tbProgress.Name = "tbProgress"
		Me.tbProgress.Properties.AutoSize = False
		Me.tbProgress.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.tbProgress.Properties.Maximum = 100
		Me.tbProgress.Properties.ShowValueToolTip = True
		Me.tbProgress.Properties.TickFrequency = 10
		'
		'lblPercentCompleteValue
		'
		resources.ApplyResources(Me.lblPercentCompleteValue, "lblPercentCompleteValue")
		Me.lblPercentCompleteValue.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.lblPercentCompleteValue.Appearance.Options.UseBackColor = True
		Me.lblPercentCompleteValue.Name = "lblPercentCompleteValue"
		'
		'lblPercentComplete
		'
		resources.ApplyResources(Me.lblPercentComplete, "lblPercentComplete")
		Me.lblPercentComplete.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.lblPercentComplete.Appearance.Options.UseBackColor = True
		Me.lblPercentComplete.Name = "lblPercentComplete"
		'
		'edtStartTime
		'
		resources.ApplyResources(Me.edtStartTime, "edtStartTime")
		Me.edtStartTime.Name = "edtStartTime"
		Me.edtStartTime.Properties.AccessibleName = resources.GetString("edtStartTime.Properties.AccessibleName")
		Me.edtStartTime.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		'
		'edtEndTime
		'
		resources.ApplyResources(Me.edtEndTime, "edtEndTime")
		Me.edtEndTime.Name = "edtEndTime"
		Me.edtEndTime.Properties.AccessibleName = resources.GetString("edtEndTime.Properties.AccessibleName")
		Me.edtEndTime.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		'
		'lblInicio
		'
		resources.ApplyResources(Me.lblInicio, "lblInicio")
		Me.lblInicio.Name = "lblInicio"
		'
		'tbSubject
		'
		resources.ApplyResources(Me.tbSubject, "tbSubject")
		Me.tbSubject.Name = "tbSubject"
		Me.tbSubject.Properties.AccessibleName = resources.GetString("tbSubject.Properties.AccessibleName")
		'
		'lblDescripcion
		'
		resources.ApplyResources(Me.lblDescripcion, "lblDescripcion")
		Me.lblDescripcion.Name = "lblDescripcion"
		'
		'btnGuardar
		'
		resources.ApplyResources(Me.btnGuardar, "btnGuardar")
		Me.btnGuardar.Name = "btnGuardar"
		'
		'btnCancelar
		'
		Me.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
		resources.ApplyResources(Me.btnCancelar, "btnCancelar")
		Me.btnCancelar.Name = "btnCancelar"
		'
		'FrmEvento
		'
		Me.AccessibleRole = System.Windows.Forms.AccessibleRole.Window
		resources.ApplyResources(Me, "$this")
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.Controls.Add(Me.btnCancelar)
		Me.Controls.Add(Me.btnGuardar)
		Me.Controls.Add(Me.lblDescripcion)
		Me.Controls.Add(Me.progressPanel)
		Me.Controls.Add(Me.edtStartTime)
		Me.Controls.Add(Me.edtStartDate)
		Me.Controls.Add(Me.lblInicio)
		Me.Controls.Add(Me.lblFin)
		Me.Controls.Add(Me.edtEndDate)
		Me.Controls.Add(Me.edtEndTime)
		Me.Controls.Add(Me.tbSubject)
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
		Me.Name = "FrmEvento"
		Me.ShowInTaskbar = False
		CType(Me.edtStartDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.edtStartDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.edtEndDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.edtEndDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.progressPanel.ResumeLayout(False)
		Me.progressPanel.PerformLayout()
		CType(Me.tbProgress.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.tbProgress, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.edtStartTime.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.edtEndTime.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.tbSubject.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub
#End Region
	Protected lblFin As DevExpress.XtraEditors.LabelControl
	Protected edtStartDate As DevExpress.XtraEditors.DateEdit
	Protected edtEndDate As DevExpress.XtraEditors.DateEdit
	Protected edtStartTime As DevExpress.XtraEditors.TimeEdit
	Protected edtEndTime As DevExpress.XtraEditors.TimeEdit
	Private components As System.ComponentModel.IContainer = Nothing
	Protected progressPanel As System.Windows.Forms.Panel
	Protected tbProgress As DevExpress.XtraEditors.TrackBarControl
	Protected lblPercentComplete As DevExpress.XtraEditors.LabelControl
	Protected lblPercentCompleteValue As DevExpress.XtraEditors.LabelControl
	Protected WithEvents lblInicio As DevExpress.XtraEditors.LabelControl
	Friend WithEvents tbSubject As DevExpress.XtraEditors.MemoEdit
	Friend WithEvents lblDescripcion As Label
	Friend WithEvents btnGuardar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents btnCancelar As DevExpress.XtraEditors.SimpleButton
End Class