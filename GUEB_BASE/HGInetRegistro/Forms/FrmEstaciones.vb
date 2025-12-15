Imports FworkHgi
Imports LibreriaGlobalHGInet.HgiNet.Controladores
Imports LibreriaGlobalHGInet.ObjetosComunes.Licenciamiento
Imports LibreriaGlobalHGInet.RegistroLog

Public Class FrmEstaciones

#Region "Variables Básicas"
	''' <summary>
	''' comando con dataset
	''' </summary>
	''' <remarks></remarks>
	Public CMD As Cl_EjecutarSQL

	''' <summary>
	''' Sql de la maestra
	''' </summary>
	''' <remarks></remarks>
	Dim SQL As String
	''' <summary>
	''' Binding source
	''' </summary>
	''' <remarks></remarks>
	Public LECTOR As BindingSource

	Public idprograma As String = ""
	Public intprograma As Integer = 0
	Public NroAccesosLibres As Integer = 0
	Public NroAccesosTotales As Integer = 0
	Public NroAccesosActuales As Integer = 0
	Public ctrlforma As FrmRegistrarProgramas

#End Region

#Region "Eventos Básicos que se deben implementar"

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub FrmEstaciones_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		EnlazarDatos()
		HgiNavegar1.CmdNuevo.Visible = False
		HgiTextAccesosLibres.Text = NroAccesosLibres
	End Sub
	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		CMD = New Cl_EjecutarSQL()
		LECTOR = New BindingSource
		LECTOR.DataSource = CMD.SelectSqlDataSetOLEDB(Me.GetSql, "TB1").Tables("TB1")
		LECTOR.MoveFirst()

		'Enlazar cada campo al bildingSource
		HgiTextIdPrograma.DataBindings.Add(New Binding("Text", LECTOR, "IntIdPrograma", True))
		HgiTextEstId.DataBindings.Add(New Binding("Text", LECTOR, "IntIdLicencia", True))
		HgiTextNombre.DataBindings.Add(New Binding("Text", LECTOR, "StrNombre", True))
		HgiTextPIN.DataBindings.Add(New Binding("Text", LECTOR, "StrPIN", True))
		HgiTextNroAccesos.DataBindings.Add(New Binding("Text", LECTOR, "IntNroAccesos", True))
		HgiTextFechaRegistro.DataBindings.Add(New Binding("Text", LECTOR, "StrFechaRegistro", True))
		HgiTextSerialAct.DataBindings.Add(New Binding("Text", LECTOR, "StrCodigoActivacion", True))
		Try
			NroAccesosActuales = CInt(HgiTextNroAccesos.Text)
		Catch ex As Exception
			NroAccesosActuales = 0
		End Try

		'Filtro por defecto del buscar
		Cl_VariablesGlobales.CampoActual = "IntIdLicencia"

		'Asignar objetos al HgiNavegar
		HgiNavegar1.BaseDatos = 0
		HgiNavegar1.frm = Me
		HgiNavegar1.frm = Me
		HgiNavegar1.AsignarForma()
		Cl_FuncionesForms.CentrarForma(Me)

	End Sub

	Private Function GetSql() As String
		Dim ssql As String = ""
		ssql = "SELECT * FROM TblLicencias"
		ssql += " WHERE IntIdPrograma=" & intprograma
		SQL = ssql
		Return ssql
	End Function

	''' <summary>
	''' solo lectura los campos
	''' </summary>
	''' <param name="activar">true para si, false = no </param>
	''' <remarks></remarks>
	Public Sub ActivarCampos(ByVal activar As Boolean)
		Dim activar2 As Boolean
		If activar Then
			activar2 = False
		Else
			activar2 = True
		End If
		HgiTextNombre.Properties.ReadOnly = activar
		HgiTextNroAccesos.Properties.ReadOnly = activar
	End Sub

#End Region
	Public Sub Guardar()







		' Verificar que el nro de accesos no sobrepase los disponibles
		'If CInt(HgiTextNroAccesos.Text) <= NroAccesosActuales Then
		'    HgiNavegar1.Guardar()
		'    ctrlforma.EstacionesDisponibles()
		'    NroAccesosLibres = CInt(ctrlforma.HgiTextAccesosLibres.Text)
		'    HgiTextAccesosLibres.Text = NroAccesosLibres
		'    NroAccesosActuales = CInt(HgiTextNroAccesos.Text)
		'Else

		If CInt(HgiTextNroAccesos.Text) <= NroAccesosLibres + NroAccesosActuales Then
			Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()
			Dim datos_peticion As PeticionEstacion = New PeticionEstacion()
			Dim respuesta_peticion As InformacionEstacion = New InformacionEstacion()


			With Cl_VariablesGlobalesRegistro.DatosLicReg

				datos_peticion.CodigoAplicativo = .Aplicativo
				datos_peticion.CodigoEdicion = .Edicion
				datos_peticion.CodigoLicencia = .Licencia
				datos_peticion.IdentificacionEmpresa = .Identificacion
				datos_peticion.Nombre = HgiTextNombre.Text
				datos_peticion.NumeroAccesos = HgiTextNroAccesos.Text
				datos_peticion.PinEstacion = HgiTextPIN.Text

				'Valida si la máquina cuenta con conexión a internet, para ejecutar el proceso.
				If Cl_Funciones.ValidarConexionInternet() Then
					Try
						respuesta_peticion = clase_licenciamiento.EditarEstacion(datos_peticion, Cl_Funciones.ObtenerUrlPS(1, LibreriaGlobalHGInet.HgiNet.AmbientesUrl.HGInetLicencia.GetHashCode))
					Catch ex As Exception
						RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
						Cl_FuncionesForms.MensajeError(ex.Message)
					End Try
				Else
					respuesta_peticion.BloqueaProceso = False
				End If


				If respuesta_peticion.BloqueaProceso = True Then
					'	Valida si la notificación tiene contenido
					If respuesta_peticion.Notificacion IsNot Nothing Then
						Cl_FuncionesForms.MensajeError(respuesta_peticion.Notificacion.Mensaje)
						Exit Sub
					End If
				Else
					HgiNavegar1.Guardar()
					ctrlforma.EstacionesDisponibles()
					NroAccesosLibres = CInt(ctrlforma.HgiTextAccesosLibres.Text)
					HgiTextAccesosLibres.Text = NroAccesosLibres
					NroAccesosActuales = CInt(HgiTextNroAccesos.Text)
				End If
			End With
		Else
			Cl_FuncionesForms.MensajeCritico("El número de accesos sobrepasa los disponibles")
			HgiTextNroAccesos.Text = NroAccesosLibres
			HgiTextNroAccesos.Focus()
		End If
		'End If





	End Sub
	Public Sub Eliminar()

		Dim serial_estacion As String = HgiTextSerialAct.Text
		Dim pin_estacion As String = HgiTextPIN.Text


		'HgiNavegar1.Eliminar()


		If Cl_FuncionesForms.MensajeInterrogacion("Está seguro de eliminar el registro actual", False) = DialogResult.Yes Then



			Dim cmd_lic As New Cl_EjecutarSQL(2)
			SQL = "SELECT * FROM TblLicencias" & vbCrLf
			SQL += "WHERE StrCodigoActivacion='" & serial_estacion & "'" & vbCrLf

			Dim dt_TblLicencias As DataTable = cmd_lic.SelectSqlOLEDB(SQL)

			If dt_TblLicencias.Container Is Nothing Then

				Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()
				Dim datos_peticion As PeticionEstacion = New PeticionEstacion()
				Dim respuesta_peticion As RespuestaEliminar = New RespuestaEliminar()


				With Cl_VariablesGlobalesRegistro.DatosLicReg

					datos_peticion.CodigoAplicativo = .Aplicativo
					datos_peticion.CodigoEdicion = .Edicion
					datos_peticion.CodigoLicencia = .Licencia
					datos_peticion.IdentificacionEmpresa = .Identificacion
					datos_peticion.Nombre = HgiTextNombre.Text
					datos_peticion.NumeroAccesos = HgiTextNroAccesos.Text
					datos_peticion.PinEstacion = pin_estacion

				End With

				'Valida si la máquina cuenta con conexión a internet, para ejecutar el proceso.
				If Cl_Funciones.ValidarConexionInternet() Then
					Try
						respuesta_peticion = clase_licenciamiento.EliminarEstacion(datos_peticion, Cl_Funciones.ObtenerUrlPS(1, LibreriaGlobalHGInet.HgiNet.AmbientesUrl.HGInetLicencia.GetHashCode))
					Catch ex As Exception
						RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
						Cl_FuncionesForms.MensajeError(ex.Message)
					End Try
				Else
					respuesta_peticion.ProcesoExitoso = True
				End If

				If respuesta_peticion.ProcesoExitoso = False Then
					'	Valida si la notificación tiene contenido
					If respuesta_peticion.Notificacion IsNot Nothing Then
						Cl_FuncionesForms.MensajeError(respuesta_peticion.Notificacion.Mensaje)
						Exit Sub
					End If
				Else
					'LECTOR.RemoveCurrent()

					'SQL = "DELETE FROM TblLicencias" & vbCrLf
					'SQL += "WHERE StrPIN='" & pin_estacion & "'" & vbCrLf
					'cmd_lic.SelectSqlOLEDB(SQL)

					'HgiNavegar1.Guardar()

					HgiNavegar1.Lector.RemoveCurrent()
					HgiNavegar1.Guardar()
                    HgiNavegar1.Operacion = HgiNavegar.Accion.Consultar
                    HgiNavegar1.ActivarBotones()
				End If

			End If



			ctrlforma.EstacionesDisponibles()
			NroAccesosLibres = CInt(ctrlforma.HgiTextAccesosLibres.Text)
			HgiTextAccesosLibres.Text = NroAccesosLibres
			NroAccesosActuales = CInt(HgiTextNroAccesos.EditValue)

		End If


	End Sub
	Private Sub HgiTextBox9_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiTextIdPrograma.TextChanged
		Try
			NroAccesosActuales = CInt(HgiTextNroAccesos.EditValue)
		Catch ex As Exception

		End Try

	End Sub


	Private Sub CmdActualizar_Click(sender As Object, e As EventArgs) Handles CmdActualizar.Click
		'SerialEstaciones(TxtTextPIN.Text).ToString()
		'cmdAsistentes = New Cl_EjecutarSQL(1)
		Dim StrSql As String
		Dim Lector1 As New DataTable
		CMD = New Cl_EjecutarSQL()
		'Lector1.DataSource = CMD.SelectSqlDataSetOLEDB(Me.GetSql, "TB1").Tables("TB1")
		'Lector1.DataSource = CMD.SelectSqlDataSetOLEDB(Me.GetSql, "TB1").Tables("TB1")
		Lector1 = CMD.SelectSqlOLEDB(Me.GetSql)


		Dim Pin As String
		Dim Serial As String
		Dim Licencia As Integer

		Dim J As Integer
		J = 0

		For J = 0 To Lector1.Rows.Count - 1
			Licencia = Lector1.Rows(J)("IntIdLicencia")
			Pin = Lector1.Rows(J)("StrPin")
			With Cl_VariablesGlobalesRegistro.DatosLicReg
				Serial = Cl_Versiones.SerialEstacion(Pin, .Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos)
			End With
			Lector1.Rows(J)("StrCodigoActivacion") = Serial

			StrSql = "Update TblLicencias" & vbCrLf
			StrSql += "Set StrCodigoActivacion = '" & Serial & "'" & vbCrLf
			StrSql += ",StrFechaRegistro = '" & Date.Now & "'" & vbCrLf
			StrSql += "Where IntIdLicencia = " & Licencia & vbCrLf

			CMD.EjecutarSqlOldb(StrSql)






		Next J

		Dim Ptexto As String
		Ptexto = "Seriales Actualizados: " & J & vbCrLf


		MessageBox.Show(CType(Me, System.Windows.Forms.IWin32Window), Ptexto, "HGInet", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
		Me.Close()


	End Sub
End Class