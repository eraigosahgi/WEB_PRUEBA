Imports FworkHgi
Imports HGInetBiometria
Imports System.Runtime.InteropServices

Public Class Ctrl_FrmInterfazBiometrico
	Private forma As FrmInterfazBiometrico
	Private cmd As Cl_EjecutarSQL

	Public Sub New(ByVal form As FrmInterfazBiometrico)
		forma = form
		cmd = New Cl_EjecutarSQL()
	End Sub

	Public Sub LeerDetalle()
		Try
			Dim StrSql As String
			StrSql = "select StrIdEmpleado as Empleado" & vbCrLf
			StrSql += ",StrNombre as Nombre" & vbCrLf
			StrSql += "From TblEmpleados" & vbCrLf
			StrSql += "Where IntEstado = 1"
			forma.DgrEmpleados.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
			forma.DgrEmpleados.Formatogrid(False)
			forma.DgrEmpleados.AltoAnchoGrid(1000, 1000, 8)
			forma.DgrEmpleados.GridView1.FocusedColumn = forma.DgrEmpleados.GridView1.Columns("Empleado")

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Public Sub Conectar()


		forma.Ip = Cl_FuncionesBD.GetDispositivoCampoString(forma.TblDispositivo.CboDatos.EditValue, "StrIp")
		forma.Puerto = Cl_FuncionesBD.GetDispositivosCampoInteger(forma.TblDispositivo.CboDatos.EditValue, "IntPuerto")
		forma.Clave = Cl_FuncionesBD.GetDispositivosCampoInteger(forma.TblDispositivo.CboDatos.EditValue, "IntContrasena")

		If forma.Modelo <> 2 Then
			If forma.CmdConectar.Text = "Desconectar" Then
				Cl_Funciones.IniciarBarrarProgreso("Desconectando Dispositivo " & forma.Ip, True, False)
				Try

					forma.Dispositivo.DispositivoDesconectar()
					forma.CmdConectar.Text = "Conectar"
					Cl_Funciones.PararBarraProgreso()
				Catch ex As Exception
					Cl_Funciones.PararBarraProgreso()
				End Try
			Else

				Cl_Funciones.IniciarBarrarProgreso("Conectando Dispositivo " & forma.Ip, True, False)
				Try
					If forma.Dispositivo.DispositivoConectar(forma.Ip, 3, False) Then
						forma.CmdConectar.Text = "Desconectar"
					Else
						Cl_Funciones.PararBarraProgreso()
						MessageBox.Show(forma.Dispositivo.ERROR)
						forma.Dispositivo.DispositivoDesconectar()
					End If
					Cl_Funciones.PararBarraProgreso()
				Catch ex As Exception
					Cl_Funciones.PararBarraProgreso()
				End Try
			End If
		Else
			If forma.CmdConectar.Text = "Desconectar" Then
				Cl_Funciones.IniciarBarrarProgreso("Desconectando Dispositivo " & forma.Ip, True, False)
				Try

					HGIBiometricoF500.SBXPCDLL.Disconnect(forma.TblDispositivo.TxtClave.Text)
					forma.CmdConectar.Text = "Conectar"
					Cl_Funciones.PararBarraProgreso()
				Catch ex As Exception
					Cl_Funciones.PararBarraProgreso()
				End Try
			Else

				Cl_Funciones.IniciarBarrarProgreso("Conectando Dispositivo " & forma.Ip, True, False)
				Try
					If HGIBiometricoF500.SBXPCDLL.ConnectTcpip(forma.TblDispositivo.TxtClave.Text, forma.Ip, forma.Puerto, forma.Clave) = True Then
						forma.CmdConectar.Text = "Desconectar"
					Else
						Cl_Funciones.PararBarraProgreso()
						MessageBox.Show(forma.Dispositivo.ERROR)
					End If
					Cl_Funciones.PararBarraProgreso()
				Catch ex As Exception
					Cl_Funciones.PararBarraProgreso()
				End Try
			End If
		End If

	End Sub
	Public Sub CrearEmpleados()
		Dim i As Integer
		Try
			If forma.DgrEmpleados.GridView1.RowCount > 1 Then
				Dim dv As DataView = forma.DgrEmpleados.GridView1.DataSource()
				For i = 0 To dv.Count - 1
					Select Case forma.CboPerfil.EditValue.ToString()
						Case "0"
							forma.Dispositivo.UsuarioAgregar(CInt(dv.Item(i).Item("Empleado")), dv.Item(i).Item("Nombre").ToString(), Permiso.UsuarioAdministrador)
						Case "1"
							forma.Dispositivo.UsuarioAgregar(CInt(dv.Item(i).Item("Empleado")), dv.Item(i).Item("Nombre").ToString(), Permiso.UsuarioEnrolador)
						Case "2"
							forma.Dispositivo.UsuarioAgregar(CInt(dv.Item(i).Item("Empleado")), dv.Item(i).Item("Nombre").ToString(), Permiso.UsuarioNormal)
						Case Else
							forma.Dispositivo.UsuarioAgregar(CInt(dv.Item(i).Item("Empleado")), dv.Item(i).Item("Nombre").ToString(), Permiso.UsuarioSupervisor)
					End Select
				Next
			End If
			MessageBox.Show("Se han creado correctamente los empleados.")
		Catch ex As Exception
			MessageBox.Show(ex.Message)
		End Try
	End Sub

	Public Sub CrearEmpleadosF500()
		Try
			Dim vRet As Boolean = False
			Dim vCodigoError As Integer = 0
			Dim glngEnrollPData As Integer = 0
			Dim gTemplngEnrollData As Integer()
			ReDim gTemplngEnrollData((27668) / 4)
			Dim i As Integer = 1
			Dim gh As GCHandle
			Dim AddrOfTemplngEnrollData As IntPtr

			Application.DoEvents()

			While i > 0
				glngEnrollPData = glngEnrollPData * 16 + 0 + 1
				i = i - 1
			End While
			vRet = HGIBiometricoF500.SBXPCDLL.EnableDevice(CInt(forma.TblDispositivo.TxtClave.Text), 0)
			If vRet = False Then
				Exit Sub
			End If
			gh = GCHandle.Alloc(gTemplngEnrollData, GCHandleType.Pinned)
			AddrOfTemplngEnrollData = gh.AddrOfPinnedObject()

			If forma.DgrEmpleados.GridView1.RowCount > 1 Then
				Dim dv As DataView = forma.DgrEmpleados.GridView1.DataSource()
				For i = 0 To dv.Count - 1
					vRet = HGIBiometricoF500.SBXPCDLL.SetEnrollData1(CInt(forma.TblDispositivo.TxtClave.Text), CInt(dv.Item(i).Item("Empleado")), 15, forma.CboPerfil.EditValue, AddrOfTemplngEnrollData, glngEnrollPData)
					gh.Free()
					If vRet Then
						vRet = HGIBiometricoF500.SBXPCDLL.SetUserName1(CInt(forma.TblDispositivo.TxtClave.Text), CInt(dv.Item(i).Item("Empleado")), dv.Item(i).Item("Nombre").ToString())
						If vRet Then
							MessageBox.Show("Registro exitos")
						End If
					Else
						HGIBiometricoF500.SBXPCDLL.GetLastError(CInt(forma.TblDispositivo.TxtClave.Text), vCodigoError)

					End If
				Next
			End If

			HGIBiometricoF500.SBXPCDLL.EnableDevice(CInt(forma.TblDispositivo.TxtClave.Text), 1)
		Catch ex As Exception

		End Try
	End Sub

End Class
