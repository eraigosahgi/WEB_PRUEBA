''' <summary>
''' Clase que maneja funciones contables
''' </summary>
''' <remarks></remarks>
Public Class Cl_FuncionesContables
    Dim Forma As Form
    Dim FuncionesBd As Cl_FuncionesBD
    Dim GintDecimalesCon As Integer = 0

    ''' <summary>
	''' Indica si un comprobante maneja consecutivo
	''' </summary>
	''' <param name="pComprobante">Código del comprobante</param>
	''' <relation>Negocio</relation>
	''' <returns>True si el comprobante maneja consecutivo</returns>
	''' <remarks></remarks>
	Public Shared Function GetManejaConsecutivo(ByVal pComprobante As String) As Boolean
		Dim sql As String
		Dim result As Object
		Dim veri As Boolean = False
		sql = "SELECT IntManConsecutivo FROM TblComprobantes where StrIdComprobante = '" & pComprobante & "'"
		sql += "  And Intempresa = " & Cl_VariablesGlobales.EmpresaActual
		Try
			result = Cl_VariablesGlobales.RetornaSql(sql)
			If IsNumeric(result) And result = 1 Then
				veri = True
			End If
			Return veri
		Catch ex As Exception
			Return veri
		End Try
	End Function

	''' <summary>
	''' Indica si existe un documento
	''' </summary>
	''' <param name="pComprobante">Comprobante</param>
	''' <param name="pdoc">Documento</param>
	''' <param name="DatFecha">Fecha</param>
	''' <param name="operacion">Operación</param>
	''' <relation>Negocio</relation>
	''' <returns>True si existe el documento</returns>
	''' <remarks></remarks>
	Public Shared Function ExisteDoc(ByVal pComprobante As String, ByVal pdoc As Integer, ByRef DatFecha As Object, ByRef operacion As Cl_Versiones.AccionFrm) As Boolean
		Dim sql As String
		Dim dt As DataTable
		Dim veri As Boolean = False
		operacion = Cl_Versiones.AccionFrm.Nuevo
		sql = "SELECT IntDocumento" & vbCrLf
		sql += ",DatFecha FROM TblConDocumentos" & vbCrLf
		sql += "where StrComprobante = '" & pComprobante & "'" & vbCrLf
		sql += "And IntDocumento =" & pdoc & vbCrLf
		sql += "And Intempresa = " & Cl_VariablesGlobales.EmpresaActual
		Try
			dt = Cl_VariablesGlobales.RetornaSqlDataTable(sql)
			If dt.Rows.Count > 0 Then
				veri = True
				DatFecha.editvalue = dt.Rows(0)("DatFecha")
				operacion = Cl_Versiones.AccionFrm.Editar
			End If
			Return veri
		Catch ex As Exception
			Return veri
		End Try
	End Function


	''' <summary>
	''' Actualiza movimiento contable de un período
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Período</param>
	''' <param name="PbytSaldoAnterior">Saldo anterior</param>
	''' <param name="Pbarra">True o False</param>
	''' <relation>Negocio</relation>
	''' <returns>True si la actualización de movimiento se realizó correctamente</returns>
	''' <remarks><see>
	'''    Cl_Funciones
	'''    Cl_VariablesGlobales  
	''' </see></remarks>
	Public Function ActualizaMovimiento(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PbytSaldoAnterior As Byte, ByVal Pbarra As Boolean) As Boolean
		Application.UseWaitCursor = True

		ActualizaMovimiento = True
		If Pbarra Then
			Cl_Funciones.IniciarBarrarProgreso("... Actualizando Movimiento ...Periodo " & PintPeriodo, True, False)

		End If

        If Cl_FuncionesBD.GetPeriodoAbierto(PintAno, PintPeriodo, False, True) = False Then

            Return False
        End If

		If PbytSaldoAnterior = 1 Then
			Call CargaSaldos(PintAno, PintPeriodo)
		End If
		'If ValidarMovimiento(PintAno, PintPeriodo) = True Then
		'End If
		Cl_Funciones.PararBarraProgreso()
	End Function


	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Forma"></param>
	''' <param name="PintAno"></param>
	''' <param name="PintPeriodo"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function ValidarMovimiento(Forma As Form, ByVal PintAno As Integer, ByVal PintPeriodo As Integer) As Boolean
		Dim Strsql As String
		Dim Msg As String
		Try





			If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaDescuadrado") = 0 Then
				If Cl_FuncionesBD.CreditosDelPeriodo(PintAno, PintPeriodo) <> Cl_FuncionesBD.DebitosDelPeriodo(PintAno, PintPeriodo) Then
					ValidarMovimiento = False
					Cl_Funciones.PararBarraProgreso()
					Cl_FuncionesForms.MensajeCritico("El Movimiento está Descuadrado, Proceso no Puede Continuar")
					Exit Function
				End If
			End If
			ValidarMovimiento = True



			Strsql = "SELECT TblConDetalleDocumentos.StrComprobante as Comprobante" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntDocumento as Documento" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF as Cuenta" & vbCrLf
			Strsql += "FROM TblConDetalleDocumentos" & vbCrLf
			Strsql += "INNER JOIN TblConDocumentos ON   TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.IntEmpresa And  TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante AND TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento" & vbCrLf
			Strsql += "WHERE TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND TblConDocumentos.IntAno = " & PintAno & vbCrLf
			Strsql += "AND TblConDocumentos.IntPeriodo = " & PintPeriodo & vbCrLf
			Strsql += "And StrCuentaNIIF in " & vbCrLf
			Strsql += "(select Cuenta " & vbCrLf
			Strsql += "From QryPlanContableNDNIIF)" & vbCrLf
			'strsql += "Group By StrComprobante,IntDocumento, StrCuenta" & vbCrLf
			Strsql += "order by  TblConDetalleDocumentos.StrCuentaNIIF"




			Msg = "Las Siguientes Comprobantes manejan cuentas NIIF" & vbCrLf
			Msg += "Que no son Cuentas de Detalle" & vbCrLf
			Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			ValidarMovimiento = Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg)




			Strsql = "SELECT TblConDetalleDocumentos.StrComprobante as Comprobante" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntDocumento as Documento" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA as Cuenta" & vbCrLf
			Strsql += "FROM TblConDetalleDocumentos" & vbCrLf
			Strsql += "INNER JOIN TblConDocumentos ON   TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.IntEmpresa And  TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante AND TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento" & vbCrLf
			Strsql += "WHERE TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND TblConDocumentos.IntAno = " & PintAno & vbCrLf
			Strsql += "AND TblConDocumentos.IntPeriodo = " & PintPeriodo & vbCrLf
			Strsql += "And StrCuentaPCGA in " & vbCrLf
			Strsql += "(select Cuenta " & vbCrLf
			Strsql += "From QryPlanContableNDPCGA)" & vbCrLf
			'strsql += "Group By StrComprobante,IntDocumento, StrCuenta" & vbCrLf
			Strsql += "order by  TblConDetalleDocumentos.StrCuentaPCGA"




			Msg = "Las Siguientes Comprobantes manejan cuentas PCGA" & vbCrLf
			Msg += "Que no son Cuentas de Detalle" & vbCrLf
			Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			ValidarMovimiento = Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function

	''' <summary>
	''' Carga saldos contables del período anterior al actual
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Período</param>
	''' <relation>Datos</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Sub CargaSaldos(ByVal PintAno As Integer, ByVal PintPeriodo As Integer)
		Dim Strsql As String
        Dim MintDocumento As Long
        Dim HabTg As Boolean
		MintDocumento = PintAno & Format(PintPeriodo, "00")

        HabTg = Cl_FuncionesBD.Triggerhabilitado("TblConDetalleDocumentos")
        If HabTg Then
            Cl_FuncionesBD.DesactivaTrigger("TblConDocumentos")
            Cl_FuncionesBD.DesactivaTrigger("TblConDetalleDocumentos")
        End If


        Strsql = "Delete FROM TblConDocumentos" & vbCrLf
        Strsql += "WHERE TblConDocumentos.StrComprobante = '0'" & vbCrLf
        Strsql += "AND TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "AND TblConDocumentos.IntAno = " & PintAno & vbCrLf
        Strsql += "AND TblConDocumentos.IntPeriodo = " & PintPeriodo & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)



        Strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo )" & vbCrLf
        Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & " AS Expr1" & vbCrLf
        Strsql += ",'0' AS Expr2" & vbCrLf
        Strsql += "," & MintDocumento & vbCrLf
        Strsql += "," & PintAno & vbCrLf
        Strsql += "," & PintPeriodo & vbCrLf
        Strsql += ",'" & Cl_FuncionesBD.GetCalendarioAdmCampoDate(PintAno, PintPeriodo, "DatFechaInicial") & "'" & vbCrLf
        Strsql += ",0" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        If PintPeriodo = 1 Then
            Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaNIIF, StrTercero,StrTercero2, StrSucursal,StrCCosto,StrSubCCosto, StrReferencia, IntSaldoAnt, StrDetalle,  StrActivo,DatFecha)" & vbCrLf
            Strsql += "SELECT TblConSaldos.IntEmpresa, 0 AS Expr1," & MintDocumento & vbCrLf
            Strsql += ", TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal,TblConSaldos.StrCCosto,TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, Sum(TblConSaldos.IntSaldo) AS SumaDeIntSaldo, 'Saldo Inicial '  AS Expr2,  TblConSaldos.StrActivo, TblConSaldos.DatFecha" & vbCrLf
            Strsql += "FROM QryConsaldosNIIF  as TblConsaldos" & vbCrLf
            Strsql += "INNER JOIN TblPlanContableNIIF as TblPlanContable  ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConSaldos.StrCuenta" & vbCrLf
            Strsql += "INNER JOIN TblCalendarioAdm  ON TblCalendarioAdm.IntPeriodo + " & Cl_FuncionesBD.GetAnoPeriodosAno(PintAno, Cl_VariablesGlobales.IdAplicativo) - 1 & " = TblConSaldos.IntPeriodo AND TblCalendarioAdm.IntAno - 1 = TblConSaldos.IntAno" & vbCrLf

            Strsql += "Where TblCalendarioAdm.IntAno = " & PintAno & vbCrLf
            Strsql += "And TblCalendarioAdm.IntPeriodo = " & PintPeriodo & vbCrLf
            Strsql += "And TblConSaldos.IntSaldo <> 0" & vbCrLf
            Strsql += "And TblConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "GROUP BY TblConSaldos.IntEmpresa,   TblConSaldos.StrCuenta, TblConSaldos.StrTercero,TblConSaldos.StrTercero2, TblConSaldos.StrSucursal,TblConSaldos.StrCCosto,TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, TblConSaldos.StrActivo, TblConSaldos.DatFecha" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaPCGA, StrTercero,StrTercero2, StrSucursal,StrCCosto,StrSubCCosto, StrReferencia, IntSaldoAnt, StrDetalle,  StrActivo,DatFecha)" & vbCrLf
            Strsql += "SELECT TblConSaldos.IntEmpresa, 0 AS Expr1," & MintDocumento & vbCrLf
            Strsql += ", TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal,TblConSaldos.StrCCosto,TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, Sum(TblConSaldos.IntSaldo) AS SumaDeIntSaldo, 'Saldo Inicial '  AS Expr2,  TblConSaldos.StrActivo, TblConSaldos.DatFecha" & vbCrLf
            Strsql += "FROM QryConsaldosPCGA  as TblConsaldos" & vbCrLf
            Strsql += "INNER JOIN TblPlanContablePCGA as TblPlanContable  ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConSaldos.StrCuenta" & vbCrLf
            Strsql += "INNER JOIN TblCalendarioAdm  ON TblCalendarioAdm.IntPeriodo + " & Cl_FuncionesBD.GetAnoPeriodosAno(PintAno, Cl_VariablesGlobales.IdAplicativo) - 1 & " = TblConSaldos.IntPeriodo AND TblCalendarioAdm.IntAno - 1 = TblConSaldos.IntAno" & vbCrLf

            Strsql += "Where TblCalendarioAdm.IntAno = " & PintAno & vbCrLf
            Strsql += "And TblCalendarioAdm.IntPeriodo = " & PintPeriodo & vbCrLf
            Strsql += "And TblConSaldos.IntSaldo <> 0" & vbCrLf
            Strsql += "And TblConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "GROUP BY TblConSaldos.IntEmpresa,   TblConSaldos.StrCuenta, TblConSaldos.StrTercero,TblConSaldos.StrTercero2, TblConSaldos.StrSucursal,TblConSaldos.StrCCosto,TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, TblConSaldos.StrActivo, TblConSaldos.DatFecha" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Else

            Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaPCGA, StrTercero,StrTercero2, StrSucursal,StrCCosto,StrSubCCosto, StrReferencia, IntSaldoAnt, StrDetalle,  StrActivo, DatFecha )" & vbCrLf
            Strsql += "SELECT TblConSaldos.IntEmpresa, 0 AS Expr1," & MintDocumento & vbCrLf
            Strsql += ",TblConSaldos.StrCuenta, TblConSaldos.StrTercero,TblConSaldos.StrTercero2, TblConSaldos.StrSucursal,TblConSaldos.StrCCosto,TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, Sum(TblConSaldos.IntSaldo) AS SumaDeIntSaldo, 'Saldo Inicial' AS Expr2, TblConSaldos.StrActivo, TblConSaldos.DatFecha" & vbCrLf
            Strsql += "FROM QryConsaldosPCGA as TblConsaldos" & vbCrLf
            Strsql += "INNER JOIN TblPlanContablePCGA as  TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConSaldos.StrCuenta" & vbCrLf
            Strsql += "INNER JOIN TblCalendarioAdm ON TblCalendarioAdm.IntAno = TblConSaldos.IntAno And TblConSaldos.IntPeriodo = TblCalendarioAdm.IntPeriodo -1" & vbCrLf
            Strsql += "Where TblCalendarioAdm.IntAno = " & PintAno & vbCrLf
            Strsql += "And TblCalendarioAdm.IntPeriodo = " & PintPeriodo & vbCrLf
            Strsql += "And TblConSaldos.IntSaldo <> 0" & vbCrLf
            Strsql += "And TblConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "GROUP BY TblConSaldos.IntEmpresa,   TblConSaldos.StrCuenta, TblConSaldos.StrTercero,TblConSaldos.StrTercero2, TblConSaldos.StrSucursal,TblConSaldos.StrCCosto,TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, TblConSaldos.StrActivo, TblConSaldos.DatFecha" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaNIIF, StrTercero,StrTercero2, StrSucursal,StrCCosto,StrSubCCosto, StrReferencia, IntSaldoAnt, StrDetalle,  StrActivo, DatFecha )" & vbCrLf
            Strsql += "SELECT TblConSaldos.IntEmpresa, 0 AS Expr1," & MintDocumento & vbCrLf
            Strsql += ",TblConSaldos.StrCuenta, TblConSaldos.StrTercero,TblConSaldos.StrTercero2, TblConSaldos.StrSucursal,TblConSaldos.StrCCosto,TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, Sum(TblConSaldos.IntSaldo) AS SumaDeIntSaldo, 'Saldo Inicial' AS Expr2, TblConSaldos.StrActivo, TblConSaldos.DatFecha" & vbCrLf
            Strsql += "FROM QryConsaldosNIIF as TblConsaldos" & vbCrLf
            Strsql += "INNER JOIN TblPlanContableNIIF as  TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConSaldos.StrCuenta" & vbCrLf
            Strsql += "INNER JOIN TblCalendarioAdm ON TblCalendarioAdm.IntAno = TblConSaldos.IntAno And TblConSaldos.IntPeriodo = TblCalendarioAdm.IntPeriodo -1" & vbCrLf
            Strsql += "Where TblCalendarioAdm.IntAno = " & PintAno & vbCrLf
            Strsql += "And TblCalendarioAdm.IntPeriodo = " & PintPeriodo & vbCrLf
            Strsql += "And TblConSaldos.IntSaldo <> 0" & vbCrLf
            Strsql += "And TblConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "GROUP BY TblConSaldos.IntEmpresa,   TblConSaldos.StrCuenta, TblConSaldos.StrTercero,TblConSaldos.StrTercero2, TblConSaldos.StrSucursal,TblConSaldos.StrCCosto,TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, TblConSaldos.StrActivo, TblConSaldos.DatFecha" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        End If

        If HabTg Then
            Cl_FuncionesBD.ActivaTrigger("TblConDocumentos")
            Cl_FuncionesBD.ActivaTrigger("TblConDetalleDocumentos")
        End If





    End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PintAno"></param>
	''' <param name="PintPeriodo"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function XActualizaSaldos(ByVal PintAno As Integer, ByVal PintPeriodo As Integer) As Double








	End Function



	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PintAno"></param>
	''' <param name="PintPeriodo"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Private Sub XActualizaSaldosDetalle(ByVal PintAno As Integer, ByVal PintPeriodo As Integer)
		Dim Strsql As String


		Strsql = "INSERT INTO TblConSaldos ( IntEmpresa, IntAno, IntPeriodo, StrCuenta,StrTercero,StrReferencia,StrSucursal,StrCCosto,StrSubCCosto,StrActivo, IntSaldoAnt, IntDebito, IntCredito, IntSaldo,DatFecha )" & vbCrLf
		Strsql += "SELECT IntEmpresa, IntAno, IntPeriodo, Strcuenta,strTercero,strReferencia,strSucursal,strCCosto,strSubCCosto,strActivo"
		Strsql += ",Sum(IntSaldoAnt) AS IntSaldoAnt, Sum(IntDebito) AS IntDebito, Sum(IntCredito) AS IntCredito, Sum(IntSaldo) AS IntSaldo, min(DatFecha) AS DatFecha" & vbCrLf
		Strsql += "FROM QryConSaldos1" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntAno = " & PintAno & vbCrLf
		Strsql += "And intPeriodo = " & PintPeriodo & vbCrLf
		Strsql += "GROUP BY IntEmpresa, IntAno, IntPeriodo, strcuenta,strTercero,strSucursal,strCCosto,strSubCCosto,strReferencia,strActivo" & vbCrLf
		'Cl_Funciones.EjecutaInstruccion(StrSql, 1)











	End Sub

	''' <summary>
	''' Cuadra un documento
	''' </summary>
	''' <param name="PStrComprobante">Comprobante</param>
	''' <param name="PintDocumento">Documento</param>
	''' <param name="PbytCuadra">Cuadra</param>
	''' <relation>Negocio</relation>
	''' <returns>True si el documento se cuadró correctamente</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_EjecutarSQL
	''' </see></remarks>
	Public Shared Function CuadraDocumento(ByVal PStrComprobante As String, ByVal PintDocumento As Long, ByVal PbytCuadra As Byte, Optional ByVal AgrDocFec As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim MintDiferencia As Decimal
		Dim Strsql As String
		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim DecimalesValorCon As Byte = Cl_VariablesGlobales.DecimalesValorCon
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				DecimalesValorCon = obj_variables_globales.DecimalesValorCon
			End If


			CuadraDocumento = False
			If PbytCuadra = 0 Then
				Exit Function
			End If
			'MintDiferencia = DebitosDocumento(PStrComprobante, PintDocumento) - CreditosDocumento(PStrComprobante, PintDocumento)
			MintDiferencia = Math.Round(DebitosDocumento(PStrComprobante, PintDocumento, obj_variables_globales) - CreditosDocumento(PStrComprobante, PintDocumento, obj_variables_globales), DecimalesValorCon)

			'MintDiferencia = Math.Round(MintDiferencia, Cl_VariablesGlobales.DecimalesValorCon)

			If Math.Abs(MintDiferencia) > 1 And AgrDocFec = False Then
				Exit Function
			End If

			'730926 - Si la interfaz es por agrupacion de Fecha y el descuadre es mayor a 20 pesos no hace el ajuste.
			If AgrDocFec = True And Math.Abs(MintDiferencia) > 20 Then
				Exit Function
			End If


			'Strsql = "SELECT IntEmpresa,StrComprobante,IntDocumento,IntId,IntCredito as Credito"
			Strsql = "SELECT IntEmpresa,StrComprobante,IntDocumento,IntId,IntCredito as Credito"
			Strsql = Strsql & " From TblConDetalleDocumentos"
			Strsql = Strsql & " Where TblConDetalleDocumentos.IntEmpresa = " & EmpresaActual
			Strsql = Strsql & " AND TblConDetalleDocumentos.StrComprobante = '" & PStrComprobante & "'"
			Strsql = Strsql & " AND TblConDetalleDocumentos.IntDocumento = " & PintDocumento
			Strsql = Strsql & " AND TblConDetalleDocumentos.IntCredito> 0"

			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable
			Cmd = New Cl_EjecutarSQL(1)
			If Not IsNothing(obj_variables_globales) Then
				Cmd.CerrarConexionSQL()
				Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			End If

			Lector = New DataTable
			'Lector = Cmd.SelectSql(Strsql)
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables(0)

			If Lector.Rows.Count > 0 Then
				Lector.Rows(0)("Credito") = Lector.Rows(0)("Credito") + MintDiferencia
				Cmd.ActualizarDatosDataSet2("TB1")


				CuadraDocumento = True

			End If

		Catch ex As Exception

		End Try

	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PStrComprobante">Comprobante</param>
	''' <param name="PintDocumento">Documento</param>
	''' <relation>Datos</relation>
	''' <returns>Valor débitos</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function DebitosDocumento(ByVal PStrComprobante As String, ByVal PintDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Decimal
		Dim Strsql As String
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Strsql = "SELECT Sum(TblConDetalleDocumentos.IntDebito) AS SumaDeIntDebito"
		Strsql = Strsql & " From TblConDetalleDocumentos"
		Strsql = Strsql & " Where TblConDetalleDocumentos.IntEmpresa = " & EmpresaActual
		Strsql = Strsql & " AND TblConDetalleDocumentos.StrComprobante = '" & PStrComprobante & "'"
		Strsql = Strsql & " AND TblConDetalleDocumentos.IntDocumento = " & PintDocumento
		Try
			Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
		Catch ex As Exception
			Return 0
		End Try
	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PStrComprobante">Comprobante</param>
	''' <param name="PintDocumento">Documento</param>
	''' <relation>Datos</relation>
	''' <returns>Valor créditos</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function CreditosDocumento(ByVal PStrComprobante As String, ByVal PintDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Decimal
		Dim Strsql As String
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Strsql = "SELECT Sum(TblConDetalleDocumentos.IntCredito) AS SumaDeIntDebito"
		Strsql = Strsql & " From TblConDetalleDocumentos"
		Strsql = Strsql & " Where TblConDetalleDocumentos.IntEmpresa = " & EmpresaActual
		Strsql = Strsql & " AND TblConDetalleDocumentos.StrComprobante = '" & PStrComprobante & "'"
		Strsql = Strsql & " AND TblConDetalleDocumentos.IntDocumento = " & PintDocumento
		Try
			Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
		Catch ex As Exception
			Return 0
		End Try
	End Function


	''' <summary>
	''' Constructor de la clase Cl_FuncionesContables
	''' </summary>
	''' <param name="PForma">Form</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Sub New(PForma As Form)
        Forma = PForma
        FuncionesBd = New Cl_FuncionesBD(Forma)

    End Sub
End Class
