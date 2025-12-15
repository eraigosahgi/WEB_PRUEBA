Public Class CL_Permisos
	Public Editar As HgiBoton = New HgiBoton()
	Public Eliminar As HgiBoton = New HgiBoton()
	Public Consultar As HgiBoton = New HgiBoton()
	Public Cancelar As HgiBoton = New HgiBoton()
	Public Anular As HgiBoton = New HgiBoton()
	Public Imprimir As HgiBoton = New HgiBoton()
	Public Gestion As HgiBoton = New HgiBoton()

	''' <summary>
	''' Carga los permisos generales del usuario autenticado
	''' </summary>
	''' <param name="tamano">Numero de permisos a cargar</param>
	''' <param name="Permiso1">1=Editar; 0=ninguno</param>
	''' <param name="Permiso2">1=Eliminar; 0=ninguno</param>
	''' <param name="Permiso3">1=Consultar; 0=ninguno</param>
	''' <param name="Permiso4">1=Cancelar; 0=ninguno</param>
	''' <param name="Permiso5">1=Anular; 0=ninguno</param>
	''' <param name="Permiso6">1=Imprimir; 0=ninguno</param>
	''' <param name="Permiso7">1=Gestion; 0=ninguno</param>
	''' <param name="Popcionid">codigo del Opción</param>
	''' <remarks></remarks>
	Public Sub CargarPermisos(ByVal tamano As Integer, ByVal Permiso1 As Integer, ByVal Permiso2 As Integer, ByVal Permiso3 As Integer, ByVal Permiso4 As Integer, ByVal Permiso5 As Integer, ByVal Permiso6 As Integer, ByVal Permiso7 As Integer, ByVal Popcionid As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim i As Integer = 0

		Try
			tamano -= 1

			Dim ControlesActivar(tamano) As Cl_Versiones.ControlesHgi

			For i = 0 To tamano

				If Permiso1 > 0 Then
					ControlesActivar(i).pcontrol = Editar
					ControlesActivar(i).popcion = Cl_Versiones.AccionFrm.Editar
					Permiso1 = 0
				ElseIf Permiso2 > 0 Then
					ControlesActivar(i).pcontrol = Eliminar
					ControlesActivar(i).popcion = Cl_Versiones.AccionFrm.Eliminar
					Permiso2 = 0
				ElseIf Permiso3 > 0 Then
					ControlesActivar(i).pcontrol = Consultar
					ControlesActivar(i).popcion = Cl_Versiones.AccionFrm.Consultar
					Permiso3 = 0
				ElseIf Permiso4 > 0 Then
					ControlesActivar(i).pcontrol = Cancelar
					ControlesActivar(i).popcion = Cl_Versiones.AccionFrm.Cancelar
					Permiso4 = 0
				ElseIf Permiso5 > 0 Then
					ControlesActivar(i).pcontrol = Anular
					ControlesActivar(i).popcion = Cl_Versiones.AccionFrm.Anular
					Permiso5 = 0
				ElseIf Permiso6 > 0 Then
					ControlesActivar(i).pcontrol = Imprimir
					ControlesActivar(i).popcion = Cl_Versiones.AccionFrm.Imprimir
					Permiso6 = 0
				ElseIf Permiso7 > 0 Then
					ControlesActivar(i).pcontrol = Gestion
					ControlesActivar(i).popcion = Cl_Versiones.AccionFrm.Gestion
					Permiso7 = 0
				End If

			Next


			Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, Popcionid, obj_variables_globales)

		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try



	End Sub

	Public Shared Function GetPermisos(ByVal Popcionid As String, Optional ByVal PConsultar As Integer = 0, Optional ByVal PModificar As Integer = 0, Optional ByVal PCrear As Integer = 0, Optional ByVal PEliminar As Integer = 0, Optional ByVal PAnular As Integer = 0, Optional ByVal PImprimir As Integer = 0, Optional ByVal PGestion As Integer = 0, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim StrSql As String = ""
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		If Not IsNothing(obj_variables_globales) Then
			Usuario = obj_variables_globales.Usuario.Usuario
		End If

		StrSql = "SELECT TblOpcXPerfil.Activado as Consultar" & vbCrLf
		StrSql += ",TblOpcXPerfil.Editar as Editar" & vbCrLf
		StrSql += ",TblOpcXPerfil.Ingresar as Ingresar" & vbCrLf
		StrSql += ",TblOpcXPerfil.Eliminar as Eliminar" & vbCrLf
		StrSql += ",TblOpcXPerfil.Anular as Anular" & vbCrLf
		StrSql += ",TblOpcXPerfil.Imprimir as Imprimir" & vbCrLf
		StrSql += ",TblOpcXPerfil.Gestion as Gestion" & vbCrLf
		StrSql += "FROM TblOpciones" & vbCrLf
		StrSql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
		StrSql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
		StrSql += "WHERE TblUsuariosXPerfil.Usuario='" & Usuario & "'" & vbCrLf
		StrSql += "AND TblUsuariosXPerfil.Activado=1" & vbCrLf
		StrSql += "And TblOpciones.IdOpcion='" & Popcionid & "'" & vbCrLf
		If PConsultar = 1 Then
			StrSql += " And TblOpcXPerfil.Activado=1" & vbCrLf
		End If
		If PModificar = 1 Then
			StrSql += " And TblOpcXPerfil.Editar=1" & vbCrLf
		End If

		If PCrear = 1 Then
			StrSql += " And TblOpcXPerfil.Ingresar=1" & vbCrLf
		End If
		If PEliminar = 1 Then
			StrSql += " And TblOpcXPerfil.Eliminar=1" & vbCrLf
		End If
		If PAnular = 1 Then
			StrSql += "  And TblOpcXPerfil.Anular=1" & vbCrLf
		End If
		If PImprimir = 1 Then
			StrSql += " And TblOpcXPerfil.Imprimir=1" & vbCrLf
		End If
		If PGestion = 1 Then
			StrSql += " And TblOpcXPerfil.Gestion =1" & vbCrLf
		End If
		StrSql += "UNION" & vbCrLf
		StrSql += "SELECT TblOpcXUsuario.Activado as Consultar" & vbCrLf
		StrSql += ",TblOpcXUsuario.Editar as Editar" & vbCrLf
		StrSql += ",TblOpcXUsuario.Ingresar as Ingresar" & vbCrLf
		StrSql += ",TblOpcXUsuario.Eliminar as Eliminar" & vbCrLf
		StrSql += ",TblOpcXUsuario.Anular as Anular" & vbCrLf
		StrSql += ",TblOpcXUsuario.Imprimir as Imprimir" & vbCrLf
		StrSql += ",TblOpcXUsuario.Gestion as Gestion" & vbCrLf
		StrSql += "FROM TblOpcXUsuario" & vbCrLf
		StrSql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
		StrSql += "WHERE Usuario='" & Usuario & "'" & vbCrLf
		StrSql += "AND Activado=1" & vbCrLf
		StrSql += "And TblOpciones.IdOpcion='" & Popcionid & "'"
		If PConsultar = 1 Then
			StrSql += " And TblOpcXUsuario.Activado=1" & vbCrLf
		End If
		If PModificar = 1 Then
			StrSql += " And TblOpcXUsuario.Editar=1" & vbCrLf
		End If

		If PCrear = 1 Then
			StrSql += " And TblOpcXUsuario.Ingresar=1" & vbCrLf
		End If
		If PEliminar = 1 Then
			StrSql += " And TblOpcXUsuario.Eliminar=1" & vbCrLf
		End If
		If PAnular = 1 Then
			StrSql += "  And TblOpcXUsuario.Anular=1" & vbCrLf
		End If
		If PImprimir = 1 Then
			StrSql += " And TblOpcXUsuario.Imprimir=1" & vbCrLf
		End If
		If PGestion = 1 Then
			StrSql += " And TblOpcXUsuario.Gestion =1" & vbCrLf
		End If

		Return StrSql
	End Function
	''' <summary>
	''' Consulta los permisos extras configurados para una transaccion ya sea por usuario o por perfil.
	''' Retorna 1 cuando se tiene el permiso, Retorna 0 cuando no se tiene el permiso,  Retorna -1 cuando no se tiene configurado nada en opciones extra. 
	''' </summary>
	''' <param name="PTransaccion">Transaccion que se quiere consultar los permisos extra</param>
	''' <param name="PConsultar"> 1 para consultar este permiso, 0 para no consultar</param>
	''' <param name="PModificar"> 1 para consultar este permiso, 0 para no consultar</param>
	''' <param name="PCrear"> 1 para consultar este permiso, 0 para no consultar</param>
	''' <param name="PEliminar"> 1 para consulta este permiso, 0 para no consultar</param>
	''' <param name="PAnular"> 1 para consulta este permiso, 0 para no consultar</param>
	''' <param name="PImprimir"> 1 para consulta este permiso, 0 para no consultar</param>
	''' <param name="PGestion"> 1 para consulta este permiso, 0 para no consultar</param>
	''' <remarks></remarks>
	Public Shared Function GetPermisosExtrasTransaccion(ByVal PTransaccion As String, Optional ByVal PConsultar As Integer = 0, Optional ByVal PModificar As Integer = 0, Optional ByVal PCrear As Integer = 0, Optional ByVal PEliminar As Integer = 0, Optional ByVal PAnular As Integer = 0, Optional ByVal PImprimir As Integer = 0, Optional ByVal PGestion As Integer = 0, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Integer
		Dim StrSql As String
		Dim dtPermisos As DataTable = New DataTable()
		Dim dtOpciones As DataTable = New DataTable()
		Dim cmdPermisos As New Cl_EjecutarSQL
		If Not IsNothing(obj_variables_globales) Then
			cmdPermisos.CerrarConexionSQL()
			cmdPermisos = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim StrCondicion As String
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			Usuario = obj_variables_globales.Usuario.Usuario
		End If

		StrSql = "SELECT TblOpcExtrasXUsuario.IntEmpresa" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.IntTipo" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.Usuario" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.StrValor AS Transaccion" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.IntValor" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.IntEstadoDoc AS Estado" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.Activado AS Consultar" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.Editar" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.Ingresar" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.Eliminar" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.Anular" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.Imprimir" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.Gestion" & vbCrLf
		StrSql += ",TblOpcExtrasXUsuario.Seguimiento" & vbCrLf
		StrSql += "From TblOpcExtrasXUsuario" & vbCrLf
		StrSql += "Where Usuario='" & Usuario & "'" & vbCrLf
		StrSql += "AND IntEmpresa =" & EmpresaActual & vbCrLf
		StrSql += "AND IntTipo = 1" & vbCrLf
		StrSql += "UNION" & vbCrLf
		StrSql += "Select TblOpcExtrasXPerfil.IntEmpresa" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.IntTipo" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.Perfil" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.StrValor" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.IntValor" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.IntEstadoDoc As Estado" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.Activado As Consultar" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.Editar" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.Ingresar" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.Eliminar" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.Anular" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.Imprimir" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.Gestion" & vbCrLf
		StrSql += ",TblOpcExtrasXPerfil.Seguimiento" & vbCrLf
		StrSql += "FROM TblOpcExtrasXPerfil" & vbCrLf
		StrSql += "WHERE IntEmpresa =" & EmpresaActual & vbCrLf
		StrSql += "AND IntTipo = 1" & vbCrLf
		StrSql += "And (Perfil In (Select perfil FROM TblUsuariosXPerfil WHERE usuario ='" & Usuario & "'" & "))" & vbCrLf

		dtOpciones = cmdPermisos.SelectSql(StrSql, obj_variables_globales)

		StrCondicion = "Transaccion = '" & PTransaccion & "'"
		If PConsultar = 1 Then
			StrCondicion += " And Consultar = True"
		End If
		If PModificar = 1 Then
			StrCondicion += " And Editar = True"
		End If

		If PCrear = 1 Then
			StrCondicion += " And Ingresar = True"
		End If
		If PEliminar = 1 Then
			StrCondicion += " And Eliminar = True"
		End If
		If PAnular = 1 Then
			StrCondicion += " And Anular = True"
		End If
		If PImprimir = 1 Then
			StrCondicion += " And Imprimir = True"
		End If
		If PGestion = 1 Then
			StrCondicion += " And Gestion = True"
		End If

		'Se valida si se tienen configuradas opciones extra
		If dtOpciones.Rows.Count > 0 Then
			Try
				'Se crea un datatable con los permisos
				dtPermisos = dtOpciones.Select(StrCondicion).CopyToDataTable
			Catch ex As Exception
				Return 0
			End Try
			Return 1
		Else
			Return -1
		End If


	End Function

End Class
