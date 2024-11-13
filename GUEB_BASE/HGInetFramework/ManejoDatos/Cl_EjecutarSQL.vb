
Imports System.Data
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Data.Sql



''' <summary>
''' Clase general conexiones y ejecucion de sql y store procedures
''' </summary>
''' <remarks></remarks>
Public Class Cl_EjecutarSQL

#Region "Variables OLEDB"

	''' <summary>
	''' String de conexión OLDB
	''' </summary>
	''' <remarks></remarks>
	Dim stringconnOLEDB As String

	''' <summary>
	''' Objeto conexion OleDB
	''' </summary>
	''' <remarks></remarks>
	Dim objconexionOLEDB As New OleDbConnection

	''' <summary>
	''' Adaptador OLEDB
	''' </summary>
	''' <remarks></remarks>
	Dim daOLDB As New OleDbDataAdapter

	''' <summary>
	''' Objeto comando para ejecutar instrucciones OLEDB
	''' </summary>
	''' <remarks></remarks>
	Public commandoOLEDB As New OleDbCommand

#End Region
#Region "Variables SQL"


	''' <summary>
	''' String de conexión gneral 
	''' </summary>
	''' <remarks></remarks>
	Public StringConnSQL As String

	''' <summary>
	''' Objeto de conexion general de la aplicación
	''' </summary>
	''' <remarks></remarks>
	Public objconexionSQL As New SqlConnection()



	''' <summary>
	''' Adapatador de datos oledb
	''' </summary>
	''' <remarks></remarks>
	Public da, da2 As New SqlDataAdapter

	''' <summary>
	''' Estructura para guardar la información de cada campo
	''' </summary>
	''' <remarks></remarks>
	Public Structure Campos
		''' <summary>
		''' Posición en la tabla
		''' </summary>
		''' <remarks></remarks>
		Dim posicion As Integer

		''' <summary>
		''' Nombre del Campo
		''' </summary>
		''' <remarks></remarks>
		Dim nombre As String
		''' <summary>
		''' Tipo de Dato
		''' </summary>
		''' <remarks></remarks>
		Dim tipodato As String

		''' <summary>
		''' Valor por defecto
		''' </summary>
		''' <remarks></remarks>
		Dim valordefecto As String
		''' <summary>
		''' Nombre de la tabla contenedora
		''' </summary>
		''' <remarks></remarks>
		Dim nombretabla As String


	End Structure
	Public datos() As Campos
	Public Enum TipoDato
		hola2
	End Enum


	''' <summary>
	''' Constructor general de la clase
	''' </summary>
	''' <remarks></remarks>
	Public commandoSQL As New SqlCommand
	Public TransaccionSQL As SqlTransaction = Nothing
	Public cmdejecucion As New SqlCommandBuilder
	Public SqlUpdate As New SqlCommand
	Public SqlInsert As New SqlCommand
	Public SqlDelete As New SqlCommand
#End Region
#Region "Variables Comunes"

	''' <summary>
	''' Data set para los informes
	''' </summary>
	''' <remarks></remarks>
	Public ds As New DataSet

	''' <summary>
	''' Data table
	''' </summary>
	''' <remarks></remarks>
	Public dt, dt2 As New DataTable
	Dim dr As SqlDataReader
	Dim table As New DataTable
	Public VersionSql As String
	Public dv As New DataView
	Public Fallo As Boolean = False


#End Region
#Region "Conexiones"
	''' <summary>
	''' Strin de conexion a la compañia en jet
	''' </summary>
	''' <param name="rbase"></param>
	''' <returns></returns>
	''' <remarks></remarks>

	Public Shared Function StringConeccionCia(ByVal rbase As String) As String

		rbase = Cl_VariablesGlobales.rutaBaseCompania

		Dim strcon As String = ""
		strcon += "Provider=Microsoft.Jet.OLEDB.4.0" & vbCrLf
		'strcon += "Provider=Microsoft.ACE.OLEDB.12.0"

		strcon += ";Data Source=" & rbase & Cl_VariablesGlobales.archivoDatosCia & vbCrLf
		'strcon += ";Mode=ReadWrite"
		'strcon += ";Mode=3" 'Mode=ReadWrite"

		'strcon += ";Persist Security Info=False;"
		strcon += ";Jet OLEDB:System Database=system.mdw" & vbCrLf
		strcon += ";Jet OLEDB:Database Password=" & Cl_VariablesGlobales.PstrClaveCia & vbCrLf





		Return strcon
	End Function


	''' <summary>
	''' String conexion sql server
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function StringConeccionSQL() As String
		Dim strcon As String = ""
		Try
			strcon += "Data Source="
			strcon += Cl_VariablesGlobales.ServidorSQL
			strcon += ";Initial Catalog="
			strcon += Cl_VariablesGlobales.BaseDatosSql
			'Modo de autenticacion windows
			If Cl_VariablesGlobales.ModoAut = 0 Then
				strcon += ";Integrated Security=SSPI"
				'Modo de autenticación sql
			Else
				strcon += ";User Id=" & Cl_VariablesGlobales.UsrSql
				strcon += ";Password=" & Cl_VariablesGlobales.PwdSql
				'strcon += "User Id=Hgi" & ";"
				'strcon += "Password=Hgi" & ";"

			End If
			'Nombre de la aplicacion que invoca el 
			strcon += ";App=" & Cl_Versiones.NombreAplicacionSQL(Cl_VariablesGlobales.IdAplicativo) & "-" & Cl_VariablesGlobales.Usuario.Usuario

			Return strcon
		Catch ex As Exception
			Return strcon
		End Try
	End Function
	''' <summary>
	''' String conexion sql server
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function StringConeccionSQL(ByVal obj_variables_globales As ObjVariablesGlobales) As String
		Dim strcon As String = ""
		Try
			strcon += "Data Source="
			strcon += obj_variables_globales.servidor_sql
			strcon += ";Initial Catalog="
			strcon += obj_variables_globales.base_datos
			''Modo de autenticacion windows
			'If obj_variables_globales.ModoAut = 0 Then
			'	strcon += ";Integrated Security=SSPI"
			'	'Modo de autenticación sql
			'Else
			strcon += ";User Id=" & obj_variables_globales.usuario_bd
			strcon += ";Password=" & obj_variables_globales.clave_bd
			'strcon += "User Id=Hgi" & ";"
			'strcon += "Password=Hgi" & ";"

			'End If
			'Nombre de la aplicacion que invoca el 
			strcon += ";App=" & Cl_Versiones.NombreAplicacionSQL(obj_variables_globales.IdAplicativo) & "-" & obj_variables_globales.Usuario.Usuario

			Return strcon
		Catch ex As Exception
			Return strcon
		End Try
	End Function

	''' <summary>
	''' String conexion sql server
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function StringConeccionSQLBDAu() As String
		Dim strcon As String = ""
		Try
			strcon += "Data Source="
			strcon += Cl_VariablesGlobales.ServidorSQL
			strcon += ";Initial Catalog="
			strcon += Cl_VariablesGlobales.BaseDatosSql & "AU"
			'Modo de autenticacion windows
			If Cl_VariablesGlobales.ModoAut = 0 Then
				strcon += ";Integrated Security=SSPI"
				'Modo de autenticación sql
			Else
				strcon += ";User Id=" & Cl_VariablesGlobales.UsrSql
				strcon += ";Password=" & Cl_VariablesGlobales.PwdSql
				'strcon += "User Id=Hgi" & ";"
				'strcon += "Password=Hgi" & ";"

			End If
			'Nombre de la aplicacion que invoca el 
			strcon += ";App=" & Cl_Versiones.NombreAplicacionSQL(Cl_VariablesGlobales.IdAplicativo) & "-" & Cl_VariablesGlobales.Usuario.Usuario

			Return strcon
		Catch ex As Exception
			Return strcon
		End Try
	End Function

	Public Shared Function StringConeccionMaster1() As String
		Dim strcon As String = ""
		Try
			strcon += "Data Source="
			strcon += Cl_VariablesGlobales.ServidorSQL
			strcon += ";Initial Catalog="
			strcon += "Master"
			'Modo de autenticacion windows
			If Cl_VariablesGlobales.ModoAut = 0 Then
				strcon += ";Integrated Security=SSPI"
				'Modo de autenticación sql
			Else
				strcon += ";User Id=" & Cl_VariablesGlobales.UsrSql
				strcon += ";Password=" & Cl_VariablesGlobales.PwdSql

			End If
			'Nombre de la aplicacion que invoca el 
			strcon += ";App=" & Cl_Versiones.NombreAplicacionSQL(Cl_VariablesGlobales.IdAplicativo) & "-" & Cl_VariablesGlobales.Usuario.Usuario

			Return strcon
		Catch ex As Exception
			Return strcon
		End Try
	End Function
	Public Shared Function StringConeccionModelo() As String
		Dim strcon As String = ""
		Try
			strcon += "Data Source="
			strcon += Cl_VariablesGlobales.ServidorModelo
			strcon += ";Initial Catalog="
			strcon += Cl_VariablesGlobales.BaseDatosModelo & ";"

			'Modo de autenticacion windows
			If Cl_VariablesGlobales.ModoAutModelo = 0 Then
				strcon += ";Integrated Security=SSPI"
				'Modo de autenticación sql
			Else
				strcon += ";User Id=" & Cl_VariablesGlobales.UsrSql
				strcon += ";Password=" & Cl_VariablesGlobales.PwdSql & vbCrLf

				'strcon += ";User Id=Hgi"
				'strcon += ";Password=Hgi"

			End If
			'Nombre de la aplicacion que invoca el 
			'strcon += "App=" & Cl_Versiones.NombreAplicacionSQL(Cl_VariablesGlobales.IdAplicativo) & "-" & Cl_VariablesGlobales.Usuario.Usuario & ";"

			Return strcon
		Catch ex As Exception
			Return strcon
		End Try
	End Function
	Public Shared Function StringConeccionWap() As String
		Dim strcon As String = ""
		Try
			strcon += "Data Source="
			'strcon += Cl_VariablesGlobales.ServidorSQL
			strcon += Cl_FuncionesBD.GetEmpresaCampoString("StrServidorRemoto")
			strcon += ";Initial Catalog="
			'strcon += Cl_VariablesGlobales.BaseDatosSql & ";"
			strcon += Cl_FuncionesBD.GetEmpresaCampoString("StrBdRemota") & ";"
			'Modo de autenticacion windows
			If Cl_FuncionesBD.GetEmpresaCampoByte("IntModoAutRemoto") = 0 Then
				strcon += "Integrated Security=SSPI;"
				'Modo de autenticación sql
			Else
				strcon += "User Id=" & Cl_FuncionesBD.GetEmpresaCampoString("StrUsrRemoto") & ";"
				strcon += "Password=" & Cl_FuncionesBD.GetEmpresaCampoString("StrPwdRemoto") & ";"

			End If
			'Nombre de la aplicacion que invoca el 
			strcon += "App=" & Cl_Versiones.NombreAplicacionSQL(Cl_VariablesGlobales.IdAplicativo) & "-" & Cl_VariablesGlobales.Usuario.Usuario & ";"

			Return strcon
		Catch ex As Exception
			Return strcon
		End Try
	End Function
#End Region

	''' <summary>
	''' Constructor general de la clase
	''' </summary>
	''' <remarks></remarks>
	Sub New()
		StringConnSQL = StringConeccionSQL()
		objconexionSQL.ConnectionString = StringConnSQL
		stringconnOLEDB = StringConeccionCia(Cl_VariablesGlobales.rutaBaseCompania)
		objconexionOLEDB.ConnectionString = stringconnOLEDB


	End Sub

	Sub New(ByVal obj_variables_globales As ObjVariablesGlobales)
		Try
			If Not IsNothing(obj_variables_globales) Then
				Try
					CerrarConexionSQL()
				Catch ex As Exception
				End Try

				objconexionSQL.ConnectionString = StringConeccionSQL(obj_variables_globales)
				'StringConnSQL = StringConeccionSQL()
				'objconexionSQL.ConnectionString = StringConnSQL
				stringconnOLEDB = StringConeccionCia(obj_variables_globales.rutaBaseCompania)
				objconexionOLEDB.ConnectionString = stringconnOLEDB
			Else
				Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
				'Throw New ApplicationException("Variables Globales NULL - Cl_EjecutarSQL")
			End If
		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Sub

	''' <summary>
	''' Constructor según tipo de operacion si con archivo de compañias o base de datos
	''' </summary>
	''' <param name="tipo">0=Base de datos Modelo;1=Base de datos sql; 2 =Base de datos access; 3=Base de datos Wap; 4=Base de datos Master</param>
	''' <remarks></remarks>
	Sub New(ByVal tipo As Integer)
		Select Case tipo
			Case 0
				StringConnSQL = StringConeccionModelo()
				objconexionSQL.ConnectionString = StringConnSQL
			Case 1
				StringConnSQL = StringConeccionSQL()
				objconexionSQL.ConnectionString = StringConnSQL
			Case 2
				stringconnOLEDB = StringConeccionCia(Cl_VariablesGlobales.rutaBaseCompania)
				objconexionOLEDB.ConnectionString = stringconnOLEDB
			Case 3
				StringConnSQL = StringConeccionWap()
				objconexionSQL.ConnectionString = StringConnSQL
			Case 4
				StringConnSQL = StringConeccionMaster1()
				objconexionSQL.ConnectionString = StringConnSQL

			Case 5
				StringConnSQL = StringConeccionSQLBDAu()
				objconexionSQL.ConnectionString = StringConnSQL
		End Select
	End Sub

#Region "Operaciones OLEDB"
	''' <summary>
	''' Abre conexíon OleDb
	''' </summary>
	''' <remarks></remarks>
	Public Function AbrirConexionOLDB() As Boolean
		Try
			If Me.objconexionOLEDB.State.Equals(ConnectionState.Closed) Then
				objconexionOLEDB.Open()
				Return True
			End If
		Catch ex As Exception
			Return False
		End Try
	End Function
	''' <summary>
	''' Cierra conexion OLeDB
	''' </summary>
	''' <remarks></remarks>
	Public Function CerrarConexionOLEDB() As Boolean
		Try
			If Me.objconexionOLEDB.State.Equals(ConnectionState.Open) Then
				objconexionOLEDB.Close()
				Return True
			End If
		Catch ex As Exception
			Return False
		End Try
	End Function

	''' <summary>
	''' Ejecuta una sentencia sql OLEDB
	''' </summary>
	''' <param name="sql"></param>
	''' <returns>Retorno "OK" si ejecuto bien sin lo el mensaje del error</returns>
	''' <remarks></remarks>
	Public Function EjecutarSqlOldb(ByVal sql As String) As String
		Try
			objconexionOLEDB.Open()

			commandoOLEDB.Connection = objconexionOLEDB
			commandoOLEDB.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoOLEDB.CommandText = sql
			commandoOLEDB.ExecuteNonQuery()
			objconexionOLEDB.Close()
			Return "OK"
		Catch ex As Exception
			objconexionOLEDB.Close()
			Return ex.Message
		End Try
	End Function

	''' <summary>
	''' Select con OLEDB
	''' </summary>
	''' <param name="sql">String sql con la respectiva instrucción</param>
	''' <returns>Un Datatable con el conjunto de datos requerido</returns>
	''' <remarks></remarks>
	Public Function SelectSqlOLEDB(ByVal sql As String) As DataTable
		Try
			objconexionOLEDB.Open()
			commandoOLEDB.Connection = objconexionOLEDB
			commandoOLEDB.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoOLEDB.CommandText = sql
			commandoOLEDB.CommandType = CommandType.Text
			daOLDB = New OleDbDataAdapter(commandoOLEDB)
			dt.Clear()
			daOLDB.Fill(dt)
			objconexionOLEDB.Close()
			Return dt
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			objconexionOLEDB.Close()
			Return dt
		End Try
	End Function

	''' <summary>
	''' Select con OLDB
	''' </summary>
	''' <param name="sql">String con sentencia SQL</param>
	''' <param name="ndtaset">Nombre del DataSet</param>
	''' <returns>DataSet</returns>
	''' <remarks></remarks>
	Public Function SelectSqlDataSetOLEDB(ByVal sql As String, ByVal ndtaset As String) As DataSet

		Try
			objconexionOLEDB.Open()
			commandoOLEDB.Connection = objconexionOLEDB
			commandoOLEDB.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoOLEDB.CommandText = sql
			commandoOLEDB.CommandType = CommandType.Text
			daOLDB = New OleDbDataAdapter(commandoOLEDB)
			ds.Clear()
			daOLDB.Fill(ds, "TB1")
			objconexionOLEDB.Close()
			LlenarDatos(ndtaset)
			Return ds
		Catch ex As Exception
			objconexionOLEDB.Close()
			Return ds
		End Try
	End Function


	''' <summary>
	''' Actualiza los datos de un dataset
	''' </summary>
	''' <param name="ds">Dataset</param>
	''' <param name="ntabla">nombre de la tabla</param>
	''' <returns>String OK ejecto bien, si no el mensaje de ejecución</returns>
	''' <remarks></remarks>
	Public Function ActualizarDatosDataSetOLDB(ByVal ds As DataSet, ByVal ntabla As String) As String
		Try
			Dim cmdejecucion As New OleDbCommandBuilder(daOLDB)
			daOLDB.Update(ds, ntabla)
			Return "OK"
		Catch ex As Exception
			Return ex.Message

		End Try

	End Function

	Public Function SelectSqlOLDBInt(ByVal sql As String) As Integer
		Try
			Dim nreg As Integer = 0
			AbrirConexionOLDB()
			commandoOLEDB.Connection = objconexionOLEDB
			commandoOLEDB.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoOLEDB.CommandText = sql
			commandoOLEDB.CommandType = CommandType.Text
			nreg = commandoOLEDB.ExecuteScalar()
			CerrarConexionOLEDB()
			Return nreg
		Catch ex As Exception
			objconexionOLEDB.Close()
			Return 0
		End Try
	End Function

	Public Function SelectSqlTipoDatoOLDB(ByVal sql As String) As String
		Try
			AbrirConexionOLDB()
			commandoOLEDB.Connection = objconexionOLEDB
			commandoOLEDB.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoOLEDB.CommandText = sql
			commandoOLEDB.CommandType = CommandType.Text
			daOLDB = New OleDbDataAdapter(commandoOLEDB)
			ds.Clear()
			daOLDB.Fill(ds, "TB1")
			LlenarDatos("TB1")
			objconexionOLEDB.Close()
			Return datos(1).tipodato
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			CerrarConexionSQL()
			Return ""
		End Try
	End Function

	''' <summary>
	''' Actualiza el dataset con el da y ds activos
	''' </summary>
	''' <param name="ntabla">Nombre de la tabla en el dataset</param>
	''' <returns>String OK=Exitosos o mensaje de error</returns>
	''' <remarks></remarks>
	Public Function ActualizarDatosDataSetOldb(ByVal ntabla As String) As String
		Try
			Dim cmdejecucion As New OleDbCommandBuilder(daOLDB)
			daOLDB.Update(ds, ntabla)
			Return "OK"
		Catch ex As Exception
			Return ex.Message
		End Try

	End Function

	Public Function SelectSqlStringOLDB(ByVal sql As String) As String
		Try
			Dim str As String = ""
			Dim result As New Object
			AbrirConexionOLDB()
			commandoOLEDB.Connection = objconexionOLEDB
			commandoOLEDB.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoOLEDB.CommandText = sql
			commandoOLEDB.CommandType = CommandType.Text
			commandoOLEDB.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			result = commandoOLEDB.ExecuteScalar()
			If IsDBNull(result) Then
				str = ""
			Else
				str = result
			End If
			CerrarConexionOLEDB()
			Return str

		Catch ex As Exception
			objconexionOLEDB.Close()
			Cl_Funciones.DesplegarError(ex)
			Return ""
		End Try
	End Function



#End Region

#Region "Operaciones SQL"

	''' <summary>
	''' Abre conexíon SQL
	''' </summary>
	''' <remarks></remarks>
	Public Function AbrirConexionSQL(ByVal PMensaje As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim TiempoConexion As Integer = Cl_VariablesGlobales.TiempoConexion
		Dim BaseDatosSql As String = Cl_VariablesGlobales.BaseDatosSql
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			TiempoConexion = obj_variables_globales.TiempoConexion
			BaseDatosSql = obj_variables_globales.BaseDatosSql
		End If


		Try
			If Me.objconexionSQL.State.Equals(ConnectionState.Closed) Then
				objconexionSQL.Open()
				commandoSQL.Connection = objconexionSQL
				commandoSQL.CommandTimeout = TiempoConexion
				commandoSQL.CommandText = "SET dateformat ymd SET LANGUAGE spanish"
				commandoSQL.ExecuteNonQuery()
				'VersionSql = objconexionSQL.ServerVersion
				'Cl_VariablesGlobales.NroConexionesAbiertas += 1
			Else

			End If
			Return True

		Catch ex As Exception
			'If IdAplicativo < 23 Then
			'	Cl_Funciones.PararBarraProgreso()
			'End If
			'If BaseDatosSql <> "" And PMensaje Then
			'	Try
			'		If IdAplicativo < 23 Then
			'			Cl_Funciones.DesplegarErrorConexion(objconexionSQL.ConnectionString, ex.Message)
			'		Else
			'			Throw New ApplicationException(String.Format("{0} - {1}", objconexionSQL.ConnectionString, ex.Message))
			'		End If

			'	Catch ex1 As Exception
			'		If IdAplicativo < 23 Then
			'			Return False
			'		Else
			'			Throw New ApplicationException(String.Format("{0} - {1}", objconexionSQL.ConnectionString, ex.Message))
			'		End If
			'	End Try

			'End If
			'Return False
			Throw New ApplicationException(String.Format("{0} - {1}", objconexionSQL.ConnectionString, ex.Message), ex.InnerException)
		End Try
	End Function


	''' <summary>
	''' Cierra conexion SQL
	''' </summary>
	''' <remarks></remarks>
	Public Function CerrarConexionSQL(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Try
			If Me.objconexionSQL.State.Equals(ConnectionState.Open) Then
				objconexionSQL.Close()
				Try
					Cl_VariablesGlobales.NroConexionesCerradas += 1
				Catch ex As Exception
					Cl_VariablesGlobales.NroConexionesCerradas = 0
				End Try
			End If
			Return True
		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
			'Return False
		End Try
	End Function
	Public Function CerrarConexionModelo() As Boolean
		Try
			If Me.objconexionSQL.State.Equals(ConnectionState.Open) Then
				objconexionSQL.Close()
				Cl_VariablesGlobales.NroConexionesCerradas += 1
			End If
			Return True
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			'Return False
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Function

	''' <summary>
	''' Comienza una transacción en base a la conexion abierta.
	''' Todo lo que se ejecute luego de esta ionvocación estará 
	''' dentro de una tranasacción.
	''' </summary>
	Public Sub ComenzarTransaccion()
		Try
			If Me.TransaccionSQL Is Nothing Then
				AbrirConexionSQL(True)
				Me.TransaccionSQL = Me.objconexionSQL.BeginTransaction()
				Fallo = False
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub FinalizarTransaccion()
		Try
			If Fallo Then
				CancelarTransaccion()
			Else
				ConfirmarTransaccion()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Cancela la ejecución de una transacción.
	''' Todo lo ejecutado entre ésta invocación y su 
	''' correspondiente <c>ComenzarTransaccion</c> será perdido.
	''' </summary>
	''' <remarks></remarks>
	Public Sub CancelarTransaccion()

		Try
			If Not Me.TransaccionSQL Is Nothing Then
				Me.TransaccionSQL.Rollback()
				CerrarConexionSQL()
			End If
		Catch ex As Exception
			CerrarConexionSQL()
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Confirma todo los comandos ejecutados entre el <c>ComanzarTransaccion</c>
	''' y ésta invocación.
	''' </summary>
	Public Sub ConfirmarTransaccion()
		Try
			If Not Me.TransaccionSQL Is Nothing Then
				Me.TransaccionSQL.Commit()
				Me.TransaccionSQL = Nothing
				CerrarConexionSQL()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Ejecuta una sentencia sql SQL
	''' </summary>
	''' <param name="Psql"></param>
	''' <param name="PMensaje"></param>
	''' <returns>Retorno "OK" si ejecuto bien sin lo el mensaje del error</returns>
	''' <remarks></remarks>
	Public Function EjecutarSql(ByVal Psql As String, Optional ByVal PMensaje As Boolean = False, Optional ByRef PCodError As Integer = 0, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Try
			Dim TiempoConexion As Integer = Cl_VariablesGlobales.TiempoConexion
			If Not IsNothing(obj_variables_globales) Then
				TiempoConexion = obj_variables_globales.TiempoConexion
			End If
			AbrirConexionSQL(True, obj_variables_globales)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = TiempoConexion
			commandoSQL.CommandText = Psql
			commandoSQL.ExecuteNonQuery()
			CerrarConexionSQL()
			Return "OK"
		Catch ex As Exception
			Dim Mensaje As String
			objconexionSQL.Close()
			Mensaje = Cl_FuncionesTexto.quitarSaltosLinea(ex.Message, "")
			If PMensaje Then
				Cl_FuncionesForms.MensajeCritico(Mensaje)
			End If
			PCodError = ex.GetHashCode()



			Return Mensaje
		End Try
	End Function

	Public Sub EjecutarSqlRegistros(ByVal Psql As String, ByRef PMensaje As String, ByRef PCodError As Integer, ByRef PRegistros As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			Dim TiempoConexion As Integer = Cl_VariablesGlobales.TiempoConexion
			If Not IsNothing(obj_variables_globales) Then
				TiempoConexion = obj_variables_globales.TiempoConexion
			End If
			AbrirConexionSQL(True, obj_variables_globales)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = TiempoConexion
			commandoSQL.CommandText = Psql
			PRegistros = commandoSQL.ExecuteNonQuery()
			CerrarConexionSQL()
			PMensaje = "OK"
			PCodError = 0



		Catch ex As Exception
			objconexionSQL.Close()

			PCodError = Err.Number
			PMensaje = Cl_FuncionesTexto.quitarSaltosLinea(Err.Description, "")





		End Try
	End Sub

	''' <summary>
	''' Ejecuta una sentencia sql de una transaccion 
	''' </summary>
	''' <param name="sql"></param>
	''' <returns>Retorno "OK" si ejecuto bien sin lo el mensaje del error</returns>
	''' <remarks></remarks>
	Public Function EjecutarSqlTran(ByVal sql As String, Optional ByVal PMensaje As Boolean = False) As String
		Try
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.Transaction = TransaccionSQL

			commandoSQL.CommandText = sql
			commandoSQL.ExecuteNonQuery()

			'CerrarConexionSQL()
			Return "OK"
		Catch ex As Exception
			Fallo = True
			If PMensaje Then
				Cl_Funciones.DesplegarError(ex)
			End If
			Return ex.Message
		End Try
	End Function

	''' <summary>
	''' Select con SQL
	''' </summary>
	''' <param name="sql">String sql con la respectiva instrucción</param>
	''' <returns>Un Datatable con el conjunto de datos requerido</returns>
	''' <remarks></remarks>
	Public Function SelectSql(ByVal sql As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable

		'Validacion Happgi
		Dim TiempoConexion As Integer = Cl_VariablesGlobales.TiempoConexion
		If Not IsNothing(obj_variables_globales) Then
			TiempoConexion = obj_variables_globales.TiempoConexion
		End If

		If AbrirConexionSQL(True, obj_variables_globales) Then
			Try
				commandoSQL.Connection = objconexionSQL
				commandoSQL.CommandTimeout = TiempoConexion
				commandoSQL.CommandText = "SET dateformat ymd " & vbCrLf & sql
				commandoSQL.CommandType = CommandType.Text
				da = New SqlDataAdapter(commandoSQL)
				dt.Reset()
				da.Fill(dt)
				CerrarConexionSQL(obj_variables_globales)
				Return dt

			Catch ex As Exception
				' ojo 
				'Cl_Funciones.DesplegarError(ex)
				CerrarConexionSQL(obj_variables_globales)
				Throw New ApplicationException(ex.Message, ex.InnerException)
			End Try
		Else
			Return dt
		End If
	End Function

	''' <summary>
	''' Función que devuelve un solo dato como string
	''' </summary>
	''' <param name="sql">sql</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SelectSqlString(ByVal sql As String, Pmensaje As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Object
		'Validacion Happgi
		Dim TiempoConexion As Integer
		If Not IsNothing(obj_variables_globales) Then
			TiempoConexion = obj_variables_globales.TiempoConexion
		Else
			TiempoConexion = Cl_VariablesGlobales.TiempoConexion
		End If

		Try
			Dim str As Object
			AbrirConexionSQL(Pmensaje, obj_variables_globales)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = TiempoConexion
			commandoSQL.CommandText = "SET dateformat ymd " & sql
			commandoSQL.CommandType = CommandType.Text
			str = commandoSQL.ExecuteScalar
			CerrarConexionSQL(obj_variables_globales)
			Return str

		Catch ex As SqlClient.SqlException
			CerrarConexionSQL(obj_variables_globales)
			'Cl_Funciones.DesplegarError(ex)
			Return "Error"
		Catch ex As Exception
			CerrarConexionSQL(obj_variables_globales)
			'  Cl_Funciones.DesplegarError(ex)
			Return ""
		End Try
	End Function

	''' <summary>
	''' Select con SQl
	''' </summary>
	''' <param name="sql">String con sentencia SQL</param>
	''' <param name="ndtaset">Nombre del DataSet</param>
	''' <returns>DataSet</returns>
	''' <remarks></remarks>
	Public Function SelectSqlDataSet(ByVal sql As String, ByVal ndtaset As String, Optional ByVal Pmensaje As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataSet
		Try

			'Validacion Happgi
			Dim TiempoConexion As Integer = Cl_VariablesGlobales.TiempoConexion
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			If Not IsNothing(obj_variables_globales) Then
				TiempoConexion = obj_variables_globales.TiempoConexion
				IdAplicativo = Cl_VariablesGlobales.IdAplicativo
			End If

			If IdAplicativo = 10 Or IdAplicativo = 11 Or (IdAplicativo >= 23 And IdAplicativo < 30) Then
				Pmensaje = False
				Cl_VariablesGlobales.BarraProgresoMostrarTiempo = False
			End If

			AbrirConexionSQL(True, obj_variables_globales)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = TiempoConexion
			commandoSQL.CommandText = sql
			commandoSQL.CommandType = CommandType.Text
			da = New SqlDataAdapter(commandoSQL)
			ds.Clear()
			da.Fill(ds, ndtaset)
			LlenarDatos(ndtaset)
			CerrarConexionSQL(obj_variables_globales)
			Return ds
		Catch ex As Exception
			'Se realiza la validación para saber el proceso de donde los estan llamado
			'True=ERP y False=HGINetCrons
			'If Cl_VariablesGlobales.BarraProgresoMostrarTiempo Then
			'	Cl_Funciones.PararBarraProgreso()
			'	If Pmensaje Then
			'		Cl_Funciones.DesplegarError(ex)
			'	Else
			'		Cl_Funciones.DesplegarError(ex)

			'	End If
			'End If

			'CerrarConexionSQL()
			'Return ds
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Function

	''' <summary>
	''' Función de bilding sourse
	''' </summary>
	''' <param name="sql"></param>
	''' <param name="ndtaset"></param>
	''' <param name="ds2"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SelectSqlBindingSourse(ByVal sql As String, ByVal ndtaset As String, ByVal ds2 As DataSet) As BindingSource
		Dim bs1 As BindingSource = New BindingSource
		Try
			AbrirConexionSQL(True)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.CommandText = sql
			commandoSQL.CommandType = CommandType.Text
			da = New SqlDataAdapter(commandoSQL)
			ds2.Clear()
			da.Fill(ds2, ndtaset)
			bs1.DataSource = ds2
			bs1.DataMember = ndtaset
			Return bs1
			CerrarConexionSQL()
		Catch ex As Exception
			CerrarConexionSQL()
			Return bs1
		End Try
	End Function

	''' <summary>
	''' Actualiza los datos de el datase ds
	''' </summary>
	''' <param name="ds">Dataset</param>
	''' <param name="ntabla">nombre de la tabla</param>
	''' <returns>String OK ejecto bien, si no el mensaje de ejecución</returns>
	''' <remarks></remarks>
	Public Function ActualizarDatosDataSet(ByVal ds As DataSet, ByVal ntabla As String) As String
		Try
			Cursor.Current = Cursors.WaitCursor
			Dim cmdejecucion As New SqlCommandBuilder(da)
			cmdejecucion.ConflictOption = ConflictOption.OverwriteChanges


			da.Update(ds, ntabla)

			CerrarConexionSQL()
			Return "OK"
		Catch ex As System.Data.DBConcurrencyException
			CerrarConexionSQL()
			Cursor.Current = Cursors.Default
			Cl_FuncionesForms.MensajeCritico("Debe Cargar los datos antes de Actualizarlos")
			Return ex.Message
		Catch ex As Exception
			CerrarConexionSQL()
			Cursor.Current = Cursors.Default
			Return ex.Message
		End Try

	End Function
	Public Function ActualizarDatosDataSetOrden(ByVal ds As DataSet, ByVal ntabla As String) As String
		Dim table As DataTable = ds.Tables(ntabla)





		Try
			Dim cmdejecucion As New SqlCommandBuilder(da)


			'da.Update(ds, ntabla)
			' First process deletes.
			da.Update(table.Select(Nothing, Nothing, DataViewRowState.Deleted))

			' Next process updates.
			da.Update(table.Select(Nothing, Nothing, DataViewRowState.ModifiedCurrent))

			' Finally, process inserts.
			da.Update(table.Select(Nothing, Nothing, DataViewRowState.Added))

			CerrarConexionSQL()
			Return "OK"
		Catch ex As Exception
			CerrarConexionSQL()
			Return ex.Message
		End Try

	End Function

	''' <summary>
	''' Actualiza el dataset con el da y ds activos
	''' </summary>
	''' <param name="ntabla">Nombre de la tabla en el dataset</param>
	''' <returns>String OK=Exitosos o mensaje de error</returns>
	''' <remarks></remarks>
	Public Function ActualizarDatosDataSet2(ByVal ntabla As String, Optional ByVal Pmensaje As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Try
			Cursor.Current = Cursors.WaitCursor
			Dim cmdejecucion As New SqlCommandBuilder(da)

			Try
				da.Update(ds, ntabla)
			Catch ex As Exception
				ds.AcceptChanges()
			End Try

			CerrarConexionSQL(obj_variables_globales)
			Cursor.Current = Cursors.Default
			Return "OK"

		Catch ex As Exception

			CerrarConexionSQL(obj_variables_globales)
			Cursor.Current = Cursors.Default
			If Pmensaje Then
				'Cl_Funciones.DesplegarError(ex)
				Throw New ApplicationException(ex.Message, ex.InnerException)
			End If
			'Return ex.Message
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Function

	''' <summary>
	''' Ejecutar un Store procedure sin parametros
	''' </summary>
	''' <param name="sp">Nombre Strore Procedure</param>
	''' <returns>String = OK si ejecuto bien sino el mensaje del error</returns>
	''' <remarks></remarks>
	Public Function EjecutarSp(ByVal sp As String) As String
		Try
			AbrirConexionSQL(True)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.CommandType = CommandType.StoredProcedure
			commandoSQL.CommandText = sp
			commandoSQL.ExecuteNonQuery()
			CerrarConexionSQL()
			Return "OK"
			CerrarConexionSQL()
		Catch ex As Exception
			CerrarConexionSQL()
			Return ex.Message
		End Try
	End Function


	''' <summary>
	''' Ejecutar un Store procedure sin parametros
	''' </summary>
	''' <param name="sp">Nombre Strore Procedure</param>
	''' <param name="parametros">Arrar de parámetros</param>
	''' <returns>String = OK si ejecuto bien sino el mensaje del error</returns>
	''' <remarks></remarks>
	Public Function EjecutarSp(ByVal sp As String, ByVal parametros() As SqlParameter) As String
		Try
			AbrirConexionSQL(True)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.CommandType = CommandType.StoredProcedure
			commandoSQL.CommandText = sp
			For Each parametro As SqlParameter In parametros
				commandoSQL.Parameters.Add(parametro)
			Next
			commandoSQL.ExecuteNonQuery()
			CerrarConexionSQL()
			Return "OK"
			'CerrarConexionSQL()
		Catch ex As Exception
			CerrarConexionSQL()
			Return ex.Message
		End Try
	End Function


	''' <summary>
	''' Ejecuta Store proceduro con parametros
	''' </summary>
	''' <param name="sp">Nombre Store Procedure</param>
	''' <param name="parametros">Vector de Parámetros</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SQLDataTableSp(ByVal sp As String, ByVal parametros() As SqlParameter) As DataTable
		Try
			AbrirConexionSQL(True)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.CommandType = CommandType.StoredProcedure
			commandoSQL.CommandText = sp
			For Each parametro As SqlParameter In parametros
				commandoSQL.Parameters.Add(parametro)
			Next
			da = New SqlDataAdapter(commandoSQL)
			dt.Clear()
			da.Fill(dt)
			CerrarConexionSQL()
			Return dt
		Catch ex As Exception
			CerrarConexionSQL()
			Return dt
		End Try

	End Function

	''' <summary>
	''' Procedimiento que lleva los los nombres de los campos del dataset a un matriz en cada posicion del campo
	''' </summary>
	''' <remarks></remarks>
	Private Sub LlenarDatos(ByVal ntabla As String)
		Dim nroregistros As Integer
		Dim i As Integer = 0
		nroregistros = ds.Tables(ntabla).Columns.Count
		ReDim datos(nroregistros)
		For i = 0 To nroregistros - 1
			datos(i + 1).posicion = i + 1
			datos(i + 1).nombre = ds.Tables(ntabla).Columns.Item(i).ColumnName
			datos(i + 1).tipodato = ds.Tables(ntabla).Columns.Item(i).DataType.Name
		Next
	End Sub

	''' <summary>
	''' Devuelve el tipo de dato del primer campo del select
	''' </summary>
	''' <param name="sql">select</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SelectSqlTipoDato(ByVal sql As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Try

			Dim TiempoConexion As Integer = Cl_VariablesGlobales.TiempoConexion
			If Not IsNothing(obj_variables_globales) Then
				TiempoConexion = obj_variables_globales.TiempoConexion
			End If

			AbrirConexionSQL(True, obj_variables_globales)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = TiempoConexion
			commandoSQL.CommandText = sql
			commandoSQL.CommandType = CommandType.Text
			commandoSQL.CommandTimeout = 0

			da = New SqlDataAdapter(commandoSQL)
			ds.Clear()
			da.Fill(ds, "TB1")
			LlenarDatos("TB1")
			CerrarConexionSQL(obj_variables_globales)
			Return datos(1).tipodato
		Catch ex As Exception
			'        Cl_Funciones.DesplegarError(ex)
			CerrarConexionSQL(obj_variables_globales)
			Return ""
		End Try
	End Function


	Public Function SelectSqlDataSet2(ByVal sql As String, ByVal ndtaset As String, ByVal ntabla As String) As DataSet
		Try
			AbrirConexionSQL(True)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.CommandText = sql
			commandoSQL.CommandType = CommandType.Text
			da = New SqlDataAdapter(commandoSQL)
			ds.Clear()
			da.Fill(ds, ndtaset)
			LlenarDatos2(ndtaset, ntabla)
			CerrarConexionSQL()
			Return ds
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			CerrarConexionSQL()
			Return ds
		End Try
	End Function

	Private Sub LlenarDatos2(ByVal ndtaset As String, ByVal ntabla As String)
		Dim nroregistros As Integer
		Dim i As Integer = 0
		Dim vpropiedad As Object
		Dim sql As String = ""
		'llenar tabla de esquema
		sql = "SELECT * FROM Information_Schema.Columns WHERE TABLE_NAME ='" & ntabla & "'"
		commandoSQL.CommandText = sql
		Dim da3 As New SqlDataAdapter(commandoSQL)
		table.Clear()
		da3.Fill(table)
		CerrarConexionSQL()
		nroregistros = ds.Tables(ndtaset).Columns.Count
		ReDim datos(nroregistros)
		For i = 0 To nroregistros - 1
			datos(i + 1).posicion = i + 1
			datos(i + 1).nombre = ds.Tables(ndtaset).Columns.Item(i).ColumnName
			datos(i + 1).tipodato = ds.Tables(ndtaset).Columns.Item(i).DataType.Name
			vpropiedad = table.Rows(i).Item(5)


			If TypeOf vpropiedad Is DBNull Then

			Else

				Select Case vpropiedad

					Case "(0)"
						vpropiedad = 0
					Case "('0')"
						vpropiedad = "0"
					Case "(getdate())"
						vpropiedad = Now
					Case "('admin')"
						vpropiedad = "admin"
					Case "(1)"
						vpropiedad = 1
					Case "('01')"
						vpropiedad = "01"

						'Case Else
						'   vpropiedad = ds.Tables(ndtaset).Columns.Item(i).DefaultValue
				End Select
			End If

			ds.Tables(ndtaset).Columns.Item(i).DefaultValue = vpropiedad
		Next
	End Sub

	''' <summary>
	''' Instancias de Sql Server en red
	''' </summary>
	''' <returns>Datatable con los datos</returns>
	''' <remarks></remarks>
	Public Shared Function InstanciasSqlServer() As DataTable
		Dim instance As SqlDataSourceEnumerator = SqlDataSourceEnumerator.Instance
		Dim table As System.Data.DataTable = instance.GetDataSources()
		Return table
	End Function

	''' <summary>
	''' Actualiza datos de varias tablas
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function ActualizarDatosVariasTablas(Optional ByVal PBufer As Integer = 20, Optional ByVal Mensaje As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Try
			If ds.HasChanges Then
				Cursor.Current = Cursors.WaitCursor
				'Dim cmdBuilder As SqlCommandBuilder

				AbrirConexionSQL(True, obj_variables_globales)

				'da.UpdateBatchSize = PBufer


				Dim s As String
				s = SqlUpdate.CommandText
				da.UpdateCommand = SqlUpdate
				da.DeleteCommand = SqlDelete
				da.InsertCommand = SqlInsert
				SqlUpdate.Connection = objconexionSQL
				SqlDelete.Connection = objconexionSQL
				SqlInsert.Connection = objconexionSQL

				da.DeleteCommand.UpdatedRowSource = UpdateRowSource.None
				da.UpdateCommand.UpdatedRowSource = UpdateRowSource.None
				da.InsertCommand.UpdatedRowSource = UpdateRowSource.None


				'cmdBuilder = New SqlCommandBuilder(da)


				da.Fill(ds)

				'ds.AcceptChanges()
				'ds.Tables("TB1").AcceptChanges()
				da.Update(ds, "TB1")
				ds.Tables("TB1").AcceptChanges()

				CerrarConexionSQL(obj_variables_globales)

			End If
			Return "OK"
			Cursor.Current = Cursors.Default
		Catch ex As System.Data.DBConcurrencyException
			Cursor.Current = Cursors.Default
			'753829 - Cuando es por ensamble el proceso de inventario este mensaje no es necesario
			If Mensaje = True Then
				'Cl_FuncionesForms.MensajeCritico("Debe Cargar los datos antes de Actualizarlos")
				Throw New ApplicationException("Debe Cargar los datos antes de Actualizarlos")
			End If
			'Cl_Funciones.DesplegarError(ex)

			Return ex.Message

		Catch ex As Exception
			Cursor.Current = Cursors.Default
			'Cl_Funciones.DesplegarError(ex)
			'Return ex.Message
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Function

	''' <summary>
	''' Actualiza datos de varias tablas especificando cuales acciones generar
	''' </summary>
	''' <param name="Insert"></param>
	''' <param name="Update"></param>
	''' <param name="delete"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function ActualizarDatosVariasTablas(ByVal Insert As Boolean, ByVal Update As Boolean, ByVal delete As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Try
			If ds.HasChanges Then
				Cursor.Current = Cursors.WaitCursor
				Dim cmdejecucion As New SqlCommandBuilder(da)
				If Insert Then
					Try
						AbrirConexionSQL(True, obj_variables_globales)
						da.InsertCommand = SqlInsert
						SqlInsert.Connection = objconexionSQL
						da.Fill(ds)
						da.Update(ds, "tb1")
						CerrarConexionSQL(obj_variables_globales)
					Catch ex As Exception
						da.Update(ds, "tb1")
					End Try

				Else
					da.Update(ds, "tb1")
				End If

				If Update Then
					AbrirConexionSQL(True, obj_variables_globales)
					da.UpdateCommand = SqlUpdate
					SqlUpdate.Connection = objconexionSQL
					da.Fill(ds)
					da.Update(ds, "tb1")
					CerrarConexionSQL(obj_variables_globales)
				Else
					da.Update(ds, "tb1")
				End If

				If delete Then
					AbrirConexionSQL(True, obj_variables_globales)
					da.DeleteCommand = SqlDelete
					SqlDelete.Connection = objconexionSQL
					da.Fill(ds)
					da.Update(ds, "tb1")
					CerrarConexionSQL(obj_variables_globales)
				Else
					da.Update(ds, "tb1")
				End If
			End If
			Cursor.Current = Cursors.Default
			Return "OK"
		Catch ex As Exception
			CerrarConexionSQL(obj_variables_globales)
			Cursor.Current = Cursors.Default
			Return ex.Message
		End Try

	End Function

	''' <summary>
	''' Devuelve un dataview para solo consultas
	''' </summary>
	''' <param name="sql">String Sql</param>
	''' <param name="ndtaset">Nombre de la tabla o dataset</param>
	''' <returns>Dataview</returns>
	''' <remarks></remarks>
	Public Function SelectSqlDataView(ByVal sql As String, ByVal ndtaset As String) As DataView
		Try
			AbrirConexionSQL(True)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.CommandText = sql
			commandoSQL.CommandType = CommandType.Text
			da = New SqlDataAdapter(commandoSQL)
			ds.Clear()
			dv = Nothing
			da.Fill(ds, ndtaset)
			dv = ds.Tables(ndtaset).DefaultView
			CerrarConexionSQL()
			Return dv
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			CerrarConexionSQL()
			Return dv
		End Try
	End Function

	''' <summary>
	''' Sql de varias tablas
	''' </summary>
	''' <param name="sql"></param>
	''' <param name="ntabla"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SelectSqlDataSetVariasTablas(ByVal sql As String, ByVal ntabla As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataSet
		Try
			AbrirConexionSQL(True, obj_variables_globales)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.CommandText = sql
			commandoSQL.CommandType = CommandType.Text
			da = New SqlDataAdapter(commandoSQL)
			da.Fill(ds, ntabla)
			CerrarConexionSQL(obj_variables_globales)
			Return ds
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			CerrarConexionSQL(obj_variables_globales)
			'Return ds
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Function

	''' <summary>
	''' Grabar id
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GrabarGrid(Optional ByVal PMensaje As Boolean = False) As Boolean
		Dim str As String
		Try
			'Grid.ReCalcularId()
			If Me.ds.HasChanges Then
				str = Me.ActualizarDatosDataSet(Me.ds, "TB1")
				If str = "OK" Then
					'                Cl_FuncionesForms.MensajeSatisfactorio("El registro se guardo con éxito")
					Return True
				Else
					If PMensaje Then
						'Cl_FuncionesForms.MensajeCritico(str)
						Throw New ApplicationException(str)
					End If

					Return False
				End If

			Else
				Return True
			End If
		Catch ex As Exception
			Return False
		End Try
	End Function
	Public Function GrabarGridVariasTablas() As Boolean
		Dim str As String
		Try
			'Grid.ReCalcularId()
			If Me.ds.HasChanges Then
				str = Me.ActualizarDatosVariasTablas()
				If str = "OK" Then
					'                Cl_FuncionesForms.MensajeSatisfactorio("El registro se guardo con éxito")
					Return True
				Else
					'Cl_FuncionesForms.MensajeCritico( str)
					Return False
				End If
			Else
				Return True
			End If
		Catch ex As Exception
			Return False
		End Try
	End Function

	''' <summary>
	''' Verifica si existe un trigger o no
	''' </summary>
	''' <param name="Ntrigger"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function XExisteTrigger(ByVal Ntrigger As String) As Boolean
		Dim result As Object
		Dim sql2 As String = ""
		sql2 = "Select name from sys.triggers where name='" & Ntrigger & "'"
		Try
			AbrirConexionSQL(True)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.CommandText = sql2
			commandoSQL.CommandType = CommandType.Text
			result = commandoSQL.ExecuteScalar()
			CerrarConexionSQL()
			If result = Nothing Then
				Return False
			Else
				Return True
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			CerrarConexionSQL()
			Return False
		End Try
	End Function

	Public Sub AgregarTablaDataSet(ByVal sql As String, ByVal ndtaset As String)
		Try
			AbrirConexionSQL(True)
			commandoSQL.Connection = objconexionSQL
			commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
			commandoSQL.CommandText = sql
			commandoSQL.CommandType = CommandType.Text

			da = New SqlDataAdapter(commandoSQL)
			da.Fill(ds, ndtaset)
			CerrarConexionSQL()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			CerrarConexionSQL()
		End Try
	End Sub

	Public Function SelectSqlJson(ByVal sql As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Dim json As String = String.Empty

		If AbrirConexionSQL(True, obj_variables_globales) Then
			Try
				commandoSQL.Connection = objconexionSQL
				commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
				commandoSQL.CommandText = "SET dateformat ymd " & vbCrLf & sql
				commandoSQL.CommandType = CommandType.Text
				commandoSQL.CommandTimeout = Cl_VariablesGlobales.TiempoConexion
				da = New SqlDataAdapter(commandoSQL)
				dt.Reset()
				da.Fill(dt)
				CerrarConexionSQL(obj_variables_globales)

				json = Newtonsoft.Json.JsonConvert.SerializeObject(dt)
				''Dim datos As DataTable = Newtonsoft.Json.JsonConvert.DeserializeObject(OF DataTable)(json)

				Return json

			Catch ex As Exception
				' ojo 
				'Cl_Funciones.DesplegarError(ex)
				CerrarConexionSQL(obj_variables_globales)
				Throw New ApplicationException(ex.Message, ex.InnerException)
				Return json
			End Try
		Else
			Return json
		End If
	End Function




#End Region

End Class
