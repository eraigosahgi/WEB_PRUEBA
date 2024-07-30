Imports System.Data.SqlClient
Imports DevExpress.XtraScheduler
Imports FworkHgi

Public Class FrmGantt
	Dim SQLGANTT As String
	Dim CMDGANTTSPRINT As New Cl_EjecutarSQL
	Dim CMDGANTTEVENTOS As New Cl_EjecutarSQL
	Dim CMDGANTTEVENTOSRELACIONADOS As New Cl_EjecutarSQL
	Dim DtPermisos As DataTable
	Dim OpcEditar As Boolean = False
	Dim OpcIngresar As Boolean = False
	Private Sub FrmCrmGantt_Load(sender As Object, e As EventArgs) Handles MyBase.Load

		'AddHandler GanttDataSet.AppointmentsInserted, AddressOf GanttDataSet_AppointmentsInserted
		AddHandler GanttDataSet.AppointmentsChanged, AddressOf GanttDataSet_AppointmentsChanged
		'AddHandler GanttDataSet.AppointmentsDeleted, AddressOf GanttDataSet_AppointmentsDeleted

		AddHandler GanttDataSet.AppointmentDependenciesInserted, AddressOf GanttDataSet_AppointmentDependenciesInserted
		AddHandler GanttDataSet.AppointmentDependenciesChanged, AddressOf GanttDataSet_AppointmentDependenciesChanged
		AddHandler GanttDataSet.AppointmentDependenciesDeleted, AddressOf GanttDataSet_AppointmentDependenciesDeleted

		AddHandler ControlGantt.ActiveViewChanged, AddressOf ControlGantt_ActiveViewChanged
		'AddHandler splitContainerControl1.SplitterPositionChanged, AddressOf splitContainerControl1_SplitterPositionChanged

		CargarGantt()
		SetPermisosGantt()
	End Sub
	Public Sub CargarGantt()
		' carga panel tree con las fases del Gantt
		CargarPanelRecursos()
		'Carga los casos en el panel Gantt
		CargarPanelGantt()
		'Carga las dependencias entre los casos
		CargarDependencias()

		ControlGantt.ActiveViewType = SchedulerViewType.Gantt
		ControlGantt.GroupType = SchedulerGroupType.Resource
		ControlGantt.GanttView.CellsAutoHeightOptions.Enabled = True
		' Hide unnecessary visual elements.
		ControlGantt.GanttView.ShowResourceHeaders = False
		ControlGantt.GanttView.NavigationButtonVisibility = NavigationButtonVisibility.Never
		' Disable user sorting in the Resource Tree (clicking the column will not change the sort order).
		colStrDescripcion.OptionsColumn.AllowSort = False

		ControlGantt.Start = New DateTime(Now.Year, Now.Month, 1, 0, 0, 0)
	End Sub

	Public Sub CargarPanelRecursos()
		'Panel izquierdo de recursos
		SQLGANTT = "SELECT StrIdParametro, 
					StrParametro, 
					StrDescripcion, 
					IntOrden					
					FROM TblCrmParametro4 where StrIdParametro <> 0"


		Try
			GanttDataSet.Resources.CustomFieldMappings.Add(New DevExpress.XtraScheduler.ResourceCustomFieldMapping("IntOrden", "IntOrden"))
		Catch ex As Exception

		End Try

		GanttDataSet.Resources.DataSource = CMDGANTTSPRINT.SelectSqlDataSet(SQLGANTT, "TB1")
		GanttDataSet.Resources.Mappings.Caption = "StrDescripcion"
		GanttDataSet.Resources.Mappings.Id = "StrIdParametro"
		GanttDataSet.Resources.Mappings.ParentId = "StrParametro"

		GanttDataSet.Resources.DataMember = "TB1"
	End Sub

	Public Sub CargarPanelGantt()
		'Panel central de casos
		SQLGANTT = "SELECT " & vbCrLf
		SQLGANTT += " IntIdEvento " & vbCrLf
		SQLGANTT += ",IntEmpresa " & vbCrLf
		SQLGANTT += ",StrCausa " & vbCrLf
		SQLGANTT += ",DatFechaProy " & vbCrLf
		SQLGANTT += ",StrParametro4 " & vbCrLf
		SQLGANTT += ",DatFechaInicio " & vbCrLf
		SQLGANTT += ",IntEstado " & vbCrLf
		SQLGANTT += ",StrDescripcion " & vbCrLf
		SQLGANTT += ",IntPorAvance " & vbCrLf
		SQLGANTT += " FROM TblEventos " & vbCrLf
		SQLGANTT += " WHERE (StrParametro4 <> 0 and StrParametro4 <> '*')" & vbCrLf
		SQLGANTT += " ORDER BY DatFecha DESC"

		GanttDataSet.Appointments.DataSource = CMDGANTTEVENTOS.SelectSqlDataSet(SQLGANTT, "TB1")
		GanttDataSet.Appointments.Mappings.AllDay = Nothing
		GanttDataSet.Appointments.Mappings.AppointmentId = "IntIdEvento"
		GanttDataSet.Appointments.Mappings.Description = "StrCausa"
		GanttDataSet.Appointments.Mappings.End = "DatFechaProy"
		GanttDataSet.Appointments.Mappings.ResourceId = "StrParametro4"
		GanttDataSet.Appointments.Mappings.Start = "DatFechaInicio"
		GanttDataSet.Appointments.Mappings.Status = "IntEstado"
		GanttDataSet.Appointments.Mappings.Subject = "StrDescripcion"
		GanttDataSet.Appointments.Mappings.PercentComplete = "IntPorAvance"


		GanttDataSet.Appointments.DataMember = "TB1"
	End Sub

	Public Sub CargarDependencias()
		SQLGANTT = "SELECT " & vbCrLf
		SQLGANTT += " IntEmpresa" & vbCrLf
		SQLGANTT += " ,IntEventoPPal  as Principal" & vbCrLf
		SQLGANTT += ",IntEventoRalacionado as Relacionado " & vbCrLf
		SQLGANTT += "FROM TblEventosRelacionados"

		'Casos dependientes
		GanttDataSet.AppointmentDependencies.DataSource = Nothing
		GanttDataSet.AppointmentDependencies.DataSource = CMDGANTTEVENTOSRELACIONADOS.SelectSqlDataSet(SQLGANTT, "TB1")
		GanttDataSet.AppointmentDependencies.Mappings.DependentId = "Principal"
		GanttDataSet.AppointmentDependencies.Mappings.ParentId = "Relacionado"

		GanttDataSet.AppointmentDependencies.DataMember = "TB1"
	End Sub

	Private Sub GanttDataSet_AppointmentsChanged(ByVal sender As Object, ByVal e As PersistentObjectsEventArgs)
		'Guardar()
		'CommitTask()
	End Sub
	'	Private Sub GanttDataSet_AppointmentsDeleted(ByVal sender As Object, ByVal e As PersistentObjectsEventArgs)
	'		CommitTask()
	'	End Sub
	'	Private Sub GanttDataSet_AppointmentsInserted(ByVal sender As Object, ByVal e As PersistentObjectsEventArgs)
	'		CommitTask()
	'		GanttDataSet.SetAppointmentId((CType(e.Objects(0), Appointment)), id)
	'	End Sub
	'	Private Sub CommitTask()
	'		Guardar()
	'	End Sub
	'#Region "#TaskDependencies"
	Private Sub GanttDataSet_AppointmentDependenciesChanged(ByVal sender As Object, ByVal e As PersistentObjectsEventArgs)
		'Guardar()
	End Sub
	Private Sub GanttDataSet_AppointmentDependenciesDeleted(ByVal sender As Object, ByVal e As PersistentObjectsEventArgs)
		'Guardar()
	End Sub
	Private Sub GanttDataSet_AppointmentDependenciesInserted(ByVal sender As Object, ByVal e As PersistentObjectsEventArgs)
		'Dim evento = e.Objects(0)
		'Dim idevento = evento.DependentId
		'Guardar()
	End Sub
	'	Private Sub CommitTaskDependency()
	'		Guardar()
	'	End Sub
	'#End Region ' #TaskDependencies
	'#Region "#RowUpdatedHandlers"
	'	Private id As Integer = 0
	'	Private Sub appointmentsTableAdapter_RowUpdated(ByVal sender As Object, ByVal e As SqlRowUpdatedEventArgs)
	'		If e.Status = UpdateStatus.Continue AndAlso e.StatementType = StatementType.Insert Then
	'			id = 0
	'			'Using cmd As New SqlCommand("SELECT @@IDENTITY", appointmentsTableAdapter.Connection)
	'			'	id = Convert.ToInt32(cmd.ExecuteScalar())
	'			'	e.Row("UniqueId") = id
	'			'End Using
	'		End If
	'	End Sub
	'#End Region ' #RowUpdatedHandlers
	Private Sub ControlGantt_ActiveViewChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ControlGantt.ActiveViewChanged
		'RemoveHandler splitContainerControl1.SplitterPositionChanged, AddressOf splitContainerControl1_SplitterPositionChanged
		'Dim isGanttView As Boolean = ControlGantt.ActiveViewType = SchedulerViewType.Gantt
		'Try
		'	splitContainerControl1.SplitterPosition = If(isGanttView, LastSplitContainerControlSplitterPosition, 0)
		'Finally
		'	AddHandler splitContainerControl1.SplitterPositionChanged, AddressOf splitContainerControl1_SplitterPositionChanged
		'End Try
	End Sub
	'	Private Sub splitContainerControl1_SplitterPositionChanged(ByVal sender As Object, ByVal e As EventArgs)
	'		'LastSplitContainerControlSplitterPosition = splitContainerControl1.SplitterPosition
	'	End Sub

	''' <summary>
	''' Guardar Cambios
	''' </summary>
	''' <remarks></remarks>
	Private Sub Guardar()
		'If OpcEditar Or OpcIngresar Then
		Dim msj As String
		If CMDGANTTEVENTOS.ds.HasChanges Then
			msj = CMDGANTTEVENTOS.ActualizarDatosDataSet2("TB1")
			If msj = "OK" Then
				Cl_FuncionesForms.MensajeSatisfactorio("El Gantt se actualizó exitosamente")
			Else
				Cl_FuncionesForms.MensajeError(msj)
			End If
		End If

		If CMDGANTTEVENTOSRELACIONADOS.ds.HasChanges Then
			msj = CMDGANTTEVENTOSRELACIONADOS.ActualizarDatosDataSet2("TB1")
		End If

		'End If
	End Sub

	Private Sub ControlGantt_EditAppointmentFormShowing(sender As Object, e As AppointmentFormEventArgs) Handles ControlGantt.EditAppointmentFormShowing
		Dim scheduler As DevExpress.XtraScheduler.SchedulerControl = CType(sender, DevExpress.XtraScheduler.SchedulerControl)
		Dim form As HgiNetAdministrativo.FrmEvento = New HgiNetAdministrativo.FrmEvento(scheduler, e.Appointment, e.OpenRecurrenceForm)
		Try
			e.DialogResult = form.ShowDialog
			e.Handled = True

		Finally
			form.Dispose()
		End Try

	End Sub

	Private Sub BtnGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGuardar.Click
		Me.Guardar()
	End Sub

	''' <summary>
	''' Permisos Sobre el Gantt
	''' </summary>
	''' <remarks></remarks>
	Private Sub SetPermisosGantt()
		Dim anular, imprimir As Integer
		' Dim i, j, n, editar, ingresar, eliminar As Integer
		'DtPermisos = Cl_Versiones.OpcionesxForm("10714")
		'n = DtPermisos.Rows.Count
		'If n > 0 Then
		'	For i = 0 To n - 1
		'		editar = DtPermisos.Rows(i).Item("Editar")
		'		ingresar = DtPermisos.Rows(i).Item("ingresar")
		'		eliminar = DtPermisos.Rows(i).Item("Eliminar")
		'		anular = DtPermisos.Rows(i).Item("Anular")
		'		imprimir = DtPermisos.Rows(i).Item("imprimir")

		'		For j = 0 To n - 1
		Try


			'Ingresar
			'If ingresar = -1 Then
			ControlGantt.OptionsCustomization.AllowAppointmentCreate = False 'UsedAppointmentType.All
			ControlGantt.OptionsCustomization.AllowAppointmentDrag = False 'UsedAppointmentType.All
			ControlGantt.OptionsCustomization.AllowAppointmentDragBetweenResources = False 'UsedAppointmentType.All
			ControlGantt.OptionsCustomization.AllowAppointmentCopy = False 'UsedAppointmentType.All
			ControlGantt.OptionsCustomization.AllowAppointmentResize = False 'UsedAppointmentType.All
			ControlGantt.OptionsCustomization.AllowInplaceEditor = False 'UsedAppointmentType.All
			BtnGuardar.Enabled = True
			OpcIngresar = True
			'End If


			'Editar
			'If editar = -1 Then
			'ControlGantt.OptionsCustomization.AllowAppointmentEdit = UsedAppointmentType.All
			ControlGantt.OptionsCustomization.AllowAppointmentDrag = UsedAppointmentType.All
			ControlGantt.OptionsCustomization.AllowAppointmentDragBetweenResources = UsedAppointmentType.All
			ControlGantt.OptionsCustomization.AllowAppointmentResize = UsedAppointmentType.All
			ControlGantt.OptionsCustomization.AllowInplaceEditor = False 'UsedAppointmentType.All
			BtnGuardar.Enabled = True
			OpcEditar = True
			'End If



			'Eliminar
			'If eliminar = -1 Then
			ControlGantt.OptionsCustomization.AllowAppointmentDelete = False 'UsedAppointmentType.All
			BtnGuardar.Enabled = True
			'End If

			'Anular
			If anular = -1 Then
			End If

			'Imprimir
			If imprimir = -1 Then
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		'		Next
		'	Next
		'End If
	End Sub

	Private Sub BtnAct_Click(sender As Object, e As EventArgs) Handles BtnAct.Click
		CargarGantt()
	End Sub
End Class