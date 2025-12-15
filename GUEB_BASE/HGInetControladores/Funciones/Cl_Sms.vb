Imports FworkHgi
Imports System.IO
Imports LibreriaGlobalHGInet.ObjetosComunes.Mensajeria.Respuesta
Imports LibreriaGlobalHGInet.ObjetosComunes.Mensajeria
Imports LibreriaGlobalHGInet.HgiNet.Controladores
''' <summary>
''' Realiza el proceso de  envio de sms utilizando la libreria de HGInetEmailServicios
''' </summary>
''' <remarks></remarks>
Public Class Cl_Sms
	''' <summary>
	''' Realiza el proceso de  envio de sms y almacena la informacion en la tabla TblSMSEnviados
	''' </summary>
	''' <param name="PstrHostEnvio">Url suministrada por hgi del servicio </param>
	''' <param name="PstrSerial">Serial suministrado por hgi para cada una de las empresas</param>
	''' <param name="IdNitEmpresa">Nit de la empresa</param>
	''' <param name="mensajesms">mensaje a enviar sin maximo 160 caracteres - no es permitido el uso de tiles, Ñ, ñ ó caracteres especiales</param>
	''' <param name="PstrCampana">identificador de la campaña en el caso que sea por campaña</param>
	''' <param name="Pstrterceros">Nit del destinatario</param>
	''' <returns> retorna  verdadero si el mensaje se envio correctamente</returns>
	''' <remarks></remarks>
	Public Shared Function enviarSMS(ByVal PstrHostEnvio As String, ByVal PstrSerial As String, ByVal IdNitEmpresa As String, ByVal mensajesms As MensajeContenidoSms, ByVal PstrCampana As String, ByVal Pstrterceros As String) As Boolean
		Dim StrSql As String
		Dim ListMensajeEnviosms As List(Of MensajeEnvioSms) = New List(Of MensajeEnvioSms)
		Dim ListaMesaje As List(Of MensajeContenidoSms) = New List(Of MensajeContenidoSms)
		ListaMesaje.Add(mensajesms)
		Try
            ListMensajeEnviosms = Ctl_CloudMensajeria.EnviarSms(PstrHostEnvio, PstrSerial, IdNitEmpresa, ListaMesaje, "646e7615-d1a6-4870-8e7d-e2facddf374f")
            If ListMensajeEnviosms(0).resultado = 0 Then
                Dim fecha_envio As Date = LibreriaGlobalHGInet.Funciones.Fecha.GetFecha

                Try
                    fecha_envio = Convert.ToDateTime(ListMensajeEnviosms(0).fecha_recepcion)
                Catch ex As Exception

                End Try

                StrSql = "Insert into TblSMSEnviados(StrUsuario,DatFecha,IntEnvio,StrTercero, StrCelular, StrEstacion,IntAplicativo, StrResultado )" & vbCrLf
                StrSql += "Select "
                StrSql += "'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
                StrSql += ",'" & ListMensajeEnviosms(0).fecha_recepcion & "'" & vbCrLf
                StrSql += "," & mensajesms.Id & vbCrLf
                StrSql += ",'" & Pstrterceros & "'" & vbCrLf
                StrSql += ",'" & mensajesms.NumerosCelulares(0) & "'" & vbCrLf
                StrSql += ",'" & Cl_Funciones.GetNombreEquipo & "'" & vbCrLf
                StrSql += "," & Cl_VariablesGlobales.IdAplicativo
                StrSql += ",'" & ListMensajeEnviosms(0).resultado & "'" & vbCrLf
                Cl_Funciones.EjecutaInstruccion(StrSql, 0)
                StrSql = "Update TblSMSEnvio" & vbCrLf
                StrSql += "Set IntResultado = '" & ListMensajeEnviosms(0).resultado & "'" & vbCrLf
                StrSql += ", DatFecha = '" & fecha_envio.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hora) & "'" & vbCrLf
                StrSql += "Where StrCelular = '" & mensajesms.NumerosCelulares(0) & "'" & vbCrLf
                StrSql += "And StrCampania = '" & PstrCampana & "'" & vbCrLf
                Cl_Funciones.EjecutaInstruccion(StrSql, 0)
                Return True
            Else
                Return False
            End If

        Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
        Return False
    End Function



End Class
