'Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports System.Array
Imports System.IO
'Imports HGInetRelojBiometrico.ZKtime_5
'Imports HGInetRelojBiometrico.Clases
Imports HGInetBiometria
Imports HGIBiometricoF500
Imports DevExpress.XtraGrid.Views.Base

Public Class FrmNTiempo
	Inherits DevExpress.XtraEditors.XtraForm
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Private CtrlForma As Ctrl_FrmNTiempo
	Public Funciones As New Cl_Funciones(Me)
	Dim Campo As String = ""
	Dim PTurno As Integer = 0
	Dim PHoraI As String = ""
	Dim PHoraF As String = ""
	Public quincena As Integer
	Public FilaActual As Integer
	Public FilaAnterior As Integer

	'Dim Marcaciones1 As New ListBox
	'Dim Dispositivo As New HGInetBiometria(Modelo.X628C)
	Dim Dispositivo As New HGInetBiometria.ZKBiometrico
	Dim Ip As String = "192.168.0.26"
	Dim Modelo As Integer = 0
	Dim Puerto As Integer = 0
	Dim Clave As Integer = 0
	Dim Marcaciones As List(Of InformacionBiometrico) = New List(Of InformacionBiometrico)

	Public Sub New()
		InitializeComponent()
		CtrlForma = New Ctrl_FrmNTiempo(Me)
	End Sub


	Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		Me.DgrDetalleTiempo1.SoloLectura = False
		Me.DgrDetalleTurnos.SoloLectura = False
		quincena = Cl_FuncionesFecha.DiasEntreFechas(Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal, 1)
		MostrarDatos()


	End Sub
	Private Sub CmdIngresar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdIngresar.Click
		CtrlForma.Registrar(TblEmpleadoTurno.TxtClave.Text, 0)
	End Sub

	Private Sub CmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSalir.Click
		CtrlForma.Registrar(TblEmpleadoTurno.TxtClave.Text, 1)
	End Sub
	Private Sub TblEmpleado_TeclaEnter(ByVal Sender As Object) Handles TblEmpleadoTurno.TeclaEnter, TblCCosto.TeclaEnter
		MostrarDatos()

	End Sub



	Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
		CtrlForma.GuardarTiempo()
	End Sub


	Private Sub DgrDetalleTiempo_Guardar(ByVal sender As Object) Handles DgrDetalleTiempo1.Guardar
		CtrlForma.GuardarTiempo()
	End Sub
	Private Sub DgrDetalleTurno_Guardar(ByVal sender As Object) Handles DgrDetalleTurnos.Guardar
		CtrlForma.GuardarTurno()
	End Sub
	Private Sub DgrDetalleTurnoPeriodo_Guardar(ByVal sender As Object) Handles DgrDetalleTurnoPeriodo.Guardar
		CtrlForma.GuardarTurnoPeriodo()
	End Sub

	Private Sub CmdImportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImportar.Click
		Importar()

		CtrlForma.LeerDetalleTiempo()
	End Sub

	Private Sub Importar()
		Dim SDelimitador As Char = CChar(",")
		Dim AEncabezado() As String = {"Empleado", "FechaI", "FechaF"}
		Dim PosEmpleado As Integer = 0
		Dim PosFechaI As Integer = 0
		Dim PosFechaF As Integer = 0
		Dim Empleado As String
		Dim FechaI As Date
		Dim FechaF As Date
		Dim Archivo As String
		Dim Msg As String
		Dim Strsql As String
		Archivo = HgiArchivo1.TxtArchivo.Text

		Dim NroRegLeidos As Integer = 0 'Nro de registros del archivo
		Dim NroRegIngresados As Integer = 0 'Nro de registros ingresados
		Dim NroRegActualizados As Integer = 0 ' Nro de registros actualizados
		Dim NroRegNovalidos As Integer = 0 ' Nro de registros actualizados
		Dim NroRegIgnorados As Integer = 0 ' Nro de registros Ignorados
		Strsql = "Delete from tblinconsistencias" & vbCrLf
		Strsql += "Where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)




		Cl_Funciones.IniciarBarrarProgreso("Importando Tiempo Laborado", True, False)



		Try
			If File.Exists(Archivo) = False Then
				MsgBox("No se encontró el archivo: " & Archivo)
				Exit Sub
			End If
			For i As Integer = 0 To UBound(AEncabezado)
				Campo = AEncabezado(i)
				Select Case Campo
					Case "Empleado"
						PosEmpleado = i
					Case "FechaI"
						PosFechaI = i
					Case "FechaF"
						PosFechaF = i

				End Select

			Next

			Dim sr As New StreamReader(Archivo)
			Dim aDatos() As String ' vector para el cvs   

			Do While (sr.Peek >= 0)
				NroRegLeidos += 1
				aDatos = sr.ReadLine.Split(SDelimitador)
				Empleado = aDatos(PosEmpleado)
				FechaI = CDate(aDatos(PosFechaI))
				FechaF = CDate(aDatos(PosFechaF))
				'DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 1)

				If GrabaTiempo(Empleado, FechaI, FechaF) = True Then
					NroRegIngresados += 1
				Else
					NroRegIgnorados += 1
				End If



			Loop
			sr.Close() ' cierra el streamReader   
			Cl_Funciones.PararBarraProgreso()
			Msg = "Registros Leidos " & NroRegLeidos & vbCrLf
			Msg += "Registros Ingresados " & NroRegIngresados & vbCrLf
			Msg += "Registros Ignorados " & NroRegIgnorados & vbCrLf
			Cl_FuncionesForms.MensajeSatisfactorio(Msg)


			Strsql = "Select * from tblinconsistencias" & vbCrLf
			Strsql = "Select StrCampo1 as Empleado" & vbCrLf
			Strsql += ",StrCampo2 as Tiempo" & vbCrLf
			Strsql += ",StrMensaje as Inconsistencia" & vbCrLf
			Strsql += "from tblinconsistencias" & vbCrLf
			Strsql += "where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'"


			Msg = "Se detectaron inconsistencias al importar el Archivo" & vbCrLf
			Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg) = False Then
			End If


		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			MsgBox("Formato no Compatible")
		End Try
	End Sub
	Private Sub Importarx200()
		Dim PosEmpleado As Integer = 1
		Dim PosFecha As Integer = 57
		Dim PosHoraI As Integer = 68
		Dim PosHoraF As Integer = 80
		Dim Empleado As String
		Dim Campo As String
		Dim Fecha As Date
		Dim FechaI As Date
		Dim FechaF As Date
		Dim Archivo As String
		Dim Msg As String
		Dim Strsql As String
		Archivo = HgiArchivo1.TxtArchivo.Text

		Dim NroRegLeidos As Integer = 0 'Nro de registros del archivo
		Dim NroRegIngresados As Integer = 0 'Nro de registros ingresados
		Dim NroRegActualizados As Integer = 0 ' Nro de registros actualizados
		Dim NroRegNovalidos As Integer = 0 ' Nro de registros actualizados
		Dim NroRegIgnorados As Integer = 0 ' Nro de registros Ignorados
		Strsql = "Delete from tblinconsistencias" & vbCrLf
		Strsql += "Where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)




		Cl_Funciones.IniciarBarrarProgreso("Importando Tiempo Laborado", True, False)



		Try
			If File.Exists(Archivo) = False Then
				MsgBox("No se encontró el archivo: " & Archivo)
				Exit Sub
			End If
			'For i As Integer = 0 To UBound(AEncabezado)
			'    Campo = AEncabezado(i)
			'    Select Case Campo
			'        Case "Empleado"
			'            PosEmpleado = i
			'        Case "FechaI"
			'            PosFechaI = i
			'        Case "FechaF"
			'            PosFechaF = i

			'    End Select

			'Next

			Dim sr As New StreamReader(Archivo)
			Dim linea As String
			linea = sr.ReadLine()
			linea = sr.ReadLine()
			Do While (sr.Peek >= 0)
				NroRegLeidos += 1
				linea = sr.ReadLine()

				Empleado = Mid(linea, PosEmpleado, InStr(PosEmpleado, linea, " ") - 1)
				Fecha = Mid(linea, PosFecha, 10)
				Campo = Mid(linea, PosHoraI, 10)
				FechaI = Fecha & " " & Campo
				Campo = Mid(linea, PosHoraF, 10)
				FechaF = Fecha & " " & Campo

				'DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 1)

				If GrabaTiempo(Empleado, FechaI, FechaF) = True Then
					NroRegIngresados += 1
				Else
					NroRegIgnorados += 1
				End If



			Loop
			sr.Close() ' cierra el streamReader   
			Cl_Funciones.PararBarraProgreso()
			Msg = "Registros Leidos " & NroRegLeidos & vbCrLf
			Msg += "Registros Ingresados " & NroRegIngresados & vbCrLf
			Msg += "Registros Ignorados " & NroRegIgnorados & vbCrLf
			Cl_FuncionesForms.MensajeSatisfactorio(Msg)


			Strsql = "Select * from tblinconsistencias" & vbCrLf
			Strsql = "Select StrCampo1 as Empleado" & vbCrLf
			Strsql += ",StrCampo2 as Tiempo" & vbCrLf
			Strsql += ",StrMensaje as Inconsistencia" & vbCrLf
			Strsql += "from tblinconsistencias" & vbCrLf
			Strsql += "where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'"


			Msg = "Se detectaron inconsistencias al importar el Archivo" & vbCrLf
			Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg) = False Then
			End If


		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			MsgBox("Formato no Compatible")
		End Try
	End Sub
	Private Function GrabaTiempo(ByVal PEmpleado As String, ByVal PHoraI As Date, ByVal PHoraF As Date) As Boolean
		Dim Strsql As String
		Dim Mensaje As String
		' Dim StrMsg As String
		Strsql = "INSERT INTO TblTiempoLaborado(IntAno,IntPeriodo,StrEmpleado,DatHoraI,DatHoraF)" & vbCrLf
		Strsql += " Values(" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Strsql += ",'" & PEmpleado & "'" & vbCrLf
		Strsql += ",'" & PHoraI & "'" & vbCrLf
		Strsql += ",'" & PHoraF & "'" & vbCrLf
		Strsql += ")" & vbCrLf
		Mensaje = Cl_Funciones.EjecutaInstruccion(Strsql, 0)

		If Mensaje <> "OK" Then
			Mensaje = Cl_FuncionesTexto.ReemplazaCaracter(Mensaje, "'", "")
			GrabaTiempo = False
			Strsql = "Insert Into TblInconsistencias(StrUsuario,StrMensaje,StrCampo1,StrCampo2)" & vbCrLf
			Strsql += "select '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			Strsql += ",'" & Mensaje & "'" & vbCrLf
			Strsql += ",'" & PEmpleado & "'" & vbCrLf
			Strsql += ",'" & PHoraI & "-" & PHoraF & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			'StrMsg = Mensaje & vbCrLf
			'StrMsg += "Empleado:    " & PEmpleado & "  " & Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrNombre") & vbCrLf
			'StrMsg += "Tiempo:      " & PHoraI & " - " & PHoraF & vbCrLf
			'Cl_FuncionesForms.MensajeCritico( Strmsg)
		Else
			GrabaTiempo = True
		End If
	End Function

	Private Sub CmdResumir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdResumir.Click
		Try

			Cl_Funciones.IniciarBarrarProgreso("Generando Novedades a partir del Tiempo Laborado", True, False)
			CtrlForma.Resumir(TblEmpleadoTurno)
			If Cl_FuncionesBD.GetEmpresaCampoByte("IntNovedadesPeriodo") = 1 Then
				If Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 0 Then
					CtrlForma.DistribuirHorasDia(0, TblEmpleadoTurno)
				Else
					CtrlForma.DistribuirHorasRecargo(TblEmpleadoTurno)
				End If

				CtrlForma.DistribuirhorasPeriodoEmpleado(False)
				Call CtrlForma.CreaNovedades(1, 1, TblEmpleadoTurno)
			Else
				CtrlForma.DistribuirHorasDia(1, TblEmpleadoTurno)
				If Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 0 Then
					Call CtrlForma.CreaNovedades(0, 1, TblEmpleadoTurno)
				Else
					Call CtrlForma.CreaNovedades(0, 0, TblEmpleadoTurno)
				End If


			End If
			Cl_Funciones.PararBarraProgreso()
			'Cl_Funciones.IniciarBarrarProgreso("Generando Novedades a partir del Tiempo Laborado", True, False)
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)

		End Try
	End Sub
	Private Sub DgrDetalle_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalleTiempo1.ValidatingEditor
		Dim Respuesta As Byte = 0
		Dim PStrValor As String
		Dim Campo As String
		Dim PintColumna As Integer
		Dim Mensaje As String = ""

		Try
			Respuesta = 0
			PStrValor = e.Value
			If PStrValor Is Nothing Then
				Exit Sub
			End If
			PintColumna = DgrDetalleTiempo1.GridView1.FocusedColumn.AbsoluteIndex
			Campo = LCase(DgrDetalleTiempo1.GridView1.Columns(PintColumna).FieldName)

			Select Case LCase(Campo)

				Case "horai"
					If CDate(PStrValor) < Cl_VariablesGlobales.FechaInicial Then
						Respuesta = 2
						Mensaje = " Fecha invalida"
					End If
					If CDate(PStrValor) > Cl_VariablesGlobales.FechaFinal & " 23:59" Then
						Respuesta = 2
						Mensaje = " Fecha invalida"
					End If

			End Select

			If Respuesta = 1 Then
				With DgrDetalleTiempo1.GridView1
					.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
				End With
			End If
			If Respuesta = 2 Then
				e.ErrorText = Mensaje
				e.Valid = False
			End If

			DgrDetalleTiempo1.ActualizoColumna = True
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub


	Private Sub CmdImpx200_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImpx200.Click
		Importarx200()
		CtrlForma.LeerDetalleTiempo()
	End Sub


	Private Sub DgrDetalleTurnos_ValidatingEditor(sender As Object, e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalleTurnos.ValidatingEditor
		Dim Respuesta As Byte = 0
		Dim PStrValor As String
		Dim Campo As String
		Dim PintColumna As Integer
		Dim Mensaje As String = ""

		Try
			Respuesta = 0
			PStrValor = e.Value
			If PStrValor Is Nothing Then
				Exit Sub
			End If
			PintColumna = DgrDetalleTurnos.GridView1.FocusedColumn.AbsoluteIndex
			Campo = LCase(DgrDetalleTurnos.GridView1.Columns(PintColumna).FieldName)

			Select Case LCase(Campo)
				Case "fecha"
					If CDate(PStrValor) < Cl_VariablesGlobales.FechaInicial Then
						Respuesta = 2
						Mensaje = " Fecha invalida"
					End If
					If CDate(PStrValor) > Cl_VariablesGlobales.FechaFinal Then
						Respuesta = 2
						Mensaje = " Fecha invalida"
					End If
			End Select

			If Respuesta = 1 Then
				With DgrDetalleTurnos.GridView1
					.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
				End With
			End If
			If Respuesta = 2 Then
				e.ErrorText = Mensaje
				e.Valid = False
			End If

			DgrDetalleTurnos.ActualizoColumna = True
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub TblEmpleadoTurno_TeclaEnter(Sender As Object)
		CtrlForma.LeerDetalleTurnos()
	End Sub

	Private Sub CmdResumirTurnos_Click(sender As Object, e As EventArgs) Handles CmdResumirTurnos.Click
		ResumirTurnos()
	End Sub
	Private Sub ResumirTurnos()
		Try
			Cl_Funciones.IniciarBarrarProgreso("Generando Novedades a partir del Turno Laborado", True, False)
			CtrlForma.ResumirTurno(TblEmpleadoTurno)
			If Cl_FuncionesBD.GetEmpresaCampoByte("IntNovedadesPeriodo") = 1 Then
				If Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 0 Then
					CtrlForma.DistribuirHorasDia(0, TblEmpleadoTurno)
				Else
					CtrlForma.DistribuirHorasRecargo(TblEmpleadoTurno)
				End If
				CtrlForma.DistribuirhorasPeriodoEmpleado(True)
				Call CtrlForma.CreaNovedades(1, 1, TblEmpleadoTurno)
			Else
				CtrlForma.DistribuirHorasDia(1, TblEmpleadoTurno)
				If Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 0 Then
					Call CtrlForma.CreaNovedades(0, 1, TblEmpleadoTurno)
				Else
					Call CtrlForma.CreaNovedades(0, 0, TblEmpleadoTurno)
				End If
			End If
			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
		End Try
	End Sub


	Private Sub CmdResumirTurnoPeriodo_Click(sender As Object, e As EventArgs) Handles CmdResumirTurnoPeriodo.Click
		ResumirTurnoPeriodo()
		ResumirTurnos()
	End Sub
	Private Sub ResumirTurnoPeriodo()
		Try

			Cl_Funciones.IniciarBarrarProgreso("Generando Turnos Por Fecha", True, False)
			CtrlForma.ResumirTurnoPeriodo(TblEmpleadoTurno)

			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
		End Try
	End Sub



	Private Sub CmdCargarEmpleadosTurnoPeriodo_Click(sender As Object, e As EventArgs) Handles CmdCargarEmpleadosTurnoPeriodo.Click
		Try

			Cl_Funciones.IniciarBarrarProgreso("Generando Turnos Por Fecha", True, False)
			CtrlForma.CargarEmpleadosTurnoPeriodo(TblCCosto, TblPuesto)

			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
		End Try
	End Sub
	Private Sub Conectar()
		'Dim Puerto As Integer = 4370
		'Dim Conecto As Boolean = False
		Modelo = Cl_FuncionesBD.GetDispositivosCampoInteger(TblDispositivo.CboDatos.EditValue, "IntModelo")
		Ip = Cl_FuncionesBD.GetDispositivoCampoString(CStr(TblDispositivo.CboDatos.EditValue), "StrIp")
		Puerto = Cl_FuncionesBD.GetDispositivosCampoInteger(TblDispositivo.CboDatos.EditValue, "IntPuerto")
		Clave = Cl_FuncionesBD.GetDispositivosCampoInteger(TblDispositivo.CboDatos.EditValue, "IntContrasena")

		If Modelo <> 2 Then
			If CmdConectar.Text = "Desconectar" Then
				Cl_Funciones.IniciarBarrarProgreso("Desconectando Dispositivo " & Ip, True, False)
				Try

					Dispositivo.DispositivoDesconectar()
					CmdConectar.Text = "Conectar"
					Cl_Funciones.PararBarraProgreso()
				Catch ex As Exception
					Cl_Funciones.PararBarraProgreso()
					Cl_FuncionesForms.MensajeCritico(ex.Message)
				End Try
			Else

				Cl_Funciones.IniciarBarrarProgreso("Conectando Dispositivo " & Ip, True, False)
				Try
					If Dispositivo.DispositivoConectar(Ip, 3, False) Then
						CmdConectar.Text = "Desconectar"
					Else
						Cl_Funciones.PararBarraProgreso()
						MessageBox.Show(Dispositivo.ERROR)
						Dispositivo.DispositivoDesconectar()
					End If
					Cl_Funciones.PararBarraProgreso()
				Catch ex As Exception
					Cl_FuncionesForms.MensajeCritico(ex.Message)
					Cl_Funciones.PararBarraProgreso()
				End Try
			End If
		Else
			If CmdConectar.Text = "Desconectar" Then
				Cl_Funciones.IniciarBarrarProgreso("Desconectando Dispositivo " & Ip, True, False)
				Try

					HGIBiometricoF500.SBXPCDLL.Disconnect(TblDispositivo.TxtClave.Text)
					CmdConectar.Text = "Conectar"
					Cl_Funciones.PararBarraProgreso()
				Catch ex As Exception
					Cl_Funciones.PararBarraProgreso()
				End Try
			Else

				Cl_Funciones.IniciarBarrarProgreso("Conectando Dispositivo " & Ip, True, False)
				Try
					If HGIBiometricoF500.SBXPCDLL.ConnectTcpip(TblDispositivo.TxtClave.Text, Ip, Puerto, Clave) = True Then
						CmdConectar.Text = "Desconectar"
					Else
						Cl_Funciones.PararBarraProgreso()
						MessageBox.Show(Dispositivo.ERROR)
					End If
					Cl_Funciones.PararBarraProgreso()
				Catch ex As Exception
					Cl_Funciones.PararBarraProgreso()
					Cl_FuncionesForms.MensajeCritico(ex.Message)
				End Try
			End If
		End If

	End Sub
	Private Sub CmdLeerReloj_Click(sender As Object, e As EventArgs) Handles CmdLeerReloj.Click
		LeerMarcaciones()
	End Sub
	Private Sub LeerMarcaciones()

		Try
			Cl_Funciones.IniciarBarrarProgreso("Leyendo Marcaciones", True, False)

			If Modelo <> 2 Then
				If Dispositivo.UsuarioBuscarTodos(False) Then

					Dispositivo.DispositivoObtenerRegistrosAsistencias()
					GrabarMarcacions()
				Else
					Cl_Funciones.PararBarraProgreso()
					MessageBox.Show(Dispositivo.ERROR)
				End If
			Else
				Dim vRet As Boolean = False

				vRet = HGIBiometricoF500.SBXPCDLL.EnableDevice(Convert.ToInt32(TblDispositivo.TxtClave.Text), 0)
				If vRet = False Then
					Exit Sub
				End If

				vRet = HGIBiometricoF500.SBXPCDLL.ReadAllGLogData(Convert.ToInt32(TblDispositivo.TxtClave.Text))
				If vRet = True Then
					Application.DoEvents()

					While True
						Dim gi As InformacionBiometrico = New InformacionBiometrico()
						vRet = HGIBiometricoF500.SBXPCDLL.GetAllGLogData(Convert.ToInt32(TblDispositivo.TxtClave.Text),
													 gi.tmno,
													 gi.seno,
													 gi.smno,
													 gi.vmode,
													 gi.yr,
													 gi.mon,
													 gi.day,
													 gi.hr,
													 gi.min,
													 gi.sec)
						If vRet = False Then
							Exit While
						End If

						Marcaciones.Add(gi)
						Application.DoEvents()

					End While

				End If
				HGIBiometricoF500.SBXPCDLL.EnableDevice(Convert.ToInt32(TblDispositivo.TxtClave.Text), 1)
				GrabarMarcacions()
			End If


			Cl_Funciones.PararBarraProgreso()

			'MessageBox.Show(Dispositivo.ListaUsuarios.Count)

		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
		CtrlForma.LeerDetalleMarcaciones()

	End Sub
	Private Sub EliminarMarcaciones()

		Try

			If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar las marcaciones del dispositivo", False) = DialogResult.Yes Then

				If Modelo <> 2 Then
					If Dispositivo.DispositivoBorrarRegistrosAsistencias Then
						Cl_FuncionesForms.MensajeInforma("Marcaciones Eliminadas")
					Else
						Cl_FuncionesForms.MensajeAdvierte("Marcaciones no Eliminadas")
					End If
				Else
					Dim vRet As Boolean = False

					vRet = HGIBiometricoF500.SBXPCDLL.EnableDevice(Convert.ToInt32(TblDispositivo.TxtClave.Text), 0)
					If vRet = False Then
						Exit Sub
					End If
					vRet = HGIBiometricoF500.SBXPCDLL.EmptyGeneralLogData(Convert.ToInt32(TblDispositivo.TxtClave.Text))

					If vRet = True Then
						Cl_FuncionesForms.MensajeInforma("Marcaciones Eliminadas")
					Else
						Cl_FuncionesForms.MensajeAdvierte("Marcaciones no Eliminadas")
					End If
					HGIBiometricoF500.SBXPCDLL.EnableDevice(Convert.ToInt32(TblDispositivo.TxtClave.Text), 1)
				End If
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Private Sub GrabarMarcacions()
		Dim StrEmpleado As String
		Dim Fecha As Date
		Dim NumDispositivo As Integer
		Dim Operacion As Integer
		Dim StrSql As String

		If Modelo <> 2 Then
			For Each marca As UsuarioMarcaje In Dispositivo.ListaMarcajes
				Try
					NumDispositivo = marca.MarcajeOperativo.NumeroDispositivo
				Catch ex As Exception

				End Try
				NumDispositivo = CInt(TblDispositivo.TxtClave.Text)
				Try
					Operacion = marca.ModoMarcarcion
				Catch ex As Exception
				End Try
				StrEmpleado = marca.NumeroCredencial
				'If StrEmpleado = "1020395355" Then
				'    Stop
				'End If
				Fecha = marca.Anio & "-" & marca.Mes & "-" & marca.Dia & " " & marca.Hora & ":" & marca.Minuto & ":" & marca.Segundo
				If ValidaMarcacion(StrEmpleado, Fecha, NumDispositivo) = False Then
					StrSql = "Insert into TblMarcaciones(IntEmpresa,StrEmpleado,DatFecha,IntDispositivo,IntOperacion)" & vbCrLf
					StrSql += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += ",'" & StrEmpleado & "'" & vbCrLf
					StrSql += ",'" & Fecha & "'" & vbCrLf
					StrSql += "," & NumDispositivo & vbCrLf
					StrSql += "," & Operacion & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)
				End If
			Next
		Else

			For Each marca As InformacionBiometrico In Marcaciones
				Try
					NumDispositivo = marca.dispositivo
				Catch ex As Exception

				End Try
				NumDispositivo = CInt(TblDispositivo.TxtClave.Text)
				Try
					Operacion = marca.Modo_Marcacion
				Catch ex As Exception
				End Try
				StrEmpleado = marca.Empleado
				Fecha = marca.fecha_Marcacion
				If ValidaMarcacion(StrEmpleado, Fecha, NumDispositivo) = False Then
					StrSql = "Insert into TblMarcaciones(IntEmpresa,StrEmpleado,DatFecha,IntDispositivo,IntOperacion)" & vbCrLf
					StrSql += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += ",'" & StrEmpleado & "'" & vbCrLf
					StrSql += ",'" & Fecha & "'" & vbCrLf
					StrSql += "," & NumDispositivo & vbCrLf
					StrSql += "," & Operacion & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)
				End If
			Next
		End If




	End Sub
	Private Function ValidaMarcacion(PEmpleado As String, PFecha As Date, PDispositivo As Integer) As Boolean
		ValidaMarcacion = False
		Dim StrSql As String
		StrSql = "Select count(*) " & vbCrLf
		StrSql += "From TblMarcaciones" & vbCrLf
		StrSql += "Where StrEmpleado = '" & PEmpleado & "'" & vbCrLf
		StrSql += "And DatFecha = '" & PFecha & "'" & vbCrLf
		StrSql += "And IntDispositivo = " & PDispositivo & vbCrLf
		If Cl_VariablesGlobales.RetornaSql(StrSql) > 0 Then
			ValidaMarcacion = True
		End If

	End Function

	Private Sub DgrMarcaciones_Guardar(sender As Object) Handles DgrMarcaciones1.Guardar
		CtrlForma.GuardarMacaciones()
	End Sub


	Private Sub CmdConectar_Click(sender As Object, e As EventArgs) Handles CmdConectar.Click
		Conectar()
	End Sub

	Private Sub CmdenerarTiempo_Click(sender As Object, e As EventArgs) Handles CmdenerarTiempo.Click
		Try

			'Cl_Funciones.IniciarBarrarProgreso("Generando Tiempo Laborado a partir de las marcaciones", True, False)
			CtrlForma.GenerarTiempo(TblEmpleadoTurno)
			MostrarDatos()

			Cl_Funciones.PararBarraProgreso()

		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
		End Try
	End Sub
	Private Sub MostrarDatos()
		CtrlForma.LeerDetalleMarcaciones()
		CtrlForma.LeerDetalleTiempo()
		CtrlForma.LeerDetalleTurnos()
		CtrlForma.LeerDetalleTurnoPeriodo()
		CtrlForma.LeerDetallePuestoTrabajo()
	End Sub

	Private Sub TblDispositivo_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblDispositivo.Validating
		CmdConectar.Text = "Conectar"
		Ip = Cl_FuncionesBD.GetDispositivoCampoString(TblDispositivo.TxtClave.Text, "StrIp")
	End Sub

	Private Sub CmdEliminaMarcaciones_Click(sender As Object, e As EventArgs) Handles CmdEliminaMarcaciones.Click
		EliminarMarcaciones()
	End Sub

	Private Sub AlphaGradientPanel3_Paint(sender As Object, e As PaintEventArgs) Handles AlphaGradientPanel3.Paint

	End Sub

	Private Sub CmdCargaEmpleados_Click(sender As Object, e As EventArgs) Handles CmdCargaEmpleados.Click
		Dim Frm As FrmInterfazBiometrico = New FrmInterfazBiometrico()
		Frm.MdiParent = Cl_VariablesGlobales.FormaPpal
		Frm.Show()
	End Sub

	Private Sub TblPuesto_TeclaEnter(Sender As Object) Handles TblPuesto.TeclaEnter
		If TabPuesto.SelectedTabPage().Text = "Puesto Trabajo" Then
			CtrlForma.LeerDetallePuestoTrabajo()
		End If


	End Sub

	Private Sub CmdGenerarNovedades_Click(sender As Object, e As EventArgs) Handles CmdGenerarNovedades.Click
		Try

			Cl_Funciones.IniciarBarrarProgreso("Generando Novedades Para Facturacion", True, True)

			CtrlForma.ActulizaHorasBaseTurno()
			If CtrlForma.GeneraNovedadesFactura() Then
				Cl_FuncionesForms.MensajeSatisfactorio("Facturación creada con éxito")
			Else
				Cl_FuncionesForms.MensajeSatisfactorio("No se creo la facturación")
			End If

			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
		End Try
	End Sub
	Private Sub DgrDetalleTurnoPeriodo_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalleTurnoPeriodo.CambiaColumna
		Dim strcampo As String = String.Empty
		Dim dia As String = String.Empty
		Dim NombreDia As String = String.Empty
		Dim ValorDia As String = String.Empty


		With DgrDetalleTurnoPeriodo.GridView1
			Try
				strcampo = e.PrevFocusedColumn.FieldName
			Catch ex As Exception

			End Try

			Try
				NombreDia = e.PrevFocusedColumn.FieldName
			Catch ex As Exception

			End Try
			Try
				ValorDia = .GetRowCellValue(.FocusedRowHandle, NombreDia)
			Catch ex As Exception
				ValorDia = ""
			End Try


			If NombreDia.Contains("D") Then
				dia = "D"
				'Obtiene los dias de la quincena
				If quincena > 15 Then
					quincena = 0
				End If
				'Obtiene el campo real que se grabo el turno en base de datos
				NombreDia = "IntDia" & Math.Abs(NombreDia.Substring(1, NombreDia.Length - 1) - quincena)
			End If

			Select Case strcampo
				Case "Empleado"
					With DgrDetalleTurnoPeriodo.GridView1
						Dim nombre As String = Cl_FuncionesBD.GetTerceroCampoString(.GetRowCellValue(.FocusedRowHandle, "Empleado"), "StrNombre")
						.SetRowCellValue(.FocusedRowHandle, "Nombre", nombre)
					End With
			End Select

			Select Case dia
				Case "D"
					If ValorDia <> "" Then
						'Obtine el turno del empleado si tiene asignación en un puesto diferente al consultado.
						Dim Turno As String = Cl_FuncionesBD.GetTurnoLaboradoPeriodoString(.GetRowCellValue(.FocusedRowHandle, "Empleado"), TblPuesto.TxtClave.Text, NombreDia)
						If Turno <> "" Then
							If Cl_FuncionesForms.MensajeInterrogacion("El empleado ya tiene turno en otro puesto para ese día. Desea actualizar el turno", False) = DialogResult.No Then
								'Valida si el empleado para ese turno y ese día ya tiene valor asignado
								Dim TurnoAsignado As String = Cl_FuncionesBD.GetCampoTurnoLaboradoPeriodoString(.GetRowCellValue(.FocusedRowHandle, "Empleado"), TblPuesto.TxtClave.Text, NombreDia)

								With DgrDetalleTurnoPeriodo.GridView1
									.SetRowCellValue(.FocusedRowHandle, e.PrevFocusedColumn.FieldName, TurnoAsignado)
								End With
							Else
								Cl_FuncionesBD.ActualizaTurnoLaboradoPeriodo(.GetRowCellValue(.FocusedRowHandle, "Empleado"), TblPuesto.TxtClave.Text, NombreDia, False)
							End If

						End If
					End If

			End Select


		End With

	End Sub
	Private Sub DgrPuestoTrabajo_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrPuestoTrabajo.CambiaColumna
		Dim strcampo As String = String.Empty
		Dim dia As String = String.Empty
		Dim NombreDia As String = String.Empty
		Dim ValorDia As String = String.Empty
		Dim Fila As Integer
		Dim BolUltimaColumna As Boolean

		With DgrPuestoTrabajo.GridView1
			Try
				strcampo = e.PrevFocusedColumn.FieldName
			Catch ex As Exception

			End Try

			Try
				'Se valida si es la ultima columna para que tome la referencia de la fila anterior
				If e.PrevFocusedColumn.VisibleIndex = .VisibleColumns.Count - 1 Then
					Fila = FilaAnterior
					BolUltimaColumna = True
				Else
					Fila = .FocusedRowHandle
					BolUltimaColumna = False
				End If
			Catch ex As Exception

			End Try

			Try
				NombreDia = e.PrevFocusedColumn.FieldName
			Catch ex As Exception

			End Try
			Try
				ValorDia = .GetRowCellValue(Fila, NombreDia)
			Catch ex As Exception
				ValorDia = ""
			End Try

			If NombreDia.Contains("D") Then
				dia = "D"
				'Obtiene los dias la de quincena
				If quincena > 15 Then
					quincena = 0
				End If
				'Obtiene el campo real que se grabo el turno en base de datos
				NombreDia = "IntDia" & Math.Abs(NombreDia.Substring(1, NombreDia.Length - 1) - 0)
			End If

			Select Case strcampo
				Case "Empleado"
					With DgrPuestoTrabajo.GridView1
						Dim nombre As String = Cl_FuncionesBD.GetTerceroCampoString(.GetRowCellValue(.FocusedRowHandle, "Empleado"), "StrNombre")
						.SetRowCellValue(.FocusedRowHandle, "Nombre", nombre)
					End With
			End Select

			Select Case dia
				Case "D"
					If ValorDia <> "" Then
						'Obtine el turno del empleado si tiene asignación en un puesto diferente al consultado.
						Dim Turno As String = Cl_FuncionesBD.GetTurnoLaboradoPeriodoString(.GetRowCellValue(Fila, "Empleado"), TblPuesto.TxtClave.Text, NombreDia)
						If Turno <> "" Then
							If Cl_FuncionesForms.MensajeInterrogacion("El empleado ya tiene turno en otro puesto para ese día. Desea actualizar el turno", False) = DialogResult.No Then
								'Valida si el empleado para ese turno y ese día ya tiene valor asignado
								Dim TurnoAsignado As String = Cl_FuncionesBD.GetCampoTurnoLaboradoPeriodoString(.GetRowCellValue(Fila, "Empleado"), TblPuesto.TxtClave.Text, NombreDia)

								'Se actualiza la información si es la ultima columna de la fila
								If BolUltimaColumna Then
									TurnoAsignado = ""
									Cl_FuncionesBD.ActualizaTurnoLaboradoPeriodo(.GetRowCellValue(Fila, "Empleado"), TblPuesto.TxtClave.Text, NombreDia, True)
								End If

								With DgrPuestoTrabajo.GridView1
									.SetRowCellValue(Fila, e.PrevFocusedColumn.FieldName, TurnoAsignado)
								End With
							Else
								Cl_FuncionesBD.ActualizaTurnoLaboradoPeriodo(.GetRowCellValue(Fila, "Empleado"), TblPuesto.TxtClave.Text, NombreDia, False)
							End If
						End If
					End If

			End Select

		End With
	End Sub

	Private Sub TabPuesto_SelectedPageChanging(sender As Object, e As DevExpress.XtraTab.TabPageChangingEventArgs) Handles TabPuesto.SelectedPageChanging
		If e.Page().Text = "Puesto Trabajo" Then
			CmdCargarEmpleadosTurnoPeriodo.Visible = False
			TblPuesto._EsConsulta = False
		Else
			CmdCargarEmpleadosTurnoPeriodo.Visible = True
			TblPuesto._EsConsulta = True

		End If
	End Sub

	Private Sub DgrPuestoTrabajo_Guardar(sender As Object) Handles DgrPuestoTrabajo.Guardar
		CtrlForma.GuardarPuestoTrabajo()
	End Sub

	Private Sub BtnImportarTurnos_Click(sender As Object, e As EventArgs) Handles BtnImportarTurnos.Click
		Try
			'se envia a la funcion de leer el excel e insertar la informacion
			Funciones.LeerDeExcel("TblTurnoLaboradoPeriodo", "0", "0", "0", False)
			'se carga el grid nuevamente
			CtrlForma.LeerDetalleTurnoPeriodo()
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub

	Private Sub BtnCopiar_Click(sender As Object, e As EventArgs) Handles BtnCopiar.Click
		Try
			Dim Year As Integer
			Dim Periodo As Integer
			Dim frm As New FrmSeleccionTextoCombo("", "Seleccione Año y Periodo")
			Dim resp As DialogResult = frm.ShowDialog
			If resp = DialogResult.OK Then
				Year = frm.Year
				Periodo = frm.Periodo
				CtrlForma.CargarTurnoLaboradoPeriodo(Year, Periodo)
			End If


		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub

	Private Sub DgrPuestoTrabajo_CambiaFila(sender As Object, e As FocusedRowChangedEventArgs) Handles DgrPuestoTrabajo.CambiaFila
		'En el cambio de fila se actualiza la fila anterior y la actual
		With DgrPuestoTrabajo.GridView1
			FilaAnterior = FilaActual
			FilaActual = .FocusedRowHandle
		End With
	End Sub
End Class