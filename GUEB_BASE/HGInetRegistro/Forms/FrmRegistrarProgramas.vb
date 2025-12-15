Imports FworkHgi
Imports HgiLibrerias
Imports LibreriaGlobalHGInet.HgiNet.Controladores
Imports LibreriaGlobalHGInet.ObjetosComunes.Licenciamiento
Imports LibreriaGlobalHGInet.RegistroLog

Public Class FrmRegistrarProgramas

#Region "Variables Básicas"
	Public CMD, CMD2, CMD3 As Cl_EjecutarSQL

	''' <summary>
	''' Binding source
	''' </summary>
	''' <remarks></remarks>
	Public LECTOR, LECTOR2, LECTOR3 As BindingSource

	''' <summary>
	''' Tipo de campo del control activo
	''' </summary>
	''' <remarks></remarks>
	Dim TipoCampo As String

	''' <summary>
	''' Nombre del Informe 
	''' </summary>
	''' <remarks></remarks>

	Dim idprograma As String = ""
	Dim intprograma As Integer = 0

#End Region

#Region "Eventos Básicos que se deben implementar"


	''' <summary>
	''' Valida si el servidor y la base de datos son editable
	''' </summary>
	''' <param name="nuevo_registro"></param>
	Private Sub ValidarEdicionServidor(nuevo_registro As Boolean)

		Try
			'Valida si la máquina cuenta con conexión a internet, para ejecutar el proceso.
			If Cl_Funciones.ValidarConexionInternet(True) Then
				Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()
				Dim datos_peticion As PeticionServidor = New PeticionServidor()
				Dim respuesta_peticion As InformacionServidor = New InformacionServidor()

				datos_peticion.BaseDatos = CboBD.Text
				datos_peticion.CodigoCompania = TxtCompania.Text
				datos_peticion.CodigoLicencia = TxtCodLicencia.Text
				datos_peticion.IdentificacionEmpresa = TxtNit.Text
				datos_peticion.Servidor = CboServidor.Text
				datos_peticion.NuevoRegistro = nuevo_registro
				'se asignan los datos para la conexion para la conulsta ala base de datos sql
				Cl_FuncionesBD.DatosConexion(TxtCompania.Text, CboServidor.Text, CboBD.Text, HgiRadioAut.EditValue)

				Try
					respuesta_peticion = clase_licenciamiento.ValidarRegistroServidor(datos_peticion, Cl_Funciones.ObtenerUrlPS(1, LibreriaGlobalHGInet.HgiNet.AmbientesUrl.HGInetLicencia.GetHashCode))
				Catch ex As Exception
					RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
					Throw ex
				End Try

				If respuesta_peticion.NuevoRegistro Then
					Dim sql As String = ""
					Dim sql2 As String = ""
					Dim idc As String = ""
					Dim nreg As Integer
					sql += "Select StrIdCompania from Tblcompanias" & vbCrLf
					sql += "Where StrIdCompania ='" & TxtCompania.Text & "'"
					idc = CMD2.SelectSqlStringOLDB(sql)
					nreg = CMD2.SelectSqlOLDBInt(sql)
					If nreg = 0 Then
						sql = "Update Tblcompanias set" & vbCrLf
						sql += "StrIdCompania=" & TxtCompania.Text & vbCrLf
						sql += ",IntCodLicencia=" & TxtCodLicencia.Text & vbCrLf
						sql += ",StrNit='" & TxtNit.Text & "'" & vbCrLf
						sql += ",StrCompania='" & TxtNombre.Text & "'" & vbCrLf
						sql += ",StrDireccion='" & HgiTextDireccion.Text & "'" & vbCrLf
						sql += ",StrTelefono='" & HgiTextTelefono.Text & "'" & vbCrLf
						sql += ",StrServidor='" & CboServidor.Text & "'" & vbCrLf
						'sql += ",StrBaseDatos='" & CboBD.Text & "'" & vbCrLf
						sql += ",IntActiva=" & RgEstado.EditValue & vbCrLf
						sql += ",IntAutenticacion=" & HgiRadioAut.EditValue & vbCrLf
						'sql += ",StrUsr='" & TxtUsr.Text & "'" & vbCrLf
						'sql += ",StrPwd='" & TxtPwd.Text & "'" & vbCrLf
						sql += "Where StrIdCompania ='" & Cl_VariablesGlobalesRegistro.IdCompania & "'"
						CMD2.EjecutarSqlOldb(sql)
						'BtnActualizarCia.Enabled = False
					Else
						If idc = TxtCompania.Text Then

							sql = "Update Tblcompanias set" & vbCrLf
							sql += "StrIdCompania=" & TxtCompania.Text & vbCrLf
							sql += ",IntCodLicencia=" & TxtCodLicencia.Text & vbCrLf
							sql += ",StrNit='" & TxtNit.Text & "'" & vbCrLf
							sql += ",StrCompania='" & TxtNombre.Text & "'" & vbCrLf
							sql += ",StrDireccion='" & HgiTextDireccion.Text & "'" & vbCrLf
							sql += ",StrTelefono='" & HgiTextTelefono.Text & "'" & vbCrLf
							sql += ",StrServidor='" & CboServidor.Text & "'" & vbCrLf
							sql += ",StrBaseDatos='" & CboBD.Text & "'" & vbCrLf
							sql += ",IntActiva=" & RgEstado.EditValue & vbCrLf
							sql += ",IntAutenticacion=" & HgiRadioAut.EditValue & vbCrLf
							'sql += ",StrUsr='" & TxtUsr.Text & "'" & vbCrLf
							'sql += ",StrPwd='" & TxtPwd.Text & "'" & vbCrLf
							sql += "Where StrIdCompania ='" & Cl_VariablesGlobalesRegistro.IdCompania & "'"
							CMD2.EjecutarSqlOldb(sql)
							'BtnActualizarCia.Enabled = False
						Else
							Cl_FuncionesForms.MensajeCritico("El código de la compañia ya existe")
							TxtCompania.Focus()
						End If
					End If
				End If

				If respuesta_peticion.BloqueaProceso = True Then
					'	Valida si la notificación tiene contenido
					If respuesta_peticion.Notificacion IsNot Nothing Then
						Cl_FuncionesForms.MensajeError(respuesta_peticion.Notificacion.Mensaje)
					End If
				End If

				BtnActualizarCia.Enabled = respuesta_peticion.EstadoRegistro

			End If

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try

	End Sub

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub FrmRegistrarProgramas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Try



			EnlazarDatos()

			If Cl_FuncionesTexto.EstallenoCampo(CboServidor.Text) And Cl_FuncionesTexto.EstallenoCampo(CboBD.Text) Then
				'Consulta registro en bd y activa o inactiva el control según el estado, si no existe el registro lo genera.

				ValidarEdicionServidor(False)

			Else
				'habilita campo
				BtnActualizarCia.Enabled = True
			End If

			EnlazarDatos2()

			'BuscarServidores()
			EstacionesDisponibles()

			CboBD.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
			CboServidor.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
			Try
				LblBoard.Text = "Bo: " & Cl_Funciones.GetSerialBoard_V2
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)

			End Try
			Try
				LblRed.Text = "Tr: " & Cl_Funciones.GetSerialTarjRed
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)

			End Try
			Try
				LblBios.Text = "Bi" & Cl_Funciones.GetSerialBios
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try

			'Try
			'    LblTarjRed.Text = Cl_Funciones.GetSerialTarjRed

			'Catch ex As Exception
			'    Cl_Funciones.DesplegarError(ex)
			'End Try

			Try
				LblDisco.Text = "Ds: " & Cl_Funciones.GetSerialDisco
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
			Try
				LblProcesador.Text = "Pr: " & Cl_Funciones.GetSerialProcesador

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
			Try
				LblId.Text = Cl_Funciones.GetIdEquipo
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try

			If Cl_VariablesGlobales.ModoControlSerial = 2 Then
				TxtRutaBdModelo.Visible = True
				LblRutaModelo.Visible = True
				BtnRutaBdModelo.Visible = True
				LblProcesador.Visible = False
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' Enlaza datos de la compañia
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Try

			CMD2 = New Cl_EjecutarSQL()
			Dim SQL2 As String = ""
			SQL2 = "SELECT * FROM TblCompanias"
			SQL2 += " WHERE StrIdCompania='" & Cl_VariablesGlobalesRegistro.IdCompania & "'"
			Dim dt2 As DataTable
			dt2 = CMD2.SelectSqlOLEDB(SQL2)
			TxtCompania.Text = dt2.Rows(0)("StrIdCompania").ToString
			TxtCodLicencia.Text = dt2.Rows(0)("IntCodLicencia").ToString
			TxtNit.Text = dt2.Rows(0)("StrNit").ToString
			TxtNombre.Text = dt2.Rows(0)("StrCompania").ToString
			HgiTextDireccion.Text = dt2.Rows(0)("StrDireccion").ToString
			HgiTextTelefono.Text = dt2.Rows(0)("StrTelefono").ToString
			CboServidor.Text = dt2.Rows(0)("StrServidor").ToString
			CboBD.Text = dt2.Rows(0)("StrBaseDatos").ToString
			HgiRadioAut.EditValue = dt2.Rows(0)("IntAutenticacion")
			'TxtUsr.Text = dt2.Rows(0)("StrUsr")
			'TxtPwd.Text = dt2.Rows(0)("StrPwd")
			RgEstado.EditValue = dt2.Rows(0)("IntActiva")
			'BtnActualizarCia.Enabled = False
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Método general para cargar campos de programas
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos2()
		Try
			CMD = New Cl_EjecutarSQL()

			LECTOR = New BindingSource
			Dim SQL As String = ""
			SQL = "SELECT * FROM TblProgramas"
			SQL += " WHERE StrIdCompania='" & Cl_VariablesGlobalesRegistro.IdCompania & "'"

			LECTOR.DataSource = CMD.SelectSqlDataSetOLEDB(SQL, "TB1").Tables("TB1")
			LECTOR.MoveFirst()

			'Enlazar cada campo al bildingSource
			HgiTextIdCia.DataBindings.Add(New Binding("Text", LECTOR, "StrIdCompania", True))
			HgiTextIdPrograma.DataBindings.Add(New Binding("Text", LECTOR, "IntIdPrograma", True))
			TblAplicacion.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "IdAplicacion", True))
			TblEdicion.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "IdEdicion", True))
			TxtNroEstaciones.DataBindings.Add(New Binding("Text", LECTOR, "IntNroEstaciones", True))
			TxtNroAccesos.DataBindings.Add(New Binding("Text", LECTOR, "IntNroConexiones", True))
			TxtNroCias.DataBindings.Add(New Binding("Text", LECTOR, "IntNroCompanias", True))
			TxtNroEmpresas.DataBindings.Add(New Binding("Text", LECTOR, "IntNroEmpresas", True))
			TxtSerial1.DataBindings.Add(New Binding("Text", LECTOR, "StrSerialAplicacion", True))
			'TxtUsr.DataBindings.Add(New Binding("Text", LECTOR, "StrUsr", True))
			'TxtPwd.DataBindings.Add(New Binding("Text", LECTOR, "StrPwd", True))

			'Filtro por defecto del buscar
			Cl_VariablesGlobales.CampoActual = "StrIdCompania"

			'Asignar objetos al HgiNavegar
			HgiNavegar1.BaseDatos = 0
			HgiNavegar1.frm = Me
			HgiNavegar1.frm = Me
			HgiNavegar1.AsignarForma()
			Cl_FuncionesForms.CentrarForma(Me)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

#End Region

	Private Sub HgiTextCodigo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtCompania.TextChanged
		BtnActualizarCia.Enabled = True
	End Sub
	Private Sub HgiTextNit_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtNit.TextChanged
		BtnActualizarCia.Enabled = True
	End Sub
	Private Sub HgiTextNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		BtnActualizarCia.Enabled = True
	End Sub
	Private Sub HgiTextDireccion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		BtnActualizarCia.Enabled = True
	End Sub
	Private Sub HgiTextTelefono_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		BtnActualizarCia.Enabled = True
	End Sub
	Private Sub HgiTextServidor_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		BtnActualizarCia.Enabled = True
	End Sub
	Private Sub HgiTextNombreBD_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		BtnActualizarCia.Enabled = True
	End Sub
	Private Sub FrmRegistrarProgramas_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
		End
	End Sub

	''' <summary>
	''' actualizar compañía
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub BtnActualizarCia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnActualizarCia.Click
		ValidarEdicionServidor(True)
	End Sub

	''' <summary>
	''' Nuevo
	''' </summary>
	''' <remarks></remarks>
	Public Sub Nuevo()
		HgiNavegar1.Nuevo()
		HgiTextIdPrograma.Text = Cl_VariablesGlobalesRegistro.IdCompania
		TblAplicacion.TxtClave.Focus()
		TxtEstacionesLibres.Text = 0
		HgiTextAccesosLibres.Text = 0
		TxtNroCiasLibres1.Text = 0
		TxtNroEmpresasLibres.Text = 0
	End Sub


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

		TxtNroAccesos.Properties.ReadOnly = activar
		TxtNroEstaciones.Properties.ReadOnly = activar
		TxtNroCias.Properties.ReadOnly = activar
		TxtNroEmpresas.Properties.ReadOnly = activar
		TxtSerial1.Properties.ReadOnly = activar
		'Combos
		TblAplicacion.TxtClave.Enabled = activar2
		TblAplicacion.CboDatos.Enabled = activar2
		TblEdicion.TxtClave.Enabled = activar2
		TblEdicion.CboDatos.Enabled = activar2
	End Sub
	''' <summary>
	''' Guardar
	''' </summary>
	''' <remarks></remarks>

	Public Sub Guardar()
		'Validar que los campos obligatorios esten llenos
		If Cl_FuncionesTexto.EstallenoCampo(TblAplicacion.TxtClave.Text) Then


			Dim sql As String = ""
			Dim reg As String = ""
			Dim CMDC As New Cl_EjecutarSQL
			sql += "Select StrIdAplicacion from TblProgramas" & vbCrLf
			sql += "Where StrIdCompania ='" & TxtCompania.Text & "' and StrIdAplicacion='" & TblAplicacion.TxtClave.Text & "'"
			reg = CMDC.SelectSqlOLDBInt(sql)
			If reg = 0 Or reg = idprograma Or idprograma = "" Then
				If Cl_FuncionesTexto.EstallenoCampo(TxtNroEstaciones.Text) Then
					If Cl_FuncionesTexto.EstallenoCampo(TxtNroAccesos.Text) Then
						UnirSerial()
						If Cl_FuncionesTexto.EstallenoCampo(TxtSerial1.Text) Then
							'Verificar que el serial de activación sea correcto
							AsignarDatosLicencia()
							With Cl_VariablesGlobalesRegistro.DatosLicReg
								If Cl_Seguridad.SerialPrograma(.Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos) = TxtSerial1.Text Then
									HgiTextIdCia.Text = Cl_VariablesGlobalesRegistro.IdCompania
									HgiTextIdPrograma.Text = Cl_VariablesGlobalesRegistro.IdCompania & TblAplicacion.TxtClave.Text


									If HgiNavegar1.Guardar() Then
										UnificarDatosCia(HgiTextIdCia.Text)
									End If
									If Cl_FuncionesBD.CompaniasInstaladas(TxtCodLicencia.Text, .Aplicativo, .Edicion, TxtNit.Text) <= TxtNroCias.Text Then
										'HgiNavegar1.Guardar()
									Else
										Cl_FuncionesForms.MensajeCritico("Se estan Superando las compañias de la licencia de Uso")
									End If



									EstacionesDisponibles()
								Else
									Cl_FuncionesForms.MensajeCritico("El serial de activación es incorrecto comuníquese con nuestra empresa para ser confirmado")
									TxtSerial1.Focus()
								End If
							End With

						Else
							Cl_FuncionesForms.MensajeCritico("El campo serial de activación es obligatorio")
							TxtSerial1.Focus()
						End If
					Else
						Cl_FuncionesForms.MensajeCritico("El campo número de accesos es obligatorio")
						TxtNroAccesos.Focus()
					End If
				Else
					Cl_FuncionesForms.MensajeCritico("El campo número de estaciones es obligatorio")
					TxtNroEstaciones.Focus()
				End If
			Else
				Cl_FuncionesForms.MensajeCritico("Este programa ya esta registrado para esta empresa seleccione otro diferente")
				TblAplicacion.TxtClave.Focus()
			End If
		Else
			Cl_FuncionesForms.MensajeCritico("El campo programa es obligatorio")
			TblAplicacion.TxtClave.Focus()
		End If

	End Sub
	Private Sub UnificarDatosCia(PCompania As Integer)
		Dim StrSql As String
		StrSql = "Update TblProgramas" & vbCrLf
		StrSql += "Set StrSerialAplicacion = '" & TxtSerial1.Text & "'" & vbCrLf
		StrSql += ",IntNroCompanias = " & TxtNroCias.Text & vbCrLf
		StrSql += ",IntNroEmpresas = " & TxtNroEmpresas.Text & vbCrLf
		StrSql += ",IntNroEstaciones = " & TxtNroEstaciones.Text & vbCrLf
		StrSql += ",IntNroConexiones = " & TxtNroAccesos.Text & vbCrLf
		StrSql += "Where IdAplicacion = " & TblAplicacion.TxtClave.Text & vbCrLf
		StrSql += "And IdEdicion = " & TblEdicion.TxtClave.Text & vbCrLf
		If Cl_VariablesGlobales.ModoControlSerial = 2 Then
			StrSql += "And StrIdCompania = '" & TxtCompania.Text & "'" & vbCrLf
		End If
		Dim CMDC As New Cl_EjecutarSQL
		CMDC.SelectSqlOLEDB(StrSql)



	End Sub
	Public Function XValidarCompanias1(PCompanias As Integer) As Boolean
		Dim StrSql As String = ""

		Dim reg As String = ""
		Dim CMDC As New Cl_EjecutarSQL
		StrSql = "Select Count(StrIdCompania) " & vbCrLf
		StrSql += "from TblProgramas" & vbCrLf
		'StrSql += "Where StrIdCompania ='" & HgiTextCodigo.Text & "' and StrIdAplicacion='" & HgiCtPrograma.TxtClave.Text & "'"
		StrSql += "Where  IdAplicacion=" & TblAplicacion.TxtClave.Text & vbCrLf
		reg = CMDC.SelectSqlOLDBInt(StrSql)
		If reg >= PCompanias Then
			XValidarCompanias1 = False
			Cl_FuncionesForms.MensajeCritico("No pueden registrarse mas compañias")

		Else
			XValidarCompanias1 = True
		End If

	End Function
	Public Function xCompaniasInstaladas(PAplicacion) As Integer
		Dim StrSql As String = ""

		Dim reg As Integer
		Dim CMDC As New Cl_EjecutarSQL
		StrSql = "Select Count(StrIdCompania) " & vbCrLf
		StrSql += "from TblProgramas" & vbCrLf
		'StrSql += "Where StrIdCompania ='" & HgiTextCodigo.Text & "' and StrIdAplicacion='" & HgiCtPrograma.TxtClave.Text & "'"
		StrSql += "Where  IdAplicacion=" & PAplicacion & vbCrLf
		reg = CMDC.SelectSqlOLDBInt(StrSql)
		Return reg


	End Function

	Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
		Dim OFrmEstaciones As New FrmEstaciones
		AsignarDatosLicencia()
		OFrmEstaciones.intprograma = CInt(HgiTextIdPrograma.Text)
		OFrmEstaciones.NroAccesosLibres = CInt(HgiTextAccesosLibres.Text)
		OFrmEstaciones.NroAccesosTotales = CInt(TxtNroAccesos.Text)
		OFrmEstaciones.ctrlforma = Me
		OFrmEstaciones.ShowDialog()
	End Sub

	Private Sub BtnRegistrarE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRegistrarE.Click
		Try

			If CInt(TxtEstacionesLibres.Text) > 0 Then
				AsignarDatosLicencia()
				'If ConsultarSerialEstacion() Then


				'	Dim frmreg As New FrmRegistrarEstacion
				'	frmreg.nroaccesosdisp = CInt(HgiTextAccesosLibres.Text)
				'	frmreg.idprograma = CInt(HgiTextIdPrograma.Text)
				'	frmreg.ctrlforma = Me
				'	frmreg.ShowDialog()
				'Else
				'	Cl_FuncionesForms.MensajeCritico("Esta estación ya esta registrada para este programa")
				'End If

				With Cl_VariablesGlobalesRegistro.DatosLicReg
					'If Cl_Versiones.SerialEstacion(Pin, .Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos) Then


					Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()
					Dim datos_peticion As PeticionEstacion = New PeticionEstacion()
					Dim respuesta_peticion As InformacionEstacion = New InformacionEstacion()


					datos_peticion.CodigoAplicativo = .Aplicativo
					datos_peticion.CodigoEdicion = .Edicion
					datos_peticion.CodigoLicencia = .Licencia
					datos_peticion.IdentificacionEmpresa = .Identificacion
					'datos_peticion.Nombre = HgiTextNombre.Text
					'datos_peticion.NumeroAccesos = HgiTextNroAccesos.Text
					datos_peticion.PinEstacion = Cl_Versiones.PinEstacion(Cl_VariablesGlobalesRegistro.DatosLicReg.Aplicativo)
					datos_peticion.Version = My.Application.Info.Version.Major & My.Application.Info.Version.Minor & My.Application.Info.Version.Build & My.Application.Info.Version.Revision

					'Valida si la máquina cuenta con conexión a internet, para ejecutar el proceso.
					If Cl_Funciones.ValidarConexionInternet() Then
						Try
							respuesta_peticion = clase_licenciamiento.ValidarExistenciaEstacion(datos_peticion, Cl_Funciones.ObtenerUrlPS(1, LibreriaGlobalHGInet.HgiNet.AmbientesUrl.HGInetLicencia.GetHashCode))
						Catch ex As Exception
							RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
							Cl_FuncionesForms.MensajeError(ex.Message)
						End Try


						If respuesta_peticion.BloqueaProceso = True Then
							If respuesta_peticion.EstacionExistente = True Then
								'VALIDAR SI EXISTE EN EL DAT.
								Dim cmd_lic As New Cl_EjecutarSQL(2)

								Dim sql As String = "SELECT * FROM TblLicencias" & vbCrLf
								sql += "INNER JOIN TblProgramas  On TblProgramas.IntIdPrograma = TblLicencias.IntIdPrograma" & vbCrLf
								sql += "WHERE StrPIN='" & datos_peticion.PinEstacion & "'" & vbCrLf

								If Cl_VariablesGlobales.ModoControlSerial = 2 Then
									sql += "And tblprogramas.stridcompania='" & TxtCompania.Text & "'" & vbCrLf
								Else
									sql += "And tblprogramas.stridcompania='" & 1 & "'" & vbCrLf
								End If

								Dim dt_TblLicencias As DataTable = cmd_lic.SelectSqlOLEDB(sql)

								If dt_TblLicencias.Rows.Count <= 0 Then
									RegistroEstacionDat(respuesta_peticion, False)
								End If


							End If
							'	Valida si la notificación tiene contenido
							If respuesta_peticion.Notificacion IsNot Nothing Then
								Cl_FuncionesForms.MensajeCritico(respuesta_peticion.Notificacion.Mensaje)
								Exit Sub
							End If

						Else
							Dim frmreg As New FrmRegistrarEstacion
							frmreg.nroaccesosdisp = CInt(HgiTextAccesosLibres.Text)
							frmreg.idprograma = CInt(HgiTextIdPrograma.Text)
							frmreg.ctrlforma = Me
							frmreg.ShowDialog()
						End If
					Else
						If ConsultarSerialEstacion() Then


							Dim frmreg As New FrmRegistrarEstacion
							frmreg.nroaccesosdisp = CInt(HgiTextAccesosLibres.Text)
							frmreg.idprograma = CInt(HgiTextIdPrograma.Text)
							frmreg.ctrlforma = Me
							frmreg.ShowDialog()
						Else
							Cl_FuncionesForms.MensajeCritico("Esta estación ya esta registrada para este programa")
							Exit Sub
						End If
					End If







				End With

			Else
				Cl_FuncionesForms.MensajeCritico("No tiene estaciones disponibles para registrar, Ingrese a estaciones y acceos para liberarlas, o comuniquese con nuestra empresa para adquirirlas.")
			End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try

	End Sub


	Private Sub RegistroEstacionDat(respuesta_peticion As InformacionEstacion, alerta_registro As Boolean)
		With Cl_VariablesGlobalesRegistro.DatosLicReg

			If Cl_Versiones.SerialEstacion(respuesta_peticion.PinEstacion, .Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos) = respuesta_peticion.SerialActivacion Then
				Dim sql As String = ""
				Dim cmd As New Cl_EjecutarSQL
				sql += "Insert into TblLicencias" & vbCrLf

				sql += "(IntIdPrograma,StrNombre,StrPIN,IntNroAccesos,StrFechaRegistro,StrCodigoActivacion)" & vbCrLf
				sql += "values("
				sql += "'" & HgiTextIdPrograma.Text & "'," & vbCrLf
				sql += "'" & respuesta_peticion.Nombre & "'," & vbCrLf
				sql += "'" & respuesta_peticion.PinEstacion & "'," & vbCrLf
				sql += "'" & respuesta_peticion.NumeroAccesos & "'," & vbCrLf
				sql += "'" & respuesta_peticion.FechaRegistro & "'," & vbCrLf
				'sql += "'" & Date.Now & "'," & vbCrLf
				sql += "'" & respuesta_peticion.SerialActivacion & "')" & vbCrLf
				Dim rop As String = ""
				rop = cmd.EjecutarSqlOldb(sql)

			Else
				Cl_FuncionesForms.MensajeCritico("El serial de activación es incorrecto")
			End If
		End With
	End Sub


	''' <summary>
	''' Estaciones y conexiones disponibles
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstacionesDisponibles()
		Try

			CMD3 = New Cl_EjecutarSQL()
			Dim nestaciones As Integer = 0
			Dim nestacioneso As Integer = 0
			Dim nconexioneso As Integer = 0
			Dim ncompaniaso As Integer = 0


			If HgiTextIdPrograma.Text = "" Then
			Else
				Dim sql As String = ""
				Dim reg As String = ""
				Dim dt3 As DataTable
				sql = "SELECT TblLicencias.IntIdPrograma"
				sql += ",Sum(TblLicencias.IntNroAccesos) AS NroAccesos" & vbCrLf
				sql += ",Count(TblLicencias.IntIdPrograma) AS NroEstaciones" & vbCrLf

				If Cl_VariablesGlobales.ModoControlSerial = 2 Then

					sql += "FROM TblCompanias INNER JOIN (TblProgramas INNER JOIN TblLicencias ON TblProgramas.IntIdPrograma = TblLicencias.IntIdPrograma) ON TblCompanias.StrIdCompania = TblProgramas.StrIdCompania " & vbCrLf
					sql += " WHERE TblCompanias.StrNit='" & TxtNit.Text & "'" & vbCrLf
				Else
					sql += "FROM TblProgramas INNER JOIN TblLicencias On TblProgramas.IntIdPrograma = TblLicencias.IntIdPrograma" & vbCrLf
				End If
				sql += "GROUP BY TblLicencias.IntIdPrograma" & vbCrLf
				sql += "HAVING TblLicencias.IntIdPrograma=" & HgiTextIdPrograma.Text
				dt3 = CMD3.SelectSqlOLEDB(sql)
				If dt3.Rows.Count = 0 Then
					nestacioneso = 0
					nconexioneso = 0
				Else
					nestacioneso = dt3.Rows(0)(2).ToString
					nconexioneso = dt3.Rows(0)(1).ToString
				End If
				ncompaniaso = CInt(Cl_FuncionesBD.CompaniasInstaladas(TxtCodLicencia.Text, TblAplicacion.TxtClave.Text, TblEdicion.TxtClave.Text, TxtNit.Text))



				nestacioneso = CInt(TxtNroEstaciones.Text) - nestacioneso
				nconexioneso = CInt(TxtNroAccesos.Text) - nconexioneso
				ncompaniaso = CInt(TxtNroCias.Text) - ncompaniaso

				TxtEstacionesLibres.Text = nestacioneso
				HgiTextAccesosLibres.Text = nconexioneso
				TxtNroCiasLibres1.Text = ncompaniaso


				'Estado de as estaciones

				If nestacioneso > 0 Then
					TxtEstacionesLibres.BackColor = Color.Green
				Else
					TxtEstacionesLibres.BackColor = Color.Red
				End If

				If nconexioneso > 0 Then
					HgiTextAccesosLibres.BackColor = Color.Green
				Else
					HgiTextAccesosLibres.BackColor = Color.Red
				End If

				If ncompaniaso > 0 Then
					TxtNroCiasLibres1.BackColor = Color.Green
				Else
					TxtNroCiasLibres1.BackColor = Color.Red
				End If

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
		AsignarDatosLicencia()
		With Cl_VariablesGlobalesRegistro.DatosLicReg
			TxtSerial1.Text = Cl_Seguridad.SerialPrograma(.Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos)
		End With
		SepararSerial()



	End Sub

	''' <summary>
	''' Consultar board
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function ConsultarSerialEstacion() As Boolean
		Dim result As Boolean = False
		Dim sql As String = ""
		Dim Pin As String = ""
		Dim dt As DataTable
		Dim cmd As New Cl_EjecutarSQL
		Dim i As Integer = 0
		Dim n As Integer = 0
		sql += "Select StrPIN" & vbCrLf
		sql += "FROM TblLicencias" & vbCrLf
		sql += "WHERE TblLicencias.IntIdPrograma=" & CInt(HgiTextIdPrograma.Text)
		Try
			dt = cmd.SelectSqlOLEDB(sql)
			Pin = Cl_Versiones.PinEstacion(Cl_VariablesGlobalesRegistro.DatosLicReg.Aplicativo)
			n = dt.Rows.Count
			If n = 0 Then
				result = True
			Else
				For i = 0 To n - 1
					If dt.Rows(i)(0).ToString = Pin Then
						result = False
						Return result
					Else
						result = True
					End If
				Next
			End If
			Return result
		Catch ex As Exception
			Return False
		End Try
	End Function
	Private Sub HgiTextBox12_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
		EstacionesDisponibles()
	End Sub


	Private Sub BtneliminarCia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtneliminarCia.Click
		If Cl_FuncionesForms.MensajeInterrogacion("Desea eliminar la compañía?, recuerde que perderá todos los programas y estaciones registradas", False) = DialogResult.Yes Then
			Dim cmd As New Cl_EjecutarSQL
			Dim sql As String = ""
			sql += "Delete" & vbCrLf
			sql += "FROM TblCompanias" & vbCrLf
			sql += "WHERE StrIdCompania='" & Cl_VariablesGlobalesRegistro.IdCompania & "'"
			If cmd.EjecutarSqlOldb(sql) = "OK" Then
				Cl_FuncionesForms.MensajeSatisfactorio("La compañía ha sido eliminada satisfactoriamente")
				End
			Else
				Cl_FuncionesForms.MensajeError("Error al eliminar la compañia")
			End If
		End If
	End Sub

	Private Sub HgiTextSerial_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtSerial1.EditValueChanged
		EstacionesDisponibles()
		'SepararSerial()
	End Sub

	''' <summary>
	''' Une el serial para guardarlo completo
	''' </summary>
	''' <remarks></remarks>
	''' 
	Private Sub UnirSerial()
		TxtSerial1.Text = TxtSerie1.Text & TxtSerie2.Text & HgiTextSerie3.Text & HgiTextSerie4.Text & HgiTextSerie5.Text
	End Sub

	''' <summary>
	''' Separa el serial en las 5 partes
	''' </summary>
	''' <remarks></remarks>
	Private Sub SepararSerial()
		With TxtSerial1
			TxtSerie1.Text = Mid(.Text, 1, 5)
			TxtSerie2.Text = Mid(.Text, 6, 5)
			HgiTextSerie3.Text = Mid(.Text, 11, 5)
			HgiTextSerie4.Text = Mid(.Text, 16, 5)
			HgiTextSerie5.Text = Mid(.Text, 21, 5)
		End With

	End Sub

	Private Sub CboBD_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboBD.Enter
		If CboBD.Properties.Items.Count = 0 Then
			BuscarBasesDatos()

		End If
	End Sub

	Private Sub HgiComboBD_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		BtnActualizarCia.Enabled = True
	End Sub

	Private Sub BtnBuscarServidores_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBuscarServidores.Click
		BuscarServidores()

	End Sub

	Private Sub BuscarServidores()
		'Abrir conexion con el servidor y establecer parametros iniciales
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Recuperando Servidores SQL SERVER Disponibles"
		Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
		Cl_Versiones.IntanciasSQLServer(CboServidor)
		Cl_Funciones.PararBarraProgreso()
		CboServidor.Focus()
	End Sub

	Private Sub BuscarBasesDatos()
		If CboServidor.Text <> "" Then
			'Abrir conexion con el servidor y establecer parametros iniciales
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "Recuperando Bases de Datos"
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
			If CboServidor.Text <> "" Then
				Cl_Versiones.BasesDatosSQLServer(CboServidor.Text, HgiRadioAut.EditValue, TxtUsr.Text, TxtPwd.Text, Me.CboBD)
			End If
			'BtnActualizarCia.Enabled = True
			Cl_Funciones.PararBarraProgreso()
		End If
	End Sub

	Private Sub BtnBasesDatos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBasesDatos.Click
		BuscarBasesDatos()
	End Sub

	Private Sub CmdSerial_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSerial.Click
		AsignarDatosLicencia()
		With Cl_VariablesGlobalesRegistro.DatosLicReg
			TxtSerial1.Text = Cl_Seguridad.SerialPrograma(.Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos)
		End With

		'Cl_FuncionesForms.MensajeError(Cl_Funciones.GetSerialBoard)
		Dim wmi As Object = GetObject("WinMgmts:")
		' Get the "base boards" (mother boards).
		Dim serial_numbers As String = ""
		Dim mother_boards As Object =
			wmi.InstancesOf("Win32_BaseBoard")
		For Each board As Object In mother_boards
			serial_numbers &= ", " & board.SerialNumber
		Next board
		If serial_numbers.Length > 0 Then
			serial_numbers = serial_numbers.Substring(2)
		End If
		'Cl_FuncionesForms.MensajeError(serial_numbers)
	End Sub

	Private Sub HgiRadioAut_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiRadioAut.SelectedIndexChanged
		'BtnActualizarCia.Enabled = True
		HgrUsr.Visible = False
		If HgiRadioAut.EditValue = 1 Then

			'HgrUsr1.Visible = True

		End If
	End Sub

	Private Sub HgiComboServidor_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboServidor.Enter
		If CboServidor.Properties.Items.Count = 0 Then
			BuscarServidores()
		End If
	End Sub

	Private Sub HgiComboServidor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboServidor.SelectedIndexChanged
		'BuscarBasesDatos()
	End Sub


	Private Sub HgiComboServidor_TeclaEnter(ByVal Sender As Object) Handles CboServidor.TeclaEnter
		BuscarBasesDatos()
	End Sub

	Private Sub TxtUsuario_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtUsr.EditValueChanged, TxtPwd.EditValueChanged, TxtUsr.EditValueChanged
		BtnActualizarCia.Enabled = True
	End Sub
	''' <summary>
	''' Crea la base de datos en la nueva compañia
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>

	Private Sub BtnCrearBD_Click(sender As Object, e As EventArgs) Handles BtnCrearBD.Click
		Dim StrRutaDatos As String
		Dim StrRutaActualizacion As String
		Dim Archivo As String
		Dim versionEjecutables As String
		Dim versionBD As String

		Cl_VariablesGlobales.ModoAut = HgiRadioAut.SelectedIndex
		Cl_VariablesGlobales.ModoAutModelo = HgiRadioAut.SelectedIndex
		'se valida que la base de datos no exista
		If Cl_FuncionesBD.ValidaBases(CboServidor.Text, "ModeloNet", CboServidor.Text, CboBD.Text, "", "", "", "", "") = False Then
			StrRutaActualizacion = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 5)
			StrRutaDatos = Cl_FuncionesArchivos.GetCarpetaArchivo(StrRutaActualizacion) & "\Datos"

			If Cl_VariablesGlobales.ModoControlSerial = 2 Then
				Archivo = TxtRutaBdModelo.Text

				If Archivo = String.Empty Then
					TxtRutaBdModelo.Text = StrRutaDatos & "\ModeloNet.Bak"
					Archivo = StrRutaDatos & "\ModeloNet.Bak"
				End If
			Else
				Archivo = StrRutaDatos & "\ModeloNet.Bak"
			End If

			If Cl_FuncionesBD.Restaurar(CboBD.Text, Archivo, StrRutaDatos, True, True, 2) Then
				Cl_FuncionesBD.CrearBdAuditoria(CboBD.Text)
				Cl_FuncionesBD.SetRegistroCampoString("StrNit", TxtNit.Text)

				'se captura la version de los ejecutables y de la base de datos
				versionEjecutables = Cl_Funciones.VersionApl(My.Application.Info, 3)
				versionBD = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", False)

				Cl_FuncionesBD.SetRegistroCampoString("IntVersionBd", "2023117")

				'If versionEjecutables <> versionBD Then
				'    Cl_FuncionesForms.MensajeCritico("La versión de los ejecutables es diferente a la base de datos, Favor realizar el proceso de actualización antes de ingresar a la compañía")
				''Else
				''    Cl_FuncionesBD.SetRegistroCampoString("IntVersionBd", Cl_Funciones.VersionApl(My.Application.Info, 0))

				'End If


			Else
				Cl_FuncionesForms.MensajeCritico("La Base de Datos " & CboBD.Text & " No se pudo crear, pongase en contacto con nuestro servicio de Soporte.")
			End If
		Else
			Cl_FuncionesForms.MensajeInforma("La Base de Datos " & CboBD.Text & " Ya existe.")
		End If

	End Sub


	Private Sub TblEdicion_TeclaEnter(Sender As Object) Handles TblEdicion.TeclaEnter
		Try

			'Valida si la máquina cuenta con conexión a internet, para ejecutar el proceso.
			If Cl_Funciones.ValidarConexionInternet(True) Then
				Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()
				Dim peticion_consulta As PeticionLicencia = New PeticionLicencia()
				Dim respuesta_peticion As InformacionLicencia = New InformacionLicencia()

				peticion_consulta.CodigoAplicativo = TblAplicacion.TxtClave.Text
				peticion_consulta.CodigoLicencia = TxtCodLicencia.Text
				peticion_consulta.IdentificacionEmpresa = TxtNit.Text
				peticion_consulta.CodigoEdicion = TblEdicion.TxtClave.Text

				Try
					respuesta_peticion = clase_licenciamiento.ObtenerInformacionLicencia(peticion_consulta, Cl_Funciones.ObtenerUrlPS(1, LibreriaGlobalHGInet.HgiNet.AmbientesUrl.HGInetLicencia.GetHashCode))
				Catch ex As Exception
					RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
					Throw ex
				End Try

				If respuesta_peticion.BloqueaProceso = True Then
					'	Valida si la notificación tiene contenido
					If respuesta_peticion.Notificacion IsNot Nothing Then
						Cl_FuncionesForms.MensajeError(respuesta_peticion.Notificacion.Mensaje)
					End If

				End If

				TxtNroEstaciones.Text = respuesta_peticion.NumeroEstaciones
				TxtNroAccesos.Text = respuesta_peticion.NumeroAccesos
				TxtNroCias.Text = respuesta_peticion.NumeroCompanias
				TxtNroEmpresas.Text = respuesta_peticion.NumeroEmpresas
				TxtSerial1.Text = respuesta_peticion.SerialActivacion
				SepararSerial()
			End If

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try
	End Sub

	Private Sub CboBD_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CboBD.SelectedIndexChanged
		ValidarEdicionServidor(False)
	End Sub

	Private Sub BtnRutaBdModelo_Click(sender As Object, e As EventArgs) Handles BtnRutaBdModelo.Click
		Try
			Dim openFileDialog1 As OpenFileDialog = Me.OpenFileDialog1
			openFileDialog1.DefaultExt = "*.bak"
			openFileDialog1.Multiselect = False
			openFileDialog1.FileName = ""
			openFileDialog1.Filter = "Ruta Base de datos modelo (*.bak)|*.bak"
			If openFileDialog1.ShowDialog() <> DialogResult.OK Then Return
			TxtRutaBdModelo.Text = openFileDialog1.FileNames(0)
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub

	Private Sub AsignarDatosLicencia()
		With Cl_VariablesGlobalesRegistro.DatosLicReg
			.Licencia = TxtCodLicencia.Text
			.Identificacion = TxtNit.Text
			.Aplicativo = TblAplicacion.TxtClave.Text
			.Edicion = TblEdicion.TxtClave.Text
			.Companias = TxtNroCias.Text
			.Empresas = TxtNroEmpresas.Text
			.Estaciones = TxtNroEstaciones.Text
			.Accesos = TxtNroAccesos.Text
		End With


	End Sub

	Private Sub RgEstado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RgEstado.SelectedIndexChanged
		BtnActualizarCia.Enabled = True
	End Sub

	Private Sub CmdContrasena_Click(sender As Object, e As EventArgs) Handles CmdContrasena.Click
		UnirSerial()

		AsignarDatosLicencia()
		With Cl_VariablesGlobalesRegistro.DatosLicReg
			If Cl_Seguridad.SerialPrograma(.Licencia, .Identificacion, .Aplicativo, .Edicion, .Companias, .Empresas, .Estaciones, .Accesos) = TxtSerial1.Text Then
				If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de establecer la contraseña para el usuario admin?", False) = DialogResult.No Then
					Exit Sub
				End If
				Cl_FuncionesBD.DatosConexion(TxtCompania.Text, CboServidor.Text, CboBD.Text, HgiRadioAut.EditValue)



				Cl_FuncionesBD.SetUsuarioCampoString("admin", "StrClave", Cl_Seguridad.Encripta("admin"))
				Cl_FuncionesBD.SetUsuarioCampoString("admin", "IntEstadoUsuario", 1)
				Cl_FuncionesForms.MensajeSatisfactorio("Contraseña Reasignada")


			Else
				Cl_FuncionesForms.MensajeCritico("El serial de activación es incorrecto comuníquese con nuestra empresa para ser confirmado")
				TxtSerial1.Focus()
			End If
		End With
	End Sub

	Private Sub CmdInicia_Click(sender As Object, e As EventArgs) Handles CmdInicia.Click

		If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de Generar la activación para la Empresa 1?", False) = DialogResult.No Then
			Exit Sub
		End If
		Cl_FuncionesBD.DatosConexion(TxtCompania.Text, CboServidor.Text, CboBD.Text, HgiRadioAut.EditValue)
		Cl_FuncionesBD.SetEmpresaAplicacion(Int(TblAplicacion.TxtClave.Text))

		Cl_FuncionesBD.SetUsuarioCampoString("admin", "IntEmpresaAd", "1")

		Cl_FuncionesForms.MensajeSatisfactorio("Empresa 1 Activada")
	End Sub
End Class