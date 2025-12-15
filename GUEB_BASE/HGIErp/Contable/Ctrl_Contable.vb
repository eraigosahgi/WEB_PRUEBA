Imports FworkHgi
Imports HgiNetContable
Imports HGInetControladores

Public Class Ctrl_Contable

	Public Sub ConexionBD(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String)

		Cl_Conexion.Establecer(id_aplicativo, nit_compania, empresa, agno, periodo, usuario_hgi, servidor_sql, base_datos, usuario_bd, clave_bd, modo_autenticacion_sql)

	End Sub

	Public Function EstablecerConexion(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String) As ObjVariablesGlobales
		Dim resultado = New ObjVariablesGlobales()
		Dim conexion = New Cl_Conexion()
		Return conexion.EstablecerConexion(id_aplicativo, nit_compania, empresa, agno, periodo, usuario_hgi, servidor_sql, base_datos, usuario_bd, clave_bd, modo_autenticacion_sql)

	End Function

	Public Sub Cierre_Anual(ByVal Grupo As String, ByVal PComprobante As String, ByVal PDocumento As Long, ByVal Fecha_proceso As Date, ByVal Detalle As Boolean, ByVal Tercero As String, ByVal Descripcion_Detalle As String)

		Try
			Dim formulario = New FrmPCierreAnual()

			Cl_Versiones.EstablecerConfiguracionRegional()

			formulario.Cierre_Happgi(Grupo, PComprobante, PDocumento, Fecha_proceso, Detalle, Tercero, Descripcion_Detalle)

			formulario.Dispose()
			formulario.Close()

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try


	End Sub

	Public Sub Actualiza_Movimiento(ByVal PintAno As Integer, ByVal PintPeriodo As Integer)

		Try

			Cl_VariablesGlobales.AgnoActual = PintAno
			Cl_VariablesGlobales.PeriodoActual = PintPeriodo

			Cl_Versiones.EstablecerConfiguracionRegional()

			Dim Forma As FrmPpalContable = New FrmPpalContable

			Dim Proceso As New Cl_FuncionesContables(Forma)
            Proceso.ActualizaMovimiento(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1, False)

			Forma.Dispose()
			Forma.Close()

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub

End Class
