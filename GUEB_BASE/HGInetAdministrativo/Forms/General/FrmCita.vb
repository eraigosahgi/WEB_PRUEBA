Imports DevExpress.XtraScheduler
Imports DevExpress.XtraScheduler.UI
Imports FworkHgi

Public Class FrmCita
    Inherits DevExpress.XtraEditors.XtraForm
    Private control As SchedulerControl
    Private apt As Appointment
    Private openRecurrenceForm As Boolean = False
    Private suspendUpdateCount As Integer
    Private Controlador As AppointmentFormController
    Private OpcEditar As Boolean = False
	Private OpcIngresar As Boolean = False
	Private OpcRecursos As Boolean = False
	Public POrigen As String = ""
    Public Oportunidad As String 'Campo adicional
    Public Tercero As String 'Campo adicional
    Public Parametro1 As String  'Campo adicional
    Public Dependencia As String  'Campo adicional
    Public Recordar As Boolean 'Campo adicional
    Public VolverRecordar As Boolean 'Campo Adicional
    Public Agendar As Boolean 'Campo Adicional


#Region "Propiedades Y Constructor"

    Protected ReadOnly Property Appointments() As AppointmentStorage
        Get
            Return control.Storage.Appointments
        End Get
    End Property

    Protected Friend ReadOnly Property IsNewAppointment() As Boolean
        Get
            If Not Controlador Is Nothing Then
                Return Controlador.IsNewAppointment
            Else
                Return True
            End If
        End Get
    End Property
    Protected ReadOnly Property IsUpdateSuspended() As Boolean
        Get
            Return suspendUpdateCount > 0
        End Get
    End Property
    ''' <summary>
    ''' Formulario cita
    ''' </summary>
    ''' <param name="control">Control Agenda</param>
    ''' <param name="apt">Apoiment datos agenda</param>
    ''' <param name="openRecurrenceForm">si es recurrente</param>
    ''' <param name="opceditar">Opcion editar</param>
    ''' <param name="opcingresar">Opcion Eliminar</param>
    ''' <param name="Origen">Citas</param>
    ''' <param name="FrmOrigen">Origen del formulario de llamada true=Agenada,false=Gestion Tercero</param>
    ''' <remarks></remarks>
    Public Sub New(ByRef control As SchedulerControl, ByRef apt As Appointment, ByVal openRecurrenceForm As Boolean, ByVal opceditar As Boolean, ByVal opcingresar As Boolean, Optional ByVal Origen As String = "Citas", Optional ByVal FrmOrigen As Boolean = True)
        Me.OpcRecursos = FrmOrigen
        Me.openRecurrenceForm = openRecurrenceForm
        Me.Controlador = New AppointmentFormController(control, apt)
        Me.apt = apt
        Me.control = control
        Me.OpcEditar = opceditar
        Me.OpcIngresar = opcingresar
        
        SuspendUpdate()
        InitializeComponent()
        ResumeUpdate()
        UpdateForm()
        Cl_FuncionesForms.CentrarForma(Me)
        SetPermisos()

        If Origen = "GestionTercero" Then
            HgiCTActividad.Tabla = "TblActividadesGestionTer"
        Else
            HgiCTActividad.Tabla = "TblActividades"
        End If

        HgiCTParametro1.titulo = Cl_VariablesGlobales.CRMParametro3
        If HgiCTParametro1.titulo = "" Then
            HgiCTParametro1.Visible = False
        End If

    End Sub
#End Region

    Protected Sub SuspendUpdate()
        suspendUpdateCount += 1
    End Sub
    Protected Sub ResumeUpdate()
        If suspendUpdateCount > 0 Then
            suspendUpdateCount -= 1
        End If
    End Sub
    Private Sub UpdateForm()
        SuspendUpdate()
        Try

            Try
                TblTercero.TxtClave.Text = Me.apt.CustomFields("Tercero").ToString()
            Catch ex As Exception
                TblTercero.TxtClave.Text = ""
            End Try

            TblDependencia.CampoClave1 = TblTercero.TxtClave.Text
            HgiCTActividad.TxtClave.Text = Controlador.Subject
            Try

                TblDependencia.TxtClave.Text = Me.apt.CustomFields("Dependencia").ToString()
            Catch ex As Exception
                TblDependencia.TxtClave.Text = "0"
            End Try

            Try
                TblOportunidad.TxtClave.Text = Me.apt.CustomFields("Oportunidad").ToString()
            Catch ex As Exception
                TblOportunidad.TxtClave.Text = "0"
            End Try
            Try
                HgiCTParametro1.TxtClave.Text = Me.apt.CustomFields("Parametro1").ToString()
            Catch ex As Exception
                HgiCTParametro1.TxtClave.Text = "0"
            End Try

            Try
                ChkRecordar.Checked = Me.apt.CustomFields("Recordar")
            Catch ex As Exception
                ChkRecordar.Checked = False

            End Try
            Tercero = TblTercero.TxtClave.Text
            Oportunidad = TblOportunidad.TxtClave.Text
            Parametro1 = HgiCTParametro1.TxtClave.Text
            Dependencia = TblDependencia.TxtClave.Text
            Recordar = ChkRecordar.Checked
            VolverRecordar = Recordar
            Finicio.DateTime = Controlador.Start.Date
            FFin.DateTime = Controlador.End.Date
            HInicio.Time = DateTime.MinValue.AddTicks(Controlador.Start.TimeOfDay.Ticks)
            HFin.Time = DateTime.MinValue.AddTicks(Controlador.End.TimeOfDay.Ticks)
            ChkTododia.Checked = Controlador.AllDay
            HgiComboClasificacion.AppointmentLabel = Appointments.Labels.GetById(Controlador.LabelKey)
            HgiComboEstado.AppointmentStatus = Appointments.Statuses.GetById(Controlador.StatusKey)
            HgiComboRecurso.ResourceId = Controlador.ResourceId
            HgiComboEstado.Storage = control.Storage
            HgiComboClasificacion.Storage = control.Storage
            HgiComboRecurso.Storage = control.Storage
            HgiMemoDescripcion.Text = Controlador.Description
            If OpcRecursos = False Then
                lblLabel.Visible = False
                HgiComboClasificacion.Visible = False
                lblStatus.Visible = False
                HgiComboEstado.Visible = False
                Label2.Visible = False
                HgiComboRecurso.Visible = False
            End If
            'CheckRecordar.Checked = controller.HasReminder
        Finally
            ResumeUpdate()
        End Try
        UpdateIntervalControls()
    End Sub

    'Guardar Cita
    Private Sub btnOK_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmdOK.Click

        If TblTercero.TxtClave.Text = "" Then
            TblTercero.TxtClave.Text = "0"
        End If

        If TblOportunidad.TxtClave.Text = "" Then
            TblOportunidad.TxtClave.Text = "0"
        End If

        If HgiCTParametro1.TxtClave.Text = "" Then
            HgiCTParametro1.TxtClave.Text = "0"
        End If

        If TblDependencia.TxtClave.Text = "" Then
            TblDependencia.TxtClave.Text = "0"
        End If

        If HgiCTActividad.TxtClave.Text = "" Then
            Cl_FuncionesForms.MensajeCritico("Actividad No Valida")
            HgiCTActividad.Focus()
            Exit Sub

        End If

        ' Required to check appointment's conflicts.
        If (Not Controlador.IsConflictResolved()) Then
            Return
        End If

        Tercero = TblTercero.TxtClave.Text
        Controlador.Subject = HgiCTActividad.TxtClave.Text
        Oportunidad = TblOportunidad.TxtClave.Text
        Parametro1 = HgiCTParametro1.TxtClave.Text
        Dependencia = TblDependencia.TxtClave.Text
        Recordar = ChkRecordar.Checked
        VolverRecordar = ChkRecordar.Checked
        Controlador.Start = Me.Finicio.DateTime.Date + Me.HInicio.Time.TimeOfDay
        Controlador.End = Me.FFin.DateTime.Date + Me.HFin.Time.TimeOfDay
        Controlador.AllDay = Me.ChkTododia.Checked
        Controlador.SetStatus(HgiComboEstado.AppointmentStatus)
        Controlador.SetLabel(HgiComboClasificacion.AppointmentLabel)
        Controlador.ResourceId = HgiComboRecurso.ResourceId
        Controlador.Description = HgiMemoDescripcion.Text
        'controller.HasReminder = CheckRecordar.Checked
        'Save all changes made to the appointment edited in a form.
        Controlador.ApplyChanges()

    End Sub

    Private Sub MyAppointmentEditForm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        ' Required to show the recurrence form.
        If openRecurrenceForm Then
            openRecurrenceForm = False
        End If
    End Sub

    Private Sub dtStart_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Finicio.EditValueChanged
        If (Not IsUpdateSuspended) Then
            Controlador.Start = Finicio.DateTime.Date + HInicio.Time.TimeOfDay
        End If
        UpdateIntervalControls()
    End Sub
    ''' <summary>
    ''' Actualizar intervalos
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overridable Sub UpdateIntervalControls()
        If IsUpdateSuspended Then
            Return
        End If
        SuspendUpdate()
        Try
            Finicio.EditValue = Controlador.Start.Date
            FFin.EditValue = Controlador.End.Date
            HInicio.EditValue = Controlador.Start.TimeOfDay
            HFin.EditValue = apt.End.TimeOfDay
            Dim editedAptCopy As Appointment = Controlador.EditedAppointmentCopy
            Dim showControls As Boolean = IsNewAppointment OrElse editedAptCopy.Type <> AppointmentType.Pattern
            Finicio.Enabled = showControls
            FFin.Enabled = showControls
            Dim enableTime As Boolean = showControls AndAlso Not Controlador.AllDay
            HInicio.Visible = enableTime
            HInicio.Enabled = enableTime
            HFin.Visible = enableTime
            HFin.Enabled = enableTime
            ChkTododia.Enabled = showControls
        Finally
            ResumeUpdate()
        End Try
    End Sub
    Private Sub timeStart_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HInicio.EditValueChanged
        If (Not IsUpdateSuspended) Then
            Controlador.Start = Finicio.DateTime.Date + HInicio.Time.TimeOfDay
        End If
        UpdateIntervalControls()
    End Sub
    Private Sub timeEnd_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HFin.EditValueChanged
        If IsUpdateSuspended Then
            Return
        End If
        If IsIntervalValid() Then
            Controlador.End = FFin.DateTime.Date + HFin.Time.TimeOfDay
        Else
            HFin.EditValue = Controlador.End.TimeOfDay
        End If
    End Sub
    Private Sub dtEnd_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles FFin.EditValueChanged
        If IsUpdateSuspended Then
            Return
        End If
        If IsIntervalValid() Then
            Controlador.End = FFin.DateTime.Date + HFin.Time.TimeOfDay
        Else
            FFin.EditValue = Controlador.End.Date
        End If
    End Sub
    Private Function IsIntervalValid() As Boolean
        Dim lStart As DateTime = Finicio.DateTime + HInicio.Time.TimeOfDay
        Dim lEnd As DateTime = FFin.DateTime + HFin.Time.TimeOfDay
        Return lEnd >= lStart
    End Function
    Private Sub UpdateAppointmentStatus()
        Dim currentStatus As AppointmentStatus = HgiComboEstado.AppointmentStatus
        Dim newStatus As AppointmentStatus = Controlador.UpdateStatus(currentStatus)
        If Not newStatus Is currentStatus Then
            HgiComboEstado.AppointmentStatus = newStatus
        End If
    End Sub

    Private Sub CheckTododia_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkTododia.CheckedChanged
        Controlador.AllDay = Me.ChkTododia.Checked
        If (Not IsUpdateSuspended) Then
            UpdateAppointmentStatus()
        End If
        UpdateIntervalControls()
    End Sub
    Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
        Agendar = False
        Me.Close()
    End Sub

    Private Sub CheckRecordar_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkRecordar.CheckedChanged
        ' controller.HasReminder = Me.CheckRecordar.Checked
    End Sub
    ''' <summary>
    ''' Activar permisos cita
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SetPermisos()
        If OpcEditar Or OpcIngresar Then
            Cl_FuncionesForms.LimpiarControlsForma(PanelPpal, False)
            CmdOK.Enabled = True
            CmdFinalizar.Enabled = True
        Else
            Cl_FuncionesForms.LimpiarControlsForma(PanelPpal, True)
            CmdOK.Enabled = False
            CmdFinalizar.Enabled = False
        End If
    End Sub


    Private Sub CmdFinalizar_Click(sender As Object, e As EventArgs) Handles CmdFinalizar.Click

        If TblTercero.TxtClave.Text = "" Then
            TblTercero.TxtClave.Text = "0"
        End If

        If TblOportunidad.TxtClave.Text = "" Then
            TblOportunidad.TxtClave.Text = "0"
        End If

        If HgiCTParametro1.TxtClave.Text = "" Then
            HgiCTParametro1.TxtClave.Text = "0"
        End If

        If TblDependencia.TxtClave.Text = "" Then
            TblDependencia.TxtClave.Text = "0"
        End If


        If HgiCTActividad.TxtClave.Text = "" Then
            Cl_FuncionesForms.MensajeCritico("Actividad No Valida")
            HgiCTActividad.Focus()
            Exit Sub

        End If

        If OpcRecursos = False Then
            HgiComboRecurso.EditValue = Cl_VariablesGlobales.Usuario.Usuario

        End If

        If HgiComboRecurso.Text = "(Cualquiera)" Then
            Cl_FuncionesForms.MensajeCritico("Recurso No Valido")
            HgiComboRecurso.Focus()
            Exit Sub

        End If

        ' Required to check appointment's conflicts.
        If (Not Controlador.IsConflictResolved()) Then
            Return
        End If

        Tercero = TblTercero.TxtClave.Text
        Controlador.Subject = HgiCTActividad.TxtClave.Text
        Oportunidad = TblOportunidad.TxtClave.Text
        Parametro1 = HgiCTParametro1.TxtClave.Text
        Dependencia = TblDependencia.TxtClave.Text
        Recordar = ChkRecordar.Checked
        VolverRecordar = ChkRecordar.Checked
        Controlador.Start = Me.Finicio.DateTime.Date + Me.HInicio.Time.TimeOfDay
        Controlador.End = Me.FFin.DateTime.Date + Me.HFin.Time.TimeOfDay
        Controlador.AllDay = Me.ChkTododia.Checked
        Controlador.SetStatus(HgiComboEstado.AppointmentStatus)
        Controlador.SetLabel(HgiComboClasificacion.AppointmentLabel)
        Controlador.ResourceId = HgiComboRecurso.ResourceId
        Controlador.Description = HgiMemoDescripcion.Text
        'controller.HasReminder = CheckRecordar.Checked
        'Save all changes made to the appointment edited in a form.
        Controlador.ApplyChanges()
        Agendar = True

        If OpcRecursos = False Then
            Cl_FuncionesBD.CreaCita1(Cl_VariablesGlobales.Usuario.Usuario, TblTercero.TxtClave.Text, TblDependencia.TxtClave.Text, TblOportunidad.TxtClave.Text, 1, HgiMemoDescripcion.Text, 0, Me.Finicio.DateTime.Date + Me.HInicio.Time.TimeOfDay, Me.FFin.DateTime.Date + Me.HFin.Time.TimeOfDay, True, ChkTododia.Checked, ChkRecordar.Checked, HgiCTActividad.TxtClave.Text, ChkRecordar.Checked, "0", HgiCTParametro1.TxtClave.Text)
        End If


        Me.Close()
    End Sub

    Private Sub TblTercero_TeclaEnter(Sender As Object) Handles TblTercero.TeclaEnter
        CargaVinculados()
    End Sub
    Private Sub CargaVinculados()
        Dim Vinculados As Integer
        TblDependencia.CampoClave1 = TblTercero.TxtClave.Text
        Vinculados = Cl_FuncionesBD.GetTerceroVinculados(TblTercero.TxtClave.Text)

    End Sub
End Class