<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmGantt
	Inherits DevExpress.XtraEditors.XtraForm

	'Form overrides dispose to clean up the component list.
	<System.Diagnostics.DebuggerNonUserCode()>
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
	<System.Diagnostics.DebuggerStepThrough()>
	Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
		Dim TimeRuler1 As DevExpress.XtraScheduler.TimeRuler = New DevExpress.XtraScheduler.TimeRuler()
		Dim TimeRuler2 As DevExpress.XtraScheduler.TimeRuler = New DevExpress.XtraScheduler.TimeRuler()
		Dim TimeRuler3 As DevExpress.XtraScheduler.TimeRuler = New DevExpress.XtraScheduler.TimeRuler()
		Me.GanttDataSet = New DevExpress.XtraScheduler.SchedulerDataStorage(Me.components)
		Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
		Me.BtnGuardar = New DevExpress.XtraEditors.SimpleButton()
		Me.BtnAct = New DevExpress.XtraEditors.SimpleButton()
		Me.SplitContainerControl1 = New DevExpress.XtraEditors.SplitContainerControl()
		Me.ResourcesTree1 = New DevExpress.XtraScheduler.UI.ResourcesTree()
		Me.colIntOrden = New DevExpress.XtraScheduler.Native.ResourceTreeColumn()
		Me.colStrIdParametro = New DevExpress.XtraScheduler.Native.ResourceTreeColumn()
		Me.colStrDescripcion = New DevExpress.XtraScheduler.Native.ResourceTreeColumn()
		Me.ControlGantt = New DevExpress.XtraScheduler.SchedulerControl()
		CType(Me.GanttDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GroupControl3.SuspendLayout()
		CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SplitContainerControl1.SuspendLayout()
		CType(Me.ResourcesTree1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ControlGantt, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'GanttDataSet
		'
		'
		'
		'
		Me.GanttDataSet.AppointmentDependencies.AutoReload = False
		'
		'GroupControl3
		'
		Me.GroupControl3.Appearance.BackColor = System.Drawing.Color.SlateGray
		Me.GroupControl3.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.GroupControl3.Appearance.Options.UseBackColor = True
		Me.GroupControl3.CaptionLocation = DevExpress.Utils.Locations.Left
		Me.GroupControl3.Controls.Add(Me.BtnGuardar)
		Me.GroupControl3.Controls.Add(Me.BtnAct)
		Me.GroupControl3.Dock = System.Windows.Forms.DockStyle.Top
		Me.GroupControl3.Location = New System.Drawing.Point(0, 0)
		Me.GroupControl3.LookAndFeel.UseDefaultLookAndFeel = False
		Me.GroupControl3.LookAndFeel.UseWindowsXPTheme = True
		Me.GroupControl3.Name = "GroupControl3"
		Me.GroupControl3.Size = New System.Drawing.Size(927, 63)
		Me.GroupControl3.TabIndex = 1
		'
		'BtnGuardar
		'
		Me.BtnGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.BtnGuardar.Dock = System.Windows.Forms.DockStyle.Right
		Me.BtnGuardar.Enabled = False
		Me.BtnGuardar.ImageOptions.Image = Global.HgiNetAdministrativo.PrintRibbonControllerResources.RibbonPrintPreview_SaveLarge
		Me.BtnGuardar.ImageOptions.ImageIndex = 12
		Me.BtnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnGuardar.Location = New System.Drawing.Point(807, 4)
		Me.BtnGuardar.Name = "BtnGuardar"
		Me.BtnGuardar.Size = New System.Drawing.Size(58, 54)
		Me.BtnGuardar.TabIndex = 2
		Me.BtnGuardar.Text = "Guardar"
		'
		'BtnAct
		'
		Me.BtnAct.Dock = System.Windows.Forms.DockStyle.Right
		Me.BtnAct.ImageOptions.Image = Global.HgiNetAdministrativo.XRDesignRibbonControllerResources.RibbonUserDesigner_HtmlRefreshLarge
		Me.BtnAct.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnAct.Location = New System.Drawing.Point(865, 4)
		Me.BtnAct.Name = "BtnAct"
		Me.BtnAct.Size = New System.Drawing.Size(58, 54)
		Me.BtnAct.TabIndex = 39
		Me.BtnAct.Text = "Actualizar"
		'
		'SplitContainerControl1
		'
		Me.SplitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill
		Me.SplitContainerControl1.Location = New System.Drawing.Point(0, 63)
		Me.SplitContainerControl1.Name = "SplitContainerControl1"
		Me.SplitContainerControl1.Panel1.Controls.Add(Me.ResourcesTree1)
		Me.SplitContainerControl1.Panel1.Text = "Panel1"
		Me.SplitContainerControl1.Panel2.Controls.Add(Me.ControlGantt)
		Me.SplitContainerControl1.Panel2.Text = "Panel2"
		Me.SplitContainerControl1.Size = New System.Drawing.Size(927, 617)
		Me.SplitContainerControl1.SplitterPosition = 286
		Me.SplitContainerControl1.TabIndex = 2
		'
		'ResourcesTree1
		'
		Me.ResourcesTree1.Columns.AddRange(New DevExpress.XtraTreeList.Columns.TreeListColumn() {Me.colIntOrden, Me.colStrIdParametro, Me.colStrDescripcion})
		Me.ResourcesTree1.Cursor = System.Windows.Forms.Cursors.Default
		Me.ResourcesTree1.Dock = System.Windows.Forms.DockStyle.Fill
		Me.ResourcesTree1.Location = New System.Drawing.Point(0, 0)
		Me.ResourcesTree1.Name = "ResourcesTree1"
		Me.ResourcesTree1.OptionsBehavior.Editable = False
		Me.ResourcesTree1.SchedulerControl = Me.ControlGantt
		Me.ResourcesTree1.Size = New System.Drawing.Size(286, 617)
		Me.ResourcesTree1.TabIndex = 1
		'
		'colIntOrden
		'
		Me.colIntOrden.FieldName = "IntOrden"
		Me.colIntOrden.Name = "colIntOrden"
		Me.colIntOrden.SortOrder = System.Windows.Forms.SortOrder.Ascending
		'
		'colStrIdParametro
		'
		Me.colStrIdParametro.FieldName = "StrIdParametro"
		Me.colStrIdParametro.Name = "colStrIdParametro"
		'
		'colStrDescripcion
		'
		Me.colStrDescripcion.Caption = "Descripción"
		Me.colStrDescripcion.FieldName = "StrDescripcion"
		Me.colStrDescripcion.Name = "colStrDescripcion"
		Me.colStrDescripcion.Visible = True
		Me.colStrDescripcion.VisibleIndex = 0
		Me.colStrDescripcion.Width = 187
		'
		'ControlGantt
		'
		Me.ControlGantt.DataStorage = Me.GanttDataSet
		Me.ControlGantt.Dock = System.Windows.Forms.DockStyle.Fill
		Me.ControlGantt.Location = New System.Drawing.Point(0, 0)
		Me.ControlGantt.Name = "ControlGantt"
		Me.ControlGantt.Size = New System.Drawing.Size(636, 617)
		Me.ControlGantt.Start = New Date(2020, 8, 11, 0, 0, 0, 0)
		Me.ControlGantt.TabIndex = 0
		Me.ControlGantt.Text = "Gantt"
		Me.ControlGantt.Views.DayView.TimeRulers.Add(TimeRuler1)
		Me.ControlGantt.Views.FullWeekView.Enabled = True
		Me.ControlGantt.Views.FullWeekView.TimeRulers.Add(TimeRuler2)
		Me.ControlGantt.Views.WeekView.Enabled = False
		Me.ControlGantt.Views.WorkWeekView.TimeRulers.Add(TimeRuler3)
		'
		'FrmGantt
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(927, 680)
		Me.Controls.Add(Me.SplitContainerControl1)
		Me.Controls.Add(Me.GroupControl3)
		Me.Name = "FrmGantt"
		Me.Text = "Gantt"
		CType(Me.GanttDataSet, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GroupControl3.ResumeLayout(False)
		CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.SplitContainerControl1.ResumeLayout(False)
		CType(Me.ResourcesTree1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ControlGantt, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Friend WithEvents GanttDataSet As DevExpress.XtraScheduler.SchedulerDataStorage
	Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
	Friend WithEvents BtnGuardar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents BtnAct As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents SplitContainerControl1 As DevExpress.XtraEditors.SplitContainerControl
	Friend WithEvents ResourcesTree1 As DevExpress.XtraScheduler.UI.ResourcesTree
	Friend WithEvents colIntOrden As DevExpress.XtraScheduler.Native.ResourceTreeColumn
	Friend WithEvents colStrIdParametro As DevExpress.XtraScheduler.Native.ResourceTreeColumn
	Friend WithEvents colStrDescripcion As DevExpress.XtraScheduler.Native.ResourceTreeColumn
	Friend WithEvents ControlGantt As DevExpress.XtraScheduler.SchedulerControl
End Class
