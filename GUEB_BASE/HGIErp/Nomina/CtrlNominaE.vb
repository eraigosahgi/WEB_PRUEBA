Imports System.Windows.Forms
Imports FworkHgi
Imports HGInetControladores
Imports HgiNetNomina

Public Class CtrlNominaE

	Public FrmEnvionomina As FrmEnvioNomina
	Public Ctrl_FrmEnvionomina As Ctrl_FrmEnvioNomina = New Ctrl_FrmEnvioNomina(FrmEnvionomina)

	Public Sub ConexionBD(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String)

		Cl_Conexion.Establecer(id_aplicativo, nit_compania, empresa, agno, periodo, usuario_hgi, servidor_sql, base_datos, usuario_bd, clave_bd, modo_autenticacion_sql)

	End Sub
	''' <summary>
	''' Configura las variables globales en el objeto de happgi
	''' </summary>
	''' <param name="id_aplicativo"></param>
	''' <param name="nit_compania"></param>
	''' <param name="empresa"></param>
	''' <param name="agno"></param>
	''' <param name="periodo"></param>
	''' <param name="usuario_hgi"></param>
	''' <param name="servidor_sql"></param>
	''' <param name="base_datos"></param>
	''' <param name="usuario_bd"></param>
	''' <param name="clave_bd"></param>
	''' <param name="modo_autenticacion_sql"></param>
	''' <returns></returns>
	Public Function EstablecerConexion(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String) As ObjVariablesGlobales
		Dim resultado = New ObjVariablesGlobales()
		Dim conexion = New Cl_Conexion()
		Return conexion.EstablecerConexion(id_aplicativo, nit_compania, empresa, agno, periodo, usuario_hgi, servidor_sql, base_datos, usuario_bd, clave_bd, modo_autenticacion_sql)

	End Function


	Public Sub ValidaConceptosNull(ByVal obj_variables_globales As ObjVariablesGlobales)

		Try

			FrmEnvionomina = New FrmEnvioNomina(obj_variables_globales)

			FrmEnvionomina.Dispose()
			FrmEnvionomina.Close()
		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))

		End Try

	End Sub

	Public Function ConsultaPendientes(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Dim StrSql As String = String.Empty

		Try

			Ctrl_FrmEnvionomina = New Ctrl_FrmEnvioNomina(FrmEnvionomina)
			Ctrl_FrmEnvionomina.EliminarRegistros(obj_variables_globales)
			Dim dt As DataTable = New DataTable
			Ctrl_FrmEnvionomina.LLenarTabla(False, dt, obj_variables_globales)

			StrSql = QueryPendientes(obj_variables_globales)

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

		Return StrSql

	End Function
	Public Function ConsultaDataTablePendientes(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable

		Dim StrSql As String = String.Empty
		Dim dt As DataTable = New DataTable
		Dim cmd As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Try

			Ctrl_FrmEnvionomina = New Ctrl_FrmEnvioNomina(FrmEnvionomina)
			StrSql = QueryPendientes(obj_variables_globales)

			dt = cmd.SelectSql(StrSql, obj_variables_globales)

			If dt.Rows.Count > 0 Then
				Ctrl_FrmEnvionomina.LLenarTabla(True, dt, obj_variables_globales)
			End If

			Ctrl_FrmEnvionomina.LLenarTabla(False, dt, obj_variables_globales)
			Ctrl_FrmEnvionomina.ActualizarConsecutivos(obj_variables_globales)
			Ctrl_FrmEnvionomina.MarcarNovedad(obj_variables_globales)
			dt = cmd.SelectSql(StrSql, obj_variables_globales)
			Ctrl_FrmEnvionomina.ActualizaRegsitrosProceso93(dt, obj_variables_globales)
			dt = cmd.SelectSql(StrSql, obj_variables_globales)


		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

		Return dt

	End Function

	Public Function ConsultaEnviados(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Dim StrSql As String = String.Empty

		Try

			StrSql = Ctrl_FrmEnvionomina.SqlDatos(False, False, obj_variables_globales)

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

		Return StrSql

	End Function
	Public Function ConsultaDataTableEnviados(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable

		Dim StrSql As String = String.Empty
		Dim dt As DataTable

		Try

			StrSql = Ctrl_FrmEnvionomina.SqlDatos(False, False, obj_variables_globales)

			Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
			'Validacion Happgi			
			'If Not IsNothing(obj_variables_globales) Then
			'	cmd.CerrarConexionSQL()
			'	cmd = New Cl_EjecutarSQL(obj_variables_globales)
			'End If

			dt = cmd.SelectSql(StrSql, obj_variables_globales)

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

		Return dt

	End Function

	Public Function QueryDataTablePendientes(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable

		Dim StrSql As String = String.Empty
		Dim dt As DataTable

		Try

			StrSql = Ctrl_FrmEnvionomina.SqlDatos(True, False, obj_variables_globales)
			Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
			'Validacion Happgi			
			'If Not IsNothing(obj_variables_globales) Then
			'	cmd.CerrarConexionSQL()
			'	cmd = New Cl_EjecutarSQL(obj_variables_globales)
			'End If

			dt = cmd.SelectSql(StrSql, obj_variables_globales)

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

		Return dt

	End Function

	Public Function QueryPendientes(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Dim StrSql As String = String.Empty

		Try

			StrSql = Ctrl_FrmEnvionomina.SqlDatos(True, False, obj_variables_globales)

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

		Return StrSql

	End Function

	Public Sub Enviar(ByVal DtNominaE As DataTable, ByVal tipo_doc As Integer, Optional ByVal IdSetDian As String = "", Optional ByVal Ambiente As Integer = 1, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Try
			Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(2, Ambiente, obj_variables_globales)
			obj_variables_globales.StrUrlProvFacturaE = Cl_VariablesGlobales.StrUrlProvFacturaE
			Ctrl_FrmEnvioNomina.EnviarNominaE(DtNominaE, tipo_doc, IdSetDian, obj_variables_globales)


		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub

	Public Function ActualizarAjuste(ByVal Dtseleccionados As DataTable, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable

		Dim StrSql As String = String.Empty
		Dim dt As DataTable = New DataTable

		Try

			Ctrl_FrmEnvionomina.LLenarTabla(True, Dtseleccionados, obj_variables_globales)

			StrSql = Ctrl_FrmEnvionomina.SqlDatos(False, False, obj_variables_globales)

			Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
			'Validacion Happgi			
			'If Not IsNothing(obj_variables_globales) Then
			'	cmd.CerrarConexionSQL()
			'	cmd = New Cl_EjecutarSQL(obj_variables_globales)
			'End If

			dt = cmd.SelectSql(StrSql, obj_variables_globales)

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

		Return dt

	End Function


End Class
