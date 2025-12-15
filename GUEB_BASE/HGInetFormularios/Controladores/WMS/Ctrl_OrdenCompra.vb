Imports FworkHgi
Public Class Ctrl_OrdenCompra
    Public Shared Forma As FrmOrdenCompra
    Public Proceso As Integer
    Public Sub New(ByVal form As FrmOrdenCompra)
        Forma = form
    End Sub


	Public Function SqlPendientes(ByVal Ptransaccion As String, ByVal Proceso As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Dim StrSql As String = String.Empty
		Dim dt As DataTable = New DataTable
		Dim cmd As New Cl_EjecutarSQL
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		Try

			StrSql = "SELECT CONVERT(bit, 0 ) as Autorizar
                    ,TblPedidos.IntTransaccion as Transaccion
                    , TblPedidos.IntDocumento as Documento                    
                    , doc.StrTransportador as StrTransportador
                    , TblVendedores.StrNombre as Vendedor   " & vbCrLf
			'se hace la validacion si es 1 es orden de compra "Proveedor" y si es 2 es pedido  "Cliente"
			If Proceso = 1 Then
				StrSql += ", TblPedidos.Strtercero as  Proveedor "
			Else
				StrSql += " , TblPedidos.Strtercero as  Cliente " & vbCrLf
			End If
			StrSql += " ,TblTerceros.StrNombre as Nombre
                    ,TblPedidos.DatFecha Fecha
                    ,TblPedidos.DatVence Vence
                    ,max(doc.IntTotal) as VrDocumento
                     FROM QrySaldoPedidos TblPedidos
                    INNER JOIN tblterceros On  TblPedidos.StrTercero = TblTerceros.StrIdTercero
                    INNER JOIN TblDocumentos doc ON TblPedidos.intEmpresa = doc.IntEmpresa and TblPedidos.IntTransaccion = doc.IntTransaccion
													and TblPedidos.IntDocumento = doc.IntDocumento
                    INNER JOIN TblTransacciones Tr ON doc.IntEmpresa = Tr.IntEmpresa and doc.IntTransaccion = Tr.IntIdTransaccion 
                    INNER JOIN TblVendedores on TblVendedores.StrIdvendedor = doc.StrDVendedor" & vbCrLf

			StrSql += "WHERE TblPedidos.IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += " and TblPedidos.IntAno = " & AgnoActual & vbCrLf
			StrSql += " and TblPedidos.IntPeriodo = " & PeriodoActual & vbCrLf
			StrSql += " and TblPedidos.IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
			If Proceso = 0 Then
				StrSql += " and ( doc.IntGestion = 0 )"
			Else
				If Cl_FuncionesBD.GetTransaccionCampoInteger(Ptransaccion, "IntGestionPedidos", obj_variables_globales) Then
					StrSql += " and doc.IntGestion = 1" & vbCrLf
				Else
					StrSql += " and ( doc.IntGestion = 0  )" & vbCrLf
				End If
			End If

			StrSql += " And IntSaldoFinal > 0 " & vbCrLf
			Select Case Proceso
				Case 1
					StrSql += "  And tr.IntTipoPedido= 4 " & vbCrLf
				Case 2
					StrSql += "  And tr.IntTipoPedido= 1 " & vbCrLf
			End Select


			StrSql += "  group by TblPedidos.IntTransaccion  
			, TblPedidos.IntDocumento 
            , doc.StrTransportador 
			, TblPedidos.Strtercero 
			,TblTerceros.StrNombre 
			,TblPedidos.DatFecha
			,TblPedidos.DatVence
            ,doc.StrParametroDoc            
            , TblVendedores.StrNombre" & vbCrLf

		Catch ex As Exception

		End Try
		Return StrSql

	End Function


	Public Function SqlPendientesErpWeb(ByVal obj As ObjFiltrosPedidos, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Dim StrSql As String = String.Empty
		Dim dt As DataTable = New DataTable
		Dim cmd As New Cl_EjecutarSQL
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		Try

			StrSql = "SELECT CONVERT(bit, 0 ) as Autorizar
                    ,TblPedidos.IntTransaccion as Transaccion
                    , TblPedidos.IntDocumento as Documento
                    , doc.StrParametroDoc as StrParametroDoc
                    , doc.StrTransportador as StrTransportador
                    , TblVendedores.StrNombre as Vendedor   " & vbCrLf
			'se hace la validacion si es 1 es orden de compra "Proveedor" y si es 2 es pedido  "Cliente"
			If obj.proceso = 1 Then
				StrSql += ", TblPedidos.Strtercero as  Proveedor "
			Else
				StrSql += " , TblPedidos.Strtercero as  Cliente " & vbCrLf
			End If
			StrSql += " ,TblTerceros.StrNombre as Nombre
                    ,TblPedidos.DatFecha Fecha
                    ,TblPedidos.DatVence Vence
                    ,max(doc.IntTotal) as VrDocumento
                     FROM QrySaldoPedidos TblPedidos
                    INNER JOIN tblterceros On  TblPedidos.StrTercero = TblTerceros.StrIdTercero
                    INNER JOIN TblDocumentos doc ON TblPedidos.intEmpresa = doc.IntEmpresa and TblPedidos.IntTransaccion = doc.IntTransaccion
													and TblPedidos.IntDocumento = doc.IntDocumento
                    INNER JOIN TblTransacciones Tr ON doc.IntEmpresa = Tr.IntEmpresa and doc.IntTransaccion = Tr.IntIdTransaccion 
                    INNER JOIN TblVendedores on TblVendedores.StrIdvendedor = doc.StrDVendedor" & vbCrLf

			StrSql += "WHERE TblPedidos.IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += " and TblPedidos.IntAno = " & AgnoActual & vbCrLf
			StrSql += " and TblPedidos.IntPeriodo = " & PeriodoActual & vbCrLf

			If Not String.IsNullOrEmpty(obj.transaccion) Then
				StrSql += " and TblPedidos.IntTransaccion = '" & obj.transaccion & "'" & vbCrLf
			End If

			If Not String.IsNullOrEmpty(obj.bodega) Then
				StrSql += " and doc.IntBodega = '" & obj.bodega & "'" & vbCrLf
			End If

			If Not String.IsNullOrEmpty(obj.parametrodoc1) Then
				StrSql += " and doc.StrParametroDoc = '" & obj.parametrodoc1 & "'" & vbCrLf
			End If

			If Not String.IsNullOrEmpty(obj.tercero) Then
				StrSql += " and doc.StrTercero = '" & obj.tercero & "'" & vbCrLf
			End If


			If obj.proceso = 0 Then
				StrSql += " and ( doc.IntGestion = 0 )"
			Else
				If Cl_FuncionesBD.GetTransaccionCampoInteger(obj.transaccion, "IntGestionPedidos", obj_variables_globales) Then
					StrSql += " and doc.IntGestion = 1" & vbCrLf
				Else
					StrSql += " and ( doc.IntGestion = 0  )" & vbCrLf
				End If
			End If

			StrSql += " And IntSaldoFinal > 0 " & vbCrLf
			Select Case obj.proceso
				Case 1
					StrSql += "  And tr.IntTipoPedido= 4 " & vbCrLf
				Case 2
					StrSql += "  And tr.IntTipoPedido= 1 " & vbCrLf
			End Select


			StrSql += "  group by TblPedidos.IntTransaccion  
			, TblPedidos.IntDocumento 
			, TblPedidos.Strtercero 
			,TblTerceros.StrNombre 
			,TblPedidos.DatFecha
			,TblPedidos.DatVence
            ,doc.StrParametroDoc
            ,doc.StrTransportador
            , TblVendedores.StrNombre" & vbCrLf

		Catch ex As Exception

		End Try
		Return StrSql

	End Function
	Public Class ObjFiltrosPedidos
		Public transaccion As String
		Public bodega As String
		Public parametrodoc1 As String
		Public tercero As String
		Public dependencia As String
		Public proceso As Integer
	End Class

	Public Function CambiarEstadoOrdenCompra(ByVal DtOrdenCompra As DataTable, ByVal Proceso As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim StrSql As String = String.Empty
		Dim dt As DataTable = New DataTable
		Dim cmd As New Cl_EjecutarSQL
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If
		Dim i As Integer
		Try
			For i = 0 To DtOrdenCompra.Rows.Count - 1
				If Proceso = 0 Then
					StrSql = "Update TblDocumentos Set  IntGestion = 1 " & vbCrLf
				Else
					StrSql = "Update TblDocumentos Set  IntGestion = 2 " & vbCrLf
				End If

				StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
				StrSql += "And Inttransaccion  = '" & DtOrdenCompra.Rows(i)("Transaccion") & "'" & vbCrLf
				StrSql += "AND IntDocumento  = '" & DtOrdenCompra.Rows(i)("Documento") & "'" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)

			Next
		Catch ex As Exception
			Return False
		End Try
		Return True
	End Function

End Class
