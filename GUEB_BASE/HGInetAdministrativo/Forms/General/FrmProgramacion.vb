Imports Microsoft.VisualBasic
Imports System
Imports System.Collections
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports DevExpress.XtraScheduler
Imports DevExpress.XtraScheduler.Drawing
Imports FworkHgi

Public Class FrmProgramacion
    Dim Encabezado As DevExpress.XtraScheduler.Drawing.SchedulerHeader
    Private schedulerStorage As DevExpress.XtraScheduler.SchedulerStorage
    Dim LECTOR As BindingSource
    Dim cmd As New Cl_EjecutarSQL

    Private Sub schedulerControl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub FrmProgramacion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Crearrecursos()
        Me.SchedulerControl1.GroupType = SchedulerGroupType.Resource
        Me.SchedulerControl1.GroupType = SchedulerGroupType.Date
        YMostrarDetalle()



    End Sub
    Private Sub Crearrecursos()
        schedulerStorage = New DevExpress.XtraScheduler.SchedulerStorage()
        SchedulerStorage1.Resources.Clear()

        'Dim r As Resource = New Resource("Jbedoya", "Jorge")
        'SchedulerStorage1.Resources.Add(r)

        'r = New Resource(2, "Audi TT")
        'SchedulerStorage1.Resources.Add(r)

        'r = New Resource(3, "Jaguar XK")
        'SchedulerStorage1.Resources.Add(r)

        'r = New Resource(4, "Porsche Boxter")
        'SchedulerStorage1.Resources.Add(r)

    End Sub
    Private Sub YMostrarDetalle()
        Try


            Dim StrSql As String
            Dim StrCondicion As String = ""
            StrSql = "Select * From TblOportunidadesAct"

            cmd = New Cl_EjecutarSQL(1)
            LECTOR = New BindingSource
            LECTOR.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            LECTOR.MoveFirst()
            Me.SchedulerStorage1.Appointments.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            Me.SchedulerStorage1.Appointments.Mappings.AllDay = "IntAgenda"
            Me.SchedulerStorage1.Appointments.Mappings.Description = "StrDetalle"
            Me.SchedulerStorage1.Appointments.Mappings.End = "DatFechaF"
            'Me.SchedulerStorage1.Appointments.Mappings.Label = "IdOportunidad"
            'Me.SchedulerStorage1.Appointments.Mappings.Location = "IdOportunidad"
            'Me.SchedulerStorage1.Appointments.Mappings.RecurrenceInfo = "RecurrenceInfo"
            'Me.SchedulerStorage1.Appointments.Mappings.ReminderInfo = "ReminderInfo"
            Me.SchedulerStorage1.Appointments.Mappings.ResourceId = "StrUsuario"
            Me.SchedulerStorage1.Appointments.Mappings.Start = "DatFechaI"
            Me.SchedulerStorage1.Appointments.Mappings.Status = "Status"
            Me.SchedulerStorage1.Appointments.Mappings.Subject = "Subject"
            Me.SchedulerStorage1.Appointments.Mappings.Type = "StrActividad"
            'Me.SchedulerStorage1.Appointments.CustomFieldMappings.Add(  

            Dim Opo As AppointmentCustomFieldMapping = New AppointmentCustomFieldMapping("Oportunidad", "IdOportunidad")
            Dim customStatusMapping As AppointmentCustomFieldMapping = New AppointmentCustomFieldMapping("Actividad", "StrActividad", FieldValueType.String)
            SchedulerStorage1.Appointments.CustomFieldMappings.Add(Opo)
            SchedulerStorage1.Appointments.CustomFieldMappings.Add(customStatusMapping)


            'Me.SchedulerStorage1.Resources.DataSource = Me.carsBindingSource
            'Me.SchedulerStorage1.Resources.Mappings.Id = "ID"
            'Me.SchedulerStorage1.Resources.Mappings.Image = "Picture"

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try





    End Sub

    Public Sub Guardar()
        Dim str As String
        Try
            If cmd.ds.HasChanges Then
                str = cmd.ActualizarDatosDataSet(cmd.ds, "TB1")
                If str = "OK" Then
                    '                Cl_FuncionesForms.MensajeSatisfactorio("El registro se guardo con éxito")
                Else
                    Cl_FuncionesForms.MensajeCritico( str)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        Guardar()
    End Sub


    Private Sub SchedulerControl1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SchedulerControl1.Click

    End Sub

    Private Sub SchedulerControl1_EditAppointmentFormShowing(ByVal sender As Object, ByVal e As DevExpress.XtraScheduler.AppointmentFormEventArgs) Handles SchedulerControl1.EditAppointmentFormShowing
        'e.Handled = True
        'Dim form As FrmFor = New FrmFor(SchedulerControl1, e.Appointment, e.OpenRecurrenceForm)
        'Dim form As FrmFor = New FrmFor
        'form.ShowDialog(Me)

    End Sub
End Class