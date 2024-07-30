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
Imports DevExpress.Schedule
Imports System.Threading

Public Class FrmAgenda
    Dim CMDAGENDA1 As New Cl_EjecutarSQL
    Dim CMD_RECURSOS As New Cl_EjecutarSQL
    Dim SQLREC As String
    Dim SQLAGENDA As String
    Dim FechaInicio As DateTime
    Dim FechaFinal As DateTime
    Dim DtPermisos As DataTable
    Dim OpcEditar As Boolean = False
    Dim OpcIngresar As Boolean = False
    Dim FotoArea As Image
    Public trdEstado As Thread
    Public trdClasificación As Thread


    Private Sub FrmAgenda_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        'Preguntar que si hay citas por guardar
        If CMDAGENDA1.ds.HasChanges Then
            If Cl_FuncionesForms.MensajeInterrogacion("Hay cambios sin guardar en la agenda, desea guardarlos ahora?", True) = DialogResult.Yes Then
                Me.Guardar()
            End If
        End If



    End Sub
    Private Sub FrmAgenda_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        IniciarAgenda()
        'Colores por defecto fondos
        GroupControl3.Appearance.Options.UseBackColor = True
        GroupControl3.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        GroupControl3.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

        GroupControl2.Appearance.Options.UseBackColor = True
        GroupControl2.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        GroupControl2.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

        GroupControl1.Appearance.Options.UseBackColor = True
        GroupControl1.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        GroupControl1.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

        lblSesion.Text = Cl_VariablesGlobales.CRMParametro3 & ":"

    End Sub

    ''' <summary>
    ''' Establece parametros inicio
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub IniciarAgenda()
        Me.cbAgrupar.EditValue = SchedulerGroupType.Resource
        Me.ComboVista.EditValue = SchedulerViewType.Timeline
        Me.ComboVista.EditValue = SchedulerViewType.Day
        Me.ComboVista.EditValue = SchedulerViewType.Gantt

        FechaInicio = New DateTime(Now.Year, Now.Month, 1, 0, 0, 0)
        FechaFinal = New DateTime(Now.Year, Now.Month, Date.DaysInMonth(Now.Year, Now.Month), 23, 59, 0)
        SetPermisosAgenda()
        Me.ControlAgenda1.Enabled = False
        Me.FiltroAgenda.Enabled = False
        Me.BtnAplicarFiltro.Enabled = False
        Me.BtnQuitarFiltro.Enabled = False
        ControlAgenda1.Start = Date.Today
    End Sub

    ''' <summary>
    ''' Cargar Recursos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarRecursos(ByVal opcionfoto As Boolean)
        Dim ColorUsuario As Color
        Dim i, j As Integer
        Try
            If Not HgiCTArea.TxtClave.Text.ToString = "" Then
                SQLREC = "Select strIdUsuario as IdUsuario" & vbCrLf
                SQLREC += ",strNombre as Recurso" & vbCrLf
                SQLREC += ",TblImagenes.Imagen as Foto" & vbCrLf
                SQLREC += ",ColorUsuario" & vbCrLf
                SQLREC += "From TblUsuarios" & vbCrLf
                SQLREC += " left join TblImagenes on TblUsuarios.StrIdUsuario=TblImagenes.StrIdCodigo" & vbCrLf
                SQLREC += "Where StrArea='" & HgiCTArea.TxtClave.Text.ToString & "'" & vbCrLf
                SQLREC += "And IntEstadoUsuario=1" & vbCrLf
                If CheckSoloAgenda.Checked Then
                    SQLREC += "And strIdUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
                End If
                If Cl_VariablesGlobales.Usuario.OtrosUsuarios = 0 Then
                    SQLREC += "And strIdUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
                End If
                SQLREC += "And StrTabla='TblUsuarios'"
                SQLREC += "ORDER BY strNombre"

                DatosAgenda.Resources.DataSource = Nothing
                DatosAgenda.Resources.DataSource = CMD_RECURSOS.SelectSqlDataSet(SQLREC, "TB1")
                DatosAgenda.Resources.DataMember = "TB1"
                DatosAgenda.Resources.Mappings.Id = "IdUsuario"
                DatosAgenda.Resources.Mappings.Caption = "Recurso"
                ControlAgenda1.OptionsView.ResourceHeaders.ImageSize = New System.Drawing.Size(32, 32)

                If Not CheckOcultarFotos.Checked Then
                    If Not opcionfoto Then
                        Me.DatosAgenda.Resources.Mappings.Image = "Foto"
                    Else
                        For i = 0 To DatosAgenda.Resources.Count - 1
                            Try
                                DatosAgenda.Resources.Items(i).SetImage(FotoArea)
                            Catch ex As Exception
                            End Try
                        Next
                    End If
                    Me.ControlAgenda1.Views.TimelineView.ResourcesPerPage = 4
                Else
                    Me.ControlAgenda1.Views.TimelineView.ResourcesPerPage = 0
                End If

                'Poner Colores a los usuarios
                For j = 0 To DatosAgenda.Resources.Count - 1
                    Try
                        ColorUsuario = Color.FromArgb(CInt(CMD_RECURSOS.ds.Tables(0).Rows(j)("ColorUsuario")))
                        DatosAgenda.Resources.Items(j).SetColor(ColorUsuario)
                    Catch ex As Exception
                    End Try
                Next


            End If
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>
    ''' Cargar Agenda
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarAgenda()
        Try
            If HgiCTArea.TxtClave.Text <> "" Then
                If OpcEditar Or OpcIngresar Then
                    If CMDAGENDA1.ds.HasChanges Then
                        If Cl_FuncionesForms.MensajeInterrogacion("Hay cambios sin guardar en la agenda, desea guardarlos ahora?", False) = DialogResult.Yes Then
                            Me.Guardar()
                        End If
                    End If
                End If
                SQLAGENDA = "Select" & vbCrLf
                SQLAGENDA += "TblCitas.IdCita as id" & vbCrLf
                SQLAGENDA += ",TblCitas.StrUsuario as Recurso" & vbCrLf
                SQLAGENDA += ",TblCitas.StrTercero as IdTercero" & vbCrLf
                SQLAGENDA += ",TblCitas.StrVinculado as Dependencia" & vbCrLf
                SQLAGENDA += ",TblCitas.DatInicio as FechaInicio" & vbCrLf
                SQLAGENDA += ",TblCitas.DatFinal as FechaFinal" & vbCrLf
                SQLAGENDA += ",TblCitas.IntClasificacion as Clasificacion" & vbCrLf
                SQLAGENDA += ",TblCitas.StrObservaciones as Observaciones" & vbCrLf
                SQLAGENDA += ",TblCitas.StrActividad as Actividad" & vbCrLf
                SQLAGENDA += ",TblCitas.IntEstado as Estado" & vbCrLf
                SQLAGENDA += ",TblCitas.BitAgendar as Agendar" & vbCrLf
                SQLAGENDA += ",TblCitas.BitTodoDia as TodoDia" & vbCrLf
                SQLAGENDA += ",TblCitas.Oportunidad" & vbCrLf
                SQLAGENDA += ",TblCitas.StrParametro1 As Parametro1" & vbCrLf
                SQLAGENDA += ",TblCitas.BitVolverRecordar as VolverRecordar" & vbCrLf
                SQLAGENDA += ",TblCitas.BitRecordar as Recordar" & vbCrLf
                SQLAGENDA += ",TblCitas.StrUsuarioCreo as UsuarioCreo" & vbCrLf
                SQLAGENDA += "FROM TBLCITAS" & vbCrLf
                SQLAGENDA += "WHERE TBLCITAS.StrUsuario IN (" & vbCrLf
                SQLAGENDA += "SELECT strIdUsuario FROM dbo.TblUsuarios" & vbCrLf
                SQLAGENDA += "WHERE TblUsuarios.StrArea='" & HgiCTArea.TxtClave.Text.ToString & "'" & vbCrLf
                SQLAGENDA += "And BitAgendar=1" & vbCrLf
                SQLAGENDA += "And TblUsuarios.IntEstadoUsuario=1" & vbCrLf
                SQLAGENDA += ")" & vbCrLf
                SQLAGENDA += "AND DatInicio BETWEEN '" & FechaInicio & "' AND '" & FechaFinal & "'" & vbCrLf
                If Cl_VariablesGlobales.Usuario.OtrosUsuarios = 0 Then
                    SQLAGENDA += "And TblCitas.StrUsuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'"
                End If
                If CheckSoloAgenda.Checked Then
                    SQLAGENDA += "And TblCitas.StrUsuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'"
                End If
                DatosAgenda.Appointments.DataSource = Nothing
                DatosAgenda.Appointments.DataSource = CMDAGENDA1.SelectSqlDataSet(SQLAGENDA, "TB1")

                DatosAgenda.Appointments.DataMember = "TB1"
                CMDAGENDA1.ds.Tables("TB1").Columns("Agendar").DefaultValue = 1
                CMDAGENDA1.ds.Tables("TB1").Columns("UsuarioCreo").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario
                Me.DatosAgenda.Appointments.Mappings.ResourceId = "Recurso"
                Me.DatosAgenda.Appointments.CustomFieldMappings.Item("Tercero").Member = "IdTercero"
                Me.DatosAgenda.Appointments.Mappings.Start = "FechaInicio"
                Me.DatosAgenda.Appointments.Mappings.End = "FechaFinal"
                Me.DatosAgenda.Appointments.Mappings.AllDay = "TodoDia"
                Me.DatosAgenda.Appointments.Mappings.Description = "Observaciones"
                Me.DatosAgenda.Appointments.Mappings.Status = "Estado"
                Me.DatosAgenda.Appointments.Mappings.Label = "Clasificacion"
                Me.DatosAgenda.Appointments.Mappings.Subject = "Actividad"

                Me.DatosAgenda.Appointments.CustomFieldMappings.Item("Oportunidad").Member = "Oportunidad"
                Me.DatosAgenda.Appointments.CustomFieldMappings.Item("Recordar").Member = "Recordar"
                Me.DatosAgenda.Appointments.CustomFieldMappings.Item("VolverRecordar").Member = "VolverRecordar"
                Me.DatosAgenda.Appointments.CustomFieldMappings.Item("Parametro1").Member = "Parametro1"
                Me.DatosAgenda.Appointments.CustomFieldMappings.Item("Dependencia").Member = "Dependencia"
                'Activar Controles
                Me.ControlAgenda1.Enabled = True
                Me.FiltroAgenda.Enabled = True
                Me.BtnAplicarFiltro.Enabled = True
                Me.BtnQuitarFiltro.Enabled = True

                HgiCTTercero.TxtClave.Text = ""
                HgiMemoDescripcion.Text = ""
                LblTercero.Text = "Tercero:"
                LblActividad.Text = "Actividad:"
                LblOportunidad.Text = "Oportunidad:"
                'LblParametro1.Text = "Parametro1:"

                'Carga los datos del filtro
                FiltroAgenda.FilterString = DatosAgenda.Appointments.Filter
                Dim temp As String = FiltroAgenda.FilterString
                DatosAgenda.Appointments.Filter = String.Empty
                DatosAgenda.Appointments.Filter = temp



            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub cbView_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboVista.SelectedIndexChanged
        Try


            ControlAgenda1.ActiveViewType = CType(ComboVista.EditValue, SchedulerViewType)

        Catch ex As Exception
            ControlAgenda1.ActiveViewType = SchedulerViewType.Gantt
        End Try
        ControlAgenda1.Start = Fecha1.DateTime
    End Sub

    Private Sub cbGrouping_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbAgrupar.SelectedIndexChanged
        ControlAgenda1.GroupType = CType(cbAgrupar.EditValue, SchedulerGroupType)
    End Sub

    Private Sub BtnAplicarFiltro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAplicarFiltro.Click
        ControlAgenda1.Storage.Appointments.Filter = FiltroAgenda.FilterString
    End Sub

    Private Sub BtnQuitarFiltro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnQuitarFiltro.Click
        ControlAgenda1.Storage.Appointments.Filter = Nothing
        FiltroAgenda.FilterString = Nothing
    End Sub

    Private Sub ControlAgenda_ActiveViewChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ControlAgenda1.ActiveViewChanged
        Try
            ControlAgenda1.ActiveViewType = CType(ComboVista.EditValue, SchedulerViewType)


        Catch ex As Exception
            ControlAgenda1.ActiveViewType = SchedulerViewType.Gantt
        End Try
        ComboVista.EditValue = ControlAgenda1.ActiveViewType
    End Sub

    ''' <summary>
    ''' Agrgar una nueva cita
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ControlAgenda_EditAppointmentFormShowing(ByVal sender As Object, ByVal e As DevExpress.XtraScheduler.AppointmentFormEventArgs) Handles ControlAgenda1.EditAppointmentFormShowing
        Try
            Dim apt As Appointment = e.Appointment
            Dim openRecurrenceForm As Boolean = apt.IsRecurring AndAlso DatosAgenda.Appointments.IsNewAppointment(apt)

            Dim f As FrmCita = New FrmCita(CType(sender, SchedulerControl), apt, openRecurrenceForm, OpcEditar, OpcIngresar)


            f.LookAndFeel.ParentLookAndFeel = Me.LookAndFeel.ParentLookAndFeel
            e.DialogResult = f.ShowDialog()
            'Dim Vitas As String = ComboVista.EditValue
            'Me.Guardar()
            'ComboVista.EditValue = Vitas
            'If e.DialogResult = Windows.Forms.DialogResult.OK Then
            Try
                e.Appointment.CustomFields("Oportunidad") = f.Oportunidad
                e.Appointment.CustomFields("Parametro1") = f.Parametro1
                e.Appointment.CustomFields("Dependencia") = f.Dependencia
                e.Appointment.CustomFields("Recordar") = f.Recordar
                e.Appointment.CustomFields("VolverRecordar") = f.VolverRecordar
                e.Appointment.CustomFields("Tercero") = f.Tercero

            Catch ex As Exception
            End Try
            'End If

            e.Handled = True
            If apt.Type = AppointmentType.Pattern AndAlso ControlAgenda1.SelectedAppointments.Contains(apt) Then
                ControlAgenda1.SelectedAppointments.Remove(apt)
            End If
            'ComboVista.Text = Vitas
            ControlAgenda1.Refresh()
            ActualizarDatosDetalle()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub



    Private Sub BtnGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGuardar.Click
        Me.Guardar()
    End Sub

    ''' <summary>
    ''' Guardar Cambios
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Guardar()
        If OpcEditar Or OpcIngresar Then
            Dim msj As String
            If CMDAGENDA1.ds.HasChanges Then
                msj = CMDAGENDA1.ActualizarDatosDataSet2("tb1")
                If msj = "OK" Then
                    Cl_FuncionesForms.MensajeSatisfactorio("La agenda se actualizó exitosamente")

                    CargarAgenda()
                Else
                    Cl_FuncionesForms.MensajeError(msj)
                End If
            End If
        End If
    End Sub

    ''' <summary>
    ''' Permisos Sobre la agenda
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SetPermisosAgenda()
        Dim i, j, n, editar, ingresar, eliminar, anular, imprimir As Integer
        DtPermisos = Cl_Versiones.OpcionesxForm("10714")
        n = DtPermisos.Rows.Count
        If n > 0 Then
            For i = 0 To n - 1
                editar = DtPermisos.Rows(i).Item("Editar")
                ingresar = DtPermisos.Rows(i).Item("ingresar")
                eliminar = DtPermisos.Rows(i).Item("Eliminar")
                anular = DtPermisos.Rows(i).Item("Anular")
                imprimir = DtPermisos.Rows(i).Item("imprimir")

                For j = 0 To n - 1
                    Try
                        'Editar
                        If editar = -1 Then
                            ControlAgenda1.OptionsCustomization.AllowAppointmentEdit = UsedAppointmentType.All
                            ControlAgenda1.OptionsCustomization.AllowAppointmentDrag = UsedAppointmentType.All
                            ControlAgenda1.OptionsCustomization.AllowAppointmentDragBetweenResources = UsedAppointmentType.All
                            ControlAgenda1.OptionsCustomization.AllowAppointmentResize = UsedAppointmentType.All
                            ControlAgenda1.OptionsCustomization.AllowInplaceEditor = UsedAppointmentType.All
                            BtnGuardar.Enabled = True
                            OpcEditar = True
                        End If

                        'Ingresar
                        If ingresar = -1 Then
                            ControlAgenda1.OptionsCustomization.AllowAppointmentCreate = UsedAppointmentType.All
                            ControlAgenda1.OptionsCustomization.AllowAppointmentDrag = UsedAppointmentType.All
                            ControlAgenda1.OptionsCustomization.AllowAppointmentDragBetweenResources = UsedAppointmentType.All
                            ControlAgenda1.OptionsCustomization.AllowAppointmentCopy = UsedAppointmentType.All
                            ControlAgenda1.OptionsCustomization.AllowAppointmentResize = UsedAppointmentType.All
                            ControlAgenda1.OptionsCustomization.AllowInplaceEditor = UsedAppointmentType.All
                            BtnGuardar.Enabled = True
                            OpcIngresar = True
                        End If

                        'Eliminar
                        If eliminar = -1 Then
                            ControlAgenda1.OptionsCustomization.AllowAppointmentDelete = UsedAppointmentType.All
                            BtnGuardar.Enabled = True
                        End If

                        'Anular
                        If anular = -1 Then
                        End If

                        'Imprimir
                        If imprimir = -1 Then
                        End If
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                    End Try
                Next
            Next
        End If
    End Sub

    Private Sub ControlAgenda_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ControlAgenda1.Click
        Try
            ActualizarDatosDetalle()
        Catch ex As Exception

        End Try

    End Sub

    ''' <summary>
    ''' Actualizar Datos del detalle de la cita
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ActualizarDatosDetalle()
        Try

            With ControlAgenda1.SelectedAppointments

                If .Count > 0 Then
                    HgiCTTercero.TxtClave.Text = .Item(0).CustomFields("Tercero").ToString
                    HgiCTTerceroDir.TxtClave.Text = .Item(0).CustomFields("Tercero").ToString
                    HgiCTTerceroTel.TxtClave.Text = .Item(0).CustomFields("Tercero").ToString

                    Try
                        HgiCTOportunidad.TxtClave.Text = .Item(0).CustomFields("Oportunidad").ToString
                        HgiCTOportunidadCont.TxtClave.Text = .Item(0).CustomFields("Oportunidad").ToString
                        HgiCTOportunidadDir.TxtClave.Text = .Item(0).CustomFields("Oportunidad").ToString
                        HgiCTOportunidadTel.TxtClave.Text = .Item(0).CustomFields("Oportunidad").ToString
                        HgiCSesion.TxtClave.Text = .Item(0).CustomFields("Parametro1").ToString

                    Catch ex As Exception
                        HgiCTOportunidad.TxtClave.Text = "0"
                        HgiCTOportunidadCont.TxtClave.Text = "0"
                        HgiCTOportunidadDir.TxtClave.Text = "0"
                        HgiCTOportunidadTel.TxtClave.Text = "0"
                        HgiCSesion.TxtClave.Text = "0"
                    End Try

                    HgiCTActividad.TxtClave.Text = .Item(0).Subject
                    LblActividad.Text = "Actividad: " & HgiCTActividad.CboDatos.Text

                    LblTercero.Text = "Tercero: " & HgiCTTercero.TxtClave.Text & " - " & HgiCTTercero.CboDatos.Text
                    LblDireccion.Text = "Dirección: " & HgiCTTerceroDir.CboDatos.Text
                    LblTelefono.Text = "Teléfono: " & HgiCTTerceroTel.CboDatos.Text
                    HgiMemoDescripcion.Text = .Item(0).Description

                    'Oportunidades
                    LblOportunidad.Text = "Oportunidad: " & HgiCTOportunidad.CboDatos.Text
                    LblOportunidadCont.Text = "Contacto: " & HgiCTOportunidadCont.CboDatos.Text
                    LblOportunidadDir.Text = "Dirección: " & HgiCTOportunidadDir.CboDatos.Text
                    LblOportunidadTel.Text = "Teléfono: " & HgiCTOportunidadTel.CboDatos.Text
                    lblSesion.Text = Cl_VariablesGlobales.CRMParametro3 & ": " & HgiCSesion.CboDatos.Text

                Else
                    HgiCTTercero.TxtClave.Text = ""
                    HgiMemoDescripcion.Text = ""
                    LblTercero.Text = "Tercero:"
                    LblDireccion.Text = "Dirección:"
                    LblTelefono.Text = "Teléfono:"
                    LblActividad.Text = "Actividad:"
                    LblParametro3.Text = "Parametro1:"
                    LblOportunidad.Text = "Oportunidad:"
                    LblOportunidadCont.Text = "Contacto:"
                    LblOportunidadDir.Text = "Dirección:"
                    LblOportunidadTel.Text = "Teléfono:"
                    lblSesion.Text = Cl_VariablesGlobales.CRMParametro3 & ":"
                End If

            End With

        Catch ex As Exception

        End Try
    End Sub

    Private Sub BtnAct_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAct.Click
        CargarAgenda()
    End Sub

    Private Sub CheckSoloAgenda_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckSoloAgenda.CheckedChanged
        'CargarRecursos()
        CargarAgenda()
    End Sub

    Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
        Dim Fini As Date
        Dim FFin As Date
        Dim Tinf As Integer
        Dim Estado As Boolean = False

        Dim frm As FrmImpAgendaInd
        Fini = New DateTime(Fecha1.SelectionStart.Year, Fecha1.SelectionStart.Month, Fecha1.SelectionStart.Day, 0, 1, 1)
        FFin = New DateTime(Fecha1.SelectionStart.Year, Fecha1.SelectionStart.Month, Fecha1.SelectionStart.Day, 23, 59, 0)

        frm = New FrmImpAgendaInd(Fini, FFin, Estado, Tinf)

        Dim resp As DialogResult = frm.ShowDialog
        If resp = DialogResult.OK Then
            Fini = frm.Desde
            FFin = frm.Hasta
            Estado = frm.Respuesta
            Tinf = frm.TipoInf
        Else
            Fini = frm.Desde
            FFin = frm.Hasta
            Estado = frm.Respuesta
            Tinf = frm.TipoInf
        End If

        If Estado Then
            Dim InfAgenda As New InformeAgenda
            Dim cmd As New Cl_EjecutarSQL(1)
            Dim sql As String = ""

            sql = "Select" & vbCrLf
            sql += "TblCitas.DatInicio" & vbCrLf
            sql += ",TblCitas.DatFinal" & vbCrLf
            sql += ",TblCitas.StrObservaciones" & vbCrLf
            sql += ",TblTerceros.StrNombre" & vbCrLf
            sql += ",TblTerceros.StrDireccion" & vbCrLf
            sql += ",TblTerceros.StrTelefono" & vbCrLf
            sql += ",TblActividades.StrDescripcion as StrActividad" & vbCrLf
            sql += ",TblUsuarios.strNombre as NombreUsuario" & vbCrLf
            sql += ",TblOportunidades.Nombre as NombreOportunidad" & vbCrLf
            sql += ",TblOportunidades.Direccion as DireccionOpor" & vbCrLf
            sql += ",TblOportunidades.Telefono as TelefonoOpor" & vbCrLf
            sql += "From Tblcitas" & vbCrLf
            sql += "left join TblTerceros on TblCitas.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            sql += "left join TblActividades on TblCitas.StrActividad = TblActividades.StrIdActividad" & vbCrLf
            sql += "left join TblUsuarios on TblCitas.StrUsuario = TblUsuarios.strIdUsuario" & vbCrLf
            sql += "left join TblOportunidades on TblCitas.Oportunidad = TblOportunidades.IdOportunidad" & vbCrLf
            sql += "Where TblCitas.StrUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
            sql += "AND TblCitas.DatInicio BETWEEN '" & Fini & "' AND '" & FFin & "'" & vbCrLf
            sql += "ORDER BY TblCitas.DatInicio"

            'Configurar Informe de agenda
            InfAgenda.DataSource = cmd.SelectSqlDataSet(sql, "Datos")
            InfAgenda.LblDesde.Text = Fini
            InfAgenda.LblHasta.Text = FFin
            InfAgenda.XrPictureBox1.Image = Cl_FuncionesArchivos.GetLogoEmpresa(0)

            If Tinf = 1 Then
                InfAgenda.LblNombre.DataBindings.Item(0).Assign(InfAgenda.DataSource, "Datos.NombreOportunidad")
                InfAgenda.LblDireccion.DataBindings.Item(0).Assign(InfAgenda.DataSource, "Datos.DireccionOpor")
                InfAgenda.LblTelefono.DataBindings.Item(0).Assign(InfAgenda.DataSource, "Datos.TelefonoOpor")
                'InfAgenda.LblObs.DataBindings.Item(0).Assign(InfAgenda.DataSource, "Datos.ObervacionesOpor")
                InfAgenda.LabelTipoInf.Text = "OPORTUNIDAD"
            End If

            Dim Minforme As New Cl_Informes(Me)
            Minforme.MostrarInforme2(Me, InfAgenda)
            'Minforme.MostrarInformeScript(FrmPpalAdmin)

        End If

    End Sub

    Private Sub Fecha1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Fecha1.Click

        If Fecha1.SelectionStart.Month <> FechaInicio.Month Or Fecha1.SelectionStart.Year <> FechaInicio.Year Then
            FechaInicio = New DateTime(Fecha1.SelectionStart.Year, Fecha1.SelectionStart.Month, 1, 0, 1, 1)
            FechaFinal = New DateTime(Fecha1.SelectionStart.Year, Fecha1.SelectionStart.Month, Date.DaysInMonth(Fecha1.SelectionStart.Year, Fecha1.SelectionStart.Month), 23, 59, 0)
            CargarAgenda()
        End If

    End Sub

    ''' <summary>
    ''' Carga las clasificaciones por defecto 
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarClasificacionCitas()
        Dim cmd As New Cl_EjecutarSQL
        Dim sql As String
        Dim dt As DataTable
        Dim pcolor As Color
        Dim i As Integer
        Try
            sql = "SELECT" & vbCrLf
            sql += "IntTipo as Tipo" & vbCrLf
            sql += ",IntCodigo as Codigo" & vbCrLf
            sql += ",StrNombre as Descripcion" & vbCrLf
            sql += ",StrValor as Valor" & vbCrLf
            sql += "From TblAgendaEstados" & vbCrLf
            sql += "WHERE IntTipo =1 and StrIdArea='" & HgiCTArea.TxtClave.Text.ToString & "'" & vbCrLf
            sql += "ORDER BY IntCodigo"
            dt = cmd.SelectSql(sql)

            If dt.Rows.Count > 0 Then
                DatosAgenda.Appointments.Labels.Clear()
                For i = 0 To dt.Rows.Count - 1
                    pcolor = Color.FromArgb(CInt(dt.Rows(i)("Valor")))
                    DatosAgenda.Appointments.Labels.Add(pcolor, dt.Rows(i)("Descripcion"), dt.Rows(i)("Descripcion"))
                Next

            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    ''' <summary>
    ''' Carga las clasificaciones por defecto 
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarEstadosCitas()
        Dim cmd As New Cl_EjecutarSQL
        Dim sql As String
        Dim dt As DataTable
        Dim pcolor As Color
        Dim i As Integer
        Try
            sql = "SELECT" & vbCrLf
            sql += "IntTipo as Tipo" & vbCrLf
            sql += ",IntCodigo as Codigo" & vbCrLf
            sql += ",StrNombre as Descripcion" & vbCrLf
            sql += ",StrValor as Valor" & vbCrLf
            sql += "From TblAgendaEstados" & vbCrLf
            sql += "WHERE IntTipo =2 and StrIdArea='" & HgiCTArea.TxtClave.Text.ToString & "'" & vbCrLf
            sql += "ORDER BY IntCodigo"
            dt = cmd.SelectSql(sql)

            If dt.Rows.Count > 0 Then
                DatosAgenda.Appointments.Statuses.Clear()

                For i = 0 To dt.Rows.Count - 1
                    pcolor = Color.FromArgb(CInt(dt.Rows(i)("Valor")))
                    DatosAgenda.Appointments.Statuses.Add(pcolor, dt.Rows(i)("Descripcion"), dt.Rows(i)("Descripcion"))
                Next

            End If

            'ControlAgenda.WorkDays.Add(Week

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    ''' <summary>
    ''' Parámetros generales de la agenda por area.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarParametrosGeneralesxArea()
        Dim cmd As New Cl_EjecutarSQL
        Dim CmdImgEncabezado As New Cl_EjecutarSQL
        Dim sql As String
        Dim dt As DataTable
        Dim dtImg As DataTable
        Dim i As Integer
        Try

            sql = "SELECT StrIdArea as Codigo" & vbCrLf
            sql += ",StrDescripcion as Descripcion" & vbCrLf
            sql += ",DatHoraInicio as HoraInicio" & vbCrLf
            sql += ",DatHoraFinal as HoraFinal" & vbCrLf
            sql += ",IntDiasLaborales as DiasLaborales" & vbCrLf
            sql += ",BitRecordarCitas as RecordarCitas" & vbCrLf
            sql += ",IntRecordarCitasAntes as Minutos" & vbCrLf
            sql += ",BitMostrarFotosAgenda as MostrarFotosAgenda" & vbCrLf
            sql += ",BitCargarFestivos as CargarFestivos" & vbCrLf
            'sql += ",FotoArea" & vbCrLf
            sql += "FROM TblAreas" & vbCrLf
            sql += "Where StrIdArea='" & HgiCTArea.TxtClave.Text.ToString & "'" & vbCrLf
            sql += "Order By StrIdArea" & vbCrLf
            dt = cmd.SelectSql(sql)

            If dt.Rows.Count > 0 Then

                'Horario de trabajo
                Dim Hinicio, Hfin As TimeSpan
                Dim diaslaborales As Integer
                Dim Cargarfestivos, MostrarFotos As Boolean

                Try
                    Hinicio = CDate(dt.Rows(0)("HoraInicio")).TimeOfDay
                Catch ex As Exception

                End Try
                Try
                    Hfin = CDate(dt.Rows(0)("HoraFinal")).TimeOfDay
                Catch ex As Exception

                End Try

                diaslaborales = dt.Rows(0)("DiasLaborales")
                Cargarfestivos = dt.Rows(0)("CargarFestivos")
                MostrarFotos = dt.Rows(0)("MostrarFotosAgenda")
                Try
                    sql = Cl_FuncionesBD.GetSqlTblImagenes(HgiCTArea.TxtClave.Text.ToString, 0, "TblAreas")

                    dtImg = CmdImgEncabezado.SelectSqlDataSet(sql, "TB1").Tables("TB1")
                    If dtImg.Rows.Count > 0 Then
                        If dtImg.Rows(0)("Imagen").ToString() <> Nothing Then
                            FotoArea = Cl_FuncionesBD.Bytes_Imagen(CType(dtImg.Rows(0)("Imagen"), Byte()))
                        Else
                            FotoArea = Nothing
                        End If
                    Else
                        FotoArea = Nothing
                    End If

                Catch ex As Exception
                End Try

                'Cambiar Hora de Trabajo en las diferentes vistas
                With ControlAgenda1


                    .Views.DayView.VisibleTime.Start = Hinicio
                    .Views.DayView.VisibleTime.End = Hfin
                    .Views.DayView.WorkTime.Start = Hinicio
                    .Views.DayView.WorkTime.End = Hfin
                    .Views.TimelineView.WorkTime.Start = Hinicio
                    .Views.TimelineView.WorkTime.End = Hfin
                    .Views.WorkWeekView.VisibleTime.Start = Hinicio
                    .Views.WorkWeekView.VisibleTime.End = Hfin
                    .Views.WorkWeekView.WorkTime.Start = Hinicio
                    .Views.WorkWeekView.WorkTime.End = Hfin

                    .WorkDays.BeginUpdate()
                    .WorkDays.Clear()
                    .WorkDays.Add(diaslaborales)
                    .WorkDays.EndUpdate()
                End With

                'Cargar festivos
                If Cargarfestivos Then
                    Dim CmdFestivos As New Cl_EjecutarSQL
                    'Dim Fecha As Date = FechaInicio.Date
                    'Dim Descripcion As String
                    sql = "SELECT DatFecha as DiaFestivo,isnull(StrDescripcion,'') as Descripcion FROM TblFestivos" & vbCrLf
                    sql += "WHERE DatFecha BETWEEN '" & FechaInicio.Date & "' AND '" & FechaFinal & "'" & vbCrLf
                    dt.Clear()
                    dt = CmdFestivos.SelectSql(sql)
                    If dt.Rows.Count > 0 Then

                        For i = 0 To dt.Rows.Count - 1

                            Dim diafestivo As New Holiday(CDate(dt.Rows(i)("DiaFestivo")), CStr(dt.Rows(i)("Descripcion")), CStr(dt.Rows(i)("Descripcion")))
                            ControlAgenda1.WorkDays.Add(diafestivo)
                        Next

                    End If
                End If

                CargarRecursos(MostrarFotos)

            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub


    Private Sub ControlAgenda_CustomDrawDayHeader(ByVal sender As Object, ByVal e As DevExpress.XtraScheduler.CustomDrawObjectEventArgs) Handles ControlAgenda1.CustomDrawDayHeader

        ' Check whether the current object is a Day Header.
        Dim header As SchedulerHeader = TryCast(e.ObjectInfo, SchedulerHeader)
        If Not header Is Nothing Then
            ' Check whether the current date is a known holiday.
            Dim hol As Holiday = FindHoliday(header.Interval.Start.Date)
            If Not hol Is Nothing Then
                ' Add the holiday name to the day header's caption.
                If Len(header.Caption) > 5 Then
                    header.Caption = String.Format("{0} ({1})", hol.DisplayName, hol.Date.ToShortDateString())
                End If
            End If
        End If

    End Sub

    ' This method finds a holiday for the specified date.
    Private Function FindHoliday(ByVal [date] As DateTime) As Holiday
        For Each item As WorkDay In ControlAgenda1.WorkDays
            If TypeOf item Is Holiday Then
                Dim hol As Holiday = CType(item, Holiday)
                If hol.Date = [date] Then
                    Return hol
                End If
            End If
        Next item
        Return Nothing
    End Function



    Private Sub CheckOcultarFotos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckOcultarFotos.CheckedChanged
        CargarAgenda()
    End Sub

    Private Sub HgiCTArea_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiCTArea.Load

    End Sub

    Private Sub GroupControl3_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles GroupControl3.Paint

    End Sub

    Private Sub HgiCTArea_TeclaEnter(ByVal Sender As Object) Handles HgiCTArea.TeclaEnter
        CargarAgenda()
        'Clasificaciones y Estados
        ClasificacionCitas()
        EstadosCitas()
        CargarParametrosGeneralesxArea()

    End Sub

    Public Sub ClasificacionCitas()

        trdClasificación = New Thread(AddressOf CargarClasificacionCitas)
        trdClasificación.IsBackground = True
        trdClasificación.Start()
        trdClasificación.Join()
    End Sub
    Public Sub EstadosCitas()

        trdEstado = New Thread(AddressOf CargarEstadosCitas)
        trdEstado.IsBackground = True
        trdEstado.Start()
        trdEstado.Join()
    End Sub
End Class