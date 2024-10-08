Imports System.Net.Mail
Imports System.IO
Imports LibreriaGlobalHGInet.ObjetosComunes.Mensajeria
Imports LibreriaGlobalHGInet.ObjetosComunes.Mensajeria.Mail.Respuesta
Imports LibreriaGlobalHGInet
Imports LibreriaGlobalHGInet.HgiNet.Controladores
Public Class mail
	Dim mensaje As MailMessage
	''' <summary>
	''' Envía un correo electrónico
	''' </summary>
	''' <param name="PCamposMail">Campos mail</param>
	''' <param name="PHtml">True o False</param>
	''' <param name="PMensaje">Mensaje</param>
	''' <param name="Pcuenta">Direccion de correo desde la cual se envian los mensajes del sistema</param>
	''' <param name="PDeDir">Cuenta con la cual se envia el correo</param>
	''' <param name="PDeNombre">Nombre del Buzon de correo que envia el mensaje</param>
	''' <param name="PPwd">Clave  de la cuenta de correo</param>
	''' <param name="PSSl">si tiene activado Secure Socket Layer </param>
	''' <param name="PHostEnvio">Nombre o Ip del servidor de correo</param>
	''' <param name="PPuerto"></param>
	''' <param name="PCC">Cuenta de correo alterna para recibir mensajes enviados</param>
	''' <remarks>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesForms
	'''    GrabaEnvio
	''' </remarks>
	''' 


	Public Shared Sub enviar(ByVal PCamposMail As Cl_VariablesGlobales.CamposMail, ByVal PHtml As Boolean, ByVal PMensaje As Boolean, ByVal Pcuenta As String, ByVal PDeDir As String, ByVal PDeNombre As String, ByRef PPwd As String, ByVal PSSl As Byte, ByVal PHostEnvio As String, ByVal PPuerto As Integer, ByVal PCC As String, ByVal PCampania As String, Optional ByVal PMuestraMensaje As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		Dim Cliente As New System.Net.Mail.SmtpClient
		Dim Correo As New System.Net.Mail.MailMessage
		Dim dt As DataTable = New DataTable()
		Dim Sql As String = ""
		Dim Fecha As String
		Dim EmailEnvio As String = "notificaciones@hgi.com.co"
		Dim UsuarioActual As String
		Dim IdNitEmpresa As String

		Dim IdAplicativo As String = Cl_VariablesGlobales.IdAplicativo

		'Se agrega validacion para que envie los correos de HGI por la cuenta parametrizada
		'Esto por que Hgi es el unico que puede hacer envio desde un correo diferente a notificaciones@hgi.com.co - Grupo Sof y HgiDocs
		If Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales) = "811021438" Then
			EmailEnvio = PDeDir
		End If

		'valida el correo origen
		Try
			UsuarioActual = Cl_VariablesGlobales.Usuario.Usuario
			IdNitEmpresa = Cl_VariablesGlobales.IdNitEmpresa

			If Not IsNothing(obj_variables_globales) Then
				UsuarioActual = obj_variables_globales.Usuario.Usuario
				IdNitEmpresa = obj_variables_globales.IdNitEmpresa
				IdAplicativo = obj_variables_globales.IdAplicativo
			End If

			'Se el usuario tiene marcado envio de email se asigna la informacion que este en el maestro de usuarios
			If Cl_FuncionesBD.GetUsuarioCampoByte(UsuarioActual, "IntEnvioEmail", obj_variables_globales) = 1 Then
				PDeDir = Cl_FuncionesBD.GetUsuarioCampoString(UsuarioActual, "StrEmailRemitente", obj_variables_globales)
				PDeNombre = Cl_FuncionesBD.GetUsuarioCampoString(UsuarioActual, "StrNombreRemitente", obj_variables_globales)
			End If
			Correo.From = New System.Net.Mail.MailAddress(PDeDir, PDeNombre)
		Catch ex As Exception
			If PMuestraMensaje = True And IdAplicativo <> 10 And IdAplicativo <> 11 Then
				'Cl_FuncionesForms.MensajeCritico("Cuenta Para envío de correo Inválida")
				Throw New ApplicationException("Cuenta Para envío de correo Inválida")
			Else
				GrabaEnvio(PCamposMail, "Cuenta Para envío de correo Inválida", Date.Now, "2", PCampania, "", obj_variables_globales)
			End If

			Exit Sub
		End Try
		Try
			If IsNothing(PCamposMail.Cuenta) Then
				If PMuestraMensaje = True Then
					'Cl_FuncionesForms.MensajeCritico("No existe cuenta de Destino")
					Throw New ApplicationException("No existe cuenta de Destino")
				Else
					GrabaEnvio(PCamposMail, "No existe cuenta de Destino", Date.Now, "2", PCampania, "", obj_variables_globales)
				End If
			End If
		Catch ex As Exception

		End Try



		'valida que el correo no este en la lista de bloqueados
		If InStr(PCamposMail.Cuenta, "@") > 0 Then
			Try
				Correo.To.Add(PCamposMail.Cuenta)
			Catch ex As Exception
				GrabaEnvio(PCamposMail, ex.Message.ToString, Date.Now, "3", PCampania, "", obj_variables_globales)
				Exit Sub
			End Try
		Else
			GrabaEnvio(PCamposMail, "error en  cuenta de Destino", Date.Now, "3", PCampania, "", obj_variables_globales)
			Exit Sub
		End If
		If Cl_FuncionesBD.TblCorreosBloqueadosValida(PCamposMail.Cuenta, obj_variables_globales) Then
			Fecha = CDate(Date.Now) & ":" & Date.Now.Second
			GrabaEnvio(PCamposMail, "Email Bloqueado " & Cl_FuncionesBD.TblCorreosBloqueadosDescripcion(PCamposMail.Cuenta, obj_variables_globales), Fecha, "2", PCampania, "", obj_variables_globales)
			Exit Sub
		End If

		If PPuerto = 100 Or PPuerto = 0 Then
			Try
				Dim Mensajes As List(Of MensajeContenido) = New List(Of MensajeContenido)()
				Dim ListMensajeEnvio As List(Of MensajeEnvio) = New List(Of MensajeEnvio)()
				Dim Mensajedet As MensajeContenido = New MensajeContenido()
				Dim ListaCorreos As List(Of Destinatario) = New List(Of Destinatario)
				Dim Remitente As Destinatario = New Destinatario
				Dim Destinatario As Destinatario = New Destinatario
				Dim CC As Destinatario = New Destinatario
				Dim RePly As Destinatario = New Destinatario
				Dim Listadjunto As List(Of Adjunto) = New List(Of Adjunto)
				Dim Padjunto As Adjunto = New Adjunto
				Remitente.Nombre = PDeNombre
				Remitente.Email = EmailEnvio
				Remitente.Tipo = 0
				ListaCorreos.Add(Remitente)
				Destinatario.Nombre = PDeNombre
				Destinatario.Email = PCamposMail.Cuenta
				Destinatario.Tipo = 1
				ListaCorreos.Add(Destinatario)
				RePly.Nombre = PDeNombre
				RePly.Email = PDeDir
				RePly.Tipo = 4
				ListaCorreos.Add(RePly)

				If InStr(PCC, "@") > 0 Then
					CC.Nombre = ""
					CC.Email = PCC
					CC.Tipo = 2
					ListaCorreos.Add(CC)
				End If
				If PCamposMail.Asunto = "" Then
					Mensajedet.Asunto = "Sin Asunto"
				Else
					Mensajedet.Asunto = PCamposMail.Asunto
				End If

				Dim j As Integer
				Dim I As Integer
				Try
					I = UBound(PCamposMail.Adjunto)
					For j = 0 To I
						Padjunto = New Adjunto
						Padjunto.ContenidoB64 = Convert.ToBase64String(Cl_Funciones.ConvertirArchvoByte(PCamposMail.Adjunto(j)))
						Padjunto.Nombre = Path.GetFileName(PCamposMail.Adjunto(j))
						Listadjunto.Add(Padjunto)

					Next
				Catch ex As Exception
					I = 0
				End Try
				Mensajedet.Adjuntos = Listadjunto
				If PHtml Then
					Mensajedet.ContenidoHtml = PCamposMail.Cuerpo
				Else
					Mensajedet.ContenidoTexto = PCamposMail.Cuerpo
				End If
				Mensajedet.UnoaUno = True
				Mensajedet.Emails = ListaCorreos
				Mensajes.Add(Mensajedet)

				ListMensajeEnvio = Ctl_CloudMensajeria.Enviar(PHostEnvio, Pcuenta, IdNitEmpresa, Mensajes)
				For Each item As MensajeEnvio In ListMensajeEnvio
					For Each respuesta As MensajeEnvioItem In item.Data
						GrabaEnvio(PCamposMail, "Entregado al servidor de correo", Date.Now, "1", PCampania, respuesta.MessageID, obj_variables_globales)
					Next
				Next

			Catch ex As Exception
				If PMuestraMensaje Then
					'Cl_Funciones.DesplegarError(ex)
					GrabaEnvio(PCamposMail, ex.Message.ToString, Date.Now, "3", PCampania, "", obj_variables_globales)
					Throw New ApplicationException(ex.Message, ex.InnerException)
				Else
					GrabaEnvio(PCamposMail, ex.Message.ToString, Date.Now, "3", PCampania, "", obj_variables_globales)
				End If

			End Try


		Else
			Try
				If InStr(PCC, "@") > 0 Then
					Correo.Bcc.Add(PCC)
				End If
				Dim j As Integer
				Dim I As Integer
				Try
					I = UBound(PCamposMail.Adjunto)
					For j = 0 To I
						Dim att1 As New System.Net.Mail.Attachment(PCamposMail.Adjunto(j))
						Correo.Attachments.Add(att1)
					Next
				Catch ex As Exception
					I = 0
				End Try


				'If Len(PCamposMail.Adjunto) > 0 Then
				'    Dim att1 As New System.Net.Mail.Attachment(PCamposMail.Adjunto)
				'    Correo.Attachments.Add(att1)
				'End If



				Correo.Subject = PCamposMail.Asunto
				Correo.Body = PCamposMail.Cuerpo
				'Correo.IsBodyHtml = False
				Correo.IsBodyHtml = PHtml
				Correo.Priority = System.Net.Mail.MailPriority.High

				'Cliente.Host = "209.239.124.177"
				Try
					Cliente.Host = PHostEnvio
				Catch ex As Exception
					If PMuestraMensaje = True Then
						'Cl_FuncionesForms.MensajeCritico("Host Para envío de correo Inválido")
						Throw New ApplicationException("Host Para envío de correo Inválido")
					Else
						GrabaEnvio(PCamposMail, "Host Para envío de correo Inválido", Date.Now, "2", PCampania, "", obj_variables_globales)
					End If

					Exit Sub
				End Try
				Cliente.UseDefaultCredentials = True

				Cliente.Credentials = New System.Net.NetworkCredential(Pcuenta, PPwd)
				If PSSl Then
					Cliente.EnableSsl = True
				End If

				Cliente.Port = PPuerto


				'Dim j As Integer
				'For j = 0 To Correo.To.Count - 1
				'    MessageBox.Show(Correo.To(j).Address)
				'Next j
				'objCorreo = New System.Net.Mail.MailMessage("jbedoya@hgi.com.co", "jbedoya@hgi.com.co", "ASUNTO", "CONTENIDO")
				'smtpCliente.UseDefaultCredentials = True
				'Cliente.Credentials = New System.Net.NetworkCredential("jbedoya@hgi.com.co", "hgi1234")
				Try
					'Cl_Funciones.IniciarBarrarProgreso("Generando Correo a " & Correo.To.ToString, True, False)
					'If PMuestraMensaje Then
					'	Cl_VariablesGlobales.BarraProgresoMensaje2 = "Generando Correo a " & Correo.To.ToString
					'End If

					Cliente.Send(Correo)
					'Dim Env As String = "Envio"
					'Cliente.SendAsync(Correo, Env)
					Dim Pme As String = ""

					Fecha = CDate(Date.Now) & ":" & Date.Now.Second
					Pme = "Entregado al servidor de correo"
					GrabaEnvio(PCamposMail, Pme, Fecha, "1", PCampania, "", obj_variables_globales)

				Catch ex As SmtpException
					Fecha = CDate(Date.Now) & ":" & Date.Now.Second
					GrabaEnvio(PCamposMail, ex.Message.ToString, Fecha, "3", PCampania, "", obj_variables_globales)
					'Cl_Funciones.DesplegarError(ex)
				Catch ex As Exception
					Fecha = CDate(Date.Now) & ":" & Date.Now.Second
					GrabaEnvio(PCamposMail, ex.Message.ToString, Fecha, "3", PCampania, "", obj_variables_globales)
					'Cl_Funciones.DesplegarError(ex)
				End Try
				'Cl_Funciones.PararBarraProgreso()
			Catch ex As Exception
				Fecha = CDate(Date.Now) & ":" & Date.Now.Second
				GrabaEnvio(PCamposMail, ex.Message.ToString, Fecha, "3", PCampania, "", obj_variables_globales)
				If PMensaje Then
					'Cl_Funciones.DesplegarError(ex)
					Throw New ApplicationException(ex.Message, ex.InnerException)
				End If

			End Try


		End If


	End Sub



	''' <summary>
	''' Graba el envío de un correo electrónico en la base de datos
	''' </summary>
	''' <param name="PCamposMail">Campos mail</param>
	''' <param name="PResultado">Resultado</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	''' </see></remarks>
	Private Shared Sub GrabaEnvio(ByVal PCamposMail As Cl_VariablesGlobales.CamposMail, ByVal PResultado As String, ByVal PFecha As String, ByVal PrIntesultado As String, ByVal PCampania As String, ByVal PIdServidor As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String
		Dim Anexo As String

		Dim j As Integer
		Dim I As Integer
		Try
			I = UBound(PCamposMail.Adjunto) + 1
		Catch ex As Exception
			I = 0
		End Try
		Anexo = ""
		For j = 1 To I
			Anexo += PCamposMail.Adjunto(j - 1)
			If I > j Then
				Anexo += ","

			End If
		Next

		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo

		If Not IsNothing(obj_variables_globales) Then
			Usuario = obj_variables_globales.Usuario.Usuario
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		StrSql = "Insert into TblCorreosEnviados(StrUsuario,DatFecha,IntEnvio,StrMail,StrAsunto,StrAdjunto,StrEstacion,IntAplicativo,StrResultado,StrTercero, StrIdServidor)" & vbCrLf
		StrSql += "Select "
		StrSql += "'" & Usuario & "'" & vbCrLf
		StrSql += ",'" & Date.Now & "'" & vbCrLf
		StrSql += "," & PCamposMail.Envio & vbCrLf
		StrSql += ",'" & PCamposMail.Cuenta & "'" & vbCrLf
		StrSql += ",'" & PCamposMail.Asunto & "'" & vbCrLf
		StrSql += ",'" & Left(Anexo, 2000) & "'" & vbCrLf
		StrSql += ",'" & Cl_Funciones.GetNombreEquipo(obj_variables_globales) & "'" & vbCrLf
		StrSql += "," & IdAplicativo
		StrSql += ",'" & Left(PResultado, 200) & "'" & vbCrLf
		StrSql += ",'" & PCamposMail.Tercero & "'" & vbCrLf
		StrSql += ",'" & PIdServidor & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)

		StrSql = "Update TblCorreosEnvio" & vbCrLf
		StrSql += "Set StrResultado = '" & Left(PResultado, 200) & "'" & vbCrLf
		StrSql += ",IntResultado = '" & PrIntesultado & "'" & vbCrLf
		StrSql += ", DatFecha = '" & PFecha & "'" & vbCrLf
		StrSql += ", StrIdServidor = '" & PIdServidor & "'" & vbCrLf
		StrSql += "Where StridMail = '" & PCamposMail.Cuenta & "'" & vbCrLf
		StrSql += "And StrCampania = '" & PCampania & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)

	End Sub


	''' <summary>
	''' Envía correo electrónico con archivo adjunto
	''' </summary>
	''' <param name="PCamposMail">datos del envío</param>
	''' <param name="PHtml">indica si el correo es en Html</param>
	''' <param name="PMensajeCuerpo">mensaje del correo</param>
	''' <param name="PMostrarMensaje">indica si muestra barra de progreso</param>
	''' <param name="PRutaArchivo">ruta donde se encuentra el archivo</param>
	''' <param name="PUsuariosDestino">usuarios de destino</param>
	''' <param name="PTercerosDestino">nit terceros de destino</param>
	''' <remarks></remarks>
	Public Shared Sub Enviar(ByVal PCamposMail As Cl_VariablesGlobales.CamposMail, ByVal PHtml As Boolean, ByVal PMensajeCuerpo As String, ByVal PMostrarMensaje As Boolean, ByVal PRutaArchivo As String, Optional PUsuariosDestino() As String = Nothing, Optional PTercerosDestino() As String = Nothing)

		Dim Penvio As Integer
		Dim Dt As DataTable = New DataTable()
		Dim EPCuenta As String = ""
		Dim EPDeDir As String = ""
		Dim EPDeNombre As String = ""
		Dim EPPwd As String = ""
		Dim EPSSL As Byte
		Dim EPHostEnvio As String = ""
		Dim EPCC As String = ""
		Dim EPPuerto As Integer

		Dt = Cl_FuncionesBD.GetParametrosCorreo("1")
		If Dt.Rows.Count > 0 Then
			EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
			EPDeDir = Dt.Rows(0)("StrMailEnvio")
			EPDeNombre = Dt.Rows(0)("StrMailEnvioNombre")
			Try
				EPPwd = Dt.Rows(0)("StrPwdMailEnvio")
			Catch ex As Exception
			End Try
			EPSSL = Dt.Rows(0)("BitSSlEnvio")
			Try
				EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
			Catch ex As Exception
				EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios")
			End Try
			Try
				EPCC = Dt.Rows(0)("StrMailEnvioCCo")
			Catch ex As Exception
				EPCC = ""
			End Try

			EPPuerto = Dt.Rows(0)("IntPuertoEnvio")
		Else
			'Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")

		End If

		Try
			' Envía el correo electrónico a los usuarios
			If Not IsNothing(PUsuariosDestino) Then

				For Each usuario As String In PUsuariosDestino

					With PCamposMail
						.Envio = Penvio
						.Cuenta = Cl_FuncionesBD.GetUsuarioCampoString(usuario, "StrMail")
						.Cuerpo = ""
						.Cuerpo += "Estimado (a) " & vbCrLf
						.Cuerpo += Cl_FuncionesBD.GetUsuarioCampoString(usuario, "StrNombre") & vbCrLf
						.Cuerpo += vbCrLf
						.Cuerpo += vbCrLf
						.Cuerpo += PMensajeCuerpo
						.Cuerpo += vbCrLf
						.Cuerpo += vbCrLf
						.Cuerpo += "Cordialmente " & vbCrLf
						.Cuerpo += Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa") & vbCrLf
						ReDim .Adjunto(0)
						.Adjunto(0) = PRutaArchivo

						mail.enviar(PCamposMail, PHtml, PMostrarMensaje, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0")

					End With

				Next

			End If

			' Envía el correo electrónico a los terceros
			If Not IsNothing(PTercerosDestino) Then

				For Each tercero As String In PTercerosDestino

					With PCamposMail
						.Envio = Penvio
						.Cuenta = Cl_FuncionesBD.GetTerceroCampoString(tercero, "StrMail")
						.Cuerpo = ""
						.Cuerpo += "Señores: " & vbCrLf
						.Cuerpo += Cl_FuncionesBD.GetTerceroCampoString(tercero, "StrNombre") & vbCrLf & vbCrLf
						.Cuerpo += vbCrLf
						.Cuerpo += vbCrLf
						.Cuerpo += PMensajeCuerpo
						.Cuerpo += vbCrLf
						.Cuerpo += vbCrLf
						.Cuerpo += "Cordialmente " & vbCrLf
						.Cuerpo += Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa") & vbCrLf
						ReDim .Adjunto(0)
						.Adjunto(0) = PRutaArchivo

						mail.enviar(PCamposMail, PHtml, PMostrarMensaje, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0")

					End With

				Next

			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub


End Class