Imports FworkHgi

Public Class Cl_Conexion

	''' <summary>
	''' Establece los parámetros globales para la conexión con la base de datos
	''' </summary>
	''' <param name="id_aplicativo">código del aplicativo</param>
	''' <param name="empresa">código de la empresa</param>
	''' <param name="nit_compania">Nit de la compañia</param>
	''' <param name="agno">año</param>
	''' <param name="periodo">periodo</param>
	''' <param name="usuario_hgi">usuario de autenticación para HGInet</param>
	''' <param name="servidor_sql">nombre del servidor SQL Server</param>
	''' <param name="base_datos">nombre de la base de datos</param>
	''' <param name="usuario_bd">usuario de autenticación para SQL Server</param>
	''' <param name="clave_bd">clave de autenticación para SQL Server</param>
	''' <param name="modo_autenticacion_sql">modo de autenticación para SQL Server</param>
	Public Shared Sub Establecer(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String)

		Cl_VariablesGlobales.IdAplicativo = id_aplicativo
		Cl_VariablesGlobales.IdNitEmpresa = nit_compania
		Cl_VariablesGlobales.EmpresaActual = empresa
		Cl_VariablesGlobales.AgnoActual = agno
		Cl_VariablesGlobales.PeriodoActual = periodo
		Cl_VariablesGlobales.ServidorSQL = servidor_sql
		Cl_VariablesGlobales.BaseDatosSql = base_datos

		Cl_VariablesGlobales.UsrSql = usuario_bd
		Cl_VariablesGlobales.PwdSql = clave_bd
		Cl_VariablesGlobales.Usuario.Usuario = usuario_hgi
		Cl_VariablesGlobales.ModoAut = modo_autenticacion_sql

		Cl_VariablesGlobales.MesActual = Cl_FuncionesBD.GetCalendarioNomCampoInteger(agno, periodo, "IntMes")
		Cl_VariablesGlobales.MostrarBarraEstado = False
		Cl_Versiones.SetParametrosEmpresaHgiNet()
		Cl_VariablesGlobales.MensajeHappgi = ""

		Cl_VariablesGlobales.PeriodosAno1 = Cl_FuncionesBD.GetAnoPeriodosAno(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.IdAplicativo)

		Dim dt As DataTable
		Dim cmd As New Cl_EjecutarSQL

		''se valida si el plicativo es diferente de  sW 
		If id_aplicativo <> 11 Then

			Dim FechaR As Date

			dt = cmd.SelectSql(Cl_Versiones.SqlUsuario(Cl_VariablesGlobales.Usuario.Usuario))
			If dt.Rows.Count > 0 Then
				FechaR = dt.Rows(0)("FechaI")
				If CStr(FechaR) <> CStr(Cl_VariablesGlobales.Usuario.FechaIngreso) Then
					Cl_VariablesGlobales.Usuario.FechaIngreso = CStr(FechaR)
				End If
			End If
		End If

		''Se hace consulta del usuario para tomar el modo contable que en el momento esta para no enviarlo como parametro
		Dim sql As String = Cl_Versiones.SqlUsuario(usuario_hgi)
		dt = cmd.SelectSql(sql)
		If dt.Columns.Count > 0 Then
			Try
				Cl_VariablesGlobales.ModoActual = dt.Rows(0).Item("Modo")
				If Cl_VariablesGlobales.ModoActual = 1 Then
					Cl_VariablesGlobales.TitCuentaAux = "CtaPCGA"
					Cl_VariablesGlobales.PlanContable = "TblPlanContableNIIF"
					Cl_VariablesGlobales.PlanContableAux = "TblPlanContablePCGA"
				Else
					Cl_VariablesGlobales.TitCuentaAux = "CtaNIIF"
					Cl_VariablesGlobales.PlanContable = "TblPlanContablePCGA"
					Cl_VariablesGlobales.PlanContableAux = "TblPlanContableNIIF"
				End If
			Catch ex As Exception

			End Try
		End If


	End Sub

	Public Function EstablecerConexion(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String) As ObjVariablesGlobales

		Dim resultado As New ObjVariablesGlobales()
		resultado.IdAplicativo = id_aplicativo
		Cl_VariablesGlobales.IdAplicativo = id_aplicativo
		Cl_VariablesGlobales.MensajeHappgi = String.Empty
		Cl_VariablesGlobales.HayError = False
		Cl_VariablesGlobales.NroConexionesCerradas = 0
		resultado.IdNitEmpresa = nit_compania
		resultado.EmpresaActual = empresa
		resultado.AgnoActual = agno
		resultado.PeriodoActual = periodo
		resultado.servidor_sql = servidor_sql
		resultado.base_datos = base_datos
		resultado.usuario_bd = usuario_bd
		resultado.clave_bd = clave_bd

		'Usuario
		Dim usuarios = New FworkHgi.ObjVariablesGlobales.StuUsuarios()
		usuarios.Usuario = usuario_hgi
		resultado.ModoAut = modo_autenticacion_sql
		resultado.MesActual = Cl_FuncionesBD.GetCalendarioNomCampoInteger(agno, periodo, "IntMes", resultado)

		'Cl_VariablesGlobales.MostrarBarraEstado = False
		resultado.MostrarBarraEstado = False


		Dim Ctrl_Versiones As New Cl_Versiones()
		Ctrl_Versiones.ObtenerParametrosEmpresaHgiNet(resultado)


		resultado.PeriodosAno1 = Cl_FuncionesBD.GetAnoPeriodosAno(resultado.AgnoActual, resultado.IdAplicativo, resultado)
		Cl_VariablesGlobales.PeriodosAno1 = Cl_FuncionesBD.GetAnoPeriodosAno(agno, id_aplicativo, resultado)

		Try
			Dim dt As DataTable
			Dim cmd As New Cl_EjecutarSQL(resultado)
			''se valida si el plicativo es diferente de  sW 
			If id_aplicativo <> 11 Then

				Dim FechaR As Date

				dt = cmd.SelectSql(Cl_Versiones.SqlUsuario(usuario_hgi), resultado)
				If dt.Rows.Count > 0 Then
					FechaR = dt.Rows(0)("FechaI")
					If CStr(FechaR) <> CStr(Cl_VariablesGlobales.Usuario.FechaIngreso) Then
						Cl_VariablesGlobales.Usuario.FechaIngreso = CStr(FechaR)
						usuarios.FechaIngreso = CStr(FechaR)
					End If
				End If


			End If

			resultado.Usuario = usuarios


			''Se hace consulta del usuario para tomar el modo contable que en el momento esta para no enviarlo como parametro
			Dim sql As String = Cl_Versiones.SqlUsuario(usuario_hgi, resultado)
			dt = cmd.SelectSql(sql, resultado)
			If dt.Columns.Count > 0 Then
				Try
					Cl_VariablesGlobales.ModoActual = dt.Rows(0).Item("Modo")
					resultado.ModoActual = dt.Rows(0).Item("Modo")
					If resultado.ModoActual = 1 Then
						Cl_VariablesGlobales.TitCuentaAux = "CtaPCGA"
						resultado.TitCuentaAux = "CtaPCGA"
						Cl_VariablesGlobales.PlanContable = "TblPlanContableNIIF"
						resultado.PlanContable = "TblPlanContableNIIF"
						Cl_VariablesGlobales.PlanContableAux = "TblPlanContablePCGA"
						resultado.PlanContableAux = "TblPlanContablePCGA"
					Else
						Cl_VariablesGlobales.TitCuentaAux = "CtaNIIF"
						resultado.TitCuentaAux = "CtaNIIF"
						Cl_VariablesGlobales.PlanContable = "TblPlanContablePCGA"
						resultado.PlanContable = "TblPlanContablePCGA"
						Cl_VariablesGlobales.PlanContableAux = "TblPlanContableNIIF"
						resultado.PlanContableAux = "TblPlanContableNIIF"
					End If
				Catch ex As Exception

				End Try
			End If
		Catch ex As Exception
			Throw New ApplicationException(String.Format("Error al inicial variables ", ex.Message))
		End Try

		Return resultado

	End Function


End Class
