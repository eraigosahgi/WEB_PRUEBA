Imports FworkHgi
Imports LibreriaGlobalHGInet
Imports LibreriaGlobalHGInet.Funciones
Imports LibreriaGlobalHGInet.HgiNet
Imports LibreriaGlobalHGInet.HgiNet.Controladores
Imports LibreriaGlobalHGInet.ObjetosComunes.Licenciamiento
Imports LibreriaGlobalHGInet.RegistroLog

Partial Public Class CtrlInterfazCloud

    Public Shared Forma As FrmIntefazCloud

    Public Sub New(ByVal form As FrmIntefazCloud)
        Forma = form
    End Sub

    Public Function ValidacionLicencia() As RespuestaLicenciaHappgi

        Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()

        Dim objeto_peticion As Peticion = New Peticion()
        Dim objeto_licencia As ValidarLicencia = New ValidarLicencia()
        Dim Empresa_Nit As String = Cl_FuncionesBD.GetEmpresaCampoString("StrNit") '"identificacion local"'

        '***************************************** VALIDACIÓN LICENCIA DESDE HGI ***************************************** 
        Try
            '	Datos de la petición principal.
            objeto_peticion.CodigoAplicativo = 23 'Cl_VariablesGlobales.DatLic.Aplicativo'
            objeto_peticion.IdentificacionEmpresa = Empresa_Nit
            objeto_peticion.EdicionAplicativo = 99 'Cl_VariablesGlobales.DatLic.Edicion'

            '	Datos de la licencia.
            objeto_licencia.CodigoAplicativo = 23 'Cl_VariablesGlobales.DatLic.Aplicativo'
            objeto_licencia.FechaConsulta = Fecha.GetFecha
            objeto_licencia.IdentificacionEmpresa = Empresa_Nit
            objeto_licencia.CodigoCompania = -1 'Cl_VariablesGlobales.Compania'
            objeto_licencia.SerialAplicativo = Cl_VariablesGlobales.DatLic.SerialAplicacion

            '	Metódo para el consumo de la api de validación de la licencia.
            Try

                'Ruta para licenciamiento localmente bd QA_HGI
                'http://atila.hgi.com.co:8880/HGInetSecurityLicencia/ 
                Forma.ruta_servicios = Cl_Funciones.ObtenerUrlPS(1, 23) 'Ambiente 23 es servicio de registro de licencias de happgi

                Dim Consulta As New LibreriaGlobalHGInet.Peticiones.ClienteRest(Of RespuestaLicenciaHappgi)(String.Format("{0}api/ValidarLicenciamientoHappgi", Forma.ruta_servicios), 1, "")

                Dim autenticacion_respuesta As RespuestaLicenciaHappgi = Consulta.POST(objeto_peticion)
                If autenticacion_respuesta.Notificacion.Codigo <> 0 Then
                    Throw New ApplicationException(autenticacion_respuesta.Notificacion.Mensaje)
                End If

                'If Forma.respuesta_licencia.Notificacion.Codigo > 0 Then
                '    Throw New ApplicationException(Forma.respuesta_licencia.Notificacion.Mensaje & "Nit Empresa: " & Empresa_Nit)
                'End If
                Forma.respuesta_licencia = autenticacion_respuesta

            Catch ex As Exception
                Try
                    RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
                Catch ex_log As Exception
                End Try

                Throw ex
            End Try



        Catch ex As Exception
            Try
                RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
            Catch ex_log As Exception
            End Try

            Throw ex
        End Try

        Return Forma.respuesta_licencia

    End Function

    Public Sub Autenticar()

        Try

            Dim Consulta As New LibreriaGlobalHGInet.Peticiones.ClienteRest(Of AutenticacionRespuesta)(String.Format("{0}Api/AuthenticationERP?empresa_identificacion={1}&usuario_codigo={2}&usuario_clave={3}", Forma.respuesta_licencia.IP, Forma.respuesta_licencia.TerceroIdentificacion, Forma.txtUsuario.Text, Forma.txtClave.Text), 1, "")

            Dim autenticacion_respuesta As AutenticacionRespuesta = Consulta.POST(Forma.respuesta_licencia)
            If autenticacion_respuesta.Notificacion IsNot Nothing Then
                Throw New ApplicationException(autenticacion_respuesta.Notificacion.Mensaje)
            ElseIf Consulta.CodHttp = 500 Or autenticacion_respuesta.JwtToken = "" Then
                Throw New ApplicationException("Error al generar el token de autenticación")
            Else
                RegistroLog.EscribirLog(New ApplicationException("Conexión establecida"), MensajeCategoria.Servicio, MensajeTipo.Exito, MensajeAccion.consulta)
                Forma.respuesta_autenticacion = autenticacion_respuesta
            End If

        Catch ex As Exception
            Dim mensaje_error As String = String.Format("Error al establecer la conexión con:{0}. {1}", Forma.respuesta_licencia.IP, ex.Message)

            If ex.InnerException IsNot Nothing Then
                mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
            End If

            RegistroLog.EscribirLog(New ApplicationException(mensaje_error), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
            Throw New ApplicationException(mensaje_error, ex.InnerException)
        End Try

    End Sub

End Class
