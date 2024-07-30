Imports FworkHgi
Imports LibreriaGlobalHGInet.HgiNet.Controladores
Imports LibreriaGlobalHGInet.ObjetosComunes.Licenciamiento
Imports LibreriaGlobalHGInet.RegistroLog

Public Class FrmRegistrarEstacion
	Public nroaccesosdisp As Integer = 0
	Public idprograma As String = ""
	Public ctrlforma As FrmRegistrarProgramas

	Private Sub FrmRegistrarEstacion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)

		HgiTextNombre.Text = Cl_Funciones.GetNombreEquipo
		TxtPIN.Text = Cl_Versiones.PinEstacion(Cl_VariablesGlobalesRegistro.DatosLicReg.Aplicativo)
		HgiTextNroAccesos.Text = 1
		DatFechaReg.EditValue = Now
		HgiTextAccesosLibres.Text = nroaccesosdisp
		HgiTextIdLicencia.Text = "X"
	End Sub
	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
		Me.Close()
	End Sub

	Private Sub BtnRegistrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRegistrar.Click
		'Validar que el numero de estación no este vacio
		'HgiTextSerialAct.Text = Cl_Funciones.SerialEstaciones(Cl_Funciones.GetSerialBoard)
		If Cl_FuncionesTexto.EstallenoCampo(HgiTextIdLicencia.Text) Then
			If Cl_FuncionesTexto.EstallenoCampo(HgiTextNroAccesos.Text) Then
				If CInt(HgiTextNroAccesos.Text) <= CInt(HgiTextAccesosLibres.Text) Then
					With Cl_VariablesGlobalesRegistro.DatosLicReg
						'If Cl_Versiones.SerialEstacion(Pin, .Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos) Then


						Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()
						Dim datos_peticion As PeticionEstacion = New PeticionEstacion()
						Dim respuesta_peticion As InformacionEstacion = New InformacionEstacion()

						'Valida si la máquina cuenta con conexión a internet, para ejecutar el proceso.
						If Cl_Funciones.ValidarConexionInternet() Then

							datos_peticion.CodigoAplicativo = .Aplicativo
							datos_peticion.CodigoEdicion = .Edicion
							datos_peticion.CodigoLicencia = .Licencia
							datos_peticion.IdentificacionEmpresa = .Identificacion
							datos_peticion.Nombre = HgiTextNombre.Text
							datos_peticion.NumeroAccesos = HgiTextNroAccesos.Text
							datos_peticion.PinEstacion = TxtPIN.Text
							datos_peticion.Version = My.Application.Info.Version.Major & My.Application.Info.Version.Minor & My.Application.Info.Version.Build & My.Application.Info.Version.Revision

							Try
								respuesta_peticion = clase_licenciamiento.RegistroEstacion(datos_peticion, Cl_Funciones.ObtenerUrlPS(1, LibreriaGlobalHGInet.HgiNet.AmbientesUrl.HGInetLicencia.GetHashCode))
							Catch ex As Exception
								RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
								Cl_FuncionesForms.MensajeError(ex.Message)
							End Try


							If respuesta_peticion.BloqueaProceso = True Then
								If respuesta_peticion.EstacionExistente = True Then
									'VALIDAR SI EXISTE EN EL DAT.

									RegistroEstacionDat(respuesta_peticion, False)
								End If
								'	Valida si la notificación tiene contenido
								If respuesta_peticion.Notificacion IsNot Nothing Then
									Cl_FuncionesForms.MensajeError(respuesta_peticion.Notificacion.Mensaje)
									Exit Sub
								End If

							Else
								RegistroEstacionDat(respuesta_peticion, True)
							End If
						Else
							'PERMITE REGISTRO MANUAL 
							respuesta_peticion.SerialActivacion = HgiTextSerialAct.Text
							respuesta_peticion.PinEstacion = TxtPIN.Text
							RegistroEstacionDat(respuesta_peticion, True)
						End If



					End With
				Else
					Cl_FuncionesForms.MensajeCritico("El nro de accesos sobrepasa el número de accesos libres")
					HgiTextNroAccesos.Focus()
				End If
			Else
				Cl_FuncionesForms.MensajeCritico("El campo nro accesos no puede estar vacio")
				HgiTextNroAccesos.Focus()
			End If
		Else
			Cl_FuncionesForms.MensajeCritico("El campo nro estación no puede estar vacio")
			HgiTextIdLicencia.Focus()
		End If
	End Sub

	Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
		With Cl_VariablesGlobalesRegistro.DatosLicReg
			HgiTextSerialAct.Text = Cl_Versiones.SerialEstacion(TxtPIN.Text, .Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos)
		End With



	End Sub

	''' <summary>
	''' Realiza el registro de la estación en el archivo .dat
	''' </summary>
	''' <param name="respuesta_peticion">respuesta del proceso</param>
	''' <param name="alerta_registro">indica si se carga el mensaje de registro exitoso o no.</param>
	Private Sub RegistroEstacionDat(respuesta_peticion As InformacionEstacion, alerta_registro As Boolean)
		With Cl_VariablesGlobalesRegistro.DatosLicReg
			HgiTextSerialAct.Text = respuesta_peticion.SerialActivacion
			HgiTextIdLicencia.Text = respuesta_peticion.CodigoEstacion

			If Cl_Versiones.SerialEstacion(TxtPIN.Text, .Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos) = HgiTextSerialAct.Text Then
				Dim sql As String = ""
				Dim cmd As New Cl_EjecutarSQL

				Dim cmd_lic As New Cl_EjecutarSQL(2)

				sql = "SELECT * FROM TblLicencias" & vbCrLf
				sql += "INNER JOIN TblProgramas  On TblProgramas.IntIdPrograma = TblLicencias.IntIdPrograma" & vbCrLf
				sql += "WHERE StrPIN='" & respuesta_peticion.PinEstacion & "'" & vbCrLf

				If Cl_VariablesGlobales.ModoControlSerial = 2 Then
					sql += "And tblprogramas.stridcompania='" & Cl_VariablesGlobales.Compania & "'" & vbCrLf
				Else
					sql += "And tblprogramas.stridcompania='" & 1 & "'" & vbCrLf
				End If

				Dim dt_TblLicencias As DataTable = cmd_lic.SelectSqlOLEDB(sql)

				If dt_TblLicencias.Rows.Count > 0 Then
					sql = "DELETE FROM TblLicencias" & vbCrLf
					sql += "WHERE StrPIN='" & respuesta_peticion.PinEstacion & "'" & vbCrLf
					cmd.EjecutarSqlOldb(sql)
				End If

				sql = "Insert into TblLicencias" & vbCrLf
				sql += "(IntIdPrograma,StrNombre,StrPIN,IntNroAccesos,StrFechaRegistro,StrCodigoActivacion)" & vbCrLf
				sql += "values("
				sql += "'" & idprograma & "'," & vbCrLf
				sql += "'" & HgiTextNombre.Text & "'," & vbCrLf
				sql += "'" & TxtPIN.Text & "'," & vbCrLf
				sql += "'" & HgiTextNroAccesos.Text & "'," & vbCrLf
				sql += "'" & DatFechaReg.EditValue & "'," & vbCrLf
				sql += "'" & HgiTextSerialAct.Text & "')" & vbCrLf

				Dim rop As String = ""

				rop = cmd.EjecutarSqlOldb(sql)
				If rop = "OK" Then
					If alerta_registro = True Then
						Cl_FuncionesForms.MensajeSatisfactorio("La estación ha sido registrada satisfactoriamente")
					End If
					ctrlforma.EstacionesDisponibles()
					Me.Close()
				Else

					Cl_FuncionesForms.MensajeError(rop)
					MessageBox.Show(sql)
				End If

			Else
				Cl_FuncionesForms.MensajeCritico("El serial de activación es incorrecto")
				HgiTextSerialAct.Focus()
			End If
		End With
	End Sub



	Private Sub HgipIN1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

	End Sub
End Class